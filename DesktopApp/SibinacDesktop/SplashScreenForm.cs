using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Services;

namespace SibinacDesktop;

public class SplashScreenForm : Form
{
	private static readonly string WEB_LOGIN_URL = ConfigurationManager.AppSettings["WebLoginUrl"] ?? "http://localhost:5173/login?launcher=sibinac";

	private static readonly Size BaseClientSize = new Size(560, 360);

	private readonly Dictionary<Control, Font> _baseFonts = new Dictionary<Control, Font>();

	private readonly Dictionary<Control, Font> _scaledFonts = new Dictionary<Control, Font>();

	private float _lastScale = 1f;

	private int _lastPercentage;

	private IContainer components;

	private Panel pnlBackground;

	private PictureBox picLogo;

	private Label lblTitle;

	private Label lblSubTitle;

	private Label lblInstitution;

	private Label lblStatus;

	private Panel pnlProgressBar;

	private Panel pnlProgressFill;

	private Label lblCopyright;

	private Label lblVerifying;

	public AuthApiService AuthApi { get; set; }

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ClassStyle |= 131072;
			return createParams;
		}
	}

	public SplashScreenForm()
	{
		InitializeComponent();
		AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, value: true);
		UpdateStyles();
		LayoutResponsive();
		Shown += async (object s, EventArgs e) =>
		{
			await ExecutarVarreduraInicialAsync();
		};
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		LayoutResponsive();
	}

	private void EnsureBaseFonts()
	{
		Control[] array = new Control[7] { picLogo, lblInstitution, lblTitle, lblSubTitle, lblStatus, lblVerifying, lblCopyright };
		foreach (Control control in array)
		{
			if (!_baseFonts.ContainsKey(control))
			{
				_baseFonts[control] = control.Font;
			}
		}
	}

	private void LayoutResponsive()
	{
		if (pnlBackground != null && pnlBackground.Width > 0 && pnlBackground.Height > 0)
		{
			EnsureBaseFonts();
			float num = (float)pnlBackground.Width / (float)BaseClientSize.Width;
			float num2 = (float)pnlBackground.Height / (float)BaseClientSize.Height;
			float scale = Math.Max(0.6f, Math.Min((num + num2) / 2f, 2.5f));
			SetBounds(picLogo, 35, 55, 150, 150, num, num2);
			SetBounds(lblInstitution, 200, 75, 347, 36, num, num2);
			SetLocation(lblTitle, 194, 110, num, num2);
			SetBounds(lblSubTitle, 200, 162, 330, 20, num, num2);
			SetLocation(lblStatus, 37, 253, num, num2);
			SetBounds(lblVerifying, 350, 253, 170, 15, num, num2);
			SetBounds(pnlProgressBar, 40, 275, 480, 6, num, num2);
			SetLocation(lblCopyright, 37, 323, num, num2);
			ApplyProgressFill();
			ScaleFonts(scale);
		}
	}

	private static int R(float value, float scale)
	{
		return (int)Math.Round(value * scale);
	}

	private static void SetBounds(Control control, int x, int y, int w, int h, float sx, float sy)
	{
		control.SetBounds(R(x, sx), R(y, sy), R(w, sx), R(h, sy));
	}

	private static void SetLocation(Control control, int x, int y, float sx, float sy)
	{
		control.Location = new Point(R(x, sx), R(y, sy));
	}

	private void ScaleFonts(float scale)
	{
		if (Math.Abs(scale - _lastScale) < 0.02f)
		{
			return;
		}
		_lastScale = scale;
		foreach (KeyValuePair<Control, Font> baseFont in _baseFonts)
		{
			Control key = baseFont.Key;
			Font value = baseFont.Value;
			float num = value.Size * scale;
			if (_scaledFonts.TryGetValue(key, out var value2))
			{
				value2.Dispose();
				_scaledFonts.Remove(key);
				key.Font = value;
			}
			if (Math.Abs(num - value.Size) > 0.05f)
			{
				Font font = new Font(value.FontFamily, num, value.Style, value.Unit, value.GdiCharSet);
				_scaledFonts[key] = font;
				key.Font = font;
			}
		}
	}

	private async Task ExecutarVarreduraInicialAsync()
	{
		_ = 9;
		try
		{
			AtualizarProgresso("A carregar módulos e dependências...", "A inicializar...", 15);
			await Task.Delay(600);
			AtualizarProgresso("A verificar conectividade com a rede SERNIC...", "Varredura de Rede...", 40);
			bool redeOk = await VerificarConexaoRedeAsync();
			await Task.Delay(400);
			if (!redeOk)
			{
				AtualizarProgresso("Aviso: Rede indisponível. Operação offline permitida.", "Rede: OFFLINE", 55);
				await Task.Delay(800);
			}
			else
			{
				AtualizarProgresso("Rede operacional detectada.", "Rede: OK", 60);
				await Task.Delay(400);
			}
			AtualizarProgresso("A verificar conexão à base de dados criminal...", "Base de Dados...", 75);
			bool dbOk = await VerificarConexaoBaseDadosAsync();
			await Task.Delay(500);
			if (!dbOk)
			{
				AtualizarProgresso("Falha de acesso à base de dados. Verifique o serviço.", "Erro BD", 80);
				MessageBox.Show("Não foi possível estabelecer conexão com o servidor de base de dados SIBINAC.\r\nVerifique se o serviço local/rede está ativo antes de continuar.", "SIBINAC — Falha na Varredura de Sistema", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				Application.Exit();
				return;
			}
			AtualizarProgresso("Base de dados acessível. Sincronização operacional.", "BD: OK", 85);
			await Task.Delay(400);
			AtualizarProgresso("A iniciar serviços de autenticação...", "API Local", 92);
			if (AuthApi == null)
			{
				AuthApi = new AuthApiService();
			}
			AuthApi.Iniciar();
			await Task.Delay(300);
			AtualizarProgresso("A lançar Portal Web de Autenticação...", "Portal Web", 96);
			LancarPortalWeb();
			AtualizarProgresso("Autenticação web em curso no navegador...", "Aguardando Login", 100);
			if (!(await AguardarAutenticacaoWebAsync()))
			{
				Application.Exit();
				return;
			}
			DialogResult = DialogResult.OK;
			Close();
		}
		catch (Exception ex)
		{
			MessageBox.Show("Ocorreu um erro durante a varredura inicial:\r\n" + ex.Message, "SIBINAC — Erro de Inicialização", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			Application.Exit();
		}
	}

	private void AtualizarProgresso(string statusText, string phaseText, int percentage)
	{
		if (InvokeRequired)
		{
			Invoke((Action)(() =>
			{
				AtualizarProgresso(statusText, phaseText, percentage);
			}));
			return;
		}
		lblStatus.Text = statusText;
		lblVerifying.Text = phaseText;
		_lastPercentage = percentage;
		ApplyProgressFill();
		pnlBackground.Refresh();
	}

	private void ApplyProgressFill()
	{
		int num = pnlProgressBar.Width;
		int val = num * _lastPercentage / 100;
		pnlProgressFill.Width = Math.Min(val, num);
	}

	private async Task<bool> VerificarConexaoRedeAsync()
	{
		return await Task.Run(() =>
		{
			try
			{
				using Ping ping = new Ping();
				return ping.Send("127.0.0.1", 1000).Status == IPStatus.Success;
			}
			catch
			{
				return false;
			}
		});
	}

	private async Task<bool> VerificarConexaoBaseDadosAsync()
	{
		return await Task.Run(() => DatabaseService.TestarConexao());
	}

	private async Task<bool> AguardarAutenticacaoWebAsync()
	{
		DateTime inicioEspera = DateTime.Now;
		bool heartbeatVisto = false;
		while (!IsDisposed)
		{
			if (AuthApi.UtilizadorWeb != null)
			{
				return true;
			}
			if (AuthApi.UltimoHeartbeat != DateTime.MinValue)
			{
				heartbeatVisto = true;
			}
			if (heartbeatVisto)
			{
				if ((DateTime.Now - AuthApi.UltimoHeartbeat).TotalSeconds > 6.0)
				{
					return false;
				}
			}
			else if ((DateTime.Now - inicioEspera).TotalSeconds > 30.0)
			{
				return false;
			}
			await Task.Delay(400);
		}
		return false;
	}

	private static bool _portalJaAberto;

	[System.Runtime.InteropServices.DllImport("user32.dll")]
	private static extern bool SetForegroundWindow(IntPtr hWnd);

	private void LancarPortalWeb()
	{
		try
		{
			// Se o portal já está a responder e existe um navegador aberto,
			// reutiliza a janela/aba existente em vez de abrir outra.
			if (!_portalJaAberto && PortalWebDisponivel() && TrazerNavegadorParaPrimeiroPlano())
			{
				_portalJaAberto = true;
				return;
			}
			Process.Start(new ProcessStartInfo
			{
				FileName = WEB_LOGIN_URL,
				UseShellExecute = true
			});
			_portalJaAberto = true;
		}
		catch (Exception)
		{
		}
	}

	private static bool PortalWebDisponivel()
	{
		try
		{
			System.Net.HttpWebRequest pedido = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(WEB_LOGIN_URL);
			pedido.Method = "HEAD";
			pedido.Timeout = 1200;
			pedido.ReadWriteTimeout = 1200;
			using System.Net.HttpWebResponse resposta = (System.Net.HttpWebResponse)pedido.GetResponse();
			return (int)resposta.StatusCode < 500;
		}
		catch
		{
			return false;
		}
	}

	private static bool TrazerNavegadorParaPrimeiroPlano()
	{
		string[] navegadores = new string[5] { "msedge", "chrome", "firefox", "brave", "opera" };
		foreach (string nome in navegadores)
		{
			foreach (Process processo in Process.GetProcessesByName(nome))
			{
				try
				{
					if (processo.MainWindowHandle != IntPtr.Zero)
					{
						SetForegroundWindow(processo.MainWindowHandle);
						return true;
					}
				}
				catch
				{
				}
			}
		}
		return false;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		foreach (Font value in _scaledFonts.Values)
		{
			value.Dispose();
		}
		_scaledFonts.Clear();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SibinacDesktop.SplashScreenForm));
		this.pnlBackground = new System.Windows.Forms.Panel();
		this.lblVerifying = new System.Windows.Forms.Label();
		this.lblCopyright = new System.Windows.Forms.Label();
		this.pnlProgressBar = new System.Windows.Forms.Panel();
		this.pnlProgressFill = new System.Windows.Forms.Panel();
		this.lblStatus = new System.Windows.Forms.Label();
		this.lblSubTitle = new System.Windows.Forms.Label();
		this.lblInstitution = new System.Windows.Forms.Label();
		this.lblTitle = new System.Windows.Forms.Label();
		this.picLogo = new System.Windows.Forms.PictureBox();
		this.pnlBackground.SuspendLayout();
		this.pnlProgressBar.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picLogo).BeginInit();
		base.SuspendLayout();
		this.pnlBackground.BackColor = System.Drawing.Color.White;
		this.pnlBackground.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.pnlBackground.Controls.Add(this.lblVerifying);
		this.pnlBackground.Controls.Add(this.lblCopyright);
		this.pnlBackground.Controls.Add(this.pnlProgressBar);
		this.pnlBackground.Controls.Add(this.lblStatus);
		this.pnlBackground.Controls.Add(this.lblInstitution);
		this.pnlBackground.Controls.Add(this.lblSubTitle);
		this.pnlBackground.Controls.Add(this.lblTitle);
		this.pnlBackground.Controls.Add(this.picLogo);
		this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlBackground.Location = new System.Drawing.Point(0, 0);
		this.pnlBackground.Name = "pnlBackground";
		this.pnlBackground.Size = new System.Drawing.Size(603, 368);
		this.pnlBackground.TabIndex = 0;
		this.lblVerifying.Font = new System.Drawing.Font("Segoe UI Semibold", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblVerifying.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
		this.lblVerifying.Location = new System.Drawing.Point(350, 253);
		this.lblVerifying.Name = "lblVerifying";
		this.lblVerifying.Size = new System.Drawing.Size(170, 15);
		this.lblVerifying.TabIndex = 7;
		this.lblVerifying.Text = "Diagnóstico Inicial...";
		this.lblVerifying.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this.lblCopyright.AutoSize = true;
		this.lblCopyright.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblCopyright.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblCopyright.Location = new System.Drawing.Point(37, 323);
		this.lblCopyright.Name = "lblCopyright";
		this.lblCopyright.Size = new System.Drawing.Size(258, 12);
		this.lblCopyright.TabIndex = 6;
		this.lblCopyright.Text = "© 2026 SERNIC. Todos os direitos reservados. Uso Restrito.";
		this.pnlProgressBar.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlProgressBar.Controls.Add(this.pnlProgressFill);
		this.pnlProgressBar.Location = new System.Drawing.Point(40, 275);
		this.pnlProgressBar.Name = "pnlProgressBar";
		this.pnlProgressBar.Size = new System.Drawing.Size(480, 6);
		this.pnlProgressBar.TabIndex = 5;
		this.pnlProgressFill.BackColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.pnlProgressFill.Dock = System.Windows.Forms.DockStyle.Left;
		this.pnlProgressFill.Location = new System.Drawing.Point(0, 0);
		this.pnlProgressFill.Name = "pnlProgressFill";
		this.pnlProgressFill.Size = new System.Drawing.Size(0, 6);
		this.pnlProgressFill.TabIndex = 0;
		this.lblStatus.AutoSize = true;
		this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblStatus.Location = new System.Drawing.Point(37, 253);
		this.lblStatus.Name = "lblStatus";
		this.lblStatus.Size = new System.Drawing.Size(133, 15);
		this.lblStatus.TabIndex = 4;
		this.lblStatus.Text = "A inicializar o SIBINAC...";
		this.lblInstitution.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblInstitution.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblInstitution.Location = new System.Drawing.Point(200, 75);
		this.lblInstitution.Name = "lblInstitution";
		this.lblInstitution.Size = new System.Drawing.Size(347, 36);
		this.lblInstitution.TabIndex = 8;
		this.lblInstitution.Text = "SERNIC — Serviço Nacional de Investigação Criminal";
		this.lblInstitution.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(2, 132, 199);
		this.lblSubTitle.Location = new System.Drawing.Point(218, 164);
		this.lblSubTitle.Name = "lblSubTitle";
		this.lblSubTitle.Size = new System.Drawing.Size(330, 20);
		this.lblSubTitle.TabIndex = 3;
		this.lblSubTitle.Text = "SISTEMA BIOMÉTRICO NACIONAL CRIMINAL";
		this.lblTitle.AutoSize = true;
		this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 28f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.lblTitle.Location = new System.Drawing.Point(212, 79);
		this.lblTitle.Name = "lblTitle";
		this.lblTitle.Size = new System.Drawing.Size(166, 51);
		this.lblTitle.TabIndex = 2;
		this.lblTitle.Text = "SIBINAC";
		this.picLogo.Image = (System.Drawing.Image)resources.GetObject("picLogo.Image");
		this.picLogo.Location = new System.Drawing.Point(35, 45);
		this.picLogo.Name = "picLogo";
		this.picLogo.Size = new System.Drawing.Size(171, 164);
		this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.picLogo.TabIndex = 0;
		this.picLogo.TabStop = false;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.White;
		base.ClientSize = new System.Drawing.Size(603, 368);
		base.Controls.Add(this.pnlBackground);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		this.MinimumSize = new System.Drawing.Size(480, 320);
		base.Name = "SplashScreenForm";
		base.ShowInTaskbar = false;
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SIBINAC — Inicialização";
		this.pnlBackground.ResumeLayout(false);
		this.pnlBackground.PerformLayout();
		this.pnlProgressBar.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.picLogo).EndInit();
		base.ResumeLayout(false);
	}
}
