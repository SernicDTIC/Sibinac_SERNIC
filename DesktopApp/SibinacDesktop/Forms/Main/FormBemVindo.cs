using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Ecrã de boas-vindas ao SIBINAC exibido imediatamente após o login web
    /// ter êxito e o navegador ser minimizado. Respeita a AppBar lateral e
    /// adapta-se de forma responsiva à área útil do ecrã.
    /// </summary>
    public partial class FormBemVindo : Form
    {
        private readonly Usuario _utilizador;
        private readonly Image _logo;
        private bool _btnComecarHover;
        private bool _fecharPorModulo;
        private bool _encerrandoSistema;

        public FormBemVindo() : this(null)
        {
        }

        public FormBemVindo(Usuario utilizador)
        {
            _utilizador = utilizador;
            _logo = CarregarLogo();

            InitializeComponent();
            VincularEventosEVisuais();
            PreencherDadosDinamicos();

            if (!DesignMode)
            {
                ConfigurarArea(AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea));
            }
        }

        /// <summary>
        /// Posiciona e dimensiona o ecrã de boas-vindas na área útil ao lado da AppBar,
        /// seguindo o mesmo padrão dos restantes formulários do SIBINAC.
        /// </summary>
        public void ConfigurarArea(Rectangle area)
        {
            Region = null;
            StartPosition = FormStartPosition.Manual;
            Location = area.Location;
            Size = area.Size;
            MinimumSize = new Size(Math.Min(720, area.Width), Math.Min(480, area.Height));
            MaximumSize = area.Size;
            AjustarLayoutResponsivo();
        }

        /// <summary>
        /// Fecha o ecrã de boas-vindas automaticamente quando o utilizador abre um módulo
        /// (após o splash screen terminar e o formulário do módulo aparecer), sem encerrar o sistema.
        /// </summary>
        public void FecharPorModulo()
        {
            if (IsDisposed) return;
            _fecharPorModulo = true;
            ConfirmacaoFecho.IgnorarProximoFecho(this);
            Close();
        }

        /// <summary>
        /// Fecha todas as instâncias abertas de <see cref="FormBemVindo"/> sem encerrar o sistema.
        /// </summary>
        public static void FecharTodos()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i] is FormBemVindo bemVindo && !bemVindo.IsDisposed)
                {
                    bemVindo.FecharPorModulo();
                }
            }
        }

        /// <summary>
        /// Mostra o ecrã de boas-vindas (ou traz para a frente se já estiver aberto)
        /// respeitando a área útil ao lado da AppBar.
        /// </summary>
        public static FormBemVindo Exibir(Form owner, Usuario utilizador)
        {
            var area = AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
            foreach (Form f in Application.OpenForms)
            {
                if (f is FormBemVindo existente && !existente.IsDisposed)
                {
                    existente.ConfigurarArea(area);
                    existente.Show();
                    existente.BringToFront();
                    existente.Activate();
                    return existente;
                }
            }

            var bemVindo = new FormBemVindo(utilizador);
            bemVindo.ConfigurarArea(area);
            if (owner != null && !owner.IsDisposed)
            {
                bemVindo.Show(owner);
            }
            else
            {
                bemVindo.Show();
            }
            bemVindo.BringToFront();
            bemVindo.Activate();
            return bemVindo;
        }

        private void VincularEventosEVisuais()
        {
            _pnlTopo.Paint += (s, e) =>
            {
                using var p = new Pen(Paleta.CastanhoNoite, 1f);
                e.Graphics.DrawLine(p, 0, _pnlTopo.Height - 1, _pnlTopo.Width, _pnlTopo.Height - 1);
            };

            _pnlFaixa.Paint += (s, e) =>
            {
                int w = _pnlFaixa.Width;
                int w1 = (int)(w * 0.65f);
                int w2 = (int)(w * 0.25f);
                using var b1 = new SolidBrush(Paleta.Vermelho);
                using var b2 = new SolidBrush(Paleta.Dourado);
                using var b3 = new SolidBrush(Paleta.CianoLogo);
                e.Graphics.FillRectangle(b1, 0, 0, w1, 4);
                e.Graphics.FillRectangle(b2, w1, 0, w2, 4);
                e.Graphics.FillRectangle(b3, w1 + w2, 0, w - (w1 + w2), 4);
            };

            _pnlHero.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, _pnlHero.Width - 1, _pnlHero.Height - 1), 14);
                using var b = new SolidBrush(Paleta.Cartao);
                g.FillPath(b, path);
                using var p = new Pen(Paleta.Borda, 1.2f);
                g.DrawPath(p, path);

                using var brAccent = new LinearGradientBrush(
                    new Rectangle(0, 14, 6, Math.Max(10, _pnlHero.Height - 28)),
                    Paleta.Vermelho,
                    Paleta.Dourado,
                    LinearGradientMode.Vertical);
                g.FillRectangle(brAccent, 1, 18, 6, Math.Max(10, _pnlHero.Height - 36));
            };

            _picLogo.Image = _logo;
            _picLogo.Paint += (s, e) =>
            {
                if (_logo != null) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var b = new SolidBrush(Paleta.CastanhoPetroleo);
                g.FillEllipse(b, 4, 4, _picLogo.Width - 8, _picLogo.Height - 8);
                using var p = new Pen(Paleta.Dourado, 3f);
                g.DrawEllipse(p, 4, 4, _picLogo.Width - 8, _picLogo.Height - 8);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var f = new Font("Segoe UI", 26f, FontStyle.Bold);
                using var br = new SolidBrush(Color.White);
                g.DrawString("SB", f, br, _picLogo.ClientRectangle, sf);
            };

            _pnlUserBadge.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, _pnlUserBadge.Width - 1, _pnlUserBadge.Height - 1), 9);
                using var p = new Pen(Color.FromArgb(245, 198, 120), 1.2f);
                e.Graphics.DrawPath(p, path);
            };

            VincularPinturaPasso(_pnlPasso1, "1", Paleta.Vermelho);
            VincularPinturaPasso(_pnlPasso2, "2", Paleta.Dourado);
            VincularPinturaPasso(_pnlPasso3, "3", Paleta.Ciano);
            VincularPinturaPasso(_pnlPasso4, "4", Paleta.Sucesso);


            _btnComecar.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var cor = _btnComecarHover ? Paleta.VermelhoEscuro : Paleta.Vermelho;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, _btnComecar.Width - 1, _btnComecar.Height - 1), 10);
                using var b = new SolidBrush(cor);
                g.FillPath(b, path);
                TextRenderer.DrawText(g, _btnComecar.Text, _btnComecar.Font, _btnComecar.ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };
            _btnComecar.MouseEnter += (s, e) => { _btnComecarHover = true; _btnComecar.Invalidate(); };
            _btnComecar.MouseLeave += (s, e) => { _btnComecarHover = false; _btnComecar.Invalidate(); };
            _btnComecar.Click += (s, e) => AbrirSobreSistema();

            FormClosing += (s, e) =>
            {
                if (_fecharPorModulo || _encerrandoSistema) return;
                if (e.CloseReason != CloseReason.UserClosing) return;

                if (ConfirmacaoFecho.PerguntarSaidaSistema(this) == DialogResult.Yes)
                {
                    _encerrandoSistema = true;
                    Application.Exit();
                }
                else
                {
                    e.Cancel = true;
                }
            };

            _pnlCorpo.Resize += (s, e) => AjustarLayoutResponsivo();
            _pnlRodape.Resize += (s, e) => AjustarRodape();
            Resize += (s, e) =>
            {
                _pnlFaixa.Invalidate();
                AjustarRodape();
                AjustarLayoutResponsivo();
            };
        }

        private void AbrirSobreSistema()
        {
            using var info = new FormInfoSistema();
            info.ShowDialog(this);
        }

        private void AjustarRodape()
        {
            if (_pnlRodape == null || _lblRodapeDir == null || _lblRodapeEsq == null) return;
            int w = _pnlRodape.ClientSize.Width;
            _lblRodapeDir.Location = new Point(w - _lblRodapeDir.Width - 24, (_pnlRodape.Height - _lblRodapeDir.Height) / 2);
            _lblRodapeEsq.Location = new Point(24, (_pnlRodape.Height - _lblRodapeEsq.Height) / 2);
        }

        private void AjustarLayoutResponsivo()
        {
            if (_pnlCorpo == null || _pnlHero == null) return;

            int cw = _pnlCorpo.ClientSize.Width;
            int ch = _pnlCorpo.ClientSize.Height;
            if (cw <= 100 || ch <= 100) return;

            // Preenchimento amplo e equilibrado respeitando margens laterais confortáveis
            int margemLateral = Math.Max(20, Math.Min(40, cw / 28));
            int larguraBloco = Math.Min(1180, Math.Max(680, cw - margemLateral * 2));
            int left = Math.Max(14, (cw - larguraBloco) / 2);

            bool compacto = ch < 560;
            int heroH = compacto ? 190 : 228;
            int logoSize = compacto ? 140 : 172;
            int gapHeroTit = compacto ? 16 : 26;
            int gapGrid = 20;
            int cardH = compacto ? 104 : 126;
            int gapLinhas = compacto ? 12 : 16;
            int btnH = compacto ? 46 : 50;

            int alturaTotal = heroH + gapHeroTit + 54 + cardH + gapLinhas + cardH + 24 + btnH;
            int top = Math.Max(14, (ch - alturaTotal) / 2);

            // Cartão Hero
            _pnlHero.Location = new Point(left, top);
            _pnlHero.Size = new Size(larguraBloco, heroH);

            _picLogo.Size = new Size(logoSize, logoSize);
            _picLogo.Location = new Point(28, (heroH - logoSize) / 2);

            int txtX = _picLogo.Right + 28;
            int txtW = Math.Max(220, _pnlHero.Width - txtX - 28);

            _lblSaudacao.Font = new Font("Segoe UI Semibold", compacto ? 8.6f : 9.4f, FontStyle.Bold);
            _lblSaudacao.Location = new Point(txtX, compacto ? 18 : 26);

            _lblSistema.Font = new Font("Segoe UI", compacto ? 23f : 27f, FontStyle.Bold);
            _lblSistema.Location = new Point(txtX - 4, compacto ? 38 : 48);

            _lblNomeCompletoSistema.Font = new Font("Segoe UI", compacto ? 10.2f : 11.4f);
            _lblNomeCompletoSistema.Location = new Point(txtX, compacto ? 84 : 102);
            _lblNomeCompletoSistema.AutoSize = false;
            _lblNomeCompletoSistema.Size = new Size(txtW, 26);
            _lblNomeCompletoSistema.AutoEllipsis = true;

            int badgeH = compacto ? 42 : 46;
            _pnlUserBadge.Location = new Point(txtX, compacto ? 120 : 146);
            _pnlUserBadge.Size = new Size(txtW, badgeH);
            _lblPerfilBadge.Font = new Font("Segoe UI Semibold", compacto ? 8.8f : 9.5f, FontStyle.Bold);
            _lblPerfilBadge.Location = new Point(_pnlUserBadge.Width - _lblPerfilBadge.PreferredWidth - 14, (badgeH - _lblPerfilBadge.PreferredHeight) / 2);
            _lblUsuario.Font = new Font("Segoe UI Semibold", compacto ? 10.8f : 11.6f, FontStyle.Bold);
            _lblUsuario.Location = new Point(14, (badgeH - _lblUsuario.PreferredHeight) / 2);

            // Cabeçalho das instruções
            int yTit = _pnlHero.Bottom + gapHeroTit;
            _lblInstrucoesTit.Font = new Font("Segoe UI Semibold", compacto ? 12f : 13.2f, FontStyle.Bold);
            _lblInstrucoesTit.Location = new Point(left + 2, yTit);
            _lblInstrucoesSub.Font = new Font("Segoe UI", compacto ? 9.2f : 9.8f);
            _lblInstrucoesSub.Location = new Point(left + 2, yTit + 26);

            // Grelha 2x2 de passos
            int yGrid = yTit + 54;
            int cardW = (larguraBloco - gapGrid) / 2;

            PosicionarPasso(_pnlPasso1, _lblPasso1Tit, _lblPasso1Desc, left, yGrid, cardW, cardH, compacto);
            PosicionarPasso(_pnlPasso2, _lblPasso2Tit, _lblPasso2Desc, left + cardW + gapGrid, yGrid, cardW, cardH, compacto);
            PosicionarPasso(_pnlPasso3, _lblPasso3Tit, _lblPasso3Desc, left, yGrid + cardH + gapLinhas, cardW, cardH, compacto);
            PosicionarPasso(_pnlPasso4, _lblPasso4Tit, _lblPasso4Desc, left + cardW + gapGrid, yGrid + cardH + gapLinhas, cardW, cardH, compacto);

            // Rodapé interno: Dica + Botão Sobre o Sistema
            int yRodape = yGrid + (cardH * 2) + gapLinhas + 22;
            _btnComecar.Font = new Font("Segoe UI Semibold", compacto ? 10.2f : 11f, FontStyle.Bold);
            _btnComecar.Size = new Size(250, btnH);
            _btnComecar.Location = new Point(left + larguraBloco - _btnComecar.Width, yRodape);

            int maxDicaW = Math.Max(220, _btnComecar.Left - left - 20);
            _lblDica.Font = new Font("Segoe UI", compacto ? 8.8f : 9.4f, FontStyle.Italic);
            _lblDica.AutoSize = false;
            _lblDica.Size = new Size(maxDicaW, 38);
            _lblDica.Location = new Point(left + 2, yRodape + (btnH - 38) / 2);
            _lblDica.TextAlign = ContentAlignment.MiddleLeft;

            _pnlHero.Invalidate();
            _pnlUserBadge.Invalidate();
            _pnlPasso1.Invalidate();
            _pnlPasso2.Invalidate();
            _pnlPasso3.Invalidate();
            _pnlPasso4.Invalidate();
            _btnComecar.Invalidate();
        }

        private static void PosicionarPasso(Panel card, Label lblTit, Label lblDesc, int x, int y, int w, int h, bool compacto)
        {
            card.Location = new Point(x, y);
            card.Size = new Size(w, h);
            lblTit.Font = new Font("Segoe UI Semibold", compacto ? 10.2f : 11f, FontStyle.Bold);
            lblTit.Location = new Point(64, compacto ? 16 : 20);
            lblTit.Size = new Size(Math.Max(140, w - 82), 24);
            lblDesc.Font = new Font("Segoe UI", compacto ? 8.9f : 9.6f);
            lblDesc.Location = new Point(64, compacto ? 42 : 48);
            lblDesc.Size = new Size(Math.Max(140, w - 82), Math.Max(42, h - (compacto ? 52 : 60)));
        }

        private static void VincularPinturaPasso(Panel card, string numero, Color corAcento)
        {
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12);
                using var b = new SolidBrush(Paleta.Cartao);
                g.FillPath(b, path);
                using var p = new Pen(Paleta.Borda, 1.1f);
                g.DrawPath(p, path);

                var rNum = new Rectangle(16, 20, 36, 36);
                using var bNum = new SolidBrush(corAcento);
                g.FillEllipse(bNum, rNum);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var fNum = new Font("Segoe UI", 12f, FontStyle.Bold);
                using var bTxt = new SolidBrush(Color.White);
                g.DrawString(numero, fNum, bTxt, rNum, sf);
            };
        }

        private void PreencherDadosDinamicos()
        {
            string saudacao = ObterSaudacao();
            string nomeUsuario = _utilizador?.NomeExibicao ?? "Utilizador";
            string perfil = string.IsNullOrWhiteSpace(_utilizador?.Perfil) ? "Operador" : _utilizador.Perfil;
            string userLogin = string.IsNullOrWhiteSpace(_utilizador?.Username) ? "sessão ativa" : _utilizador.Username;
            string versao = ObterVersaoSistema();
            string ano = DateTime.Now.Year.ToString();

            _lblSaudacao.Text = $"{saudacao.ToUpperInvariant()}  •  LOGIN WEB CONFIRMADO";
            _lblUsuario.Text = $"👤  {nomeUsuario}";
            _lblPerfilBadge.Text = perfil;

            _lblRodapeEsq.Text = $"© {ano} SIBINAC — SERNIC  •  Todos os direitos reservados  •  Ambiente Desktop Seguro";
            _lblRodapeDir.Text = $"Versão {versao}  |  Utilizador: {userLogin}  |  {DateTime.Now:dd/MM/yyyy}";
            AjustarRodape();
        }

        private static string ObterSaudacao()
        {
            int hora = DateTime.Now.Hour;
            if (hora < 12) return "Bom dia";
            if (hora < 18) return "Boa tarde";
            return "Boa noite";
        }

        private static string ObterVersaoSistema()
        {
            try
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                if (v != null)
                    return $"{v.Major}.{v.Minor}.{v.Build}";
            }
            catch { }
            return "1.0.0";
        }

        private static Image CarregarLogo()
        {
            try
            {
                string[] candidatos =
                {
                    Path.Combine(Application.StartupPath, "Resources", "Sibinac logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "Sibinac logo.png"),
                    Path.Combine(Application.StartupPath, "Sibinac logo.png")
                };

                foreach (var caminho in candidatos)
                {
                    if (File.Exists(caminho))
                    {
                        using var fs = new FileStream(caminho, FileMode.Open, FileAccess.Read, FileShare.Read);
                        using var img = Image.FromStream(fs);
                        return new Bitmap(img);
                    }
                }
            }
            catch { }
            return null;
        }

        private static GraphicsPath CriarRetanguloArredondado(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(2, radius * 2);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
