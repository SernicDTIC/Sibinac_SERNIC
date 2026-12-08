using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Barra/janela lateral fixa no lado esquerdo do ecrã com alternância
    /// de contextos (Gerenciador, Latente e Pessoa) e botões de ação.
    /// </summary>
    public partial class MenuLateralForm : Form
    {
        private static readonly Color CorTopoAbas = Color.FromArgb(227, 245, 254);
        private static readonly Color CorAbasAtiva = Color.White;
        private static readonly Color CorFundoSidebar = Color.FromArgb(15, 35, 60);
        private static readonly Color CorFundoSidebarAtivo = Color.FromArgb(29, 91, 140);

        private const int LarguraForm = 170;

        private readonly AuthApiService _authApi;
        private readonly BotaoMenuLateral[] _slotsOpcoes;
        private string _categoriaAtual = "Gerenciador";
        private string _codigoOpcaoAtiva;
        private SplashScreenModulo _splashModulo;
        private bool _saidaConfirmada;

        private static readonly Dictionary<string, List<ModuloSistema>> OpcoesPorCategoria =
            new Dictionary<string, List<ModuloSistema>>
            {
                ["Gerenciador"] = new List<ModuloSistema>
                {
                    new ModuloSistema("GER-PAG-PRIN", "Página Principal", "Acesso à página principal do gerenciador.", "\uE80F"),
                    new ModuloSistema("GER-MAN-DADOS", "Manutenção de Dados", "Manutenção e gestão de dados do sistema.", "\uE90F"),
                    new ModuloSistema("GER-VIS-CENT", "Visualizador Central", "Consulta no visualizador central.", "\uE8A1"),
                    new ModuloSistema("GER-PREF-USR", "Preferências do Usuário", "Configuração de preferências do usuário.", "\uE713")
                },
                ["Latente"] = new List<ModuloSistema>
                {
                    new ModuloSistema("LAT-AQUIS-BOL", "Aquisição de Boletim", "Aquisição e registo de boletim de latentes.", "\uE896"),
                    new ModuloSistema("LAT-PAG-PRIN", "Página Principal", "Acesso à página principal de latentes.", "\uE80F"),
                    new ModuloSistema("LAT-MAN-DADOS", "Manutenção de Dados", "Manutenção de dados de impressões latentes.", "\uE90F"),
                    new ModuloSistema("LAT-COMP-REG", "Comparar Registo", "Comparação de registos biométricos/latentes.", "\uE8C8")
                },
                ["Pessoa"] = new List<ModuloSistema>
                {
                    new ModuloSistema("PES-PER-LAT", "Perito Latentes", "Módulo de análise de perito em latentes.", "\uE77B"),
                    new ModuloSistema("PES-PAG-PRIN", "Página Principal", "Acesso à página principal de pessoa.", "\uE80F"),
                    new ModuloSistema("PES-COMP-REG", "Comparar Registo", "Comparação de registos de pessoa.", "\uE8C8")
                }
            };

        /// <summary>
        /// Construtor sem parâmetros exigido pelo Designer do Visual Studio.
        /// </summary>
        public MenuLateralForm()
        {
            InitializeComponent();
            ConfigurarRenderizacao();

            _slotsOpcoes = new[]
            {
                btnOptPaginaPrincipal,
                btnOptManutencaoDados,
                btnOptVisualizadorCentral,
                btnOptPreferenciasUsuario
            };

            VincularModulosAosBotoes("Gerenciador");
            AtualizarEstadoCategorias();
            AjustarLarguras();
            FormClosing += MenuLateralForm_FormClosing;
        }

        /// <summary>Ajusta a largura dos botões/labels para preencher o painel sem cortes.</summary>
        private void AjustarLarguras()
        {
            if (menuFlowlayout == null || pnlCategorias == null || pnlRodape == null)
                return;

            int wOpcoes = menuFlowlayout.ClientSize.Width - menuFlowlayout.Padding.Horizontal - 4;
            foreach (Control c in menuFlowlayout.Controls)
                if (wOpcoes > 40) c.Width = wOpcoes;

            int wCat = pnlCategorias.ClientSize.Width - pnlCategorias.Padding.Horizontal - 4;
            foreach (Control c in pnlCategorias.Controls)
                if (wCat > 40) c.Width = wCat;

            int wRod = pnlRodape.ClientSize.Width - pnlRodape.Padding.Horizontal - 4;
            foreach (Control c in pnlRodape.Controls)
                if (wRod > 40) c.Width = wRod;
        }

        private void ConfigurarRenderizacao()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            HabilitarDoubleBuffer(pnlSidebar);
            HabilitarDoubleBuffer(menuFlowlayout);
            HabilitarDoubleBuffer(pnlCategorias);
            HabilitarDoubleBuffer(pnlRodape);

            pnlSidebar.BackColor = CorFundoSidebar;
            menuFlowlayout.BackColor = CorFundoSidebar;
        }

        private static void HabilitarDoubleBuffer(Control control)
        {
            if (control == null) return;
            typeof(Control).InvokeMember(
                "DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null,
                control,
                new object[] { true });
        }

        public MenuLateralForm(AuthApiService authApi) : this()
        {
            _authApi = authApi ?? throw new ArgumentNullException(nameof(authApi));

            Icon = CarregarIcone();
            ConfigurarPosicaoEsquerdaTela();
            SelecionarCategoria("Gerenciador");
            AtualizarEstadoSessao();

            _authApi.OnUtilizadorAutenticado += u =>
                InvokeIfRequired(() =>
                {
                    AtualizarEstadoSessao();
                    // Re-filtra os módulos conforme o perfil do utilizador que acabou de entrar
                    SelecionarCategoria(_categoriaAtual);
                });
        }

        // ------------------------------------------------------------------
        // Posicionamento no lado esquerdo do ecrã
        // ------------------------------------------------------------------

        private void ConfigurarPosicaoEsquerdaTela()
        {
            var areaTrabalho = Screen.FromPoint(Point.Empty).WorkingArea;

            StartPosition = FormStartPosition.Manual;
            WindowState = FormWindowState.Normal;
            Location = new Point(areaTrabalho.Left, areaTrabalho.Top);
            Size = new Size(LarguraForm, areaTrabalho.Height);
            MinimumSize = new Size(LarguraForm, 400);
            MaximumSize = new Size(LarguraForm, areaTrabalho.Height);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            AjustarLarguras();
            if (!DesignMode && IsHandleCreated && WindowState != FormWindowState.Minimized)
            {
                var areaTrabalho = Screen.FromPoint(Location).WorkingArea;
                if (Width != LarguraForm)
                    Width = LarguraForm;
                if (Left != areaTrabalho.Left)
                    Left = areaTrabalho.Left;
            }
        }

        private void MenuLateralForm_Load(object sender, EventArgs e)
        {
            if (!DesignMode)
                ConfigurarPosicaoEsquerdaTela();
        }

        // ------------------------------------------------------------------
        // Alternância de categorias e vinculação aos botões do Designer
        // ------------------------------------------------------------------

        private void BtnCategoria_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is string categoria)
                SelecionarCategoria(categoria);
        }

        private void SelecionarCategoria(string categoria)
        {
            if (!OpcoesPorCategoria.ContainsKey(categoria))
                return;

            _categoriaAtual = categoria;

            AtualizarEstadoCategorias();
            AtualizarEstiloBotaoCategoria(btnCatGerenciador, categoria == "Gerenciador");
            AtualizarEstiloBotaoCategoria(btnCatLatente, categoria == "Latente");
            AtualizarEstiloBotaoCategoria(btnCatPessoa, categoria == "Pessoa");

            VincularModulosAosBotoes(categoria);
            AtualizarDisponibilidadeOpcoes();
        }

        /// <summary>Módulos visíveis na categoria para o nível do utilizador actual.</summary>
        private List<ModuloSistema> ModulosVisiveis(string categoria)
        {
            var usuario = _authApi?.UtilizadorWeb;
            // Sem sessão web: mostra todos os módulos da categoria —
            // ficam visíveis mas desabilitados até o login.
            if (usuario == null)
                return OpcoesPorCategoria[categoria];

            return OpcoesPorCategoria[categoria]
                .Where(m => Acesso.PodeVerModulo(m, usuario.Nivel))
                .ToList();
        }

        /// <summary>Desactiva os separadores de categoria sem módulos acessíveis.</summary>
        private void AtualizarEstadoCategorias()
        {
            if (btnCatGerenciador != null) btnCatGerenciador.Enabled = ModulosVisiveis("Gerenciador").Count > 0;
            if (btnCatLatente != null) btnCatLatente.Enabled = ModulosVisiveis("Latente").Count > 0;
            if (btnCatPessoa != null) btnCatPessoa.Enabled = ModulosVisiveis("Pessoa").Count > 0;
        }

        private static void AtualizarEstiloBotaoCategoria(Button btn, bool ativa)
        {
            btn.BackColor = ativa ? CorAbasAtiva : CorTopoAbas;
            btn.ForeColor = ativa ? Color.Black : Color.FromArgb(71, 85, 105);
        }

        private void VincularModulosAosBotoes(string categoria)
        {
            var opcoes = ModulosVisiveis(categoria);

            for (int i = 0; i < _slotsOpcoes.Length; i++)
            {
                var botao = _slotsOpcoes[i];
                if (i < opcoes.Count)
                {
                    var modulo = opcoes[i];
                    botao.Tag = modulo;
                    botao.Icone = modulo.Icone;
                    botao.Text = modulo.Titulo;
                    botao.Visible = true;
                    AtualizarCorBotaoOpcao(botao);
                }
                else
                {
                    botao.Tag = null;
                    botao.Icone = null;
                    botao.Text = string.Empty;
                    botao.Visible = false;
                    botao.BackColor = CorFundoSidebar;
                }
            }
        }

        private void AtualizarDisponibilidadeOpcoes()
        {
            bool autenticado = _authApi?.UtilizadorWeb != null;
            foreach (var btn in _slotsOpcoes)
            {
                btn.Enabled = autenticado;
                AtualizarCorBotaoOpcao(btn);
                btn.Invalidate();
            }
        }

        private void AtualizarCorBotaoOpcao(BotaoMenuLateral btn)
        {
            var modulo = btn.Tag as ModuloSistema;
            bool ativo = modulo != null && string.Equals(modulo.Codigo, _codigoOpcaoAtiva, StringComparison.OrdinalIgnoreCase);
            btn.BackColor = ativo ? CorFundoSidebarAtivo : CorFundoSidebar;
            btn.ForeColor = Color.White;
            btn.BadgeAtivo = ativo;
        }

        // ------------------------------------------------------------------
        // Fluxo de execução das opções e sessão
        // ------------------------------------------------------------------

        private void BtnOpcao_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is ModuloSistema opcao)
                AbrirOpcao(opcao);
        }

        private void AbrirOpcao(ModuloSistema opcao)
        {
            if (_authApi?.UtilizadorWeb == null)
            {
                MessageBox.Show(
                    "Sessão web não autenticada.\r\n" +
                    "Autentique-se no portal web para aceder aos módulos do SIBINAC.",
                    "SIBINAC — Sessão Necessária",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (!Acesso.PodeVerModulo(opcao, _authApi.UtilizadorWeb.Nivel))
            {
                MessageBox.Show(
                    $"O perfil «{_authApi.UtilizadorWeb.Perfil}» não tem permissão para abrir «{opcao.Titulo}».",
                    "SIBINAC — Acesso Negado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            MarcarOpcaoAtiva(opcao.Codigo);
            AbrirSplashModulo(opcao);
        }

        private void AbrirSplashModulo(ModuloSistema opcao)
        {
            if (_splashModulo != null && !_splashModulo.IsDisposed)
            {
                _splashModulo.Close();
                _splashModulo = null;
            }

            _splashModulo = new SplashScreenModulo(opcao, _authApi.UtilizadorWeb);
            _splashModulo.FormClosed += (s, e) => _splashModulo = null;
            _splashModulo.Show(this);
        }

        private void MarcarOpcaoAtiva(string codigo)
        {
            _codigoOpcaoAtiva = codigo;
            foreach (var btn in _slotsOpcoes)
            {
                AtualizarCorBotaoOpcao(btn);
                btn.Invalidate();
            }
        }

        private void AtualizarEstadoSessao()
        {
            var u = _authApi?.UtilizadorWeb;
            if (u == null)
            {
                lblUtilizador.Text = "Visitante";
                lblEstadoSessao.Text = "Sem sessão web";
                return;
            }

            lblUtilizador.Text = u.NomeExibicao;
            lblEstadoSessao.Text = u.Perfil;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            if (ConfirmarSaida())
            {
                _saidaConfirmada = true;
                Close();
            }
        }

        /// <summary>
        /// O X do appbar mostra a mesma confirmação do botão «Sair».
        /// Só cancela o fecho se o utilizador recusar — nunca fecha as
        /// janelas de módulo abertas.
        /// </summary>
        private void MenuLateralForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing && !_saidaConfirmada && !ConfirmarSaida())
                e.Cancel = true;
        }

        /// <summary>Devolve true se o utilizador confirmou a saída (e já fez logout).</summary>
        private bool ConfirmarSaida()
        {
            var resultado = MessageBox.Show(
                "Deseja terminar a sessão do SIBINAC?",
                "SIBINAC — Terminar Sessão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
                return false;

            try
            {
                using (var wc = new System.Net.WebClient())
                    wc.UploadString("http://127.0.0.1:" + AuthApiService.PortaPadrao + "/api/auth/logout", "{}");
            }
            catch { }

            // Invalida as sessões web/API do utilizador — o portal no navegador
            // passa a exigir novo login (a aba não pode ser fechada por segurança).
            try
            {
                Services.DatabaseService.InvalidarSessoesUtilizador(_authApi?.UtilizadorWeb?.Username);
            }
            catch { }

            return true;
        }

        private void InvokeIfRequired(Action acao)
        {
            if (InvokeRequired) Invoke(acao); else acao();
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

    internal enum TipoIconeMenu
    {
        Categoria,
        Opcao,
        Sair
    }

    /// <summary>
    /// Botão do menu lateral com glifo Segoe MDL2 Assets configurável no Designer.
    /// </summary>
    internal class BotaoMenuLateral : Button
    {
        private const string FonteIcones = "Segoe MDL2 Assets";

        private string _icone;
        private bool _badgeAtivo;
        private bool _hover;
        private bool _pressed;

        public string Icone
        {
            get { return _icone; }
            set
            {
                if (_icone == value) return;
                _icone = value;
                Invalidate();
            }
        }

        public TipoIconeMenu TipoIcone { get; set; }

        public bool BadgeAtivo
        {
            get { return _badgeAtivo; }
            set
            {
                if (_badgeAtivo == value) return;
                _badgeAtivo = value;
                Invalidate();
            }
        }

        public BotaoMenuLateral()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hover = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hover = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_pressed)
            {
                _pressed = false;
                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;

            DesenharFundo(g);

            if (!string.IsNullOrWhiteSpace(Icone))
            {
                switch (TipoIcone)
                {
                    case TipoIconeMenu.Opcao:
                        DesenharIconeOpcao(g);
                        break;
                    case TipoIconeMenu.Sair:
                        using (var fonte = new Font(FonteIcones, 10F))
                        using (var brush = new SolidBrush(Enabled ? Color.White : Color.FromArgb(190, 205, 220)))
                        {
                            DesenharGlifo(g, Icone.Trim(), fonte, brush, new Rectangle(7, 0, 18, Height));
                        }
                        break;
                    default:
                        using (var fonte = new Font(FonteIcones, 11F))
                        using (var brush = new SolidBrush(Enabled ? ForeColor : SystemColors.GrayText))
                        {
                            DesenharGlifo(g, Icone.Trim(), fonte, brush, new Rectangle(5, 0, 20, Height));
                        }
                        break;
                }
            }

            DesenharLegenda(g);
        }

        private void DesenharFundo(Graphics g)
        {
            g.Clear(CorFundoExterior());

            Color corBase = BackColor == Color.Transparent
                ? Color.FromArgb(15, 35, 60)
                : BackColor;

            Color cor = Enabled ? corBase : Misturar(corBase, Color.Black, 0.30f);
            if (_hover)
                cor = Misturar(cor, Luminancia(cor) > 150 ? Color.Black : Color.White, 0.10f);
            if (_pressed)
                cor = Misturar(cor, Color.Black, 0.16f);

            int raio = TipoIcone == TipoIconeMenu.Opcao ? 8 : 6;
            using (var pathFundo = CriarCaminhoArredondado(new Rectangle(0, 0, Width, Height), raio))
            using (var brush = new SolidBrush(cor))
            {
                g.FillPath(brush, pathFundo);
            }

            var areaBorda = new Rectangle(1, 1, Math.Max(0, Width - 2), Math.Max(0, Height - 2));
            if (areaBorda.Width < 4 || areaBorda.Height < 4) return;

            using (var pathBorda = CriarCaminhoArredondado(areaBorda, Math.Max(2, raio - 1)))
            using (var pen = new Pen(CorBorda(), 1F))
            {
                g.DrawPath(pen, pathBorda);
            }
        }

        private Color CorFundoExterior()
        {
            if (Parent != null && Parent.BackColor != Color.Transparent)
                return Parent.BackColor;

            switch (TipoIcone)
            {
                case TipoIconeMenu.Categoria:
                    return Color.FromArgb(227, 245, 254);
                case TipoIconeMenu.Sair:
                    return Color.FromArgb(10, 24, 42);
                default:
                    return Color.FromArgb(15, 35, 60);
            }
        }

        private Color CorBorda()
        {
            if (!Enabled)
                return Color.FromArgb(86, 100, 122);

            switch (TipoIcone)
            {
                case TipoIconeMenu.Opcao:
                    return BadgeAtivo
                        ? Color.FromArgb(126, 186, 224)
                        : Color.FromArgb(58, 84, 116);
                case TipoIconeMenu.Categoria:
                    return Luminancia(BackColor) > 240
                        ? Color.FromArgb(96, 140, 190)
                        : Color.FromArgb(148, 163, 184);
                default:
                    return Color.FromArgb(148, 163, 184);
            }
        }

        private void DesenharLegenda(Graphics g)
        {
            string legenda = Text ?? string.Empty;
            if (string.IsNullOrWhiteSpace(legenda))
                return;

            Rectangle areaTexto;
            TextFormatFlags alinhamento;
            switch (TipoIcone)
            {
                case TipoIconeMenu.Opcao:
                    areaTexto = new Rectangle(6, 55, Math.Max(0, Width - 12), Math.Max(0, Height - 60));
                    alinhamento = TextFormatFlags.HorizontalCenter |
                                  TextFormatFlags.Top |
                                  TextFormatFlags.WordBreak |
                                  TextFormatFlags.EndEllipsis |
                                  TextFormatFlags.NoPadding;
                    break;
                default:
                    areaTexto = new Rectangle(30, 0, Math.Max(0, Width - 34), Height);
                    alinhamento = TextFormatFlags.HorizontalCenter |
                                  TextFormatFlags.VerticalCenter |
                                  TextFormatFlags.SingleLine |
                                  TextFormatFlags.EndEllipsis |
                                  TextFormatFlags.NoPadding;
                    break;
            }

            if (areaTexto.Width <= 0 || areaTexto.Height <= 0) return;

            Color corTexto = Enabled ? ForeColor : SystemColors.GrayText;
            TextRenderer.DrawText(g, legenda, Font, areaTexto, corTexto, alinhamento);
        }

        private void DesenharIconeOpcao(Graphics g)
        {
            const int tamanhoBadge = 44;
            int x = (Width - tamanhoBadge) / 2;
            var rectIcone = new Rectangle(x, 7, tamanhoBadge, tamanhoBadge);

            Color corBadge = !Enabled
                ? Color.FromArgb(58, 74, 94)
                : BadgeAtivo
                    ? Color.FromArgb(49, 119, 177)
                    : Color.FromArgb(25, 73, 111);
            Color corBorda = !Enabled
                ? Color.FromArgb(92, 108, 130)
                : BadgeAtivo
                    ? Color.FromArgb(139, 196, 232)
                    : Color.FromArgb(82, 116, 154);
            Color corGlifo = Enabled ? Color.White : Color.FromArgb(176, 190, 206);

            using (var pathBadge = CriarCaminhoArredondado(rectIcone, 11))
            using (var brushFundo = new SolidBrush(corBadge))
            using (var penBorda = new Pen(corBorda, 1.2F))
            {
                g.FillPath(brushFundo, pathBadge);
                g.DrawPath(penBorda, pathBadge);
            }

            using (var fonteGlifo = new Font(FonteIcones, 17F))
            using (var brushGlifo = new SolidBrush(corGlifo))
            {
                DesenharGlifo(g, Icone.Trim(), fonteGlifo, brushGlifo, rectIcone);
            }
        }

        private static void DesenharGlifo(Graphics graphics, string glifo, Font font, Brush brush, Rectangle area)
        {
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center,
                Trimming = StringTrimming.None,
                FormatFlags = StringFormatFlags.NoWrap
            })
            {
                graphics.DrawString(glifo, font, brush, area, sf);
            }
        }

        private static float Luminancia(Color cor)
        {
            return (0.299f * cor.R) + (0.587f * cor.G) + (0.114f * cor.B);
        }

        private static Color Misturar(Color corA, Color corB, float quantidade)
        {
            quantidade = Math.Max(0f, Math.Min(1f, quantidade));
            return Color.FromArgb(
                corA.A,
                (int)(corA.R + ((corB.R - corA.R) * quantidade)),
                (int)(corA.G + ((corB.G - corA.G) * quantidade)),
                (int)(corA.B + ((corB.B - corA.B) * quantidade)));
        }

        private static GraphicsPath CriarCaminhoArredondado(Rectangle bounds, int radius)
        {
            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (d < 2) d = 2;

            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}