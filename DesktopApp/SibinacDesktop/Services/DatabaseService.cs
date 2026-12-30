using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Npgsql;
using SIBINAC.Pericia;
using SibinacDesktop.Database;
using SibinacDesktop.Models;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// Gestão da ligação à base de dados PostgreSQL central do SIBINAC (schema sibinac).
    /// Todas as consultas utilizam exclusivamente os nomes tbl_* e vistas definidas em Database/sibinac_db(actualizado).sql.
    /// </summary>
    public static class DatabaseService
    {
        private const string DefaultConnectionString =
            "Host=localhost;Port=5432;Database=sibinac_db;Username=postgres;Password=postgres;Search Path=sibinac";

        public static string DbPath { get; } = ResolveConnectionString();
        private static bool _inicializado;
        private static readonly object _lock = new object();

        public static string ConnectionString => DbPath;

        private static string ResolveConnectionString()
        {
            var configured = Environment.GetEnvironmentVariable("SIBINAC_PG_CONNECTION");
            if (string.IsNullOrWhiteSpace(configured))
                configured = ConfigurationManager.AppSettings["PostgresConnectionString"];
            if (!string.IsNullOrWhiteSpace(configured) &&
                (configured.IndexOf("Host=", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 configured.IndexOf("Server=", StringComparison.OrdinalIgnoreCase) >= 0))
            {
                if (configured.IndexOf("Search Path=", StringComparison.OrdinalIgnoreCase) < 0)
                    configured = configured.TrimEnd(';') + ";Search Path=sibinac";
                return configured;
            }
            return DefaultConnectionString;
        }

        private static NpgsqlConnection AbrirConexao()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SET search_path TO sibinac, pg_catalog;";
                cmd.ExecuteNonQuery();
            }
            return conn;
        }

        public static bool TestarConexao()
        {
            try
            {
                Inicializar();
                using (var conn = AbrirConexao())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'sibinac';";
                    cmd.ExecuteScalar();
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Teste rápido de conectividade ao PostgreSQL (timeout curto) para o worker offline,
        /// sem repetir o semeio de dados iniciais.
        /// </summary>
        public static bool TestarConexaoRapida(int timeoutSegundos = 3)
        {
            try
            {
                var builder = new NpgsqlConnectionStringBuilder(ConnectionString)
                {
                    Timeout = Math.Max(1, timeoutSegundos),
                    CommandTimeout = Math.Max(1, timeoutSegundos)
                };
                using (var conn = new NpgsqlConnection(builder.ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT 1;";
                        cmd.ExecuteScalar();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool EhErroDeConexao(Exception ex) => OfflineQueueService.EhErroDeConexao(ex);

        /// <summary>
        /// Garante a existência da tabela de idempotência sibinac.tbl_sync_recebido.
        /// </summary>
        public static void GarantirTabelaSyncRecebido(NpgsqlConnection conn, NpgsqlTransaction tx = null)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS sibinac.tbl_sync_recebido (
                        operation_id   UUID         PRIMARY KEY,
                        tipo_operacao  VARCHAR(80)  NOT NULL,
                        origem_estacao VARCHAR(120) NULL,
                        referencia_id  VARCHAR(120) NULL,
                        versao_cliente INTEGER      NULL,
                        recebido_em    TIMESTAMPTZ  NOT NULL DEFAULT NOW()
                    );";
                cmd.ExecuteNonQuery();
            }
        }

        public static bool OperacaoJaSincronizada(NpgsqlConnection conn, NpgsqlTransaction tx, Guid operationId)
        {
            if (operationId == Guid.Empty) return false;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = "SELECT 1 FROM sibinac.tbl_sync_recebido WHERE operation_id = @id LIMIT 1;";
                cmd.Parameters.AddWithValue("id", operationId);
                return cmd.ExecuteScalar() != null;
            }
        }

        public static void RegistarOperacaoSincronizada(
            NpgsqlConnection conn,
            NpgsqlTransaction tx,
            Guid operationId,
            string tipoOperacao,
            string origemEstacao = null,
            string referenciaId = null,
            int? versaoCliente = null)
        {
            if (operationId == Guid.Empty) return;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO sibinac.tbl_sync_recebido
                        (operation_id, tipo_operacao, origem_estacao, referencia_id, versao_cliente)
                    VALUES
                        (@id, @tipo, @estacao, @ref, @versao)
                    ON CONFLICT (operation_id) DO NOTHING;";
                cmd.Parameters.AddWithValue("id", operationId);
                cmd.Parameters.AddWithValue("tipo", (object)(tipoOperacao ?? "DESCONHECIDO"));
                cmd.Parameters.AddWithValue("estacao", (object)origemEstacao ?? DBNull.Value);
                cmd.Parameters.AddWithValue("ref", (object)referenciaId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("versao", versaoCliente.HasValue ? (object)versaoCliente.Value : DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Inicializar()
        {
            lock (_lock)
            {
                if (_inicializado) return;
                using (var conn = AbrirConexao())
                {
                    InicializadorDeBaseDeDados.GarantirEsquema(conn);
                    GarantirIdentificadorBaseDeDados(conn);
                    SemearDadosIniciais(conn);
                }
                _inicializado = true;
            }
        }

        public static string ObterIdentificadorBaseDeDados()
        {
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT database_id FROM tbl_database_info WHERE id = 1;";
                return Convert.ToString(cmd.ExecuteScalar())
                    ?? throw new InvalidOperationException("A base de dados não tem identificador.");
            }
        }

        private static void GarantirIdentificadorBaseDeDados(NpgsqlConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO tbl_database_info (id, database_id)
                    VALUES (1, @id)
                    ON CONFLICT (id) DO NOTHING;";
                cmd.Parameters.AddWithValue("id", Guid.NewGuid().ToString("N"));
                cmd.ExecuteNonQuery();
            }
        }

        private static void SemearDadosIniciais(NpgsqlConnection conn)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_usuario;";
                if (Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0) return;

                cmd.CommandText = "SELECT id FROM tbl_grupo WHERE nome = 'Administradores' LIMIT 1;";
                var idGrupo = cmd.ExecuteScalar();
                if (idGrupo == null)
                    throw new InvalidOperationException(
                        "O grupo 'Administradores' não existe em tbl_grupo. Execute Database\\migracao_usuarios_sibinac.sql.");

                cmd.CommandText = @"
                    INSERT INTO tbl_usuario (username, password_hash, nome, perfil, email, ativo, id_grupo)
                    VALUES (@u, @h, @n, @p, @e, true, @g)
                    ON CONFLICT (username) DO NOTHING;";
                cmd.Parameters.AddWithValue("u", "admin");
                cmd.Parameters.AddWithValue("h", HashPassword("Sibinac@2026"));
                cmd.Parameters.AddWithValue("n", "Administrador do Sistema");
                cmd.Parameters.AddWithValue("p", "Administrador");
                cmd.Parameters.AddWithValue("e", "admin@sernic.gov.mz");
                cmd.Parameters.AddWithValue("g", Convert.ToInt64(idGrupo));
                cmd.ExecuteNonQuery();
            }
        }

        // ------------------------------------------------------------------
        // Autenticação e sessões (tbl_usuario, tbl_sessao)
        // ------------------------------------------------------------------

        public static Usuario ValidarCredenciais(string username, string password)
        {
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id, username, password_hash, nome, perfil, email, ativo
                    FROM tbl_usuario
                    WHERE LOWER(username) = LOWER(@u)
                    LIMIT 1;";
                cmd.Parameters.AddWithValue("u", (username ?? "").Trim());

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    if (!Convert.ToBoolean(reader["ativo"])) return null;
                    bool precisaAtualizarHash;
                    if (!PasswordConfere(password, reader["password_hash"].ToString(), out precisaAtualizarHash))
                        return null;

                    var usuario = new Usuario(
                        Convert.ToInt32(reader["id"]),
                        reader["username"].ToString(),
                        reader["nome"].ToString(),
                        reader["perfil"].ToString(),
                        reader["email"] == DBNull.Value ? null : reader["email"].ToString());

                    reader.Close();
                    if (precisaAtualizarHash)
                    {
                        using (var atualizarHash = conn.CreateCommand())
                        {
                            atualizarHash.CommandText = "UPDATE tbl_usuario SET password_hash = @h WHERE id = @id;";
                            atualizarHash.Parameters.AddWithValue("h", HashPassword(password));
                            atualizarHash.Parameters.AddWithValue("id", (long)usuario.Id);
                            atualizarHash.ExecuteNonQuery();
                        }
                    }
                    AtualizarUltimoAcesso(conn, usuario.Id);
                    return usuario;
                }
            }
        }

        public static bool ValidarSegundaAutenticacao(string username, string password)
        {
            return ValidarCredenciais(username, password) != null;
        }

        public static void RegistarSessao(int usuarioId, string token, int validadeMinutos = 480)
        {
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO tbl_sessao (token, id_usuario, criado_em, expira_em, autenticado)
                    VALUES (@t, @u, now(), now() + (@min || ' minutes')::interval, true);";
                cmd.Parameters.AddWithValue("t", token);
                cmd.Parameters.AddWithValue("u", (long)usuarioId);
                cmd.Parameters.AddWithValue("min", validadeMinutos);
                cmd.ExecuteNonQuery();
            }
        }

        public static Usuario ObterUtilizadorPorToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT u.id, u.username, u.nome, u.perfil, u.email, u.ativo
                    FROM tbl_sessao s
                    JOIN tbl_usuario u ON u.id = s.id_usuario
                    WHERE s.token = @t
                      AND s.expira_em > now()
                      AND s.autenticado = true
                      AND u.ativo = true
                    LIMIT 1;";
                cmd.Parameters.AddWithValue("t", token);

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return new Usuario(
                        Convert.ToInt32(reader["id"]),
                        reader["username"].ToString(),
                        reader["nome"].ToString(),
                        reader["perfil"].ToString(),
                        reader["email"] == DBNull.Value ? null : reader["email"].ToString());
                }
            }
        }

        public static void InvalidarSessoesUtilizador(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return;
            try
            {
                Inicializar();
                using (var conn = AbrirConexao())
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        DELETE FROM tbl_sessao
                        WHERE id_usuario IN (SELECT id FROM tbl_usuario WHERE LOWER(username) = LOWER(@u));";
                    cmd.Parameters.AddWithValue("u", username.Trim());
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }

        private static void AtualizarUltimoAcesso(NpgsqlConnection conn, int usuarioId)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE tbl_usuario SET ultimo_acesso = now() WHERE id = @id;";
                cmd.Parameters.AddWithValue("id", (long)usuarioId);
                cmd.ExecuteNonQuery();
            }
        }

        public static string HashPassword(string password)
        {
            var salt = new byte[16];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            using (var derivation = new Rfc2898DeriveBytes(
                password ?? string.Empty, salt, 210000, HashAlgorithmName.SHA256))
            {
                var hash = derivation.GetBytes(32);
                return "pbkdf2-sha256$210000$" + Convert.ToBase64String(salt) +
                    "$" + Convert.ToBase64String(hash);
            }
        }

        private static bool PasswordConfere(string password, string storedHash, out bool precisaAtualizarHash)
        {
            precisaAtualizarHash = false;
            var partes = (storedHash ?? "").Split('$');
            if (partes.Length == 4 && partes[0] == "pbkdf2-sha256")
            {
                int iteracoes;
                if (!int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out iteracoes) ||
                    iteracoes < 100000 || iteracoes > 1000000)
                    return false;

                byte[] salt;
                byte[] hashEsperado;
                try
                {
                    salt = Convert.FromBase64String(partes[2]);
                    hashEsperado = Convert.FromBase64String(partes[3]);
                }
                catch (FormatException)
                {
                    return false;
                }

                if (salt.Length != 16 || hashEsperado.Length != 32) return false;
                using (var derivation = new Rfc2898DeriveBytes(
                    password ?? string.Empty, salt, iteracoes, HashAlgorithmName.SHA256))
                    return CompararEmTempoConstante(derivation.GetBytes(32), hashEsperado);
            }

            var legado = HashPasswordLegado(password);
            if (!CompararHexEmTempoConstante(legado, storedHash ?? "")) return false;
            precisaAtualizarHash = true;
            return true;
        }

        private static string HashPasswordLegado(string password)
        {
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes("SIBINAC::" + (password ?? string.Empty));
                var hash = sha.ComputeHash(bytes);
                var resultado = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) resultado.Append(b.ToString("x2"));
                return resultado.ToString();
            }
        }

        private static bool CompararHexEmTempoConstante(string valor, string esperado)
        {
            if (valor.Length != esperado.Length) return false;
            var diferenca = 0;
            for (var i = 0; i < valor.Length; i++)
                diferenca |= char.ToLowerInvariant(valor[i]) ^ char.ToLowerInvariant(esperado[i]);
            return diferenca == 0;
        }

        private static bool CompararEmTempoConstante(byte[] valor, byte[] esperado)
        {
            if (valor.Length != esperado.Length) return false;
            var diferenca = 0;
            for (var i = 0; i < valor.Length; i++)
                diferenca |= valor[i] ^ esperado[i];
            return diferenca == 0;
        }

        // ------------------------------------------------------------------
        // Numeração incremental e verificação de unicidade (tbl_boletim, tbl_ficha, tbl_processo)
        // ------------------------------------------------------------------

        public class DuplicadoPessoa
        {
            public string NumeroRegisto { get; set; }
            public string NomeCompleto { get; set; }
            public string NumeroProcesso { get; set; }
            public string CapturadoEm { get; set; }
            public string Motivo { get; set; }
        }

        public static string GerarProximoNumeroRegisto(string prefixoPadrao = "1101-00", string sufixoPadrao = "04-00")
        {
            Inicializar();
            int anoAtual = DateTime.Now.Year;
            string prefixo = prefixoPadrao;
            string sufixo = sufixoPadrao;
            int maiorSeqAno = 0;
            int larguraSeq = 4;

            var regex = new Regex(@"^(\d+-\d+)-(\d+)-(\d+-\d+)-(\d{4})$");

            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT numero_registo FROM tbl_boletim ORDER BY id DESC;";
                using (var r = cmd.ExecuteReader())
                {
                    bool definiuFormato = false;
                    while (r.Read())
                    {
                        if (r.IsDBNull(0)) continue;
                        string nr = (r.GetString(0) ?? "").Trim();
                        var m = regex.Match(nr);
                        if (!m.Success) continue;

                        if (!definiuFormato)
                        {
                            prefixo = m.Groups[1].Value;
                            sufixo = m.Groups[3].Value;
                            larguraSeq = Math.Max(4, m.Groups[2].Value.Length);
                            definiuFormato = true;
                        }

                        if (int.TryParse(m.Groups[4].Value, out int anoReg) &&
                            anoReg == anoAtual &&
                            int.TryParse(m.Groups[2].Value, out int seq))
                        {
                            if (seq > maiorSeqAno)
                            {
                                maiorSeqAno = seq;
                                prefixo = m.Groups[1].Value;
                                sufixo = m.Groups[3].Value;
                                larguraSeq = Math.Max(4, m.Groups[2].Value.Length);
                            }
                        }
                    }
                }
            }

            int proximo = maiorSeqAno + 1;
            string candidato;
            do
            {
                candidato = $"{prefixo}-{proximo.ToString().PadLeft(larguraSeq, '0')}-{sufixo}-{anoAtual}";
                proximo++;
            }
            while (NumeroRegistoExiste(candidato));

            return candidato;
        }

        public static bool NumeroRegistoExiste(string numeroRegisto)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return false;
            Inicializar();

            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(1) FROM tbl_boletim WHERE UPPER(TRIM(numero_registo)) = UPPER(TRIM(@nr));";
                cmd.Parameters.AddWithValue("nr", numeroRegisto.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0;
            }
        }

        public static List<DuplicadoPessoa> BuscarDuplicadosPessoa(
            string nomeCompleto, string numeroProcesso, string ignorarNumeroRegisto = null)
        {
            var resultado = new List<DuplicadoPessoa>();
            string nome = (nomeCompleto ?? "").Trim();
            string proc = (numeroProcesso ?? "").Trim();
            if (nome.Length == 0 && proc.Length == 0) return resultado;

            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT b.numero_registo, f.nome_completo, COALESCE(pr.numero, '') AS numero_processo,
                           b.criado_em
                    FROM tbl_boletim b
                    JOIN tbl_ficha f ON f.id = b.id_ficha
                    LEFT JOIN tbl_processo pr ON pr.id = b.id_processo
                    WHERE (@ign = '' OR UPPER(TRIM(b.numero_registo)) <> UPPER(TRIM(@ign)))
                      AND (
                            (@nome <> '' AND UPPER(TRIM(f.nome_completo)) = UPPER(TRIM(@nome)))
                         OR (@proc <> '' AND UPPER(TRIM(COALESCE(pr.numero, ''))) = UPPER(TRIM(@proc)))
                      )
                    ORDER BY b.criado_em DESC
                    LIMIT 10;";
                cmd.Parameters.AddWithValue("ign", (ignorarNumeroRegisto ?? "").Trim());
                cmd.Parameters.AddWithValue("nome", nome);
                cmd.Parameters.AddWithValue("proc", proc);

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string nr = r.IsDBNull(0) ? "" : r.GetString(0);
                        string nc = r.IsDBNull(1) ? "" : r.GetString(1);
                        string np = r.IsDBNull(2) ? "" : r.GetString(2);
                        string cap = FormatData(r.IsDBNull(3) ? null : r.GetValue(3));

                        bool mesmoNome = nome.Length > 0 && string.Equals(nc.Trim(), nome, StringComparison.OrdinalIgnoreCase);
                        bool mesmoProc = proc.Length > 0 && string.Equals(np.Trim(), proc, StringComparison.OrdinalIgnoreCase);
                        string motivo = (mesmoNome && mesmoProc)
                            ? "Nome Completo e Nº de Processo"
                            : (mesmoNome ? "Nome Completo" : "Nº de Processo");

                        resultado.Add(new DuplicadoPessoa
                        {
                            NumeroRegisto = nr,
                            NomeCompleto = nc,
                            NumeroProcesso = np,
                            CapturadoEm = cap,
                            Motivo = motivo
                        });
                    }
                }
            }
            return resultado;
        }

        // ------------------------------------------------------------------
        // Captura de Boletim normalizada (tbl_pessoa -> tbl_ficha -> tbl_boletim)
        // ------------------------------------------------------------------

        public static void RegistarBoletim(BoletimCaptura dados, int? operadorId = null, bool permitirAtualizarExistente = false)
        {
            if (dados == null) return;
            Inicializar();

            if (!permitirAtualizarExistente && NumeroRegistoExiste(dados.NumeroRegisto))
            {
                throw new InvalidOperationException(
                    $"O Número de Registo «{dados.NumeroRegisto}» já existe na base de dados e não pode ser registado em duplicado.");
            }

            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                long idOperador = GarantirOperador(conn, tx, operadorId);
                long idSexo = ObterOuCriarCatalogo(conn, tx, "tbl_sexo", string.IsNullOrWhiteSpace(dados.Sexo) ? "Masculino" : dados.Sexo);
                long idTipoRegisto = ObterOuCriarCatalogo(conn, tx, "tbl_tipo_registo", string.IsNullOrWhiteSpace(dados.TipoRegisto) ? "Identificação Pessoal" : dados.TipoRegisto);
                long? idEstadoCivil = ObterOuCriarCatalogoNullable(conn, tx, "tbl_estado_civil", dados.EstadoCivil);
                long? idNacionalidade = ObterOuCriarCatalogoNullable(conn, tx, "tbl_nacionalidade", dados.Nacionalidade);
                long? idTipoBoletim = ObterOuCriarCatalogoNullable(conn, tx, "tbl_tipo_boletim", dados.Boletim);
                long? idTipoImpressao = ObterOuCriarCatalogoNullable(conn, tx, "tbl_tipo_impressao", dados.Impressoes);
                long? idIsencao = ObterOuCriarCatalogoNullable(conn, tx, "tbl_isencao", dados.Isencoes);
                long? idMorada = CriarMorada(conn, tx, dados);

                long idPessoa;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "INSERT INTO tbl_pessoa DEFAULT VALUES RETURNING id;";
                    idPessoa = Convert.ToInt64(cmd.ExecuteScalar());
                }

                long idFicha;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    DateTime nascimento;
                    bool temNasc = DateTime.TryParse(dados.DataNascimento, out nascimento);
                    cmd.CommandText = @"
                        INSERT INTO tbl_ficha
                            (id_pessoa, nome_completo, id_sexo, nascimento, naturalidade,
                             id_nacionalidade, id_estado_civil, id_morada)
                        VALUES (@p, @nome, @sexo, @nasc, @nat, @nac, @ec, @mor)
                        RETURNING id;";
                    cmd.Parameters.AddWithValue("p", idPessoa);
                    cmd.Parameters.AddWithValue("nome", string.IsNullOrWhiteSpace(dados.NomeCompleto) ? "Não indicado" : dados.NomeCompleto.Trim());
                    cmd.Parameters.AddWithValue("sexo", idSexo);
                    cmd.Parameters.AddWithValue("nasc", temNasc ? (object)nascimento.Date : DBNull.Value);
                    cmd.Parameters.AddWithValue("nat", NullIfEmpty(dados.Naturalidade));
                    cmd.Parameters.AddWithValue("nac", (object)idNacionalidade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ec", (object)idEstadoCivil ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("mor", (object)idMorada ?? DBNull.Value);
                    idFicha = Convert.ToInt64(cmd.ExecuteScalar());
                }

                if (!string.IsNullOrWhiteSpace(dados.Alcunha))
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO tbl_alcunha (id_ficha, alcunha) VALUES (@f, @a) ON CONFLICT DO NOTHING;";
                        cmd.Parameters.AddWithValue("f", idFicha);
                        cmd.Parameters.AddWithValue("a", dados.Alcunha.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                InserirFiliacao(conn, tx, idFicha, "Pai", dados.NomePai);
                InserirFiliacao(conn, tx, idFicha, "Mãe", dados.NomeMae);

                if (!string.IsNullOrWhiteSpace(dados.NumeroBI))
                {
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO tbl_documento (id_ficha, tipo, numero) VALUES (@f, 'BI', @num) ON CONFLICT DO NOTHING;";
                        cmd.Parameters.AddWithValue("f", idFicha);
                        cmd.Parameters.AddWithValue("num", dados.NumeroBI.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }

                long? idProcesso = CriarReferenciaSimples(conn, tx, "tbl_processo", dados.NumeroProcesso);
                long? idAuto = CriarReferenciaSimples(conn, tx, "tbl_auto", dados.NumeroAuto);
                bool? procurado = ParseBoolNullable(dados.Procurado);
                bool adicionarUlf = ParseBoolNullable(dados.AdicionarUlf) ?? false;

                long idBoletim;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO tbl_boletim
                            (numero_registo, id_ficha, id_operador, id_tipo_registo, procurado,
                             id_processo, id_auto, id_tipo_boletim, id_tipo_impressao, id_isencao,
                             adicionar_ulf, status, workflow, submetido_em, criado_em, atualizado_em)
                        VALUES
                            (@nr, @f, @op, @tr, @proc, @pr, @au, @tb, @ti, @is, @ulf, 'Submetido', @wf, now(), now(), now())
                        ON CONFLICT (numero_registo) DO UPDATE SET
                            id_ficha = excluded.id_ficha,
                            id_operador = excluded.id_operador,
                            id_tipo_registo = excluded.id_tipo_registo,
                            procurado = excluded.procurado,
                            id_processo = excluded.id_processo,
                            id_auto = excluded.id_auto,
                            id_tipo_boletim = excluded.id_tipo_boletim,
                            id_tipo_impressao = excluded.id_tipo_impressao,
                            id_isencao = excluded.id_isencao,
                            adicionar_ulf = excluded.adicionar_ulf,
                            status = excluded.status,
                            workflow = excluded.workflow,
                            submetido_em = now(),
                            atualizado_em = now()
                        RETURNING id;";
                    cmd.Parameters.AddWithValue("nr", dados.NumeroRegisto.Trim());
                    cmd.Parameters.AddWithValue("f", idFicha);
                    cmd.Parameters.AddWithValue("op", idOperador);
                    cmd.Parameters.AddWithValue("tr", idTipoRegisto);
                    cmd.Parameters.AddWithValue("proc", procurado.HasValue ? (object)procurado.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("pr", (object)idProcesso ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("au", (object)idAuto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("tb", (object)idTipoBoletim ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ti", (object)idTipoImpressao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("is", (object)idIsencao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ulf", adicionarUlf);
                    cmd.Parameters.AddWithValue("wf", NullIfEmpty(dados.Workflow));
                    idBoletim = Convert.ToInt64(cmd.ExecuteScalar());
                }

                // Trigger diferido exigir_infraccao exige >= 1 associação em tbl_boletim_infraccao
                var infracoes = (dados.Infracoes != null && dados.Infracoes.Count > 0)
                    ? dados.Infracoes
                    : new List<string> { "Acesso ilegítimo" };

                foreach (var infr in infracoes)
                {
                    if (string.IsNullOrWhiteSpace(infr)) continue;
                    long idInfr = ObterOuCriarCatalogo(conn, tx, "tbl_infraccao", infr);
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO tbl_boletim_infraccao (id_boletim, id_infraccao) VALUES (@b, @i) ON CONFLICT DO NOTHING;";
                        cmd.Parameters.AddWithValue("b", idBoletim);
                        cmd.Parameters.AddWithValue("i", idInfr);
                        cmd.ExecuteNonQuery();
                    }
                }

                foreach (var bnome in dados.BasesPesquisa ?? new List<string>())
                {
                    if (string.IsNullOrWhiteSpace(bnome)) continue;
                    long idBase = ObterOuCriarCatalogo(conn, tx, "tbl_base_pesquisa", bnome);
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "INSERT INTO tbl_boletim_base (id_boletim, id_base) VALUES (@b, @i) ON CONFLICT DO NOTHING;";
                        cmd.Parameters.AddWithValue("b", idBoletim);
                        cmd.Parameters.AddWithValue("i", idBase);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Persistência das imagens nos slots aceites por tbl_imagem ('FormMz', 'Foto', 'Foto1', 'Foto2')
                long? idImagemPrincipal = null;
                string pastaImagens = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SIBINAC_SERNIC", "ImagensBoletim",
                    dados.NumeroRegisto.Replace("/", "_").Replace("\\", "_"));
                Directory.CreateDirectory(pastaImagens);

                var imagensParaSalvar = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
                foreach (var kv in dados.ImagensBitmap ?? new Dictionary<string, Image>())
                {
                    if (kv.Value == null) continue;
                    string slot = NormalizarSlotImagem(kv.Key);
                    if (slot == null) continue;
                    using (var ms = new MemoryStream())
                    {
                        kv.Value.Save(ms, ImageFormat.Png);
                        imagensParaSalvar[slot] = ms.ToArray();
                    }
                }
                foreach (var kv in dados.ImagensPorSlot ?? new Dictionary<string, string>())
                {
                    if (string.IsNullOrWhiteSpace(kv.Key) || string.IsNullOrWhiteSpace(kv.Value)) continue;
                    if (!kv.Key.EndsWith("_BOLETIM_INTEGRAL_BASE64", StringComparison.OrdinalIgnoreCase)) continue;
                    string rawSlot = kv.Key.Substring(0, kv.Key.Length - "_BOLETIM_INTEGRAL_BASE64".Length);
                    string slot = NormalizarSlotImagem(rawSlot);
                    if (slot == null || imagensParaSalvar.ContainsKey(slot)) continue;
                    try { imagensParaSalvar[slot] = Convert.FromBase64String(kv.Value); } catch { }
                }

                foreach (var kv in imagensParaSalvar)
                {
                    string slot = kv.Key;
                    byte[] bytes = kv.Value;
                    string filePath = Path.Combine(pastaImagens, slot + ".png");
                    int larguraPx = 0, alturaPx = 0;
                    using (var msDim = new MemoryStream(bytes))
                    using (var imgDim = Image.FromStream(msDim))
                    {
                        larguraPx = imgDim.Width;
                        alturaPx = imgDim.Height;
                    }
                    File.WriteAllBytes(filePath, bytes);
                    string sha = CalcularSha256Hex(bytes);

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT INTO tbl_imagem
                                (id_boletim, slot, origem, fonte, chave_arquivo, sha256,
                                 ppi, largura_px, altura_px, tamanho_bytes)
                            VALUES (@b, @slot, @orig, @fonte, @chave, @sha, 500, @w, @h, @tam)
                            ON CONFLICT (id_boletim, slot) DO UPDATE SET
                                chave_arquivo = excluded.chave_arquivo,
                                sha256 = excluded.sha256,
                                largura_px = excluded.largura_px,
                                altura_px = excluded.altura_px,
                                tamanho_bytes = excluded.tamanho_bytes
                            RETURNING id;";
                        cmd.Parameters.AddWithValue("b", idBoletim);
                        cmd.Parameters.AddWithValue("slot", slot);
                        cmd.Parameters.AddWithValue("orig", DeterminarOrigemTexto(dados.Fonte));
                        cmd.Parameters.AddWithValue("fonte", NullIfEmpty(dados.Fonte));
                        cmd.Parameters.AddWithValue("chave", filePath);
                        cmd.Parameters.AddWithValue("sha", sha);
                        cmd.Parameters.AddWithValue("w", larguraPx);
                        cmd.Parameters.AddWithValue("h", alturaPx);
                        cmd.Parameters.AddWithValue("tam", (long)bytes.Length);
                        long idImg = Convert.ToInt64(cmd.ExecuteScalar());
                        if (slot == "FormMz" || !idImagemPrincipal.HasValue)
                            idImagemPrincipal = idImg;
                    }
                }

                // Zonas de segmentação (tbl_zona)
                if (idImagemPrincipal.HasValue && dados.Zonas != null)
                {
                    foreach (var z in dados.Zonas)
                    {
                        if (z == null || string.IsNullOrWhiteSpace(z.Codigo)) continue;
                        string classe = (z.Codigo.StartsWith("AMARELA:", StringComparison.OrdinalIgnoreCase) || z.Codigo.StartsWith("IMPRESSAO_DIGITAL:", StringComparison.OrdinalIgnoreCase)) ? "AMARELA" : "ROI";
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = @"
                                INSERT INTO tbl_zona
                                    (id_imagem, classe, codigo, x, y, largura, altura, angulo, seleccionada)
                                VALUES (@img, @cls, @cod, @x, @y, @w, @h, @ang, @sel)
                                ON CONFLICT (id_imagem, classe, codigo) DO UPDATE SET
                                    x = excluded.x, y = excluded.y,
                                    largura = excluded.largura, altura = excluded.altura,
                                    angulo = excluded.angulo, seleccionada = excluded.seleccionada;";
                            cmd.Parameters.AddWithValue("img", idImagemPrincipal.Value);
                            cmd.Parameters.AddWithValue("cls", classe);
                            cmd.Parameters.AddWithValue("cod", z.Codigo.Trim());
                            cmd.Parameters.AddWithValue("x", (decimal)z.X);
                            cmd.Parameters.AddWithValue("y", (decimal)z.Y);
                            cmd.Parameters.AddWithValue("w", Math.Max(0.0001m, (decimal)z.Largura));
                            cmd.Parameters.AddWithValue("h", Math.Max(0.0001m, (decimal)z.Altura));
                            cmd.Parameters.AddWithValue("ang", (decimal)z.Angulo);
                            cmd.Parameters.AddWithValue("sel", z.Selecionada);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                tx.Commit();
            }
        }

        public static BoletimCaptura ObterBoletimPorRegisto(string numeroRegisto)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return null;
            Inicializar();

            using (var conn = AbrirConexao())
            {
                BoletimCaptura dados = null;
                long idBoletim = 0;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM vw_captura WHERE numero_registo = @nr LIMIT 1;";
                    cmd.Parameters.AddWithValue("nr", numeroRegisto.Trim());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            idBoletim = Convert.ToInt64(r["id"]);
                            dados = new BoletimCaptura
                            {
                                NumeroRegisto = r["numero_registo"].ToString(),
                                TipoRegisto = r["tipo_registo"]?.ToString(),
                                Procurado = (r["procurado"] is bool pb) ? (pb ? "Sim" : "Não") : "",
                                Workflow = r["workflow"]?.ToString(),
                                NomeCompleto = r["nome_completo"]?.ToString(),
                                Alcunha = r["alcunhas"] is string[] alcs && alcs.Length > 0 ? alcs[0] : "",
                                NomePai = r["nome_pai"]?.ToString(),
                                NomeMae = r["nome_mae"]?.ToString(),
                                DataNascimento = FormatData(r["nascimento"]),
                                NumeroBI = r["numeros_bi"] is string[] bis && bis.Length > 0 ? bis[0] : "",
                                Naturalidade = r["naturalidade"]?.ToString(),
                                Nacionalidade = r["nacionalidade"]?.ToString(),
                                Provincia = r["provincia"]?.ToString(),
                                Distrito = r["distrito"]?.ToString(),
                                PostoAdministrativo = r["posto_administrativo"]?.ToString(),
                                Localidade = r["localidade"]?.ToString(),
                                Residencia = r["residencia"]?.ToString(),
                                EstadoCivil = r["estado_civil"]?.ToString(),
                                Sexo = r["sexo"]?.ToString(),
                                NumeroProcesso = r["numero_processo"]?.ToString(),
                                NumeroAuto = r["numero_auto"]?.ToString(),
                                Boletim = r["tipo_boletim"]?.ToString(),
                                Impressoes = r["impressoes"]?.ToString(),
                                Isencoes = r["isencao"]?.ToString(),
                                AdicionarUlf = (r["adicionar_ulf"] is bool ulf && ulf) ? "Sim" : "Não"
                            };
                            if (r["infraccoes"] is string[] infs) dados.Infracoes.AddRange(infs);
                            if (r["bases"] is string[] bs) dados.BasesPesquisa.AddRange(bs);
                        }
                    }
                }

                if (dados == null) return null;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT z.codigo, z.x, z.y, z.largura, z.altura, z.angulo, z.seleccionada
                        FROM tbl_zona z
                        JOIN tbl_imagem i ON i.id = z.id_imagem
                        WHERE i.id_boletim = @b
                        ORDER BY z.classe, z.codigo;";
                    cmd.Parameters.AddWithValue("b", idBoletim);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            dados.Zonas.Add(new ZonaSegmentacao
                            {
                                Codigo = r["codigo"].ToString(),
                                X = Convert.ToSingle(r["x"]),
                                Y = Convert.ToSingle(r["y"]),
                                Largura = Convert.ToSingle(r["largura"]),
                                Altura = Convert.ToSingle(r["altura"]),
                                Angulo = Convert.ToSingle(r["angulo"]),
                                Selecionada = Convert.ToBoolean(r["seleccionada"])
                            });
                        }
                    }
                }

                return dados;
            }
        }

        // ------------------------------------------------------------------
        // Face Expert (tbl_face_expert_caso)
        // ------------------------------------------------------------------

        public static List<CasoFaceExpert> ListarCasosFaceExpert()
        {
            Inicializar();
            var casos = new List<CasoFaceExpert>();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades
                    FROM tbl_face_expert_caso
                    ORDER BY criado_em DESC;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        DateTime criadoEm = reader["criado_em"] is DateTime dt
                            ? dt : (reader["criado_em"] is DateTimeOffset dto ? dto.ToLocalTime().DateTime : DateTime.Now);
                        casos.Add(new CasoFaceExpert
                        {
                            Codigo = reader["codigo"].ToString(),
                            Tipo = reader["tipo"].ToString(),
                            Estado = reader["estado"].ToString(),
                            Prioridade = reader["prioridade"].ToString(),
                            Responsavel = reader["responsavel"].ToString(),
                            Origem = reader["origem"].ToString(),
                            CriadoEm = criadoEm,
                            Identidades = Convert.ToInt32(reader["identidades"])
                        });
                    }
                }
            }
            return casos;
        }

        public static bool CriarCasoFaceExpert(CasoFaceExpert caso)
        {
            if (caso == null) throw new ArgumentNullException(nameof(caso));
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO tbl_face_expert_caso
                        (codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades)
                    VALUES
                        (@codigo, @tipo, @estado, @prioridade, @responsavel, @origem, @criado_em, @identidades)
                    ON CONFLICT (codigo) DO NOTHING;";
                cmd.Parameters.AddWithValue("codigo", caso.Codigo);
                cmd.Parameters.AddWithValue("tipo", caso.Tipo);
                cmd.Parameters.AddWithValue("estado", caso.Estado);
                cmd.Parameters.AddWithValue("prioridade", caso.Prioridade);
                cmd.Parameters.AddWithValue("responsavel", caso.Responsavel);
                cmd.Parameters.AddWithValue("origem", caso.Origem);
                cmd.Parameters.AddWithValue("criado_em", caso.CriadoEm);
                cmd.Parameters.AddWithValue("identidades", caso.Identidades);
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        // ------------------------------------------------------------------
        // Módulo de Perícia (tbl_boletim, vw_captura, tbl_analise_pericia, ...)
        // ------------------------------------------------------------------

        public static List<CasoPericial> ObterCasosPericia()
        {
            Inicializar();
            var casos = new List<CasoPericial>();
            using (var conn = AbrirConexao())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT v.id, v.numero_registo, v.status, v.submetido_em, v.criado_em,
                               v.tipo_registo, v.nome_completo, v.numero_processo, v.numero_auto,
                               v.procurado, v.alcunhas, v.nome_pai, v.nome_mae, v.nascimento,
                               v.numeros_bi, v.naturalidade, v.nacionalidade, v.provincia,
                               v.distrito, v.residencia, v.estado_civil, v.sexo,
                               op.nome AS operador,
                               ap.estado AS estado_pericia,
                               (SELECT fonte FROM tbl_imagem im WHERE im.id_boletim = v.id ORDER BY CASE WHEN im.slot = 'FormMz' THEN 0 ELSE 1 END, im.id LIMIT 1) AS fonte
                        FROM vw_captura v
                        LEFT JOIN tbl_operador op ON op.id = v.id_operador
                        LEFT JOIN tbl_analise_pericia ap ON ap.id_boletim = v.id
                        WHERE v.status IN ('Submetido', 'Em análise', 'Em Análise', 'Pendente')
                        ORDER BY COALESCE(v.submetido_em, v.criado_em) DESC;";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string estadoReal = reader["estado_pericia"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["estado_pericia"].ToString())
                                ? reader["estado_pericia"].ToString()
                                : (reader["status"]?.ToString() ?? "Submetido");
                            var caso = new CasoPericial
                            {
                                Id = reader["numero_registo"].ToString(),
                                DossierId = "DOS-" + reader["numero_registo"],
                                TipoRegisto = reader["tipo_registo"]?.ToString(),
                                NomeCompleto = reader["nome_completo"]?.ToString(),
                                NumeroProcesso = reader["numero_processo"]?.ToString(),
                                NumeroAuto = reader["numero_auto"]?.ToString(),
                                Procurado = (reader["procurado"] is bool pb) ? (pb ? "Sim" : "Não") : "",
                                Alcunha = reader["alcunhas"] is string[] alcs && alcs.Length > 0 ? alcs[0] : "",
                                NomePai = reader["nome_pai"]?.ToString(),
                                NomeMae = reader["nome_mae"]?.ToString(),
                                NumeroBI = reader["numeros_bi"] is string[] bis && bis.Length > 0 ? bis[0] : "",
                                Naturalidade = reader["naturalidade"]?.ToString(),
                                Nacionalidade = reader["nacionalidade"]?.ToString(),
                                Provincia = reader["provincia"]?.ToString(),
                                Distrito = reader["distrito"]?.ToString(),
                                Residencia = reader["residencia"]?.ToString(),
                                EstadoCivil = reader["estado_civil"]?.ToString(),
                                Sexo = reader["sexo"]?.ToString(),
                                UsuarioOperador = reader["operador"] == DBNull.Value
                                    ? "Operador não identificado" : reader["operador"].ToString(),
                                Agencia = "SERNIC",
                                Estado = estadoReal,
                                Fila = TipoFilaPericial.ControloQualidade,
                                Prioridade = 4,
                                DataSubmissao = LerData(reader["submetido_em"], reader["criado_em"]),
                                Origem = DeterminarOrigem(reader["fonte"]?.ToString())
                            };
                            if (DateTime.TryParse(FormatData(reader["nascimento"]), out DateTime nascimento))
                                caso.DataNascimento = nascimento;
                            casos.Add(caso);
                        }
                    }
                }

                foreach (var caso in casos)
                {
                    CarregarImagensPericia(conn, caso);
                    caso.DetalhesTransacao = new DetalhesTransacaoMBIS
                    {
                        Id = caso.Id,
                        WorkflowId = "SIBINAC-PERICIA",
                        PersonId = caso.Id,
                        DataTransacao = caso.DataSubmissao,
                        CollectionDate = caso.DataSubmissao,
                        CurrentState = caso.Estado,
                        TotalElapsed = "—",
                        ActiveTime = "—",
                        IdleTime = "—",
                        ElapsedCurrentState = "—"
                    };
                    caso.Nota = $"{caso.Impressoes.Count} impressões reais | {caso.Origem}";
                }
            }
            return casos;
        }

        private static bool TentarMapearCodigoImpressao(string codigoRaw, out int numeroDedo, out bool isPlano, out string nomeDedo, out bool isPrioritaria)
        {
            numeroDedo = 0;
            isPlano = false;
            nomeDedo = null;
            isPrioritaria = false;
            if (string.IsNullOrWhiteSpace(codigoRaw)) return false;

            string codigo = codigoRaw.Trim();
            if (codigo.StartsWith("IMPRESSAO_DIGITAL:", StringComparison.OrdinalIgnoreCase))
            {
                codigo = codigo.Substring("IMPRESSAO_DIGITAL:".Length).Trim();
                isPrioritaria = true;
            }
            else if (codigo.StartsWith("AMARELA:", StringComparison.OrdinalIgnoreCase))
            {
                codigo = codigo.Substring("AMARELA:".Length).Trim();
                isPrioritaria = true;
            }
            else if (codigo.StartsWith("CAMPO_AZUL:", StringComparison.OrdinalIgnoreCase))
            {
                codigo = codigo.Substring("CAMPO_AZUL:".Length).Trim();
                isPrioritaria = false;
            }

            switch (codigo.ToUpperInvariant())
            {
                case "RT": case "F1": numeroDedo = 1; isPlano = false; nomeDedo = "Polegar Direito (Rolado)"; return true;
                case "RI": case "F2": numeroDedo = 2; isPlano = false; nomeDedo = "Indicador Direito (Rolado)"; return true;
                case "RM": case "F3": numeroDedo = 3; isPlano = false; nomeDedo = "Médio Direito (Rolado)"; return true;
                case "RR": case "F4": numeroDedo = 4; isPlano = false; nomeDedo = "Anelar Direito (Rolado)"; return true;
                case "RL": case "F5": numeroDedo = 5; isPlano = false; nomeDedo = "Mínimo Direito (Rolado)"; return true;
                case "LT": case "F6": numeroDedo = 6; isPlano = false; nomeDedo = "Polegar Esquerdo (Rolado)"; return true;
                case "LI": case "F7": numeroDedo = 7; isPlano = false; nomeDedo = "Indicador Esquerdo (Rolado)"; return true;
                case "LM": case "F8": numeroDedo = 8; isPlano = false; nomeDedo = "Médio Esquerdo (Rolado)"; return true;
                case "LR": case "F9": numeroDedo = 9; isPlano = false; nomeDedo = "Anelar Esquerdo (Rolado)"; return true;
                case "LL": case "F10": numeroDedo = 10; isPlano = false; nomeDedo = "Mínimo Esquerdo (Rolado)"; return true;
                case "RT-S": case "S1": numeroDedo = 1; isPlano = true; nomeDedo = "Polegar Direito (Plano)"; return true;
                case "RI-S": case "S2": numeroDedo = 2; isPlano = true; nomeDedo = "Indicador Direito (Plano)"; return true;
                case "RM-S": case "S3": numeroDedo = 3; isPlano = true; nomeDedo = "Médio Direito (Plano)"; return true;
                case "RR-S": case "S4": numeroDedo = 4; isPlano = true; nomeDedo = "Anelar Direito (Plano)"; return true;
                case "RL-S": case "S5": numeroDedo = 5; isPlano = true; nomeDedo = "Mínimo Direito (Plano)"; return true;
                case "LT-S": case "S6": numeroDedo = 6; isPlano = true; nomeDedo = "Polegar Esquerdo (Plano)"; return true;
                case "LI-S": case "S7": numeroDedo = 7; isPlano = true; nomeDedo = "Indicador Esquerdo (Plano)"; return true;
                case "LM-S": case "S8": numeroDedo = 8; isPlano = true; nomeDedo = "Médio Esquerdo (Plano)"; return true;
                case "LR-S": case "S9": numeroDedo = 9; isPlano = true; nomeDedo = "Anelar Esquerdo (Plano)"; return true;
                case "LL-S": case "S10": numeroDedo = 10; isPlano = true; nomeDedo = "Mínimo Esquerdo (Plano)"; return true;
                default: return false;
            }
        }

        private static byte[] RecortarZonaParaPng(Bitmap origem, float xNorm, float yNorm, float wNorm, float hNorm)
        {
            if (origem == null || wNorm <= 0.001f || hNorm <= 0.001f) return null;
            int rx = (int)Math.Round(Math.Max(0f, xNorm) * origem.Width);
            int ry = (int)Math.Round(Math.Max(0f, yNorm) * origem.Height);
            int rw = (int)Math.Round(Math.Min(1f - Math.Max(0f, xNorm), wNorm) * origem.Width);
            int rh = (int)Math.Round(Math.Min(1f - Math.Max(0f, yNorm), hNorm) * origem.Height);
            if (rw < 8 || rh < 8) return null;

            using (var destino = new Bitmap(rw, rh))
            {
                using (var g = Graphics.FromImage(destino))
                {
                    g.Clear(Color.White);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.DrawImage(origem, new Rectangle(0, 0, rw, rh), new Rectangle(rx, ry, rw, rh), GraphicsUnit.Pixel);
                }
                using (var ms = new MemoryStream())
                {
                    destino.Save(ms, ImageFormat.Png);
                    return ms.ToArray();
                }
            }
        }

        private static void CarregarImagensPericia(NpgsqlConnection conn, CasoPericial caso)
        {
            string caminhoBoletim = null;
            long idImagemBoletim = 0;
            var imagensPorSlot = new List<(string slot, string caminho)>();

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT i.id, i.slot, i.chave_arquivo
                    FROM tbl_imagem i
                    JOIN tbl_boletim b ON b.id = i.id_boletim
                    WHERE b.numero_registo = @nr
                    ORDER BY CASE WHEN i.slot = 'FormMz' THEN 0 ELSE 1 END, i.id;";
                cmd.Parameters.AddWithValue("nr", caso.Id);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        long idImg = Convert.ToInt64(reader["id"]);
                        string slot = reader["slot"]?.ToString() ?? "";
                        string caminho = reader["chave_arquivo"]?.ToString();
                        if (string.IsNullOrWhiteSpace(caminho) || !File.Exists(caminho)) continue;
                        imagensPorSlot.Add((slot, caminho));
                        if (slot.Equals("FormMz", StringComparison.OrdinalIgnoreCase) || idImagemBoletim == 0)
                        {
                            idImagemBoletim = idImg;
                            caminhoBoletim = caminho;
                        }
                    }
                }
            }

            if (idImagemBoletim > 0 && !string.IsNullOrWhiteSpace(caminhoBoletim) && File.Exists(caminhoBoletim))
            {
                var zonas = new List<(string codigo, float x, float y, float w, float h, float ang)>();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT z.codigo, z.x, z.y, z.largura, z.altura, z.angulo
                        FROM tbl_zona z
                        JOIN tbl_imagem i ON i.id = z.id_imagem
                        JOIN tbl_boletim b ON b.id = i.id_boletim
                        WHERE b.numero_registo = @nr
                        ORDER BY CASE WHEN z.classe = 'AMARELA' OR z.codigo LIKE 'IMPRESSAO_DIGITAL:%' THEN 0 ELSE 1 END, z.codigo;";
                    cmd.Parameters.AddWithValue("nr", caso.Id);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            zonas.Add((
                                reader["codigo"]?.ToString(),
                                Convert.ToSingle(reader["x"]),
                                Convert.ToSingle(reader["y"]),
                                Convert.ToSingle(reader["largura"]),
                                Convert.ToSingle(reader["altura"]),
                                Convert.ToSingle(reader["angulo"])));
                        }
                    }
                }

                var selecionadas = new Dictionary<string, (int num, bool plano, string nome, float ang, byte[] bytes)>(StringComparer.OrdinalIgnoreCase);
                if (zonas.Count > 0)
                {
                    using (var bmpBoletim = new Bitmap(caminhoBoletim))
                    {
                        foreach (var z in zonas)
                        {
                            if (!TentarMapearCodigoImpressao(z.codigo, out int numDedo, out bool isPlano, out string nomeDedo, out bool isPrioritaria))
                                continue;

                            string chave = (isPlano ? "s" : "f") + numDedo;
                            if (selecionadas.ContainsKey(chave)) continue;

                            byte[] recorte = RecortarZonaParaPng(bmpBoletim, z.x, z.y, z.w, z.h);
                            if (recorte == null || recorte.Length == 0) continue;
                            selecionadas[chave] = (numDedo, isPlano, nomeDedo, z.ang, recorte);
                        }
                    }
                }

                foreach (var kv in selecionadas.OrderBy(k => k.Value.plano).ThenBy(k => k.Value.num))
                {
                    var imp = new ImpressaoDedo
                    {
                        NumeroDedo = kv.Value.num,
                        CodigoDedo = kv.Value.num,
                        NomeDedo = kv.Value.nome,
                        TipoCaptura = kv.Value.plano ? "Plana" : "Rolada",
                        IsPlano = kv.Value.plano,
                        Padrao = "",
                        QualidadeNFIQ = 0,
                        TotalMinucias = 0,
                        Status = "Pendente",
                        AnguloRotacao = kv.Value.ang,
                        ImagemBrutaBytes = kv.Value.bytes
                    };
                    CarregarEdicaoImpressao(caso.Id, imp);
                    caso.Impressoes.Add(imp);
                }
            }

            if (caso.Impressoes.Count == 0 && imagensPorSlot.Count > 0)
            {
                int indice = 1;
                foreach (var item in imagensPorSlot)
                {
                    byte[] bytes = File.ReadAllBytes(item.caminho);
                    caso.Impressoes.Add(new ImpressaoDedo
                    {
                        NumeroDedo = indice,
                        CodigoDedo = indice,
                        NomeDedo = $"{indice}. {item.slot}",
                        TipoCaptura = "Capturada",
                        Padrao = "",
                        QualidadeNFIQ = 0,
                        TotalMinucias = 0,
                        Status = "Pendente",
                        ImagemBrutaBytes = bytes
                    });
                    indice++;
                }
            }
        }

        public static void ConcluirAnalisePericial(CasoPericial caso, string perito, string estado, string observacoes)
        {
            if (caso == null) throw new ArgumentNullException(nameof(caso));
            Inicializar();

            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                long? idBoletim = ObterIdBoletim(conn, tx, caso.Id);
                if (!idBoletim.HasValue) return;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO tbl_analise_pericia
                            (id_boletim, estado, perito_nome, observacoes, concluido_em, atualizado_em)
                        VALUES (@idb, @estado, @perito, @obs, now(), now())
                        ON CONFLICT (id_boletim) DO UPDATE SET
                            estado = excluded.estado,
                            perito_nome = excluded.perito_nome,
                            observacoes = excluded.observacoes,
                            concluido_em = now(),
                            atualizado_em = now();";
                    cmd.Parameters.AddWithValue("idb", idBoletim.Value);
                    cmd.Parameters.AddWithValue("estado", estado);
                    cmd.Parameters.AddWithValue("perito", perito ?? "");
                    cmd.Parameters.AddWithValue("obs", observacoes ?? "");
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE tbl_boletim SET status = @status, atualizado_em = now() WHERE id = @idb;";
                    cmd.Parameters.AddWithValue("status", estado);
                    cmd.Parameters.AddWithValue("idb", idBoletim.Value);
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
            }
        }

        public static List<CandidatoComparacao> CarregarDecisoesComparacao(string numeroRegisto)
        {
            var lista = new List<CandidatoComparacao>();
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return lista;
            Inicializar();

            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT posicao, id_candidato, estado_decisao, decisao,
                           score, visualizado, observacao
                    FROM tbl_comparacao_biometrica
                    WHERE numero_registo = @nr
                    ORDER BY posicao ASC, score DESC;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int decisaoVal = Convert.ToInt32(reader["decisao"]);
                        var decisao = Enum.IsDefined(typeof(TipoDecisaoComparacao), decisaoVal)
                            ? (TipoDecisaoComparacao)decisaoVal
                            : TipoDecisaoComparacao.NoDecision;

                        lista.Add(new CandidatoComparacao
                        {
                            Posicao = Convert.ToInt32(reader["posicao"]),
                            IdCandidato = reader["id_candidato"]?.ToString() ?? "",
                            EstadoDecisao = reader["estado_decisao"]?.ToString() ?? "Sem decisão",
                            Decisao = decisao,
                            Score = Convert.ToInt32(reader["score"]),
                            Visualizado = Convert.ToBoolean(reader["visualizado"]),
                            Observacao = reader["observacao"] == DBNull.Value ? null : reader["observacao"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public static void GuardarDecisoesComparacao(string numeroRegisto,
            IEnumerable<CandidatoComparacao> candidatos, string perito)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto) || candidatos == null) return;
            Inicializar();

            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                long? idBoletim = ObterIdBoletim(conn, tx, numeroRegisto);
                foreach (var cand in candidatos)
                {
                    if (cand == null) continue;
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT INTO tbl_comparacao_biometrica
                                (id_boletim, numero_registo, posicao, id_candidato, estado_decisao,
                                 decisao, score, visualizado, observacao, perito, atualizado_em)
                            VALUES
                                (@idb, @nr, @pos, @id_cand, @estado, @decisao, @score, @visto, @obs, @perito, now())
                            ON CONFLICT (numero_registo, posicao, id_candidato) DO UPDATE SET
                                estado_decisao = excluded.estado_decisao,
                                decisao = excluded.decisao,
                                score = excluded.score,
                                visualizado = excluded.visualizado,
                                observacao = excluded.observacao,
                                perito = excluded.perito,
                                atualizado_em = now();";
                        cmd.Parameters.AddWithValue("idb", (object)idBoletim ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("nr", numeroRegisto);
                        cmd.Parameters.AddWithValue("pos", cand.Posicao);
                        cmd.Parameters.AddWithValue("id_cand", cand.IdCandidato ?? "");
                        cmd.Parameters.AddWithValue("estado", string.IsNullOrWhiteSpace(cand.EstadoDecisao) ? "Sem decisão" : cand.EstadoDecisao);
                        cmd.Parameters.AddWithValue("decisao", (int)cand.Decisao);
                        cmd.Parameters.AddWithValue("score", cand.Score);
                        cmd.Parameters.AddWithValue("visto", cand.Visualizado);
                        cmd.Parameters.AddWithValue("obs", (object)cand.Observacao ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("perito", perito ?? "");
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }

        public static void CarregarEdicaoImpressao(string numeroRegisto, ImpressaoDedo imp)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto) || imp == null) return;
            Inicializar();

            int numDedo = imp.NumeroDedo > 0 ? imp.NumeroDedo : imp.CodigoDedo;
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT brilho, contraste, angulo_rotacao, isento, motivo_isencao,
                           preferencia_composta, limite_minucia, status,
                           bbox_x, bbox_y, bbox_w, bbox_h, minucias_texto
                    FROM tbl_edicao_impressao
                    WHERE numero_registo = @nr AND numero_dedo = @nd AND is_plano = @ip
                    LIMIT 1;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                cmd.Parameters.AddWithValue("nd", numDedo);
                cmd.Parameters.AddWithValue("ip", imp.IsPlano);
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return;
                    imp.Brilho = Convert.ToInt32(reader["brilho"]);
                    imp.Contraste = Convert.ToInt32(reader["contraste"]);
                    imp.AnguloRotacao = Convert.ToSingle(reader["angulo_rotacao"]);
                    imp.Isento = Convert.ToBoolean(reader["isento"]);
                    imp.MotivoIsencao = reader["motivo_isencao"] == DBNull.Value ? string.Empty : reader["motivo_isencao"].ToString();
                    imp.PreferenciaComposta = reader["preferencia_composta"] == DBNull.Value ? "Automático" : reader["preferencia_composta"].ToString();
                    imp.LimiteMinucia = Convert.ToInt32(reader["limite_minucia"]);
                    if (reader["status"] != DBNull.Value && !string.IsNullOrWhiteSpace(reader["status"].ToString()))
                        imp.Status = reader["status"].ToString();

                    float bw = Convert.ToSingle(reader["bbox_w"]);
                    float bh = Convert.ToSingle(reader["bbox_h"]);
                    if (bw > 0.01f && bh > 0.01f)
                        imp.BoundingBoxNormalizado = new RectangleF(Convert.ToSingle(reader["bbox_x"]), Convert.ToSingle(reader["bbox_y"]), bw, bh);

                    string minTxt = reader["minucias_texto"] == DBNull.Value ? string.Empty : reader["minucias_texto"].ToString();
                    var minucias = new List<PointF>();
                    if (!string.IsNullOrWhiteSpace(minTxt))
                    {
                        foreach (var par in minTxt.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            var coords = par.Split(':');
                            if (coords.Length == 2 &&
                                float.TryParse(coords[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float px) &&
                                float.TryParse(coords[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float py))
                                minucias.Add(new PointF(px, py));
                        }
                    }
                    if (minucias.Count > 0)
                    {
                        imp.Minucias = minucias;
                        imp.TotalMinucias = Math.Max(imp.TotalMinucias, minucias.Count);
                    }
                }
            }
        }

        public static void GuardarEdicaoImpressao(string numeroRegisto, ImpressaoDedo imp, string perito)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto) || imp == null) return;
            Inicializar();

            int numDedo = imp.NumeroDedo > 0 ? imp.NumeroDedo : imp.CodigoDedo;
            var box = imp.BoundingBoxNormalizado;
            string minTxt = string.Empty;
            if (imp.Minucias != null && imp.Minucias.Count > 0)
            {
                var partes = new List<string>(imp.Minucias.Count);
                foreach (var p in imp.Minucias)
                    partes.Add(p.X.ToString("0.####", CultureInfo.InvariantCulture) + ":" + p.Y.ToString("0.####", CultureInfo.InvariantCulture));
                minTxt = string.Join(";", partes);
            }

            using (var conn = AbrirConexao())
            {
                long? idBoletim = ObterIdBoletim(conn, null, numeroRegisto);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO tbl_edicao_impressao
                            (id_boletim, numero_registo, numero_dedo, is_plano, brilho, contraste, angulo_rotacao,
                             isento, motivo_isencao, preferencia_composta, limite_minucia, status,
                             bbox_x, bbox_y, bbox_w, bbox_h, minucias_texto, perito, atualizado_em)
                        VALUES
                            (@idb, @nr, @nd, @ip, @brilho, @contraste, @rot, @isento, @motivo, @pref, @lim, @status,
                             @bx, @by, @bw, @bh, @min, @perito, now())
                        ON CONFLICT (numero_registo, numero_dedo, is_plano) DO UPDATE SET
                            brilho = excluded.brilho,
                            contraste = excluded.contraste,
                            angulo_rotacao = excluded.angulo_rotacao,
                            isento = excluded.isento,
                            motivo_isencao = excluded.motivo_isencao,
                            preferencia_composta = excluded.preferencia_composta,
                            limite_minucia = excluded.limite_minucia,
                            status = excluded.status,
                            bbox_x = excluded.bbox_x,
                            bbox_y = excluded.bbox_y,
                            bbox_w = excluded.bbox_w,
                            bbox_h = excluded.bbox_h,
                            minucias_texto = excluded.minucias_texto,
                            perito = excluded.perito,
                            atualizado_em = now();";
                    cmd.Parameters.AddWithValue("idb", (object)idBoletim ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    cmd.Parameters.AddWithValue("nd", numDedo);
                    cmd.Parameters.AddWithValue("ip", imp.IsPlano);
                    cmd.Parameters.AddWithValue("brilho", imp.Brilho);
                    cmd.Parameters.AddWithValue("contraste", imp.Contraste);
                    cmd.Parameters.AddWithValue("rot", (decimal)imp.AnguloRotacao);
                    cmd.Parameters.AddWithValue("isento", imp.Isento);
                    cmd.Parameters.AddWithValue("motivo", imp.MotivoIsencao ?? string.Empty);
                    cmd.Parameters.AddWithValue("pref", imp.PreferenciaComposta ?? "Automático");
                    cmd.Parameters.AddWithValue("lim", imp.LimiteMinucia);
                    cmd.Parameters.AddWithValue("status", imp.Status ?? "OK");
                    cmd.Parameters.AddWithValue("bx", (decimal)box.X);
                    cmd.Parameters.AddWithValue("by", (decimal)box.Y);
                    cmd.Parameters.AddWithValue("bw", (decimal)box.Width);
                    cmd.Parameters.AddWithValue("bh", (decimal)box.Height);
                    cmd.Parameters.AddWithValue("min", minTxt);
                    cmd.Parameters.AddWithValue("perito", perito ?? string.Empty);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Dictionary<string, string> ObterMetadadosTransacao(string numeroRegisto)
        {
            var dados = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return dados;
            Inicializar();

            using (var conn = AbrirConexao())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT v.*, op.nome AS operador_nome
                        FROM vw_captura v
                        LEFT JOIN tbl_operador op ON op.id = v.id_operador
                        WHERE v.numero_registo = @nr
                        LIMIT 1;";
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dados["db.encontrado"] = "Sim";
                            AdicionarSePreenchido(dados, "boletim.estado", reader["status"]);
                            AdicionarSePreenchido(dados, "boletim.submetido_em", reader["submetido_em"]);
                            AdicionarSePreenchido(dados, "boletim.capturado_em", reader["criado_em"]);
                            AdicionarSePreenchido(dados, "pessoa.tipo_registo", reader["tipo_registo"]);
                            AdicionarSePreenchido(dados, "pessoa.nome_completo", reader["nome_completo"]);
                            AdicionarSePreenchido(dados, "pessoa.numero_processo", reader["numero_processo"]);
                            AdicionarSePreenchido(dados, "pessoa.numero_auto", reader["numero_auto"]);
                            AdicionarSePreenchido(dados, "pessoa.provincia", reader["provincia"]);
                            AdicionarSePreenchido(dados, "pessoa.distrito", reader["distrito"]);
                            AdicionarSePreenchido(dados, "operador.nome", reader["operador_nome"]);
                        }
                    }
                }

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT ap.estado, ap.perito_nome, ap.observacoes, ap.concluido_em
                        FROM tbl_analise_pericia ap
                        JOIN tbl_boletim b ON b.id = ap.id_boletim
                        WHERE b.numero_registo = @nr
                        LIMIT 1;";
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            AdicionarSePreenchido(dados, "pericia.estado", reader["estado"]);
                            AdicionarSePreenchido(dados, "pericia.perito", reader["perito_nome"]);
                            AdicionarSePreenchido(dados, "pericia.observacoes", reader["observacoes"]);
                            AdicionarSePreenchido(dados, "pericia.concluido_em", reader["concluido_em"]);
                        }
                    }
                }

                AdicionarContagem(conn, dados, "contagem.imagens_boletim",
                    "SELECT COUNT(*) FROM tbl_imagem i JOIN tbl_boletim b ON b.id = i.id_boletim WHERE b.numero_registo = @nr;", numeroRegisto);
                AdicionarContagem(conn, dados, "contagem.comparacoes_biometricas",
                    "SELECT COUNT(*) FROM tbl_comparacao_biometrica WHERE numero_registo = @nr;", numeroRegisto);
                AdicionarContagem(conn, dados, "contagem.edicoes_impressoes",
                    "SELECT COUNT(*) FROM tbl_edicao_impressao WHERE numero_registo = @nr;", numeroRegisto);
            }
            return dados;
        }

        public static void RegistarEventoWorkflow(string numeroRegisto, string origem, string destino,
            string evento, string operador, string servidor = null)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return;
            Inicializar();
            using (var conn = AbrirConexao())
            {
                long? idBoletim = ObterIdBoletim(conn, null, numeroRegisto);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO tbl_historico_workflow
                            (id_boletim, numero_registo, origem, destino, evento, operador, servidor, data_hora)
                        VALUES (@idb, @nr, @origem, @destino, @evento, @operador, @servidor, now());";
                    cmd.Parameters.AddWithValue("idb", (object)idBoletim ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    cmd.Parameters.AddWithValue("origem", origem ?? "inicio");
                    cmd.Parameters.AddWithValue("destino", destino ?? "controlo_qualidade");
                    cmd.Parameters.AddWithValue("evento", evento ?? "transicao");
                    cmd.Parameters.AddWithValue("operador", operador ?? "sistema");
                    cmd.Parameters.AddWithValue("servidor", string.IsNullOrWhiteSpace(servidor) ? Environment.MachineName : servidor);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<EventoWorkflowTransacao> CarregarHistoricoWorkflow(string numeroRegisto)
        {
            var lista = new List<EventoWorkflowTransacao>();
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return lista;
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT origem, destino, evento, operador, servidor, data_hora
                    FROM tbl_historico_workflow
                    WHERE numero_registo = @nr
                    ORDER BY id ASC;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new EventoWorkflowTransacao
                        {
                            From = reader["origem"]?.ToString() ?? "—",
                            To = reader["destino"]?.ToString() ?? "—",
                            Event = reader["evento"]?.ToString() ?? "—",
                            Operator = reader["operador"]?.ToString() ?? "—",
                            Host = reader["servidor"]?.ToString() ?? Environment.MachineName,
                            DataHora = LerData(reader["data_hora"], null)
                        });
                    }
                }
            }
            return lista;
        }

        public static List<Dictionary<string, string>> CarregarFiltrosFavoritos()
        {
            var lista = new List<Dictionary<string, string>>();
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT nome, id_filtro, dossier_filtro, tipo_filtro, data_filtro,
                           prioridade_filtro, utilizador_filtro, estado_filtro, nota_filtro
                    FROM tbl_filtro_favorito_pericia
                    ORDER BY nome ASC;";
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["nome"] = reader["nome"]?.ToString() ?? "",
                            ["id"] = reader["id_filtro"]?.ToString() ?? "",
                            ["dossier"] = reader["dossier_filtro"]?.ToString() ?? "",
                            ["tipo"] = reader["tipo_filtro"]?.ToString() ?? "",
                            ["data"] = reader["data_filtro"]?.ToString() ?? "",
                            ["prioridade"] = reader["prioridade_filtro"]?.ToString() ?? "",
                            ["utilizador"] = reader["utilizador_filtro"]?.ToString() ?? "",
                            ["estado"] = reader["estado_filtro"]?.ToString() ?? "",
                            ["nota"] = reader["nota_filtro"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return lista;
        }

        public static void GuardarFiltroFavorito(string nome, string idFiltro, string dossierFiltro,
            string tipoFiltro, string dataFiltro, string prioridadeFiltro,
            string utilizadorFiltro, string estadoFiltro, string notaFiltro)
        {
            if (string.IsNullOrWhiteSpace(nome)) return;
            Inicializar();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO tbl_filtro_favorito_pericia
                        (nome, id_filtro, dossier_filtro, tipo_filtro, data_filtro,
                         prioridade_filtro, utilizador_filtro, estado_filtro, nota_filtro, criado_em)
                    VALUES
                        (@nome, @id, @dos, @tipo, @data, @prio, @user, @estado, @nota, now())
                    ON CONFLICT (nome) DO UPDATE SET
                        id_filtro = excluded.id_filtro,
                        dossier_filtro = excluded.dossier_filtro,
                        tipo_filtro = excluded.tipo_filtro,
                        data_filtro = excluded.data_filtro,
                        prioridade_filtro = excluded.prioridade_filtro,
                        utilizador_filtro = excluded.utilizador_filtro,
                        estado_filtro = excluded.estado_filtro,
                        nota_filtro = excluded.nota_filtro;";
                cmd.Parameters.AddWithValue("nome", nome.Trim());
                cmd.Parameters.AddWithValue("id", idFiltro ?? "");
                cmd.Parameters.AddWithValue("dos", dossierFiltro ?? "");
                cmd.Parameters.AddWithValue("tipo", tipoFiltro ?? "");
                cmd.Parameters.AddWithValue("data", dataFiltro ?? "");
                cmd.Parameters.AddWithValue("prio", prioridadeFiltro ?? "");
                cmd.Parameters.AddWithValue("user", utilizadorFiltro ?? "");
                cmd.Parameters.AddWithValue("estado", estadoFiltro ?? "");
                cmd.Parameters.AddWithValue("nota", notaFiltro ?? "");
                cmd.ExecuteNonQuery();
            }
        }

        public static List<Dictionary<string, string>> PesquisarPessoasPericia(
            string personPin, string tipoRegisto, string apelido, string nomeProprio,
            string sexo, DateTime? apos, DateTime? antes, int limite)
        {
            var resultados = new List<Dictionary<string, string>>();
            if (limite <= 0) limite = 50;
            Inicializar();

            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                var sql = new StringBuilder(@"
                    SELECT v.numero_registo, v.nome_completo, v.tipo_registo, v.sexo,
                           v.nascimento, v.criado_em, v.numero_processo, v.numero_auto,
                           v.provincia, v.distrito, v.status AS estado_boletim,
                           op.nome AS operador,
                           (SELECT fonte FROM tbl_imagem im WHERE im.id_boletim = v.id LIMIT 1) AS fonte
                    FROM vw_captura v
                    LEFT JOIN tbl_operador op ON op.id = v.id_operador
                    WHERE 1=1 ");

                if (!string.IsNullOrWhiteSpace(personPin))
                {
                    sql.Append(" AND v.numero_registo ILIKE @pin ");
                    cmd.Parameters.AddWithValue("pin", "%" + personPin.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(tipoRegisto))
                {
                    sql.Append(" AND v.tipo_registo ILIKE @tipo ");
                    cmd.Parameters.AddWithValue("tipo", "%" + tipoRegisto.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(apelido))
                {
                    sql.Append(" AND v.nome_completo ILIKE @apelido ");
                    cmd.Parameters.AddWithValue("apelido", "%" + apelido.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(nomeProprio))
                {
                    sql.Append(" AND v.nome_completo ILIKE @nome ");
                    cmd.Parameters.AddWithValue("nome", "%" + nomeProprio.Trim() + "%");
                }
                if (!string.IsNullOrWhiteSpace(sexo))
                {
                    sql.Append(" AND v.sexo = @sexo ");
                    cmd.Parameters.AddWithValue("sexo", sexo.Trim());
                }
                if (apos.HasValue)
                {
                    sql.Append(" AND v.criado_em >= @apos ");
                    cmd.Parameters.AddWithValue("apos", apos.Value.Date);
                }
                if (antes.HasValue)
                {
                    sql.Append(" AND v.criado_em < @antes ");
                    cmd.Parameters.AddWithValue("antes", antes.Value.Date.AddDays(1));
                }

                sql.Append(" ORDER BY v.criado_em DESC LIMIT @lim;");
                cmd.Parameters.AddWithValue("lim", limite);
                cmd.CommandText = sql.ToString();

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nomeCompleto = reader["nome_completo"]?.ToString() ?? "";
                        string primeiro = nomeCompleto;
                        string ultimo = "";
                        var partes = nomeCompleto.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (partes.Length >= 2)
                        {
                            primeiro = partes[0];
                            ultimo = partes[partes.Length - 1];
                        }

                        resultados.Add(new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["id"] = reader["numero_registo"]?.ToString() ?? "",
                            ["apelido"] = ultimo,
                            ["nome"] = primeiro,
                            ["nome_completo"] = nomeCompleto,
                            ["tipo"] = reader["tipo_registo"]?.ToString() ?? "",
                            ["sexo"] = reader["sexo"]?.ToString() ?? "",
                            ["nascimento"] = FormatData(reader["nascimento"]),
                            ["capturado"] = FormatData(reader["criado_em"]),
                            ["estado"] = reader["estado_boletim"]?.ToString() ?? "",
                            ["agencia"] = reader["fonte"]?.ToString() ?? "SERNIC",
                            ["operador"] = reader["operador"] == DBNull.Value ? "SERNIC" : reader["operador"].ToString(),
                            ["processo"] = reader["numero_processo"]?.ToString() ?? "",
                            ["auto"] = reader["numero_auto"]?.ToString() ?? ""
                        });
                    }
                }
            }
            return resultados;
        }

        public static bool AtualizarAgenciaBoletim(string numeroRegisto, string novaAgencia, string operador)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto) || string.IsNullOrWhiteSpace(novaAgencia))
                return false;
            Inicializar();
            using (var conn = AbrirConexao())
            {
                int afetados;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE tbl_imagem
                        SET fonte = @agencia
                        WHERE id_boletim IN (SELECT id FROM tbl_boletim WHERE numero_registo = @nr);";
                    cmd.Parameters.AddWithValue("agencia", novaAgencia.Trim());
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    afetados = cmd.ExecuteNonQuery();
                }
                if (afetados > 0)
                    RegistarEventoWorkflow(numeroRegisto, "gestao_pessoas", "agencia_atualizada",
                        "Agência alterada para " + novaAgencia.Trim(), operador);
                return afetados > 0;
            }
        }

        public static bool EliminarRegistoPessoa(string numeroRegisto)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return false;
            Inicializar();
            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                long? idBoletim = ObterIdBoletim(conn, tx, numeroRegisto);
                if (!idBoletim.HasValue) return false;

                long idFicha;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "SELECT id_ficha FROM tbl_boletim WHERE id = @b;";
                    cmd.Parameters.AddWithValue("b", idBoletim.Value);
                    idFicha = Convert.ToInt64(cmd.ExecuteScalar());
                }

                ExecutarTx(conn, tx, "DELETE FROM tbl_zona WHERE id_imagem IN (SELECT id FROM tbl_imagem WHERE id_boletim = @b);", idBoletim.Value);
                ExecutarTx(conn, tx, "DELETE FROM tbl_imagem WHERE id_boletim = @b;", idBoletim.Value);
                ExecutarTx(conn, tx, "DELETE FROM tbl_boletim_base WHERE id_boletim = @b;", idBoletim.Value);
                ExecutarTx(conn, tx, "DELETE FROM tbl_boletim_infraccao WHERE id_boletim = @b;", idBoletim.Value);
                ExecutarTx(conn, tx, "DELETE FROM tbl_analise_pericia WHERE id_boletim = @b;", idBoletim.Value);

                int removidos;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "DELETE FROM tbl_boletim WHERE id = @b;";
                    cmd.Parameters.AddWithValue("b", idBoletim.Value);
                    removidos = cmd.ExecuteNonQuery();
                }

                ExecutarTx(conn, tx, "DELETE FROM tbl_documento WHERE id_ficha = @f;", idFicha);
                ExecutarTx(conn, tx, "DELETE FROM tbl_filiacao WHERE id_ficha = @f;", idFicha);
                ExecutarTx(conn, tx, "DELETE FROM tbl_alcunha WHERE id_ficha = @f;", idFicha);

                tx.Commit();
                return removidos > 0;
            }
        }

        // ------------------------------------------------------------------
        // Helpers internos
        // ------------------------------------------------------------------

        private static long GarantirOperador(NpgsqlConnection conn, NpgsqlTransaction tx, int? usuarioId)
        {
            string refExt = usuarioId.HasValue ? "USR-" + usuarioId.Value : "USR-SISTEMA";
            string nome = "Operador SIBINAC";

            if (usuarioId.HasValue)
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "SELECT username, nome FROM tbl_usuario WHERE id = @id LIMIT 1;";
                    cmd.Parameters.AddWithValue("id", (long)usuarioId.Value);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            refExt = r["username"].ToString();
                            nome = r["nome"].ToString();
                        }
                    }
                }
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO tbl_operador (referencia_externa, nome)
                    VALUES (@ref, @nome)
                    ON CONFLICT (referencia_externa) DO UPDATE SET nome = excluded.nome
                    RETURNING id;";
                cmd.Parameters.AddWithValue("ref", refExt);
                cmd.Parameters.AddWithValue("nome", nome);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static long ObterOuCriarCatalogo(NpgsqlConnection conn, NpgsqlTransaction tx, string tabela, string nome)
        {
            string limpo = nome.Trim();
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"SELECT id FROM {tabela} WHERE LOWER(nome) = LOWER(@n) LIMIT 1;";
                cmd.Parameters.AddWithValue("n", limpo);
                var existing = cmd.ExecuteScalar();
                if (existing != null && existing != DBNull.Value) return Convert.ToInt64(existing);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"INSERT INTO {tabela} (nome) VALUES (@n) ON CONFLICT (nome) DO UPDATE SET nome = excluded.nome RETURNING id;";
                cmd.Parameters.AddWithValue("n", limpo);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static long? ObterOuCriarCatalogoNullable(NpgsqlConnection conn, NpgsqlTransaction tx, string tabela, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return null;
            return ObterOuCriarCatalogo(conn, tx, tabela, nome);
        }

        private static long? CriarMorada(NpgsqlConnection conn, NpgsqlTransaction tx, BoletimCaptura d)
        {
            if (string.IsNullOrWhiteSpace(d.Provincia) &&
                string.IsNullOrWhiteSpace(d.Distrito) &&
                string.IsNullOrWhiteSpace(d.PostoAdministrativo) &&
                string.IsNullOrWhiteSpace(d.Localidade) &&
                string.IsNullOrWhiteSpace(d.Residencia))
                return null;

            long? idProv = null, idDist = null, idPosto = null, idLoc = null;
            if (!string.IsNullOrWhiteSpace(d.Provincia))
                idProv = ObterOuCriarCatalogo(conn, tx, "tbl_provincia", d.Provincia);

            if (idProv.HasValue && !string.IsNullOrWhiteSpace(d.Distrito))
                idDist = ObterOuCriarFilho(conn, tx, "tbl_distrito", "id_provincia", idProv.Value, d.Distrito);

            if (idDist.HasValue && !string.IsNullOrWhiteSpace(d.PostoAdministrativo))
                idPosto = ObterOuCriarFilho(conn, tx, "tbl_posto", "id_distrito", idDist.Value, d.PostoAdministrativo);

            if (idPosto.HasValue && !string.IsNullOrWhiteSpace(d.Localidade))
                idLoc = ObterOuCriarFilho(conn, tx, "tbl_localidade", "id_posto", idPosto.Value, d.Localidade);

            // tbl_morada exige no máximo 1 nível preenchido (o mais específico conhecido)
            long? p = null, dist = null, po = null, loc = null;
            if (idLoc.HasValue) loc = idLoc;
            else if (idPosto.HasValue) po = idPosto;
            else if (idDist.HasValue) dist = idDist;
            else if (idProv.HasValue) p = idProv;

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO tbl_morada (id_provincia, id_distrito, id_posto, id_localidade, residencia)
                    VALUES (@p, @d, @po, @l, @res)
                    RETURNING id;";
                cmd.Parameters.AddWithValue("p", (object)p ?? DBNull.Value);
                cmd.Parameters.AddWithValue("d", (object)dist ?? DBNull.Value);
                cmd.Parameters.AddWithValue("po", (object)po ?? DBNull.Value);
                cmd.Parameters.AddWithValue("l", (object)loc ?? DBNull.Value);
                cmd.Parameters.AddWithValue("res", NullIfEmpty(d.Residencia));
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static long ObterOuCriarFilho(NpgsqlConnection conn, NpgsqlTransaction tx, string tabela, string colPai, long idPai, string nome)
        {
            string limpo = nome.Trim();
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"SELECT id FROM {tabela} WHERE {colPai} = @pai AND LOWER(nome) = LOWER(@n) LIMIT 1;";
                cmd.Parameters.AddWithValue("pai", idPai);
                cmd.Parameters.AddWithValue("n", limpo);
                var existing = cmd.ExecuteScalar();
                if (existing != null && existing != DBNull.Value) return Convert.ToInt64(existing);
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"INSERT INTO {tabela} ({colPai}, nome) VALUES (@pai, @n) RETURNING id;";
                cmd.Parameters.AddWithValue("pai", idPai);
                cmd.Parameters.AddWithValue("n", limpo);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static void InserirFiliacao(NpgsqlConnection conn, NpgsqlTransaction tx, long idFicha, string vinculo, string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO tbl_filiacao (id_ficha, vinculo, nome_declarado)
                    VALUES (@f, @v, @n)
                    ON CONFLICT (id_ficha, vinculo) DO UPDATE SET nome_declarado = excluded.nome_declarado;";
                cmd.Parameters.AddWithValue("f", idFicha);
                cmd.Parameters.AddWithValue("v", vinculo);
                cmd.Parameters.AddWithValue("n", nome.Trim());
                cmd.ExecuteNonQuery();
            }
        }

        private static long? CriarReferenciaSimples(NpgsqlConnection conn, NpgsqlTransaction tx, string tabela, string numero)
        {
            if (string.IsNullOrWhiteSpace(numero)) return null;
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = $"INSERT INTO {tabela} (numero) VALUES (@n) RETURNING id;";
                cmd.Parameters.AddWithValue("n", numero.Trim());
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
        }

        private static long? ObterIdBoletim(NpgsqlConnection conn, NpgsqlTransaction tx, string numeroRegisto)
        {
            using (var cmd = conn.CreateCommand())
            {
                if (tx != null) cmd.Transaction = tx;
                cmd.CommandText = "SELECT id FROM tbl_boletim WHERE numero_registo = @nr LIMIT 1;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto.Trim());
                var v = cmd.ExecuteScalar();
                return (v == null || v == DBNull.Value) ? (long?)null : Convert.ToInt64(v);
            }
        }

        private static void ExecutarTx(NpgsqlConnection conn, NpgsqlTransaction tx, string sql, long id)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("b", id);
                cmd.Parameters.AddWithValue("f", id);
                cmd.ExecuteNonQuery();
            }
        }

        private static string NormalizarSlotImagem(string slot)
        {
            if (string.IsNullOrWhiteSpace(slot)) return null;
            if (slot.Equals("FormMz", StringComparison.OrdinalIgnoreCase) || slot.IndexOf("Frente", StringComparison.OrdinalIgnoreCase) >= 0) return "FormMz";
            if (slot.Equals("Foto", StringComparison.OrdinalIgnoreCase)) return "Foto";
            if (slot.Equals("Foto1", StringComparison.OrdinalIgnoreCase)) return "Foto1";
            if (slot.Equals("Foto2", StringComparison.OrdinalIgnoreCase)) return "Foto2";
            return null;
        }

        private static string DeterminarOrigemTexto(string fonte)
        {
            if ((fonte ?? "").IndexOf("scanner", StringComparison.OrdinalIgnoreCase) >= 0) return "scanner";
            if ((fonte ?? "").IndexOf("demo", StringComparison.OrdinalIgnoreCase) >= 0) return "demonstracao";
            return "importacao";
        }

        private static OrigemAquisicao DeterminarOrigem(string fonte)
        {
            if ((fonte ?? "").IndexOf("scanner", StringComparison.OrdinalIgnoreCase) >= 0) return OrigemAquisicao.Scanner;
            if ((fonte ?? "").IndexOf("nist", StringComparison.OrdinalIgnoreCase) >= 0) return OrigemAquisicao.NIST;
            return OrigemAquisicao.Imagem;
        }

        private static bool? ParseBoolNullable(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return null;
            s = s.Trim().ToLowerInvariant();
            if (s == "sim" || s == "true" || s == "1") return true;
            if (s == "não" || s == "nao" || s == "false" || s == "0") return false;
            return null;
        }

        private static object NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? (object)DBNull.Value : s.Trim();

        private static string CalcularSha256Hex(byte[] dados)
        {
            using (var sha = SHA256.Create())
            {
                var hash = sha.ComputeHash(dados);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (var b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static string FormatData(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "";
            if (valor is DateTime dt) return dt.ToString("yyyy-MM-dd HH:mm:ss");
            if (valor is DateTimeOffset dto) return dto.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
            return valor.ToString();
        }

        private static DateTime LerData(object submetido, object capturado)
        {
            if (submetido is DateTime dt1) return dt1;
            if (submetido is DateTimeOffset dto1) return dto1.ToLocalTime().DateTime;
            if (capturado is DateTime dt2) return dt2;
            if (capturado is DateTimeOffset dto2) return dto2.ToLocalTime().DateTime;
            if (DateTime.TryParse(submetido?.ToString(), out DateTime d)) return d;
            if (DateTime.TryParse(capturado?.ToString(), out d)) return d;
            return DateTime.Now;
        }

        private static void AdicionarSePreenchido(Dictionary<string, string> dados, string chave, object valor)
        {
            string texto = FormatData(valor).Trim();
            if (texto.Length > 0) dados[chave] = texto;
        }

        private static void AdicionarContagem(NpgsqlConnection conn, Dictionary<string, string> dados,
            string chave, string sql, string numeroRegisto)
        {
            try
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = sql;
                    cmd.Parameters.AddWithValue("nr", numeroRegisto);
                    object resultado = cmd.ExecuteScalar();
                    if (resultado != null && resultado != DBNull.Value)
                        dados[chave] = Convert.ToInt32(resultado).ToString();
                }
            }
            catch { }
        }

        // =====================================================================
        // Boletins Digitalizados (tbl_boletim_digitalizado)
        // =====================================================================

        public static void GarantirTabelaBoletimDigitalizado(NpgsqlConnection conn, NpgsqlTransaction tx = null)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS sibinac.tbl_boletim_digitalizado (
                        id                    BIGINT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
                        numero_registo        VARCHAR(80)  UNIQUE NOT NULL,
                        client_operation_id   UUID         NULL,
                        tipo_registo          VARCHAR(80)  NULL,
                        procurado             VARCHAR(20)  NULL,
                        numero_processo       VARCHAR(120) NULL,
                        numero_auto           VARCHAR(120) NULL,
                        tipo_boletim          VARCHAR(80)  NULL,
                        tipo_impressoes       VARCHAR(80)  NULL,
                        resolucao_ppi         INTEGER      NOT NULL DEFAULT 500,
                        usar_adf              BOOLEAN      NOT NULL DEFAULT FALSE,
                        fonte                 VARCHAR(200) NULL,
                        nome_completo         VARCHAR(250) NOT NULL,
                        alcunha               VARCHAR(150) NULL,
                        nome_pai              VARCHAR(250) NULL,
                        nome_mae              VARCHAR(250) NULL,
                        data_nascimento       VARCHAR(40)  NULL,
                        numero_bi             VARCHAR(80)  NULL,
                        naturalidade          VARCHAR(150) NULL,
                        nacionalidade         VARCHAR(100) NULL,
                        provincia             VARCHAR(120) NULL,
                        distrito              VARCHAR(120) NULL,
                        posto_administrativo  VARCHAR(120) NULL,
                        localidade            VARCHAR(150) NULL,
                        residencia            VARCHAR(250) NULL,
                        estado_civil          VARCHAR(60)  NULL,
                        sexo                  VARCHAR(30)  NULL,
                        infracoes             TEXT         NULL,
                        imagem_frente         BYTEA        NULL,
                        imagem_verso          BYTEA        NULL,
                        frente_dimensoes      VARCHAR(50)  NULL,
                        verso_dimensoes       VARCHAR(50)  NULL,
                        status                VARCHAR(40)  NOT NULL DEFAULT 'Digitalizado',
                        operador_nome         VARCHAR(150) NULL,
                        operador_perfil       VARCHAR(80)  NULL,
                        criado_em             TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
                        atualizado_em         TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
                        capturado_em          TIMESTAMPTZ  NULL
                    );
                    CREATE INDEX IF NOT EXISTS idx_boletim_dig_status_data
                        ON sibinac.tbl_boletim_digitalizado (status, criado_em DESC);
                    CREATE INDEX IF NOT EXISTS idx_boletim_dig_nome
                        ON sibinac.tbl_boletim_digitalizado (UPPER(nome_completo));
                    CREATE INDEX IF NOT EXISTS idx_boletim_dig_bi
                        ON sibinac.tbl_boletim_digitalizado (UPPER(COALESCE(numero_bi, '')));
                    CREATE UNIQUE INDEX IF NOT EXISTS ux_boletim_dig_client_operation_id
                        ON sibinac.tbl_boletim_digitalizado (client_operation_id)
                        WHERE client_operation_id IS NOT NULL;";
                cmd.ExecuteNonQuery();
            }
        }

        public static long SalvarBoletimDigitalizado(BoletimDigitalizado registo)
        {
            if (registo == null) throw new ArgumentNullException(nameof(registo));
            if (string.IsNullOrWhiteSpace(registo.NumeroRegisto))
                throw new InvalidOperationException("O Número de Registo é obrigatório.");
            if (string.IsNullOrWhiteSpace(registo.NomeCompleto))
                throw new InvalidOperationException("O Nome Completo é obrigatório.");

            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                GarantirTabelaBoletimDigitalizado(conn, tx);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO sibinac.tbl_boletim_digitalizado (
                            numero_registo, client_operation_id, tipo_registo, procurado,
                            numero_processo, numero_auto, tipo_boletim, tipo_impressoes,
                            resolucao_ppi, usar_adf, fonte,
                            nome_completo, alcunha, nome_pai, nome_mae, data_nascimento,
                            numero_bi, naturalidade, nacionalidade, provincia, distrito,
                            posto_administrativo, localidade, residencia, estado_civil, sexo,
                            infracoes, imagem_frente, imagem_verso, frente_dimensoes, verso_dimensoes,
                            status, operador_nome, operador_perfil, criado_em, atualizado_em
                        ) VALUES (
                            @nr, @opid, @tipo_reg, @proc,
                            @nproc, @nauto, @tbol, @timp,
                            @ppi, @adf, @fonte,
                            @nome, @alc, @pai, @mae, @dnasc,
                            @bi, @nat, @nac, @prov, @dist,
                            @posto, @loc, @res, @eciv, @sexo,
                            @infr, @img_f, @img_v, @dim_f, @dim_v,
                            @status, @op_nome, @op_perf, NOW(), NOW()
                        )
                        ON CONFLICT (numero_registo) DO UPDATE SET
                            tipo_registo         = EXCLUDED.tipo_registo,
                            procurado            = EXCLUDED.procurado,
                            numero_processo      = EXCLUDED.numero_processo,
                            numero_auto          = EXCLUDED.numero_auto,
                            tipo_boletim         = EXCLUDED.tipo_boletim,
                            tipo_impressoes      = EXCLUDED.tipo_impressoes,
                            resolucao_ppi        = EXCLUDED.resolucao_ppi,
                            usar_adf             = EXCLUDED.usar_adf,
                            fonte                = EXCLUDED.fonte,
                            nome_completo        = EXCLUDED.nome_completo,
                            alcunha              = EXCLUDED.alcunha,
                            nome_pai             = EXCLUDED.nome_pai,
                            nome_mae             = EXCLUDED.nome_mae,
                            data_nascimento      = EXCLUDED.data_nascimento,
                            numero_bi            = EXCLUDED.numero_bi,
                            naturalidade         = EXCLUDED.naturalidade,
                            nacionalidade        = EXCLUDED.nacionalidade,
                            provincia            = EXCLUDED.provincia,
                            distrito             = EXCLUDED.distrito,
                            posto_administrativo = EXCLUDED.posto_administrativo,
                            localidade           = EXCLUDED.localidade,
                            residencia           = EXCLUDED.residencia,
                            estado_civil         = EXCLUDED.estado_civil,
                            sexo                 = EXCLUDED.sexo,
                            infracoes            = EXCLUDED.infracoes,
                            imagem_frente        = EXCLUDED.imagem_frente,
                            imagem_verso         = EXCLUDED.imagem_verso,
                            frente_dimensoes     = EXCLUDED.frente_dimensoes,
                            verso_dimensoes      = EXCLUDED.verso_dimensoes,
                            operador_nome        = EXCLUDED.operador_nome,
                            operador_perfil      = EXCLUDED.operador_perfil,
                            atualizado_em        = NOW()
                        RETURNING id;";

                    cmd.Parameters.AddWithValue("nr", registo.NumeroRegisto.Trim());
                    cmd.Parameters.AddWithValue("opid", registo.ClientOperationId == Guid.Empty ? (object)Guid.NewGuid() : registo.ClientOperationId);
                    cmd.Parameters.AddWithValue("tipo_reg", (object)NullIfEmpty(registo.TipoRegisto) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("proc", (object)NullIfEmpty(registo.Procurado) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nproc", (object)NullIfEmpty(registo.NumeroProcesso) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nauto", (object)NullIfEmpty(registo.NumeroAuto) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("tbol", (object)NullIfEmpty(registo.TipoBoletim) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("timp", (object)NullIfEmpty(registo.TipoImpressoes) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ppi", registo.ResolucaoPpi > 0 ? registo.ResolucaoPpi : 500);
                    cmd.Parameters.AddWithValue("adf", registo.UsarAdf);
                    cmd.Parameters.AddWithValue("fonte", (object)NullIfEmpty(registo.Fonte) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nome", registo.NomeCompleto.Trim());
                    cmd.Parameters.AddWithValue("alc", (object)NullIfEmpty(registo.Alcunha) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("pai", (object)NullIfEmpty(registo.NomePai) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("mae", (object)NullIfEmpty(registo.NomeMae) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("dnasc", (object)NullIfEmpty(registo.DataNascimento) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("bi", (object)NullIfEmpty(registo.NumeroBI) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nat", (object)NullIfEmpty(registo.Naturalidade) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nac", (object)NullIfEmpty(registo.Nacionalidade) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("prov", (object)NullIfEmpty(registo.Provincia) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("dist", (object)NullIfEmpty(registo.Distrito) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("posto", (object)NullIfEmpty(registo.PostoAdministrativo) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("loc", (object)NullIfEmpty(registo.Localidade) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("res", (object)NullIfEmpty(registo.Residencia) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("eciv", (object)NullIfEmpty(registo.EstadoCivil) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("sexo", (object)NullIfEmpty(registo.Sexo) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("infr", (object)NullIfEmpty(registo.Infracoes) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("img_f", registo.ImagemFrente != null && registo.ImagemFrente.Length > 0 ? (object)registo.ImagemFrente : DBNull.Value);
                    cmd.Parameters.AddWithValue("img_v", registo.ImagemVerso != null && registo.ImagemVerso.Length > 0 ? (object)registo.ImagemVerso : DBNull.Value);
                    cmd.Parameters.AddWithValue("dim_f", (object)NullIfEmpty(registo.FrenteDimensoes) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("dim_v", (object)NullIfEmpty(registo.VersoDimensoes) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("status", string.IsNullOrWhiteSpace(registo.Status) ? "Digitalizado" : registo.Status);
                    cmd.Parameters.AddWithValue("op_nome", (object)NullIfEmpty(registo.OperadorNome) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("op_perf", (object)NullIfEmpty(registo.OperadorPerfil) ?? DBNull.Value);

                    long id = Convert.ToInt64(cmd.ExecuteScalar());
                    tx.Commit();
                    registo.Id = id;
                    return id;
                }
            }
        }

        public static List<BoletimDigitalizado> ListarBoletinsDigitalizados(string filtroTexto = null, string status = null)
        {
            var lista = new List<BoletimDigitalizado>();
            using (var conn = AbrirConexao())
            {
                GarantirTabelaBoletimDigitalizado(conn);
                using (var cmd = conn.CreateCommand())
                {
                    var sql = new StringBuilder(@"
                        SELECT d.id, d.numero_registo, d.tipo_registo, d.procurado,
                               d.numero_processo, d.numero_auto, d.tipo_boletim, d.tipo_impressoes,
                               d.resolucao_ppi, d.usar_adf, d.fonte,
                               d.nome_completo, d.alcunha, d.nome_pai, d.nome_mae, d.data_nascimento,
                               d.numero_bi, d.naturalidade, d.nacionalidade, d.provincia, d.distrito,
                               d.posto_administrativo, d.localidade, d.residencia, d.estado_civil, d.sexo,
                               d.infracoes, d.frente_dimensoes, d.verso_dimensoes,
                               (d.imagem_frente IS NOT NULL AND octet_length(d.imagem_frente) > 0) AS tem_frente,
                               (d.imagem_verso IS NOT NULL AND octet_length(d.imagem_verso) > 0) AS tem_verso,
                               d.status, d.operador_nome, d.operador_perfil, d.criado_em, d.atualizado_em,
                               COALESCE(d.capturado_em, (
                                   SELECT MAX(b.criado_em)
                                   FROM tbl_boletim b
                                   WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                               )) AS capturado_em,
                               EXISTS (
                                   SELECT 1
                                   FROM tbl_boletim b
                                   WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                               ) AS capturado_bd
                        FROM sibinac.tbl_boletim_digitalizado d
                        WHERE 1=1");

                    if (!string.IsNullOrWhiteSpace(status) && !string.Equals(status, "Todos", StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(status.Trim(), "Capturado", StringComparison.OrdinalIgnoreCase))
                        {
                            sql.Append(@" AND (
                                UPPER(COALESCE(d.status, '')) = 'CAPTURADO'
                                OR EXISTS (
                                    SELECT 1 FROM tbl_boletim b
                                    WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                                )
                            )");
                        }
                        else if (string.Equals(status.Trim(), "Digitalizado", StringComparison.OrdinalIgnoreCase))
                        {
                            sql.Append(@" AND (
                                UPPER(COALESCE(d.status, '')) <> 'CAPTURADO'
                                AND NOT EXISTS (
                                    SELECT 1 FROM tbl_boletim b
                                    WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                                )
                            )");
                        }
                        else
                        {
                            sql.Append(" AND d.status = @status");
                            cmd.Parameters.AddWithValue("status", status.Trim());
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(filtroTexto))
                    {
                        sql.Append(@" AND (
                            UPPER(d.numero_registo) LIKE @q OR
                            UPPER(d.nome_completo) LIKE @q OR
                            UPPER(COALESCE(d.numero_bi, '')) LIKE @q OR
                            UPPER(COALESCE(d.numero_processo, '')) LIKE @q OR
                            UPPER(COALESCE(d.numero_auto, '')) LIKE @q
                        )");
                        cmd.Parameters.AddWithValue("q", "%" + filtroTexto.Trim().ToUpperInvariant() + "%");
                    }

                    sql.Append(" ORDER BY d.criado_em DESC LIMIT 500;");
                    cmd.CommandText = sql.ToString();

                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            lista.Add(LerBoletimDigitalizadoMetadados(r));
                        }
                    }
                }
            }
            return lista;
        }

        public static BoletimDigitalizado ObterBoletimDigitalizadoPorId(long id)
        {
            using (var conn = AbrirConexao())
            {
                GarantirTabelaBoletimDigitalizado(conn);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT d.id, d.numero_registo, d.tipo_registo, d.procurado,
                               d.numero_processo, d.numero_auto, d.tipo_boletim, d.tipo_impressoes,
                               d.resolucao_ppi, d.usar_adf, d.fonte,
                               d.nome_completo, d.alcunha, d.nome_pai, d.nome_mae, d.data_nascimento,
                               d.numero_bi, d.naturalidade, d.nacionalidade, d.provincia, d.distrito,
                               d.posto_administrativo, d.localidade, d.residencia, d.estado_civil, d.sexo,
                               d.infracoes, d.frente_dimensoes, d.verso_dimensoes,
                               (d.imagem_frente IS NOT NULL AND octet_length(d.imagem_frente) > 0) AS tem_frente,
                               (d.imagem_verso IS NOT NULL AND octet_length(d.imagem_verso) > 0) AS tem_verso,
                               d.status, d.operador_nome, d.operador_perfil, d.criado_em, d.atualizado_em,
                               COALESCE(d.capturado_em, (
                                   SELECT MAX(b.criado_em)
                                   FROM tbl_boletim b
                                   WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                               )) AS capturado_em,
                               EXISTS (
                                   SELECT 1
                                   FROM tbl_boletim b
                                   WHERE UPPER(TRIM(b.numero_registo)) = UPPER(TRIM(d.numero_registo))
                               ) AS capturado_bd,
                               d.imagem_frente, d.imagem_verso
                        FROM sibinac.tbl_boletim_digitalizado d
                        WHERE d.id = @id
                        LIMIT 1;";
                    cmd.Parameters.AddWithValue("id", id);

                    using (var r = cmd.ExecuteReader())
                    {
                        if (!r.Read()) return null;
                        var b = LerBoletimDigitalizadoMetadados(r);
                        int ordF = r.GetOrdinal("imagem_frente");
                        int ordV = r.GetOrdinal("imagem_verso");
                        if (!r.IsDBNull(ordF)) b.ImagemFrente = (byte[])r.GetValue(ordF);
                        if (!r.IsDBNull(ordV)) b.ImagemVerso = (byte[])r.GetValue(ordV);
                        return b;
                    }
                }
            }
        }

        public static void MarcarBoletimDigitalizadoComoCapturado(long id)
        {
            if (id <= 0) return;
            using (var conn = AbrirConexao())
            {
                GarantirTabelaBoletimDigitalizado(conn);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        UPDATE sibinac.tbl_boletim_digitalizado
                        SET status = 'Capturado', capturado_em = NOW(), atualizado_em = NOW()
                        WHERE id = @id;";
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void EliminarBoletimDigitalizado(long id)
        {
            if (id <= 0) return;
            using (var conn = AbrirConexao())
            {
                GarantirTabelaBoletimDigitalizado(conn);
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "DELETE FROM sibinac.tbl_boletim_digitalizado WHERE id = @id;";
                    cmd.Parameters.AddWithValue("id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static BoletimDigitalizado LerBoletimDigitalizadoMetadados(NpgsqlDataReader r)
        {
            string Str(string col)
            {
                int o = r.GetOrdinal(col);
                return r.IsDBNull(o) ? null : r.GetValue(o).ToString();
            }
            DateTime Dt(string col)
            {
                int o = r.GetOrdinal(col);
                if (r.IsDBNull(o)) return DateTime.Now;
                object v = r.GetValue(o);
                if (v is DateTime d) return d;
                if (v is DateTimeOffset dto) return dto.ToLocalTime().DateTime;
                return DateTime.Now;
            }
            int oCap = r.GetOrdinal("capturado_em");
            DateTime? capturado = null;
            if (!r.IsDBNull(oCap))
            {
                object vc = r.GetValue(oCap);
                if (vc is DateTime dc) capturado = dc;
                else if (vc is DateTimeOffset dtoc) capturado = dtoc.ToLocalTime().DateTime;
            }

            bool capturadoBd = false;
            try
            {
                int oCapBd = r.GetOrdinal("capturado_bd");
                capturadoBd = !r.IsDBNull(oCapBd) && Convert.ToBoolean(r["capturado_bd"]);
            }
            catch { }

            string statusBd = Str("status") ?? "Digitalizado";
            bool jaCapturado = capturadoBd || string.Equals(statusBd, "Capturado", StringComparison.OrdinalIgnoreCase);

            return new BoletimDigitalizado
            {
                Id = Convert.ToInt64(r["id"]),
                NumeroRegisto = Str("numero_registo"),
                TipoRegisto = Str("tipo_registo"),
                Procurado = Str("procurado"),
                NumeroProcesso = Str("numero_processo"),
                NumeroAuto = Str("numero_auto"),
                TipoBoletim = Str("tipo_boletim"),
                TipoImpressoes = Str("tipo_impressoes"),
                ResolucaoPpi = r.IsDBNull(r.GetOrdinal("resolucao_ppi")) ? 500 : Convert.ToInt32(r["resolucao_ppi"]),
                UsarAdf = !r.IsDBNull(r.GetOrdinal("usar_adf")) && Convert.ToBoolean(r["usar_adf"]),
                Fonte = Str("fonte"),
                NomeCompleto = Str("nome_completo"),
                Alcunha = Str("alcunha"),
                NomePai = Str("nome_pai"),
                NomeMae = Str("nome_mae"),
                DataNascimento = Str("data_nascimento"),
                NumeroBI = Str("numero_bi"),
                Naturalidade = Str("naturalidade"),
                Nacionalidade = Str("nacionalidade"),
                Provincia = Str("provincia"),
                Distrito = Str("distrito"),
                PostoAdministrativo = Str("posto_administrativo"),
                Localidade = Str("localidade"),
                Residencia = Str("residencia"),
                EstadoCivil = Str("estado_civil"),
                Sexo = Str("sexo"),
                Infracoes = Str("infracoes"),
                FrenteDimensoes = Str("frente_dimensoes"),
                VersoDimensoes = Str("verso_dimensoes"),
                TemFrente = !r.IsDBNull(r.GetOrdinal("tem_frente")) && Convert.ToBoolean(r["tem_frente"]),
                TemVerso = !r.IsDBNull(r.GetOrdinal("tem_verso")) && Convert.ToBoolean(r["tem_verso"]),
                Status = jaCapturado ? "Capturado" : statusBd,
                JaCapturadoNaBd = jaCapturado,
                OperadorNome = Str("operador_nome"),
                OperadorPerfil = Str("operador_perfil"),
                CriadoEm = Dt("criado_em"),
                AtualizadoEm = Dt("atualizado_em"),
                CapturadoEm = capturado
            };
        }
    }
}
