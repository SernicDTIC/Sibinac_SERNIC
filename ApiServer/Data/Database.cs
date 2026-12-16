using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.Sqlite;

namespace Sibinac.Api.Data
{
    /// <summary>
    /// Acesso à base de dados SQLite central do SIBINAC.
    /// O caminho pode ser definido em appsettings.json → Database:Path ou
    /// SIBINAC_DATABASE_PATH. No repositório, o padrão partilha a BD Debug
    /// do DesktopApp quando a solução está disponível.
    /// </summary>
    public static class Database
    {
        private static string? _dbPath;
        private static readonly object _lock = new object();
        private static bool _inicializado;

        public static string DbPath
        {
            get
            {
                if (_dbPath != null) return _dbPath;
                lock (_lock)
                {
                    if (_dbPath == null) _dbPath = ResolverCaminho();
                }
                return _dbPath;
            }
        }

        public static string ConnectionString => $"Data Source={DbPath};Foreign Keys=True;";

        private static string ResolverCaminho(string? configurado = null)
        {
            if (string.IsNullOrWhiteSpace(configurado))
                configurado = Environment.GetEnvironmentVariable("SIBINAC_DATABASE_PATH");

            if (!string.IsNullOrWhiteSpace(configurado))
            {
                var caminho = Path.IsPathRooted(configurado)
                    ? configurado
                    : Path.Combine(AppContext.BaseDirectory, configurado);
                return Path.GetFullPath(caminho);
            }

            string? caminhoDesktopDoRepositorio = null;
            var dir = new DirectoryInfo(AppContext.BaseDirectory);
            for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
            {
                var candidato = Path.Combine(dir.FullName,
                    "DesktopApp", "SibinacDesktop", "bin", "Debug", "Database", "sibinac.db");
                if (File.Exists(candidato))
                    return candidato;

                var projetoDesktop = Path.Combine(
                    dir.FullName, "DesktopApp", "SibinacDesktop", "SibinacDesktop.csproj");
                if (File.Exists(projetoDesktop))
                    caminhoDesktopDoRepositorio = candidato;
            }

            if (caminhoDesktopDoRepositorio != null)
                return caminhoDesktopDoRepositorio;

            // Fallback: BD própria da API
            var local = Path.Combine(AppContext.BaseDirectory, "Data", "sibinac.db");
            Directory.CreateDirectory(Path.GetDirectoryName(local)!);
            return local;
        }

        /// <summary>Define o caminho da BD (chamado no arranque com a config).</summary>
        public static void ConfigurarCaminho(string? configurado)
        {
            lock (_lock)
            {
                _dbPath = ResolverCaminho(configurado);
                _inicializado = false;
            }
        }

        public static void Inicializar()
        {
            lock (_lock)
            {
                if (_inicializado) return;

                Directory.CreateDirectory(Path.GetDirectoryName(DbPath)!);
                using var conn = Open();
                GarantirEsquema(conn);
                GarantirIdentificadorBaseDeDados(conn);
                SemearAdmin(conn);
                _inicializado = true;
            }
        }

        public static SqliteConnection Open()
        {
            var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static string ObterIdentificadorBaseDeDados()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT database_id FROM database_info WHERE id = 1;";
            return (string)cmd.ExecuteScalar()!;
        }

        private static void GarantirIdentificadorBaseDeDados(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT OR IGNORE INTO database_info (id, database_id)
                VALUES (1, @id);";
            cmd.Parameters.AddWithValue("@id", Guid.NewGuid().ToString("N"));
            cmd.ExecuteNonQuery();
        }

        private static void GarantirEsquema(SqliteConnection conn)
        {
            // Esquema partilhado com o DesktopApp; a base Android continua local/offline.
            Executar(conn, @"
                CREATE TABLE IF NOT EXISTS usuarios (
                    id            INTEGER PRIMARY KEY AUTOINCREMENT,
                    username      TEXT NOT NULL UNIQUE,
                    password_hash TEXT NOT NULL,
                    nome          TEXT NOT NULL,
                    perfil        TEXT NOT NULL DEFAULT 'Utilizador',
                    email         TEXT,
                    ativo         INTEGER NOT NULL DEFAULT 1,
                    ultimo_acesso TEXT
                );
                CREATE TABLE IF NOT EXISTS database_info (
                    id          INTEGER PRIMARY KEY CHECK (id = 1),
                    database_id TEXT NOT NULL UNIQUE
                );

                CREATE TABLE IF NOT EXISTS sessoes (
                    id          INTEGER PRIMARY KEY AUTOINCREMENT,
                    token       TEXT NOT NULL UNIQUE,
                    usuario_id  INTEGER NOT NULL REFERENCES usuarios(id),
                    criado_em   TEXT NOT NULL,
                    expira_em   TEXT NOT NULL,
                    autenticado INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_sessoes_token ON sessoes(token);

                CREATE TABLE IF NOT EXISTS pessoas (
                    id                  INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo      TEXT NOT NULL UNIQUE,
                    tipo_registo        TEXT,
                    procurado           TEXT,
                    nome_completo       TEXT,
                    alcunha             TEXT,
                    nome_pai            TEXT,
                    nome_mae            TEXT,
                    data_nascimento     TEXT,
                    numero_bi           TEXT,
                    naturalidade        TEXT,
                    nacionalidade       TEXT,
                    provincia           TEXT,
                    distrito            TEXT,
                    posto_administrativo TEXT,
                    localidade          TEXT,
                    residencia          TEXT,
                    estado_civil        TEXT,
                    sexo                TEXT,
                    numero_processo     TEXT,
                    numero_auto         TEXT,
                    capturado_em        TEXT NOT NULL,
                    operador_id         INTEGER REFERENCES usuarios(id)
                );
                CREATE INDEX IF NOT EXISTS idx_pessoas_registo ON pessoas(numero_registo);
                CREATE INDEX IF NOT EXISTS idx_pessoas_bi ON pessoas(numero_bi);
                CREATE INDEX IF NOT EXISTS idx_pessoas_nome ON pessoas(nome_completo);
                CREATE INDEX IF NOT EXISTS idx_pessoas_auto ON pessoas(numero_auto);

                CREATE TABLE IF NOT EXISTS boletins (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL UNIQUE REFERENCES pessoas(numero_registo),
                    boletim         TEXT,
                    impressoes      TEXT,
                    fonte           TEXT,
                    status          TEXT NOT NULL DEFAULT 'Em Captura',
                    capturado_em    TEXT NOT NULL,
                    submetido_em    TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_boletins_status ON boletins(status);

                CREATE TABLE IF NOT EXISTS imagens_boletim (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    slot            TEXT NOT NULL,
                    caminho_arquivo TEXT,
                    largura_px      INTEGER,
                    altura_px       INTEGER,
                    resolucao_ppi   TEXT,
                    tamanho_bytes   INTEGER,
                    metadata        TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_imagens_registo ON imagens_boletim(numero_registo);

                CREATE TABLE IF NOT EXISTS infracoes_registo (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    infracao        TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_infracoes_registro ON infracoes_registo(numero_registo);
                CREATE INDEX IF NOT EXISTS idx_infracoes_texto ON infracoes_registo(infracao);

                CREATE TABLE IF NOT EXISTS zonas_segmentacao (
                    id              INTEGER PRIMARY KEY AUTOINCREMENT,
                    numero_registo  TEXT NOT NULL REFERENCES pessoas(numero_registo),
                    codigo          TEXT NOT NULL,
                    x               REAL NOT NULL,
                    y               REAL NOT NULL,
                    largura         REAL NOT NULL,
                    altura          REAL NOT NULL,
                    selecionada     INTEGER NOT NULL DEFAULT 0,
                    ordem           INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_zonas_registo ON zonas_segmentacao(numero_registo);

                CREATE TABLE IF NOT EXISTS parametros_pesquisa (
                    numero_registo  TEXT PRIMARY KEY REFERENCES pessoas(numero_registo),
                    adicionar_ulf   TEXT,
                    isencoes        TEXT,
                    bases_pesquisa  TEXT,
                    workflow        TEXT,
                    submetido_em    TEXT
                );
                CREATE TABLE IF NOT EXISTS analises_pericia (
                    numero_registo TEXT PRIMARY KEY REFERENCES pessoas(numero_registo),
                    estado         TEXT NOT NULL,
                    perito         TEXT,
                    observacoes    TEXT,
                    concluido_em   TEXT
                );
                CREATE INDEX IF NOT EXISTS idx_analises_pericia_estado ON analises_pericia(estado);
                CREATE TABLE IF NOT EXISTS face_expert_casos (
                    codigo       TEXT PRIMARY KEY,
                    tipo         TEXT NOT NULL,
                    estado       TEXT NOT NULL,
                    prioridade   TEXT NOT NULL,
                    responsavel  TEXT NOT NULL,
                    origem       TEXT NOT NULL,
                    criado_em    TEXT NOT NULL,
                    identidades  INTEGER NOT NULL DEFAULT 0
                );
                CREATE INDEX IF NOT EXISTS idx_face_expert_casos_estado
                    ON face_expert_casos(estado);

                -- Ocorrências/pre-registos recolhidos em campo pela app Android.
                CREATE TABLE IF NOT EXISTS ocorrencias (
                    id                      TEXT PRIMARY KEY,
                    tipo                    TEXT,
                    titulo                  TEXT,
                    numero_registo          TEXT,
                    unidade                 TEXT,
                    observacoes             TEXT,
                    latitude                REAL,
                    longitude               REAL,
                    precisao_metros          REAL,
                    prioridade              TEXT NOT NULL DEFAULT 'Normal',
                    foto_nome               TEXT,
                    foto_path               TEXT,
                    foto_tamanho_bytes      INTEGER,
                    status                  TEXT NOT NULL DEFAULT 'Pendente de Revisão',
                    usuario_id              INTEGER REFERENCES usuarios(id),
                    username                TEXT,
                    criado_em_dispositivo   TEXT,
                    recebido_em             TEXT NOT NULL,
                    atualizado_em           TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_status ON ocorrencias(status);
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_usuario ON ocorrencias(usuario_id);
                CREATE INDEX IF NOT EXISTS idx_ocorrencias_registo ON ocorrencias(numero_registo);

                CREATE TABLE IF NOT EXISTS ocorrencia_eventos (
                    id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    ocorrencia_id TEXT NOT NULL REFERENCES ocorrencias(id),
                    status       TEXT NOT NULL,
                    detalhe      TEXT,
                    usuario_id   INTEGER REFERENCES usuarios(id),
                    username     TEXT,
                    criado_em    TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_ocorrencia_eventos_ocorrencia ON ocorrencia_eventos(ocorrencia_id);

                -- Trilha de auditoria (consultas, alterações, submissões)
                CREATE TABLE IF NOT EXISTS audit_log (
                    id           INTEGER PRIMARY KEY AUTOINCREMENT,
                    usuario_id   INTEGER REFERENCES usuarios(id),
                    username     TEXT,
                    acao         TEXT NOT NULL,
                    detalhe      TEXT,
                    criado_em    TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS idx_audit_usuario ON audit_log(usuario_id);
                CREATE INDEX IF NOT EXISTS idx_audit_data ON audit_log(criado_em);
            ");
        }

        private static void SemearAdmin(SqliteConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM usuarios;";
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0) return;

            cmd.CommandText = @"
                INSERT OR IGNORE INTO usuarios (username, password_hash, nome, perfil, email)
                VALUES (@u, @h, @n, @p, @e);";
            cmd.Parameters.AddWithValue("@u", "admin");
            cmd.Parameters.AddWithValue("@h", HashPassword("Sibinac@2026"));
            cmd.Parameters.AddWithValue("@n", "Administrador do Sistema");
            cmd.Parameters.AddWithValue("@p", "SuperAdmin");
            cmd.Parameters.AddWithValue("@e", "admin@sernic.gov.mz");
            cmd.ExecuteNonQuery();
        }

        // ------------------------------------------------------------------
        // Utilizadores / sessões
        // ------------------------------------------------------------------

        public static Dictionary<string, object?>? ValidarCredenciais(string? username, string? password)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, username, password_hash, nome, perfil, email, ativo
                FROM usuarios WHERE username = @u;";
            cmd.Parameters.AddWithValue("@u", (username ?? "").Trim());

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            if (Convert.ToInt32(reader["ativo"]) != 1) return null;
            if (HashPassword(password ?? "") != reader["password_hash"].ToString()) return null;

            var usuario = LinhaParaDicionario(reader);
            AtualizarUltimoAcesso(conn, Convert.ToInt32(usuario["id"]));
            return usuario;
        }

        public static void RegistarSessao(int usuarioId, string token, int validadeMinutos = 480)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO sessoes (token, usuario_id, criado_em, expira_em, autenticado)
                VALUES (@t, @u, @c, @e, 1);";
            cmd.Parameters.AddWithValue("@t", token);
            cmd.Parameters.AddWithValue("@u", usuarioId);
            cmd.Parameters.AddWithValue("@c", Agora());
            cmd.Parameters.AddWithValue("@e", DateTime.Now.AddMinutes(validadeMinutos).ToString("yyyy-MM-dd HH:mm:ss"));
            cmd.ExecuteNonQuery();
        }

        public static Dictionary<string, object?>? ObterUtilizadorPorToken(string? token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT u.id, u.username, u.nome, u.perfil, u.email, u.ativo
                FROM sessoes s JOIN usuarios u ON u.id = s.usuario_id
                WHERE s.token = @t AND s.expira_em > @agora AND s.autenticado = 1
                  AND u.ativo = 1;";
            cmd.Parameters.AddWithValue("@t", token);
            cmd.Parameters.AddWithValue("@agora", Agora());

            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        public static void InvalidarSessao(string token)
        {
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM sessoes WHERE token = @t;";
            cmd.Parameters.AddWithValue("@t", token);
            cmd.ExecuteNonQuery();
        }

        public static void RegistarAuditoria(int? usuarioId, string? username, string acao, string? detalhe = null)
        {
            try
            {
                using var conn = Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO audit_log (usuario_id, username, acao, detalhe, criado_em)
                    VALUES (@u, @n, @a, @d, @c);";
                cmd.Parameters.AddWithValue("@u", (object?)usuarioId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@n", (object?)username ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@a", acao);
                cmd.Parameters.AddWithValue("@d", (object?)detalhe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@c", Agora());
                cmd.ExecuteNonQuery();
            }
            catch { /* auditoria nunca deve falhar o pedido */ }
        }

        // ------------------------------------------------------------------
        // Pesquisa e detalhe de registos
        // ------------------------------------------------------------------

        /// <summary>Pesquisa multi-critério sobre pessoas + boletins.</summary>
        public static (List<Dictionary<string, object?>> itens, int total) PesquisarRegistos(
            string? numeroRegisto, string? numeroBI, string? nome, string? numeroAuto,
            string? numeroProcesso, string? tipoRegisto, string? infracao, string? estado,
            int limite, int offset)
        {
            Inicializar();
            using var conn = Open();

            var where = new List<string> { "1=1" };
            var parametros = new List<(string nome, object? valor)>();

            void Like(string coluna, string? valor, string paramNome)
            {
                if (string.IsNullOrWhiteSpace(valor)) return;
                where.Add($"{coluna} LIKE @{paramNome}");
                parametros.Add((paramNome, "%" + valor.Trim() + "%"));
            }

            Like("p.numero_registo", numeroRegisto, "nr");
            Like("p.numero_bi", numeroBI, "bi");
            if (!string.IsNullOrWhiteSpace(nome))
            {
                where.Add("(p.nome_completo LIKE @nome OR p.alcunha LIKE @nome)");
                parametros.Add(("nome", "%" + nome.Trim() + "%"));
            }
            Like("p.numero_auto", numeroAuto, "nauto");
            Like("p.numero_processo", numeroProcesso, "nproc");
            Like("p.tipo_registo", tipoRegisto, "tr");
            if (!string.IsNullOrWhiteSpace(infracao))
            {
                where.Add(@"EXISTS (SELECT 1 FROM infracoes_registo i
                            WHERE i.numero_registo = p.numero_registo
                              AND i.infracao LIKE @infr)");
                parametros.Add(("infr", "%" + infracao.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(estado))
            {
                where.Add("COALESCE(b.status, 'Em Captura') = @estado");
                parametros.Add(("estado", estado.Trim()));
            }

            var clausulaWhere = string.Join(" AND ", where);
            var from = @"
                FROM pessoas p
                LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                LEFT JOIN usuarios u ON u.id = p.operador_id";

            int total;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT COUNT(*) {from} WHERE {clausulaWhere};";
                foreach (var (n, v) in parametros) cmd.Parameters.AddWithValue("@" + n, v ?? DBNull.Value);
                total = Convert.ToInt32(cmd.ExecuteScalar());
            }

            var itens = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $@"
                    SELECT p.numero_registo, p.tipo_registo, p.procurado,
                           p.nome_completo, p.alcunha, p.numero_bi, p.sexo,
                           p.provincia, p.numero_auto, p.numero_processo,
                           p.capturado_em,
                           COALESCE(b.status, 'Em Captura') AS estado,
                           b.submetido_em,
                           u.nome AS operador
                    {from}
                    WHERE {clausulaWhere}
                    ORDER BY p.capturado_em DESC
                    LIMIT @limite OFFSET @offset;";
                foreach (var (n, v) in parametros) cmd.Parameters.AddWithValue("@" + n, v ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@limite", limite);
                cmd.Parameters.AddWithValue("@offset", offset);

                using var reader = cmd.ExecuteReader();
                while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            }

            return (itens, total);
        }

        /// <summary>Tipos de registo existentes (para filtros do portal).</summary>
        public static List<string> TiposRegisto()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT DISTINCT tipo_registo FROM pessoas
                WHERE tipo_registo IS NOT NULL AND tipo_registo <> ''
                ORDER BY tipo_registo;";
            var lista = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(reader.GetString(0));
            return lista;
        }

        /// <summary>Infrações mais frequentes (para filtros do portal).</summary>
        public static List<string> Infracoes()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT infracao, COUNT(*) AS total FROM infracoes_registo
                GROUP BY infracao ORDER BY total DESC LIMIT 100;";
            var lista = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(reader.GetString(0));
            return lista;
        }

        /// <summary>Ficha detalhada de um registo.</summary>
        public static Dictionary<string, object?>? ObterRegistoDetalhe(string numeroRegisto)
        {
            Inicializar();
            using var conn = Open();

            Dictionary<string, object?>? pessoa;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM pessoas WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                pessoa = reader.Read() ? LinhaParaDicionario(reader) : null;
            }
            if (pessoa == null) return null;

            var resultado = new Dictionary<string, object?>
            {
                ["pessoa"] = pessoa,
                ["boletim"] = (Dictionary<string, object?>?)null,
                ["operador"] = (Dictionary<string, object?>?)null,
                ["infracoes"] = new List<string>(),
                ["zonas"] = new List<Dictionary<string, object?>>(),
                ["parametros"] = (Dictionary<string, object?>?)null,
                ["imagens"] = new List<Dictionary<string, object?>>()
            };

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM boletins WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                if (reader.Read()) resultado["boletim"] = LinhaParaDicionario(reader);
            }

            if (pessoa.TryGetValue("operador_id", out var opId) && opId != null)
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = "SELECT id, username, nome, perfil FROM usuarios WHERE id = @id;";
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(opId));
                using var reader = cmd.ExecuteReader();
                if (reader.Read()) resultado["operador"] = LinhaParaDicionario(reader);
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT infracao FROM infracoes_registo WHERE numero_registo = @nr ORDER BY infracao;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                var infracoes = (List<string>)resultado["infracoes"]!;
                while (reader.Read()) infracoes.Add(reader.GetString(0));
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT codigo, x, y, largura, altura, selecionada, ordem
                                    FROM zonas_segmentacao WHERE numero_registo = @nr ORDER BY ordem;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                var zonas = (List<Dictionary<string, object?>>)resultado["zonas"]!;
                while (reader.Read()) zonas.Add(LinhaParaDicionario(reader));
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM parametros_pesquisa WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                if (reader.Read()) resultado["parametros"] = LinhaParaDicionario(reader);
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"SELECT slot, caminho_arquivo, largura_px, altura_px,
                                           resolucao_ppi, tamanho_bytes, metadata
                                    FROM imagens_boletim WHERE numero_registo = @nr ORDER BY slot;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                var imagens = (List<Dictionary<string, object?>>)resultado["imagens"]!;
                while (reader.Read()) imagens.Add(LinhaParaDicionario(reader));
            }

            return resultado;
        }

        /// <summary>Devolve o caminho do ficheiro de imagem de um slot, ou null.</summary>
        public static string? ObterCaminhoImagem(string numeroRegisto, string slot)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT caminho_arquivo FROM imagens_boletim WHERE numero_registo = @nr AND slot = @slot LIMIT 1;";
            cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
            cmd.Parameters.AddWithValue("@slot", slot.Trim());
            var valor = cmd.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? null : valor.ToString();
        }

        // ------------------------------------------------------------------
        // Ocorrências mobile e alertas operacionais
        // ------------------------------------------------------------------

        public static readonly string[] EstadosOcorrencia =
        {
            "Pendente de Revisão", "Em Revisão", "Em Tratamento", "Resolvido", "Arquivado"
        };

        /// <summary>Regista uma ocorrência enviada pela app Android. Idempotente por id.</summary>
        public static (Dictionary<string, object?> Ocorrencia, bool Duplicada) RegistarOcorrenciaMobile(
            string id, string? tipo, string? titulo, string? numeroRegisto, string? unidade,
            string? observacoes, double? latitude, double? longitude, double? precisaoMetros,
            string? prioridade, string? fotoNome, string? fotoPath, long? fotoTamanhoBytes,
            string? criadoEmDispositivo, int usuarioId, string? username)
        {
            Inicializar();
            using var conn = Open();

            var agora = Agora();
            using (var tx = conn.BeginTransaction())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO ocorrencias
                        (id, tipo, titulo, numero_registo, unidade, observacoes,
                         latitude, longitude, precisao_metros, prioridade,
                         foto_nome, foto_path, foto_tamanho_bytes, status,
                         usuario_id, username, criado_em_dispositivo,
                         recebido_em, atualizado_em)
                        VALUES
                        (@id, @tipo, @titulo, @nr, @unidade, @obs,
                         @lat, @lon, @prec, @prio,
                         @fotoNome, @fotoPath, @fotoBytes, 'Pendente de Revisão',
                         @uid, @username, @criado, @agora, @agora)
                        ON CONFLICT(id) DO NOTHING;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@tipo", (object?)tipo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@titulo", (object?)titulo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@nr", (object?)numeroRegisto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unidade", (object?)unidade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@obs", (object?)observacoes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lat", (object?)latitude ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@lon", (object?)longitude ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@prec", (object?)precisaoMetros ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@prio", string.IsNullOrWhiteSpace(prioridade) ? "Normal" : prioridade.Trim());
                    cmd.Parameters.AddWithValue("@fotoNome", (object?)fotoNome ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fotoPath", (object?)fotoPath ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@fotoBytes", (object?)fotoTamanhoBytes ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@uid", usuarioId);
                    cmd.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@criado", (object?)criadoEmDispositivo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@agora", agora);
                    if (cmd.ExecuteNonQuery() == 0)
                    {
                        tx.Rollback();
                        var existente = ObterOcorrenciaMobile(conn, id);
                        return (existente ?? new Dictionary<string, object?> { ["id"] = id }, true);
                    }

                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO ocorrencia_eventos
                        (ocorrencia_id, status, detalhe, usuario_id, username, criado_em)
                        VALUES (@id, 'Pendente de Revisão', 'Ocorrência recebida da app Android.', @uid, @username, @agora);";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@uid", usuarioId);
                    cmd.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@agora", agora);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }

            var gravada = ObterOcorrenciaMobile(conn, id) ?? new Dictionary<string, object?> { ["id"] = id };
            return (gravada, false);
        }

        private static Dictionary<string, object?>? ObterOcorrenciaMobile(SqliteConnection conn, string id)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT o.*, u.nome AS operador_nome
                FROM ocorrencias o
                LEFT JOIN usuarios u ON u.id = o.usuario_id
                WHERE o.id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        public static List<Dictionary<string, object?>> ListarOcorrenciasMobile(
            int? usuarioId, bool verTodas, int limite, int offset)
        {
            Inicializar();
            using var conn = Open();
            var where = verTodas ? "1=1" : "o.usuario_id = @uid";
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
                SELECT o.*, u.nome AS operador_nome
                FROM ocorrencias o
                LEFT JOIN usuarios u ON u.id = o.usuario_id
                WHERE {where}
                ORDER BY COALESCE(o.atualizado_em, o.recebido_em) DESC
                LIMIT @limite OFFSET @offset;";
            if (!verTodas) cmd.Parameters.AddWithValue("@uid", usuarioId ?? -1);
            cmd.Parameters.AddWithValue("@limite", Math.Clamp(limite, 1, 200));
            cmd.Parameters.AddWithValue("@offset", Math.Max(offset, 0));

            var itens = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            return itens;
        }

        public static Dictionary<string, object?>? ObterOcorrenciaMobilePublica(string id)
        {
            Inicializar();
            using var conn = Open();
            var ocorrencia = ObterOcorrenciaMobile(conn, id);
            if (ocorrencia == null) return null;

            var eventos = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT e.*, u.nome AS operador_nome
                    FROM ocorrencia_eventos e
                    LEFT JOIN usuarios u ON u.id = e.usuario_id
                    WHERE e.ocorrencia_id = @id
                    ORDER BY e.criado_em DESC;";
                cmd.Parameters.AddWithValue("@id", id);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) eventos.Add(LinhaParaDicionario(reader));
            }

            return new Dictionary<string, object?>
            {
                ["ocorrencia"] = ocorrencia,
                ["eventos"] = eventos
            };
        }

        public static bool AlterarEstadoOcorrenciaMobile(
            string id, string novoStatus, int usuarioId, string? username, string? detalhe)
        {
            if (!EstadosOcorrencia.Contains(novoStatus, StringComparer.OrdinalIgnoreCase))
                return false;

            Inicializar();
            using var conn = Open();
            var agora = Agora();
            using var tx = conn.BeginTransaction();

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE ocorrencias SET status = @status, atualizado_em = @agora WHERE id = @id;";
                cmd.Parameters.AddWithValue("@status", novoStatus);
                cmd.Parameters.AddWithValue("@agora", agora);
                cmd.Parameters.AddWithValue("@id", id);
                if (cmd.ExecuteNonQuery() == 0)
                {
                    tx.Rollback();
                    return false;
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO ocorrencia_eventos
                    (ocorrencia_id, status, detalhe, usuario_id, username, criado_em)
                    VALUES (@id, @status, @detalhe, @uid, @username, @agora);";
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@status", novoStatus);
                cmd.Parameters.AddWithValue("@detalhe", (object?)detalhe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@uid", usuarioId);
                cmd.Parameters.AddWithValue("@username", (object?)username ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@agora", agora);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            return true;
        }

        public static string? ObterCaminhoFotoOcorrencia(string id)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT foto_path FROM ocorrencias WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            var valor = cmd.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? null : valor.ToString();
        }

        /// <summary>Alertas críticos: procurados recentes e ocorrências mobile prioritárias pendentes.</summary>
        public static List<Dictionary<string, object?>> ListarAlertasMobile(int limite)
        {
            Inicializar();
            using var conn = Open();
            var alertas = new List<Dictionary<string, object?>>();
            var lim = Math.Clamp(limite, 1, 100);

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 'INDIVIDUO_PROCURADO' AS tipo_alerta, 'Critica' AS severidade,
                           p.numero_registo AS referencia, p.nome_completo AS titulo,
                           p.numero_bi AS subtitulo, p.capturado_em AS criado_em,
                           '/api/registos/' || p.numero_registo AS link
                    FROM pessoas p
                    WHERE UPPER(COALESCE(p.procurado, '')) = 'SIM'
                    ORDER BY p.capturado_em DESC
                    LIMIT @limite;";
                cmd.Parameters.AddWithValue("@limite", lim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) alertas.Add(LinhaParaDicionario(reader));
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 'OCORRENCIA_PRIORITARIA' AS tipo_alerta,
                           CASE WHEN UPPER(COALESCE(o.prioridade,'')) IN ('CRITICA','CRÍTICA') THEN 'Critica'
                                WHEN UPPER(COALESCE(o.prioridade,'')) = 'ALTA' THEN 'Alta'
                                ELSE 'Normal' END AS severidade,
                           o.id AS referencia, COALESCE(o.titulo, o.tipo, 'Ocorrência') AS titulo,
                           COALESCE(o.unidade, o.username) AS subtitulo,
                           o.recebido_em AS criado_em,
                           '/api/mobile/ocorrencias/' || o.id AS link
                    FROM ocorrencias o
                    WHERE o.status NOT IN ('Resolvido', 'Arquivado')
                      AND UPPER(COALESCE(o.prioridade,'')) IN ('ALTA', 'CRITICA', 'CRÍTICA')
                    ORDER BY o.recebido_em DESC
                    LIMIT @limite;";
                cmd.Parameters.AddWithValue("@limite", lim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) alertas.Add(LinhaParaDicionario(reader));
            }

            return alertas
                .OrderByDescending(a => a.TryGetValue("severidade", out var s) && s?.ToString() == "Critica" ? 2 : 1)
                .ThenByDescending(a => a.TryGetValue("criado_em", out var c) ? c?.ToString() : null)
                .Take(lim)
                .ToList();
        }

        /// <summary>Estado operacional de um registo para acompanhamento mobile.</summary>
        public static Dictionary<string, object?>? ObterEstadoRegistoMobile(string numeroRegisto)
        {
            Inicializar();
            using var conn = Open();

            Dictionary<string, object?>? pessoa;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT numero_registo, nome_completo, alcunha, numero_bi, procurado, capturado_em FROM pessoas WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                pessoa = reader.Read() ? LinhaParaDicionario(reader) : null;
            }
            if (pessoa == null) return null;

            Dictionary<string, object?>? boletim;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT status, fonte, capturado_em, submetido_em FROM boletins WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                boletim = reader.Read() ? LinhaParaDicionario(reader) : null;
            }

            var ocorrencias = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id, tipo, titulo, unidade, prioridade, status, criado_em_dispositivo, recebido_em, atualizado_em
                    FROM ocorrencias WHERE numero_registo = @nr
                    ORDER BY recebido_em DESC;";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) ocorrencias.Add(LinhaParaDicionario(reader));
            }

            return new Dictionary<string, object?>
            {
                ["pessoa"] = pessoa,
                ["boletim"] = boletim,
                ["estado"] = boletim?.TryGetValue("status", out var st) == true ? st : "Em Captura",
                ["ocorrencias"] = ocorrencias
            };
        }

        // ------------------------------------------------------------------
        // Dashboard, fila operacional, relatórios, administração e tabelas
        // ------------------------------------------------------------------

        public static readonly string[] EstadosBoletim =
        {
            "Em Captura", "Segmentado", "Aguarda Pesquisa/ULF", "Submetido", "Falhou"
        };

        private static object? Escalar(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            var valor = cmd.ExecuteScalar();
            return valor == null || valor == DBNull.Value ? null : valor;
        }

        private static long ContarRegistos(SqliteConnection conn, string where = "1=1") =>
            Convert.ToInt64(Escalar(conn,
                $"SELECT COUNT(*) FROM pessoas p LEFT JOIN boletins b ON b.numero_registo = p.numero_registo WHERE {where}") ?? 0);

        private static List<Dictionary<string, object?>> Consultar(SqliteConnection conn, string sql)
        {
            var itens = new List<Dictionary<string, object?>>();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            return itens;
        }

        /// <summary>Indicadores do painel principal do portal.</summary>
        public static Dictionary<string, object?> ObterDashboard()
        {
            Inicializar();
            using var conn = Open();

            var dados = new Dictionary<string, object?>
            {
                ["totais"] = new Dictionary<string, object?>
                {
                    ["registos"] = ContarRegistos(conn),
                    ["hoje"] = ContarRegistos(conn, "p.capturado_em >= date('now','localtime')"),
                    ["ultimos7dias"] = ContarRegistos(conn, "p.capturado_em >= datetime('now','localtime','-7 days')"),
                    ["procurados"] = ContarRegistos(conn, "UPPER(COALESCE(p.procurado,'')) = 'SIM'"),
                    ["emCaptura"] = ContarRegistos(conn, "COALESCE(b.status,'Em Captura') = 'Em Captura'"),
                    ["submetidos"] = ContarRegistos(conn, "b.status = 'Submetido'"),
                    ["falhados"] = ContarRegistos(conn, "b.status = 'Falhou'"),
                    ["ocorrenciasPendentes"] = Convert.ToInt64(Escalar(conn,
                        "SELECT COUNT(*) FROM ocorrencias WHERE status NOT IN ('Resolvido','Arquivado')") ?? 0),
                    ["utilizadoresAtivos"] = Convert.ToInt64(Escalar(conn,
                        "SELECT COUNT(*) FROM usuarios WHERE ativo = 1") ?? 0)
                },
                ["porEstado"] = Consultar(conn, @"
                    SELECT COALESCE(b.status,'Em Captura') AS estado, COUNT(*) AS total
                    FROM pessoas p LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                    GROUP BY estado ORDER BY total DESC;"),
                ["porTipo"] = Consultar(conn, @"
                    SELECT COALESCE(NULLIF(TRIM(p.tipo_registo),''),'(Sem tipo)') AS tipo, COUNT(*) AS total
                    FROM pessoas p GROUP BY tipo ORDER BY total DESC LIMIT 10;"),
                ["capturasPorDia"] = Consultar(conn, @"
                    SELECT substr(p.capturado_em,1,10) AS dia, COUNT(*) AS total
                    FROM pessoas p
                    WHERE p.capturado_em >= datetime('now','localtime','-13 days')
                    GROUP BY dia ORDER BY dia;"),
                ["ultimosRegistos"] = PesquisarRegistos(null, null, null, null, null, null, null, null, 8, 0).itens,
                ["alertas"] = ListarAlertasMobile(10),
                ["atividade"] = Consultar(conn,
                    "SELECT username, acao, detalhe, criado_em FROM audit_log ORDER BY id DESC LIMIT 8;")
            };
            return dados;
        }

        /// <summary>Fila operacional: boletins por tratar + ocorrências mobile pendentes.</summary>
        public static Dictionary<string, object?> FilaOperacional()
        {
            Inicializar();
            using var conn = Open();

            var registos = Consultar(conn, @"
                SELECT p.numero_registo, p.nome_completo, p.alcunha, p.numero_bi,
                       p.tipo_registo, p.procurado, p.capturado_em,
                       COALESCE(b.status,'Em Captura') AS estado, u.nome AS operador
                FROM pessoas p
                LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                LEFT JOIN usuarios u ON u.id = p.operador_id
                WHERE COALESCE(b.status,'Em Captura') <> 'Submetido'
                ORDER BY p.capturado_em ASC
                LIMIT 200;");

            var porEstado = Consultar(conn, @"
                SELECT COALESCE(b.status,'Em Captura') AS estado, COUNT(*) AS total
                FROM pessoas p LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                WHERE COALESCE(b.status,'Em Captura') <> 'Submetido'
                GROUP BY estado ORDER BY total DESC;");

            var ocorrencias = Consultar(conn, @"
                SELECT id, tipo, titulo, numero_registo, unidade, prioridade,
                       status, username, recebido_em
                FROM ocorrencias
                WHERE status NOT IN ('Resolvido','Arquivado')
                ORDER BY recebido_em DESC
                LIMIT 100;");

            return new Dictionary<string, object?>
            {
                ["registos"] = registos,
                ["porEstado"] = porEstado,
                ["ocorrencias"] = ocorrencias
            };
        }

        /// <summary>Atualiza o estado de um boletim (cria o boletim se não existir).</summary>
        public static bool AlterarEstadoBoletim(string numeroRegisto, string novoEstado)
        {
            var estado = EstadosBoletim.FirstOrDefault(e =>
                string.Equals(e, novoEstado, StringComparison.OrdinalIgnoreCase));
            if (estado == null || string.IsNullOrWhiteSpace(numeroRegisto)) return false;

            Inicializar();
            using var conn = Open();
            var agora = Agora();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE boletins SET status = @s,
                        submetido_em = CASE WHEN @s = 'Submetido' THEN COALESCE(submetido_em, @a) ELSE submetido_em END
                    WHERE numero_registo = @nr;";
                cmd.Parameters.AddWithValue("@s", estado);
                cmd.Parameters.AddWithValue("@a", agora);
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                if (cmd.ExecuteNonQuery() > 0) return true;
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO boletins (numero_registo, status, capturado_em, submetido_em)
                    VALUES (@nr, @s, @a, CASE WHEN @s = 'Submetido' THEN @a ELSE NULL END);";
                cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                cmd.Parameters.AddWithValue("@s", estado);
                cmd.Parameters.AddWithValue("@a", agora);
                cmd.ExecuteNonQuery();
            }
            return true;
        }

        /// <summary>Agregados para a página de Relatórios.</summary>
        public static Dictionary<string, object?> ResumoRelatorios(
            string? de, string? ate, string? tipoRegisto, string? estado)
        {
            Inicializar();
            using var conn = Open();

            var where = new List<string> { "1=1" };
            if (!string.IsNullOrWhiteSpace(de) && de.Length >= 10)
            {
                where.Add("substr(p.capturado_em,1,10) >= @de");
            }
            if (!string.IsNullOrWhiteSpace(ate) && ate.Length >= 10)
            {
                where.Add("substr(p.capturado_em,1,10) <= @ate");
            }
            if (!string.IsNullOrWhiteSpace(tipoRegisto))
            {
                where.Add("p.tipo_registo = @tipo");
            }
            if (!string.IsNullOrWhiteSpace(estado))
            {
                where.Add("COALESCE(b.status,'Em Captura') = @estado");
            }
            var clausula = string.Join(" AND ", where);
            var from = @"
                FROM pessoas p
                LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                LEFT JOIN usuarios u ON u.id = p.operador_id";

            long total = 0, procurados = 0;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT COUNT(*), COALESCE(SUM(CASE WHEN UPPER(COALESCE(p.procurado,''))='SIM' THEN 1 ELSE 0 END),0) {from} WHERE {clausula};";
                if (!string.IsNullOrWhiteSpace(de)) cmd.Parameters.AddWithValue("@de", de.Trim()[..10]);
                if (!string.IsNullOrWhiteSpace(ate)) cmd.Parameters.AddWithValue("@ate", ate.Trim()[..10]);
                if (!string.IsNullOrWhiteSpace(tipoRegisto)) cmd.Parameters.AddWithValue("@tipo", tipoRegisto.Trim());
                if (!string.IsNullOrWhiteSpace(estado)) cmd.Parameters.AddWithValue("@estado", estado.Trim());
                using var reader = cmd.ExecuteReader();
                if (reader.Read()) { total = reader.GetInt64(0); procurados = reader.GetInt64(1); }
            }

            string Agregar(string expressao) =>
                $"SELECT {expressao} AS rotulo, COUNT(*) AS total {from} WHERE {clausula} GROUP BY rotulo ORDER BY total DESC;";

            List<Dictionary<string, object?>> ExecutarAgregado(string expressao)
            {
                var itens = new List<Dictionary<string, object?>>();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = Agregar(expressao);
                if (!string.IsNullOrWhiteSpace(de)) cmd.Parameters.AddWithValue("@de", de.Trim()[..10]);
                if (!string.IsNullOrWhiteSpace(ate)) cmd.Parameters.AddWithValue("@ate", ate.Trim()[..10]);
                if (!string.IsNullOrWhiteSpace(tipoRegisto)) cmd.Parameters.AddWithValue("@tipo", tipoRegisto.Trim());
                if (!string.IsNullOrWhiteSpace(estado)) cmd.Parameters.AddWithValue("@estado", estado.Trim());
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
                return itens;
            }

            return new Dictionary<string, object?>
            {
                ["total"] = total,
                ["procurados"] = procurados,
                ["porDia"] = ExecutarAgregado("substr(p.capturado_em,1,10)"),
                ["porTipo"] = ExecutarAgregado("COALESCE(NULLIF(TRIM(p.tipo_registo),''),'(Sem tipo)')"),
                ["porEstado"] = ExecutarAgregado("COALESCE(b.status,'Em Captura')"),
                ["porOperador"] = ExecutarAgregado("COALESCE(u.nome,'(Sem operador)')")
            };
        }

        /// <summary>CSV dos registos filtrados para exportação de relatórios.</summary>
        public static string ExportarRelatoriosCsv(
            string? de, string? ate, string? tipoRegisto, string? estado)
        {
            Inicializar();
            using var conn = Open();

            var where = new List<string> { "1=1" };
            if (!string.IsNullOrWhiteSpace(de) && de.Length >= 10) where.Add("substr(p.capturado_em,1,10) >= @de");
            if (!string.IsNullOrWhiteSpace(ate) && ate.Length >= 10) where.Add("substr(p.capturado_em,1,10) <= @ate");
            if (!string.IsNullOrWhiteSpace(tipoRegisto)) where.Add("p.tipo_registo = @tipo");
            if (!string.IsNullOrWhiteSpace(estado)) where.Add("COALESCE(b.status,'Em Captura') = @estado");
            var clausula = string.Join(" AND ", where);

            var sb = new StringBuilder();
            sb.Append("numero_registo;nome_completo;alcunha;numero_bi;tipo_registo;estado;capturado_em;operador\n");

            using var cmd = conn.CreateCommand();
            cmd.CommandText = $@"
                SELECT p.numero_registo, p.nome_completo, p.alcunha, p.numero_bi,
                       p.tipo_registo, COALESCE(b.status,'Em Captura') AS estado,
                       p.capturado_em, u.nome AS operador
                FROM pessoas p
                LEFT JOIN boletins b ON b.numero_registo = p.numero_registo
                LEFT JOIN usuarios u ON u.id = p.operador_id
                WHERE {clausula}
                ORDER BY p.capturado_em DESC
                LIMIT 5000;";
            if (!string.IsNullOrWhiteSpace(de)) cmd.Parameters.AddWithValue("@de", de.Trim()[..10]);
            if (!string.IsNullOrWhiteSpace(ate)) cmd.Parameters.AddWithValue("@ate", ate.Trim()[..10]);
            if (!string.IsNullOrWhiteSpace(tipoRegisto)) cmd.Parameters.AddWithValue("@tipo", tipoRegisto.Trim());
            if (!string.IsNullOrWhiteSpace(estado)) cmd.Parameters.AddWithValue("@estado", estado.Trim());

            string Csv(object? v) =>
                v == null ? "" : "\"" + v.ToString()!.Replace("\"", "\"\"") + "\"";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    if (i > 0) sb.Append(';');
                    sb.Append(Csv(reader.IsDBNull(i) ? null : reader.GetValue(i)));
                }
                sb.Append('\n');
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------------
        // Administração de utilizadores (nível 4)
        // ------------------------------------------------------------------

        public static List<Dictionary<string, object?>> ListarUsuarios()
        {
            Inicializar();
            using var conn = Open();
            return Consultar(conn, @"
                SELECT id, username, nome, perfil, email, ativo, ultimo_acesso
                FROM usuarios ORDER BY nome COLLATE NOCASE;");
        }

        /// <summary>Cria utilizador. Devolve null se o username já existir.</summary>
        public static Dictionary<string, object?>? CriarUsuario(
            string username, string password, string nome, string perfil, string? email)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO usuarios (username, password_hash, nome, perfil, email, ativo)
                VALUES (@u, @h, @n, @p, @e, 1);";
            cmd.Parameters.AddWithValue("@u", username.Trim());
            cmd.Parameters.AddWithValue("@h", HashPassword(password));
            cmd.Parameters.AddWithValue("@n", nome.Trim());
            cmd.Parameters.AddWithValue("@p", perfil.Trim());
            cmd.Parameters.AddWithValue("@e", (object?)email ?? DBNull.Value);
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (SqliteException)
            {
                return null; // username duplicado
            }
            using var idCmd = conn.CreateCommand();
            idCmd.CommandText = "SELECT last_insert_rowid();";
            return new Dictionary<string, object?> { ["id"] = Convert.ToInt64(idCmd.ExecuteScalar()) };
        }

        /// <summary>Atualiza dados do utilizador. Campos null não são alterados.</summary>
        public static bool AtualizarUsuario(
            int id, string? nome, string? perfil, string? email, bool? ativo)
        {
            Inicializar();
            using var conn = Open();
            var sets = new List<string>();
            using var cmd = conn.CreateCommand();
            if (nome != null) { sets.Add("nome = @n"); cmd.Parameters.AddWithValue("@n", nome.Trim()); }
            if (perfil != null) { sets.Add("perfil = @p"); cmd.Parameters.AddWithValue("@p", perfil.Trim()); }
            if (email != null) { sets.Add("email = @e"); cmd.Parameters.AddWithValue("@e", email.Trim()); }
            if (ativo.HasValue) { sets.Add("ativo = @a"); cmd.Parameters.AddWithValue("@a", ativo.Value ? 1 : 0); }
            if (sets.Count == 0) return true;
            cmd.CommandText = $"UPDATE usuarios SET {string.Join(", ", sets)} WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool AlterarSenhaUsuario(int id, string password)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE usuarios SET password_hash = @h WHERE id = @id;";
            cmd.Parameters.AddWithValue("@h", HashPassword(password));
            cmd.Parameters.AddWithValue("@id", id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool UtilizadorExiste(int id)
        {
            Inicializar();
            using var conn = Open();
            return Escalar(conn, $"SELECT COUNT(*) FROM usuarios WHERE id = {id}") is { } v && Convert.ToInt64(v) > 0;
        }

        // ------------------------------------------------------------------
        // Perfil do próprio utilizador
        // ------------------------------------------------------------------

        /// <summary>Dados públicos do utilizador (sem hash da palavra-passe).</summary>
        public static Dictionary<string, object?>? ObterUtilizadorPorId(int id)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, username, nome, perfil, email, ativo, ultimo_acesso
                FROM usuarios WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        /// <summary>
        /// Altera a palavra-passe validando a actual.
        /// Devolve 2=sucesso, 1=palavra-passe actual incorreta, 0=utilizador inexistente.
        /// </summary>
        public static int AlterarSenhaComValidacao(int id, string passwordAtual, string passwordNova)
        {
            Inicializar();
            using var conn = Open();
            string? hashAtual = null;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT password_hash FROM usuarios WHERE id = @id;";
                cmd.Parameters.AddWithValue("@id", id);
                var v = cmd.ExecuteScalar();
                if (v == null || v == DBNull.Value) return 0;
                hashAtual = v.ToString();
            }
            if (hashAtual != HashPassword(passwordAtual)) return 1;

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE usuarios SET password_hash = @h WHERE id = @id;";
                cmd.Parameters.AddWithValue("@h", HashPassword(passwordNova));
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            return 2;
        }

        /// <summary>Actividade de auditoria do próprio utilizador.</summary>
        public static List<Dictionary<string, object?>> ListarAuditoriaUsuario(int id, int limite = 30)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT acao, detalhe, criado_em
                FROM audit_log WHERE usuario_id = @id
                ORDER BY id DESC LIMIT @limite;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@limite", Math.Clamp(limite, 1, 100));
            var itens = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            return itens;
        }

        // ------------------------------------------------------------------
        // Tabelas de apoio (consulta genérica com whitelist)
        // ------------------------------------------------------------------

        /// <summary>nome → (título, nível mínimo de acesso).</summary>
        public static readonly Dictionary<string, (string Titulo, int NivelMin)> TabelasApoio = new(StringComparer.OrdinalIgnoreCase)
        {
            ["pessoas"] = ("Pessoas / Registos", 2),
            ["boletins"] = ("Boletins", 2),
            ["infracoes_registo"] = ("Infrações por Registo", 2),
            ["zonas_segmentacao"] = ("Zonas de Segmentação", 2),
            ["parametros_pesquisa"] = ("Parâmetros de Pesquisa", 2),
            ["imagens_boletim"] = ("Imagens de Boletim", 2),
            ["ocorrencias"] = ("Ocorrências Mobile", 2),
            ["ocorrencia_eventos"] = ("Eventos de Ocorrências", 2),
            ["usuarios"] = ("Utilizadores", 4),
            ["audit_log"] = ("Auditoria", 4)
        };

        public static List<Dictionary<string, object?>> ListarTabelasApoio(int nivel)
        {
            Inicializar();
            using var conn = Open();
            var itens = new List<Dictionary<string, object?>>();
            foreach (var (nome, info) in TabelasApoio)
            {
                if (nivel < info.NivelMin) continue;
                var total = Convert.ToInt64(Escalar(conn, $"SELECT COUNT(*) FROM {nome}") ?? 0);
                itens.Add(new Dictionary<string, object?>
                {
                    ["nome"] = nome,
                    ["titulo"] = info.Titulo,
                    ["total"] = total,
                    ["nivelMin"] = info.NivelMin
                });
            }
            return itens.OrderBy(i => i["titulo"]?.ToString()).ToList();
        }

        /// <summary>Consulta paginada de uma tabela de apoio. Null se a tabela não existir na whitelist.</summary>
        public static Dictionary<string, object?>? ConsultarTabelaApoio(
            string tabela, int nivel, int limite, int offset)
        {
            if (!TabelasApoio.TryGetValue(tabela, out var info) || nivel < info.NivelMin)
                return null;

            Inicializar();
            using var conn = Open();

            var colunas = new List<string>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"PRAGMA table_info({tabela});";
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) colunas.Add(reader.GetString(1));
            }

            var total = Convert.ToInt64(Escalar(conn, $"SELECT COUNT(*) FROM {tabela}") ?? 0);
            var lim = Math.Clamp(limite, 1, 200);
            var off = Math.Max(offset, 0);

            var itens = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM {tabela} ORDER BY rowid DESC LIMIT @limite OFFSET @offset;";
                cmd.Parameters.AddWithValue("@limite", lim);
                cmd.Parameters.AddWithValue("@offset", off);
                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var linha = LinhaParaDicionario(reader);
                    if (linha.ContainsKey("password_hash")) linha["password_hash"] = "••••••••";
                    itens.Add(linha);
                }
            }

            return new Dictionary<string, object?>
            {
                ["nome"] = tabela,
                ["titulo"] = info.Titulo,
                ["colunas"] = colunas,
                ["itens"] = itens,
                ["total"] = total,
                ["limite"] = lim,
                ["offset"] = off
            };
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        public static List<Dictionary<string, object?>> ListarCasosFaceExpert()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades
                FROM face_expert_casos
                ORDER BY criado_em DESC;";
            using var reader = cmd.ExecuteReader();
            var casos = new List<Dictionary<string, object?>>();
            while (reader.Read()) casos.Add(LinhaParaDicionario(reader));
            return casos;
        }

        public static bool RegistarCasoFaceExpert(
            string codigo, string tipo, string estado, string prioridade,
            string responsavel, string origem, string criadoEm)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO face_expert_casos
                    (codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades)
                VALUES
                    (@codigo, @tipo, @estado, @prioridade, @responsavel, @origem, @criado_em, 0)
                ON CONFLICT(codigo) DO NOTHING;";
            cmd.Parameters.AddWithValue("@codigo", codigo);
            cmd.Parameters.AddWithValue("@tipo", tipo);
            cmd.Parameters.AddWithValue("@estado", estado);
            cmd.Parameters.AddWithValue("@prioridade", prioridade);
            cmd.Parameters.AddWithValue("@responsavel", responsavel);
            cmd.Parameters.AddWithValue("@origem", origem);
            cmd.Parameters.AddWithValue("@criado_em", criadoEm);
            return cmd.ExecuteNonQuery() == 1;
        }

        public static string HashPassword(string? password)
        {
            // Mesmo esquema do desktop: SHA-256 com sal fixo institucional.
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes("SIBINAC::" + (password ?? string.Empty));
            var hash = sha.ComputeHash(bytes);
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        public static string Agora() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        public static Dictionary<string, object?> LinhaParaDicionario(SqliteDataReader reader)
        {
            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
            {
                var valor = reader.IsDBNull(i) ? null : reader.GetValue(i);
                dict[reader.GetName(i)] = valor;
            }
            return dict;
        }

        private static void AtualizarUltimoAcesso(SqliteConnection conn, int usuarioId)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE usuarios SET ultimo_acesso = @d WHERE id = @id;";
            cmd.Parameters.AddWithValue("@d", Agora());
            cmd.Parameters.AddWithValue("@id", usuarioId);
            cmd.ExecuteNonQuery();
        }

        private static void Executar(SqliteConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery();
        }
    }
}
