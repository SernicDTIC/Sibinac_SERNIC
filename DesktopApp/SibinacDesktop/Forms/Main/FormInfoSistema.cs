using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Popup institucional «Sobre o Sistema» com resumo do SIBINAC e fotos
    /// circulares da equipa de desenvolvimento.
    /// </summary>
    public partial class FormInfoSistema : Form
    {
        private readonly Image _logo;
        private readonly Image _imgDev1;
        private readonly Image _imgDev2;
        private readonly Image _imgDev3;

        public FormInfoSistema()
        {
            _logo = CarregarImagem("Sibinac logo.png");
            _imgDev1 = CarregarFotoDev("dev_lisboa", "lisboa");
            _imgDev2 = CarregarFotoDev("dev_vicente", "vicente");
            _imgDev3 = CarregarFotoDev("dev_soares", "soares");

            InitializeComponent();
            VincularEventosEVisuais();
            PreencherInformacoes();

            using (var path = CriarRetanguloArredondado(new Rectangle(0, 0, Width, Height), 14))
                Region = new Region(path);
        }

        private void VincularEventosEVisuais()
        {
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

            _pnlResumo.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, _pnlResumo.Width - 1, _pnlResumo.Height - 1), 12);
                using var b = new SolidBrush(Paleta.Cartao);
                g.FillPath(b, path);
                using var p = new Pen(Paleta.Borda, 1.2f);
                g.DrawPath(p, path);

                using var brAccent = new LinearGradientBrush(
                    new Rectangle(0, 14, 5, _pnlResumo.Height - 28),
                    Paleta.Vermelho,
                    Paleta.Dourado,
                    LinearGradientMode.Vertical);
                g.FillRectangle(brAccent, 1, 16, 5, _pnlResumo.Height - 32);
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
                using var f = new Font("Segoe UI", 22f, FontStyle.Bold);
                using var br = new SolidBrush(Color.White);
                g.DrawString("SB", f, br, _picLogo.ClientRectangle, sf);
            };

            ConfigurarCartaoDev(_pnlDev1, _picDev1, _imgDev1, "LC", Paleta.Vermelho, Paleta.Dourado);
            ConfigurarCartaoDev(_pnlDev2, _picDev2, _imgDev2, "VC", Paleta.Dourado, Paleta.Vermelho);
            ConfigurarCartaoDev(_pnlDev3, _picDev3, _imgDev3, "SS", Paleta.CianoLogo, Paleta.CastanhoPetroleo);

            _btnOk.Click += (s, e) => Close();
            _btnOk.MouseEnter += (s, e) => _btnOk.BackColor = Paleta.VermelhoEscuro;
            _btnOk.MouseLeave += (s, e) => _btnOk.BackColor = Paleta.Vermelho;

            AcceptButton = _btnOk;
            CancelButton = _btnOk;

            Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var p = new Pen(Paleta.BordaForte, 1.5f);
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, Width - 1, Height - 1), 14);
                e.Graphics.DrawPath(p, path);
            };

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape || e.KeyCode == Keys.Enter)
                    Close();
            };
        }

        private static void ConfigurarCartaoDev(Panel card, PictureBox pic, Image foto, string iniciais, Color corA, Color corB)
        {
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CriarRetanguloArredondado(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 12);
                using var b = new SolidBrush(Paleta.Cartao);
                g.FillPath(b, path);
                using var p = new Pen(Paleta.Borda, 1.2f);
                g.DrawPath(p, path);

                // Barra de destaque no topo do cartão
                g.SetClip(path);
                using var gradTop = new LinearGradientBrush(
                    new Rectangle(0, 0, card.Width, 5),
                    corA,
                    corB,
                    LinearGradientMode.Horizontal);
                g.FillRectangle(gradTop, 0, 0, card.Width, 5);
                g.ResetClip();
            };

            pic.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                int size = Math.Min(pic.Width, pic.Height) - 8;
                int x = (pic.Width - size) / 2;
                int y = (pic.Height - size) / 2;

                // Sombra suave circular
                using (var bShadow = new SolidBrush(Color.FromArgb(26, 40, 25, 18)))
                    g.FillEllipse(bShadow, x - 2, y + 3, size + 4, size + 4);

                // Anel externo gradiente com cores SERNIC
                var rectOuter = new Rectangle(x, y, size, size);
                using (var grad = new LinearGradientBrush(rectOuter, corA, corB, LinearGradientMode.ForwardDiagonal))
                using (var pOuter = new Pen(grad, 4.5f))
                {
                    g.DrawEllipse(pOuter, x + 2, y + 2, size - 4, size - 4);
                }

                // Espaçador branco interno
                int pad = 7;
                var rectInner = new Rectangle(x + pad, y + pad, size - pad * 2, size - pad * 2);
                using (var bSpacer = new SolidBrush(Color.White))
                    g.FillEllipse(bSpacer, x + 5, y + 5, size - 10, size - 10);

                // Recorte circular para foto ou avatar monograma
                using (var clipPath = new GraphicsPath())
                {
                    clipPath.AddEllipse(rectInner);
                    g.SetClip(clipPath);

                    if (foto != null)
                    {
                        DesenharImagemCover(g, foto, rectInner);
                    }
                    else
                    {
                        using var gradAvatar = new LinearGradientBrush(rectInner, Paleta.CastanhoPetroleo, corA, LinearGradientMode.ForwardDiagonal);
                        g.FillRectangle(gradAvatar, rectInner);

                        using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        using var fInit = new Font("Segoe UI", 24f, FontStyle.Bold);
                        using var bWhite = new SolidBrush(Color.White);
                        g.DrawString(iniciais, fInit, bWhite, rectInner, sf);
                    }

                    g.ResetClip();
                }

                // Filete fino de acabamento
                using var pInner = new Pen(Color.FromArgb(140, 255, 255, 255), 1.2f);
                g.DrawEllipse(pInner, rectInner);
            };
        }

        private static void DesenharImagemCover(Graphics g, Image img, Rectangle dest)
        {
            float scale = Math.Max((float)dest.Width / img.Width, (float)dest.Height / img.Height);
            float w = img.Width * scale;
            float h = img.Height * scale;
            float x = dest.X + (dest.Width - w) / 2f;
            float y = dest.Y + (dest.Height - h) / 2f;
            g.DrawImage(img, x, y, w, h);
        }

        private void PreencherInformacoes()
        {
            string versao = "1.0.0";
            try
            {
                var v = Assembly.GetExecutingAssembly().GetName().Version;
                if (v != null) versao = $"{v.Major}.{v.Minor}.{v.Build}";
            }
            catch { }

            _lblVersaoBadge.Text = $"Versão {versao}";
            _lblVersaoBadge.Location = new Point(_pnlResumo.Width - _lblVersaoBadge.PreferredWidth - 24, 24);
            _lblRodapeCopy.Text = $"© {DateTime.Now.Year} SIBINAC — SERNIC  •  República de Moçambique  •  Todos os direitos reservados";
        }

        private static Image CarregarFotoDev(params string[] nomesBase)
        {
            string[] extensoes = { ".jpg", ".jpeg", ".png", ".webp", ".bmp" };
            foreach (var baseNome in nomesBase)
            {
                foreach (var ext in extensoes)
                {
                    var img = CarregarImagem(baseNome + ext);
                    if (img != null) return img;
                }
            }
            return null;
        }

        private static Image CarregarImagem(string fileName)
        {
            try
            {
                string[] candidatos =
                {
                    Path.Combine(Application.StartupPath, "Resources", fileName),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName),
                    Path.Combine(Application.StartupPath, fileName)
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
