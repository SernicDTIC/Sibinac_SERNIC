using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Forms.Modules;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Splash contextual de módulo: apresentado ao seleccionar uma opção
    /// no menu lateral. Após a animação, abre a segunda autenticação
    /// desktop e depois o ambiente do módulo — ambos a preencher a área
    /// restante do ecrã ao lado da barra lateral.
    /// </summary>
    public partial class SplashScreenModulo : Form
    {
        private const int LarguraBarraMenu = 170;

        private readonly ModuloSistema _modulo;
        private readonly Usuario _utilizador;
        private readonly Rectangle _areaModulo;

        public SplashScreenModulo(ModuloSistema modulo, Usuario utilizador)
        {
            _modulo = modulo;
            _utilizador = utilizador;
            _areaModulo = CalcularAreaModulo();

            InitializeComponent();
        }

        private static Rectangle CalcularAreaModulo()
        {
            var area = Screen.FromPoint(Point.Empty).WorkingArea;
            int x = area.Left + LarguraBarraMenu;
            int largura = Math.Max(400, area.Width - LarguraBarraMenu);
            return new Rectangle(x, area.Top, largura, area.Height);
        }

        private void SplashScreenModulo_Load(object sender, EventArgs e)
        {
            Icon = CarregarIcone();
            ConfigurarTextos();
            Text = "SERNIC — " + _modulo.Titulo;
            _ = ExecutarSequenciaAsync();
        }

        private void ConfigurarTextos()
        {
            lblModuloInfo.Text =
                "SIBINAC — " + _modulo.Titulo + "\r\n" +
                "Operador: " + (_utilizador?.NomeExibicao ?? "Aguardando sessão...");
            lblStatus.Text = "A preparar o módulo...";
            lblComponenteDetalhe.Text = "A inicializar componentes do módulo...";
            lblPercentual.Text = "0% completo";
        }

        private static Image _logoSernic;

        private static Image LogoSernic
        {
            get
            {
                if (_logoSernic == null)
                {
                    string caminho = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Resources", "sernic logo.png");
                    if (File.Exists(caminho))
                        _logoSernic = Image.FromFile(caminho);
                }
                return _logoSernic;
            }
        }

        private void PicLogo_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;

            var img = LogoSernic;
            if (img == null)
                return;

            // Desenha o logótipo SERNIC centrado, mantendo o aspeto e com
            // pequeno respiro à volta dentro do picLogo.
            float margem = 6f;
            float areaW = picLogo.Width - margem * 2f;
            float areaH = picLogo.Height - margem * 2f;
            float escala = Math.Min(areaW / img.Width, areaH / img.Height);
            int w = (int)(img.Width * escala);
            int h = (int)(img.Height * escala);
            int x = (picLogo.Width - w) / 2;
            int y = (picLogo.Height - h) / 2;

            g.DrawImage(img, x, y, w, h);
        }

        private async Task ExecutarSequenciaAsync()
        {
            try
            {
                // Animação de preparação do ambiente (~1.4s)
                const int totalPassos = 20;
                for (int i = 0; i <= totalPassos; i++)
                {
                    if (IsDisposed) return;
                    int pct = (i * 100) / totalPassos;

                    pnlProgressoAzul.Width = (pnlBarraInferior.Width * i) / totalPassos;
                    lblPercentual.Text = pct + "% completo";
                    lblComponenteDetalhe.Text = i < 10
                        ? "A carregar recursos do módulo..."
                        : "A validar permissões de acesso...";
                    await Task.Delay(70);
                }

                // Abre a segunda autenticação desktop na área restante
                using (var aut = new DesktopAutForm(_modulo, _utilizador))
                {
                    aut.ConfigurarArea(_areaModulo);
                    aut.Show(this);

                    await Task.Delay(50); // garante handle criado
                    await AguardarFechoAsync(aut);

                    if (aut.DialogResult != DialogResult.OK)
                    {
                        Close();
                        return;
                    }
                }

                // Autenticação bem sucedida: abre o ambiente do módulo
                var ambiente = CriarFormularioModulo(_modulo, _utilizador);
                ambiente.StartPosition = FormStartPosition.Manual;
                ambiente.Location = _areaModulo.Location;
                ambiente.Size = _areaModulo.Size;

                // A janela do módulo e o appbar comportam-se como um só
                // sistema: minimizar/restaurar numa afeta a outra.
                var appBar = Owner as Form;
                bool appBarMinimizadoPorNos = false;
                ambiente.Resize += (s, ev) =>
                {
                    if (appBar == null || appBar.IsDisposed)
                        return;

                    if (ambiente.WindowState == FormWindowState.Minimized &&
                        appBar.WindowState != FormWindowState.Minimized)
                    {
                        appBarMinimizadoPorNos = true;
                        appBar.WindowState = FormWindowState.Minimized;
                    }
                    else if (ambiente.WindowState == FormWindowState.Normal &&
                             appBarMinimizadoPorNos &&
                             appBar.WindowState == FormWindowState.Minimized)
                    {
                        appBarMinimizadoPorNos = false;
                        appBar.WindowState = FormWindowState.Normal;
                    }
                };

                ambiente.Show();

                Close();
            }
            catch
            {
                try { Close(); } catch { }
            }
        }

        /// <summary>Factory do formulário de ambiente consoante o módulo.</summary>
        private static Form CriarFormularioModulo(ModuloSistema modulo, Usuario utilizador)
        {
            // Páginas principais abrem o dashboard geral com acesso por perfil
            if (modulo.Codigo != null && modulo.Codigo.EndsWith("PAG-PRIN", StringComparison.OrdinalIgnoreCase))
                return new FormPaginaPrincipal(modulo, utilizador);

            // Latente → Aquisição de Boletim tem seleção de workflow própria
            if (modulo.Codigo == "LAT-AQUIS-BOL")
                return new FormSelecaoWorkflow(modulo, utilizador);

            return new ModuloForm(modulo, utilizador);
        }

        private static Task AguardarFechoAsync(Form form)
        {
            var tcs = new TaskCompletionSource<bool>();
            form.FormClosed += (s, e) => tcs.TrySetResult(true);
            return tcs.Task;
        }

        private static string CaminhoRecurso(string nome)
        {
            var caminho = System.IO.Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Resources", nome);
            return System.IO.File.Exists(caminho) ? caminho : null;
        }

        private static Icon CarregarIcone()
        {
            var caminho = CaminhoRecurso("Icon.ico");
            if (caminho == null) return SystemIcons.Application;
            try { return new Icon(caminho); }
            catch { return SystemIcons.Application; }
        }
    }
}
