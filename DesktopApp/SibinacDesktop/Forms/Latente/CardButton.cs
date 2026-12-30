using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Latente;

internal class CardButton : Button
{
	private static readonly Color CorBordaNormal = Paleta.Borda;

	private static readonly Color CorBordaHover = Paleta.Dourado;

	private static readonly Color CorBordaSelecionada = Paleta.Vermelho;

	private static readonly Color CorFundoNormal = Paleta.Cartao;

	private static readonly Color CorFundoHover = Color.FromArgb(255, 251, 244);

	private static readonly Color CorFundoSelecionado = Color.FromArgb(255, 243, 228);

	private static readonly Color CorIconeNormal = Paleta.CastanhoPetroleo;

	private static readonly Color CorIconeSelecionado = Paleta.Vermelho;

	private static readonly Color CorTextoTitulo = Paleta.CastanhoNoite;

	private static readonly Color CorTextoTituloSelecionado = Paleta.VermelhoEscuro;

	private static readonly Color CorTextoDescricao = Paleta.TextoSuave;

	private bool _selecionado;

	private bool _hover;

	public string Titulo { get; set; }

	public string Descricao { get; set; }

	public string Icone { get; set; }

	public string Simbolo { get; set; }

	public string Codigo { get; set; }

	public CardButton()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		FlatStyle = FlatStyle.Flat;
		FlatAppearance.BorderSize = 0;
		BackColor = Color.Transparent;
		Cursor = Cursors.Hand;
		Font = new Font("Segoe UI", 9f);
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
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

		// Sombra suave inferior
		Rectangle shadowRect = new Rectangle(2, 4, Width - 5, Height - 6);
		using (GraphicsPath shadowPath = RoundedRect(shadowRect, 14))
		using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(_selecionado ? 34 : (_hover ? 26 : 16), 40, 25, 18)))
		{
			g.FillPath(shadowBrush, shadowPath);
		}

		Rectangle bounds = new Rectangle(1, 1, Width - 4, Height - 6);
		int radius = 14;
		Color corFundo = _selecionado ? CorFundoSelecionado : (_hover ? CorFundoHover : CorFundoNormal);
		Color corBorda = _selecionado ? CorBordaSelecionada : (_hover ? CorBordaHover : CorBordaNormal);

		using (GraphicsPath path = RoundedRect(bounds, radius))
		{
			using SolidBrush brush = new SolidBrush(corFundo);
			g.FillPath(brush, path);

			// Barra superior institucional (Vermelho -> Dourado quando selecionado)
			g.SetClip(path);
			if (_selecionado)
			{
				using var grad = new LinearGradientBrush(
					new Rectangle(bounds.X, bounds.Y, bounds.Width, 6),
					Paleta.Vermelho,
					Paleta.Dourado,
					LinearGradientMode.Horizontal);
				g.FillRectangle(grad, bounds.X, bounds.Y, bounds.Width, 6);
			}
			else if (_hover)
			{
				using var bTop = new SolidBrush(Paleta.Dourado);
				g.FillRectangle(bTop, bounds.X, bounds.Y, bounds.Width, 4);
			}
			g.ResetClip();

			using Pen pen = new Pen(corBorda, _selecionado ? 2.4f : (_hover ? 1.8f : 1.2f));
			g.DrawPath(pen, path);
		}

		// Badge de seleção (✓) no canto superior direito
		if (_selecionado)
		{
			int badgeSize = 24;
			Rectangle rBadge = new Rectangle(bounds.Right - badgeSize - 12, bounds.Top + 14, badgeSize, badgeSize);
			using var bBadge = new SolidBrush(Paleta.Vermelho);
			g.FillEllipse(bBadge, rBadge);
			using var sfCheck = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
			using var fCheck = new Font("Segoe UI", 10f, FontStyle.Bold);
			using var bWhite = new SolidBrush(Color.White);
			g.DrawString("✓", fCheck, bWhite, rBadge, sfCheck);
		}

		// Ícone centralizado com identidade SERNIC
		int iconSize = 62;
		Rectangle rectIcon = new Rectangle((bounds.Width - iconSize) / 2 + bounds.X, bounds.Y + 34, iconSize, iconSize);
		using (GraphicsPath pathIcon = RoundedRect(rectIcon, 16))
		using (SolidBrush brushIcon = new SolidBrush(_selecionado ? CorIconeSelecionado : CorIconeNormal))
		{
			g.FillPath(brushIcon, pathIcon);
		}

		if (!_selecionado)
		{
			using GraphicsPath pathIconBorder = RoundedRect(rectIcon, 16);
			using Pen penIcon = new Pen(Paleta.Dourado, 1.4f);
			g.DrawPath(penIcon, pathIconBorder);
		}

		string s = string.IsNullOrWhiteSpace(Simbolo) ? "◆" : Simbolo.Trim();
		using (Font fontIcon = new Font("Segoe MDL2 Assets", iconSize * 0.42f))
		using (SolidBrush brushGlyph = new SolidBrush(_selecionado ? Color.White : Paleta.Dourado))
		using (StringFormat sfIcon = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
		{
			g.DrawString(s, fontIcon, brushGlyph, rectIcon, sfIcon);
		}

		// Título
		float yTitulo = rectIcon.Bottom + 18;
		using (Font fontTitulo = new Font("Segoe UI Semibold", 12.2f, FontStyle.Bold))
		using (SolidBrush brushTitulo = new SolidBrush(_selecionado ? CorTextoTituloSelecionado : CorTextoTitulo))
		using (StringFormat sfTitulo = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
		{
			g.DrawString(Titulo ?? "", fontTitulo, brushTitulo, new RectangleF(bounds.X + 12, yTitulo, bounds.Width - 24, 34f), sfTitulo);
		}

		// Linha separadora discreta
		int lineY = (int)(yTitulo + 34);
		int lineW = _selecionado ? 54 : 34;
		int lineX = bounds.X + (bounds.Width - lineW) / 2;
		using (var penLine = new Pen(_selecionado ? Paleta.Vermelho : Paleta.Dourado, 2f))
		{
			g.DrawLine(penLine, lineX, lineY, lineX + lineW, lineY);
		}

		// Descrição
		using (Font fontDesc = new Font("Segoe UI", 8.8f))
		using (SolidBrush brushDesc = new SolidBrush(CorTextoDescricao))
		using (StringFormat sfDesc = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
		{
			g.DrawString(Descricao ?? "", fontDesc, brushDesc, new RectangleF(bounds.X + 18, lineY + 12, bounds.Width - 36, bounds.Bottom - lineY - 24), sfDesc);
		}
	}

	private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
	{
		GraphicsPath path = new GraphicsPath();
		int d = radius * 2;
		path.AddArc(bounds.X, bounds.Y, d, d, 180f, 90f);
		path.AddArc(bounds.Right - d, bounds.Y, d, d, 270f, 90f);
		path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0f, 90f);
		path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90f, 90f);
		path.CloseFigure();
		return path;
	}
}
