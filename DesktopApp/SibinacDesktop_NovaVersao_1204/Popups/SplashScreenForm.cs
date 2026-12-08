using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Services;

namespace SibinacDesktop
{
    public partial class SplashScreenForm : Form
    {
        // URL de autenticação no portal Web (local para o protótipo/apresentação)
        private static readonly string WEB_LOGIN_URL =
            ConfigurationManager.AppSettings["WebLoginUrl"]
            ?? "http://localhost:5173/login?launcher=sibinac";

        /// <summary>API local de autenticação partilhada com o shell principal.</summary>
        public AuthApiService AuthApi { get; set; }

        // Tamanho base usado como referência para o layout proporcional
        private static readonly Size BaseClientSize = new Size(560, 360);

        private readonly Dictionary<Control, Font> _baseFonts = new Dictionary<Control, Font>();
        private readonly Dictionary<Control, Font> _scaledFonts = new Dictionary<Control, Font>();
        private float _lastScale = 1f;
        private int _lastPercentage;

        public SplashScreenForm()
        {
            InitializeComponent();

            // Layout responsivo é calculado manualmente (proporcional ao tamanho da janela)
            this.AutoScaleMode = AutoScaleMode.None;

            // Suaviza rendering e arredondamentos visuais
            SetStyle(ControlStyles.DoubleBuffer | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
            UpdateStyles();

            LayoutResponsive();

            // Inicia o fluxo de varredura assim que o formulário é exibido
            Shown += async (s, e) => await ExecutarVarreduraInicialAsync();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutResponsive();
        }

        private void EnsureBaseFonts()
        {
            var controls = new Control[] { picLogo, lblInstitution, lblTitle, lblSubTitle, lblStatus, lblVerifying, lblCopyright };
            foreach (var c in controls)
            {
                if (!_baseFonts.ContainsKey(c))
                {
                    _baseFonts[c] = c.Font;
                }
            }
        }

        private void LayoutResponsive()
        {
            if (pnlBackground == null || pnlBackground.Width <= 0 || pnlBackground.Height <= 0)
            {
                return;
            }

            EnsureBaseFonts();

            float sx = pnlBackground.Width / (float)BaseClientSize.Width;
            float sy = pnlBackground.Height / (float)BaseClientSize.Height;
            float s = Math.Max(0.6f, Math.Min((sx + sy) / 2f, 2.5f));

            SetBounds(picLogo, 35, 55, 150, 150, sx, sy);
            SetBounds(lblInstitution, 200, 75, 347, 36, sx, sy);
            SetLocation(lblTitle, 194, 110, sx, sy);
            SetBounds(lblSubTitle, 200, 162, 330, 20, sx, sy);
            SetLocation(lblStatus, 37, 253, sx, sy);
            SetBounds(lblVerifying, 350, 253, 170, 15, sx, sy);
            SetBounds(pnlProgressBar, 40, 275, 480, 6, sx, sy);
            SetLocation(lblCopyright, 37, 323, sx, sy);

            ApplyProgressFill();
            ScaleFonts(s);
        }

        private static int R(float value, float scale) => (int)Math.Round(value * scale);

        private static void SetBounds(Control control, int x, int y, int w, int h, float sx, float sy)
        {
            control.SetBounds(R(x, sx), R(y, sy), R(w, sx), R(h, sy));
        }

        private static void SetLocation(Control control, int x, int y, float sx, float sy)
        {
            control.Location = new Point(R(x, sx), R(y, sy));
        }

        private void ScaleFonts(float scale)
        {
            if (Math.Abs(scale - _lastScale) < 0.02f)
            {
                return;
            }
            _lastScale = scale;

            foreach (var pair in _baseFonts)
            {
                Control control = pair.Key;
                Font baseFont = pair.Value;
                float newSize = baseFont.Size * scale;

                if (_scaledFonts.TryGetValue(control, out Font current))
                {
                    current.Dispose();
                    _scaledFonts.Remove(control);
                    control.Font = baseFont;
                }

                if (Math.Abs(newSize - baseFont.Size) > 0.05f)
                {
                    Font scaled = new Font(baseFont.FontFamily, newSize, baseFont.Style, baseFont.Unit, baseFont.GdiCharSet);
                    _scaledFonts[control] = scaled;
                    control.Font = scaled;
                }
            }
        }

        private async Task ExecutarVarreduraInicialAsync()
        {
            try
            {
                // Etapa 1: Carregamento do sistema
                AtualizarProgresso("A carregar módulos e dependências...", "A inicializar...", 15);
                await Task.Delay(600);

                // Etapa 2: Varredura de Conexões de Rede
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

                // Etapa 3: Varredura da Base de Dados
                AtualizarProgresso("A verificar conexão à base de dados criminal...", "Base de Dados...", 75);
                bool dbOk = await VerificarConexaoBaseDadosAsync();
                await Task.Delay(500);

                if (!dbOk)
                {
                    AtualizarProgresso("Falha de acesso à base de dados. Verifique o serviço.", "Erro BD", 80);
                    MessageBox.Show(
                        "Não foi possível estabelecer conexão com o servidor de base de dados SIBINAC.\r\n" +
                        "Verifique se o serviço local/rede está ativo antes de continuar.",
                        "SIBINAC — Falha na Varredura de Sistema",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    Application.Exit();
                    return;
                }

                AtualizarProgresso("Base de dados acessível. Sincronização operacional.", "BD: OK", 85);
                await Task.Delay(400);

                // Etapa 4: Finalização — arranca a API de autenticação local
                // e abre o Portal Web de login no navegador.
                AtualizarProgresso("A iniciar serviços de autenticação...", "API Local", 92);
                if (AuthApi == null) AuthApi = new AuthApiService();
                AuthApi.Iniciar();
                await Task.Delay(300);

                AtualizarProgresso("A lançar Portal Web de Autenticação...", "Portal Web", 96);
                LancarPortalWeb();

                // O splash permanece visível até a autenticação web ser bem sucedida.
                AtualizarProgresso("Autenticação web em curso no navegador...", "Aguardando Login", 100);

                var autenticado = await AguardarAutenticacaoWebAsync();
                if (!autenticado)
                {
                    // Portal web fechado antes do login ou splash cancelado:
                    // encerra todo o sistema (menu lateral incluído).
                    Application.Exit();
                    return;
                }

                // Fecha o Splash; o menu lateral já está visível e assume
                // o ecrã, partilhando-o com a janela do navegador.
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocorreu um erro durante a varredura inicial:\r\n" + ex.Message,
                    "SIBINAC — Erro de Inicialização",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                Application.Exit();
            }
        }

        private void AtualizarProgresso(string statusText, string phaseText, int percentage)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => AtualizarProgresso(statusText, phaseText, percentage)));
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
            int maxWidth = pnlProgressBar.Width;
            int targetWidth = (maxWidth * _lastPercentage) / 100;
            pnlProgressFill.Width = Math.Min(targetWidth, maxWidth);
        }

        private async Task<bool> VerificarConexaoRedeAsync()
        {
            return await Task.Run(() =>
            {
                try
                {
                    // No protótipo, pinga o localhost ou gateway local
                    using (Ping pinger = new Ping())
                    {
                        PingReply reply = pinger.Send("127.0.0.1", 1000);
                        return reply.Status == IPStatus.Success;
                    }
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

        /// <summary>
        /// Aguarda até o utilizador concluir a autenticação no portal web.
        /// Devolve false se o splash for fechado ou se o navegador do portal
        /// web for fechado antes da autenticação (heartbeat interrompido).
        /// </summary>
        private async Task<bool> AguardarAutenticacaoWebAsync()
        {
            const double TimeoutHeartbeatSegundos = 6.0;
            var inicioEspera = DateTime.Now;
            var heartbeatVisto = false;

            while (!IsDisposed)
            {
                if (AuthApi.UtilizadorWeb != null)
                    return true;

                if (AuthApi.UltimoHeartbeat != DateTime.MinValue)
                    heartbeatVisto = true;

                if (heartbeatVisto)
                {
                    // O portal web deixou de responder: navegador fechado
                    // antes da autenticação → encerra todo o sistema.
                    if ((DateTime.Now - AuthApi.UltimoHeartbeat).TotalSeconds > TimeoutHeartbeatSegundos)
                        return false;
                }
                else if ((DateTime.Now - inicioEspera).TotalSeconds > 30)
                {
                    // O portal web nunca chegou a carregar (ex.: servidor em baixo)
                    return false;
                }

                await Task.Delay(400);
            }

            return false;
        }

        private void LancarPortalWeb()
        {
            // Se já existe um navegador com a aba do login SIBINAC aberta,
            // reutiliza-a (traz para primeiro plano) em vez de abrir outra aba.
            if (ReutilizarAbaLoginExistente())
                return;

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = WEB_LOGIN_URL,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Erro ao abrir navegador: " + ex.Message);
            }
        }

        /// <summary>
        /// Procura uma janela de navegador já aberta com o portal SIBINAC
        /// (título da janela contém "sibinac" ou "sernic") e traz-a para
        /// primeiro plano. Devolve true se reutilizou uma aba existente.
        /// </summary>
        private static bool ReutilizarAbaLoginExistente()
        {
            string[] navegadores = { "chrome", "msedge", "firefox", "brave", "opera" };
            foreach (string nome in navegadores)
            {
                Process[] processos;
                try { processos = Process.GetProcessesByName(nome); }
                catch { continue; }

                foreach (var p in processos)
                {
                    try
                    {
                        if (p.MainWindowHandle == IntPtr.Zero) continue;
                        string titulo = p.MainWindowTitle ?? "";
                        if (titulo.IndexOf("sibinac", StringComparison.OrdinalIgnoreCase) < 0 &&
                            titulo.IndexOf("sernic", StringComparison.OrdinalIgnoreCase) < 0)
                            continue;

                        // Traz a janela existente para primeiro plano.
                        SetForegroundWindow(p.MainWindowHandle);
                        ShowWindow(p.MainWindowHandle, SW_RESTORE);
                        return true;
                    }
                    catch { /* processo pode ter terminado */ }
                }
            }
            return false;
        }

        private const int SW_RESTORE = 9;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        // Sombra suave na janela sem bordas
        protected override CreateParams CreateParams
        {
            get
            {
                const int CS_DROPSHADOW = 0x20000;
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= CS_DROPSHADOW;
                return cp;
            }
        }
    }
}