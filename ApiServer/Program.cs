using System.Globalization;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.FileProviders;
using Sibinac.Api.Data;
using Sibinac.Api.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy => policy
        .AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader()));

builder.Services.AddHttpClient("desktop-auth", client =>
{
    client.Timeout = TimeSpan.FromSeconds(2);
});

var app = builder.Build();
app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    var exception = context.Features
        .Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    app.Logger.LogError(
        exception,
        "Erro não tratado ao processar {Method} {Path}",
        context.Request.Method,
        context.Request.Path);
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(
        new { success = false, erro = "Ocorreu um erro interno. Consulte o log da API." });
}));
app.UseCors();

// Resolve e inicializa a base de dados PostgreSQL partilhada (schema sibinac)
var dbConnConfig = Environment.GetEnvironmentVariable("SIBINAC_PG_CONNECTION")
    ?? builder.Configuration["Database:ConnectionString"];
Database.ConfigurarCaminho(dbConnConfig);
Database.Inicializar();
app.Logger.LogInformation("SIBINAC API — PostgreSQL inicializado (schema sibinac)");

// ---------------------------------------------------------------------
// Helpers de sessão e níveis de acesso
// ---------------------------------------------------------------------

static Dictionary<string, object?>? UtilizadorAutenticado(HttpContext ctx)
{
    var token = ExtrairToken(ctx);
    if (string.IsNullOrEmpty(token)) return null;
    return Database.ObterUtilizadorPorToken(token);
}

static string? ExtrairToken(HttpContext ctx)
{
    var auth = ctx.Request.Headers.Authorization.ToString();
    if (auth.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        return auth["Bearer ".Length..].Trim();

    if (ctx.Request.Headers.TryGetValue("X-Session-Token", out var valores))
        return valores.ToString();

    if (ctx.Request.Query.TryGetValue("token", out var q))
        return q.ToString();

    return null;
}

/// <summary>
/// Nível de acesso derivado do perfil (guardado na BD em usuarios.perfil).
/// 5=SuperAdmin (vê tudo), 4=Administrador (todo o web + manutenção no desktop),
/// 3=Expert (área Pessoa no desktop), 2=Operador (aquisição de boletim em Latente),
/// 1=Consulta (web só leitura).
/// </summary>
static int NivelDoPerfil(string? perfil)
{
    var p = (perfil ?? "").ToLowerInvariant();
    if (p.Contains("super") && (p.Contains("admin") || p.Contains("administrador"))) return 5;
    if (p.Contains("administrador") || p.Contains("admin") ||
        p.Contains("gestor") || p.Contains("gerente") ||
        p.Contains("coordenador") || p.Contains("supervisor")) return 4;
    if (p.Contains("expert") || p.Contains("perito")) return 3;
    if (p.Contains("operador") || p.Contains("analista") ||
        p.Contains("tecnico") || p.Contains("especialista")) return 2;
    return 1;
}

static string NomeNivel(int nivel) => nivel switch
{
    5 => "SuperAdmin",
    4 => "Administrador",
    3 => "Expert",
    2 => "Operador",
    _ => "Consulta"
};

static int NivelUtilizador(Dictionary<string, object?> usuario)
{
    var perfil = usuario.TryGetValue("perfil", out var p) ? p?.ToString() : null;
    return NivelDoPerfil(perfil);
}

static IResult? ExigirNivel(HttpContext ctx, int nivelMinimo, string operacao)
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    if (NivelUtilizador(usuario) < nivelMinimo)
    {
        Database.RegistarAuditoria(
            Convert.ToInt32(usuario["id"]),
            usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
            "ACESSO_NEGADO",
            $"operacao={operacao}; nivel={NivelUtilizador(usuario)}; minimo={nivelMinimo}");
        return Results.Json(new { success = false, erro = "O seu nível de acesso não permite esta operação." }, statusCode: 403);
    }
    return null;
}

static object UtilizadorPublico(Dictionary<string, object?> u)
{
    var perfil = u.TryGetValue("perfil", out var p) ? p?.ToString() : null;
    var nivel = NivelDoPerfil(perfil);
    var nome = u.TryGetValue("nome", out var n) ? n?.ToString() : null;
    var username = u.TryGetValue("username", out var x) ? x?.ToString() : null;

    return new
    {
        id = u.TryGetValue("id", out var id) ? id : null,
        username,
        nome,
        nomeExibicao = string.IsNullOrWhiteSpace(nome) ? username : nome,
        perfil,
        email = u.TryGetValue("email", out var e) ? e : null,
        nivel,
        nivelNome = NomeNivel(nivel)
    };
}

static IResult NaoAutorizado() =>
    Results.Json(new { success = false, erro = "Sessão inválida ou expirada." }, statusCode: 401);

// ---------------------------------------------------------------------
// Autenticação
// ---------------------------------------------------------------------

app.MapPost("/api/auth/login", async (HttpContext ctx) =>
{
    Dictionary<string, JsonElement>? dados;
    try
    {
        dados = await JsonSerializer.DeserializeAsync<Dictionary<string, JsonElement>>(ctx.Request.Body);
    }
    catch
    {
        return Results.Json(new { success = false, erro = "Pedido inválido." }, statusCode: 400);
    }

    var username = dados != null && dados.TryGetValue("username", out var u) ? u.GetString() : null;
    var password = dados != null && dados.TryGetValue("password", out var p) ? p.GetString() : null;

    var usuario = Database.ValidarCredenciais(username, password);
    if (usuario == null)
    {
        Database.RegistarAuditoria(null, username, "LOGIN_FALHADO", $"username={username}");
        return Results.Json(new { success = false, erro = "Credenciais inválidas." }, statusCode: 401);
    }

    if (Convert.ToBoolean(usuario["password_expired"], CultureInfo.InvariantCulture))
    {
        var idExpirado = Convert.ToInt32(usuario["id"], CultureInfo.InvariantCulture);
        Database.RegistarAuditoria(idExpirado, username, "LOGIN_SENHA_EXPIRADA");
        return Results.Json(new
        {
            success = false,
            passwordExpired = true,
            erro = "A senha expirou. Contacte um administrador para redefini-la."
        }, statusCode: 403);
    }

    var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
    Database.RegistarSessao(Convert.ToInt32(usuario["id"]), token);
    Database.RegistarAuditoria(Convert.ToInt32(usuario["id"]), username, "LOGIN");

    // Ponte para a app desktop: replica o login no AuthApiService local
    // (127.0.0.1:47832) para que os módulos desktop desbloqueiem como antes.
    var authUrl = builder.Configuration["Desktop:AuthUrl"] ?? "http://127.0.0.1:47832/api/auth/login";
    _ = Task.Run(async () =>
    {
        try
        {
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(2) };
            var payload = JsonSerializer.Serialize(new { username, password });
            await http.PostAsync(authUrl, new StringContent(payload, Encoding.UTF8, "application/json"));
        }
        catch { /* desktop offline — a sessão web central mantém-se válida */ }
    });

    return Results.Json(new
    {
        success = true,
        token,
        usuario = UtilizadorPublico(usuario)
    });
});

app.MapGet("/api/auth/ping", () => Results.Json(new { success = true }));

app.MapGet("/api/cadastro/perfis", () =>
    Results.Json(new { success = true, perfis = Database.ListarPerfisUsuario() }));

app.MapPost("/api/cadastro/usuarios", async (
    HttpContext ctx, CreatePublicUserRequest pedido, CancellationToken cancellationToken) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_CRIAR_USUARIO");
    if (negado != null) return negado;

    var validacoes = new List<ValidationResult>();
    if (!Validator.TryValidateObject(pedido, new ValidationContext(pedido), validacoes, validateAllProperties: true))
        return Results.Json(new { success = false, erro = validacoes[0].ErrorMessage }, statusCode: 400);

    var username = pedido.Username.Trim();
    var nome = pedido.Nome.Trim();
    var email = string.IsNullOrWhiteSpace(pedido.Email) ? null : pedido.Email.Trim();
    if (username.Length == 0 || nome.Length == 0 || string.IsNullOrWhiteSpace(pedido.Password))
        return Results.Json(new { success = false, erro = "Preencha os campos obrigatórios." }, statusCode: 400);
    if (username.Length > 50 || nome.Length > 200)
        return Results.Json(new { success = false, erro = "Um ou mais campos excedem o tamanho permitido." }, statusCode: 400);
    if (email != null &&
        (email.Length > 320 || !new EmailAddressAttribute().IsValid(email)))
        return Results.Json(new { success = false, erro = "O e-mail informado é inválido." }, statusCode: 400);

    var cadastro = await Database.CriarUsuarioConsultaAsync(
        username, pedido.Password, nome, email, cancellationToken);
    if (!cadastro.GrupoConfigurado)
        return Results.Json(new
        {
            success = false,
            erro = "O grupo Visitantes não está configurado. Execute a migração atualizada do banco de dados."
        }, statusCode: 503);
    if (cadastro.Id == null)
        return Results.Json(new { success = false, erro = "Já existe um utilizador com esse nome." }, statusCode: 409);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_CRIAR_USUARIO", $"username={username}");
    var usuario = new PublicUserCreatedResponse(cadastro.Id.Value, username, nome, "Consulta", email);
    return Results.Json(new CreatePublicUserResponse(true, usuario), statusCode: 201);
})
    .WithName("CreateAdministrativeConsultationUser")
    .WithSummary("Cria uma conta Consulta por um administrador")
    .WithDescription("Requer nível de acesso 4 ou superior; novas contas recebem sempre o perfil Consulta.")
    .Produces<CreatePublicUserResponse>(StatusCodes.Status201Created)
    .Produces(StatusCodes.Status400BadRequest)
    .Produces(StatusCodes.Status401Unauthorized)
    .Produces(StatusCodes.Status403Forbidden)
    .Produces(StatusCodes.Status409Conflict)
    .Produces(StatusCodes.Status503ServiceUnavailable);

app.MapPost("/api/internal/database-check", async (HttpContext ctx) =>
{
    if (ctx.Connection.RemoteIpAddress == null ||
        !System.Net.IPAddress.IsLoopback(ctx.Connection.RemoteIpAddress))
        return Results.NotFound();

    using var payload = await JsonDocument.ParseAsync(ctx.Request.Body);
    if (!payload.RootElement.TryGetProperty("databaseId", out var databaseId) ||
        databaseId.ValueKind != JsonValueKind.String ||
        string.IsNullOrWhiteSpace(databaseId.GetString()))
        return Results.Json(new { success = false, erro = "Identificador da base de dados inválido." }, statusCode: 400);

    bool mesmaBase = string.Equals(
        databaseId.GetString(),
        Database.ObterIdentificadorBaseDeDados(),
        StringComparison.Ordinal);
    return Results.Json(new { success = true, sameDatabase = mesmaBase });
});

app.MapGet("/api/auth/me", (HttpContext ctx) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    return Results.Json(new { success = true, autenticado = true, usuario = UtilizadorPublico(usuario) });
});

app.MapPost("/api/auth/logout", (HttpContext ctx) =>
{
    var token = ExtrairToken(ctx);
    if (!string.IsNullOrEmpty(token))
    {
        var usuario = UtilizadorAutenticado(ctx);
        Database.InvalidarSessao(token);
        Database.RegistarAuditoria(
            usuario != null ? Convert.ToInt32(usuario["id"]) : null,
            usuario?.TryGetValue("username", out var un) == true ? un?.ToString() : null,
            "LOGOUT");
    }
    return Results.Json(new { success = true });
});

// ---------------------------------------------------------------------
// Registos — pesquisa e ficha (Fase 1)
// ---------------------------------------------------------------------

app.MapGet("/api/registos/pesquisa", (HttpContext ctx,
    string? numeroRegisto, string? numeroBI, string? nome, string? numeroAuto,
    string? numeroProcesso, string? tipoRegisto, string? infracao, string? estado,
    int? limite, int? offset) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();

    var lim = Math.Clamp(limite ?? 50, 1, 200);
    var off = Math.Max(offset ?? 0, 0);

    var (itens, total) = Database.PesquisarRegistos(
        numeroRegisto, numeroBI, nome, numeroAuto, numeroProcesso,
        tipoRegisto, infracao, estado, lim, off);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "PESQUISA_REGISTOS",
        $"criterios: nr={numeroRegisto} bi={numeroBI} nome={nome} auto={numeroAuto} proc={numeroProcesso} tipo={tipoRegisto} infr={infracao} estado={estado} -> {total} resultados");

    return Results.Json(new { success = true, total, limite = lim, offset = off, itens });
});

app.MapGet("/api/registos/tipos", (HttpContext ctx) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    return Results.Json(new { success = true, tipos = Database.TiposRegisto(), infracoes = Database.Infracoes() });
});

app.MapGet("/api/registos/{numeroRegisto}", (HttpContext ctx, string numeroRegisto) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();

    var detalhe = Database.ObterRegistoDetalhe(numeroRegisto);
    if (detalhe == null)
        return Results.Json(new { success = false, erro = "Registo não encontrado." }, statusCode: 404);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "CONSULTA_REGISTO",
        $"numero_registo={numeroRegisto}");

    return Results.Json(new { success = true, registo = detalhe });
});

// Serve a imagem de um slot de boletim (ficheiro em disco — a BD guarda só metadados).
app.MapGet("/api/imagens/{numeroRegisto}/{slot}", (HttpContext ctx, string numeroRegisto, string slot) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();

    var caminho = Database.ObterCaminhoImagem(numeroRegisto, slot);
    if (string.IsNullOrWhiteSpace(caminho) || !File.Exists(caminho))
        return Results.Json(new { success = false, erro = "Imagem não encontrada." }, statusCode: 404);

    // Segurança: só serve ficheiros dentro da pasta Boletins (junto à BD)
    var pastaDb = Path.GetDirectoryName(Database.DbPath) ?? "";
    var baseDir = Path.GetFullPath(Path.Combine(pastaDb, "Boletins"));
    var ficheiro = Path.GetFullPath(caminho);
    if (!ficheiro.StartsWith(baseDir + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
        return Results.Json(new { success = false, erro = "Caminho inválido." }, statusCode: 403);

    var ext = Path.GetExtension(ficheiro).ToLowerInvariant();
    var contentType = ext switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        ".tif" or ".tiff" => "image/tiff",
        ".webp" => "image/webp",
        _ => "application/octet-stream"
    };

    return Results.File(ficheiro, contentType, enableRangeProcessing: true);
});

// ---------------------------------------------------------------------
// App Android — alertas, ocorrências offline e acompanhamento
// ---------------------------------------------------------------------

app.MapGet("/api/face-expert/casos", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 3, "CONSULTA_CASOS_FACE_EXPERT");
    if (negado != null) return negado;
    return Results.Json(new { success = true, casos = Database.ListarCasosFaceExpert() });
});

app.MapPost("/api/face-expert/casos", async (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 3, "CRIAR_CASO_FACE_EXPERT");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    string? codigo = dados != null && dados.TryGetValue("codigo", out var c) ? c.GetString()?.Trim() : null;
    string? tipo = dados != null && dados.TryGetValue("tipo", out var t) ? t.GetString()?.Trim() : null;
    string? prioridade = dados != null && dados.TryGetValue("prioridade", out var p) ? p.GetString()?.Trim() : null;
    string? responsavel = dados != null && dados.TryGetValue("responsavel", out var r) ? r.GetString()?.Trim() : null;
    string? origem = dados != null && dados.TryGetValue("origem", out var o) ? o.GetString()?.Trim() : null;

    if (string.IsNullOrWhiteSpace(codigo) || codigo.Length > 80 ||
        string.IsNullOrWhiteSpace(tipo) || tipo.Length > 80 ||
        string.IsNullOrWhiteSpace(prioridade) || prioridade.Length > 20 ||
        string.IsNullOrWhiteSpace(responsavel) || responsavel.Length > 120 ||
        string.IsNullOrWhiteSpace(origem) || origem.Length > 80)
        return Results.Json(new { success = false, erro = "Os dados obrigatórios do caso são inválidos ou estão incompletos." }, statusCode: 400);

    var criadoEm = Database.Agora();
    if (!Database.RegistarCasoFaceExpert(codigo, tipo, "Pendente", prioridade, responsavel, origem, criadoEm))
        return Results.Json(new { success = false, erro = "Já existe um caso com esse código." }, statusCode: 409);

    var usuario = UtilizadorAutenticado(ctx)!;
    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var username) ? username?.ToString() : null,
        "CASO_FACE_EXPERT_CRIADO",
        $"codigo={codigo}; origem={origem}");
    return Results.Json(new { success = true, codigo, estado = "Pendente", criadoEm }, statusCode: 201);
});

static string? CampoFormulario(IFormCollection form, string nome)
{
    if (!form.TryGetValue(nome, out var valor)) return null;
    var texto = valor.ToString();
    return string.IsNullOrWhiteSpace(texto) ? null : texto.Trim();
}

static double? NumeroFormulario(IFormCollection form, string nome)
{
    var texto = CampoFormulario(form, nome);
    return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out var numero)
        ? numero
        : null;
}

static bool IdOcorrenciaValido(string? id) =>
    !string.IsNullOrWhiteSpace(id) &&
    id.Length <= 100 &&
    id.All(c => char.IsLetterOrDigit(c) || c is '-' or '_' or '.');

static string ResolverPastaUploads(string? configurado)
{
    if (!string.IsNullOrWhiteSpace(configurado))
        return Path.GetFullPath(configurado);
    return Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Data", "ocorrencias"));
}

async Task<string> GuardarFotoOcorrencia(IFormFile foto, string id)
{
    var configurado = builder.Configuration["Mobile:UploadsPath"];
    var pasta = ResolverPastaUploads(configurado);
    Directory.CreateDirectory(pasta);

    var extensao = Path.GetExtension(foto.FileName);
    if (string.IsNullOrWhiteSpace(extensao)) extensao = ".jpg";
    if (extensao.Length > 10) extensao = ".jpg";
    var nomeFicheiro = $"{id}-{Guid.NewGuid():N}{extensao.ToLowerInvariant()}";
    var caminho = Path.Combine(pasta, nomeFicheiro);

    await using var stream = File.Create(caminho);
    await foto.CopyToAsync(stream);
    return caminho;
}

app.MapGet("/api/mobile/alertas", (HttpContext ctx, int? limite) =>
{
    var negado = ExigirNivel(ctx, 1, "CONSULTA_ALERTAS_MOBILE");
    if (negado != null) return negado;

    var usuario = UtilizadorAutenticado(ctx)!;
    var itens = Database.ListarAlertasMobile(limite ?? 50);
    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "CONSULTA_ALERTAS_MOBILE",
        $"total={itens.Count}");

    return Results.Json(new { success = true, total = itens.Count, alertas = itens });
});

app.MapGet("/api/mobile/ocorrencias", (HttpContext ctx, int? limite, int? offset) =>
{
    var negado = ExigirNivel(ctx, 1, "CONSULTA_OCORRENCIAS_MOBILE");
    if (negado != null) return negado;

    var usuario = UtilizadorAutenticado(ctx)!;
    var nivel = NivelUtilizador(usuario);
    var verTodas = nivel >= 3;
    var itens = Database.ListarOcorrenciasMobile(
        Convert.ToInt32(usuario["id"]), verTodas, limite ?? 50, offset ?? 0);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "CONSULTA_OCORRENCIAS_MOBILE",
        $"total={itens.Count}; verTodas={verTodas}");

    return Results.Json(new { success = true, total = itens.Count, verTodas, itens });
});

app.MapPost("/api/mobile/ocorrencias", async (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 2, "CRIAR_OCORRENCIA_MOBILE");
    if (negado != null) return negado;

    if (!ctx.Request.HasFormContentType)
        return Results.Json(new { success = false, erro = "Envie a ocorrência como multipart/form-data." }, statusCode: 400);

    var usuario = UtilizadorAutenticado(ctx)!;
    var form = await ctx.Request.ReadFormAsync();

    var id = CampoFormulario(form, "id");
    var tipo = CampoFormulario(form, "tipo");
    var titulo = CampoFormulario(form, "titulo");
    var numeroRegisto = CampoFormulario(form, "numeroRegisto");
    var unidade = CampoFormulario(form, "unidade");
    var observacoes = CampoFormulario(form, "observacoes");
    var prioridade = CampoFormulario(form, "prioridade") ?? "Normal";
    var criadoEm = CampoFormulario(form, "criadoEmDispositivo");

    if (!IdOcorrenciaValido(id))
        return Results.Json(new { success = false, erro = "Identificador de ocorrência inválido." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(titulo))
        return Results.Json(new { success = false, erro = "O título da ocorrência é obrigatório." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(observacoes))
        return Results.Json(new { success = false, erro = "As observações são obrigatórias." }, statusCode: 400);
    if (prioridade.Length > 20)
        return Results.Json(new { success = false, erro = "Prioridade inválida." }, statusCode: 400);

    var foto = form.Files.GetFile("foto") ?? form.Files.GetFile("imagem");
    string? fotoPath = null;
    string? fotoNome = null;
    long? fotoTamanho = null;

    if (foto != null && foto.Length > 0)
    {
        if (foto.Length > 15 * 1024 * 1024)
            return Results.Json(new { success = false, erro = "A fotografia excede o limite de 15 MB." }, statusCode: 400);

        fotoPath = await GuardarFotoOcorrencia(foto, id!);
        fotoNome = foto.FileName;
        fotoTamanho = foto.Length;
    }

    var (ocorrencia, duplicada) = Database.RegistarOcorrenciaMobile(
        id!, tipo, titulo, numeroRegisto, unidade, observacoes,
        NumeroFormulario(form, "latitude"), NumeroFormulario(form, "longitude"),
        NumeroFormulario(form, "precisaoMetros"), prioridade,
        fotoNome, fotoPath, fotoTamanho, criadoEm,
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var username) ? username?.ToString() : null,
        duplicada ? "OCORRENCIA_MOBILE_REENVIADA" : "OCORRENCIA_MOBILE_CRIADA",
        $"id={id}; nr={numeroRegisto}; prioridade={prioridade}; foto={(foto != null ? "sim" : "não")}");

    return Results.Json(new { success = true, duplicada, ocorrencia }, statusCode: duplicada ? 200 : 201);
});

app.MapGet("/api/mobile/ocorrencias/{id}", (HttpContext ctx, string id) =>
{
    var negado = ExigirNivel(ctx, 1, "CONSULTA_OCORRENCIA_MOBILE");
    if (negado != null) return negado;

    var usuario = UtilizadorAutenticado(ctx)!;
    var dados = Database.ObterOcorrenciaMobilePublica(id);
    if (dados == null)
        return Results.Json(new { success = false, erro = "Ocorrência não encontrada." }, statusCode: 404);

    if (dados.TryGetValue("ocorrencia", out var obj) && obj is Dictionary<string, object?> ocorrencia &&
        NivelUtilizador(usuario) < 3 &&
        (!ocorrencia.TryGetValue("usuario_id", out var uid) || Convert.ToInt32(uid) != Convert.ToInt32(usuario["id"])))
    {
        return Results.Json(new { success = false, erro = "Sem permissão para consultar esta ocorrência." }, statusCode: 403);
    }

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "CONSULTA_OCORRENCIA_MOBILE",
        $"id={id}");

    var resposta = new Dictionary<string, object?>(dados) { ["success"] = true };
    return Results.Json(resposta);
});

app.MapPost("/api/mobile/ocorrencias/{id}/estado", async (HttpContext ctx, string id) =>
{
    var negado = ExigirNivel(ctx, 3, "ALTERAR_ESTADO_OCORRENCIA_MOBILE");
    if (negado != null) return negado;

    Dictionary<string, JsonElement>? dados;
    try
    {
        dados = await JsonSerializer.DeserializeAsync<Dictionary<string, JsonElement>>(ctx.Request.Body);
    }
    catch
    {
        return Results.Json(new { success = false, erro = "Pedido inválido." }, statusCode: 400);
    }

    var status = dados != null && dados.TryGetValue("status", out var st) ? st.GetString() : null;
    var detalhe = dados != null && dados.TryGetValue("detalhe", out var dt) ? dt.GetString() : null;
    if (string.IsNullOrWhiteSpace(status))
        return Results.Json(new { success = false, erro = "O novo estado é obrigatório." }, statusCode: 400);

    var usuario = UtilizadorAutenticado(ctx)!;
    var ok = Database.AlterarEstadoOcorrenciaMobile(
        id, status.Trim(), Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        detalhe);

    if (!ok)
        return Results.Json(new { success = false, erro = "Ocorrência não encontrada ou estado inválido." }, statusCode: 404);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var username) ? username?.ToString() : null,
        "ALTERAR_ESTADO_OCORRENCIA_MOBILE",
        $"id={id}; status={status}");

    return Results.Json(new { success = true });
});

app.MapGet("/api/mobile/ocorrencias/{id}/foto", (HttpContext ctx, string id) =>
{
    var negado = ExigirNivel(ctx, 1, "CONSULTA_FOTO_OCORRENCIA_MOBILE");
    if (negado != null) return negado;

    var usuario = UtilizadorAutenticado(ctx)!;
    var dados = Database.ObterOcorrenciaMobilePublica(id);
    if (dados == null)
        return Results.Json(new { success = false, erro = "Ocorrência não encontrada." }, statusCode: 404);

    if (dados.TryGetValue("ocorrencia", out var obj) && obj is Dictionary<string, object?> ocorrencia &&
        NivelUtilizador(usuario) < 3 &&
        (!ocorrencia.TryGetValue("usuario_id", out var uid) || Convert.ToInt32(uid) != Convert.ToInt32(usuario["id"])))
    {
        return Results.Json(new { success = false, erro = "Sem permissão para consultar esta fotografia." }, statusCode: 403);
    }

    var caminho = Database.ObterCaminhoFotoOcorrencia(id);
    if (string.IsNullOrWhiteSpace(caminho) || !File.Exists(caminho))
        return Results.Json(new { success = false, erro = "Fotografia não disponível." }, statusCode: 404);

    var contentType = Path.GetExtension(caminho).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".webp" => "image/webp",
        ".gif" => "image/gif",
        ".bmp" => "image/bmp",
        _ => "image/jpeg"
    };

    return Results.File(caminho, contentType);
});

app.MapGet("/api/mobile/registos/{numeroRegisto}/estado", (HttpContext ctx, string numeroRegisto) =>
{
    var negado = ExigirNivel(ctx, 1, "CONSULTA_ESTADO_REGISTO_MOBILE");
    if (negado != null) return negado;

    var usuario = UtilizadorAutenticado(ctx)!;
    var estado = Database.ObterEstadoRegistoMobile(numeroRegisto);
    if (estado == null)
        return Results.Json(new { success = false, erro = "Registo não encontrado." }, statusCode: 404);

    Database.RegistarAuditoria(
        Convert.ToInt32(usuario["id"]),
        usuario.TryGetValue("username", out var un) ? un?.ToString() : null,
        "CONSULTA_ESTADO_REGISTO_MOBILE",
        $"numero_registo={numeroRegisto}");

    return Results.Json(new { success = true, estado });
});

// ---------------------------------------------------------------------
// Dashboard, fila operacional, relatórios, administração e tabelas de apoio
// ---------------------------------------------------------------------

static async Task<Dictionary<string, JsonElement>?> LerCorpo(HttpContext ctx)
{
    try
    {
        return await JsonSerializer.DeserializeAsync<Dictionary<string, JsonElement>>(ctx.Request.Body);
    }
    catch
    {
        return null;
    }
}

static string UsuarioAtual(HttpContext ctx, out int id)
{
    var u = UtilizadorAutenticado(ctx);
    id = u != null ? Convert.ToInt32(u["id"]) : 0;
    return u != null && u.TryGetValue("username", out var un) ? un?.ToString() ?? "" : "";
}

app.MapGet("/api/dashboard", (HttpContext ctx) =>
{
    if (UtilizadorAutenticado(ctx) == null) return NaoAutorizado();
    return Results.Json(new { success = true, dashboard = Database.ObterDashboard() });
});

app.MapGet("/api/fila", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "FILA_OPERACIONAL");
    if (negado != null) return negado;
    var username = UsuarioAtual(ctx, out var id);
    Database.RegistarAuditoria(id, username, "CONSULTA_FILA");
    return Results.Json(new { success = true, fila = Database.FilaOperacional() });
});

app.MapPost("/api/fila/{numeroRegisto}/estado", async (HttpContext ctx, string numeroRegisto) =>
{
    var negado = ExigirNivel(ctx, 4, "ALTERAR_ESTADO_FILA");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    var estado = dados != null && dados.TryGetValue("estado", out var st) ? st.GetString() : null;
    if (string.IsNullOrWhiteSpace(estado))
        return Results.Json(new { success = false, erro = "O novo estado é obrigatório." }, statusCode: 400);

    if (!Database.AlterarEstadoBoletim(numeroRegisto, estado))
        return Results.Json(new { success = false, erro = "Registo não encontrado ou estado inválido." }, statusCode: 404);

    var username = UsuarioAtual(ctx, out var id);
    Database.RegistarAuditoria(id, username, "ALTERAR_ESTADO_FILA", $"numero_registo={numeroRegisto}; estado={estado}");
    return Results.Json(new { success = true });
});

app.MapGet("/api/relatorios/resumo", (HttpContext ctx,
    string? de, string? ate, string? tipoRegisto, string? estado) =>
{
    var negado = ExigirNivel(ctx, 4, "RELATORIOS");
    if (negado != null) return negado;
    var username = UsuarioAtual(ctx, out var id);
    Database.RegistarAuditoria(id, username, "RELATORIOS",
        $"de={de} ate={ate} tipo={tipoRegisto} estado={estado}");
    return Results.Json(new
    {
        success = true,
        relatorio = Database.ResumoRelatorios(de, ate, tipoRegisto, estado)
    });
});

app.MapGet("/api/relatorios/exportar", (HttpContext ctx,
    string? de, string? ate, string? tipoRegisto, string? estado) =>
{
    var negado = ExigirNivel(ctx, 4, "EXPORTAR_RELATORIO");
    if (negado != null) return negado;
    var username = UsuarioAtual(ctx, out var id);
    Database.RegistarAuditoria(id, username, "EXPORTAR_RELATORIO",
        $"de={de} ate={ate} tipo={tipoRegisto} estado={estado}");

    var csv = Database.ExportarRelatoriosCsv(de, ate, tipoRegisto, estado);
    var nome = $"sibinac-relatorio-{DateTime.Now:yyyyMMdd-HHmmss}.csv";
    return Results.Json(new { success = true, csv, nome });
});

app.MapGet("/api/admin/usuarios", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_USUARIOS");
    if (negado != null) return negado;
    return Results.Json(new { success = true, usuarios = Database.ListarUsuarios() });
});

app.MapGet("/api/admin/grupos", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_GRUPOS");
    if (negado != null) return negado;
    return Results.Json(new { success = true, grupos = Database.ListarGrupos() });
});

app.MapGet("/api/admin/atividade", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_ATIVIDADE_RECENTE");
    if (negado != null) return negado;
    return Results.Json(new { success = true, atividade = Database.ListarAuditoriaRecente() });
});

app.MapGet("/api/admin/permissoes", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_PERMISSOES");
    if (negado != null) return negado;
    return Results.Json(new { success = true, permissoes = Database.ListarPermissoes() });
});

app.MapPost("/api/admin/grupos", async (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_CRIAR_GRUPO");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    var nome = dados != null && dados.TryGetValue("nome", out var n) && n.ValueKind == JsonValueKind.String
        ? n.GetString()?.Trim()
        : null;
    if (string.IsNullOrWhiteSpace(nome) || nome.Length > 100)
        return Results.Json(new { success = false, erro = "O nome do grupo é obrigatório e deve ter até 100 caracteres." }, statusCode: 400);

    if (dados == null ||
        !dados.TryGetValue("permissaoIds", out var permissoesElement) ||
        permissoesElement.ValueKind != JsonValueKind.Array)
        return Results.Json(new { success = false, erro = "Seleccione pelo menos uma permissão para o grupo." }, statusCode: 400);

    var idsPermissoes = new List<long>();
    foreach (var elemento in permissoesElement.EnumerateArray())
    {
        if (elemento.ValueKind != JsonValueKind.Number ||
            !elemento.TryGetInt64(out var permissaoId) ||
            permissaoId <= 0)
            return Results.Json(new { success = false, erro = "A lista contém uma permissão inválida." }, statusCode: 400);
        idsPermissoes.Add(permissaoId);
        if (idsPermissoes.Count > 5000)
            return Results.Json(new { success = false, erro = "O grupo excede o limite de permissões por pedido." }, statusCode: 400);
    }

    if (idsPermissoes.Count == 0)
        return Results.Json(new { success = false, erro = "Seleccione pelo menos uma permissão para o grupo." }, statusCode: 400);

    var cadastro = Database.CriarGrupo(nome, idsPermissoes);
    if (!cadastro.PermissoesValidas)
        return Results.Json(new { success = false, erro = "Uma ou mais permissões seleccionadas não existem." }, statusCode: 400);
    if (cadastro.Id == null)
        return Results.Json(new { success = false, erro = "Já existe um grupo com esse nome." }, statusCode: 409);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_CRIAR_GRUPO",
        $"grupo_id={cadastro.Id}; nome={nome}; quantidade_permissoes={idsPermissoes.Distinct().Count()}");
    return Results.Json(new { success = true, grupo = new { id = cadastro.Id, nome, quantidade_utilizadores = 0 } }, statusCode: 201);
});

app.MapGet("/api/admin/grupos/{id:long}/usuarios", (HttpContext ctx, long id) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_GRUPO_MEMBROS");
    if (negado != null) return negado;
    if (!Database.GrupoExiste(id))
        return Results.Json(new { success = false, erro = "Grupo não encontrado." }, statusCode: 404);
    return Results.Json(new { success = true, usuarioIds = Database.ListarUsuariosDoGrupo(id) });
});

app.MapPut("/api/admin/grupos/{id:long}/usuarios", async (HttpContext ctx, long id) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_ATUALIZAR_MEMBROS_GRUPO");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    if (dados == null ||
        !dados.TryGetValue("usuarioIds", out var usuariosElement) ||
        usuariosElement.ValueKind != JsonValueKind.Array)
        return Results.Json(new { success = false, erro = "A lista de utilizadores do grupo é inválida." }, statusCode: 400);

    var idsUsuarios = new List<long>();
    foreach (var elemento in usuariosElement.EnumerateArray())
    {
        if (elemento.ValueKind != JsonValueKind.Number ||
            !elemento.TryGetInt64(out var usuarioId) ||
            usuarioId <= 0)
            return Results.Json(new { success = false, erro = "A lista contém um identificador de utilizador inválido." }, statusCode: 400);
        idsUsuarios.Add(usuarioId);
        if (idsUsuarios.Count > 5000)
            return Results.Json(new { success = false, erro = "O grupo excede o limite de utilizadores por pedido." }, statusCode: 400);
    }

    var resultado = Database.AtualizarUsuariosDoGrupo(id, idsUsuarios);
    if (resultado == AtualizacaoMembrosGrupoResultado.GrupoNaoEncontrado)
        return Results.Json(new { success = false, erro = "Grupo não encontrado." }, statusCode: 404);
    if (resultado == AtualizacaoMembrosGrupoResultado.UsuarioNaoEncontrado)
        return Results.Json(new { success = false, erro = "Um ou mais utilizadores não foram encontrados." }, statusCode: 404);
    if (resultado == AtualizacaoMembrosGrupoResultado.UsuarioFicariaSemGrupo)
        return Results.Json(new { success = false, erro = "Cada utilizador deve continuar associado a pelo menos um grupo." }, statusCode: 400);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_ATUALIZAR_MEMBROS_GRUPO",
        $"grupo_id={id}; quantidade_utilizadores={idsUsuarios.Distinct().Count()}");
    return Results.Json(new { success = true });
});

app.MapPost("/api/admin/usuarios", async (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_CRIAR_USUARIO");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    var username = dados != null && dados.TryGetValue("username", out var u) ? u.GetString() : null;
    var password = dados != null && dados.TryGetValue("password", out var p) ? p.GetString() : null;
    var nome = dados != null && dados.TryGetValue("nome", out var n) ? n.GetString() : null;
    var perfil = dados != null && dados.TryGetValue("perfil", out var pe) ? pe.GetString() : null;
    var email = dados != null && dados.TryGetValue("email", out var e) ? e.GetString() : null;

    if (string.IsNullOrWhiteSpace(username) || username.Trim().Length > 50)
        return Results.Json(new { success = false, erro = "Nome de utilizador inválido." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(password) || password.Length is < 6 or > 128)
        return Results.Json(new { success = false, erro = "A palavra-passe deve ter entre 6 e 128 caracteres." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(nome) || nome.Trim().Length > 200)
        return Results.Json(new { success = false, erro = "O nome é obrigatório." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(perfil))
        return Results.Json(new { success = false, erro = "O perfil é obrigatório." }, statusCode: 400);

    var perfilNormalizado = perfil.Trim();
    if (!Database.ListarPerfisUsuario().Contains(perfilNormalizado, StringComparer.Ordinal))
        return Results.Json(new { success = false, erro = "O perfil informado não é permitido." }, statusCode: 400);
    if (!string.IsNullOrWhiteSpace(email) &&
        (email.Trim().Length > 320 || !new EmailAddressAttribute().IsValid(email.Trim())))
        return Results.Json(new { success = false, erro = "O e-mail informado é inválido." }, statusCode: 400);

    var criado = Database.CriarUsuario(
        username.Trim(), password, nome.Trim(), perfilNormalizado,
        string.IsNullOrWhiteSpace(email) ? null : email.Trim());
    if (criado == null)
        return Results.Json(new { success = false, erro = "Já existe um utilizador com esse nome." }, statusCode: 409);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_CRIAR_USUARIO",
        $"username={username.Trim()}; perfil={perfilNormalizado}");
    return Results.Json(new { success = true, usuario = criado }, statusCode: 201);
});

app.MapPut("/api/admin/usuarios/{id:int}", async (HttpContext ctx, int id) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_EDITAR_USUARIO");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    string? nome = dados != null && dados.TryGetValue("nome", out var n) ? n.GetString() : null;
    string? perfil = dados != null && dados.TryGetValue("perfil", out var p) ? p.GetString() : null;
    string? email = dados != null && dados.TryGetValue("email", out var e) ? e.GetString() : null;
    bool? ativo = null;
    if (dados != null && dados.TryGetValue("ativo", out var a) &&
        (a.ValueKind == JsonValueKind.True || a.ValueKind == JsonValueKind.False))
        ativo = a.GetBoolean();

    if (!Database.UtilizadorExiste(id))
        return Results.Json(new { success = false, erro = "Utilizador não encontrado." }, statusCode: 404);
    if (perfil != null &&
        !Database.ListarPerfisUsuario().Contains(perfil.Trim(), StringComparer.Ordinal))
        return Results.Json(new { success = false, erro = "O perfil informado não é permitido." }, statusCode: 400);

    if (!Database.AtualizarUsuario(id, nome, perfil, email, ativo))
        return Results.Json(new { success = false, erro = "Falha ao atualizar o utilizador." }, statusCode: 500);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_EDITAR_USUARIO",
        $"id={id}; nome={nome}; perfil={perfil}; ativo={ativo}");
    return Results.Json(new { success = true });
});

app.MapPost("/api/admin/usuarios/{id:int}/senha", async (HttpContext ctx, int id) =>
{
    var negado = ExigirNivel(ctx, 4, "ADMIN_REPOR_SENHA");
    if (negado != null) return negado;

    var dados = await LerCorpo(ctx);
    var password = dados != null && dados.TryGetValue("password", out var p) ? p.GetString() : null;
    if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
        return Results.Json(new { success = false, erro = "A palavra-passe deve ter pelo menos 6 caracteres." }, statusCode: 400);

    if (!Database.AtualizarUsuario(id, null, null, null, null) || !Database.AlterarSenhaUsuario(id, password))
        return Results.Json(new { success = false, erro = "Utilizador não encontrado." }, statusCode: 404);

    var quem = UsuarioAtual(ctx, out var idAdmin);
    Database.RegistarAuditoria(idAdmin, quem, "ADMIN_REPOR_SENHA", $"id={id}");
    return Results.Json(new { success = true });
});

app.MapGet("/api/tabelas", (HttpContext ctx) =>
{
    var negado = ExigirNivel(ctx, 4, "TABELAS_APOIO");
    if (negado != null) return negado;
    var usuario = UtilizadorAutenticado(ctx)!;
    return Results.Json(new { success = true, tabelas = Database.ListarTabelasApoio(NivelUtilizador(usuario)) });
});

app.MapGet("/api/tabelas/{tabela}", (HttpContext ctx, string tabela,
    int? limite, int? offset) =>
{
    var negado = ExigirNivel(ctx, 4, "TABELAS_APOIO");
    if (negado != null) return negado;
    var usuario = UtilizadorAutenticado(ctx)!;
    var nivel = NivelUtilizador(usuario);

    var dados = Database.ConsultarTabelaApoio(tabela, nivel, limite ?? 50, offset ?? 0);
    if (dados == null)
        return Results.Json(new { success = false, erro = "Tabela não disponível para o seu nível de acesso." }, statusCode: 404);
    return Results.Json(new { success = true, tabela = dados });
});

// ---------------------------------------------------------------------
// Perfil do próprio utilizador (dados, palavra-passe, actividade)
// ---------------------------------------------------------------------

app.MapGet("/api/perfil", (HttpContext ctx) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    var id = Convert.ToInt32(usuario["id"]);
    var dados = Database.ObterUtilizadorPorId(id);
    if (dados == null) return NaoAutorizado();
    return Results.Json(new
    {
        success = true,
        usuario = new
        {
            id = dados["id"],
            username = dados["username"],
            nome = dados["nome"],
            perfil = dados["perfil"],
            email = dados["email"],
            ativo = dados["ativo"],
            ultimo_acesso = dados["ultimo_acesso"],
            nivel = NivelUtilizador(usuario),
            nivelNome = NomeNivel(NivelUtilizador(usuario))
        }
    });
});

app.MapPut("/api/perfil", async (HttpContext ctx) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    var id = Convert.ToInt32(usuario["id"]);

    var dados = await LerCorpo(ctx);
    var nome = dados != null && dados.TryGetValue("nome", out var n) ? n.GetString() : null;
    var email = dados != null && dados.TryGetValue("email", out var e) ? e.GetString() : null;

    if (nome != null && string.IsNullOrWhiteSpace(nome))
        return Results.Json(new { success = false, erro = "O nome não pode ficar vazio." }, statusCode: 400);

    if (!Database.AtualizarUsuario(id, nome, null, email, null))
        return Results.Json(new { success = false, erro = "Falha ao atualizar o perfil." }, statusCode: 500);

    var username = UsuarioAtual(ctx, out _);
    Database.RegistarAuditoria(id, username, "PERFIL_ATUALIZADO", $"nome={nome}; email={email}");
    return Results.Json(new { success = true });
});

app.MapPost("/api/perfil/senha", async (HttpContext ctx) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    var id = Convert.ToInt32(usuario["id"]);

    var dados = await LerCorpo(ctx);
    var atual = dados != null && dados.TryGetValue("passwordAtual", out var pa) ? pa.GetString() : null;
    var nova = dados != null && dados.TryGetValue("passwordNova", out var pn) ? pn.GetString() : null;

    if (string.IsNullOrWhiteSpace(atual))
        return Results.Json(new { success = false, erro = "Introduza a palavra-passe actual." }, statusCode: 400);
    if (string.IsNullOrWhiteSpace(nova) || nova.Length < 6)
        return Results.Json(new { success = false, erro = "A nova palavra-passe deve ter pelo menos 6 caracteres." }, statusCode: 400);

    var resultado = Database.AlterarSenhaComValidacao(id, atual, nova);
    if (resultado == 0) return NaoAutorizado();
    if (resultado == 1)
        return Results.Json(new { success = false, erro = "A palavra-passe actual está incorreta." }, statusCode: 400);

    var username = UsuarioAtual(ctx, out _);
    Database.RegistarAuditoria(id, username, "PASSWORD_ALTERADA");
    return Results.Json(new { success = true });
});

app.MapGet("/api/perfil/atividade", (HttpContext ctx, int? limite) =>
{
    var usuario = UtilizadorAutenticado(ctx);
    if (usuario == null) return NaoAutorizado();
    var id = Convert.ToInt32(usuario["id"]);
    return Results.Json(new
    {
        success = true,
        atividade = Database.ListarAuditoriaUsuario(id, limite ?? 30)
    });
});

// ---------------------------------------------------------------------
// App Android — reporte de crashes
// ---------------------------------------------------------------------

app.MapPost("/api/mobile/crash", async (HttpContext ctx) =>
{
    Dictionary<string, JsonElement>? dados;
    try
    {
        dados = await JsonSerializer.DeserializeAsync<Dictionary<string, JsonElement>>(ctx.Request.Body);
    }
    catch
    {
        return Results.Json(new { success = false, erro = "Pedido inválido." }, statusCode: 400);
    }

    var relatorio = dados != null && dados.TryGetValue("relatorio", out var r) ? r.GetString() : null;
    if (string.IsNullOrWhiteSpace(relatorio))
        return Results.Json(new { success = false, erro = "Relatório vazio." }, statusCode: 400);

    var dispositivo = dados != null && dados.TryGetValue("dispositivo", out var d) ? d.GetString() : null;
    var utilizador = UtilizadorAutenticado(ctx);

    try
    {
        var configurado = builder.Configuration["Mobile:UploadsPath"];
        var pasta = ResolverPastaUploads(configurado);
        var logsDir = Path.Combine(pasta, "..", "logs");
        Directory.CreateDirectory(logsDir);
        var ficheiro = Path.Combine(logsDir, "crash_mobile.log");
        var nomeUtilizador = utilizador?.TryGetValue("username", out var un) == true
            ? un?.ToString()
            : "anon";
        var linha = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] user={nomeUtilizador} dev={dispositivo}\n{relatorio}\n\n";
        await File.AppendAllTextAsync(ficheiro, linha);
    }
    catch { /* reporte é best-effort */ }

    return Results.Json(new { success = true });
});

// ---------------------------------------------------------------------
// Portal web estatico (WebApp/dist) + fallback SPA
// Permite abrir o portal directamente pela ApiServer (ex.: http://127.0.0.1:5080/login)
// ---------------------------------------------------------------------
static string? ResolverWebDist(string contentRoot)
{
    var candidatos = new[]
    {
        Path.GetFullPath(Path.Combine(contentRoot, "..", "WebApp", "dist")),
        Path.GetFullPath(Path.Combine(contentRoot, "WebApp", "dist")),
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "WebApp", "dist")),
    };

    foreach (var c in candidatos)
    {
        if (File.Exists(Path.Combine(c, "index.html")))
            return c;
    }
    return null;
}

static string? ResolverWebRoot(string contentRoot)
{
    var candidatos = new[]
    {
        Path.GetFullPath(Path.Combine(contentRoot, "..", "WebApp")),
        Path.GetFullPath(Path.Combine(contentRoot, "WebApp")),
        Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "WebApp")),
    };

    foreach (var candidato in candidatos)
    {
        if (File.Exists(Path.Combine(candidato, "cad_usuario.html")))
            return candidato;
    }
    return null;
}

var webDist = ResolverWebDist(app.Environment.ContentRootPath);
if (!string.IsNullOrWhiteSpace(webDist))
{
    var fileProvider = new PhysicalFileProvider(webDist);
    app.UseDefaultFiles(new DefaultFilesOptions { FileProvider = fileProvider });
    app.UseStaticFiles(new StaticFileOptions { FileProvider = fileProvider });

    // Fallback SPA: qualquer rota nao-API devolve o index.html (React/PWA)
    app.MapFallback(async context =>
    {
        var path = context.Request.Path.Value ?? "";
        if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/desktop-api", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsJsonAsync(new { success = false, erro = "Endpoint nao encontrado." });
            return;
        }

        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.SendFileAsync(Path.Combine(webDist, "index.html"));
    });

    app.Logger.LogInformation("SIBINAC API - Portal web: {Path}", webDist);
}
else
{
    var webRoot = ResolverWebRoot(app.Environment.ContentRootPath);
    if (!string.IsNullOrWhiteSpace(webRoot))
    {
        var fileProvider = new PhysicalFileProvider(webRoot);
        var defaultFiles = new DefaultFilesOptions { FileProvider = fileProvider };
        defaultFiles.DefaultFileNames.Clear();
        defaultFiles.DefaultFileNames.Add("cad_usuario.html");
        app.UseDefaultFiles(defaultFiles);
        app.UseStaticFiles(new StaticFileOptions { FileProvider = fileProvider });
        app.Logger.LogInformation("SIBINAC API - Portal web HTML: {Path}", webRoot);
    }
    else
    {
        app.Logger.LogWarning(
            "SIBINAC API - Portal web nao encontrado. Esperado WebApp/dist ou WebApp/cad_usuario.html.");
    }
}

app.Run();