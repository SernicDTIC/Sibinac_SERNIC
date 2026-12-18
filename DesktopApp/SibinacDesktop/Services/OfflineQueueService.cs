using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Web.Script.Serialization;
using Npgsql;

namespace SibinacDesktop.Services
{
    public enum EstadoOperacaoOffline
    {
        Pendente,
        Enviando,
        Sincronizado,
        Conflito,
        Erro
    }

    public sealed class OperacaoOfflineItem
    {
        public string OperationId { get; set; }
        public string Tipo { get; set; }
        public string Referencia { get; set; }
        public string PayloadJson { get; set; }
        public Dictionary<string, string> Ficheiros { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        public string Estado { get; set; } = nameof(EstadoOperacaoOffline.Pendente);
        public int Tentativas { get; set; }
        public string UltimoErro { get; set; }
        public string Estacao { get; set; } = Environment.MachineName;
        public long CriadoEmUtcTicks { get; set; } = DateTime.UtcNow.Ticks;
        public long ProximaTentativaUtcTicks { get; set; } = DateTime.UtcNow.Ticks;
        public long? SincronizadoEmUtcTicks { get; set; }

        public Guid ObterGuid()
        {
            return Guid.TryParse(OperationId, out var g) ? g : Guid.Empty;
        }

        public DateTime CriadoEmUtc => new DateTime(CriadoEmUtcTicks, DateTimeKind.Utc);
        public DateTime ProximaTentativaUtc => new DateTime(ProximaTentativaUtcTicks, DateTimeKind.Utc);
    }

    public sealed class ResumoFilaOffline
    {
        public int Pendentes { get; set; }
        public int Enviando { get; set; }
        public int Conflitos { get; set; }
        public int Erros { get; set; }
        public int TotalActivos => Pendentes + Enviando + Conflitos + Erros;
    }

    /// <summary>
    /// Fila persistente offline (Outbox Pattern) baseada em ficheiros JSON atómicos
    /// em %LocalAppData%\SIBINAC_SERNIC\FilaOffline\ — zero dependências NuGet adicionais.
    /// Imagens são guardadas como PNGs separados em subpastas por operação.
    /// </summary>
    public static class OfflineQueueService
    {
        private static readonly object _sync = new object();
        private static readonly JavaScriptSerializer _json = new JavaScriptSerializer { MaxJsonLength = int.MaxValue };
        private static readonly int[] _backoffSegundos = { 30, 60, 300, 900 };
        private const int MaxTentativasAutomaticas = 12;

        public static event Action<ResumoFilaOffline> FilaAlterada;

        public static string PastaBase { get; } = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SIBINAC_SERNIC",
            "FilaOffline");

        private static string PastaPendentes => Path.Combine(PastaBase, "Itens");
        private static string PastaFicheiros => Path.Combine(PastaBase, "Anexos");

        private static void GarantirPastas()
        {
            Directory.CreateDirectory(PastaBase);
            Directory.CreateDirectory(PastaPendentes);
            Directory.CreateDirectory(PastaFicheiros);
        }

        /// <summary>
        /// Verifica se uma excepção corresponde a queda/indisponibilidade de rede ou PostgreSQL.
        /// </summary>
        public static bool EhErroDeConexao(Exception ex)
        {
            for (var atual = ex; atual != null; atual = atual.InnerException)
            {
                if (atual is SocketException || atual is TimeoutException || atual is IOException)
                    return true;

                if (atual is NpgsqlException npg)
                {
                    if (npg.IsTransient) return true;
                    var msg = npg.Message ?? string.Empty;
                    if (msg.IndexOf("Failed to connect", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        msg.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        msg.IndexOf("connection", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        msg.IndexOf("network", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        msg.IndexOf("terminating connection", StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Enfileira uma operação para sincronização posterior, copiando opcionalmente
        /// bitmaps/imagens para armazenamento local dedicado (evita Base64 no índice JSON).
        /// </summary>
        public static OperacaoOfflineItem Enfileirar(
            string tipo,
            string payloadJson,
            string referencia = null,
            Guid? operationId = null,
            IDictionary<string, Bitmap> imagensBitmap = null,
            IDictionary<string, string> caminhosFicheirosExistentes = null)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                throw new ArgumentException("O tipo da operação offline é obrigatório.", nameof(tipo));

            var id = (operationId.HasValue && operationId.Value != Guid.Empty)
                ? operationId.Value
                : Guid.NewGuid();

            var item = new OperacaoOfflineItem
            {
                OperationId = id.ToString("D"),
                Tipo = tipo.Trim(),
                Referencia = referencia ?? string.Empty,
                PayloadJson = payloadJson ?? "{}",
                Estado = nameof(EstadoOperacaoOffline.Pendente),
                Estacao = Environment.MachineName,
                CriadoEmUtcTicks = DateTime.UtcNow.Ticks,
                ProximaTentativaUtcTicks = DateTime.UtcNow.Ticks
            };

            lock (_sync)
            {
                GarantirPastas();
                var pastaAnexosOp = Path.Combine(PastaFicheiros, id.ToString("N"));

                if (imagensBitmap != null && imagensBitmap.Count > 0)
                {
                    Directory.CreateDirectory(pastaAnexosOp);
                    foreach (var kv in imagensBitmap)
                    {
                        if (kv.Value == null) continue;
                        var nomeSeguro = SanitizarNomeFicheiro(kv.Key) + ".png";
                        var destino = Path.Combine(pastaAnexosOp, nomeSeguro);
                        kv.Value.Save(destino, ImageFormat.Png);
                        item.Ficheiros[kv.Key] = destino;
                    }
                }

                if (caminhosFicheirosExistentes != null && caminhosFicheirosExistentes.Count > 0)
                {
                    Directory.CreateDirectory(pastaAnexosOp);
                    foreach (var kv in caminhosFicheirosExistentes)
                    {
                        if (string.IsNullOrWhiteSpace(kv.Value) || !File.Exists(kv.Value)) continue;
                        var ext = Path.GetExtension(kv.Value);
                        if (string.IsNullOrWhiteSpace(ext)) ext = ".bin";
                        var destino = Path.Combine(pastaAnexosOp, SanitizarNomeFicheiro(kv.Key) + ext);
                        File.Copy(kv.Value, destino, overwrite: true);
                        item.Ficheiros[kv.Key] = destino;
                    }
                }

                GuardarItemAtomico(item);
            }

            NotificarAlteracao();
            return item;
        }

        public static List<OperacaoOfflineItem> ListarTodos()
        {
            lock (_sync)
            {
                GarantirPastas();
                var lista = new List<OperacaoOfflineItem>();
                foreach (var ficheiro in Directory.GetFiles(PastaPendentes, "*.json"))
                {
                    try
                    {
                        var conteudo = File.ReadAllText(ficheiro, Encoding.UTF8);
                        var item = _json.Deserialize<OperacaoOfflineItem>(conteudo);
                        if (item != null && !string.IsNullOrWhiteSpace(item.OperationId))
                            lista.Add(item);
                    }
                    catch
                    {
                        // Ignora ficheiros corrompidos isolados para não travar a fila.
                    }
                }
                return lista.OrderBy(i => i.CriadoEmUtcTicks).ToList();
            }
        }

        public static List<OperacaoOfflineItem> ListarProntosParaEnvio()
        {
            var agora = DateTime.UtcNow.Ticks;
            return ListarTodos()
                .Where(i =>
                    string.Equals(i.Estado, nameof(EstadoOperacaoOffline.Pendente), StringComparison.OrdinalIgnoreCase) &&
                    i.ProximaTentativaUtcTicks <= agora)
                .OrderBy(i => i.CriadoEmUtcTicks)
                .ToList();
        }

        public static ResumoFilaOffline ObterResumo()
        {
            var todos = ListarTodos();
            return new ResumoFilaOffline
            {
                Pendentes = todos.Count(i => string.Equals(i.Estado, nameof(EstadoOperacaoOffline.Pendente), StringComparison.OrdinalIgnoreCase)),
                Enviando = todos.Count(i => string.Equals(i.Estado, nameof(EstadoOperacaoOffline.Enviando), StringComparison.OrdinalIgnoreCase)),
                Conflitos = todos.Count(i => string.Equals(i.Estado, nameof(EstadoOperacaoOffline.Conflito), StringComparison.OrdinalIgnoreCase)),
                Erros = todos.Count(i => string.Equals(i.Estado, nameof(EstadoOperacaoOffline.Erro), StringComparison.OrdinalIgnoreCase))
            };
        }

        public static void MarcarEnviando(string operationId)
        {
            AtualizarItem(operationId, item =>
            {
                item.Estado = nameof(EstadoOperacaoOffline.Enviando);
                item.Tentativas++;
            });
        }

        public static void MarcarSincronizado(string operationId)
        {
            lock (_sync)
            {
                var caminho = CaminhoItem(operationId);
                if (File.Exists(caminho))
                    File.Delete(caminho);

                if (Guid.TryParse(operationId, out var g))
                {
                    var pastaAnexosOp = Path.Combine(PastaFicheiros, g.ToString("N"));
                    if (Directory.Exists(pastaAnexosOp))
                    {
                        try { Directory.Delete(pastaAnexosOp, recursive: true); } catch { }
                    }
                }
            }
            NotificarAlteracao();
        }

        public static void MarcarFalha(string operationId, string erro, bool conflito = false)
        {
            AtualizarItem(operationId, item =>
            {
                item.UltimoErro = erro ?? "Falha desconhecida ao sincronizar.";
                if (conflito)
                {
                    item.Estado = nameof(EstadoOperacaoOffline.Conflito);
                    return;
                }

                if (item.Tentativas >= MaxTentativasAutomaticas)
                {
                    item.Estado = nameof(EstadoOperacaoOffline.Erro);
                    return;
                }

                var idx = Math.Min(Math.Max(item.Tentativas - 1, 0), _backoffSegundos.Length - 1);
                item.Estado = nameof(EstadoOperacaoOffline.Pendente);
                item.ProximaTentativaUtcTicks = DateTime.UtcNow.AddSeconds(_backoffSegundos[idx]).Ticks;
            });
        }

        public static void ReagendarPendente(string operationId)
        {
            AtualizarItem(operationId, item =>
            {
                item.Estado = nameof(EstadoOperacaoOffline.Pendente);
                item.Tentativas = 0;
                item.UltimoErro = null;
                item.ProximaTentativaUtcTicks = DateTime.UtcNow.Ticks;
            });
        }

        public static void ResetarItensEnviandoPresos()
        {
            lock (_sync)
            {
                GarantirPastas();
                var mudou = false;
                foreach (var item in ListarTodos())
                {
                    if (string.Equals(item.Estado, nameof(EstadoOperacaoOffline.Enviando), StringComparison.OrdinalIgnoreCase))
                    {
                        item.Estado = nameof(EstadoOperacaoOffline.Pendente);
                        item.ProximaTentativaUtcTicks = DateTime.UtcNow.Ticks;
                        GuardarItemAtomico(item);
                        mudou = true;
                    }
                }
                if (!mudou) return;
            }
            NotificarAlteracao();
        }

        private static void AtualizarItem(string operationId, Action<OperacaoOfflineItem> alteracao)
        {
            if (string.IsNullOrWhiteSpace(operationId)) return;
            lock (_sync)
            {
                var caminho = CaminhoItem(operationId);
                if (!File.Exists(caminho)) return;
                var item = _json.Deserialize<OperacaoOfflineItem>(File.ReadAllText(caminho, Encoding.UTF8));
                if (item == null) return;
                alteracao(item);
                GuardarItemAtomico(item);
            }
            NotificarAlteracao();
        }

        private static void GuardarItemAtomico(OperacaoOfflineItem item)
        {
            GarantirPastas();
            var destino = CaminhoItem(item.OperationId);
            var temp = destino + ".tmp";
            File.WriteAllText(temp, _json.Serialize(item), Encoding.UTF8);
            if (File.Exists(destino))
                File.Replace(temp, destino, destinationBackupFileName: null);
            else
                File.Move(temp, destino);
        }

        private static string CaminhoItem(string operationId)
        {
            var seguro = SanitizarNomeFicheiro(operationId);
            return Path.Combine(PastaPendentes, seguro + ".json");
        }

        private static string SanitizarNomeFicheiro(string valor)
        {
            var invalidos = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder((valor ?? "item").Length);
            foreach (var c in valor ?? "item")
                sb.Append(invalidos.Contains(c) ? '_' : c);
            return sb.ToString();
        }

        private static void NotificarAlteracao()
        {
            try
            {
                var handler = FilaAlterada;
                if (handler != null)
                    handler(ObterResumo());
            }
            catch { }
        }
    }
}
