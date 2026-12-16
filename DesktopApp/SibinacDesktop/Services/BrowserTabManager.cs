using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Automation;
using System.Windows.Forms;

namespace SibinacDesktop.Services;

internal static class BrowserTabManager
{
    private const int SwRestore = 9;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpShowWindow = 0x0040;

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

    public static bool ReutilizarAbaLoginSibinac(
        string urlLogin,
        string urlLoginFallback,
        Rectangle areaUtil)
    {
        bool reutilizada = false;
        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd) || !EhJanelaDeNavegador(hWnd))
                return true;

            try
            {
                AutomationElement janela = AutomationElement.FromHandle(hWnd);
                if (janela == null)
                    return true;

                AutomationElementCollection abas = janela.FindAll(
                    TreeScope.Descendants,
                    new PropertyCondition(
                        AutomationElement.ControlTypeProperty,
                        ControlType.TabItem));

                foreach (AutomationElement aba in abas)
                {
                    try
                    {
                        if (!NomeIndicaPortal(aba.Current.Name))
                            continue;

                        if (aba.TryGetCurrentPattern(SelectionItemPattern.Pattern, out object padrao))
                            ((SelectionItemPattern)padrao).Select();

                        AutomationElement barraEndereco = EncontrarBarraEndereco(janela);
                        string enderecoAtual = ObterEndereco(barraEndereco);
                        string urlCorrespondente = MesmoPortal(enderecoAtual, urlLogin)
                            ? urlLogin
                            : MesmoPortal(enderecoAtual, urlLoginFallback)
                                ? urlLoginFallback
                                : null;
                        if (urlCorrespondente == null)
                            continue;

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
                        NavegarPara(barraEndereco, AdicionarForcarLogout(urlCorrespondente));
                        reutilizada = true;
                        return false;
                    }
                    catch (Exception ex) when (
                        ex is InvalidOperationException ||
                        ex is ElementNotAvailableException ||
                        ex is TimeoutException ||
                        ex is COMException)
                    {
                    }
                }
            }
            catch (Exception ex) when (
                ex is InvalidOperationException ||
                ex is ElementNotAvailableException ||
                ex is TimeoutException ||
                ex is COMException)
            {
            }

            return true;
        }, IntPtr.Zero);

        return reutilizada;
    }

    private static bool EhJanelaDeNavegador(IntPtr hWnd)
    {
        GetWindowThreadProcessId(hWnd, out uint processId);
        try
        {
            using Process processo = Process.GetProcessById((int)processId);
            string[] navegadores = { "msedge", "chrome", "firefox", "brave", "opera" };
            foreach (string navegador in navegadores)
            {
                if (string.Equals(processo.ProcessName, navegador, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
        }
        catch (ArgumentException)
        {
        }

        return false;
    }

    private static bool NomeIndicaPortal(string nome)
    {
        return !string.IsNullOrWhiteSpace(nome) &&
            (nome.IndexOf("SIBINAC", StringComparison.OrdinalIgnoreCase) >= 0 ||
             nome.IndexOf("login", StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static bool MesmoPortal(string endereco, string urlLogin)
    {
        if (!Uri.TryCreate(endereco, UriKind.Absolute, out Uri uriAtual) ||
            !Uri.TryCreate(urlLogin, UriKind.Absolute, out Uri uriLogin))
            return false;

        return string.Equals(
            uriAtual.GetLeftPart(UriPartial.Authority),
            uriLogin.GetLeftPart(UriPartial.Authority),
            StringComparison.OrdinalIgnoreCase);
    }

    private static string AdicionarForcarLogout(string url)
    {
        UriBuilder uri = new UriBuilder(url);
        string query = uri.Query.TrimStart('?');
        uri.Query = string.IsNullOrWhiteSpace(query)
            ? "forceLogout=1"
            : query + "&forceLogout=1";
        return uri.Uri.ToString();
    }

    private static AutomationElement EncontrarBarraEndereco(AutomationElement janela)
    {
        OrCondition condicao = new OrCondition(
            new PropertyCondition(AutomationElement.NameProperty, "Address and search bar"),
            new PropertyCondition(AutomationElement.NameProperty, "Barra de endereço"),
            new PropertyCondition(AutomationElement.NameProperty, "Search with Google or enter address"),
            new PropertyCondition(AutomationElement.NameProperty, "Search or enter address"),
            new PropertyCondition(AutomationElement.AutomationIdProperty, "view_1020"),
            new PropertyCondition(AutomationElement.AutomationIdProperty, "urlbar-input"));

        return janela.FindFirst(TreeScope.Descendants, condicao);
    }

    private static string ObterEndereco(AutomationElement barraEndereco)
    {
        if (barraEndereco == null)
            return "";

        if (barraEndereco.TryGetCurrentPattern(ValuePattern.Pattern, out object padrao))
            return ((ValuePattern)padrao).Current.Value ?? "";

        return "";
    }

    private static void NavegarPara(AutomationElement barraEndereco, string url)
    {
        if (barraEndereco == null)
            return;

        barraEndereco.SetFocus();
        SendKeys.SendWait("^l");
        SendKeys.SendWait(url);
        SendKeys.SendWait("{ENTER}");
    }
}
