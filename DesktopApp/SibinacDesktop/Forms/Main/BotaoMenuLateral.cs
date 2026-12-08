using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.Main;

internal class BotaoMenuLateral : Button
{
	private const string FonteIcones = "Segoe MDL2 Assets";

	private string _icone;

	private bool _badgeAtivo;

	private bool _hover;

	private bool _pressed;

	public string Icone
	{
		get
		{
			return _icone;
		}
		set
		{
			if (!(_icone == value))
			{
				_icone = value;
				Invalidate();
			}
		}
	}

	public TipoIconeMenu TipoIcone { get; set; }

	public bool BadgeAtivo
	{
		get
		{
			return _badgeAtivo;
		}
		set
		{
			if (_badgeAtivo != value)
			{
				_badgeAtivo = value;
				Invalidate();
			}
		}
	}

	public BotaoMenuLateral()
	{
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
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
		if (Width <= 0 || Height <= 0)
		{
			return;
		}
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		DesenharFundo(graphics);
		if (!string.IsNullOrWhiteSpace(Icone))
		{
			switch (TipoIcone)
			{
			case TipoIconeMenu.Opcao:
				DesenharIconeOpcao(graphics);
				break;
			case TipoIconeMenu.Sair:
			{
				using (Font font2 = new Font("Segoe MDL2 Assets", 10f))
				{
					using SolidBrush brush2 = new SolidBrush(Enabled ? Color.White : Color.FromArgb(190, 205, 220));
					DesenharGlifo(graphics, Icone.Trim(), font2, brush2, new Rectangle(7, 0, 18, Height));
				}
				break;
			}
			default:
			{
				using (Font font = new Font("Segoe MDL2 Assets", 11f))
				{
					using SolidBrush brush = new SolidBrush(Enabled ? ForeColor : SystemColors.GrayText);
					DesenharGlifo(graphics, Icone.Trim(), font, brush, new Rectangle(5, 0, 20, Height));
				}
				break;
			}
			}
		}
		DesenharLegenda(graphics);
	}

	private void DesenharFundo(Graphics g)
	{
		g.Clear(CorFundoExterior());
		Color color = ((BackColor == Color.Transparent) ? Color.FromArgb(15, 35, 60) : BackColor);
		Color color2 = (Enabled ? color : Misturar(color, Color.Black, 0.3f));
		if (_hover)
		{
			color2 = Misturar(color2, (Luminancia(color2) > 150f) ? Color.Black : Color.White, 0.1f);
		}
		if (_pressed)
		{
			color2 = Misturar(color2, Color.Black, 0.16f);
		}
		int num = ((TipoIcone == TipoIconeMenu.Opcao) ? 8 : 6);
		using (GraphicsPath path = CriarCaminhoArredondado(new Rectangle(0, 0, Width, Height), num))
		{
			using SolidBrush brush = new SolidBrush(color2);
			g.FillPath(brush, path);
		}
		Rectangle bounds = new Rectangle(1, 1, Math.Max(0, Width - 2), Math.Max(0, Height - 2));
		if (bounds.Width < 4 || bounds.Height < 4)
		{
			return;
		}
		using GraphicsPath path2 = CriarCaminhoArredondado(bounds, Math.Max(2, num - 1));
		using Pen pen = new Pen(CorBorda(), 1f);
		g.DrawPath(pen, path2);
	}

	private Color CorFundoExterior()
	{
		if (Parent != null && Parent.BackColor != Color.Transparent)
		{
			return Parent.BackColor;
		}
		return TipoIcone switch
		{
			TipoIconeMenu.Categoria => Color.FromArgb(233, 238, 243), 
			TipoIconeMenu.Sair => Color.FromArgb(10, 24, 42), 
			_ => Color.FromArgb(15, 35, 60), 
		};
	}

	private Color CorBorda()
	{
		if (!Enabled)
		{
			return Color.FromArgb(86, 100, 122);
		}
		switch (TipoIcone)
		{
		case TipoIconeMenu.Opcao:
			if (!BadgeAtivo)
			{
				return Color.FromArgb(58, 84, 116);
			}
			return Color.FromArgb(126, 186, 224);
		case TipoIconeMenu.Categoria:
			if (!(Luminancia(BackColor) > 240f))
			{
				return Color.FromArgb(148, 163, 184);
			}
			return Color.FromArgb(96, 140, 190);
		default:
			return Color.FromArgb(148, 50, 36);
		}
	}

	private void DesenharLegenda(Graphics g)
	{
		string value = Text ?? string.Empty;
		if (!string.IsNullOrWhiteSpace(value))
		{
			Rectangle bounds;
			TextFormatFlags flags;
			if (TipoIcone == TipoIconeMenu.Opcao)
			{
				bounds = new Rectangle(6, 55, Math.Max(0, Width - 12), Math.Max(0, Height - 60));
				flags = TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding;
			}
			else
			{
				bounds = new Rectangle(30, 0, Math.Max(0, Width - 34), Height);
				flags = TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
			}
			if (bounds.Width > 0 && bounds.Height > 0)
			{
				Color foreColor = (Enabled ? ForeColor : SystemColors.GrayText);
				TextRenderer.DrawText(g, value, Font, bounds, foreColor, flags);
			}
		}
	}

	private void DesenharIconeOpcao(Graphics g)
	{
		int num = (Width - 44) / 2;
		Rectangle rectangle = new Rectangle(num, 7, 44, 44);
		Color color;
		if (Enabled)
		{
			color = (BadgeAtivo ? Color.FromArgb(49, 119, 177) : Color.FromArgb(25, 73, 111));
		}
		else
		{
			color = Color.FromArgb(58, 74, 94);
		}
		Color color2;
		if (Enabled)
		{
			color2 = (BadgeAtivo ? Color.FromArgb(139, 196, 232) : Color.FromArgb(82, 116, 154));
		}
		else
		{
			color2 = Color.FromArgb(92, 108, 130);
		}
		Color color3 = (Enabled ? Color.White : Color.FromArgb(176, 190, 206));
		using (GraphicsPath path = CriarCaminhoArredondado(rectangle, 11))
		{
			using SolidBrush brush = new SolidBrush(color);
			using Pen pen = new Pen(color2, 1.2f);
			g.FillPath(brush, path);
			g.DrawPath(pen, path);
		}
		using Font font = new Font("Segoe MDL2 Assets", 17f);
		using SolidBrush brush2 = new SolidBrush(color3);
		DesenharGlifo(g, Icone.Trim(), font, brush2, rectangle);
	}

	private static void DesenharGlifo(Graphics graphics, string glifo, Font font, Brush brush, Rectangle area)
	{
		using StringFormat format = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Center,
			Trimming = StringTrimming.None,
			FormatFlags = StringFormatFlags.NoWrap
		};
		graphics.DrawString(glifo, font, brush, area, format);
	}

	private static float Luminancia(Color cor)
	{
		return 0.299f * (float)(int)cor.R + 0.587f * (float)(int)cor.G + 0.114f * (float)(int)cor.B;
	}

	private static Color Misturar(Color corA, Color corB, float quantidade)
	{
		quantidade = Math.Max(0f, Math.Min(1f, quantidade));
		return Color.FromArgb(corA.A, (int)((float)(int)corA.R + (float)(corB.R - corA.R) * quantidade), (int)((float)(int)corA.G + (float)(corB.G - corA.G) * quantidade), (int)((float)(int)corA.B + (float)(corB.B - corA.B) * quantidade));
	}

	private static GraphicsPath CriarCaminhoArredondado(Rectangle bounds, int radius)
	{
		int num = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
		if (num < 2)
		{
			num = 2;
		}
		GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddArc(bounds.X, bounds.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(bounds.X, bounds.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}
}
