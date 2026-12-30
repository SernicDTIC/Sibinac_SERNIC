using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo;
using SibinacDesktop.Forms.AoVivo.FaceExpert;
using SibinacDesktop.Forms.AoVivo.MonitorizacaoTempoReal;
using SibinacDesktop.Forms.AoVivo.PaginaPrincipal;
using SibinacDesktop.Forms.Dashboard;
using SibinacDesktop.Forms.Gerenciador.ManutencaoDados;
using SibinacDesktop.Forms.Gerenciador.PaginaPrincipal;
using SibinacDesktop.Forms.Gerenciador.PreferenciasUsuario;
using SibinacDesktop.Forms.Gerenciador.VisualizadorCentral;
using SibinacDesktop.Forms.Latente;
using SibinacDesktop.Forms.Latente.CompararRegisto;
using SibinacDesktop.Forms.Latente.ManutencaoDados;
using SibinacDesktop.Forms.Latente.PaginaPrincipal;
using SibinacDesktop.Forms.Pessoa.CompararRegisto;
using SibinacDesktop.Forms.Pessoa.PaginaPrincipal;
using SibinacDesktop.Models;
using SibinacDesktop.Services;
using SIBINAC.Pericia;

namespace SibinacDesktop.Forms.Main;

public partial class SplashScreenModulo : Form
{
	private const int LarguraBarraMenu = 132;

	private readonly ModuloSistema _modulo;

	private readonly Usuario _utilizador;

	private readonly ServidoresLocais _servidoresLocais;

	private readonly Rectangle _areaModulo;

	private IContainer components;

	private Panel pnlBackground;

	private PictureBox picLogo;

	private Label lblMarcaSernic;

	private Label lblModuloInfo;

	private Label lblStatus;

	private Label lblComponenteDetalhe;

	private Panel pnlBarraInferior;

	private Label lblPercentual;

	private Panel pnlProgressoAzul;

	internal SplashScreenModulo(ModuloSistema modulo, Usuario utilizador, ServidoresLocais servidoresLocais)
	{
		_modulo = modulo;
		_utilizador = utilizador;
		_servidoresLocais = servidoresLocais ?? throw new ArgumentNullException(nameof(servidoresLocais));
		_areaModulo = CalcularAreaModulo();
		InitializeComponent();
		EstiloSibinac.AplicarBase(this);
		StartPosition = FormStartPosition.Manual;
		Location = new Point(
			_areaModulo.Left + Math.Max(0, (_areaModulo.Width - Width) / 2),
			_areaModulo.Top + Math.Max(0, (_areaModulo.Height - Height) / 2));
		AplicarIdentidadeVisual();
		Resize += (object s, EventArgs e) => AplicarLayoutCentral();
		ConfirmacaoFecho.Registar(this);
	}

	private void AplicarIdentidadeVisual()
	{
		BackColor = Paleta.FundoAvinado;
		pnlBackground.BackColor = Paleta.FundoAvinado;
		pnlBarraInferior.BackColor = Paleta.CastanhoPetroleo;
		pnlProgressoAzul.BackColor = Paleta.Vermelho;
		lblMarcaSernic.ForeColor = Paleta.Vermelho;
		lblModuloInfo.ForeColor = Paleta.Texto;
		lblStatus.ForeColor = Paleta.TextoSuave;
		lblComponenteDetalhe.ForeColor = Paleta.TextoSuave;
		picLogo.BackColor = Color.Transparent;
		AplicarLayoutCentral();
	}

	private void AplicarLayoutCentral()
	{
		if (pnlBackground == null || pnlBackground.Width <= 0 || pnlBackground.Height <= 0)
		{
			return;
		}
		int centroX = pnlBackground.Width / 2;
		int centroY = (pnlBackground.Height - pnlBarraInferior.Height) / 2;
		picLogo.Location = new Point(centroX - 210, centroY - 64);
		lblMarcaSernic.Location = new Point(centroX - 65, centroY - 62);
		lblModuloInfo.Location = new Point(centroX - 65, centroY + 20);
		lblStatus.Location = new Point(18, pnlBackground.Height - pnlBarraInferior.Height - 24);
		lblComponenteDetalhe.Location = new Point(
			Math.Max(18, pnlBackground.Width - lblComponenteDetalhe.Width - 18),
			pnlBackground.Height - pnlBarraInferior.Height - 24);
	}

	private static Rectangle CalcularAreaModulo()
	{
		return AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
	}

	private async void SplashScreenModulo_Load(object sender, EventArgs e)
	{
		Icon = CarregarIcone();
		ConfigurarTextos();
		Text = "SERNIC — " + _modulo.Titulo;
		await ExecutarSequenciaAsync();
	}

	private void ConfigurarTextos()
	{
		lblModuloInfo.Text = "SIBINAC — " + _modulo.Titulo + "\r\nOperador: " + (_utilizador?.NomeExibicao ?? "Aguardando sessão...");
		lblStatus.Text = "A preparar o módulo...";
		lblComponenteDetalhe.Text = "A inicializar componentes do módulo...";
		lblPercentual.Text = "0% completo";
	}

	private void PicLogo_Paint(object sender, PaintEventArgs e)
	{
	}

	private async Task ExecutarSequenciaAsync()
	{
		_ = 2;
		try
		{
			for (int i = 0; i <= 20; i++)
			{
				if (IsDisposed)
				{
					return;
				}
				int num = i * 100 / 20;
				pnlProgressoAzul.Width = pnlBarraInferior.Width * i / 20;
				lblPercentual.Text = num + "% completo";
				lblComponenteDetalhe.Text = ((i < 10) ? "A carregar recursos do módulo..." : "A validar permissões de acesso...");
				await Task.Delay(70);
			}
			using (DesktopAutForm aut = new DesktopAutForm(_modulo, _utilizador))
			{
				aut.ConfigurarArea(_areaModulo);
				aut.Show(this);
				await Task.Delay(50);
				await AguardarFechoAsync(aut);
				if (aut.DialogResult != DialogResult.OK)
				{
					FecharSemConfirmacao();
					return;
				}
			}
			Form form = CriarFormularioModulo(_modulo, _utilizador);
			form.WindowState = FormWindowState.Normal;
			form.StartPosition = FormStartPosition.Manual;
			form.Location = _areaModulo.Location;
			form.Size = _areaModulo.Size;
			form.MinimumSize = new Size(Math.Min(720, _areaModulo.Width), Math.Min(480, _areaModulo.Height));
			form.MaximumSize = _areaModulo.Size;
			ConfirmacaoFecho.Registar(form);
			form.FormClosed += (object s, FormClosedEventArgs e) =>
			{
				if (e.CloseReason == CloseReason.ApplicationExitCall ||
				    e.CloseReason == CloseReason.WindowsShutDown ||
				    e.CloseReason == CloseReason.FormOwnerClosing)
				{
					return;
				}

				MenuLateralForm menu = null;
				foreach (Form aberto in Application.OpenForms)
				{
					if (aberto is MenuLateralForm m && !m.IsDisposed)
					{
						menu = m;
						continue;
					}
					if (aberto == form || aberto.IsDisposed || !aberto.Visible)
					{
						continue;
					}
					if (aberto is FormBemVindo || aberto is FormProgressBar)
					{
						continue;
					}
					// Ainda existe outro formulário de módulo/splash aberto
					return;
				}

				if (menu != null && !menu.IsDisposed && menu.Visible)
				{
					FormBemVindo.Exibir(menu, _utilizador);
				}
			};
			form.Show();
			form.BringToFront();
			form.Activate();
			FormBemVindo.FecharTodos();
			FecharSemConfirmacao();
		}
		catch
		{
			try
			{
				FecharSemConfirmacao();
			}
			catch
			{
			}
		}
	}

	private void FecharSemConfirmacao()
	{
		ConfirmacaoFecho.IgnorarProximoFecho(this);
		Close();
	}

	private Form CriarFormularioModulo(ModuloSistema modulo, Usuario utilizador)
	{
		switch (modulo.Codigo)
		{
			// Sistema / Integrações
			case "SIS-INT-API":
				return new FormGestaoApi(_servidoresLocais);

			// Módulo Gerenciador
			case "GER-PAG-PRIN":
				return new FormPaginaPrincipalGerenciador(utilizador);
			case "GER-MAN-DADOS":
				return new FormManutencaoDadosGerenciador(utilizador);
			case "GER-VIS-CENT":
				return new FormVisualizadorCentral(utilizador);
			case "GER-PREF-USR":
				return new FormPreferenciasUsuario(utilizador);

			// Módulo Latente
			case "LAT-PAG-PRIN":
				return new FormPaginaPrincipalLatente(utilizador);
			case "LAT-MAN-DADOS":
				return new FormManutencaoDadosLatente(utilizador);
			case "LAT-COMP-REG":
				return new FormCompararRegistoLatente(utilizador);
			case "LAT-AQUIS-BOL":
				return new FormSelecaoWorkflow(modulo, utilizador);

			// Módulo Pessoa
			case "PES-PAG-PRIN":
				return new FormPaginaPrincipalPessoa(utilizador);
			case "PES-COMP-REG":
				return new FormCompararRegistoPessoa(utilizador);
			case "PES-PER-LAT":
			case "LAT-PER-ANA":
				PeritoDashboardForm dashboard = new PeritoDashboardForm(utilizador?.NomeExibicao ?? "Perito SIBINAC");
				dashboard.ConfigurarArea(AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea));
				return dashboard;

			// Módulo Ao Vivo
			case "VIVO-PAG-PRIN":
				return new FormPaginaPrincipalAoVivo(utilizador);
			case "VIVO-MONIT-TEMP":
				return new FormMonitorizacaoTempoReal(utilizador);
			case "VIVO-AQUIS-LIVE":
				return new FormDashboardAquisicao(utilizador?.NomeExibicao);
			case "VIVO-FACE-EXPERT":
				return new FormExpert(utilizador);
		}

		if (string.Equals(modulo.Titulo, "Aquisição ao Vivo", StringComparison.OrdinalIgnoreCase))
		{
			return new FormDashboardAquisicao(utilizador?.NomeExibicao);
		}
		return new FormPaginaPrincipal(modulo, utilizador, _servidoresLocais);
	}

	private static Task AguardarFechoAsync(Form form)
	{
		TaskCompletionSource<bool> tcs = new TaskCompletionSource<bool>();
		form.FormClosed += (object s, FormClosedEventArgs e) =>
		{
			tcs.TrySetResult(result: true);
		};
		return tcs.Task;
	}

	private static string CaminhoRecurso(string nome)
	{
		string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", nome);
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	private static Icon CarregarIcone()
	{
		string text = CaminhoRecurso("Icon.ico");
		if (text == null)
		{
			return SystemIcons.Application;
		}
		try
		{
			return new Icon(text);
		}
		catch
		{
			return SystemIcons.Application;
		}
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
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SibinacDesktop.Forms.Main.SplashScreenModulo));
		this.pnlBackground = new System.Windows.Forms.Panel();
		this.pnlBarraInferior = new System.Windows.Forms.Panel();
		this.pnlProgressoAzul = new System.Windows.Forms.Panel();
		this.lblPercentual = new System.Windows.Forms.Label();
		this.lblComponenteDetalhe = new System.Windows.Forms.Label();
		this.lblStatus = new System.Windows.Forms.Label();
		this.lblModuloInfo = new System.Windows.Forms.Label();
		this.lblMarcaSernic = new System.Windows.Forms.Label();
		this.picLogo = new System.Windows.Forms.PictureBox();
		this.pnlBackground.SuspendLayout();
		this.pnlBarraInferior.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLogo).BeginInit();
		base.SuspendLayout();
		this.pnlBackground.BackColor = System.Drawing.Color.White;
		this.pnlBackground.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlBackground.Controls.Add(this.pnlBarraInferior);
		this.pnlBackground.Controls.Add(this.lblComponenteDetalhe);
		this.pnlBackground.Controls.Add(this.lblStatus);
		this.pnlBackground.Controls.Add(this.lblModuloInfo);
		this.pnlBackground.Controls.Add(this.lblMarcaSernic);
		this.pnlBackground.Controls.Add(this.picLogo);
		this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlBackground.Location = new System.Drawing.Point(0, 0);
		this.pnlBackground.Name = "pnlBackground";
		this.pnlBackground.Size = new System.Drawing.Size(620, 340);
		this.pnlBackground.TabIndex = 0;
		this.pnlBarraInferior.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
		this.pnlBarraInferior.Controls.Add(this.pnlProgressoAzul);
		this.pnlBarraInferior.Controls.Add(this.lblPercentual);
		this.pnlBarraInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pnlBarraInferior.Location = new System.Drawing.Point(0, 286);
		this.pnlBarraInferior.Name = "pnlBarraInferior";
		this.pnlBarraInferior.Size = new System.Drawing.Size(618, 52);
		this.pnlBarraInferior.TabIndex = 5;
		this.pnlProgressoAzul.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
		this.pnlProgressoAzul.Location = new System.Drawing.Point(0, 24);
		this.pnlProgressoAzul.Name = "pnlProgressoAzul";
		this.pnlProgressoAzul.Size = new System.Drawing.Size(0, 28);
		this.pnlProgressoAzul.TabIndex = 1;
		this.lblPercentual.BackColor = System.Drawing.Color.Transparent;
		this.lblPercentual.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblPercentual.ForeColor = System.Drawing.Color.White;
		this.lblPercentual.Location = new System.Drawing.Point(0, 4);
		this.lblPercentual.Name = "lblPercentual";
		this.lblPercentual.Size = new System.Drawing.Size(618, 16);
		this.lblPercentual.TabIndex = 0;
		this.lblPercentual.Text = "0% completo";
		this.lblPercentual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblComponenteDetalhe.Font = new System.Drawing.Font("Consolas", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblComponenteDetalhe.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblComponenteDetalhe.Location = new System.Drawing.Point(115, 266);
		this.lblComponenteDetalhe.Name = "lblComponenteDetalhe";
		this.lblComponenteDetalhe.Size = new System.Drawing.Size(485, 15);
		this.lblComponenteDetalhe.TabIndex = 4;
		this.lblComponenteDetalhe.Text = "A inicializar bibliotecas e componentes...";
		this.lblComponenteDetalhe.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblStatus.Location = new System.Drawing.Point(16, 266);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(77, 15);
		this.lblStatus.TabIndex = 3;
		this.lblStatus.Text = "Executando...";
		this.lblModuloInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblModuloInfo.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblModuloInfo.Location = new System.Drawing.Point(236, 160);
		this.lblModuloInfo.Name = "lblModuloInfo";
		this.lblModuloInfo.Size = new System.Drawing.Size(370, 48);
		this.lblModuloInfo.TabIndex = 2;
		this.lblModuloInfo.Text = "SIBINAC — Carregamento de Módulo\r\nOperador: Aguardando sessão...";
		this.lblMarcaSernic.Font = new System.Drawing.Font("Segoe UI", 48f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblMarcaSernic.ForeColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.lblMarcaSernic.Location = new System.Drawing.Point(220, 71);
		this.lblMarcaSernic.Name = "lblMarcaSernic";
		this.lblMarcaSernic.Size = new System.Drawing.Size(375, 72);
		this.lblMarcaSernic.TabIndex = 1;
		this.lblMarcaSernic.Text = "SERNIC";
		this.lblMarcaSernic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.picLogo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.picLogo.Image = (System.Drawing.Image)resources.GetObject("picLogo.Image");
		this.picLogo.Location = new System.Drawing.Point(84, 76);
		this.picLogo.Name = "picLogo";
		this.picLogo.Size = new System.Drawing.Size(128, 128);
		this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.picLogo.TabIndex = 0;
		this.picLogo.TabStop = false;
		this.picLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.PicLogo_Paint);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(620, 340);
		base.Controls.Add(this.pnlBackground);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SplashScreenModulo";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SERNIC — Carregamento de Módulo";
		base.Load += new System.EventHandler(this.SplashScreenModulo_Load);
		this.pnlBackground.ResumeLayout(false);
		this.pnlBackground.PerformLayout();
		this.pnlBarraInferior.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.picLogo).EndInit();
		base.ResumeLayout(false);
	}
}
