using System;
using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormEditorImagemBiometrica : Form
    {
        private readonly bool _ehFacial;
        private Bitmap _original;
        private Bitmap _baseAtual;
        private Bitmap _visual;
        private bool _selecionando;
        private Point _inicioSel;
        private Rectangle _rectSel = Rectangle.Empty;

        public byte[] ImagemEditadaBytes { get; private set; }
        public int QualidadeFinal { get; private set; }

        public FormEditorImagemBiometrica()
        {
            InitializeComponent();
        }

        public FormEditorImagemBiometrica(byte[] imagemBytes, bool ehFacial, string titulo = null)
        {
            _ehFacial = ehFacial;
            InitializeComponent();
            if (!string.IsNullOrWhiteSpace(titulo))
                lblTitulo.Text = "Editor — " + titulo;

            _original = ImagemProcessamentoService.DeBytes(imagemBytes) ?? new Bitmap(400, 300);
            _baseAtual = new Bitmap(_original);
            AtualizarPreview();
        }

        private void Slider_Scroll(object sender, EventArgs e)
        {
            lblBrilho.Text = "Brilho: " + tbBrilho.Value;
            lblContraste.Text = "Contraste: " + tbContraste.Value;
            lblSaturacao.Text = "Saturação: " + tbSaturacao.Value;
            AtualizarPreview();
        }

        private void AtualizarPreview()
        {
            _visual?.Dispose();
            _visual = ImagemProcessamentoService.AjustarBrilhoContrasteSaturacao(
                _baseAtual, tbBrilho.Value, tbContraste.Value, tbSaturacao.Value);
            picImagem.Image = _visual;
            QualidadeFinal = ImagemProcessamentoService.AvaliarQualidade(_visual, _ehFacial);
            lblQualidade.Text = $"Qualidade: {QualidadeFinal}%";
        }

        private void ConfirmarBaseAtual()
        {
            if (_visual == null) return;
            _baseAtual?.Dispose();
            _baseAtual = new Bitmap(_visual);
            tbBrilho.Value = 0; tbContraste.Value = 0; tbSaturacao.Value = 0;
            lblBrilho.Text = "Brilho: 0"; lblContraste.Text = "Contraste: 0"; lblSaturacao.Text = "Saturação: 0";
        }

        private void btnNitidez_Click(object sender, EventArgs e)
        {
            ConfirmarBaseAtual();
            var nitida = ImagemProcessamentoService.AplicarNitidez(_baseAtual, 0.75f);
            _baseAtual.Dispose();
            _baseAtual = nitida;
            AtualizarPreview();
        }

        private void btnMelhorarDigital_Click(object sender, EventArgs e)
        {
            ConfirmarBaseAtual();
            var melhor = ImagemProcessamentoService.MelhorarImpressaoDigital(_baseAtual);
            _baseAtual.Dispose();
            _baseAtual = melhor;
            AtualizarPreview();
        }

        private void btnRemoverFundo_Click(object sender, EventArgs e)
        {
            ConfirmarBaseAtual();
            var limpa = ImagemProcessamentoService.RemoverFundoClaro(_baseAtual, _ehFacial ? 228 : 210);
            _baseAtual.Dispose();
            _baseAtual = limpa;
            AtualizarPreview();
        }

        private RectangleF ObterRectImagemZoom()
        {
            if (_baseAtual == null || _baseAtual.Width <= 0 || _baseAtual.Height <= 0 ||
                picImagem.ClientSize.Width <= 0 || picImagem.ClientSize.Height <= 0)
                return RectangleF.Empty;

            float escala = Math.Min(
                picImagem.ClientSize.Width / (float)_baseAtual.Width,
                picImagem.ClientSize.Height / (float)_baseAtual.Height);
            float w = _baseAtual.Width * escala;
            float h = _baseAtual.Height * escala;
            return new RectangleF(
                (picImagem.ClientSize.Width - w) / 2f,
                (picImagem.ClientSize.Height - h) / 2f,
                w, h);
        }

        private void btnCropar_Click(object sender, EventArgs e)
        {
            ConfirmarBaseAtual();
            Rectangle area;
            RectangleF rectImg = ObterRectImagemZoom();
            if (_rectSel.Width >= 10 && _rectSel.Height >= 10 && !rectImg.IsEmpty)
            {
                RectangleF inter = RectangleF.Intersect(_rectSel, rectImg);
                if (inter.Width >= 10 && inter.Height >= 10)
                {
                    float sx = _baseAtual.Width / rectImg.Width;
                    float sy = _baseAtual.Height / rectImg.Height;
                    int ax = Math.Max(0, Math.Min(_baseAtual.Width - 1, (int)Math.Round((inter.X - rectImg.X) * sx)));
                    int ay = Math.Max(0, Math.Min(_baseAtual.Height - 1, (int)Math.Round((inter.Y - rectImg.Y) * sy)));
                    int aw = Math.Max(1, Math.Min(_baseAtual.Width - ax, (int)Math.Round(inter.Width * sx)));
                    int ah = Math.Max(1, Math.Min(_baseAtual.Height - ay, (int)Math.Round(inter.Height * sy)));
                    area = new Rectangle(ax, ay, aw, ah);
                }
                else
                {
                    _rectSel = Rectangle.Empty;
                    picImagem.Invalidate();
                    return;
                }
            }
            else
            {
                int mx = _baseAtual.Width / 10;
                int my = _baseAtual.Height / 10;
                area = new Rectangle(mx, my, Math.Max(1, _baseAtual.Width - mx * 2), Math.Max(1, _baseAtual.Height - my * 2));
            }

            var recortada = ImagemProcessamentoService.Recortar(_baseAtual, area);
            _baseAtual.Dispose();
            _baseAtual = recortada;
            _rectSel = Rectangle.Empty;
            AtualizarPreview();
        }

        private void btnRodar_Click(object sender, EventArgs e)
        {
            ConfirmarBaseAtual();
            _baseAtual.RotateFlip(RotateFlipType.Rotate90FlipNone);
            AtualizarPreview();
        }

        private void btnRepor_Click(object sender, EventArgs e)
        {
            _baseAtual?.Dispose();
            _baseAtual = new Bitmap(_original);
            tbBrilho.Value = 0; tbContraste.Value = 0; tbSaturacao.Value = 0;
            lblBrilho.Text = "Brilho: 0"; lblContraste.Text = "Contraste: 0"; lblSaturacao.Text = "Saturação: 0";
            _rectSel = Rectangle.Empty;
            AtualizarPreview();
        }

        private void picImagem_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            _selecionando = true;
            _inicioSel = e.Location;
            _rectSel = Rectangle.Empty;
        }

        private void picImagem_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_selecionando) return;
            int x = Math.Min(_inicioSel.X, e.X);
            int y = Math.Min(_inicioSel.Y, e.Y);
            _rectSel = new Rectangle(x, y, Math.Abs(e.X - _inicioSel.X), Math.Abs(e.Y - _inicioSel.Y));
            picImagem.Invalidate();
        }

        private void picImagem_MouseUp(object sender, MouseEventArgs e)
        {
            _selecionando = false;
            picImagem.Invalidate();
        }

        private void picImagem_Paint(object sender, PaintEventArgs e)
        {
            if (_rectSel.Width < 4 || _rectSel.Height < 4) return;
            using (var pen = new Pen(Color.FromArgb(233, 172, 0), 2f))
            {
                pen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
                e.Graphics.DrawRectangle(pen, _rectSel);
            }
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            ImagemEditadaBytes = ImagemProcessamentoService.ParaPngBytes(_visual);
            QualidadeFinal = ImagemProcessamentoService.AvaliarQualidade(_visual, _ehFacial);
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _visual?.Dispose();
            _baseAtual?.Dispose();
            _original?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
