using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace SibinacDesktop.Services;

internal sealed class ServidoresLocais : IDisposable
{
    private readonly List<Process> _processosIniciados = new List<Process>();
    private bool _disposed;

    public async Task IniciarAsync(Action<string> onEstado = null)
    {
        if (_disposed)
        {
            throw new ObjectDisposedException(nameof(ServidoresLocais));
        }

        onEstado?.Invoke("A verificar servicos locais do SIBINAC...");

        // 1) API central (ApiServer) - porta 5080
        bool apiAtiva = await PortaAbertaAsync("127.0.0.1", 5080);
        if (!apiAtiva)
        {
            onEstado?.Invoke("A iniciar API central (Sibinac.Api)...");
            apiAtiva = await TentarIniciarApiServerAsync(onEstado);
        }

        if (apiAtiva)
        {
            if (!await VerificarBaseDeDadosCompartilhadaAsync())
            {
                throw new InvalidOperationException(
                    "A API local e o DesktopApp estão ligados a bases de dados diferentes. " +
                    "Reinicie a API com a base configurada pelo DesktopApp.");
            }
            onEstado?.Invoke("API central ativa (http://127.0.0.1:5080).");
        }
        else
            onEstado?.Invoke("API central nao detetada (modo local limitado).");

        // 2) (Opcional) WebApp dev server - porta 5173 (apenas informativo)
        bool webDev = await PortaAbertaAsync("127.0.0.1", 5173);
        if (webDev)
            onEstado?.Invoke("Portal Web (Vite dev) ativo na porta 5173.");
        else
            onEstado?.Invoke("Portal Web sera servido pela API central.");

        onEstado?.Invoke("Servicos locais verificados.");
    }

    private static async Task<bool> VerificarBaseDeDadosCompartilhadaAsync()
    {
        var serializer = new JavaScriptSerializer();
        var pedido = serializer.Serialize(new
        {
            databaseId = DatabaseService.ObterIdentificadorBaseDeDados()
        });

        using (var cliente = new WebClient())
        {
            cliente.Headers[HttpRequestHeader.ContentType] = "application/json";
            try
            {
                string resposta = await cliente.UploadStringTaskAsync(
                    "http://127.0.0.1:5080/api/internal/database-check",
                    "POST",
                    pedido);
                var resultado = serializer.Deserialize<Dictionary<string, object>>(resposta);
                return resultado != null &&
                    resultado.TryGetValue("sameDatabase", out var mesmaBase) &&
                    Convert.ToBoolean(mesmaBase);
            }
            catch (WebException ex)
            {
                throw new InvalidOperationException(
                    "Não foi possível verificar se a API e o DesktopApp usam a mesma base de dados.",
                    ex);
            }
        }
    }

    private async Task<bool> TentarIniciarApiServerAsync(Action<string> onEstado)
    {
        try
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            // Procurar o projeto ApiServer subindo na arvore (ambiente de desenvolvimento)
            string projeto = EncontrarApiServerCsproj(baseDir);
            if (projeto == null)
            {
                onEstado?.Invoke("Projeto ApiServer nao encontrado para arranque automatico.");
                return false;
            }

            var psi = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = "run --project \"" + projeto + "\" --urls http://127.0.0.1:5080",
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Path.GetDirectoryName(projeto) ?? baseDir,
            };

            // A API local deve usar exactamente o ficheiro já resolvido pelo DesktopApp.
            psi.Environment["Database__Path"] = DatabaseService.DbPath;
            psi.Environment["SIBINAC_DATABASE_PATH"] = DatabaseService.DbPath;

            var proc = Process.Start(psi);
            if (proc != null)
            {
                _processosIniciados.Add(proc);
            }

            // Aguarda API ficar pronta (max ~15s)
            for (int i = 0; i < 30; i++)
            {
                await Task.Delay(500);
                if (await PortaAbertaAsync("127.0.0.1", 5080))
                    return true;
                if (proc != null && proc.HasExited)
                    break;
            }

            // Ultima tentativa: ping HTTP
            return await HttpOkAsync("http://127.0.0.1:5080/api/auth/ping");
        }
        catch (Exception ex)
        {
            onEstado?.Invoke("Falha ao iniciar API central: " + ex.Message);
            return false;
        }
    }

    private static string EncontrarApiServerCsproj(string baseDir)
    {
        // Candidatos comuns relativos ao bin do DesktopApp
        var candidatos = new[]
        {
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "ApiServer", "Sibinac.Api.csproj")),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "ApiServer", "Sibinac.Api.csproj")),
            Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "..", "..", "ApiServer", "Sibinac.Api.csproj")),
        };
        foreach (var c in candidatos)
        {
            if (File.Exists(c)) return c;
        }

        // Subir arvore procurando pasta ApiServer/Sibinac.Api.csproj
        var dir = new DirectoryInfo(baseDir);
        for (int i = 0; i < 8 && dir != null; i++, dir = dir.Parent)
        {
            var p = Path.Combine(dir.FullName, "ApiServer", "Sibinac.Api.csproj");
            if (File.Exists(p)) return p;
        }
        return null;
    }

    private static async Task<bool> PortaAbertaAsync(string host, int porta)
    {
        return await Task.Run(() =>
        {
            Socket socket = null;
            try
            {
                IPAddress endereco;
                if (!IPAddress.TryParse(host, out endereco))
                    endereco = Dns.GetHostAddresses(host)[0];

                socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                socket.ReceiveTimeout = 400;
                socket.SendTimeout = 400;
                socket.Connect(new IPEndPoint(endereco, porta));
                return socket.Connected;
            }
            catch (SocketException)
            {
                return false;
            }
            catch (IndexOutOfRangeException)
            {
                return false;
            }
            finally
            {
                if (socket != null)
                    socket.Dispose();
            }
        });
    }

    private static async Task<bool> HttpOkAsync(string url)
    {
        return await Task.Run(() =>
        {
            try
            {
                var req = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url);
                req.Timeout = 2000;
                req.ReadWriteTimeout = 2000;
                req.Method = "GET";
                using (var resp = (System.Net.HttpWebResponse)req.GetResponse())
                {
                    return (int)resp.StatusCode >= 200 && (int)resp.StatusCode < 300;
                }
            }
            catch
            {
                return false;
            }
        });
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }
        _disposed = true;

        foreach (Process proc in _processosIniciados)
        {
            try
            {
                if (!proc.HasExited)
                {
                    proc.Kill();
                }
                proc.Dispose();
            }
            catch
            {
                // Ignorar falhas ao encerrar processos auxiliares
            }
        }
        _processosIniciados.Clear();
    }
}
