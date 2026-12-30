using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main;

public partial class DesktopAutForm : Form
{
	private readonly ModuloSistema _modulo;

	private readonly Usuario _utilizadorWeb;

	private bool _senhaVisivel;

	private bool _passwordFocado;

	private bool _autenticarHover;

	private bool _cancelarHover;

	private static readonly Color CorAzulInstitucional = Paleta.Vermelho;

	private static readonly Color CorAzulHover = Paleta.VermelhoEscuro;

	private static readonly Color CorAzulDestaque = Paleta.VermelhoEscuro;

	private static readonly Color CorFundoClaro = Paleta.FundoAvinado;

	private static readonly Color CorLinhasFundo = Paleta.Borda;

	private static readonly Color CorBordaSuave = Paleta.Borda;

	private static readonly Color CorBordaFoco = Paleta.Dourado;

	private static readonly Color CorBotaoSecundario = Paleta.FundoSuave;

	private static readonly Color CorBotaoSecundarioHover = Paleta.FundoAvinado;

	private IContainer components;

	private TableLayoutPanel tblCentro;

	private Panel pnlCartao;

	private Panel pnlTopoBanner;

	private Label lblTopoSistema;

	private Label lblTopoModo;

	private Panel pnlFaixaModulo;

	private Panel pnlSessaoInfo;

	private Panel pnlCampoPassword;

	private Button btnAlternarSenha;

	private Label lblAvisoAuditoria;

	private Label lblSubTitulo;

	private Label lblTitulo;

	private Label lblModulo;

	private Label lblDescricao;

	private Label lblUtilizadorCaption;

	private Label lblUtilizador;

	private Label lblUsernameCaption;

	private TextBox txtUsername;

	private Label lblPasswordCaption;

	private TextBox txtPassword;

	private Button btnAutenticar;

	private Button btnCancelar;

	private Label lblErro;

	public DesktopAutForm(ModuloSistema modulo, Usuario utilizadorWeb)
	{
		_modulo = modulo;
		_utilizadorWeb = utilizadorWeb;
		InitializeComponent();
		ConfigurarEstiloVisual();
		EstiloSibinac.AplicarBase(this);
		ConfirmacaoFecho.Registar(this);
	}

	public void ConfigurarArea(Rectangle area)
	{
		StartPosition = FormStartPosition.Manual;
		Location = area.Location;
		Size = area.Size;
		MinimumSize = new Size(Math.Min(720, area.Width), Math.Min(480, area.Height));
		MaximumSize = area.Size;
		AplicarArredondamentos();
	}

	private void ConfigurarEstiloVisual()
	{
		HabilitarDoubleBuffer(tblCentro);
		HabilitarDoubleBuffer(pnlCartao);
		HabilitarDoubleBuffer(pnlFaixaModulo);
		HabilitarDoubleBuffer(pnlSessaoInfo);
		HabilitarDoubleBuffer(pnlCampoPassword);
		HabilitarDoubleBuffer(pnlTopoBanner);
		tblCentro.Paint += TblCentro_Paint;
		pnlCartao.Paint += PnlCartao_Paint;
		pnlFaixaModulo.Paint += PnlFaixaModulo_Paint;
		pnlSessaoInfo.Paint += PnlSessaoInfo_Paint;
		pnlCampoPassword.Paint += PnlCampoPassword_Paint;
		pnlTopoBanner.Paint += PnlTopoBanner_Paint;
		txtPassword.Enter += (object s, EventArgs e) =>
		{
			_passwordFocado = true;
			pnlCampoPassword.Invalidate();
		};
		txtPassword.Leave += (object s, EventArgs e) =>
		{
			_passwordFocado = false;
			pnlCampoPassword.Invalidate();
		};
		btnAlternarSenha.Click += BtnAlternarSenha_Click;
		btnAlternarSenha.Paint += BtnAlternarSenha_Paint;
		btnAutenticar.MouseEnter += (object s, EventArgs e) =>
		{
			_autenticarHover = true;
			btnAutenticar.Invalidate();
		};
		btnAutenticar.MouseLeave += (object s, EventArgs e) =>
		{
			_autenticarHover = false;
			btnAutenticar.Invalidate();
		};
		btnAutenticar.Paint += BtnAutenticar_Paint;
		btnCancelar.MouseEnter += (object s, EventArgs e) =>
		{
			_cancelarHover = true;
			btnCancelar.Invalidate();
		};
		btnCancelar.MouseLeave += (object s, EventArgs e) =>
		{
			_cancelarHover = false;
			btnCancelar.Invalidate();
		};
		btnCancelar.Paint += BtnCancelar_Paint;
		Resize += (object s, EventArgs e) =>
		{
			AplicarArredondamentos();
		};
		AplicarArredondamentos();
	}

	private static void HabilitarDoubleBuffer(Control control)
	{
		if (control != null)
		{
			typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty, null, control, new object[1] { true });
		}
	}

	private void AplicarArredondamentos()
	{
		if (pnlCartao != null && pnlCartao.Width > 0 && pnlCartao.Height > 0)
		{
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
	}

	private static void DefinirRegiaoArredondada(Control ctrl, int raio)
	{
		if (ctrl == null || ctrl.Width <= 2 || ctrl.Height <= 2)
		{
			return;
		}
		using GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, ctrl.Width, ctrl.Height), raio);
		ctrl.Region = new Region(path);
	}

	private static GraphicsPath CriarPathArredondado(Rectangle rect, int raio)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = raio * 2;
		if (num > rect.Width)
		{
			num = rect.Width;
		}
		if (num > rect.Height)
		{
			num = rect.Height;
		}
		if (num < 2)
		{
			num = 2;
		}
		graphicsPath.AddArc(rect.X, rect.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(rect.Right - num, rect.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(rect.Right - num, rect.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(rect.X, rect.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	private void DesktopAutForm_Load(object sender, EventArgs e)
	{
		lblModulo.Text = _modulo?.Titulo ?? "Módulo";
		lblDescricao.Text = _modulo?.Descricao ?? "Confirmação de identidade para acesso local.";
		lblUtilizador.Text = _utilizadorWeb?.NomeExibicao ?? "—";
		lblTopoModo.Text = (string.IsNullOrWhiteSpace(_modulo?.Codigo) ? "VERIFICAÇÃO LOCAL DE SESSÃO" : ("MÓDULO: " + _modulo.Codigo.ToUpperInvariant()));
		txtPassword.Clear();
		_senhaVisivel = false;
		txtPassword.PasswordChar = '●';
		AplicarArredondamentos();
		txtPassword.Focus();
	}

	private void BtnAlternarSenha_Click(object sender, EventArgs e)
	{
		_senhaVisivel = !_senhaVisivel;
		txtPassword.PasswordChar = ((!_senhaVisivel) ? '●' : '\0');
		btnAlternarSenha.Invalidate();
		txtPassword.Focus();
		txtPassword.SelectionStart = txtPassword.Text.Length;
	}

	private async void btnAutenticar_Click(object sender, EventArgs e)
	{
		lblErro.Text = "";
		string username = _utilizadorWeb?.Username ?? txtUsername.Text.Trim();
		string text = txtPassword.Text;
		if (string.IsNullOrEmpty(text))
		{
			lblErro.Text = "Introduza a palavra-passe de confirmação.";
			txtPassword.Focus();
			return;
		}
		btnAutenticar.Enabled = false;
		btnCancelar.Enabled = false;
		lblErro.ForeColor = CorAzulDestaque;
		lblErro.Text = "A validar credenciais locais...";
		try
		{
			bool ok = await FormProgressBar.ExecutarAsync(
				this,
				"A iniciar sessão...",
				"A validar credenciais de acesso...",
				async dlg =>
				{
					dlg.AtualizarProgresso(35, "A verificar utilizador na base de dados...");
					bool valido = await System.Threading.Tasks.Task.Run(() =>
						DatabaseService.ValidarSegundaAutenticacao(username, text));
					dlg.AtualizarProgresso(100, valido ? "Autenticação confirmada!" : "Credenciais inválidas.");
					await System.Threading.Tasks.Task.Delay(valido ? 150 : 80);
					return valido;
				},
				indeterminado: true);

			if (ok)
			{
				DialogResult = DialogResult.OK;
				ConfirmacaoFecho.IgnorarProximoFecho(this);
				Close();
				return;
			}
			lblErro.ForeColor = Color.FromArgb(200, 50, 30);
			lblErro.Text = "Palavra-passe incorrecta. Acesso negado.";
			txtPassword.Clear();
			txtPassword.Focus();
		}
		catch (Exception ex)
		{
			lblErro.ForeColor = Color.FromArgb(200, 50, 30);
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
		ConfirmacaoFecho.IgnorarProximoFecho(this);
		Close();
	}

	private void TblCentro_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.Clear(CorFundoClaro);
		using Pen pen = new Pen(CorLinhasFundo, 1f);
		int num = 42;
		for (int i = -heightOffset(tblCentro.Height); i < tblCentro.Width + tblCentro.Height; i += num)
		{
			graphics.DrawLine(pen, i, 0, i - tblCentro.Height, tblCentro.Height);
		}
		using Pen pen2 = new Pen(Color.FromArgb(196, 210, 226), 1.5f);
		graphics.DrawLine(pen2, 0, 120, 220, 0);
		graphics.DrawLine(pen2, 0, 185, 340, 0);
	}

	private static int heightOffset(int h)
	{
		return Math.Max(0, h);
	}

	private void PnlTopoBanner_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using SolidBrush brush = new SolidBrush(Color.FromArgb(212, 160, 23));
		graphics.FillRectangle(brush, 0, pnlTopoBanner.Height - 3, pnlTopoBanner.Width, 3);
	}

	private void PnlCartao_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, pnlCartao.Width - 1, pnlCartao.Height - 1), 14))
		{
			using (SolidBrush brush = new SolidBrush(Color.White))
			{
				graphics.FillPath(brush, path);
			}
			using Pen pen = new Pen(CorBordaSuave, 1.5f);
			graphics.DrawPath(pen, path);
		}
		Rectangle rect = new Rectangle(24, 24, 34, 34);
		using (SolidBrush brush2 = new SolidBrush(Color.FromArgb(234, 243, 252)))
		{
			using Pen pen2 = new Pen(Color.FromArgb(205, 225, 242), 1f);
			graphics.FillEllipse(brush2, rect);
			graphics.DrawEllipse(pen2, rect);
		}
		DesenharIconeCadeado(graphics, new Rectangle(33, 31, 16, 20), CorAzulDestaque);
		using Pen pen3 = new Pen(Color.FromArgb(231, 237, 245), 1f);
		graphics.DrawLine(pen3, 32, 384, pnlCartao.Width - 32, 384);
	}

	private void PnlFaixaModulo_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, pnlFaixaModulo.Width - 1, pnlFaixaModulo.Height - 1), 10))
		{
			using Pen pen = new Pen(Color.FromArgb(216, 232, 244), 1f);
			graphics.DrawPath(pen, path);
		}
		using SolidBrush brush = new SolidBrush(CorAzulInstitucional);
		graphics.FillRectangle(brush, 0, 0, 4, pnlFaixaModulo.Height);
	}

	private void PnlSessaoInfo_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, pnlSessaoInfo.Width - 1, pnlSessaoInfo.Height - 1), 10))
		{
			using Pen pen = new Pen(Color.FromArgb(226, 231, 238), 1f);
			graphics.DrawPath(pen, path);
		}
		DesenharIconeUtilizador(graphics, new Rectangle(12, 13, 18, 18), CorAzulDestaque);
	}

	private void PnlCampoPassword_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, pnlCampoPassword.Width - 1, pnlCampoPassword.Height - 1), 8);
		using (SolidBrush brush = new SolidBrush(Color.White))
		{
			graphics.FillPath(brush, path);
		}
		Color color = (_passwordFocado ? CorBordaFoco : CorBordaSuave);
		float num = (_passwordFocado ? 1.8f : 1.2f);
		using Pen pen = new Pen(color, num);
		graphics.DrawPath(pen, path);
	}

	private void BtnAlternarSenha_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Color color = (_senhaVisivel ? CorAzulInstitucional : Color.FromArgb(100, 116, 139));
		Rectangle rectangle = new Rectangle(6, 7, 20, 16);
		using Pen pen = new Pen(color, 1.6f);
		graphics.DrawArc(pen, rectangle.X, rectangle.Y + 2, rectangle.Width, rectangle.Height - 4, 200, 140);
		graphics.DrawArc(pen, rectangle.X, rectangle.Y + 2, rectangle.Width, rectangle.Height - 4, 20, 140);
		graphics.DrawEllipse(pen, rectangle.X + 7, rectangle.Y + 5, 6, 6);
		if (!_senhaVisivel)
		{
			graphics.DrawLine(pen, rectangle.X + 2, rectangle.Bottom - 2, rectangle.Right - 2, rectangle.Y + 2);
		}
	}

	private void BtnAutenticar_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Color color;
		if (btnAutenticar.Enabled)
		{
			color = (_autenticarHover ? CorAzulHover : CorAzulInstitucional);
		}
		else
		{
			color = Color.FromArgb(150, 160, 180);
		}
		using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, btnAutenticar.Width, btnAutenticar.Height), 10))
		{
			using SolidBrush brush = new SolidBrush(color);
			graphics.FillPath(brush, path);
		}
		DesenharIconeChave(graphics, new Rectangle(14, 13, 16, 16), Color.White);
		TextRenderer.DrawText(bounds: new Rectangle(32, 0, btnAutenticar.Width - 38, btnAutenticar.Height), dc: graphics, text: btnAutenticar.Text, font: btnAutenticar.Font, foreColor: btnAutenticar.ForeColor, flags: TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
	}

	private void BtnCancelar_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Color color;
		if (btnCancelar.Enabled)
		{
			color = (_cancelarHover ? CorBotaoSecundarioHover : CorBotaoSecundario);
		}
		else
		{
			color = Color.FromArgb(255, 255, 255);
		}
		using (GraphicsPath path = CriarPathArredondado(new Rectangle(0, 0, btnCancelar.Width - 1, btnCancelar.Height - 1), 10))
		{
			using SolidBrush brush = new SolidBrush(color);
			using Pen pen = new Pen(CorBordaSuave, 1f);
			graphics.FillPath(brush, path);
			graphics.DrawPath(pen, path);
		}
		using (Pen pen2 = new Pen(btnCancelar.ForeColor, 1.8f))
		{
			int num = 18;
			int num2 = btnCancelar.Height / 2;
			graphics.DrawLine(pen2, num - 4, num2 - 4, num + 4, num2 + 4);
			graphics.DrawLine(pen2, num + 4, num2 - 4, num - 4, num2 + 4);
		}
		TextRenderer.DrawText(bounds: new Rectangle(28, 0, btnCancelar.Width - 34, btnCancelar.Height), dc: graphics, text: btnCancelar.Text, font: btnCancelar.Font, foreColor: btnCancelar.ForeColor, flags: TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
	}

	private static void DesenharIconeCadeado(Graphics g, Rectangle r, Color cor)
	{
		using Pen pen = new Pen(cor, 1.8f);
		using SolidBrush brush = new SolidBrush(cor);
		int num = r.Width - 6;
		int num2 = 8;
		int num3 = r.X + 3;
		int num4 = r.Y + 1;
		g.DrawArc(pen, num3, num4, num, num2, 180, 180);
		Rectangle rect = new Rectangle(r.X + 2, r.Y + 7, r.Width - 4, r.Height - 8);
		g.FillRectangle(brush, rect);
	}

	private static void DesenharIconeUtilizador(Graphics g, Rectangle r, Color cor)
	{
		using SolidBrush brush = new SolidBrush(cor);
		int num = 6;
		g.FillEllipse(brush, r.X + (r.Width - num) / 2, r.Y + 2, num, num);
		g.FillPie(brush, r.X + 3, r.Y + 9, r.Width - 6, r.Height - 2, 180, 180);
	}

	private static void DesenharIconeChave(Graphics g, Rectangle r, Color cor)
	{
		using Pen pen = new Pen(cor, 1.8f);
		int num = 6;
		g.DrawEllipse(pen, r.X + 1, r.Y + 5, num, num);
		g.DrawLine(pen, r.X + 7, r.Y + 8, r.Right - 1, r.Y + 8);
		g.DrawLine(pen, r.Right - 4, r.Y + 8, r.Right - 4, r.Y + 12);
		g.DrawLine(pen, r.Right - 1, r.Y + 8, r.Right - 1, r.Y + 11);
	}

	private void DisposeLegacy(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponentLegacy()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SibinacDesktop.Forms.Main.DesktopAutForm));
		this.tblCentro = new System.Windows.Forms.TableLayoutPanel();
		this.pnlCartao = new System.Windows.Forms.Panel();
		this.lblAvisoAuditoria = new System.Windows.Forms.Label();
		this.lblErro = new System.Windows.Forms.Label();
		this.btnCancelar = new System.Windows.Forms.Button();
		this.btnAutenticar = new System.Windows.Forms.Button();
		this.pnlCampoPassword = new System.Windows.Forms.Panel();
		this.btnAlternarSenha = new System.Windows.Forms.Button();
		this.txtPassword = new System.Windows.Forms.TextBox();
		this.lblPasswordCaption = new System.Windows.Forms.Label();
		this.txtUsername = new System.Windows.Forms.TextBox();
		this.lblUsernameCaption = new System.Windows.Forms.Label();
		this.pnlSessaoInfo = new System.Windows.Forms.Panel();
		this.lblUtilizador = new System.Windows.Forms.Label();
		this.lblUtilizadorCaption = new System.Windows.Forms.Label();
		this.pnlFaixaModulo = new System.Windows.Forms.Panel();
		this.lblDescricao = new System.Windows.Forms.Label();
		this.lblModulo = new System.Windows.Forms.Label();
		this.lblSubTitulo = new System.Windows.Forms.Label();
		this.lblTitulo = new System.Windows.Forms.Label();
		this.pnlTopoBanner = new System.Windows.Forms.Panel();
		this.lblTopoModo = new System.Windows.Forms.Label();
		this.lblTopoSistema = new System.Windows.Forms.Label();
		this.tblCentro.SuspendLayout();
		this.pnlCartao.SuspendLayout();
		this.pnlCampoPassword.SuspendLayout();
		this.pnlSessaoInfo.SuspendLayout();
		this.pnlFaixaModulo.SuspendLayout();
		this.pnlTopoBanner.SuspendLayout();
		base.SuspendLayout();
		this.tblCentro.BackColor = System.Drawing.Color.Transparent;
		this.tblCentro.ColumnCount = 1;
		this.tblCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblCentro.Controls.Add(this.pnlCartao, 0, 0);
		this.tblCentro.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tblCentro.Location = new System.Drawing.Point(0, 44);
		this.tblCentro.Name = "tblCentro";
		this.tblCentro.RowCount = 1;
		this.tblCentro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblCentro.Size = new System.Drawing.Size(1187, 619);
		this.tblCentro.TabIndex = 0;
		this.pnlCartao.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.pnlCartao.BackColor = System.Drawing.Color.White;
		this.pnlCartao.Controls.Add(this.lblAvisoAuditoria);
		this.pnlCartao.Controls.Add(this.lblErro);
		this.pnlCartao.Controls.Add(this.btnCancelar);
		this.pnlCartao.Controls.Add(this.btnAutenticar);
		this.pnlCartao.Controls.Add(this.pnlCampoPassword);
		this.pnlCartao.Controls.Add(this.lblPasswordCaption);
		this.pnlCartao.Controls.Add(this.txtUsername);
		this.pnlCartao.Controls.Add(this.lblUsernameCaption);
		this.pnlCartao.Controls.Add(this.pnlSessaoInfo);
		this.pnlCartao.Controls.Add(this.pnlFaixaModulo);
		this.pnlCartao.Controls.Add(this.lblSubTitulo);
		this.pnlCartao.Controls.Add(this.lblTitulo);
		this.pnlCartao.Location = new System.Drawing.Point(353, 59);
		this.pnlCartao.Name = "pnlCartao";
		this.pnlCartao.Padding = new System.Windows.Forms.Padding(2);
		this.pnlCartao.Size = new System.Drawing.Size(480, 500);
		this.pnlCartao.TabIndex = 0;
		this.lblAvisoAuditoria.Font = new System.Drawing.Font("Segoe UI", 7.8f);
		this.lblAvisoAuditoria.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblAvisoAuditoria.Location = new System.Drawing.Point(32, 392);
		this.lblAvisoAuditoria.Name = "lblAvisoAuditoria";
		this.lblAvisoAuditoria.Size = new System.Drawing.Size(416, 78);
		this.lblAvisoAuditoria.TabIndex = 0;
		this.lblAvisoAuditoria.Text = resources.GetString("lblAvisoAuditoria.Text");
		this.lblErro.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5f);
		this.lblErro.ForeColor = System.Drawing.Color.FromArgb(200, 50, 30);
		this.lblErro.Location = new System.Drawing.Point(32, 362);
		this.lblErro.Name = "lblErro";
		this.lblErro.Size = new System.Drawing.Size(416, 22);
		this.lblErro.TabIndex = 1;
		this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(233, 238, 244);
		this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnCancelar.FlatAppearance.BorderSize = 0;
		this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9f, System.Drawing.FontStyle.Bold);
		this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.btnCancelar.Location = new System.Drawing.Point(298, 312);
		this.btnCancelar.Name = "btnCancelar";
		this.btnCancelar.Size = new System.Drawing.Size(150, 42);
		this.btnCancelar.TabIndex = 3;
		this.btnCancelar.Text = "CANCELAR";
		this.btnCancelar.UseVisualStyleBackColor = false;
		this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
		this.btnAutenticar.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
		this.btnAutenticar.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnAutenticar.FlatAppearance.BorderSize = 0;
		this.btnAutenticar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnAutenticar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5f, System.Drawing.FontStyle.Bold);
		this.btnAutenticar.ForeColor = System.Drawing.Color.White;
		this.btnAutenticar.Location = new System.Drawing.Point(32, 312);
		this.btnAutenticar.Name = "btnAutenticar";
		this.btnAutenticar.Size = new System.Drawing.Size(256, 42);
		this.btnAutenticar.TabIndex = 2;
		this.btnAutenticar.Text = "CONFIRMAR AUTENTICAÇÃO";
		this.btnAutenticar.UseVisualStyleBackColor = false;
		this.btnAutenticar.Click += new System.EventHandler(this.btnAutenticar_Click);
		this.pnlCampoPassword.BackColor = System.Drawing.Color.White;
		this.pnlCampoPassword.Controls.Add(this.btnAlternarSenha);
		this.pnlCampoPassword.Controls.Add(this.txtPassword);
		this.pnlCampoPassword.Location = new System.Drawing.Point(32, 253);
		this.pnlCampoPassword.Name = "pnlCampoPassword";
		this.pnlCampoPassword.Size = new System.Drawing.Size(416, 38);
		this.pnlCampoPassword.TabIndex = 1;
		this.btnAlternarSenha.BackColor = System.Drawing.Color.Transparent;
		this.btnAlternarSenha.Cursor = System.Windows.Forms.Cursors.Hand;
		this.btnAlternarSenha.FlatAppearance.BorderSize = 0;
		this.btnAlternarSenha.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(232, 240, 250);
		this.btnAlternarSenha.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(240, 244, 252);
		this.btnAlternarSenha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnAlternarSenha.Location = new System.Drawing.Point(378, 4);
		this.btnAlternarSenha.Name = "btnAlternarSenha";
		this.btnAlternarSenha.Size = new System.Drawing.Size(32, 30);
		this.btnAlternarSenha.TabIndex = 1;
		this.btnAlternarSenha.TabStop = false;
		this.btnAlternarSenha.UseVisualStyleBackColor = false;
		this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5f);
		this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
		this.txtPassword.Location = new System.Drawing.Point(12, 9);
		this.txtPassword.Name = "txtPassword";
		this.txtPassword.PasswordChar = '●';
		this.txtPassword.Size = new System.Drawing.Size(362, 19);
		this.txtPassword.TabIndex = 0;
		this.lblPasswordCaption.AutoSize = true;
		this.lblPasswordCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9f);
		this.lblPasswordCaption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblPasswordCaption.Location = new System.Drawing.Point(32, 232);
		this.lblPasswordCaption.Name = "lblPasswordCaption";
		this.lblPasswordCaption.Size = new System.Drawing.Size(135, 15);
		this.lblPasswordCaption.TabIndex = 4;
		this.lblPasswordCaption.Text = "Confirmar palavra-passe";
		this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
		this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10f);
		this.txtUsername.Location = new System.Drawing.Point(32, 188);
		this.txtUsername.Name = "txtUsername";
		this.txtUsername.Size = new System.Drawing.Size(416, 18);
		this.txtUsername.TabIndex = 0;
		this.txtUsername.Visible = false;
		this.lblUsernameCaption.AutoSize = true;
		this.lblUsernameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9f);
		this.lblUsernameCaption.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblUsernameCaption.Location = new System.Drawing.Point(32, 168);
		this.lblUsernameCaption.Name = "lblUsernameCaption";
		this.lblUsernameCaption.Size = new System.Drawing.Size(58, 15);
		this.lblUsernameCaption.TabIndex = 5;
		this.lblUsernameCaption.Text = "Utilizador";
		this.lblUsernameCaption.Visible = false;
		this.pnlSessaoInfo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlSessaoInfo.Controls.Add(this.lblUtilizador);
		this.pnlSessaoInfo.Controls.Add(this.lblUtilizadorCaption);
		this.pnlSessaoInfo.Location = new System.Drawing.Point(32, 174);
		this.pnlSessaoInfo.Name = "pnlSessaoInfo";
		this.pnlSessaoInfo.Size = new System.Drawing.Size(416, 44);
		this.pnlSessaoInfo.TabIndex = 11;
		this.lblUtilizador.AutoSize = true;
		this.lblUtilizador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5f, System.Drawing.FontStyle.Bold);
		this.lblUtilizador.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
		this.lblUtilizador.Location = new System.Drawing.Point(154, 14);
		this.lblUtilizador.Name = "lblUtilizador";
		this.lblUtilizador.Size = new System.Drawing.Size(21, 17);
		this.lblUtilizador.TabIndex = 0;
		this.lblUtilizador.Text = "—";
		this.lblUtilizadorCaption.AutoSize = true;
		this.lblUtilizadorCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9f);
		this.lblUtilizadorCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblUtilizadorCaption.Location = new System.Drawing.Point(36, 14);
		this.lblUtilizadorCaption.Name = "lblUtilizadorCaption";
		this.lblUtilizadorCaption.Size = new System.Drawing.Size(90, 15);
		this.lblUtilizadorCaption.TabIndex = 1;
		this.lblUtilizadorCaption.Text = "Utilizador ativo:";
		this.pnlFaixaModulo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlFaixaModulo.Controls.Add(this.lblDescricao);
		this.pnlFaixaModulo.Controls.Add(this.lblModulo);
		this.pnlFaixaModulo.Location = new System.Drawing.Point(32, 84);
		this.pnlFaixaModulo.Name = "pnlFaixaModulo";
		this.pnlFaixaModulo.Size = new System.Drawing.Size(416, 78);
		this.pnlFaixaModulo.TabIndex = 10;
		this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		this.lblDescricao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblDescricao.Location = new System.Drawing.Point(14, 34);
		this.lblDescricao.Name = "lblDescricao";
		this.lblDescricao.Size = new System.Drawing.Size(388, 36);
		this.lblDescricao.TabIndex = 0;
		this.lblDescricao.Text = "Descrição do módulo";
		this.lblModulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11f, System.Drawing.FontStyle.Bold);
		this.lblModulo.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblModulo.Location = new System.Drawing.Point(14, 10);
		this.lblModulo.Name = "lblModulo";
		this.lblModulo.Size = new System.Drawing.Size(388, 22);
		this.lblModulo.TabIndex = 1;
		this.lblModulo.Text = "Módulo";
		this.lblSubTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8f, System.Drawing.FontStyle.Bold);
		this.lblSubTitulo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblSubTitulo.Location = new System.Drawing.Point(68, 56);
		this.lblSubTitulo.Name = "lblSubTitulo";
		this.lblSubTitulo.Size = new System.Drawing.Size(376, 16);
		this.lblSubTitulo.TabIndex = 12;
		this.lblSubTitulo.Text = "SEGUNDA AUTENTICAÇÃO — ACESSO AO MÓDULO";
		this.lblTitulo.AutoSize = true;
		this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18f, System.Drawing.FontStyle.Bold);
		this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.lblTitulo.Location = new System.Drawing.Point(68, 22);
		this.lblTitulo.Name = "lblTitulo";
		this.lblTitulo.Size = new System.Drawing.Size(157, 32);
		this.lblTitulo.TabIndex = 13;
		this.lblTitulo.Text = "Autenticação";
		this.pnlTopoBanner.BackColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.pnlTopoBanner.Controls.Add(this.lblTopoModo);
		this.pnlTopoBanner.Controls.Add(this.lblTopoSistema);
		this.pnlTopoBanner.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlTopoBanner.Location = new System.Drawing.Point(0, 0);
		this.pnlTopoBanner.Name = "pnlTopoBanner";
		this.pnlTopoBanner.Size = new System.Drawing.Size(1187, 44);
		this.pnlTopoBanner.TabIndex = 1;
		this.lblTopoModo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblTopoModo.AutoSize = true;
		this.lblTopoModo.Font = new System.Drawing.Font("Segoe UI Semibold", 9f);
		this.lblTopoModo.ForeColor = System.Drawing.Color.FromArgb(210, 230, 248);
		this.lblTopoModo.Location = new System.Drawing.Point(942, 14);
		this.lblTopoModo.Name = "lblTopoModo";
		this.lblTopoModo.Size = new System.Drawing.Size(185, 15);
		this.lblTopoModo.TabIndex = 0;
		this.lblTopoModo.Text = "VERIFICAÇÃO LOCAL DE SESSÃO";
		this.lblTopoSistema.AutoSize = true;
		this.lblTopoSistema.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5f, System.Drawing.FontStyle.Bold);
		this.lblTopoSistema.ForeColor = System.Drawing.Color.White;
		this.lblTopoSistema.Location = new System.Drawing.Point(20, 11);
		this.lblTopoSistema.Name = "lblTopoSistema";
		this.lblTopoSistema.Size = new System.Drawing.Size(267, 21);
		this.lblTopoSistema.TabIndex = 1;
		this.lblTopoSistema.Text = "SIBINAC — CONTROLO DE ACESSO";
		base.AcceptButton = this.btnAutenticar;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		base.ClientSize = new System.Drawing.Size(1187, 663);
		base.Controls.Add(this.tblCentro);
		base.Controls.Add(this.pnlTopoBanner);
		this.DoubleBuffered = true;
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.Name = "DesktopAutForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "SIBINAC — Autenticação";
		base.Load += new System.EventHandler(this.DesktopAutForm_Load);
		this.tblCentro.ResumeLayout(false);
		this.pnlCartao.ResumeLayout(false);
		this.pnlCartao.PerformLayout();
		this.pnlCampoPassword.ResumeLayout(false);
		this.pnlCampoPassword.PerformLayout();
		this.pnlSessaoInfo.ResumeLayout(false);
		this.pnlSessaoInfo.PerformLayout();
		this.pnlFaixaModulo.ResumeLayout(false);
		this.pnlTopoBanner.ResumeLayout(false);
		this.pnlTopoBanner.PerformLayout();
		base.ResumeLayout(false);
	}
}
