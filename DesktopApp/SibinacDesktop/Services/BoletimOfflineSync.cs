using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Web.Script.Serialization;
using Npgsql;
using SibinacDesktop.Models;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// Liga a submissão de boletins (FormCapturaBoletim) à fila offline persistente
    /// e ao worker de sincronização automática com idempotência no PostgreSQL.
    /// </summary>
    public static class BoletimOfflineSync
    {
        public const string TipoOperacao = "REGISTAR_BOLETIM";

        private static readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };

        private sealed class PayloadBoletimOffline
        {
            public string NumeroRegisto { get; set; }
            public string TipoRegisto { get; set; }
            public string Procurado { get; set; }
            public string Workflow { get; set; }
            public string NomeCompleto { get; set; }
            public string Alcunha { get; set; }
            public string NomePai { get; set; }
            public string NomeMae { get; set; }
            public string DataNascimento { get; set; }
            public string NumeroBI { get; set; }
            public string Naturalidade { get; set; }
            public string Nacionalidade { get; set; }
            public string Provincia { get; set; }
            public string Distrito { get; set; }
            public string PostoAdministrativo { get; set; }
            public string Localidade { get; set; }
            public string Residencia { get; set; }
            public string EstadoCivil { get; set; }
            public string Sexo { get; set; }
            public string NumeroProcesso { get; set; }
            public string NumeroAuto { get; set; }
            public string Boletim { get; set; }
            public string Impressoes { get; set; }
            public string Fonte { get; set; }
            public string AdicionarUlf { get; set; }
            public string Isencoes { get; set; }
            public List<string> BasesPesquisa { get; set; } = new List<string>();
            public List<string> Infracoes { get; set; } = new List<string>();
            public List<ZonaSegmentacao> Zonas { get; set; } = new List<ZonaSegmentacao>();
            public Dictionary<string, string> ImagensPorSlot { get; set; } = new Dictionary<string, string>();
            public int? OperadorId { get; set; }
        }

        public static void RegistarHandler()
        {
            OfflineSyncWorker.RegistarHandler(TipoOperacao, ProcessarItem);
        }

        public static OperacaoOfflineItem EnfileirarBoletim(BoletimCaptura dados, int? operadorId, Guid? operationId = null)
        {
            if (dados == null) throw new ArgumentNullException(nameof(dados));

            var payload = new PayloadBoletimOffline
            {
                NumeroRegisto = dados.NumeroRegisto,
                TipoRegisto = dados.TipoRegisto,
                Procurado = dados.Procurado,
                Workflow = dados.Workflow,
                NomeCompleto = dados.NomeCompleto,
                Alcunha = dados.Alcunha,
                NomePai = dados.NomePai,
                NomeMae = dados.NomeMae,
                DataNascimento = dados.DataNascimento,
                NumeroBI = dados.NumeroBI,
                Naturalidade = dados.Naturalidade,
                Nacionalidade = dados.Nacionalidade,
                Provincia = dados.Provincia,
                Distrito = dados.Distrito,
                PostoAdministrativo = dados.PostoAdministrativo,
                Localidade = dados.Localidade,
                Residencia = dados.Residencia,
                EstadoCivil = dados.EstadoCivil,
                Sexo = dados.Sexo,
                NumeroProcesso = dados.NumeroProcesso,
                NumeroAuto = dados.NumeroAuto,
                Boletim = dados.Boletim,
                Impressoes = dados.Impressoes,
                Fonte = dados.Fonte,
                AdicionarUlf = dados.AdicionarUlf,
                Isencoes = dados.Isencoes,
                BasesPesquisa = dados.BasesPesquisa ?? new List<string>(),
                Infracoes = dados.Infracoes ?? new List<string>(),
                Zonas = dados.Zonas ?? new List<ZonaSegmentacao>(),
                ImagensPorSlot = LimparBase64Pesado(dados.ImagensPorSlot),
                OperadorId = operadorId
            };

            var bitmapsTemporarios = new List<Bitmap>();
            var mapaBitmaps = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);

            try
            {
                if (dados.ImagensBitmap != null)
                {
                    foreach (var kv in dados.ImagensBitmap)
                    {
                        if (kv.Value == null) continue;
                        if (kv.Value is Bitmap bmp)
                        {
                            mapaBitmaps[kv.Key] = bmp;
                        }
                        else
                        {
                            var copia = new Bitmap(kv.Value);
                            bitmapsTemporarios.Add(copia);
                            mapaBitmaps[kv.Key] = copia;
                        }
                    }
                }

                // Se algum slot estiver apenas como *_BOLETIM_INTEGRAL_BASE64, grava-o como PNG separado.
                if (dados.ImagensPorSlot != null)
                {
                    foreach (var kv in dados.ImagensPorSlot)
                    {
                        if (string.IsNullOrWhiteSpace(kv.Key) || string.IsNullOrWhiteSpace(kv.Value)) continue;
                        if (!kv.Key.EndsWith("_BOLETIM_INTEGRAL_BASE64", StringComparison.OrdinalIgnoreCase)) continue;
                        var slotBase = kv.Key.Substring(0, kv.Key.Length - "_BOLETIM_INTEGRAL_BASE64".Length);
                        if (mapaBitmaps.ContainsKey(slotBase)) continue;

                        try
                        {
                            var bytes = Convert.FromBase64String(kv.Value);
                            using (var ms = new MemoryStream(bytes))
                            using (var img = Image.FromStream(ms))
                            {
                                var copia = new Bitmap(img);
                                bitmapsTemporarios.Add(copia);
                                mapaBitmaps[slotBase] = copia;
                            }
                        }
                        catch { }
                    }
                }

                var json = _json.Serialize(payload);
                return OfflineQueueService.Enfileirar(
                    TipoOperacao,
                    json,
                    referencia: dados.NumeroRegisto,
                    operationId: operationId,
                    imagensBitmap: mapaBitmaps);
            }
            finally
            {
                foreach (var bmp in bitmapsTemporarios)
                    bmp.Dispose();
            }
        }

        private static (ResultadoEnvioOffline resultado, string erro) ProcessarItem(OperacaoOfflineItem item)
        {
            var payload = _json.Deserialize<PayloadBoletimOffline>(item.PayloadJson ?? "{}");
            if (payload == null)
                return (ResultadoEnvioOffline.FalhaPermanente, "Payload inválido na fila offline.");

            var opGuid = item.ObterGuid();
            try
            {
                // Verificação idempotente antes de gravar
                if (opGuid != Guid.Empty)
                {
                    using (var conn = new NpgsqlConnection(DatabaseService.ConnectionString))
                    {
                        conn.Open();
                        DatabaseService.GarantirTabelaSyncRecebido(conn);
                        if (DatabaseService.OperacaoJaSincronizada(conn, null, opGuid))
                            return (ResultadoEnvioOffline.Sincronizado, null);
                    }
                }

                var boletim = new BoletimCaptura
                {
                    NumeroRegisto = payload.NumeroRegisto,
                    TipoRegisto = payload.TipoRegisto,
                    Procurado = payload.Procurado,
                    Workflow = payload.Workflow,
                    NomeCompleto = payload.NomeCompleto,
                    Alcunha = payload.Alcunha,
                    NomePai = payload.NomePai,
                    NomeMae = payload.NomeMae,
                    DataNascimento = payload.DataNascimento,
                    NumeroBI = payload.NumeroBI,
                    Naturalidade = payload.Naturalidade,
                    Nacionalidade = payload.Nacionalidade,
                    Provincia = payload.Provincia,
                    Distrito = payload.Distrito,
                    PostoAdministrativo = payload.PostoAdministrativo,
                    Localidade = payload.Localidade,
                    Residencia = payload.Residencia,
                    EstadoCivil = payload.EstadoCivil,
                    Sexo = payload.Sexo,
                    NumeroProcesso = payload.NumeroProcesso,
                    NumeroAuto = payload.NumeroAuto,
                    Boletim = payload.Boletim,
                    Impressoes = payload.Impressoes,
                    Fonte = payload.Fonte,
                    AdicionarUlf = payload.AdicionarUlf,
                    Isencoes = payload.Isencoes,
                    BasesPesquisa = payload.BasesPesquisa ?? new List<string>(),
                    Infracoes = payload.Infracoes ?? new List<string>(),
                    Zonas = payload.Zonas ?? new List<ZonaSegmentacao>(),
                    ImagensPorSlot = payload.ImagensPorSlot ?? new Dictionary<string, string>()
                };

                var carregadas = new List<Image>();
                try
                {
                    if (item.Ficheiros != null)
                    {
                        foreach (var kv in item.Ficheiros)
                        {
                            if (string.IsNullOrWhiteSpace(kv.Value) || !File.Exists(kv.Value)) continue;
                            using (var fs = new FileStream(kv.Value, FileMode.Open, FileAccess.Read, FileShare.Read))
                            using (var temp = Image.FromStream(fs))
                            {
                                var copia = new Bitmap(temp);
                                carregadas.Add(copia);
                                boletim.ImagensBitmap[kv.Key] = copia;
                            }
                        }
                    }

                    DatabaseService.RegistarBoletim(boletim, payload.OperadorId, permitirAtualizarExistente: false);

                    if (opGuid != Guid.Empty)
                    {
                        using (var conn = new NpgsqlConnection(DatabaseService.ConnectionString))
                        {
                            conn.Open();
                            DatabaseService.GarantirTabelaSyncRecebido(conn);
                            DatabaseService.RegistarOperacaoSincronizada(
                                conn, null, opGuid, TipoOperacao, item.Estacao, boletim.NumeroRegisto);
                        }
                    }

                    return (ResultadoEnvioOffline.Sincronizado, null);
                }
                finally
                {
                    foreach (var img in carregadas)
                        img.Dispose();
                }
            }
            catch (Exception ex)
            {
                if (DatabaseService.EhErroDeConexao(ex))
                    return (ResultadoEnvioOffline.FalhaTemporaria, ex.Message);

                if (ex.Message != null && ex.Message.IndexOf("já existe", StringComparison.OrdinalIgnoreCase) >= 0)
                    return (ResultadoEnvioOffline.Conflito, ex.Message);

                return (ResultadoEnvioOffline.FalhaPermanente, ex.Message);
            }
        }

        private static Dictionary<string, string> LimparBase64Pesado(Dictionary<string, string> origem)
        {
            var limpo = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (origem == null) return limpo;
            foreach (var kv in origem)
            {
                if (kv.Key != null && kv.Key.EndsWith("_BOLETIM_INTEGRAL_BASE64", StringComparison.OrdinalIgnoreCase))
                    continue;
                limpo[kv.Key] = kv.Value;
            }
            return limpo;
        }
    }
}
