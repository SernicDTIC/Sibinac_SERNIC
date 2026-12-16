using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Controls
{
    /// <summary>
    /// GroupBox com o visual normal do WinForms que desenha um pequeno ícone
    /// vetorial antes do texto do título. O ícone é escolhido automaticamente
    /// pelo nome do controlo (ver <see cref="Icones.PorNome"/>) ou pode ser
    /// definido manualmente em <see cref="IconeTitulo"/>.
    /// </summary>
    public class IconGroupBox : GroupBox
    {
        private Image _iconeTitulo;
        private bool _textoAjustado;
        private bool _iconeResolvido;

        /// <summary>Ícone opcional; se null, usa o ícone automático pelo nome.</summary>
        public Image IconeTitulo
        {
            get { return _iconeTitulo; }
            set { _iconeTitulo = value; Invalidate(); }
        }

        protected override void OnHandleCreated(System.EventArgs e)
        {
            base.OnHandleCreated(e);
            if (DesignMode || Disposing)
                return;
            // Reserva espaço no título para o ícone (espaços à esquerda).
            if (!_textoAjustado && !string.IsNullOrEmpty(Text) && !Text.StartsWith("    "))
            {
                _textoAjustado = true;
                Text = "    " + Text;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (DesignMode)
                return;

            Image img = _iconeTitulo;
            if (img == null && !_iconeResolvido)
            {
                _iconeResolvido = true;
                try { img = Icones.PorNome(Name); }
                catch { img = null; }
            }
            if (img == null)
                return;

            // O título do GroupBox fica na faixa superior (~18px). O ícone é
            // desenhado na zona deixada livre pelos espaços do Text.
            int tamanho = 14;
            int x = 9;
            int y = System.Math.Max(0, (18 - tamanho) / 2);

            var estado = e.Graphics.Save();
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            e.Graphics.DrawImage(img, x, y, tamanho, tamanho);
            e.Graphics.Restore(estado);
        }
    }
}
