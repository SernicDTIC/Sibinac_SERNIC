using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Segunda autenticação local obrigatória antes de abrir um módulo.
    /// Confirma as credenciais do utilizador já autenticado no portal web.
    /// </summary>
    public partial class DesktopAutForm : Form
    {
        private readonly ModuloSistema _modulo;
        private readonly Usuario _utilizadorWeb;

        private bool _senhaVisivel = false;
        private bool _passwordFocado = false;
        private bool _autenticarHover = false;
        private bool _cancelarHover = false;

        // Paleta institucional (inspirada no cabeçalho azul-marinho e superfície clara MBIS)
        private static readonly Color CorAzulInstitucional = Color.FromArgb(0, 170, 220);
        private static readonly Color CorAzulHover = Color.FromArgb(3, 105, 161);
        private static readonly Color CorAzulDestaque = Color.FromArgb(29, 91, 140);
        private static readonly Color CorFundoClaro = Color.FromArgb(247, 250, 252);
        private static readonly Color CorLinhasFundo = Color.FromArgb(203, 213, 225);
        private static readonly Color CorBordaSuave = Color.FromArgb(203, 213, 225);
        private static readonly Color CorBordaFoco = Color.FromArgb(0, 170, 220);
        private static readonly Color CorBotaoSecundario = Color.FromArgb(233, 238, 244);
        private static readonly Color CorBotaoSecundarioHover = Color.FromArgb(226, 232, 240);

        public DesktopAutForm(ModuloSistema modulo, Usuario utilizadorWeb)
        {
            _modulo = modulo;
            _utilizadorWeb = utilizadorWeb;
            InitializeComponent();
            ConfigurarEstiloVisual();
        }

        /// <summary>Posiciona o login para preencher a área restante do ecrã.</summary>
        public void ConfigurarArea(Rectangle area)
        {
            StartPosition = FormStartPosition.Manual;
            Location = area.Location;
            Size = area.Size;
            AplicarArredondamentos();
        }

        private void ConfigurarEstiloVisual()
        {
            // Ativa DoubleBuffered nos painéis customizados para evitar cintilação
            HabilitarDoubleBuffer(tblCentro);
            HabilitarDoubleBuffer(pnlCartao);
            HabilitarDoubleBuffer(pnlFaixaModulo);
            HabilitarDoubleBuffer(pnlSessaoInfo);
            HabilitarDoubleBuffer(pnlCampoPassword);
            HabilitarDoubleBuffer(pnlTopoBanner);

            // Eventos de pintura e interação
            tblCentro.Paint += TblCentro_Paint;
            pnlCartao.Paint += PnlCartao_Paint;
            pnlFaixaModulo.Paint += PnlFaixaModulo_Paint;
            pnlSessaoInfo.Paint += PnlSessaoInfo_Paint;
            pnlCampoPassword.Paint += PnlCampoPassword_Paint;
            pnlTopoBanner.Paint += PnlTopoBanner_Paint;

            txtPassword.Enter += (s, e) => { _passwordFocado = true; pnlCampoPassword.Invalidate(); };
            txtPassword.Leave += (s, e) => { _passwordFocado = false; pnlCampoPassword.Invalidate(); };

            btnAlternarSenha.Click += BtnAlternarSenha_Click;
            btnAlternarSenha.Paint += BtnAlternarSenha_Paint;

            btnAutenticar.MouseEnter += (s, e) => { _autenticarHover = true; btnAutenticar.Invalidate(); };
            btnAutenticar.MouseLeave += (s, e) => { _autenticarHover = false; btnAutenticar.Invalidate(); };
            btnAutenticar.Paint += BtnAutenticar_Paint;

            btnCancelar.MouseEnter += (s, e) => { _cancelarHover = true; btnCancelar.Invalidate(); };
            btnCancelar.MouseLeave += (s, e) => { _cancelarHover = false; btnCancelar.Invalidate(); };
            btnCancelar.Paint += BtnCancelar_Paint;

            Resize += (s, e) => AplicarArredondamentos();
            AplicarArredondamentos();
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

        private void AplicarArredondamentos()
        {
            if (pnlCartao == null || pnlCartao.Width <= 0 || pnlCartao.Height <= 0) return;

            DefinirRegiaoArredondada(pnlCartao, 14);
            DefinirRegiaoArredondada(pnlFaixaModulo, 10);
            DefinirRegiaoArredondada(pnlSessaoInfo, 10);
            DefinirRegiaoArredondada(pnlCampoPassword, 8);
            DefinirRegiaoArredondada(btnAutenticar, 10);
            DefinirRegiaoArredondada(btnCancelar, 10);
            DefinirRegiaoArredondada(btnAlternarSenha, 6);

            pnlCartao.Invalidate();
            pnlFaixaModulo.Invalidate();
            pnlSessaoInfo.Invalidate();
            pnlCampoPassword.Invalidate();
            btnAutenticar.Invalidate();
            btnCancelar.Invalidate();
            btnAlternarSenha.Invalidate();
        }

        private static void DefinirRegiaoArredondada(Control ctrl, int raio)
        {
            if (ctrl == null || ctrl.Width <= 2 || ctrl.Height <= 2) return;
            using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, ctrl.Width, ctrl.Height), raio))
            {
                ctrl.Region = new Region(path);
            }
        }

        private static GraphicsPath CriarPathArredondado(Rectangle rect, int raio)
        {
            GraphicsPath path = new GraphicsPath();
            int d = raio * 2;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            if (d < 2) d = 2;

            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void DesktopAutForm_Load(object sender, EventArgs e)
        {
            lblModulo.Text = _modulo?.Titulo ?? "Módulo";
            lblDescricao.Text = _modulo?.Descricao ?? "Confirmação de identidade para acesso local.";
            lblUtilizador.Text = _utilizadorWeb?.NomeExibicao ?? "—";
            lblTopoModo.Text = string.IsNullOrWhiteSpace(_modulo?.Codigo)
                ? "VERIFICAÇÃO LOCAL DE SESSÃO"
                : $"MÓDULO: {_modulo.Codigo.ToUpperInvariant()}";

            txtPassword.Clear();
            _senhaVisivel = false;
            txtPassword.PasswordChar = '●';
            AplicarArredondamentos();
            txtPassword.Focus();
        }

        private void BtnAlternarSenha_Click(object sender, EventArgs e)
        {
            _senhaVisivel = !_senhaVisivel;
            txtPassword.PasswordChar = _senhaVisivel ? '\0' : '●';
            btnAlternarSenha.Invalidate();
            txtPassword.Focus();
            txtPassword.SelectionStart = txtPassword.Text.Length;
        }

        private void btnAutenticar_Click(object sender, EventArgs e)
        {
            lblErro.Text = "";

            var username = _utilizadorWeb?.Username ?? txtUsername.Text.Trim();
            var password = txtPassword.Text;

            if (string.IsNullOrEmpty(password))
            {
                lblErro.Text = "Introduza a palavra-passe de confirmação.";
                txtPassword.Focus();
                return;
            }

            btnAutenticar.Enabled = false;
            btnCancelar.Enabled = false;
            lblErro.ForeColor = CorAzulDestaque;
            lblErro.Text = "A validar credenciais locais...";
            Application.DoEvents();

            try
            {
                if (DatabaseService.ValidarSegundaAutenticacao(username, password))
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblErro.ForeColor = Color.FromArgb(0, 170, 220);
                    lblErro.Text = "Palavra-passe incorrecta. Acesso negado.";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                lblErro.ForeColor = Color.FromArgb(0, 170, 220);
                lblErro.Text = "Erro na validação: " + ex.Message;
            }
            finally
            {
                btnAutenticar.Enabled = true;
                btnCancelar.Enabled = true;
                btnAutenticar.Invalidate();
                btnCancelar.Invalidate();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        #region Pintura Customizada (Fundo, Cartão, Ícones e Botões Arredondados)

        private void TblCentro_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(CorFundoClaro);

            // Padrão geométrico subtil inspirado na grelha diagonal do ecrã MBIS
            using (Pen penSuave = new Pen(CorLinhasFundo, 1f))
            {
                int passo = 42;
                for (int x = -heightOffset(tblCentro.Height); x < tblCentro.Width + tblCentro.Height; x += passo)
                {
                    g.DrawLine(penSuave, x, 0, x - tblCentro.Height, tblCentro.Height);
                }

                // Linhas de destaque discretas no canto superior esquerdo
                using (Pen penDestaque = new Pen(Color.FromArgb(196, 210, 226), 1.5f))
                {
                    g.DrawLine(penDestaque, 0, 120, 220, 0);
                    g.DrawLine(penDestaque, 0, 185, 340, 0);
                }
            }
        }

        private static int heightOffset(int h) => Math.Max(0, h);

        private void PnlTopoBanner_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Faixa inferior de acento azul claro no topo
            using (SolidBrush accentBrush = new SolidBrush(Color.FromArgb(0, 200, 230)))
            {
                g.FillRectangle(accentBrush, 0, pnlTopoBanner.Height - 3, pnlTopoBanner.Width, 3);
            }
        }

        private void PnlCartao_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pnlCartao.Width - 1, pnlCartao.Height - 1);
            using (GraphicsPath path = CriarPathArredondado(rect, 14))
            {
                using (SolidBrush bgBrush = new SolidBrush(Color.White))
                {
                    g.FillPath(bgBrush, path);
                }
                using (Pen borderPen = new Pen(CorBordaSuave, 1.5f))
                {
                    g.DrawPath(borderPen, path);
                }
            }

            // Emblema circular com ícone de cadeado ao lado do título "Autenticação"
            Rectangle badgeRect = new Rectangle(24, 24, 34, 34);
            using (SolidBrush badgeBg = new SolidBrush(Color.FromArgb(234, 243, 252)))
            using (Pen badgeBorder = new Pen(Color.FromArgb(205, 225, 242), 1f))
            {
                g.FillEllipse(badgeBg, badgeRect);
                g.DrawEllipse(badgeBorder, badgeRect);
            }
            DesenharIconeCadeado(g, new Rectangle(33, 31, 16, 20), CorAzulDestaque);

            // Linha divisória suave antes do rodapé de auditoria
            using (Pen sepPen = new Pen(Color.FromArgb(231, 237, 245), 1f))
            {
                g.DrawLine(sepPen, 32, 384, pnlCartao.Width - 32, 384);
            }
        }

        private void PnlFaixaModulo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pnlFaixaModulo.Width - 1, pnlFaixaModulo.Height - 1);
            using (GraphicsPath path = CriarPathArredondado(rect, 10))
            using (Pen borderPen = new Pen(Color.FromArgb(216, 232, 244), 1f))
            {
                g.DrawPath(borderPen, path);
            }

            // Barra lateral esquerda azul institucional
            using (SolidBrush barBrush = new SolidBrush(CorAzulInstitucional))
            {
                g.FillRectangle(barBrush, 0, 0, 4, pnlFaixaModulo.Height);
            }
        }

        private void PnlSessaoInfo_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pnlSessaoInfo.Width - 1, pnlSessaoInfo.Height - 1);
            using (GraphicsPath path = CriarPathArredondado(rect, 10))
            using (Pen borderPen = new Pen(Color.FromArgb(226, 232, 240), 1f))
            {
                g.DrawPath(borderPen, path);
            }

            // Ícone de utilizador à esquerda
            DesenharIconeUtilizador(g, new Rectangle(12, 13, 18, 18), CorAzulDestaque);
        }

        private void PnlCampoPassword_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, pnlCampoPassword.Width - 1, pnlCampoPassword.Height - 1);
            using (GraphicsPath path = CriarPathArredondado(rect, 8))
            {
                using (SolidBrush bgBrush = new SolidBrush(Color.White))
                {
                    g.FillPath(bgBrush, path);
                }

                Color corBorda = _passwordFocado ? CorBordaFoco : CorBordaSuave;
                float espessura = _passwordFocado ? 1.8f : 1.2f;
                using (Pen borderPen = new Pen(corBorda, espessura))
                {
                    g.DrawPath(borderPen, path);
                }
            }
        }

        private void BtnAlternarSenha_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color corIcone = _senhaVisivel ? CorAzulInstitucional : Color.FromArgb(100, 116, 139);
            Rectangle area = new Rectangle(6, 7, 20, 16);

            using (Pen pen = new Pen(corIcone, 1.6f))
            {
                // Contorno do olho
                g.DrawArc(pen, area.X, area.Y + 2, area.Width, area.Height - 4, 200, 140);
                g.DrawArc(pen, area.X, area.Y + 2, area.Width, area.Height - 4, 20, 140);

                // Pupila
                g.DrawEllipse(pen, area.X + 7, area.Y + 5, 6, 6);

                // Corte diagonal quando a palavra-passe está oculta
                if (!_senhaVisivel)
                {
                    g.DrawLine(pen, area.X + 2, area.Bottom - 2, area.Right - 2, area.Y + 2);
                }
            }
        }

        private void BtnAutenticar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color corFundo = !btnAutenticar.Enabled
                ? Color.FromArgb(150, 160, 180)
                : (_autenticarHover ? CorAzulHover : CorAzulInstitucional);

            Rectangle rect = new Rectangle(0, 0, btnAutenticar.Width, btnAutenticar.Height);
            using (GraphicsPath path = CriarPathArredondado(rect, 10))
            using (SolidBrush brush = new SolidBrush(corFundo))
            {
                g.FillPath(brush, path);
            }

            // Ícone de verificação/chave à esquerda do texto
            DesenharIconeChave(g, new Rectangle(14, 13, 16, 16), Color.White);

            // Texto centrado com deslocamento para o ícone
            Rectangle textRect = new Rectangle(32, 0, btnAutenticar.Width - 38, btnAutenticar.Height);
            TextRenderer.DrawText(
                g,
                btnAutenticar.Text,
                btnAutenticar.Font,
                textRect,
                btnAutenticar.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private void BtnCancelar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color corFundo = !btnCancelar.Enabled
                ? Color.FromArgb(255, 255, 255)
                : (_cancelarHover ? CorBotaoSecundarioHover : CorBotaoSecundario);

            Rectangle rect = new Rectangle(0, 0, btnCancelar.Width - 1, btnCancelar.Height - 1);
            using (GraphicsPath path = CriarPathArredondado(rect, 10))
            using (SolidBrush brush = new SolidBrush(corFundo))
            using (Pen borderPen = new Pen(CorBordaSuave, 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(borderPen, path);
            }

            // Ícone "X" discreto
            using (Pen xPen = new Pen(btnCancelar.ForeColor, 1.8f))
            {
                int cx = 18;
                int cy = btnCancelar.Height / 2;
                g.DrawLine(xPen, cx - 4, cy - 4, cx + 4, cy + 4);
                g.DrawLine(xPen, cx + 4, cy - 4, cx - 4, cy + 4);
            }

            Rectangle textRect = new Rectangle(28, 0, btnCancelar.Width - 34, btnCancelar.Height);
            TextRenderer.DrawText(
                g,
                btnCancelar.Text,
                btnCancelar.Font,
                textRect,
                btnCancelar.ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }

        private static void DesenharIconeCadeado(Graphics g, Rectangle r, Color cor)
        {
            using (Pen pen = new Pen(cor, 1.8f))
            using (SolidBrush brush = new SolidBrush(cor))
            {
                int arcoW = r.Width - 6;
                int arcoH = 8;
                int arcoX = r.X + 3;
                int arcoY = r.Y + 1;

                g.DrawArc(pen, arcoX, arcoY, arcoW, arcoH, 180, 180);

                Rectangle corpo = new Rectangle(r.X + 2, r.Y + 7, r.Width - 4, r.Height - 8);
                g.FillRectangle(brush, corpo);
            }
        }

        private static void DesenharIconeUtilizador(Graphics g, Rectangle r, Color cor)
        {
            using (SolidBrush brush = new SolidBrush(cor))
            {
                // Cabeça
                int cabDiam = 6;
                g.FillEllipse(brush, r.X + (r.Width - cabDiam) / 2, r.Y + 2, cabDiam, cabDiam);

                // Ombros / busto
                g.FillPie(brush, r.X + 3, r.Y + 9, r.Width - 6, r.Height - 2, 180, 180);
            }
        }

        private static void DesenharIconeChave(Graphics g, Rectangle r, Color cor)
        {
            using (Pen pen = new Pen(cor, 1.8f))
            {
                int cabR = 6;
                g.DrawEllipse(pen, r.X + 1, r.Y + 5, cabR, cabR);
                g.DrawLine(pen, r.X + 7, r.Y + 8, r.Right - 1, r.Y + 8);
                g.DrawLine(pen, r.Right - 4, r.Y + 8, r.Right - 4, r.Y + 12);
                g.DrawLine(pen, r.Right - 1, r.Y + 8, r.Right - 1, r.Y + 11);
            }
        }

        #endregion
    }
}