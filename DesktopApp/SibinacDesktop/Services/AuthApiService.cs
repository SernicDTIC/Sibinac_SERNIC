using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// API local de autenticação (TCP HTTP em 127.0.0.1) consumida
    /// pelo portal web de login (WebApp). Mantém a autenticação
    /// centralizada na aplicação desktop, sem necessidade de
    /// reserva de URL (HttpListener/HTTP.sys).
    /// </summary>
    public class AuthApiService : IDisposable
    {
        public const int PortaPadrao = 47832;

        public event Action<Usuario> OnUtilizadorAutenticado;

        private readonly int _porta;
        private TcpListener _listener;
        private CancellationTokenSource _cts;
        private bool _emExecucao;

        /// <summary>Utilizador autenticado via portal web (sessão activa).</summary>
        public Usuario UtilizadorWeb { get; private set; }

        /// <summary>Último heartbeat recebido do portal web (DateTime.MinValue = nunca).</summary>
        public DateTime UltimoHeartbeat { get; private set; } = DateTime.MinValue;

        /// <summary>
        /// Identificador único desta instância do serviço de autenticação.
        /// Muda a cada arranque do sistema desktop — o portal web usa-o
        /// para detectar reinicializações e forçar novo login.
        /// </summary>
        public string InstanciaId { get; } = Guid.NewGuid().ToString("N");

        public AuthApiService(int porta = PortaPadrao)
        {
            _porta = porta;
        }

        public void Iniciar()
        {
            if (_emExecucao) return;

            DatabaseService.Inicializar();

            _cts = new CancellationTokenSource();
            var listener = new TcpListener(IPAddress.Loopback, _porta);
            listener.Start();
            _listener = listener;
            _emExecucao = true;

            Task.Run(() => Loop(listener, _cts.Token));
        }

        private async Task Loop(TcpListener listener, CancellationToken ct)
        {
            if (listener == null) return;

            while (_emExecucao && !ct.IsCancellationRequested)
            {
                TcpClient client = null;
                try
                {
                    client = await listener.AcceptTcpClientAsync();
                }
                catch (ObjectDisposedException)
                {
                    break;
                }
                catch (InvalidOperationException)
                {
                    break;
                }
                catch (SocketException)
                {
                    if (ct.IsCancellationRequested) break;
                    continue;
                }

                if (client != null)
                    _ = Task.Run(() => ProcessarCliente(client));
            }
        }

        private void ProcessarCliente(TcpClient client)
        {
            if (client == null) return;

            try
            {
                using (client)
                using (var stream = client.GetStream())
                {
                    var pedido = LerPedido(stream);
                    if (pedido == null) return;

                    var resposta = Encaminhar(pedido);
                    var buffer = Encoding.UTF8.GetBytes(resposta);
                    stream.Write(buffer, 0, buffer.Length);
                }
            }
            catch (IOException)
            {
            }
            catch (ObjectDisposedException)
            {
            }
        }

        private class PedidoHttp
        {
            public string Metodo;
            public string Caminho;
            public Dictionary<string, string> Headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            public string Corpo = "";
        }

        private PedidoHttp LerPedido(NetworkStream stream)
        {
            var buffer = new byte[8192];
            var ms = new System.IO.MemoryStream();
            int lidos;
            int headerEnd = -1;

            // Lê até encontrar o fim dos headers (\r\n\r\n)
            while (headerEnd < 0)
            {
                lidos = stream.Read(buffer, 0, buffer.Length);
                if (lidos <= 0) return null;
                ms.Write(buffer, 0, lidos);

                var bytes = ms.GetBuffer();
                var count = (int)ms.Length;
                for (int i = 0; i + 3 < count; i++)
                {
                    if (bytes[i] == '\r' && bytes[i + 1] == '\n' &&
                        bytes[i + 2] == '\r' && bytes[i + 3] == '\n')
                    {
                        headerEnd = i + 4;
                        break;
                    }
                }

                if (ms.Length > 1024 * 1024) return null; // payload excessivo
            }

            var tudo = Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
            var split = tudo.IndexOf("\r\n\r\n", StringComparison.Ordinal);
            var cabecalho = tudo.Substring(0, split);
            var corpo = tudo.Substring(split + 4);

            var linhas = cabecalho.Split(new[] { "\r\n" }, StringSplitOptions.None);
            var requestLine = linhas[0].Split(' ');
            if (requestLine.Length < 2) return null;

            var pedido = new PedidoHttp
            {
                Metodo = requestLine[0].ToUpperInvariant(),
                Caminho = requestLine[1]
            };

            int contentLength = 0;
            for (int i = 1; i < linhas.Length; i++)
            {
                var idx = linhas[i].IndexOf(':');
                if (idx <= 0) continue;
                var nome = linhas[i].Substring(0, idx).Trim();
                var valor = linhas[i].Substring(idx + 1).Trim();
                pedido.Headers[nome] = valor;
                if (nome.Equals("Content-Length", StringComparison.OrdinalIgnoreCase))
                    int.TryParse(valor, out contentLength);
            }

            // Garante leitura do corpo completo
            while (Encoding.UTF8.GetByteCount(corpo) < contentLength)
            {
                lidos = stream.Read(buffer, 0, buffer.Length);
                if (lidos <= 0) break;
                corpo += Encoding.UTF8.GetString(buffer, 0, lidos);
            }

            pedido.Corpo = corpo.Length > contentLength && contentLength > 0
                ? corpo.Substring(0, contentLength)
                : corpo;

            return pedido;
        }

        private string Encaminhar(PedidoHttp pedido)
        {
            var caminho = pedido.Caminho.Split('?')[0].Trim('/');

            if (pedido.Metodo == "OPTIONS")
                return RespostaHttp(204, "{}");

            if (pedido.Metodo == "POST" && caminho == "api/auth/login")
                return TratarLogin(pedido);

            if (pedido.Metodo == "GET" && caminho == "api/auth/ping")
            {
                UltimoHeartbeat = DateTime.Now;
                return RespostaHttp(200,
                    "{\"success\":true,\"instancia\":\"" + InstanciaId + "\"}");
            }

            if (pedido.Metodo == "GET" && caminho == "api/auth/session")
                return TratarSessao();

            if (pedido.Metodo == "POST" && caminho == "api/auth/logout")
            {
                UtilizadorWeb = null;
                return RespostaHttp(200, "{\"success\":true}");
            }

            return RespostaHttp(404, "{\"success\":false,\"erro\":\"Endpoint nao encontrado.\"}");
        }

        private string TratarLogin(PedidoHttp pedido)
        {
            var dados = new JavaScriptSerializer()
                .Deserialize<Dictionary<string, object>>(pedido.Corpo)
                ?? new Dictionary<string, object>();

            var username = dados.TryGetValue("username", out var u) ? u?.ToString() : null;
            var password = dados.TryGetValue("password", out var p) ? p?.ToString() : null;

            var usuario = DatabaseService.ValidarCredenciais(username, password);
            if (usuario == null)
                return RespostaHttp(401, "{\"success\":false,\"erro\":\"Credenciais invalidas.\"}");

            var token = Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N");
            DatabaseService.RegistarSessao(usuario.Id, token);

            UtilizadorWeb = usuario;
            OnUtilizadorAutenticado?.Invoke(usuario);

            // Minimiza o navegador do portal web para a barra de tarefas
            MinimizarNavegador.MinimizarJanelasComTitulo("SIBINAC");

            var json = new JavaScriptSerializer().Serialize(new
            {
                success = true,
                token,
                usuario = new
                {
                    usuario.Id,
                    usuario.Username,
                    usuario.Nome,
                    usuario.NomeExibicao,
                    usuario.Perfil,
                    usuario.Email
                }
            });

            return RespostaHttp(200, json);
        }

        private string TratarSessao()
        {
            if (UtilizadorWeb == null)
                return RespostaHttp(200,
                    "{\"success\":true,\"autenticado\":false,\"instancia\":\"" + InstanciaId + "\"}");

            var json = new JavaScriptSerializer().Serialize(new
            {
                success = true,
                autenticado = true,
                instancia = InstanciaId,
                usuario = new
                {
                    UtilizadorWeb.Id,
                    UtilizadorWeb.Username,
                    UtilizadorWeb.Nome,
                    UtilizadorWeb.NomeExibicao,
                    UtilizadorWeb.Perfil,
                    UtilizadorWeb.Email
                }
            });

            return RespostaHttp(200, json);
        }

        private static string RespostaHttp(int status, string json)
        {
            var reason = status == 200 ? "OK" : status == 204 ? "No Content" :
                         status == 401 ? "Unauthorized" : status == 404 ? "Not Found" : "Error";
            var corpo = Encoding.UTF8.GetBytes(json);

            var cabecalho = new StringBuilder();
            cabecalho.Append("HTTP/1.1 ").Append(status).Append(' ').Append(reason).Append("\r\n");
            cabecalho.Append("Content-Type: application/json; charset=utf-8\r\n");
            cabecalho.Append("Access-Control-Allow-Origin: *\r\n");
            cabecalho.Append("Access-Control-Allow-Methods: GET, POST, OPTIONS\r\n");
            cabecalho.Append("Access-Control-Allow-Headers: Content-Type\r\n");
            cabecalho.Append("Content-Length: ").Append(corpo.Length).Append("\r\n");
            cabecalho.Append("Connection: close\r\n\r\n");

            return cabecalho.ToString() + json;
        }

        public void Dispose()
        {
            _emExecucao = false;
            try { _cts?.Cancel(); } catch { }
            try { _listener?.Stop(); } catch (ObjectDisposedException) { }
            _listener = null;
        }
    }
}
