using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;
using System.Windows.Forms;

namespace SibinacDesktop.Services;

internal static class BrowserTabManager
{
    private const int SwRestore = 9;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpShowWindow = 0x0040;
    private const int EsperaAtualizacaoBarraMs = 50;
    private const int MaxTentativasBarra = 16;

    private static readonly HashSet<string> ProcessosNavegador = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "msedge",
        "chrome",
        "firefox",
        "brave",
        "opera",
        "vivaldi",
        "chromium",
        "arc"
    };

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(IntPtr hWnd, int command);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);

    /// <summary>
    /// Percorre as janelas e abas de navegadores abertos; ao encontrar uma aba do SIBINAC,
    /// traz a janela para frente e força o encerramento da sessão existente (?forceLogout=1)
    /// para que o utilizador inicie uma nova sessão sem abrir abas duplicadas.
    /// </summary>
    public static bool ReutilizarAbaLoginSibinac(
        string urlLogin,
        string urlLoginFallback,
        Rectangle areaUtil)
    {
        Uri uriPrincipal = CriarUriNormalizada(urlLogin);
        Uri uriFallback = CriarUriNormalizada(urlLoginFallback);
        if (uriPrincipal == null && uriFallback == null)
            return false;

        var janelasNavegador = ListarJanelasNavegadorVisiveis();
        foreach (IntPtr hWnd in janelasNavegador)
        {
            try
            {
                AutomationElement janela = AutomationElement.FromHandle(hWnd);
                if (janela == null)
                    continue;

                AutomationElement barraEndereco = EncontrarBarraEndereco(janela);
                if (barraEndereco == null)
                    continue;

                // Caminho rápido: verifica primeiro se a aba já ativa é a do SIBINAC
                string enderecoInicial = ObterEndereco(barraEndereco);
                string urlCorrespondente = CorresponderUrlPortal(enderecoInicial, urlLogin, uriPrincipal, urlLoginFallback, uriFallback);
                if (urlCorrespondente != null)
                {
                    FocarENavegarLogout(hWnd, barraEndereco, urlCorrespondente, areaUtil);
                    return true;
                }

                // Percorre as demais abas da janela
                AutomationElementCollection abas = janela.FindAll(
                    TreeScope.Descendants,
                    new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.TabItem));

                if (abas == null || abas.Count == 0)
                    continue;

                // Prioriza abas cujo título já indica SIBINAC / SERNIC / login
                var candidatas = new List<AutomationElement>();
                foreach (AutomationElement aba in abas)
                {
                    try
                    {
                        string nome = aba.Current.Name;
                        if (NomeIndicaPortal(nome))
                            candidatas.Add(aba);
                    }
                    catch (Exception ex) when (EhErroAutomacao(ex))
                    {
                    }
                }

                foreach (AutomationElement aba in candidatas)
                {
                    try
                    {
                        string enderecoAntes = ObterEndereco(barraEndereco);
                        bool selecionada = false;

                        if (aba.TryGetCurrentPattern(SelectionItemPattern.Pattern, out object padrao))
                        {
                            var sel = (SelectionItemPattern)padrao;
                            if (!sel.Current.IsSelected)
                            {
                                sel.Select();
                                selecionada = true;
                            }
                        }

                        string enderecoAtual = selecionada
                            ? AguardarAtualizacaoEndereco(barraEndereco, enderecoAntes, uriPrincipal, uriFallback)
                            : ObterEndereco(barraEndereco);

                        urlCorrespondente = CorresponderUrlPortal(enderecoAtual, urlLogin, uriPrincipal, urlLoginFallback, uriFallback);
                        if (urlCorrespondente == null)
                            continue;

                        FocarENavegarLogout(hWnd, barraEndereco, urlCorrespondente, areaUtil);
                        return true;
                    }
                    catch (Exception ex) when (EhErroAutomacao(ex))
                    {
                    }
                }
            }
            catch (Exception ex) when (EhErroAutomacao(ex))
            {
            }
        }

        return false;
    }

    private static List<IntPtr> ListarJanelasNavegadorVisiveis()
    {
        var resultado = new List<IntPtr>();
        EnumWindows((hWnd, lParam) =>
        {
            if (IsWindowVisible(hWnd) && EhJanelaDeNavegador(hWnd))
                resultado.Add(hWnd);
            return true;
        }, IntPtr.Zero);
        return resultado;
    }

    private static void FocarENavegarLogout(
        IntPtr hWnd,
        AutomationElement barraEndereco,
        string urlPortal,
        Rectangle areaUtil)
    {
        ShowWindowAsync(hWnd, SwRestore);
        SetWindowPos(
            hWnd,
            IntPtr.Zero,
            areaUtil.Left,
            areaUtil.Top,
            areaUtil.Width,
            areaUtil.Height,
            SwpNoZOrder | SwpShowWindow);
        SetForegroundWindow(hWnd);
        Thread.Sleep(120);

        string urlLogout = AdicionarForcarLogout(urlPortal);
        NavegarPara(barraEndereco, urlLogout);
    }

    private static string AguardarAtualizacaoEndereco(
        AutomationElement barraEndereco,
        string enderecoAnterior,
        Uri uriPrincipal,
        Uri uriFallback)
    {
        string ultimo = enderecoAnterior;
        for (int i = 0; i < MaxTentativasBarra; i++)
        {
            Thread.Sleep(EsperaAtualizacaoBarraMs);
            string atual = ObterEndereco(barraEndereco);
            if (string.IsNullOrWhiteSpace(atual))
                continue;

            ultimo = atual;
            if (!string.Equals(atual, enderecoAnterior, StringComparison.OrdinalIgnoreCase))
                return atual;

            if (MesmoPortal(atual, uriPrincipal) || MesmoPortal(atual, uriFallback))
                return atual;
        }
        return ultimo;
    }

    private static bool EhJanelaDeNavegador(IntPtr hWnd)
    {
        GetWindowThreadProcessId(hWnd, out uint processId);
        try
        {
            using Process processo = Process.GetProcessById((int)processId);
            return ProcessosNavegador.Contains(processo.ProcessName);
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    private static bool EhErroAutomacao(Exception ex)
    {
        return ex is InvalidOperationException ||
               ex is ElementNotAvailableException ||
               ex is TimeoutException ||
               ex is COMException;
    }

    private static bool NomeIndicaPortal(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            return false;

        return nome.IndexOf("SIBINAC", StringComparison.OrdinalIgnoreCase) >= 0 ||
               nome.IndexOf("SERNIC", StringComparison.OrdinalIgnoreCase) >= 0 ||
               nome.IndexOf("127.0.0.1:5080", StringComparison.OrdinalIgnoreCase) >= 0 ||
               nome.IndexOf("localhost:5173", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static string CorresponderUrlPortal(
        string enderecoAtual,
        string urlLogin,
        Uri uriPrincipal,
        string urlLoginFallback,
        Uri uriFallback)
    {
        if (MesmoPortal(enderecoAtual, uriPrincipal))
            return urlLogin;
        if (MesmoPortal(enderecoAtual, uriFallback))
            return urlLoginFallback;
        return null;
    }

    private static bool MesmoPortal(string endereco, Uri uriReferencia)
    {
        if (uriReferencia == null || string.IsNullOrWhiteSpace(endereco))
            return false;

        Uri uriAtual = CriarUriNormalizada(endereco);
        if (uriAtual == null)
            return false;

        return uriAtual.Port == uriReferencia.Port &&
               (string.Equals(uriAtual.Host, uriReferencia.Host, StringComparison.OrdinalIgnoreCase) ||
                (EhLoopback(uriAtual.Host) && EhLoopback(uriReferencia.Host)));
    }

    private static bool EhLoopback(string host)
    {
        return string.Equals(host, "localhost", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(host, "127.0.0.1", StringComparison.OrdinalIgnoreCase) ||
               string.Equals(host, "::1", StringComparison.OrdinalIgnoreCase);
    }

    private static Uri CriarUriNormalizada(string endereco)
    {
        if (string.IsNullOrWhiteSpace(endereco))
            return null;

        string texto = endereco.Trim();
        if (texto.StartsWith("chrome://", StringComparison.OrdinalIgnoreCase) ||
            texto.StartsWith("edge://", StringComparison.OrdinalIgnoreCase) ||
            texto.StartsWith("about:", StringComparison.OrdinalIgnoreCase) ||
            texto.StartsWith("brave://", StringComparison.OrdinalIgnoreCase))
            return null;

        if (texto.IndexOf("://", StringComparison.Ordinal) < 0)
            texto = "http://" + texto;

        return Uri.TryCreate(texto, UriKind.Absolute, out Uri uri) ? uri : null;
    }

    private static string AdicionarForcarLogout(string url)
    {
        var uri = new UriBuilder(url);
        var parametros = uri.Query.TrimStart('?')
            .Split(new[] { '&' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(p => !p.StartsWith("forceLogout=", StringComparison.OrdinalIgnoreCase))
            .ToList();
        parametros.Add("forceLogout=1");
        uri.Query = string.Join("&", parametros);
        return uri.Uri.ToString();
    }

    private static AutomationElement EncontrarBarraEndereco(AutomationElement janela)
    {
        OrCondition condicao = new OrCondition(
            new PropertyCondition(AutomationElement.NameProperty, "Address and search bar"),
            new PropertyCondition(AutomationElement.NameProperty, "Barra de endereço e pesquisa"),
            new PropertyCondition(AutomationElement.NameProperty, "Barra de endereço"),
            new PropertyCondition(AutomationElement.NameProperty, "Barra de endereços"),
            new PropertyCondition(AutomationElement.NameProperty, "Search with Google or enter address"),
            new PropertyCondition(AutomationElement.NameProperty, "Search or enter address"),
            new PropertyCondition(AutomationElement.NameProperty, "Pesquisar ou introduzir endereço"),
            new PropertyCondition(AutomationElement.NameProperty, "Pesquise com o Google ou digite um endereço"),
            new PropertyCondition(AutomationElement.AutomationIdProperty, "view_1020"),
            new PropertyCondition(AutomationElement.AutomationIdProperty, "urlbar-input"));

        AutomationElement barra = janela.FindFirst(TreeScope.Descendants, condicao);
        if (barra != null)
            return barra;

        // Fallback genérico: primeiro Edit com ValuePattern dentro de uma toolbar
        AutomationElementCollection edits = janela.FindAll(
            TreeScope.Descendants,
            new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit));

        foreach (AutomationElement edit in edits)
        {
            try
            {
                if (edit.TryGetCurrentPattern(ValuePattern.Pattern, out object p) &&
                    !((ValuePattern)p).Current.IsReadOnly)
                {
                    string valor = ((ValuePattern)p).Current.Value ?? "";
                    if (valor.Contains(".") || valor.Contains(":") || valor.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        return edit;
                }
            }
            catch (Exception ex) when (EhErroAutomacao(ex))
            {
            }
        }

        return null;
    }

    private static string ObterEndereco(AutomationElement barraEndereco)
    {
        if (barraEndereco == null)
            return "";

        try
        {
            if (barraEndereco.TryGetCurrentPattern(ValuePattern.Pattern, out object padrao))
                return ((ValuePattern)padrao).Current.Value ?? "";
        }
        catch (Exception ex) when (EhErroAutomacao(ex))
        {
        }

        return "";
    }

    private static void NavegarPara(AutomationElement barraEndereco, string url)
    {
        if (barraEndereco == null || string.IsNullOrWhiteSpace(url))
            return;

        try
        {
            if (barraEndereco.TryGetCurrentPattern(ValuePattern.Pattern, out object padrao) &&
                !((ValuePattern)padrao).Current.IsReadOnly)
            {
                barraEndereco.SetFocus();
                ((ValuePattern)padrao).SetValue(url);
                SendKeys.SendWait("{ENTER}");
                return;
            }
        }
        catch (Exception ex) when (EhErroAutomacao(ex))
        {
        }

        try
        {
            barraEndereco.SetFocus();
            SendKeys.SendWait("^l");
            Thread.Sleep(50);
            SendKeys.SendWait(EscaparSendKeys(url));
            SendKeys.SendWait("{ENTER}");
        }
        catch
        {
        }
    }

    private static string EscaparSendKeys(string texto)
    {
        if (string.IsNullOrEmpty(texto))
            return "";

        var sb = new System.Text.StringBuilder(texto.Length);
        foreach (char c in texto)
        {
            if (c == '+' || c == '^' || c == '%' || c == '~' || c == '(' || c == ')' || c == '{' || c == '}')
                sb.Append('{').Append(c).Append('}');
            else
                sb.Append(c);
        }
        return sb.ToString();
    }
}
