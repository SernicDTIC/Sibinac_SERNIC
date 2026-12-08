using System;
using System.Collections.Generic;
using System.Configuration;
using Microsoft.Data.Sqlite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using SibinacDesktop.Database;
using SibinacDesktop.Models;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// Gestão da ligação à base de dados SQLite local do SIBINAC.
    /// Garante a criação do esquema e dados institucionais iniciais.
    /// </summary>
    public static class DatabaseService
    {
        private static readonly string DbPath = ResolveDbPath();
        private static bool _inicializado;
        private static readonly object _lock = new object();

        public static string ConnectionString =>
            $"Data Source={DbPath};Foreign Keys=True;";

        private static string ResolveDbPath()
        {
            var configured = ConfigurationManager.AppSettings["DatabasePath"];
            if (!string.IsNullOrWhiteSpace(configured))
                return Path.GetFullPath(configured);

            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(baseDir, "Database", "sibinac.db");
        }

        /// <summary>Verifica conectividade real com a base de dados.</summary>
        public static bool TestarConexao()
        {
            try
            {
                Inicializar();
                using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type='table';";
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

        /// <summary>Cria esquema e semeia dados iniciais (idempotente).</summary>
        public static void Inicializar()
        {
            lock (_lock)
            {
                if (_inicializado) return;

                Directory.CreateDirectory(Path.GetDirectoryName(DbPath));

                using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
                {
                    conn.Open();

                    InicializadorDeBaseDeDados.GarantirEsquema(conn);
                    SemearDadosIniciais(conn);
                }

                _inicializado = true;
            }
        }

        private static void SemearDadosIniciais(Microsoft.Data.Sqlite.SqliteConnection conn)
        {
            var hash = HashPassword("Sibinac@2026");
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM usuarios;";
                var count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count > 0) return;

                cmd.CommandText = @"
                    INSERT INTO usuarios (username, password_hash, nome, perfil, email)
                    VALUES (@u, @h, @n, @p, @e);";
                cmd.Parameters.AddWithValue("@u", "admin");
                cmd.Parameters.AddWithValue("@h", hash);
                cmd.Parameters.AddWithValue("@n", "Administrador do Sistema");
                cmd.Parameters.AddWithValue("@p", "SuperAdmin");
                cmd.Parameters.AddWithValue("@e", "admin@sernic.gov.mz");
                cmd.ExecuteNonQuery();
            }
        }

        /// <summary>Valida credenciais web e devolve o utilizador ou null.</summary>
        public static Usuario ValidarCredenciais(string username, string password)
        {
            Inicializar();
            using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT id, username, password_hash, nome, perfil, email, ativo
                        FROM usuarios WHERE username = @u;";
                    cmd.Parameters.AddWithValue("@u", (username ?? "").Trim());

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read()) return null;
                        if (Convert.ToInt32(reader["ativo"]) != 1) return null;
                        if (!PasswordConfere(password, reader["password_hash"].ToString()))
                            return null;

                        var usuario = new Usuario(
                            Convert.ToInt32(reader["id"]),
                            reader["username"].ToString(),
                            reader["nome"].ToString(),
                            reader["perfil"].ToString(),
                            reader["email"] == DBNull.Value ? null : reader["email"].ToString());

                        AtualizarUltimoAcesso(conn, usuario.Id);
                        return usuario;
                    }
                }
            }
        }

        /// <summary>Validação da segunda autenticação desktop (re-confirma credenciais).</summary>
        public static bool ValidarSegundaAutenticacao(string username, string password)
        {
            return ValidarCredenciais(username, password) != null;
        }

        public static void RegistarSessao(int usuarioId, string token, int validadeMinutos = 480)
        {
            Inicializar();
            using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        INSERT INTO sessoes (token, usuario_id, criado_em, expira_em, autenticado)
                        VALUES (@t, @u, @c, @e, 1);";
                    cmd.Parameters.AddWithValue("@t", token);
                    cmd.Parameters.AddWithValue("@u", usuarioId);
                    cmd.Parameters.AddWithValue("@c", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.Parameters.AddWithValue("@e",
                        DateTime.Now.AddMinutes(validadeMinutos).ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static Usuario ObterUtilizadorPorToken(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            Inicializar();
            using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = @"
                        SELECT u.id, u.username, u.nome, u.perfil, u.email, u.ativo
                        FROM sessoes s JOIN usuarios u ON u.id = s.usuario_id
                        WHERE s.token = @t AND s.expira_em > @agora AND s.autenticado = 1;";
                    cmd.Parameters.AddWithValue("@t", token);
                    cmd.Parameters.AddWithValue("@agora", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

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
        }

        /// <summary>Invalida todas as sessões web/API do utilizador (usado ao sair do desktop).</summary>
        public static void InvalidarSessoesUtilizador(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return;
            try
            {
                Inicializar();
                using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.CommandText = @"
                            DELETE FROM sessoes
                            WHERE usuario_id IN (SELECT id FROM usuarios WHERE username = @u);";
                        cmd.Parameters.AddWithValue("@u", username.Trim());
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private static void AtualizarUltimoAcesso(Microsoft.Data.Sqlite.SqliteConnection conn, int usuarioId)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "UPDATE usuarios SET ultimo_acesso = @d WHERE id = @id;";
                cmd.Parameters.AddWithValue("@d", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@id", usuarioId);
                cmd.ExecuteNonQuery();
            }
        }

        public static string HashPassword(string password)
        {
            // SHA-256 com sal fixo institucional (prototipo — produção deve usar bcrypt/argon2)
            using (var sha = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes("SIBINAC::" + (password ?? string.Empty));
                var hash = sha.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
            }
        }

        private static bool PasswordConfere(string password, string storedHash)
        {
            return HashPassword(password) == storedHash;
        }

        // ------------------------------------------------------------------
        // Boletins / captura de registos
        // ------------------------------------------------------------------

        /// <summary>Grava (ou actualiza) uma captura de boletim completa.</summary>
        public static void RegistarBoletim(BoletimCaptura dados, int? operadorId = null)
        {
            if (dados == null) return;
            Inicializar();

            using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    // Pessoa / dados demográficos (INSERT OR REPLACE por numero_registo)
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT OR REPLACE INTO pessoas
                            (numero_registo, tipo_registo, procurado, nome_completo, alcunha,
                             nome_pai, nome_mae, data_nascimento, numero_bi, naturalidade,
                             nacionalidade, provincia, distrito, posto_administrativo,
                             localidade, residencia, estado_civil, sexo, numero_processo,
                             numero_auto, capturado_em, operador_id)
                            VALUES
                            (@nr, @tr, @pr, @nc, @al, @np, @nm, @dn, @bi, @nat,
                             @nac, @prov, @dist, @pa, @loc, @res, @ec, @sx, @nproc,
                             @nauto, @cap, @op);";
                        cmd.Parameters.AddWithValue("@nr", (object)dados.NumeroRegisto ?? "");
                        cmd.Parameters.AddWithValue("@tr", (object)dados.TipoRegisto ?? "");
                        cmd.Parameters.AddWithValue("@pr", (object)dados.Procurado ?? "");
                        cmd.Parameters.AddWithValue("@nc", (object)dados.NomeCompleto ?? "");
                        cmd.Parameters.AddWithValue("@al", (object)dados.Alcunha ?? "");
                        cmd.Parameters.AddWithValue("@np", (object)dados.NomePai ?? "");
                        cmd.Parameters.AddWithValue("@nm", (object)dados.NomeMae ?? "");
                        cmd.Parameters.AddWithValue("@dn", (object)dados.DataNascimento ?? "");
                        cmd.Parameters.AddWithValue("@bi", (object)dados.NumeroBI ?? "");
                        cmd.Parameters.AddWithValue("@nat", (object)dados.Naturalidade ?? "");
                        cmd.Parameters.AddWithValue("@nac", (object)dados.Nacionalidade ?? "");
                        cmd.Parameters.AddWithValue("@prov", (object)dados.Provincia ?? "");
                        cmd.Parameters.AddWithValue("@dist", (object)dados.Distrito ?? "");
                        cmd.Parameters.AddWithValue("@pa", (object)dados.PostoAdministrativo ?? "");
                        cmd.Parameters.AddWithValue("@loc", (object)dados.Localidade ?? "");
                        cmd.Parameters.AddWithValue("@res", (object)dados.Residencia ?? "");
                        cmd.Parameters.AddWithValue("@ec", (object)dados.EstadoCivil ?? "");
                        cmd.Parameters.AddWithValue("@sx", (object)dados.Sexo ?? "");
                        cmd.Parameters.AddWithValue("@nproc", (object)dados.NumeroProcesso ?? "");
                        cmd.Parameters.AddWithValue("@nauto", (object)dados.NumeroAuto ?? "");
                        cmd.Parameters.AddWithValue("@cap", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@op", (object)operadorId ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    // Boletim
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT OR REPLACE INTO boletins
                            (numero_registo, boletim, impressoes, fonte, status, capturado_em, submetido_em)
                            VALUES (@nr, @b, @i, @f, 'Submetido', @cap, @sub);";
                        cmd.Parameters.AddWithValue("@nr", dados.NumeroRegisto);
                        cmd.Parameters.AddWithValue("@b", (object)dados.Boletim ?? "");
                        cmd.Parameters.AddWithValue("@i", (object)dados.Impressoes ?? "");
                        cmd.Parameters.AddWithValue("@f", (object)dados.Fonte ?? "");
                        cmd.Parameters.AddWithValue("@cap", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.Parameters.AddWithValue("@sub", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }

                    LimparFilhos(conn, tx, dados.NumeroRegisto);

                    // Infracoes
                    foreach (var infr in dados.Infracoes ?? new List<string>())
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = "INSERT INTO infracoes_registo (numero_registo, infracao) VALUES (@nr, @i);";
                            cmd.Parameters.AddWithValue("@nr", dados.NumeroRegisto);
                            cmd.Parameters.AddWithValue("@i", infr);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Zonas de segmentação
                    int ordem = 0;
                    foreach (var z in dados.Zonas ?? new List<ZonaSegmentacao>())
                    {
                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = @"
                                INSERT INTO zonas_segmentacao
                                (numero_registo, codigo, x, y, largura, altura, selecionada, ordem)
                                VALUES (@nr, @c, @x, @y, @w, @h, @s, @o);";
                            cmd.Parameters.AddWithValue("@nr", dados.NumeroRegisto);
                            cmd.Parameters.AddWithValue("@c", z.Codigo);
                            cmd.Parameters.AddWithValue("@x", z.X);
                            cmd.Parameters.AddWithValue("@y", z.Y);
                            cmd.Parameters.AddWithValue("@w", z.Largura);
                            cmd.Parameters.AddWithValue("@h", z.Altura);
                            cmd.Parameters.AddWithValue("@s", z.Selecionada ? 1 : 0);
                            cmd.Parameters.AddWithValue("@o", ordem++);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Parâmetros de pesquisa
                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT OR REPLACE INTO parametros_pesquisa
                            (numero_registo, adicionar_ulf, isencoes, bases_pesquisa, workflow, submetido_em)
                            VALUES (@nr, @ulf, @is, @bases, @wf, @sub);";
                        cmd.Parameters.AddWithValue("@nr", dados.NumeroRegisto);
                        cmd.Parameters.AddWithValue("@ulf", (object)dados.AdicionarUlf ?? "");
                        cmd.Parameters.AddWithValue("@is", (object)dados.Isencoes ?? "");
                        cmd.Parameters.AddWithValue("@bases",
                            string.Join("|", dados.BasesPesquisa ?? new List<string>()));
                        cmd.Parameters.AddWithValue("@wf", (object)dados.Workflow ?? "");
                        cmd.Parameters.AddWithValue("@sub", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }

                    // Imagens por slot: ficheiro em disco + metadados completos na BD
                    string pastaImagens = null;
                    if (dados.ImagensBitmap != null && dados.ImagensBitmap.Count > 0)
                    {
                        pastaImagens = Path.Combine(
                            AppDomain.CurrentDomain.BaseDirectory,
                            "Database", "Boletins",
                            SanearNomeFicheiro(dados.NumeroRegisto));
                        Directory.CreateDirectory(pastaImagens);
                    }

                    var slots = new HashSet<string>();
                    if (dados.ImagensPorSlot != null)
                        foreach (var k in dados.ImagensPorSlot.Keys) slots.Add(k);
                    if (dados.ImagensBitmap != null)
                        foreach (var k in dados.ImagensBitmap.Keys) slots.Add(k);

                    foreach (var slot in slots)
                    {
                        string meta = dados.ImagensPorSlot != null && dados.ImagensPorSlot.TryGetValue(slot, out var m)
                            ? m : "";
                        string caminho = null;
                        int larg = 0, alt = 0;
                        long bytes = 0;

                        if (dados.ImagensBitmap != null && dados.ImagensBitmap.TryGetValue(slot, out var bmp) && bmp != null)
                        {
                            larg = bmp.Width;
                            alt = bmp.Height;
                            var ficheiro = Path.Combine(pastaImagens, SanearNomeFicheiro(slot) + ".png");
                            bmp.Save(ficheiro, System.Drawing.Imaging.ImageFormat.Png);
                            var fi = new FileInfo(ficheiro);
                            bytes = fi.Exists ? fi.Length : 0;
                            caminho = ficheiro;
                        }

                        using (var cmd = conn.CreateCommand())
                        {
                            cmd.Transaction = tx;
                            cmd.CommandText = @"
                                INSERT INTO imagens_boletim
                                (numero_registo, slot, caminho_arquivo, largura_px, altura_px, tamanho_bytes, metadata)
                                VALUES (@nr, @slot, @cam, @w, @h, @bytes, @meta);";
                            cmd.Parameters.AddWithValue("@nr", dados.NumeroRegisto);
                            cmd.Parameters.AddWithValue("@slot", slot);
                            cmd.Parameters.AddWithValue("@cam", (object)caminho ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@w", larg);
                            cmd.Parameters.AddWithValue("@h", alt);
                            cmd.Parameters.AddWithValue("@bytes", bytes);
                            cmd.Parameters.AddWithValue("@meta", meta);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();
                }
            }
        }

        private static string SanearNomeFicheiro(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return "registo";
            var invalidos = Path.GetInvalidFileNameChars();
            var chars = nome.Trim().ToCharArray();
            for (int i = 0; i < chars.Length; i++)
                if (Array.IndexOf(invalidos, chars[i]) >= 0) chars[i] = '_';
            return new string(chars);
        }

        private static void LimparFilhos(Microsoft.Data.Sqlite.SqliteConnection conn,
            Microsoft.Data.Sqlite.SqliteTransaction tx, string numeroRegisto)
        {
            string[] tabelas = { "infracoes_registo", "zonas_segmentacao", "imagens_boletim" };
            foreach (var tabela in tabelas)
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = $"DELETE FROM {tabela} WHERE numero_registo = @nr;";
                    cmd.Parameters.AddWithValue("@nr", numeroRegisto);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>Carrega um registo previamente guardado (dados reais).</summary>
        public static BoletimCaptura ObterBoletimPorRegisto(string numeroRegisto)
        {
            if (string.IsNullOrWhiteSpace(numeroRegisto)) return null;
            Inicializar();

            using (var conn = new Microsoft.Data.Sqlite.SqliteConnection(ConnectionString))
            {
                conn.Open();
                BoletimCaptura dados = null;

                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM pessoas WHERE numero_registo = @nr;";
                    cmd.Parameters.AddWithValue("@nr", numeroRegisto.Trim());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            dados = new BoletimCaptura
                            {
                                NumeroRegisto = r["numero_registo"].ToString(),
                                TipoRegisto = r["tipo_registo"]?.ToString(),
                                Procurado = r["procurado"]?.ToString(),
                                NomeCompleto = r["nome_completo"]?.ToString(),
                                Alcunha = r["alcunha"]?.ToString(),
                                NomePai = r["nome_pai"]?.ToString(),
                                NomeMae = r["nome_mae"]?.ToString(),
                                DataNascimento = r["data_nascimento"]?.ToString(),
                                NumeroBI = r["numero_bi"]?.ToString(),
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
                                NumeroAuto = r["numero_auto"]?.ToString()
                            };
                        }
                    }
                }

                if (dados == null) return null;

                // Infrações
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT infracao FROM infracoes_registo WHERE numero_registo=@nr";
                    cmd.Parameters.AddWithValue("@nr", numeroRegisto);
                    using (var r = cmd.ExecuteReader())
                        while (r.Read()) dados.Infracoes.Add(r[0].ToString());
                }

                // Zonas de segmentação
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT codigo, x, y, largura, altura, selecionada FROM zonas_segmentacao WHERE numero_registo=@nr ORDER BY ordem";
                    cmd.Parameters.AddWithValue("@nr", numeroRegisto);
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
                                Selecionada = Convert.ToInt32(r["selecionada"]) == 1
                            });
                        }
                    }
                }

                // Parâmetros de pesquisa
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT adicionar_ulf, isencoes, bases_pesquisa, workflow FROM parametros_pesquisa WHERE numero_registo=@nr";
                    cmd.Parameters.AddWithValue("@nr", numeroRegisto);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            dados.AdicionarUlf = r["adicionar_ulf"]?.ToString();
                            dados.Isencoes = r["isencoes"]?.ToString();
                            dados.Workflow = r["workflow"]?.ToString();
                            var bases = r["bases_pesquisa"]?.ToString();
                            if (!string.IsNullOrEmpty(bases))
                                dados.BasesPesquisa.AddRange(bases.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries));
                        }
                    }
                }

                return dados;
            }
        }

        private static void Executar(Microsoft.Data.Sqlite.SqliteConnection conn, string sql)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = sql;
                cmd.ExecuteNonQuery();
            }
        }
    }
}
