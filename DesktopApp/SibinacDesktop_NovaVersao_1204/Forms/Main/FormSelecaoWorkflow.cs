using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Modules
{
    /// <summary>
    /// Seleção de WorkFlow do módulo Latente — Aquisição de Boletim.
    /// Layout responsivo com cartões de workflow e botão Registo.
    /// </summary>
    public partial class FormSelecaoWorkflow : Form
    {
        private readonly ModuloSistema _modulo;
        private readonly Usuario _utilizador;
        private string _workflowSelecionado = "Captura de Boletim";

        public FormSelecaoWorkflow()
        {
            InitializeComponent();
            SibinacDesktop.Services.ConfirmacaoFecho.Registar(this);
        }

        public FormSelecaoWorkflow(ModuloSistema modulo, Usuario utilizador) : this()
        {
            _modulo = modulo;
            _utilizador = utilizador;
        }

        private void FormSelecaoWorkflow_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            AtualizarTextos();
            SelecionarWorkflow(_workflowSelecionado);

            // Posição manual — os cartões são centrados por CentralizarConteudo.
            _btnCaptura.Anchor = AnchorStyles.None;
            _btnAcessoLegitimo.Anchor = AnchorStyles.None;
            _btnRegisto.Anchor = AnchorStyles.None;
            CentralizarConteudo();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (!DesignMode && IsHandleCreated)
                CentralizarConteudo();
        }

        /// <summary>
        /// Centraliza e dimensiona os cartões de workflow + botão Registo de
        /// forma responsiva dentro da área que resta do appbar — nunca excede
        /// o ecrã e encolhe em áreas pequenas.
        /// </summary>
        private void CentralizarConteudo()
        {
            if (pnlConteudo == null || _btnCaptura == null ||
                _btnAcessoLegitimo == null || _btnRegisto == null)
                return;

            int w = pnlConteudo.ClientSize.Width;
            int h = pnlConteudo.ClientSize.Height;
            int margem = 40;
            int separacao = 20;

            int alturaCartao = Math.Min(150, Math.Max(110, h / 3));
            int larguraCartao = Math.Min(360, Math.Max(220, (w - margem * 2 - separacao) / 2));
            int grupoW = larguraCartao * 2 + separacao;

            int x0 = Math.Max(margem, (w - grupoW) / 2);
            int registoH = _btnRegisto.Height;
            int yCartoes = Math.Max(24, (h - alturaCartao - registoH - 40) / 2);
            int yRegisto = yCartoes + alturaCartao + 24;

            _btnCaptura.SetBounds(x0, yCartoes, larguraCartao, alturaCartao);
            _btnAcessoLegitimo.SetBounds(x0 + larguraCartao + separacao, yCartoes, larguraCartao, alturaCartao);
            _btnRegisto.SetBounds(
                Math.Max(20, (w - _btnRegisto.Width) / 2),
                Math.Min(yRegisto, h - registoH - 10),
                _btnRegisto.Width,
                registoH);
        }

        private void AtualizarTextos()
        {
            string tituloModulo = _modulo?.Titulo ?? "Seleção de WorkFlow";
            Text = "SIBINAC — " + tituloModulo;

            string nome = _utilizador?.NomeExibicao ?? "—";
            string perfil = _utilizador?.Perfil ?? "—";
            lblSessaoTopo.Text = $"Sessão: {nome} • {perfil}";
        }

        private void SelecionarWorkflow(string workflow)
        {
            _workflowSelecionado = workflow;
            bool captura = string.Equals(workflow, "Captura de Boletim", StringComparison.OrdinalIgnoreCase);

            _btnCaptura.SetSelecionado(captura);
            _btnAcessoLegitimo.SetSelecionado(!captura);
        }

        private void BtnCaptura_Click(object sender, EventArgs e)
        {
            SelecionarWorkflow("Captura de Boletim");
        }

        private void BtnAcessoLegitimo_Click(object sender, EventArgs e)
        {
            SelecionarWorkflow("Acesso Legítimo");
        }

        private void BtnRegisto_Click(object sender, EventArgs e)
        {
            if (string.Equals(_workflowSelecionado, "Captura de Boletim", StringComparison.OrdinalIgnoreCase))
            {
                // Abre a captura na área restante do ecrã, ao lado da barra lateral,
                // da mesma forma que os restantes módulos (SplashScreenModulo).
                const int larguraBarraMenu = 170;
                var areaTrabalho = Screen.FromPoint(Point.Empty).WorkingArea;
                var areaModulo = new Rectangle(
                    areaTrabalho.Left + larguraBarraMenu,
                    areaTrabalho.Top,
                    Math.Max(400, areaTrabalho.Width - larguraBarraMenu),
                    areaTrabalho.Height);

                var captura = new FormCapturaBoletim(_utilizador);
                captura.ConfigurarArea(areaModulo);
                captura.Show();
                // Fecho intencional (transição de workflow) — sem confirmação.
                Services.ConfirmacaoFecho.IgnorarProximoFecho(this);
                Close();
            }
            else
            {
                MessageBox.Show(
                    "O workflow «Acesso Legítimo» será implementado em breve.",
                    "SIBINAC — WorkFlow",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }

    /// <summary>
    /// Cartão seleccionável usado na tela de workflow: ícone, título e descrição,
    /// com estados normal/hover/seleccionado pintados em GDI+.
    /// </summary>
    internal class CardButton : Button
    {
        private static readonly Color CorBordaNormal = Color.FromArgb(203, 213, 225);
        private static readonly Color CorBordaSelecionada = Color.FromArgb(0, 170, 220);
        private static readonly Color CorFundoNormal = Color.White;
        private static readonly Color CorFundoHover = Color.FromArgb(255, 255, 255);
        private static readonly Color CorFundoSelecionado = Color.FromArgb(223, 239, 249);
        private static readonly Color CorIcone = Color.FromArgb(29, 91, 140);
        private static readonly Color CorTextoTitulo = Color.FromArgb(71, 85, 105);
        private static readonly Color CorTextoDescricao = Color.FromArgb(100, 116, 139);

        private bool _selecionado;
        private bool _hover;

        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Icone { get; set; }
        public string Simbolo { get; set; }
        public string Codigo { get; set; }

        public CardButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
            Font = new Font("Segoe UI", 9F);
            TabStop = false;
        }

        public void SetSelecionado(bool selecionado)
        {
            _selecionado = selecionado;
            Invalidate();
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
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            int raio = 12;

            // Fundo do cartão
            Color fundo = _selecionado ? CorFundoSelecionado : (_hover ? CorFundoHover : CorFundoNormal);
            using (var path = RoundedRect(rect, raio))
            using (var brush = new SolidBrush(fundo))
            {
                g.FillPath(brush, path);
            }

            // Borda
            using (var path = RoundedRect(rect, raio))
            using (var pen = new Pen(_selecionado ? CorBordaSelecionada : CorBordaNormal,
                                     _selecionado ? 2.5F : 1.5F))
            {
                g.DrawPath(pen, path);
            }

            // Bloco do ícone
            int tamIcone = Math.Min(64, Height / 3);
            var rectIcone = new Rectangle(
                (Width - tamIcone) / 2, 26, tamIcone, tamIcone);

            using (var pathIcone = RoundedRect(rectIcone, 12))
            using (var brushIcone = new SolidBrush(CorIcone))
            {
                g.FillPath(brushIcone, pathIcone);
            }

            string simbolo = string.IsNullOrWhiteSpace(Simbolo) ? "◆" : Simbolo.Trim();
            using (var fonteIcone = new Font("Segoe MDL2 Assets", tamIcone * 0.42F))
            using (var brushIconeTexto = new SolidBrush(Color.White))
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            })
            {
                g.DrawString(simbolo, fonteIcone, brushIconeTexto, rectIcone, sf);
            }

            // Título
            float yTexto = rectIcone.Bottom + 16;
            using (var fonteTitulo = new Font("Segoe UI Semibold", 14F, FontStyle.Bold))
            using (var brushTitulo = new SolidBrush(CorTextoTitulo))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center })
            {
                g.DrawString(Titulo ?? "", fonteTitulo, brushTitulo,
                    new RectangleF(8, yTexto, Width - 16, 24), sf);
            }

            // Descrição
            using (var fonteDesc = new Font("Segoe UI", 9F))
            using (var brushDesc = new SolidBrush(CorTextoDescricao))
            using (var sf = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Near
            })
            {
                g.DrawString(Descricao ?? "", fonteDesc, brushDesc,
                    new RectangleF(16, yTexto + 28, Width - 32, Height - yTexto - 40), sf);
            }
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
