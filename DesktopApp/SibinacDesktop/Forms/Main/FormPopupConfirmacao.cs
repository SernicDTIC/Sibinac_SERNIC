using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Main;

public partial class FormPopupConfirmacao : Form
{
    private bool _hoverContinuar;
    private bool _hoverConfirmar;

    public FormPopupConfirmacao()
        : this("Confirmar fecho", "Deseja fechar esta janela?", "Não", "Sim, Fechar")
    {
    }

    public FormPopupConfirmacao(string titulo, string mensagem)
        : this(titulo, mensagem, "Não", "Sim, Fechar")
    {
    }

    public FormPopupConfirmacao(string titulo, string mensagem, string textoNao, string textoSim)
    {
        InitializeComponent();
        DoubleBuffered = true;

        lblTitulo.Text = titulo;
        lblMensagem.Text = mensagem;
        btnContinuar.Text = string.IsNullOrWhiteSpace(textoNao) ? "Não" : textoNao;
        btnConfirmar.Text = string.IsNullOrWhiteSpace(textoSim) ? "Sim" : textoSim;

        VincularVisuais();
        AjustarBotoes();
    }

    private void VincularVisuais()
    {
        pnlAcento.Paint += (s, e) =>
        {
            int w = pnlAcento.Width;
            int w1 = (int)(w * 0.60f);
            int w2 = (int)(w * 0.25f);
            using var b1 = new SolidBrush(Paleta.Vermelho);
            using var b2 = new SolidBrush(Paleta.Dourado);
            using var b3 = new SolidBrush(Paleta.CianoLogo);
            e.Graphics.FillRectangle(b1, 0, 0, w1, pnlAcento.Height);
            e.Graphics.FillRectangle(b2, w1, 0, w2, pnlAcento.Height);
            e.Graphics.FillRectangle(b3, w1 + w2, 0, w - (w1 + w2), pnlAcento.Height);
        };

        pnlIcone.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var outer = new Rectangle(1, 1, pnlIcone.Width - 2, pnlIcone.Height - 2);
            using var bFundo = new SolidBrush(Color.FromArgb(255, 240, 232));
            g.FillEllipse(bFundo, outer);
            using var pAnel = new Pen(Color.FromArgb(245, 198, 178), 1.5f);
            g.DrawEllipse(pAnel, outer);

            var inner = new Rectangle(7, 7, pnlIcone.Width - 14, pnlIcone.Height - 14);
            using var bCentro = new SolidBrush(Paleta.Vermelho);
            g.FillEllipse(bCentro, inner);

            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var f = new Font("Segoe UI", 16f, FontStyle.Bold);
            using var bTxt = new SolidBrush(Color.White);
            g.DrawString("!", f, bTxt, inner, sf);
        };

        btnContinuar.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            var rect = new Rectangle(0, 0, btnContinuar.Width - 1, btnContinuar.Height - 1);
            using var path = CriarRetanguloArredondado(rect, 7);
            using var b = new SolidBrush(_hoverContinuar ? Color.FromArgb(248, 244, 238) : Color.White);
            g.FillPath(b, path);
            using var p = new Pen(_hoverContinuar ? Paleta.BordaForte : Paleta.Borda, 1.2f);
            g.DrawPath(p, path);
            TextRenderer.DrawText(g, btnContinuar.Text, btnContinuar.Font, rect, Paleta.Texto,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        btnContinuar.MouseEnter += (s, e) => { _hoverContinuar = true; btnContinuar.Invalidate(); };
        btnContinuar.MouseLeave += (s, e) => { _hoverContinuar = false; btnContinuar.Invalidate(); };

        btnConfirmar.Paint += (s, e) =>
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);
            var rect = new Rectangle(0, 0, btnConfirmar.Width - 1, btnConfirmar.Height - 1);
            using var path = CriarRetanguloArredondado(rect, 7);
            using var b = new SolidBrush(_hoverConfirmar ? Paleta.VermelhoEscuro : Paleta.Vermelho);
            g.FillPath(b, path);
            TextRenderer.DrawText(g, btnConfirmar.Text, btnConfirmar.Font, rect, Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        btnConfirmar.MouseEnter += (s, e) => { _hoverConfirmar = true; btnConfirmar.Invalidate(); };
        btnConfirmar.MouseLeave += (s, e) => { _hoverConfirmar = false; btnConfirmar.Invalidate(); };
    }

    private void AjustarBotoes()
    {
        int margemDir = 24;
        int espaco = 10;
        int btnH = 36;
        int y = 174;

        int wSim = Math.Max(118, TextRenderer.MeasureText(btnConfirmar.Text, btnConfirmar.Font).Width + 34);
        int wNao = Math.Max(96, TextRenderer.MeasureText(btnContinuar.Text, btnContinuar.Font).Width + 34);

        btnConfirmar.Size = new Size(wSim, btnH);
        btnConfirmar.Location = new Point(ClientSize.Width - margemDir - wSim, y);

        btnContinuar.Size = new Size(wNao, btnH);
        btnContinuar.Location = new Point(btnConfirmar.Left - espaco - wNao, y);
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
