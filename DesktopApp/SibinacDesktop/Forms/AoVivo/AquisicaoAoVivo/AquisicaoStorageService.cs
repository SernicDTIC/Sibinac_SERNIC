using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Npgsql;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public static class AquisicaoStorageService
    {
        private static readonly string PastaDb = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SIBINAC_SERNIC", "AoVivo");

        private static readonly string PastaCofre = Path.Combine(PastaDb, "CofreBiometrico");
        private static string ConnectionString => DatabaseService.ConnectionString;
        private static bool _inicializado = false;
        private static readonly object _lock = new object();

        public static void GarantirEsquema()
        {
            lock (_lock)
            {
                if (_inicializado) return;
                Directory.CreateDirectory(PastaDb);
                Directory.CreateDirectory(PastaCofre);
                DatabaseService.Inicializar();
                _inicializado = true;
            }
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

        public static string CalcularSha256(byte[] dados)
        {
            if (dados == null) return string.Empty;
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(dados);
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static string GerarNumeroRegisto(ConfiguracaoEstacao cfg)
        {
            string prefixo = string.IsNullOrWhiteSpace(cfg?.CodigoUnidade) ? "0101-02" : cfg.CodigoUnidade.Trim();
            string seq = DateTime.Now.ToString("MMddHHmmss");
            return $"{prefixo}-{seq}-{DateTime.Now.Year}";
        }

        public static ConfiguracaoEstacao CarregarConfigEstacao()
        {
            GarantirEsquema();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT nivel, nome_unidade, codigo_unidade, provincia, distrito,
                           url_central, modo_offline, modelo_scanner
                    FROM tbl_estacao_config
                    WHERE id = 1;";
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return new ConfiguracaoEstacao();
                    NivelOrganicoSernic nivel;
                    if (!Enum.TryParse(r["nivel"]?.ToString(), out nivel))
                        nivel = NivelOrganicoSernic.DireccaoGeralDIRP;

                    return new ConfiguracaoEstacao
                    {
                        Nivel = nivel,
                        NomeUnidade = r["nome_unidade"]?.ToString() ?? "DIRP",
                        CodigoUnidade = r["codigo_unidade"]?.ToString() ?? "0101-02",
                        Provincia = r["provincia"]?.ToString() ?? "Maputo",
                        Distrito = r["distrito"]?.ToString() ?? "KaMpfumo",
                        UrlServidorCentral = r["url_central"]?.ToString() ?? "",
                        ModoOfflineForcado = r["modo_offline"] != DBNull.Value && Convert.ToBoolean(r["modo_offline"]),
                        ModeloScanner = r["modelo_scanner"]?.ToString() ?? "IDEMIA Live-Scan Biométrico"
                    };
                }
            }
        }

        public static void GuardarConfigEstacao(ConfiguracaoEstacao cfg)
        {
            if (cfg == null) return;
            GarantirEsquema();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    INSERT INTO tbl_estacao_config
                        (id, nivel, nome_unidade, codigo_unidade, provincia, distrito,
                         url_central, modo_offline, modelo_scanner, atualizado_em)
                    VALUES (1, @n, @nu, @cu, @p, @d, @u, @off, @m, now())
                    ON CONFLICT (id) DO UPDATE SET
                        nivel = excluded.nivel,
                        nome_unidade = excluded.nome_unidade,
                        codigo_unidade = excluded.codigo_unidade,
                        provincia = excluded.provincia,
                        distrito = excluded.distrito,
                        url_central = excluded.url_central,
                        modo_offline = excluded.modo_offline,
                        modelo_scanner = excluded.modelo_scanner,
                        atualizado_em = now();";
                cmd.Parameters.AddWithValue("n", cfg.Nivel.ToString());
                cmd.Parameters.AddWithValue("nu", cfg.NomeUnidade ?? "");
                cmd.Parameters.AddWithValue("cu", cfg.CodigoUnidade ?? "0101-02");
                cmd.Parameters.AddWithValue("p", (object)cfg.Provincia ?? DBNull.Value);
                cmd.Parameters.AddWithValue("d", (object)cfg.Distrito ?? DBNull.Value);
                cmd.Parameters.AddWithValue("u", (object)cfg.UrlServidorCentral ?? DBNull.Value);
                cmd.Parameters.AddWithValue("off", cfg.ModoOfflineForcado);
                cmd.Parameters.AddWithValue("m", (object)cfg.ModeloScanner ?? "IDEMIA Live-Scan");
                cmd.ExecuteNonQuery();
            }
        }

        public static void GuardarRegisto(RegistoAquisicaoAoVivo reg, bool sincronizadoCentral)
        {
            if (reg == null) throw new ArgumentNullException(nameof(reg));
            GarantirEsquema();

            string pastaReg = Path.Combine(PastaCofre, reg.NumeroRegisto.Replace("/", "_").Replace("\\", "_"));
            Directory.CreateDirectory(pastaReg);

            var sbHashes = new StringBuilder();
            foreach (var kv in reg.Capturas)
            {
                if (kv.Value?.PngBytes == null) continue;
                kv.Value.HashSha256 = CalcularSha256(kv.Value.PngBytes);
                sbHashes.Append(kv.Key).Append(":").Append(kv.Value.HashSha256).Append(";");
            }
            reg.HashIntegridadeGeral = CalcularSha256(Encoding.UTF8.GetBytes(sbHashes.ToString() + reg.NumeroRegisto + reg.NomeCompleto));
            reg.EstadoSincronizacao = sincronizadoCentral ? "SincronizadoCentral" : "PendenteSincronizacao";

            using (var conn = AbrirConexao())
            using (var tx = conn.BeginTransaction())
            {
                long idAquisicao;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO tbl_aquisicao_aovivo
                            (numero_registo, numero_cadastro, agente, nivel_organico, nome_unidade,
                             criado_em, estado_sincronizacao, hash_integridade,
                             nome_completo, nome_pai, nome_mae, data_nascimento, nacionalidade,
                             natural_de, provincia, distrito, posto_administrativo, localidade,
                             numero_bi, residencia, sexo, estado_civil, local_trabalho,
                             entidade_identificadora, data_identificacao, endereco_trabalho, motivo_boletim)
                        VALUES
                            (@nr, @nc, @ag, @nv, @nu, @cr, @est, @hash,
                             @nome, @pai, @mae, @nasc, @nac, @nat, @prov, @dist, @pa, @loc,
                             @bi, @res, @sexo, @ec, @lt, @ei, @di, @et, @mot)
                        ON CONFLICT (numero_registo) DO UPDATE SET
                            estado_sincronizacao = excluded.estado_sincronizacao,
                            hash_integridade = excluded.hash_integridade,
                            nome_completo = excluded.nome_completo
                        RETURNING id;";
                    cmd.Parameters.AddWithValue("nr", reg.NumeroRegisto);
                    cmd.Parameters.AddWithValue("nc", (object)reg.NumeroCadastro ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ag", (object)reg.Agente ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nv", reg.NivelOrganico.ToString());
                    cmd.Parameters.AddWithValue("nu", (object)reg.NomeUnidade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("cr", reg.CriadoEm);
                    cmd.Parameters.AddWithValue("est", reg.EstadoSincronizacao);
                    cmd.Parameters.AddWithValue("hash", reg.HashIntegridadeGeral);
                    cmd.Parameters.AddWithValue("nome", (object)reg.NomeCompleto ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("pai", (object)reg.NomePai ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("mae", (object)reg.NomeMae ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nasc", (object)reg.DataNascimento ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nac", (object)reg.Nacionalidade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("nat", (object)reg.NaturalDe ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("prov", (object)reg.Provincia ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("dist", (object)reg.Distrito ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("pa", (object)reg.PostoAdministrativo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("loc", (object)reg.Localidade ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("bi", (object)reg.NumeroBI ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("res", (object)reg.Residencia ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("sexo", (object)reg.Sexo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ec", (object)reg.EstadoCivil ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("lt", (object)reg.LocalTrabalho ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("ei", (object)reg.EntidadeIdentificadora ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("di", (object)reg.DataIdentificacao ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("et", (object)reg.EnderecoLocalTrabalho ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("mot", (object)reg.MotivoBoletim ?? DBNull.Value);
                    idAquisicao = Convert.ToInt64(cmd.ExecuteScalar());
                }

                foreach (var kv in reg.Capturas)
                {
                    var cap = kv.Value;
                    if (cap?.PngBytes == null || cap.PngBytes.Length == 0) continue;

                    string fileName = $"{cap.CodigoSlot}.png";
                    string filePath = Path.Combine(pastaReg, fileName);
                    string tempPath = filePath + ".tmp";
                    File.WriteAllBytes(tempPath, cap.PngBytes);
                    if (File.Exists(filePath)) File.Delete(filePath);
                    File.Move(tempPath, filePath);

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"
                            INSERT INTO tbl_aquisicao_imagem
                                (id_aquisicao, etapa, codigo_slot, caminho_arquivo, hash_sha256,
                                 qualidade, origem, capturada_em)
                            VALUES (@ida, @et, @sl, @ca, @hs, @ql, @or, @dt)
                            ON CONFLICT (id_aquisicao, codigo_slot) DO UPDATE SET
                                caminho_arquivo = excluded.caminho_arquivo,
                                hash_sha256 = excluded.hash_sha256,
                                qualidade = excluded.qualidade;";
                        cmd.Parameters.AddWithValue("ida", idAquisicao);
                        cmd.Parameters.AddWithValue("et", cap.Etapa.ToString());
                        cmd.Parameters.AddWithValue("sl", cap.CodigoSlot);
                        cmd.Parameters.AddWithValue("ca", filePath);
                        cmd.Parameters.AddWithValue("hs", cap.HashSha256);
                        cmd.Parameters.AddWithValue("ql", cap.Qualidade);
                        cmd.Parameters.AddWithValue("or", cap.Origem ?? "IDEMIA");
                        cmd.Parameters.AddWithValue("dt", cap.CapturadaEm);
                        cmd.ExecuteNonQuery();
                    }
                }

                tx.Commit();
            }
        }

        public static List<RegistoAquisicaoAoVivo> ListarRegistos(bool carregarImagens = false)
        {
            GarantirEsquema();
            var lista = new List<RegistoAquisicaoAoVivo>();
            var ids = new Dictionary<RegistoAquisicaoAoVivo, long>();

            using (var conn = AbrirConexao())
            {
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT * FROM tbl_aquisicao_aovivo ORDER BY criado_em DESC;";
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            NivelOrganicoSernic nivel;
                            if (!Enum.TryParse(r["nivel_organico"]?.ToString(), out nivel))
                                nivel = NivelOrganicoSernic.DireccaoGeralDIRP;

                            DateTime criado = DateTime.Now;
                            if (r["criado_em"] is DateTime dt) criado = dt;
                            else if (r["criado_em"] is DateTimeOffset dto) criado = dto.ToLocalTime().DateTime;

                            var reg = new RegistoAquisicaoAoVivo
                            {
                                NumeroRegisto = r["numero_registo"]?.ToString() ?? "",
                                NumeroCadastro = r["numero_cadastro"]?.ToString() ?? "",
                                Agente = r["agente"]?.ToString() ?? "",
                                NivelOrganico = nivel,
                                NomeUnidade = r["nome_unidade"]?.ToString() ?? "",
                                CriadoEm = criado,
                                EstadoSincronizacao = r["estado_sincronizacao"]?.ToString() ?? "",
                                HashIntegridadeGeral = r["hash_integridade"]?.ToString() ?? "",
                                NomeCompleto = r["nome_completo"]?.ToString() ?? "",
                                NomePai = r["nome_pai"]?.ToString() ?? "",
                                NomeMae = r["nome_mae"]?.ToString() ?? "",
                                DataNascimento = r["data_nascimento"]?.ToString() ?? "",
                                Nacionalidade = r["nacionalidade"]?.ToString() ?? "",
                                NaturalDe = r["natural_de"]?.ToString() ?? "",
                                Provincia = r["provincia"]?.ToString() ?? "",
                                Distrito = r["distrito"]?.ToString() ?? "",
                                PostoAdministrativo = r["posto_administrativo"]?.ToString() ?? "",
                                Localidade = r["localidade"]?.ToString() ?? "",
                                NumeroBI = r["numero_bi"]?.ToString() ?? "",
                                Residencia = r["residencia"]?.ToString() ?? "",
                                Sexo = r["sexo"]?.ToString() ?? "",
                                EstadoCivil = r["estado_civil"]?.ToString() ?? "",
                                LocalTrabalho = r["local_trabalho"]?.ToString() ?? "",
                                EntidadeIdentificadora = r["entidade_identificadora"]?.ToString() ?? "",
                                DataIdentificacao = r["data_identificacao"]?.ToString() ?? "",
                                EnderecoLocalTrabalho = r["endereco_trabalho"]?.ToString() ?? "",
                                MotivoBoletim = r["motivo_boletim"]?.ToString() ?? ""
                            };
                            lista.Add(reg);
                            ids[reg] = Convert.ToInt64(r["id"]);
                        }
                    }
                }

                if (carregarImagens)
                {
                    foreach (var reg in lista)
                        CarregarImagensRegisto(conn, ids[reg], reg);
                }
            }
            return lista;
        }

        public static void CarregarImagensRegisto(RegistoAquisicaoAoVivo reg)
        {
            if (reg == null || string.IsNullOrWhiteSpace(reg.NumeroRegisto)) return;
            GarantirEsquema();
            using (var conn = AbrirConexao())
            {
                long idAquisicao;
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "SELECT id FROM tbl_aquisicao_aovivo WHERE numero_registo = @nr;";
                    cmd.Parameters.AddWithValue("nr", reg.NumeroRegisto);
                    object val = cmd.ExecuteScalar();
                    if (val == null || val == DBNull.Value) return;
                    idAquisicao = Convert.ToInt64(val);
                }
                CarregarImagensRegisto(conn, idAquisicao, reg);
            }
        }

        private static void CarregarImagensRegisto(NpgsqlConnection conn, long idAquisicao, RegistoAquisicaoAoVivo reg)
        {
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    SELECT etapa, codigo_slot, caminho_arquivo, hash_sha256, qualidade, origem, capturada_em
                    FROM tbl_aquisicao_imagem
                    WHERE id_aquisicao = @ida;";
                cmd.Parameters.AddWithValue("ida", idAquisicao);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        EtapaAquisicao etapa;
                        if (!Enum.TryParse(r["etapa"]?.ToString(), out etapa)) continue;
                        string path = r["caminho_arquivo"]?.ToString() ?? "";
                        byte[] bytes = File.Exists(path) ? File.ReadAllBytes(path) : null;
                        string hashGuardado = r["hash_sha256"]?.ToString() ?? "";
                        bool integro = bytes != null && string.Equals(CalcularSha256(bytes), hashGuardado, StringComparison.OrdinalIgnoreCase);

                        reg.Capturas[etapa] = new ImagemBiometricaCapturada
                        {
                            Etapa = etapa,
                            CodigoSlot = r["codigo_slot"]?.ToString() ?? "",
                            Titulo = EtapasCatalogo.ObterTitulo(etapa),
                            PngBytes = bytes,
                            HashSha256 = hashGuardado,
                            Qualidade = Convert.ToInt32(r["qualidade"]),
                            Origem = r["origem"]?.ToString() ?? "",
                            EncaixeValido = integro,
                            Concluida = integro
                        };
                    }
                }
            }
        }

        public static int SincronizarPendentes()
        {
            GarantirEsquema();
            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
                    UPDATE tbl_aquisicao_aovivo
                    SET estado_sincronizacao = 'SincronizadoCentral'
                    WHERE estado_sincronizacao = 'PendenteSincronizacao';";
                return cmd.ExecuteNonQuery();
            }
        }

        public static (int Total, int Hoje, int Pendentes, double QualidadeMedia) ObterResumoDashboard()
        {
            GarantirEsquema();
            int total = 0, hoje = 0, pendentes = 0;
            double media = 0;

            using (var conn = AbrirConexao())
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM tbl_aquisicao_aovivo;";
                total = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_aquisicao_aovivo WHERE criado_em::date = CURRENT_DATE;";
                hoje = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                cmd.CommandText = "SELECT COUNT(*) FROM tbl_aquisicao_aovivo WHERE estado_sincronizacao = 'PendenteSincronizacao';";
                pendentes = Convert.ToInt32(cmd.ExecuteScalar() ?? 0);

                cmd.CommandText = "SELECT COALESCE(AVG(qualidade), 0) FROM tbl_aquisicao_imagem;";
                media = Convert.ToDouble(cmd.ExecuteScalar() ?? 0);
            }
            return (total, hoje, pendentes, media);
        }
    }
}
