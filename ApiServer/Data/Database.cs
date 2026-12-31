using System.Security.Cryptography;
using System.Text;
using System.Globalization;
using Npgsql;

namespace Sibinac.Api.Data
{
    public enum AtualizacaoMembrosGrupoResultado
    {
        Sucesso,
        GrupoNaoEncontrado,
        UsuarioNaoEncontrado,
        UsuarioFicariaSemGrupo
    }

    /// <summary>
    /// Acesso à base de dados PostgreSQL central do SIBINAC (schema sibinac).
    /// A string de ligação é definida em appsettings.json → Database:ConnectionString
    /// ou na variável de ambiente SIBINAC_PG_CONNECTION.
    /// </summary>
    public static class Database
    {
        private const string DefaultConnectionString =
            "Host=localhost;Port=5432;Database=sibinac_db;Username=postgres;Password=postgres;Search Path=sibinac";

        private static string? _connectionString;
        private static readonly object _lock = new object();
        private static bool _inicializado;
        private const int PasswordHashIterations = 210_000;

        public static string DbPath => ConnectionString;

        public static string ConnectionString
        {
            get
            {
                if (_connectionString != null) return _connectionString;
                lock (_lock)
                {
                    if (_connectionString == null)
                        _connectionString = ResolverConnectionString(null);
                }
                return _connectionString;
            }
        }

        private static string ResolverConnectionString(string? configurado)
        {
            if (string.IsNullOrWhiteSpace(configurado))
                configurado = Environment.GetEnvironmentVariable("SIBINAC_PG_CONNECTION");

            if (!string.IsNullOrWhiteSpace(configurado) &&
                (configurado.Contains("Host=", StringComparison.OrdinalIgnoreCase) ||
                 configurado.Contains("Server=", StringComparison.OrdinalIgnoreCase)))
            {
                if (!configurado.Contains("Search Path=", StringComparison.OrdinalIgnoreCase))
                    configurado = configurado.TrimEnd(';') + ";Search Path=sibinac";
                return configurado;
            }

            return DefaultConnectionString;
        }

        /// <summary>Define a string de ligação PostgreSQL (chamado no arranque).</summary>
        public static void ConfigurarCaminho(string? configurado)
        {
            lock (_lock)
            {
                _connectionString = ResolverConnectionString(configurado);
                _inicializado = false;
            }
        }

        public static void Inicializar()
        {
            lock (_lock)
            {
                if (_inicializado) return;

                using var conn = Open();
                GarantirEsquema(conn);
                GarantirIdentificadorBaseDeDados(conn);
                SemearAdmin(conn);
                _inicializado = true;
            }
        }

        public static NpgsqlConnection Open()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SET search_path TO sibinac, pg_catalog;";
            cmd.ExecuteNonQuery();
            return conn;
        }

        public static string ObterIdentificadorBaseDeDados()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT database_id FROM tbl_database_info WHERE id = 1;";
            return Convert.ToString(cmd.ExecuteScalar()) ?? "";
        }

        private static void GarantirIdentificadorBaseDeDados(NpgsqlConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO tbl_database_info (id, database_id)
                VALUES (1, @id)
                ON CONFLICT (id) DO NOTHING;";
            cmd.Parameters.AddWithValue("id", Guid.NewGuid().ToString("N"));
            cmd.ExecuteNonQuery();
        }

        private static void GarantirEsquema(NpgsqlConnection conn)
        {
            // Verifica que o schema sibinac criado pelo script actualizado está disponível.
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT COUNT(*)
                FROM information_schema.tables
                WHERE table_schema = 'sibinac' AND table_name = 'tbl_usuario';";
            var existe = Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0;
            if (!existe)
            {
                throw new InvalidOperationException(
                    "O schema PostgreSQL 'sibinac' ou a tabela 'tbl_usuario' não existem. " +
                    "Execute Database/migracao_usuarios_sibinac.sql na base PostgreSQL 'sibinac' antes de iniciar a API.");
            }

            cmd.CommandText = @"
                SELECT COUNT(*)
                FROM information_schema.tables
                WHERE table_schema = 'sibinac' AND table_name = 'tbl_usuario_grupo';";
            if (Convert.ToInt64(cmd.ExecuteScalar() ?? 0) == 0)
            {
                throw new InvalidOperationException(
                    "A relação de grupos de utilizadores não está inicializada. " +
                    "Execute Database/migracao_grupos_multiplos.sql na base PostgreSQL 'sibinac'.");
            }

            cmd.CommandText = @"
                ALTER TABLE sibinac.tbl_usuario
                ADD COLUMN IF NOT EXISTS password_changed_at timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP;";
            cmd.ExecuteNonQuery();
        }

        private static void SemearAdmin(NpgsqlConnection conn)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM tbl_usuario;";
            if (Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0) return;

            cmd.CommandText = "SELECT id FROM tbl_grupo WHERE nome = 'Administradores' LIMIT 1;";
            var idGrupo = cmd.ExecuteScalar();
            if (idGrupo == null)
                throw new InvalidOperationException(
                    "O grupo 'Administradores' não existe em tbl_grupo. Execute Database/migracao_usuarios_sibinac.sql.");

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

        // ------------------------------------------------------------------
        // Autenticação, sessões e auditoria
        // ------------------------------------------------------------------

        public static Dictionary<string, object?>? ValidarCredenciais(string? username, string? password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password)) return null;
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, username, password_hash, nome, perfil, email, ativo,
                       password_changed_at,
                       (password_changed_at + INTERVAL '30 days' <= CURRENT_TIMESTAMP) AS password_expired
                FROM tbl_usuario
                WHERE LOWER(username) = LOWER(@u)
                LIMIT 1;";
            cmd.Parameters.AddWithValue("u", username.Trim());

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;
            if (!reader.GetBoolean(reader.GetOrdinal("ativo"))) return null;
            var passwordHash = reader.GetString(reader.GetOrdinal("password_hash"));
            if (!VerificarPassword(password, passwordHash, out var precisaAtualizarHash)) return null;

            var u = LinhaParaDicionario(reader);
            u.Remove("password_hash");
            var uid = Convert.ToInt32(u["id"]);
            reader.Close();
            if (precisaAtualizarHash)
            {
                using var atualizarHash = conn.CreateCommand();
                atualizarHash.CommandText = "UPDATE tbl_usuario SET password_hash = @h WHERE id = @id;";
                atualizarHash.Parameters.AddWithValue("h", HashPassword(password));
                atualizarHash.Parameters.AddWithValue("id", (long)uid);
                atualizarHash.ExecuteNonQuery();
            }
            if (!Convert.ToBoolean(u["password_expired"]))
                AtualizarUltimoAcesso(conn, uid);
            return u;
        }

        public static void RegistarSessao(int usuarioId, string token, int validadeMinutos = 480)
        {
            Inicializar();
            using var conn = Open();
            using var transaction = conn.BeginTransaction();
            using (var bloquearUsuario = conn.CreateCommand())
            {
                bloquearUsuario.Transaction = transaction;
                bloquearUsuario.CommandText = "SELECT id FROM tbl_usuario WHERE id = @u FOR UPDATE;";
                bloquearUsuario.Parameters.AddWithValue("u", (long)usuarioId);
                if (bloquearUsuario.ExecuteScalar() == null)
                    throw new InvalidOperationException("Não foi possível criar sessão para um usuário inexistente.");
            }

            using (var removerSessaoAnterior = conn.CreateCommand())
            {
                removerSessaoAnterior.Transaction = transaction;
                removerSessaoAnterior.CommandText = @"
                    DELETE FROM tbl_sessao
                    WHERE id_usuario = @u AND autenticado = true;";
                removerSessaoAnterior.Parameters.AddWithValue("u", (long)usuarioId);
                removerSessaoAnterior.ExecuteNonQuery();
            }

            using (var inserirSessao = conn.CreateCommand())
            {
                inserirSessao.Transaction = transaction;
                inserirSessao.CommandText = @"
                    INSERT INTO tbl_sessao (token, id_usuario, criado_em, expira_em, autenticado)
                    VALUES (@t, @u, now(), now() + (@min || ' minutes')::interval, true);";
                inserirSessao.Parameters.AddWithValue("t", token);
                inserirSessao.Parameters.AddWithValue("u", (long)usuarioId);
                inserirSessao.Parameters.AddWithValue("min", validadeMinutos);
                inserirSessao.ExecuteNonQuery();
            }

            transaction.Commit();
        }

        public static Dictionary<string, object?>? ObterUtilizadorPorToken(string? token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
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
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        public static void InvalidarSessao(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return;
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM tbl_sessao WHERE token = @t;";
            cmd.Parameters.AddWithValue("t", token);
            cmd.ExecuteNonQuery();
        }

        public static void RegistarAuditoria(int? usuarioId, string? username, string acao, string? detalhe = null)
        {
            try
            {
                Inicializar();
                using var conn = Open();
                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO tbl_auditoria (id_usuario, username, acao, detalhe, criado_em)
                    VALUES (@uid, @un, @acao, @det, now());";
                cmd.Parameters.AddWithValue("uid", usuarioId.HasValue ? (long)usuarioId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("un", (object?)username ?? DBNull.Value);
                cmd.Parameters.AddWithValue("acao", acao);
                cmd.Parameters.AddWithValue("det", (object?)detalhe ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
            catch { /* não interromper o fluxo por falha de auditoria */ }
        }

        // ------------------------------------------------------------------
        // Registos — pesquisa e detalhe (usa vw_captura e tbl_*)
        // ------------------------------------------------------------------

        public static (List<Dictionary<string, object?>> itens, int total) PesquisarRegistos(
            string? numeroRegisto, string? numeroBI, string? nome, string? numeroAuto,
            string? numeroProcesso, string? tipoRegisto, string? infracao, string? estado,
            int limite, int offset)
        {
            Inicializar();
            using var conn = Open();

            var where = new List<string> { "1=1" };
            var parametros = new List<NpgsqlParameter>();

            void AddLike(string col, string param, string? valor)
            {
                if (string.IsNullOrWhiteSpace(valor)) return;
                where.Add($"COALESCE({col}, '') ILIKE @{param}");
                parametros.Add(new NpgsqlParameter(param, "%" + valor.Trim() + "%"));
            }

            AddLike("v.numero_registo", "nr", numeroRegisto);
            AddLike("v.nome_completo", "nome", nome);
            AddLike("v.numero_auto", "auto", numeroAuto);
            AddLike("v.numero_processo", "proc", numeroProcesso);
            if (!string.IsNullOrWhiteSpace(numeroBI))
            {
                where.Add("EXISTS (SELECT 1 FROM tbl_documento d WHERE d.id_ficha = v.id_ficha AND d.tipo = 'BI' AND d.numero ILIKE @bi)");
                parametros.Add(new NpgsqlParameter("bi", "%" + numeroBI.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(tipoRegisto))
            {
                where.Add("v.tipo_registo = @tipo");
                parametros.Add(new NpgsqlParameter("tipo", tipoRegisto.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(infracao))
            {
                where.Add(@"EXISTS (
                    SELECT 1 FROM tbl_boletim_infraccao bi
                    JOIN tbl_infraccao i ON i.id = bi.id_infraccao
                    WHERE bi.id_boletim = v.id AND i.nome ILIKE @infr)");
                parametros.Add(new NpgsqlParameter("infr", "%" + infracao.Trim() + "%"));
            }
            if (!string.IsNullOrWhiteSpace(estado))
            {
                where.Add("v.status = @estado");
                parametros.Add(new NpgsqlParameter("estado", estado.Trim()));
            }

            var filtroSql = string.Join(" AND ", where);
            int total;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT COUNT(*) FROM vw_captura v WHERE {filtroSql};";
                foreach (var p in parametros) cmd.Parameters.Add(p.Clone());
                total = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);
            }

            var itens = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $@"
                    SELECT v.numero_registo, v.nome_completo, v.tipo_registo,
                           v.procurado, v.sexo, v.nascimento AS data_nascimento,
                           v.numero_processo, v.numero_auto, v.status,
                           v.criado_em AS capturado_em, v.submetido_em,
                           array_to_string(v.numeros_bi, ', ') AS numero_bi,
                           array_to_string(v.infraccoes, ', ') AS infracoes
                    FROM vw_captura v
                    WHERE {filtroSql}
                    ORDER BY v.criado_em DESC
                    LIMIT @lim OFFSET @off;";
                foreach (var p in parametros) cmd.Parameters.Add(p.Clone());
                cmd.Parameters.AddWithValue("lim", limite);
                cmd.Parameters.AddWithValue("off", offset);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            }
            return (itens, total);
        }

        public static List<string> TiposRegisto()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT nome FROM tbl_tipo_registo ORDER BY nome;";
            var lista = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(reader.GetString(0));
            return lista;
        }

        public static List<string> Infracoes()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT nome FROM tbl_infraccao ORDER BY nome;";
            var lista = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(reader.GetString(0));
            return lista;
        }

        public static Dictionary<string, object?>? ObterRegistoDetalhe(string numeroRegisto)
        {
            Inicializar();
            using var conn = Open();
            Dictionary<string, object?>? registo;
            long idBoletim;

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT * FROM vw_captura WHERE numero_registo = @nr LIMIT 1;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                registo = LinhaParaDicionario(reader);
                idBoletim = Convert.ToInt64(registo["id"]);
            }

            var imagens = new List<Dictionary<string, object?>>();
            var zonas = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id, slot, origem, fonte, chave_arquivo AS caminho_arquivo, ppi,
                           largura_px, altura_px, tamanho_bytes, metadata
                    FROM tbl_imagem
                    WHERE id_boletim = @b
                    ORDER BY slot;";
                cmd.Parameters.AddWithValue("b", idBoletim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) imagens.Add(LinhaParaDicionario(reader));
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT z.classe, z.codigo, z.codigo_pai, z.x, z.y, z.largura, z.altura, z.angulo, z.seleccionada
                    FROM tbl_zona z
                    JOIN tbl_imagem i ON i.id = z.id_imagem
                    WHERE i.id_boletim = @b
                    ORDER BY z.classe, z.codigo;";
                cmd.Parameters.AddWithValue("b", idBoletim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) zonas.Add(LinhaParaDicionario(reader));
            }

            registo["imagens"] = imagens;
            registo["zonas"] = zonas;
            return registo;
        }

        public static string? ObterCaminhoImagem(string numeroRegisto, string slot)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT i.chave_arquivo
                FROM tbl_imagem i
                JOIN tbl_boletim b ON b.id = i.id_boletim
                WHERE b.numero_registo = @nr AND i.slot = @slot
                LIMIT 1;";
            cmd.Parameters.AddWithValue("nr", numeroRegisto);
            cmd.Parameters.AddWithValue("slot", slot);
            return cmd.ExecuteScalar() as string;
        }

        // ------------------------------------------------------------------
        // Ocorrências mobile e alertas operacionais (tbl_ocorrencia*)
        // ------------------------------------------------------------------

        public static readonly string[] EstadosOcorrencia =
        {
            "Pendente de Revisão", "Em Revisão", "Em Tratamento", "Resolvido", "Arquivado"
        };

        public static (Dictionary<string, object?> Ocorrencia, bool Duplicada) RegistarOcorrenciaMobile(
            string id, string? tipo, string? titulo, string? numeroRegisto, string? unidade,
            string? observacoes, double? latitude, double? longitude, double? precisaoMetros,
            string? prioridade, string? fotoNome, string? fotoPath, long? fotoTamanhoBytes,
            string? criadoEmDispositivo, int usuarioId, string? username)
        {
            Inicializar();
            using var conn = Open();
            using var tx = conn.BeginTransaction();

            long? idBoletim = null;
            if (!string.IsNullOrWhiteSpace(numeroRegisto))
            {
                using var findCmd = conn.CreateCommand();
                findCmd.Transaction = tx;
                findCmd.CommandText = "SELECT id FROM tbl_boletim WHERE numero_registo = @nr LIMIT 1;";
                findCmd.Parameters.AddWithValue("nr", numeroRegisto.Trim());
                var found = findCmd.ExecuteScalar();
                if (found != null && found != DBNull.Value) idBoletim = Convert.ToInt64(found);
            }

            DateTime? criadoDisp = null;
            if (!string.IsNullOrWhiteSpace(criadoEmDispositivo) &&
                DateTime.TryParse(criadoEmDispositivo, out var dtParsed))
                criadoDisp = dtParsed;

            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO tbl_ocorrencia
                    (id, tipo, titulo, id_boletim, numero_registo, unidade, observacoes,
                     latitude, longitude, precisao_metros, prioridade,
                     foto_nome, foto_path, foto_tamanho_bytes, status,
                     id_usuario, username, criado_em_dispositivo, recebido_em, atualizado_em)
                    VALUES
                    (@id, @tipo, @titulo, @idb, @nr, @unidade, @obs,
                     @lat, @lon, @prec, @prio,
                     @fotoNome, @fotoPath, @fotoBytes, 'Pendente de Revisão',
                     @uid, @username, @criado, now(), now())
                    ON CONFLICT (id) DO NOTHING;";
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("tipo", (object?)tipo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("titulo", (object?)titulo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("idb", idBoletim.HasValue ? idBoletim.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("nr", (object?)numeroRegisto ?? DBNull.Value);
                cmd.Parameters.AddWithValue("unidade", (object?)unidade ?? DBNull.Value);
                cmd.Parameters.AddWithValue("obs", (object?)observacoes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("lat", latitude.HasValue ? latitude.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("lon", longitude.HasValue ? longitude.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("prec", precisaoMetros.HasValue ? precisaoMetros.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("prio", string.IsNullOrWhiteSpace(prioridade) ? "Normal" : prioridade.Trim());
                cmd.Parameters.AddWithValue("fotoNome", (object?)fotoNome ?? DBNull.Value);
                cmd.Parameters.AddWithValue("fotoPath", (object?)fotoPath ?? DBNull.Value);
                cmd.Parameters.AddWithValue("fotoBytes", fotoTamanhoBytes.HasValue ? fotoTamanhoBytes.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("uid", (long)usuarioId);
                cmd.Parameters.AddWithValue("username", (object?)username ?? DBNull.Value);
                cmd.Parameters.AddWithValue("criado", criadoDisp.HasValue ? criadoDisp.Value : DBNull.Value);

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
                    INSERT INTO tbl_ocorrencia_evento
                    (id_ocorrencia, status, detalhe, id_usuario, username, criado_em)
                    VALUES (@id, 'Pendente de Revisão', 'Ocorrência recebida da app Android.', @uid, @username, now());";
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("uid", (long)usuarioId);
                cmd.Parameters.AddWithValue("username", (object?)username ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }

            tx.Commit();
            var gravada = ObterOcorrenciaMobile(conn, id) ?? new Dictionary<string, object?> { ["id"] = id };
            return (gravada, false);
        }

        private static Dictionary<string, object?>? ObterOcorrenciaMobile(NpgsqlConnection conn, string id)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT o.*, u.nome AS operador_nome
                FROM tbl_ocorrencia o
                LEFT JOIN tbl_usuario u ON u.id = o.id_usuario
                WHERE o.id = @id;";
            cmd.Parameters.AddWithValue("id", id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        public static List<Dictionary<string, object?>> ListarOcorrenciasMobile(
            int usuarioId, bool verTodas, int limite = 50, int offset = 0)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            var where = verTodas ? "" : "WHERE o.id_usuario = @uid";
            cmd.CommandText = $@"
                SELECT o.*, u.nome AS operador_nome
                FROM tbl_ocorrencia o
                LEFT JOIN tbl_usuario u ON u.id = o.id_usuario
                {where}
                ORDER BY o.recebido_em DESC
                LIMIT @lim OFFSET @off;";
            if (!verTodas)
                cmd.Parameters.AddWithValue("uid", (long)usuarioId);
            cmd.Parameters.AddWithValue("lim", Math.Clamp(limite, 1, 200));
            cmd.Parameters.AddWithValue("off", Math.Max(offset, 0));
            var lista = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(LinhaParaDicionario(reader));
            return lista;
        }

        public static Dictionary<string, object?>? ObterOcorrenciaMobilePublica(string id)
        {
            Inicializar();
            using var conn = Open();
            var oc = ObterOcorrenciaMobile(conn, id);
            if (oc == null) return null;

            var eventos = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id, status, detalhe, username, criado_em
                    FROM tbl_ocorrencia_evento
                    WHERE id_ocorrencia = @id
                    ORDER BY criado_em ASC;";
                cmd.Parameters.AddWithValue("id", id);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) eventos.Add(LinhaParaDicionario(reader));
            }
            oc["eventos"] = eventos;
            return oc;
        }

        public static bool AlterarEstadoOcorrenciaMobile(
            string id, string novoEstado, int usuarioId, string? username, string? detalhe)
        {
            Inicializar();
            using var conn = Open();
            using var tx = conn.BeginTransaction();
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    UPDATE tbl_ocorrencia
                    SET status = @st, atualizado_em = now()
                    WHERE id = @id;";
                cmd.Parameters.AddWithValue("st", novoEstado);
                cmd.Parameters.AddWithValue("id", id);
                if (cmd.ExecuteNonQuery() == 0) return false;
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText = @"
                    INSERT INTO tbl_ocorrencia_evento
                    (id_ocorrencia, status, detalhe, id_usuario, username, criado_em)
                    VALUES (@id, @st, @det, @uid, @un, now());";
                cmd.Parameters.AddWithValue("id", id);
                cmd.Parameters.AddWithValue("st", novoEstado);
                cmd.Parameters.AddWithValue("det", (object?)detalhe ?? DBNull.Value);
                cmd.Parameters.AddWithValue("uid", (long)usuarioId);
                cmd.Parameters.AddWithValue("un", (object?)username ?? DBNull.Value);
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
            cmd.CommandText = "SELECT foto_path FROM tbl_ocorrencia WHERE id = @id;";
            cmd.Parameters.AddWithValue("id", id);
            return cmd.ExecuteScalar() as string;
        }

        public static List<Dictionary<string, object?>> ListarAlertasMobile(int limite)
        {
            Inicializar();
            using var conn = Open();
            var alertas = new List<Dictionary<string, object?>>();
            int lim = Math.Clamp(limite, 1, 50);

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 'PROCURADO' AS tipo, v.numero_registo, v.nome_completo AS titulo,
                           v.status, v.criado_em AS data
                    FROM vw_captura v
                    WHERE v.procurado = true
                    ORDER BY v.criado_em DESC
                    LIMIT @lim;";
                cmd.Parameters.AddWithValue("lim", lim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) alertas.Add(LinhaParaDicionario(reader));
            }

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT 'OCORRENCIA' AS tipo, o.numero_registo, COALESCE(o.titulo, o.tipo) AS titulo,
                           o.status, o.recebido_em AS data
                    FROM tbl_ocorrencia o
                    WHERE o.status NOT IN ('Resolvido', 'Arquivado')
                    ORDER BY o.recebido_em DESC
                    LIMIT @lim;";
                cmd.Parameters.AddWithValue("lim", lim);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) alertas.Add(LinhaParaDicionario(reader));
            }
            return alertas;
        }

        public static Dictionary<string, object?>? ObterEstadoRegistoMobile(string numeroRegisto)
        {
            Inicializar();
            using var conn = Open();
            Dictionary<string, object?>? pessoa;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT numero_registo, nome_completo, procurado, status,
                           criado_em AS capturado_em, submetido_em,
                           array_to_string(alcunhas, ', ') AS alcunha,
                           array_to_string(numeros_bi, ', ') AS numero_bi
                    FROM vw_captura
                    WHERE numero_registo = @nr
                    LIMIT 1;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                using var reader = cmd.ExecuteReader();
                if (!reader.Read()) return null;
                pessoa = LinhaParaDicionario(reader);
            }

            var ocorrencias = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT id, tipo, titulo, status, prioridade, recebido_em
                    FROM tbl_ocorrencia
                    WHERE numero_registo = @nr
                    ORDER BY recebido_em DESC;";
                cmd.Parameters.AddWithValue("nr", numeroRegisto);
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) ocorrencias.Add(LinhaParaDicionario(reader));
            }
            pessoa["ocorrencias"] = ocorrencias;
            return pessoa;
        }

        // ------------------------------------------------------------------
        // Dashboard, Fila Operacional e Relatórios
        // ------------------------------------------------------------------

        public static readonly string[] EstadosBoletim =
        {
            "Em Captura", "Submetido", "Em Análise", "Concluído", "Arquivado"
        };

        public static Dictionary<string, object?> ObterDashboard()
        {
            Inicializar();
            using var conn = Open();
            var totais = new Dictionary<string, object?>
            {
                ["registos"] = Convert.ToInt64(Escalar(conn, "SELECT COUNT(*) FROM tbl_boletim;") ?? 0),
                ["procurados"] = Convert.ToInt64(Escalar(conn, "SELECT COUNT(*) FROM tbl_boletim WHERE procurado = true;") ?? 0),
                ["ocorrenciasPendentes"] = Convert.ToInt64(Escalar(conn, "SELECT COUNT(*) FROM tbl_ocorrencia WHERE status NOT IN ('Resolvido','Arquivado');") ?? 0),
                ["utilizadoresAtivos"] = Convert.ToInt64(Escalar(conn, "SELECT COUNT(*) FROM tbl_usuario WHERE ativo = true;") ?? 0)
            };

            return new Dictionary<string, object?>
            {
                ["totais"] = totais,
                ["porEstado"] = Consultar(conn, @"
                    SELECT COALESCE(status, 'Em Captura') AS estado, COUNT(*) AS total
                    FROM tbl_boletim
                    GROUP BY status
                    ORDER BY total DESC;"),
                ["porTipo"] = Consultar(conn, @"
                    SELECT tr.nome AS tipo, COUNT(*) AS total
                    FROM tbl_boletim b
                    JOIN tbl_tipo_registo tr ON tr.id = b.id_tipo_registo
                    GROUP BY tr.nome
                    ORDER BY total DESC
                    LIMIT 10;"),
                ["recentes"] = Consultar(conn, @"
                    SELECT numero_registo, nome_completo, tipo_registo, status, criado_em AS capturado_em
                    FROM vw_captura
                    ORDER BY criado_em DESC
                    LIMIT 10;"),
                ["atividade"] = Consultar(conn, @"
                    SELECT username, acao, detalhe, criado_em
                    FROM tbl_auditoria
                    ORDER BY id DESC
                    LIMIT 8;")
            };
        }

        public static Dictionary<string, object?> FilaOperacional()
        {
            Inicializar();
            using var conn = Open();
            return new Dictionary<string, object?>
            {
                ["itens"] = Consultar(conn, @"
                    SELECT numero_registo, nome_completo, tipo_registo, status,
                           numero_processo, numero_auto, criado_em, submetido_em,
                           estado_pericia, perito_nome
                    FROM vw_fila_operacional
                    ORDER BY criado_em DESC
                    LIMIT 100;"),
                ["ocorrencias"] = Consultar(conn, @"
                    SELECT id, tipo, titulo, numero_registo, prioridade, status, username, recebido_em
                    FROM tbl_ocorrencia
                    WHERE status NOT IN ('Arquivado')
                    ORDER BY recebido_em DESC
                    LIMIT 100;"),
                ["estados"] = EstadosBoletim
            };
        }

        public static bool AlterarEstadoBoletim(string numeroRegisto, string novoEstado)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE tbl_boletim
                SET status = @st,
                    atualizado_em = now(),
                    submetido_em = CASE WHEN @st = 'Submetido' THEN COALESCE(submetido_em, now()) ELSE submetido_em END
                WHERE numero_registo = @nr;";
            cmd.Parameters.AddWithValue("st", novoEstado);
            cmd.Parameters.AddWithValue("nr", numeroRegisto);
            return cmd.ExecuteNonQuery() > 0;
        }

        public static Dictionary<string, object?> ResumoRelatorios(
            string? dataInicio, string? dataFim, string? tipoRegisto, string? estado)
        {
            Inicializar();
            using var conn = Open();
            var where = new List<string> { "1=1" };
            var pars = new List<NpgsqlParameter>();
            if (!string.IsNullOrWhiteSpace(dataInicio) && DateTime.TryParse(dataInicio, out var di))
            {
                where.Add("v.criado_em >= @di");
                pars.Add(new NpgsqlParameter("di", di));
            }
            if (!string.IsNullOrWhiteSpace(dataFim) && DateTime.TryParse(dataFim, out var df))
            {
                where.Add("v.criado_em < @df");
                pars.Add(new NpgsqlParameter("df", df.AddDays(1)));
            }
            if (!string.IsNullOrWhiteSpace(tipoRegisto))
            {
                where.Add("v.tipo_registo = @tipo");
                pars.Add(new NpgsqlParameter("tipo", tipoRegisto.Trim()));
            }
            if (!string.IsNullOrWhiteSpace(estado))
            {
                where.Add("v.status = @st");
                pars.Add(new NpgsqlParameter("st", estado.Trim()));
            }

            var w = string.Join(" AND ", where);
            using var cmdTotal = conn.CreateCommand();
            cmdTotal.CommandText = $"SELECT COUNT(*) FROM vw_captura v WHERE {w};";
            foreach (var p in pars) cmdTotal.Parameters.Add(p.Clone());
            var total = Convert.ToInt64(cmdTotal.ExecuteScalar() ?? 0);

            var porEstado = Consultar(conn, $"SELECT v.status AS estado, COUNT(*) AS total FROM vw_captura v WHERE {w} GROUP BY v.status ORDER BY total DESC;", pars);
            var porTipo = Consultar(conn, $"SELECT v.tipo_registo AS tipo, COUNT(*) AS total FROM vw_captura v WHERE {w} GROUP BY v.tipo_registo ORDER BY total DESC;", pars);

            return new Dictionary<string, object?>
            {
                ["total"] = total,
                ["porEstado"] = porEstado,
                ["porTipo"] = porTipo
            };
        }

        public static string ExportarRelatoriosCsv(
            string? dataInicio, string? dataFim, string? tipoRegisto, string? estado)
        {
            var (itens, _) = PesquisarRegistos(null, null, null, null, null, tipoRegisto, null, estado, 1000, 0);
            var sb = new StringBuilder();
            sb.AppendLine("numero_registo;nome_completo;tipo_registo;status;numero_processo;numero_auto;capturado_em");
            foreach (var item in itens)
            {
                sb.AppendLine(string.Join(";", new[]
                {
                    Csv(item.GetValueOrDefault("numero_registo")),
                    Csv(item.GetValueOrDefault("nome_completo")),
                    Csv(item.GetValueOrDefault("tipo_registo")),
                    Csv(item.GetValueOrDefault("status")),
                    Csv(item.GetValueOrDefault("numero_processo")),
                    Csv(item.GetValueOrDefault("numero_auto")),
                    Csv(item.GetValueOrDefault("capturado_em"))
                }));
            }
            return sb.ToString();
        }

        private static string Csv(object? v)
        {
            var s = Convert.ToString(v) ?? "";
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }

        // ------------------------------------------------------------------
        // Administração de utilizadores (tbl_usuario)
        // ------------------------------------------------------------------

        public static List<Dictionary<string, object?>> ListarUsuarios()
        {
            Inicializar();
            using var conn = Open();
            return Consultar(conn, @"
                SELECT u.id, u.username, u.nome, u.perfil, u.email, u.ativo, u.ultimo_acesso,
                       u.password_changed_at,
                       u.password_changed_at + INTERVAL '30 days' AS password_expires_at,
                       GREATEST(0, CEIL(EXTRACT(EPOCH FROM
                           (u.password_changed_at + INTERVAL '30 days' - CURRENT_TIMESTAMP)) / 86400.0))::int
                           AS password_days_remaining,
                       (u.password_changed_at + INTERVAL '30 days' <= CURRENT_TIMESTAMP) AS password_expired,
                       (SELECT COUNT(*) FROM tbl_usuario_grupo ug WHERE ug.id_usuario = u.id)
                           AS quantidade_grupos
                FROM tbl_usuario u
                ORDER BY LOWER(u.nome);");
        }

        public static List<Dictionary<string, object?>> ListarGrupos()
        {
            Inicializar();
            using var conn = Open();
            return Consultar(conn, @"
                SELECT g.id, g.nome, COUNT(ug.id_usuario) AS quantidade_utilizadores
                FROM tbl_grupo g
                LEFT JOIN tbl_usuario_grupo ug ON ug.id_grupo = g.id
                GROUP BY g.id, g.nome
                ORDER BY LOWER(g.nome);");
        }

        public static List<Dictionary<string, object?>> ListarPermissoes()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT column_name
                FROM information_schema.columns
                WHERE table_schema = 'sibinac'
                  AND table_name = 'tbl_permissao'
                  AND column_name IN ('nome_permissao', 'descricao', 'codigo')
                ORDER BY CASE column_name
                    WHEN 'nome_permissao' THEN 1
                    WHEN 'descricao' THEN 2
                    ELSE 3
                END
                LIMIT 1;";
            var colunaNome = Convert.ToString(cmd.ExecuteScalar());
            if (string.IsNullOrWhiteSpace(colunaNome))
                throw new InvalidOperationException(
                    "A tabela tbl_permissao não tem uma coluna de nome ou descrição reconhecida.");

            return Consultar(conn, $@"
                SELECT id, {colunaNome} AS nome
                FROM tbl_permissao
                ORDER BY {colunaNome};");
        }

        public static (long? Id, bool PermissoesValidas) CriarGrupo(
            string nome, IReadOnlyCollection<long> idsPermissoes)
        {
            Inicializar();
            var ids = idsPermissoes.Distinct().ToArray();
            if (ids.Length == 0)
                return (null, false);

            using var conn = Open();
            using var transaction = conn.BeginTransaction();

            using (var validarPermissoes = conn.CreateCommand())
            {
                validarPermissoes.Transaction = transaction;
                validarPermissoes.CommandText = "SELECT COUNT(*) FROM tbl_permissao WHERE id = ANY(@ids);";
                validarPermissoes.Parameters.AddWithValue("ids", ids);
                if (Convert.ToInt64(validarPermissoes.ExecuteScalar() ?? 0) != ids.Length)
                    return (null, false);
            }

            try
            {
                long idGrupo;
                using (var criarGrupo = conn.CreateCommand())
                {
                    criarGrupo.Transaction = transaction;
                    criarGrupo.CommandText = @"
                        INSERT INTO tbl_grupo (nome)
                        VALUES (@nome)
                        RETURNING id;";
                    criarGrupo.Parameters.AddWithValue("nome", nome);
                    idGrupo = Convert.ToInt64(criarGrupo.ExecuteScalar());
                }

                using (var associarPermissoes = conn.CreateCommand())
                {
                    associarPermissoes.Transaction = transaction;
                    associarPermissoes.CommandText = @"
                        INSERT INTO tbl_grupo_permissao (id_grupo, id_permissao)
                        SELECT @grupo, permissao_id
                        FROM unnest(@ids::bigint[]) AS permissoes(permissao_id)
                        ON CONFLICT (id_grupo, id_permissao) DO NOTHING;";
                    associarPermissoes.Parameters.AddWithValue("grupo", idGrupo);
                    associarPermissoes.Parameters.AddWithValue("ids", ids);
                    associarPermissoes.ExecuteNonQuery();
                }

                transaction.Commit();
                return (idGrupo, true);
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                transaction.Rollback();
                return (null, true);
            }
        }

        public static bool GrupoExiste(long id)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT EXISTS (SELECT 1 FROM tbl_grupo WHERE id = @id);";
            cmd.Parameters.AddWithValue("id", id);
            return Convert.ToBoolean(cmd.ExecuteScalar());
        }

        public static List<long> ListarUsuariosDoGrupo(long idGrupo)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id_usuario
                FROM tbl_usuario_grupo
                WHERE id_grupo = @id
                ORDER BY id_usuario;";
            cmd.Parameters.AddWithValue("id", idGrupo);
            using var reader = cmd.ExecuteReader();
            var ids = new List<long>();
            while (reader.Read())
                ids.Add(reader.GetInt64(0));
            return ids;
        }

        public static AtualizacaoMembrosGrupoResultado AtualizarUsuariosDoGrupo(
            long idGrupo, IReadOnlyCollection<long> idsUsuarios)
        {
            Inicializar();
            var ids = idsUsuarios.Distinct().ToArray();
            using var conn = Open();
            using var transaction = conn.BeginTransaction();

            using (var grupoCmd = conn.CreateCommand())
            {
                grupoCmd.Transaction = transaction;
                grupoCmd.CommandText = "SELECT id FROM tbl_grupo WHERE id = @id FOR UPDATE;";
                grupoCmd.Parameters.AddWithValue("id", idGrupo);
                if (grupoCmd.ExecuteScalar() == null)
                {
                    transaction.Rollback();
                    return AtualizacaoMembrosGrupoResultado.GrupoNaoEncontrado;
                }
            }

            using (var bloquearUsuarios = conn.CreateCommand())
            {
                bloquearUsuarios.Transaction = transaction;
                bloquearUsuarios.CommandText = @"
                    SELECT id
                    FROM tbl_usuario
                    WHERE id = ANY(@ids)
                       OR id IN (SELECT id_usuario FROM tbl_usuario_grupo WHERE id_grupo = @grupo)
                    ORDER BY id
                    FOR UPDATE;";
                bloquearUsuarios.Parameters.AddWithValue("ids", ids);
                bloquearUsuarios.Parameters.AddWithValue("grupo", idGrupo);
                using var reader = bloquearUsuarios.ExecuteReader();
                while (reader.Read()) { }
            }

            if (ids.Length > 0)
            {
                using var validarUsuarios = conn.CreateCommand();
                validarUsuarios.Transaction = transaction;
                validarUsuarios.CommandText = "SELECT COUNT(*) FROM tbl_usuario WHERE id = ANY(@ids);";
                validarUsuarios.Parameters.AddWithValue("ids", ids);
                if (Convert.ToInt64(validarUsuarios.ExecuteScalar() ?? 0) != ids.Length)
                {
                    transaction.Rollback();
                    return AtualizacaoMembrosGrupoResultado.UsuarioNaoEncontrado;
                }
            }

            using (var apagarMembros = conn.CreateCommand())
            {
                apagarMembros.Transaction = transaction;
                apagarMembros.CommandText = "DELETE FROM tbl_usuario_grupo WHERE id_grupo = @grupo;";
                apagarMembros.Parameters.AddWithValue("grupo", idGrupo);
                apagarMembros.ExecuteNonQuery();
            }

            if (ids.Length > 0)
            {
                using var adicionarMembros = conn.CreateCommand();
                adicionarMembros.Transaction = transaction;
                adicionarMembros.CommandText = @"
                    INSERT INTO tbl_usuario_grupo (id_usuario, id_grupo)
                    SELECT usuario_id, @grupo
                    FROM unnest(@ids::bigint[]) AS membros(usuario_id)
                    ON CONFLICT (id_usuario, id_grupo) DO NOTHING;";
                adicionarMembros.Parameters.AddWithValue("ids", ids);
                adicionarMembros.Parameters.AddWithValue("grupo", idGrupo);
                adicionarMembros.ExecuteNonQuery();
            }

            using (var ajustarGrupoPrimario = conn.CreateCommand())
            {
                ajustarGrupoPrimario.Transaction = transaction;
                ajustarGrupoPrimario.CommandText = @"
                    UPDATE tbl_usuario u
                    SET id_grupo = (
                        SELECT ug.id_grupo
                        FROM tbl_usuario_grupo ug
                        WHERE ug.id_usuario = u.id
                        ORDER BY ug.id_grupo
                        LIMIT 1
                    )
                    WHERE u.id_grupo = @grupo
                      AND NOT EXISTS (
                          SELECT 1 FROM tbl_usuario_grupo ug
                          WHERE ug.id_usuario = u.id AND ug.id_grupo = @grupo
                      )
                      AND EXISTS (
                          SELECT 1 FROM tbl_usuario_grupo ug
                          WHERE ug.id_usuario = u.id
                      );";
                ajustarGrupoPrimario.Parameters.AddWithValue("grupo", idGrupo);
                ajustarGrupoPrimario.ExecuteNonQuery();
            }

            using (var verificarUsuariosSemGrupo = conn.CreateCommand())
            {
                verificarUsuariosSemGrupo.Transaction = transaction;
                verificarUsuariosSemGrupo.CommandText = @"
                    SELECT EXISTS (
                        SELECT 1
                        FROM tbl_usuario u
                        WHERE u.id_grupo = @grupo
                          AND NOT EXISTS (
                              SELECT 1 FROM tbl_usuario_grupo ug
                              WHERE ug.id_usuario = u.id AND ug.id_grupo = @grupo
                          )
                    );";
                verificarUsuariosSemGrupo.Parameters.AddWithValue("grupo", idGrupo);
                if (Convert.ToBoolean(verificarUsuariosSemGrupo.ExecuteScalar()))
                {
                    transaction.Rollback();
                    return AtualizacaoMembrosGrupoResultado.UsuarioFicariaSemGrupo;
                }
            }

            transaction.Commit();
            return AtualizacaoMembrosGrupoResultado.Sucesso;
        }

        public static List<string> ListarPerfisUsuario()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT capturas.perfil_valores[1]
                FROM pg_catalog.pg_constraint AS c
                CROSS JOIN LATERAL pg_catalog.regexp_matches(
                    pg_catalog.pg_get_constraintdef(c.oid),
                    '''([^'']+)''',
                    'g'
                ) AS capturas(perfil_valores)
                WHERE c.conrelid = 'sibinac.tbl_usuario'::regclass
                  AND c.contype = 'c'
                  AND pg_catalog.pg_get_constraintdef(c.oid) ILIKE '%perfil%'
                ORDER BY capturas.perfil_valores[1];";

            using var reader = cmd.ExecuteReader();
            var perfis = new List<string>();
            while (reader.Read())
                perfis.Add(reader.GetString(0));

            if (perfis.Count == 0)
                throw new InvalidOperationException(
                    "Não foi possível obter os perfis da restrição CHECK de tbl_usuario.");

            return perfis;
        }

        private static string GrupoPadraoDoPerfil(string perfil) =>
            perfil.Trim() is "Administrador" or "SuperAdmin" ? "Administradores" : "Visitantes";

        public static Dictionary<string, object?>? CriarUsuario(
            string username, string password, string nome, string perfil, string? email)
        {
            Inicializar();
            using var conn = Open();
            var grupoNome = GrupoPadraoDoPerfil(perfil);
            using var grupoCmd = conn.CreateCommand();
            grupoCmd.CommandText = "SELECT id FROM tbl_grupo WHERE nome = @nome LIMIT 1;";
            grupoCmd.Parameters.AddWithValue("nome", grupoNome);
            var grupoId = grupoCmd.ExecuteScalar();
            if (grupoId == null || grupoId == DBNull.Value)
                throw new InvalidOperationException($"O grupo '{grupoNome}' não está configurado.");

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO tbl_usuario (username, password_hash, nome, perfil, id_grupo, email, ativo)
                VALUES (@u, @h, @n, @p, @g, @e, true)
                RETURNING id;";
            cmd.Parameters.AddWithValue("u", username.Trim());
            cmd.Parameters.AddWithValue("h", HashPassword(password));
            cmd.Parameters.AddWithValue("n", nome.Trim());
            cmd.Parameters.AddWithValue("p", perfil.Trim());
            cmd.Parameters.AddWithValue("g", Convert.ToInt64(grupoId));
            cmd.Parameters.AddWithValue("e", (object?)email ?? DBNull.Value);
            try
            {
                var id = cmd.ExecuteScalar();
                return new Dictionary<string, object?> { ["id"] = Convert.ToInt64(id) };
            }
            catch (PostgresException ex) when (ex.SqlState == "23505")
            {
                return null;
            }
        }

        public static async Task<(long? Id, bool GrupoConfigurado)> CriarUsuarioConsultaAsync(
            string username, string password, string nome, string? email, CancellationToken cancellationToken)
        {
            Inicializar();
            using var conn = Open();
            using (var grupoCmd = conn.CreateCommand())
            {
                grupoCmd.CommandText = "SELECT id FROM tbl_grupo WHERE nome = 'Visitantes' LIMIT 1;";
                var grupoId = await grupoCmd.ExecuteScalarAsync(cancellationToken);
                if (grupoId == null || grupoId == DBNull.Value)
                    return (null, false);

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO tbl_usuario
                        (username, password_hash, nome, perfil, id_grupo, email, ativo)
                    VALUES
                        (@u, @h, @n, 'Consulta', @g, @e, true)
                    RETURNING id;";
                cmd.Parameters.AddWithValue("u", username);
                cmd.Parameters.AddWithValue("h", HashPassword(password));
                cmd.Parameters.AddWithValue("n", nome);
                cmd.Parameters.AddWithValue("g", Convert.ToInt64(grupoId));
                cmd.Parameters.AddWithValue("e", (object?)email ?? DBNull.Value);

                try
                {
                    var id = await cmd.ExecuteScalarAsync(cancellationToken);
                    return (Convert.ToInt64(id), true);
                }
                catch (PostgresException ex) when (ex.SqlState == "23505")
                {
                    return (null, true);
                }
            }
        }

        public static bool AtualizarUsuario(
            int id, string? nome, string? perfil, string? email, bool? ativo)
        {
            Inicializar();
            using var conn = Open();
            var sets = new List<string>();
            using var cmd = conn.CreateCommand();
            if (nome != null) { sets.Add("nome = @n"); cmd.Parameters.AddWithValue("n", nome.Trim()); }
            if (perfil != null)
            {
                var perfilNormalizado = perfil.Trim();
                var grupoNome = GrupoPadraoDoPerfil(perfilNormalizado);
                using var grupoCmd = conn.CreateCommand();
                grupoCmd.CommandText = "SELECT id FROM tbl_grupo WHERE nome = @nome LIMIT 1;";
                grupoCmd.Parameters.AddWithValue("nome", grupoNome);
                var grupoId = grupoCmd.ExecuteScalar();
                if (grupoId == null || grupoId == DBNull.Value)
                    throw new InvalidOperationException($"O grupo '{grupoNome}' não está configurado.");

                sets.Add("perfil = @p");
                sets.Add("id_grupo = @g");
                cmd.Parameters.AddWithValue("p", perfilNormalizado);
                cmd.Parameters.AddWithValue("g", Convert.ToInt64(grupoId));
            }
            if (email != null) { sets.Add("email = @e"); cmd.Parameters.AddWithValue("e", email.Trim()); }
            if (ativo.HasValue) { sets.Add("ativo = @a"); cmd.Parameters.AddWithValue("a", ativo.Value); }
            if (sets.Count == 0) return true;
            cmd.CommandText = $"UPDATE tbl_usuario SET {string.Join(", ", sets)} WHERE id = @id;";
            cmd.Parameters.AddWithValue("id", (long)id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool AlterarSenhaUsuario(int id, string password)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE tbl_usuario SET password_hash = @h, password_changed_at = CURRENT_TIMESTAMP WHERE id = @id;";
            cmd.Parameters.AddWithValue("h", HashPassword(password));
            cmd.Parameters.AddWithValue("id", (long)id);
            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool UtilizadorExiste(int id)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM tbl_usuario WHERE id = @id;";
            cmd.Parameters.AddWithValue("id", (long)id);
            return Convert.ToInt64(cmd.ExecuteScalar() ?? 0) > 0;
        }

        public static Dictionary<string, object?>? ObterUtilizadorPorId(int id)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, username, nome, perfil, email, ativo, ultimo_acesso
                FROM tbl_usuario WHERE id = @id;";
            cmd.Parameters.AddWithValue("id", (long)id);
            using var reader = cmd.ExecuteReader();
            return reader.Read() ? LinhaParaDicionario(reader) : null;
        }

        public static int AlterarSenhaComValidacao(int id, string passwordAtual, string passwordNova)
        {
            Inicializar();
            using var conn = Open();
            string? hashAtual;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT password_hash FROM tbl_usuario WHERE id = @id;";
                cmd.Parameters.AddWithValue("id", (long)id);
                var v = cmd.ExecuteScalar();
                if (v == null || v == DBNull.Value) return 0;
                hashAtual = v.ToString();
            }
            if (hashAtual != HashPassword(passwordAtual)) return 1;

            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE tbl_usuario SET password_hash = @h, password_changed_at = CURRENT_TIMESTAMP WHERE id = @id;";
                cmd.Parameters.AddWithValue("h", HashPassword(passwordNova));
                cmd.Parameters.AddWithValue("id", (long)id);
                cmd.ExecuteNonQuery();
            }
            return 2;
        }

        public static List<Dictionary<string, object?>> ListarAuditoriaUsuario(int id, int limite = 30)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT acao, detalhe, criado_em
                FROM tbl_auditoria
                WHERE id_usuario = @id
                ORDER BY id DESC
                LIMIT @limite;";
            cmd.Parameters.AddWithValue("id", (long)id);
            cmd.Parameters.AddWithValue("limite", Math.Clamp(limite, 1, 100));
            var itens = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) itens.Add(LinhaParaDicionario(reader));
            return itens;
        }

        public static List<Dictionary<string, object?>> ListarAuditoriaRecente(int limite = 8)
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT id, username, acao, detalhe, criado_em
                FROM tbl_auditoria
                ORDER BY criado_em DESC, id DESC
                LIMIT @limite;";
            cmd.Parameters.AddWithValue("limite", Math.Clamp(limite, 1, 20));
            var itens = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                itens.Add(LinhaParaDicionario(reader));
            return itens;
        }

        // ------------------------------------------------------------------
        // Tabelas de apoio (whitelist exata sibinac.tbl_*)
        // ------------------------------------------------------------------

        public static readonly Dictionary<string, (string Titulo, int NivelMin)> TabelasApoio =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["tbl_pessoa"] = ("Pessoas", 2),
                ["tbl_ficha"] = ("Fichas Demográficas", 2),
                ["tbl_boletim"] = ("Boletins", 2),
                ["tbl_boletim_infraccao"] = ("Infrações por Boletim", 2),
                ["tbl_infraccao"] = ("Catálogo de Infrações", 2),
                ["tbl_base_pesquisa"] = ("Bases de Pesquisa", 2),
                ["tbl_tipo_registo"] = ("Tipos de Registo", 2),
                ["tbl_tipo_boletim"] = ("Tipos de Boletim", 2),
                ["tbl_tipo_impressao"] = ("Tipos de Impressão", 2),
                ["tbl_isencao"] = ("Isenções", 2),
                ["tbl_nacionalidade"] = ("Nacionalidades", 2),
                ["tbl_sexo"] = ("Sexos", 2),
                ["tbl_estado_civil"] = ("Estados Civis", 2),
                ["tbl_imagem"] = ("Imagens de Boletim", 2),
                ["tbl_zona"] = ("Zonas de Segmentação", 2),
                ["tbl_face_expert_caso"] = ("Casos Face Expert", 2),
                ["tbl_ocorrencia"] = ("Ocorrências Mobile", 2),
                ["tbl_ocorrencia_evento"] = ("Eventos de Ocorrências", 2),
                ["tbl_usuario"] = ("Utilizadores", 4),
                ["tbl_auditoria"] = ("Auditoria", 4)
            };

        public static List<Dictionary<string, object?>> ListarTabelasApoio(int nivel)
        {
            Inicializar();
            using var conn = Open();
            var itens = new List<Dictionary<string, object?>>();
            foreach (var (nome, info) in TabelasApoio)
            {
                if (nivel < info.NivelMin) continue;
                var total = Convert.ToInt64(Escalar(conn, $"SELECT COUNT(*) FROM {nome};") ?? 0);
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
                cmd.CommandText = @"
                    SELECT column_name
                    FROM information_schema.columns
                    WHERE table_schema = 'sibinac' AND table_name = @t
                    ORDER BY ordinal_position;";
                cmd.Parameters.AddWithValue("t", tabela.ToLowerInvariant());
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) colunas.Add(reader.GetString(0));
            }

            var total = Convert.ToInt64(Escalar(conn, $"SELECT COUNT(*) FROM {tabela};") ?? 0);
            var lim = Math.Clamp(limite, 1, 200);
            var off = Math.Max(offset, 0);

            var itens = new List<Dictionary<string, object?>>();
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = $"SELECT * FROM {tabela} ORDER BY 1 DESC LIMIT @limite OFFSET @offset;";
                cmd.Parameters.AddWithValue("limite", lim);
                cmd.Parameters.AddWithValue("offset", off);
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
        // Face Expert (tbl_face_expert_caso)
        // ------------------------------------------------------------------

        public static List<Dictionary<string, object?>> ListarCasosFaceExpert()
        {
            Inicializar();
            using var conn = Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades
                FROM tbl_face_expert_caso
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
            DateTime dt = DateTime.TryParse(criadoEm, out var parsed) ? parsed : DateTime.Now;
            cmd.CommandText = @"
                INSERT INTO tbl_face_expert_caso
                    (codigo, tipo, estado, prioridade, responsavel, origem, criado_em, identidades)
                VALUES
                    (@codigo, @tipo, @estado, @prioridade, @responsavel, @origem, @criado_em, 0)
                ON CONFLICT (codigo) DO NOTHING;";
            cmd.Parameters.AddWithValue("codigo", codigo);
            cmd.Parameters.AddWithValue("tipo", tipo);
            cmd.Parameters.AddWithValue("estado", estado);
            cmd.Parameters.AddWithValue("prioridade", prioridade);
            cmd.Parameters.AddWithValue("responsavel", responsavel);
            cmd.Parameters.AddWithValue("origem", origem);
            cmd.Parameters.AddWithValue("criado_em", dt);
            return cmd.ExecuteNonQuery() == 1;
        }

        // ------------------------------------------------------------------
        // Helpers
        // ------------------------------------------------------------------

        public static string HashPassword(string? password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            using var derivation = new Rfc2898DeriveBytes(
                password ?? string.Empty, salt, PasswordHashIterations, HashAlgorithmName.SHA256);
            var hash = derivation.GetBytes(32);
            return $"pbkdf2-sha256${PasswordHashIterations.ToString(CultureInfo.InvariantCulture)}" +
                $"${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        private static bool VerificarPassword(string password, string storedHash, out bool precisaAtualizarHash)
        {
            precisaAtualizarHash = false;
            var partes = storedHash.Split('$');
            if (partes.Length == 4 && partes[0] == "pbkdf2-sha256")
            {
                if (!int.TryParse(partes[1], NumberStyles.None, CultureInfo.InvariantCulture, out var iterations) ||
                    iterations < 100_000 || iterations > 1_000_000)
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
                using var derivation = new Rfc2898DeriveBytes(
                    password, salt, iterations, HashAlgorithmName.SHA256);
                return CompararEmTempoConstante(derivation.GetBytes(32), hashEsperado);
            }

            byte[] hashLegado;
            try
            {
                hashLegado = Convert.FromHexString(storedHash);
            }
            catch (FormatException)
            {
                return false;
            }

            if (hashLegado.Length != 32 ||
                !CompararEmTempoConstante(hashLegado, HashLegado(password)))
                return false;

            precisaAtualizarHash = true;
            return true;
        }

        private static byte[] HashLegado(string? password)
        {
            return SHA256.HashData(Encoding.UTF8.GetBytes("SIBINAC::" + (password ?? string.Empty)));
        }

        private static bool CompararEmTempoConstante(byte[] valor, byte[] esperado)
        {
            if (valor.Length != esperado.Length) return false;
            var diferenca = 0;
            for (var i = 0; i < valor.Length; i++)
                diferenca |= valor[i] ^ esperado[i];
            return diferenca == 0;
        }

        public static string Agora() => DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        public static Dictionary<string, object?> LinhaParaDicionario(NpgsqlDataReader reader)
        {
            var dict = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < reader.FieldCount; i++)
            {
                object? valor = reader.IsDBNull(i) ? null : reader.GetValue(i);
                if (valor is DateTime dt) valor = dt.ToString("yyyy-MM-dd HH:mm:ss");
                else if (valor is DateTimeOffset dto) valor = dto.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                else if (valor is DateOnly d) valor = d.ToString("yyyy-MM-dd");
                dict[reader.GetName(i)] = valor;
            }
            return dict;
        }

        private static void AtualizarUltimoAcesso(NpgsqlConnection conn, int usuarioId)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "UPDATE tbl_usuario SET ultimo_acesso = now() WHERE id = @id;";
            cmd.Parameters.AddWithValue("id", (long)usuarioId);
            cmd.ExecuteNonQuery();
        }

        private static object? Escalar(NpgsqlConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            return cmd.ExecuteScalar();
        }

        private static List<Dictionary<string, object?>> Consultar(
            NpgsqlConnection conn, string sql, List<NpgsqlParameter>? pars = null)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            if (pars != null)
            {
                foreach (var p in pars) cmd.Parameters.Add(p.Clone());
            }
            var lista = new List<Dictionary<string, object?>>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) lista.Add(LinhaParaDicionario(reader));
            return lista;
        }
    }
}
