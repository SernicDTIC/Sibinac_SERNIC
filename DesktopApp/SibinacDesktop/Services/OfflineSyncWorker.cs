using System;
using System.Collections.Concurrent;
using System.Threading;

namespace SibinacDesktop.Services
{
    public enum ResultadoEnvioOffline
    {
        Sincronizado,
        Conflito,
        FalhaTemporaria,
        FalhaPermanente
    }

    public sealed class EstadoSincronizacao
    {
        public bool Online { get; set; }
        public bool Sincronizando { get; set; }
        public int Pendentes { get; set; }
        public int Conflitos { get; set; }
        public int Erros { get; set; }
        public DateTime? UltimaVerificacaoUtc { get; set; }

        public string ObterTextoBadge()
        {
            if (Sincronizando)
                return Pendentes > 0 ? $"A sincronizar ({Pendentes})..." : "A sincronizar...";
            if (!Online)
                return Pendentes > 0 ? $"Offline • {Pendentes} pendente(s)" : "Offline";
            if (Conflitos > 0)
                return $"Online • {Conflitos} conflito(s)";
            if (Erros > 0)
                return $"Online • {Erros} erro(s)";
            if (Pendentes > 0)
                return $"Online • {Pendentes} na fila";
            return "Online • Sincronizado";
        }
    }

    /// <summary>
    /// Worker em segundo plano que monitoriza a ligação ao PostgreSQL e processa
    /// automaticamente as operações pendentes da OfflineQueueService em ordem FIFO.
    /// </summary>
    public static class OfflineSyncWorker
    {
        private static readonly ConcurrentDictionary<string, Func<OperacaoOfflineItem, (ResultadoEnvioOffline resultado, string erro)>> _handlers =
            new ConcurrentDictionary<string, Func<OperacaoOfflineItem, (ResultadoEnvioOffline, string)>>(StringComparer.OrdinalIgnoreCase);

        private static Timer _timer;
        private static int _emExecucao;
        private static EstadoSincronizacao _estadoAtual = new EstadoSincronizacao();

        public static event Action<EstadoSincronizacao> EstadoAlterado;

        public static EstadoSincronizacao EstadoAtual => _estadoAtual;

        public static void RegistarHandler(
            string tipoOperacao,
            Func<OperacaoOfflineItem, (ResultadoEnvioOffline resultado, string erro)> handler)
        {
            if (string.IsNullOrWhiteSpace(tipoOperacao) || handler == null) return;
            _handlers[tipoOperacao.Trim()] = handler;
        }

        public static void Iniciar(int intervaloSegundos = 30)
        {
            Parar();
            OfflineQueueService.ResetarItensEnviandoPresos();

            var periodoMs = Math.Max(10, intervaloSegundos) * 1000;
            _timer = new Timer(_ => ExecutarCiclo(), null, dueTime: 5000, period: periodoMs);
        }

        public static void Parar()
        {
            var t = Interlocked.Exchange(ref _timer, null);
            t?.Dispose();
        }

        /// <summary>
        /// Dispara um ciclo imediato de verificação e sincronização em background.
        /// </summary>
        public static void DispararAgora()
        {
            ThreadPool.QueueUserWorkItem(_ => ExecutarCiclo());
        }

        private static void ExecutarCiclo()
        {
            if (Interlocked.CompareExchange(ref _emExecucao, 1, 0) != 0)
                return;

            try
            {
                var resumo = OfflineQueueService.ObterResumo();
                var online = DatabaseService.TestarConexaoRapida(timeoutSegundos: 3);

                PublicarEstado(new EstadoSincronizacao
                {
                    Online = online,
                    Sincronizando = online && resumo.Pendentes > 0,
                    Pendentes = resumo.Pendentes,
                    Conflitos = resumo.Conflitos,
                    Erros = resumo.Erros,
                    UltimaVerificacaoUtc = DateTime.UtcNow
                });

                if (!online)
                    return;

                var prontos = OfflineQueueService.ListarProntosParaEnvio();
                foreach (var item in prontos)
                {
                    if (!_handlers.TryGetValue(item.Tipo, out var handler))
                        continue;

                    OfflineQueueService.MarcarEnviando(item.OperationId);
                    try
                    {
                        var (resultado, erro) = handler(item);
                        switch (resultado)
                        {
                            case ResultadoEnvioOffline.Sincronizado:
                                OfflineQueueService.MarcarSincronizado(item.OperationId);
                                break;
                            case ResultadoEnvioOffline.Conflito:
                                OfflineQueueService.MarcarFalha(item.OperationId, erro, conflito: true);
                                break;
                            case ResultadoEnvioOffline.FalhaPermanente:
                                // Força ida para estado Erro sem esperar pelas restantes tentativas.
                                OfflineQueueService.MarcarFalha(item.OperationId, erro, conflito: false);
                                break;
                            default:
                                OfflineQueueService.MarcarFalha(item.OperationId, erro, conflito: false);
                                break;
                        }
                    }
                    catch (Exception ex)
                    {
                        OfflineQueueService.MarcarFalha(item.OperationId, ex.Message, conflito: false);
                        if (OfflineQueueService.EhErroDeConexao(ex))
                            break; // Rede voltou a cair — tenta no próximo ciclo.
                    }
                }

                var resumoFinal = OfflineQueueService.ObterResumo();
                PublicarEstado(new EstadoSincronizacao
                {
                    Online = DatabaseService.TestarConexaoRapida(timeoutSegundos: 2),
                    Sincronizando = false,
                    Pendentes = resumoFinal.Pendentes,
                    Conflitos = resumoFinal.Conflitos,
                    Erros = resumoFinal.Erros,
                    UltimaVerificacaoUtc = DateTime.UtcNow
                });
            }
            catch
            {
                // Nunca deixar excepção do worker em background derrubar a aplicação WinForms.
            }
            finally
            {
                Interlocked.Exchange(ref _emExecucao, 0);
            }
        }

        private static void PublicarEstado(EstadoSincronizacao novoEstado)
        {
            _estadoAtual = novoEstado;
            try
            {
                EstadoAlterado?.Invoke(novoEstado);
            }
            catch { }
        }
    }
}
