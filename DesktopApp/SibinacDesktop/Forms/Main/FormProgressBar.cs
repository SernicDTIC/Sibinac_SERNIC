using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Main
{
    /// <summary>
    /// Indicador modal circular (CircularProgress) com fundo verdadeiramente transparente
    /// (camada ARGB via UpdateLayeredWindow), cores institucionais SERNIC/SIBINAC e
    /// transição contínua de cores durante o progresso.
    /// </summary>
    public class FormProgressBar : Form
    {
        private static readonly Color[] CoresCiclo = new[]
        {
            Paleta.Vermelho,   // #EC3D0D
            Paleta.Dourado,    // #E9AC00
            Paleta.CianoLogo   // #70D0F0
        };

        private readonly Timer _tmrAnimacao;
        private string _titulo;
        private string _etapa;
        private int _valorAlvo;
        private float _valorVisual;
        private bool _indeterminado;
        private float _anguloInicio = -90f;
        private float _faseCor;
        private int _passoPontos;
        private bool _disposed;

        #region Win32 Layered Window (transparência real anti-aliased)

        private const int WS_EX_LAYERED = 0x00080000;
        private const int WS_EX_TOOLWINDOW = 0x00000080;
        private const byte AC_SRC_OVER = 0x00;
        private const byte AC_SRC_ALPHA = 0x01;
        private const int ULW_ALPHA = 0x00000002;

        [StructLayout(LayoutKind.Sequential)]
        private struct PointW { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        private struct SizeW { public int cx; public int cy; }

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        private struct BlendFunction
        {
            public byte BlendOp;
            public byte BlendFlags;
            public byte SourceConstantAlpha;
            public byte AlphaFormat;
        }

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool UpdateLayeredWindow(
            IntPtr hwnd,
            IntPtr hdcDst,
            ref PointW pptDst,
            ref SizeW psize,
            IntPtr hdcSrc,
            ref PointW pprSrc,
            int crKey,
            ref BlendFunction pblend,
            int dwFlags);

        [DllImport("user32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll", ExactSpelling = true)]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern IntPtr CreateCompatibleDC(IntPtr hDC);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool DeleteDC(IntPtr hdc);

        [DllImport("gdi32.dll", ExactSpelling = true)]
        private static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);

        [DllImport("gdi32.dll", ExactSpelling = true, SetLastError = true)]
        private static extern bool DeleteObject(IntPtr hObject);

        protected override CreateParams CreateParams
        {
            get
            {
                var cp = base.CreateParams;
                cp.ExStyle |= WS_EX_LAYERED | WS_EX_TOOLWINDOW;
                return cp;
            }
        }

        #endregion

        public FormProgressBar(string titulo = "A processar...", string etapaInicial = "Por favor, aguarde...")
        {
            _titulo = string.IsNullOrWhiteSpace(titulo) ? "A processar..." : titulo;
            _etapa = string.IsNullOrWhiteSpace(etapaInicial) ? "Por favor, aguarde..." : etapaInicial;

            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = false;
            TopMost = false;
            ControlBox = false;
            MaximizeBox = false;
            MinimizeBox = false;
            Size = new Size(340, 270);
            BackColor = Color.Black;

            _tmrAnimacao = new Timer { Interval = 24 };
            _tmrAnimacao.Tick += TmrAnimacao_Tick;

            Shown += (s, e) =>
            {
                if (!_tmrAnimacao.Enabled)
                    _tmrAnimacao.Start();
                RenderizarCamada();
            };
        }

        private void TmrAnimacao_Tick(object sender, EventArgs e)
        {
            if (_disposed || IsDisposed || !IsHandleCreated) return;

            // Ciclo contínuo de cores SERNIC (Vermelho -> Dourado -> Ciano -> Vermelho)
            _faseCor = (_faseCor + 0.022f) % CoresCiclo.Length;

            if (_indeterminado)
            {
                _anguloInicio = (_anguloInicio + 6.5f) % 360f;
                _passoPontos = (_passoPontos + 1) % 48;
            }
            else
            {
                // Aproximação suave do arco visual ao valor alvo
                float diff = _valorAlvo - _valorVisual;
                if (Math.Abs(diff) < 0.35f)
                    _valorVisual = _valorAlvo;
                else
                    _valorVisual += diff * 0.24f;
            }

            RenderizarCamada();
        }

        private Color ObterCorAtual(float deslocamento = 0f)
        {
            float pos = (_faseCor + deslocamento) % CoresCiclo.Length;
            if (pos < 0) pos += CoresCiclo.Length;
            int idxA = (int)Math.Floor(pos);
            int idxB = (idxA + 1) % CoresCiclo.Length;
            float t = pos - idxA;

            // Interpolação suave (smoothstep)
            t = t * t * (3f - 2f * t);

            Color a = CoresCiclo[idxA];
            Color b = CoresCiclo[idxB];
            return Color.FromArgb(
                255,
                (int)Math.Round(a.R + (b.R - a.R) * t),
                (int)Math.Round(a.G + (b.G - a.G) * t),
                (int)Math.Round(a.B + (b.B - a.B) * t));
        }

        private void RenderizarCamada()
        {
            if (_disposed || IsDisposed || !IsHandleCreated) return;
            int w = Width;
            int h = Height;
            if (w <= 0 || h <= 0) return;

            using var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.Clear(Color.Transparent);

                // Dimensões e posição do anel circular
                int diametro = 148;
                int espessura = 13;
                int cx = w / 2;
                int cy = 94;
                var rectAnel = new Rectangle(cx - diametro / 2, cy - diametro / 2, diametro, diametro);

                Color corPrincipal = ObterCorAtual(0f);
                Color corSecundaria = ObterCorAtual(0.85f);

                // Sombra difusa externa (flutuação sobre o fundo transparente)
                for (int i = 3; i >= 1; i--)
                {
                    int pad = i * 4;
                    var rectShadow = new Rectangle(rectAnel.X - pad, rectAnel.Y - pad + 2, rectAnel.Width + pad * 2, rectAnel.Height + pad * 2);
                    using var bShadow = new SolidBrush(Color.FromArgb(20 / i, 0, 0, 0));
                    g.FillEllipse(bShadow, rectShadow);
                }

                // Fundo circular semitransparente para legibilidade em ecrãs claros e escuros
                int padCentro = 11;
                var rectFundo = new Rectangle(rectAnel.X - padCentro, rectAnel.Y - padCentro, rectAnel.Width + padCentro * 2, rectAnel.Height + padCentro * 2);
                using (var bFundo = new SolidBrush(Color.FromArgb(205, Paleta.CastanhoNoite.R, Paleta.CastanhoNoite.G, Paleta.CastanhoNoite.B)))
                {
                    g.FillEllipse(bFundo, rectFundo);
                }

                // Borda fina subtil no disco de fundo
                using (var pBorda = new Pen(Color.FromArgb(75, corPrincipal.R, corPrincipal.G, corPrincipal.B), 1.5f))
                {
                    g.DrawEllipse(pBorda, rectFundo);
                }

                // Trilho de fundo do anel
                using (var pTrack = new Pen(Color.FromArgb(145, 58, 38, 28), espessura))
                {
                    pTrack.StartCap = LineCap.Round;
                    pTrack.EndCap = LineCap.Round;
                    g.DrawEllipse(pTrack, rectAnel);
                }

                // Ângulo do arco
                float startAngle;
                float sweepAngle;
                if (_indeterminado)
                {
                    startAngle = _anguloInicio;
                    float oscila = (float)Math.Sin(_anguloInicio * Math.PI / 180.0);
                    sweepAngle = 125f + oscila * 45f;
                }
                else
                {
                    startAngle = -90f;
                    sweepAngle = Math.Max(0f, Math.Min(360f, (_valorVisual / 100f) * 360f));
                }

                if (sweepAngle > 0.5f)
                {
                    // Brilho suave do arco (glow)
                    using (var pGlow = new Pen(Color.FromArgb(75, corPrincipal.R, corPrincipal.G, corPrincipal.B), espessura + 7f))
                    {
                        pGlow.StartCap = LineCap.Round;
                        pGlow.EndCap = LineCap.Round;
                        g.DrawArc(pGlow, rectAnel, startAngle, sweepAngle);
                    }

                    // Arco principal com gradiente das cores SERNIC em rotação
                    using (var grad = new LinearGradientBrush(
                        new Rectangle(rectAnel.X - 10, rectAnel.Y - 10, rectAnel.Width + 20, rectAnel.Height + 20),
                        corPrincipal,
                        corSecundaria,
                        LinearGradientMode.ForwardDiagonal))
                    using (var pArc = new Pen(grad, espessura))
                    {
                        pArc.StartCap = LineCap.Round;
                        pArc.EndCap = LineCap.Round;
                        g.DrawArc(pArc, rectAnel, startAngle, sweepAngle);
                    }
                }

                // Texto central (percentagem ou indicador animado)
                using (var sfCenter = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    if (_indeterminado)
                    {
                        int nPontos = (_passoPontos / 12) % 3 + 1;
                        string pontos = new string('•', nPontos);
                        using var fMarca = new Font("Segoe UI Semibold", 13.5f, FontStyle.Bold);
                        using var bBranco = new SolidBrush(Color.White);
                        var rTxt = new Rectangle(rectAnel.X, rectAnel.Y + 42, rectAnel.Width, 34);
                        g.DrawString("SIBINAC", fMarca, bBranco, rTxt, sfCenter);

                        using var fPts = new Font("Segoe UI", 18f, FontStyle.Bold);
                        using var bCor = new SolidBrush(corPrincipal);
                        var rPts = new Rectangle(rectAnel.X, rectAnel.Y + 72, rectAnel.Width, 32);
                        g.DrawString(pontos, fPts, bCor, rPts, sfCenter);
                    }
                    else
                    {
                        int pct = Math.Max(0, Math.Min(100, (int)Math.Round(_valorVisual)));
                        using var fPct = new Font("Segoe UI", 28f, FontStyle.Bold);
                        using var bBranco = new SolidBrush(Color.White);
                        var rPct = new Rectangle(rectAnel.X, rectAnel.Y + 12, rectAnel.Width, rectAnel.Height - 24);
                        g.DrawString($"{pct}%", fPct, bBranco, rPct, sfCenter);
                    }
                }

                // Cápsula inferior semitransparente para título e etapa
                var rectPill = new Rectangle(16, 194, w - 32, 60);
                using (var pathPill = CriarRetanguloArredondado(rectPill, 14))
                {
                    using (var bPill = new SolidBrush(Color.FromArgb(205, Paleta.CastanhoNoite.R, Paleta.CastanhoNoite.G, Paleta.CastanhoNoite.B)))
                        g.FillPath(bPill, pathPill);
                    using (var pPill = new Pen(Color.FromArgb(80, corPrincipal.R, corPrincipal.G, corPrincipal.B), 1.2f))
                        g.DrawPath(pPill, pathPill);
                }

                using (var sfText = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap
                })
                {
                    using var fTit = new Font("Segoe UI Semibold", 9.8f, FontStyle.Bold);
                    using var bTit = new SolidBrush(Color.White);
                    g.DrawString(_titulo, fTit, bTit, new Rectangle(rectPill.X + 10, rectPill.Y + 8, rectPill.Width - 20, 22), sfText);

                    using var fEtapa = new Font("Segoe UI", 8.4f, FontStyle.Regular);
                    using var bEtapa = new SolidBrush(Paleta.Dourado);
                    g.DrawString(_etapa, fEtapa, bEtapa, new Rectangle(rectPill.X + 10, rectPill.Y + 30, rectPill.Width - 20, 20), sfText);
                }
            }

            AplicarBitmapEmCamada(bmp);
        }

        private void AplicarBitmapEmCamada(Bitmap bmp)
        {
            IntPtr screenDc = IntPtr.Zero;
            IntPtr memDc = IntPtr.Zero;
            IntPtr hBitmap = IntPtr.Zero;
            IntPtr oldBitmap = IntPtr.Zero;

            try
            {
                screenDc = GetDC(IntPtr.Zero);
                memDc = CreateCompatibleDC(screenDc);
                hBitmap = bmp.GetHbitmap(Color.FromArgb(0));
                oldBitmap = SelectObject(memDc, hBitmap);

                var size = new SizeW { cx = bmp.Width, cy = bmp.Height };
                var srcPt = new PointW { x = 0, y = 0 };
                var dstPt = new PointW { x = Left, y = Top };
                var blend = new BlendFunction
                {
                    BlendOp = AC_SRC_OVER,
                    BlendFlags = 0,
                    SourceConstantAlpha = 255,
                    AlphaFormat = AC_SRC_ALPHA
                };

                UpdateLayeredWindow(Handle, screenDc, ref dstPt, ref size, memDc, ref srcPt, 0, ref blend, ULW_ALPHA);
            }
            catch
            {
                // Ignora falhas transitórias caso o handle seja libertado durante o fecho
            }
            finally
            {
                if (screenDc != IntPtr.Zero) ReleaseDC(IntPtr.Zero, screenDc);
                if (hBitmap != IntPtr.Zero)
                {
                    SelectObject(memDc, oldBitmap);
                    DeleteObject(hBitmap);
                }
                if (memDc != IntPtr.Zero) DeleteDC(memDc);
            }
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

        public void CentrarSobre(IWin32Window owner)
        {
            Rectangle area;
            if (owner is Control c && !c.IsDisposed && c.Visible)
                area = c.RectangleToScreen(c.ClientRectangle);
            else
                area = Screen.PrimaryScreen.WorkingArea;

            Location = new Point(
                area.Left + Math.Max(0, (area.Width - Width) / 2),
                area.Top + Math.Max(0, (area.Height - Height) / 2));
        }

        public void DefinirTitulo(string titulo)
        {
            if (_disposed || IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(DefinirTitulo), titulo);
                return;
            }
            _titulo = string.IsNullOrWhiteSpace(titulo) ? "A processar..." : titulo;
            RenderizarCamada();
        }

        public void DefinirIndeterminado(string etapa = null)
        {
            if (_disposed || IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(DefinirIndeterminado), etapa);
                return;
            }

            _indeterminado = true;
            if (!string.IsNullOrWhiteSpace(etapa))
                _etapa = etapa;
            if (!_tmrAnimacao.Enabled)
                _tmrAnimacao.Start();
            RenderizarCamada();
        }

        public void AtualizarProgresso(int percentual, string etapa = null)
        {
            if (_disposed || IsDisposed) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int, string>(AtualizarProgresso), percentual, etapa);
                return;
            }

            _indeterminado = false;
            _valorAlvo = Math.Max(0, Math.Min(100, percentual));
            if (_valorAlvo == 0 || _valorAlvo == 100)
                _valorVisual = _valorAlvo;
            if (etapa != null)
                _etapa = etapa;
            if (!_tmrAnimacao.Enabled)
                _tmrAnimacao.Start();
            RenderizarCamada();
        }

        public static FormProgressBar Mostrar(IWin32Window owner, string titulo, string etapaInicial, bool indeterminado = false)
        {
            var dlg = new FormProgressBar(titulo, etapaInicial);
            dlg.CentrarSobre(owner);
            if (indeterminado)
                dlg.DefinirIndeterminado(etapaInicial);
            else
                dlg.AtualizarProgresso(0, etapaInicial);

            if (owner != null)
                dlg.Show(owner);
            else
                dlg.Show();

            dlg.RenderizarCamada();
            Application.DoEvents();
            return dlg;
        }

        public static async Task ExecutarAsync(
            IWin32Window owner,
            string titulo,
            string etapaInicial,
            Func<FormProgressBar, Task> acao,
            bool indeterminado = true)
        {
            using var dlg = Mostrar(owner, titulo, etapaInicial, indeterminado);
            try
            {
                await acao(dlg);
            }
            finally
            {
                if (!dlg.IsDisposed)
                    dlg.Close();
            }
        }

        public static async Task<T> ExecutarAsync<T>(
            IWin32Window owner,
            string titulo,
            string etapaInicial,
            Func<FormProgressBar, Task<T>> acao,
            bool indeterminado = true)
        {
            using var dlg = Mostrar(owner, titulo, etapaInicial, indeterminado);
            try
            {
                return await acao(dlg);
            }
            finally
            {
                if (!dlg.IsDisposed)
                    dlg.Close();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _disposed = true;
                _tmrAnimacao?.Stop();
                _tmrAnimacao?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
