using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.Modules;

internal class CardButton : Button
{
	private static readonly Color CorBordaNormal = Color.FromArgb(203, 213, 225);

	private static readonly Color CorBordaSelecionada = Color.FromArgb(2, 132, 199);

	private static readonly Color CorFundoNormal = Color.White;

	private static readonly Color CorFundoHover = Color.FromArgb(255, 255, 255);

	private static readonly Color CorFundoSelecionado = Color.FromArgb(223, 239, 249);

	private static readonly Color CorIcone = Color.FromArgb(29, 91, 140);

	private static readonly Color CorTextoTitulo = Color.FromArgb(30, 41, 59);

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
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		Rectangle bounds = new Rectangle(0, 0, Width - 1, Height - 1);
		int radius = 12;
		Color color;
		if (_selecionado)
		{
			color = CorFundoSelecionado;
		}
		else
		{
			color = (_hover ? CorFundoHover : CorFundoNormal);
		}
		using (GraphicsPath path = RoundedRect(bounds, radius))
		{
			using SolidBrush brush = new SolidBrush(color);
			graphics.FillPath(brush, path);
		}
		using (GraphicsPath path2 = RoundedRect(bounds, radius))
		{
			using Pen pen = new Pen(_selecionado ? CorBordaSelecionada : CorBordaNormal, _selecionado ? 2.5f : 1.5f);
			graphics.DrawPath(pen, path2);
		}
		int num = Math.Min(64, Height / 3);
		Rectangle rectangle = new Rectangle((Width - num) / 2, 26, num, num);
		using (GraphicsPath path3 = RoundedRect(rectangle, 12))
		{
			using SolidBrush brush2 = new SolidBrush(CorIcone);
			graphics.FillPath(brush2, path3);
		}
		string s = (string.IsNullOrWhiteSpace(Simbolo) ? "◆" : Simbolo.Trim());
		using (Font font = new Font("Segoe MDL2 Assets", (float)num * 0.42f))
		{
			using SolidBrush brush3 = new SolidBrush(Color.White);
			using StringFormat format = new StringFormat
			{
				Alignment = StringAlignment.Center,
				LineAlignment = StringAlignment.Center
			};
			graphics.DrawString(s, font, brush3, rectangle, format);
		}
		float num2 = rectangle.Bottom + 16;
		using (Font font2 = new Font("Segoe UI Semibold", 14f, FontStyle.Bold))
		{
			using SolidBrush brush4 = new SolidBrush(CorTextoTitulo);
			using StringFormat format2 = new StringFormat
			{
				Alignment = StringAlignment.Center
			};
			graphics.DrawString(Titulo ?? "", font2, brush4, new RectangleF(8f, num2, Width - 16, 24f), format2);
		}
		using Font font3 = new Font("Segoe UI", 9f);
		using SolidBrush brush5 = new SolidBrush(CorTextoDescricao);
		using StringFormat format3 = new StringFormat
		{
			Alignment = StringAlignment.Center,
			LineAlignment = StringAlignment.Near
		};
		graphics.DrawString(Descricao ?? "", font3, brush5, new RectangleF(16f, num2 + 28f, Width - 32, (float)Height - num2 - 40f), format3);
	}

	private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = radius * 2;
		graphicsPath.AddArc(bounds.X, bounds.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(bounds.Right - num, bounds.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(bounds.X, bounds.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}
}
