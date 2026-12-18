using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main;

public partial class SplashScreenForm : Form
{
    private static readonly string WEB_LOGIN_URL = ConfigurationManager.AppSettings["WebLoginUrl"] ?? "http://127.0.0.1:5080/login?launcher=sibinac";
    private static readonly string WEB_LOGIN_URL_FALLBACK = ConfigurationManager.AppSettings["WebLoginUrlFallback"] ?? "http://localhost:5173/login?launcher=sibinac";

    private static readonly Size BaseClientSize = new Size(620, 340);

    private readonly Dictionary<Control, Font> _baseFonts = new Dictionary<Control, Font>();

    private readonly Dictionary<Control, Font> _scaledFonts = new Dictionary<Control, Font>();

    private float _lastScale = 1f;

    private int _lastPercentage;

    public AuthApiService AuthApi { get; set; }

    internal ServidoresLocais ServidoresLocais { get; set; }

    protected override CreateParams CreateParams
    {
        get
        {
            CreateParams createParams = base.CreateParams;
            createParams.ClassStyle |= 131072;
            return createParams;
        }
    }

    public SplashScreenForm()
    {
        InitializeComponent();
        Rectangle areaUtil = AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = BaseClientSize;
        MinimumSize = Size;
        MaximumSize = Size;
        Location = new Point(
            areaUtil.Left + Math.Max(0, (areaUtil.Width - Width) / 2),
            areaUtil.Top + Math.Max(0, (areaUtil.Height - Height) / 2));
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
        UpdateStyles();
        LayoutResponsive();
        Shown += async (object s, EventArgs e) =>
        {
            await ExecutarVarreduraInicialAsync();
        };
        ConfirmacaoFecho.Registar(this);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutResponsive();
    }

    private void EnsureBaseFonts()
    {
        Control[] array = new Control[7] { picLogo, lblInstitution, lblTitle, lblSubTitle, lblStatus, lblVerifying, lblCopyright };
        foreach (Control control in array)
        {
            if (control != null && !_baseFonts.ContainsKey(control))
            {
                _baseFonts[control] = control.Font;
            }
        }
    }

    private void LayoutResponsive()
    {
        if (pnlBackground != null && pnlBackground.Width > 0 && pnlBackground.Height > 0)
        {
            EnsureBaseFonts();
            float num = (float)pnlBackground.Width / (float)BaseClientSize.Width;
            float num2 = (float)pnlBackground.Height / (float)BaseClientSize.Height;
            float scale = Math.Max(0.6f, Math.Min((num + num2) / 2f, 2.5f));
            SetBounds(picLogo, 35, 45, 150, 150, num, num2);
            SetBounds(lblInstitution, 200, 68, 385, 36, num, num2);
            SetLocation(lblTitle, 196, 102, num, num2);
            SetBounds(lblSubTitle, 200, 156, 385, 22, num, num2);
            SetLocation(lblStatus, 37, 240, num, num2);
            SetBounds(lblVerifying, 400, 240, 183, 18, num, num2);
            SetBounds(pnlProgressBar, 37, 264, 546, 6, num, num2);
            SetLocation(lblCopyright, 37, 302, num, num2);
            ApplyProgressFill();
            ScaleFonts(scale);
        }
    }

    private static int R(float value, float scale)
    {
        return (int)Math.Round(value * scale);
    }

    private static void SetBounds(Control control, int x, int y, int w, int h, float sx, float sy)
    {
        if (control != null)
        {
            control.SetBounds(R(x, sx), R(y, sy), R(w, sx), R(h, sy));
        }
    }

    private static void SetLocation(Control control, int x, int y, float sx, float sy)
    {
        if (control != null)
        {
            control.Location = new Point(R(x, sx), R(y, sy));
        }
    }

    private void ScaleFonts(float scale)
    {
        if (Math.Abs(scale - _lastScale) < 0.02f)
        {
            return;
        }
        _lastScale = scale;
        foreach (KeyValuePair<Control, Font> baseFont in _baseFonts)
        {
            Control key = baseFont.Key;
            Font value = baseFont.Value;
            float num = value.Size * scale;
            if (_scaledFonts.TryGetValue(key, out var value2))
            {
                value2.Dispose();
                _scaledFonts.Remove(key);
                key.Font = value;
            }
            if (Math.Abs(num - value.Size) > 0.05f)
            {
                Font font = new Font(value.FontFamily, num, value.Style, value.Unit, value.GdiCharSet);
                _scaledFonts[key] = font;
                key.Font = font;
            }
        }
    }

    private async Task ExecutarVarreduraInicialAsync()
    {
        try
        {
            AtualizarProgresso("A carregar módulos e dependências...", "A inicializar...", 15);
            await Task.Delay(600);
            AtualizarProgresso("A verificar conectividade com a rede SERNIC...", "Varredura de Rede...", 40);
            bool redeOk = await VerificarConexaoRedeAsync();
            await Task.Delay(400);
            if (!redeOk)
            {
                AtualizarProgresso("Aviso: Rede indisponível. Operação offline permitida.", "Rede: OFFLINE", 55);
                await Task.Delay(800);
            }
            else
            {
                AtualizarProgresso("Rede operacional detectada.", "Rede: OK", 60);
                await Task.Delay(400);
            }
            AtualizarProgresso("A verificar conexão à base de dados criminal...", "Base de Dados...", 75);
            bool dbOk = await VerificarConexaoBaseDadosAsync();
            await Task.Delay(500);
            if (!dbOk)
            {
                AtualizarProgresso("Falha de acesso à base de dados. Verifique o serviço.", "Erro BD", 80);
                MessageBox.Show("Não foi possível estabelecer conexão com o servidor de base de dados SIBINAC.\r\nVerifique se o serviço local/rede está ativo antes de continuar.", "SIBINAC — Falha na Varredura de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                DialogResult = DialogResult.Cancel;
                FecharSemConfirmacao();
                return;
            }
            AtualizarProgresso("Base de dados acessível. Sincronização operacional.", "BD: OK", 85);
            await Task.Delay(400);
            if (ServidoresLocais != null)
            {
                await ServidoresLocais.IniciarAsync((estado) =>
                {
                    AtualizarProgresso(estado, "Serviços locais", 89);
                });
            }
            AtualizarProgresso("A iniciar serviços de autenticação...", "API Local", 92);
            if (AuthApi == null)
            {
                AuthApi = new AuthApiService();
            }
            AuthApi.Iniciar();
            await Task.Delay(300);
            AtualizarProgresso("A lançar Portal Web de Autenticação...", "Portal Web", 96);
            await LancarPortalWebAsync();
            AtualizarProgresso("Autenticação web em curso no navegador...", "Aguardando Login", 100);
            if (!(await AguardarAutenticacaoWebAsync()))
            {
                DialogResult = DialogResult.Cancel;
                FecharSemConfirmacao();
                return;
            }
            DialogResult = DialogResult.OK;
            FecharSemConfirmacao();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ocorreu um erro durante a varredura inicial:\r\n" + ex.Message, "SIBINAC — Erro de Inicialização", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            DialogResult = DialogResult.Abort;
            FecharSemConfirmacao();
        }
    }

    private void FecharSemConfirmacao()
    {
        ConfirmacaoFecho.IgnorarProximoFecho(this);
        Close();
    }

    private void AtualizarProgresso(string statusText, string phaseText, int percentage)
    {
        if (IsDisposed || Disposing)
        {
            return;
        }
        if (InvokeRequired)
        {
            Invoke((Action)(() =>
            {
                AtualizarProgresso(statusText, phaseText, percentage);
            }));
            return;
        }
        lblStatus.Text = statusText;
        lblVerifying.Text = phaseText;
        _lastPercentage = percentage;
        ApplyProgressFill();
        pnlBackground.Refresh();
    }

    private void ApplyProgressFill()
    {
        if (pnlProgressBar != null && pnlProgressFill != null)
        {
            int num = pnlProgressBar.Width;
            int val = num * _lastPercentage / 100;
            pnlProgressFill.Width = Math.Min(val, num);
        }
    }

    private async Task<bool> VerificarConexaoRedeAsync()
    {
        return await Task.Run(() =>
        {
            try
            {
                using Ping ping = new Ping();
                return ping.Send("127.0.0.1", 1000).Status == IPStatus.Success;
            }
            catch
            {
                return false;
            }
        });
    }

    private async Task<bool> VerificarConexaoBaseDadosAsync()
    {
        return await Task.Run(() => DatabaseService.TestarConexao());
    }

    private async Task<bool> AguardarAutenticacaoWebAsync()
    {
        if (AuthApi == null)
        {
            return false;
        }
        DateTime inicioEspera = DateTime.Now;
        bool heartbeatVisto = false;
        while (!IsDisposed)
        {
            if (AuthApi.UtilizadorWeb != null)
            {
                return true;
            }
            if (AuthApi.UltimoHeartbeat != DateTime.MinValue)
            {
                heartbeatVisto = true;
            }
            if (heartbeatVisto)
            {
                if ((DateTime.Now - AuthApi.UltimoHeartbeat).TotalSeconds > 6.0)
                {
                    return false;
                }
            }
            else if ((DateTime.Now - inicioEspera).TotalSeconds > 30.0)
            {
                return false;
            }
            await Task.Delay(400);
        }
        return false;
    }

    private const int SwRestore = 9;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpShowWindow = 0x0040;
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(IntPtr hWnd, StringBuilder texto, int capacidade);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(IntPtr hWnd, int comando);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int largura, int altura, uint flags);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        private async Task<string> ResolverUrlPortalAsync()
    {
        // Prefere a URL principal (API central 5080). Se nao responder, usa fallback (Vite dev).
        if (await UrlDisponivelAsync(WEB_LOGIN_URL)) return WEB_LOGIN_URL;
        if (await UrlDisponivelAsync(WEB_LOGIN_URL_FALLBACK)) return WEB_LOGIN_URL_FALLBACK;
        return WEB_LOGIN_URL;
    }

    private static async Task<bool> UrlDisponivelAsync(string url)
    {
        return await Task.Run(() =>
        {
            try
            {
                var uri = new Uri(url);
                var origem = uri.GetLeftPart(UriPartial.Authority) + "/api/auth/ping";
                var req = (HttpWebRequest)WebRequest.Create(origem);
                req.Timeout = 2000;
                req.Method = "GET";
                using (var resp = (HttpWebResponse)req.GetResponse())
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

    private async Task LancarPortalWebAsync()
    {
        string url = await ResolverUrlPortalAsync();
        Rectangle areaUtil = AreaAplicacao.ObterAreaUtil(Screen.FromPoint(Point.Empty).WorkingArea);
        if (BrowserTabManager.ReutilizarAbaLoginSibinac(url, WEB_LOGIN_URL_FALLBACK, areaUtil))
            return;

        IntPtr janelaPortal = IntPtr.Zero;
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            if (!string.Equals(url, WEB_LOGIN_URL_FALLBACK, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    Process.Start(new ProcessStartInfo { FileName = WEB_LOGIN_URL_FALLBACK, UseShellExecute = true });
                }
                catch
                {
                    MessageBox.Show("Nao foi possivel abrir o portal web de autenticacao.\r\n" + ex.Message,
                        "SIBINAC - Portal Web", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        for (int tentativa = 0; tentativa < 20 && janelaPortal == IntPtr.Zero; tentativa++)
        {
            await Task.Delay(250);
            janelaPortal = EncontrarJanelaNavegador(portalSibinac: true);
        }

        if (janelaPortal == IntPtr.Zero)
        {
            janelaPortal = EncontrarJanelaNavegador(portalSibinac: false);
        }

        if (janelaPortal == IntPtr.Zero)
        {
            return;
        }

        ShowWindowAsync(janelaPortal, SwRestore);
        await Task.Delay(200);
        SetWindowPos(janelaPortal, IntPtr.Zero, areaUtil.Left, areaUtil.Top, areaUtil.Width, areaUtil.Height, SwpNoZOrder | SwpShowWindow);
        SetForegroundWindow(janelaPortal);
    }
    private static IntPtr EncontrarJanelaNavegador(bool portalSibinac)
    {
        IntPtr janelaEncontrada = IntPtr.Zero;
        string[] navegadores = { "msedge", "chrome", "firefox", "brave", "opera" };
        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd)) return true;

            uint idProcesso;
            GetWindowThreadProcessId(hWnd, out idProcesso);
            try
            {
                using (Process processo = Process.GetProcessById((int)idProcesso))
                {
                    bool navegador = false;
                    foreach (string nome in navegadores)
                    {
                        if (string.Equals(processo.ProcessName, nome, StringComparison.OrdinalIgnoreCase))
                        {
                            navegador = true;
                            break;
                        }
                    }
                    if (!navegador) return true;
                }
            }
            catch (ArgumentException)
            {
                return true;
            }

            var titulo = new StringBuilder(512);
            GetWindowText(hWnd, titulo, titulo.Capacity);
            if (!portalSibinac || titulo.ToString().IndexOf("SIBINAC", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                janelaEncontrada = hWnd;
                return false;
            }
            return true;
        }, IntPtr.Zero);
        return janelaEncontrada;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        foreach (Font value in _scaledFonts.Values)
        {
            value.Dispose();
        }
        _scaledFonts.Clear();
        base.Dispose(disposing);
    }
}