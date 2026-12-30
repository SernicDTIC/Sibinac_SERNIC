using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Services;
using SIBINAC.Pericia;

namespace SibinacDesktop.Forms.Dashboard;

public partial class FormPaginaPrincipal : Form
{
	private enum NivelAcesso
	{
		Consulta = 1,
		Operador,
		Expert,
		Administrador,
		SuperAdmin
	}

	private sealed class Funcionalidade
	{
		public string Codigo;

		public string Area;

		public string Titulo;

		public string Descricao;

		public string Icone;

		public NivelAcesso NivelMinimo;
	}

	private static readonly Color CorFundo = Color.FromArgb(255, 248, 235);

	private static readonly Color CorTopo = Color.FromArgb(40, 25, 18);

	private static readonly Color CorAco = Color.FromArgb(196, 52, 14);

	private static readonly Color CorCiano = Color.FromArgb(112, 208, 240);

	private static readonly Color CorDourado = Color.FromArgb(233, 172, 0);

	private static readonly Color CorCartao = Color.White;

	private static readonly Color CorTextoFraco = Color.FromArgb(100, 116, 139);

	private readonly ModuloSistema _modulo;

	private readonly Usuario _utilizador;

	private readonly ServidoresLocais _servidoresLocais;

	private static readonly Funcionalidade[] Funcionalidades = new Funcionalidade[14]
	{
		new Funcionalidade
		{
			Codigo = "DASH-GERAL",
			Area = "",
			Titulo = "Dashboard Geral",
			Descricao = "Visão consolidada de indicadores e acesso rápido às áreas do SIBINAC.",
			Icone = "\ue80f",
			NivelMinimo = NivelAcesso.Consulta
		},
		new Funcionalidade
		{
			Codigo = "GER-PREF-USR",
			Area = "GER",
			Titulo = "Preferências do Usuário",
			Descricao = "Personalização de interface, atalhos e parâmetros individuais.",
			Icone = "\ue713",
			NivelMinimo = NivelAcesso.Consulta
		},
		new Funcionalidade
		{
			Codigo = "GER-VIS-CENT",
			Area = "",
			Titulo = "Visualizador Central",
			Descricao = "Consulta unificada de registos, boletins e evidências.",
			Icone = "\ue8a1",
			NivelMinimo = NivelAcesso.Operador
		},
		new Funcionalidade
		{
			Codigo = "GER-MAN-DADOS",
			Area = "GER",
			Titulo = "Manutenção de Dados",
			Descricao = "Gestão de tabelas, catálogos e dados mestres do sistema.",
			Icone = "\ue90f",
			NivelMinimo = NivelAcesso.Administrador
		},
		new Funcionalidade
		{
			Codigo = "GER-REL-ADM",
			Area = "GER",
			Titulo = "Relatórios e Auditoria",
			Descricao = "Relatórios operacionais, trilhos de auditoria e exportações.",
			Icone = "\ue9d9",
			NivelMinimo = NivelAcesso.Administrador
		},
		new Funcionalidade
		{
			Codigo = "GER-USR-ADM",
			Area = "GER",
			Titulo = "Gestão de Utilizadores",
			Descricao = "Criação, perfis, permissões e bloqueio de contas.",
			Icone = "\ue716",
			NivelMinimo = NivelAcesso.Administrador
		},
		new Funcionalidade
		{
			Codigo = "LAT-AQUIS-BOL",
			Area = "LAT",
			Titulo = "Aquisição de Boletim",
			Descricao = "Captura de impressões, segmentação e submissão de latentes.",
			Icone = "\ue896",
			NivelMinimo = NivelAcesso.Operador
		},
		new Funcionalidade
		{
			Codigo = "LAT-COMP-REG",
			Area = "LAT",
			Titulo = "Comparar Registo Latente",
			Descricao = "Comparação de impressões latentes contra bases seleccionadas.",
			Icone = "\ue8c8",
			NivelMinimo = NivelAcesso.Operador
		},
		new Funcionalidade
		{
			Codigo = "LAT-PER-ANA",
			Area = "LAT",
			Titulo = "Perito Latentes",
			Descricao = "Análise pericial, validação de qualidade e pareceres técnicos.",
			Icone = "\ue77b",
			NivelMinimo = NivelAcesso.Operador
		},
		new Funcionalidade
		{
			Codigo = "LAT-MAN-DADOS",
			Area = "LAT",
			Titulo = "Manutenção Latentes",
			Descricao = "Gestão de padrões, exclusões e qualidade de bases latentes.",
			Icone = "\ue90f",
			NivelMinimo = NivelAcesso.Administrador
		},
		new Funcionalidade
		{
			Codigo = "PES-PAG-PRIN",
			Area = "PES",
			Titulo = "Página Principal Pessoa",
			Descricao = "Contexto de trabalho para registos e dados de pessoas.",
			Icone = "\ue80f",
			NivelMinimo = NivelAcesso.Consulta
		},
		new Funcionalidade
		{
			Codigo = "PES-COMP-REG",
			Area = "PES",
			Titulo = "Comparar Registo Pessoa",
			Descricao = "Pesquisa e comparação de dados demográficos e biométricos.",
			Icone = "\ue8c8",
			NivelMinimo = NivelAcesso.Operador
		},
		new Funcionalidade
		{
			Codigo = "PES-MAN-DADOS",
			Area = "PES",
			Titulo = "Manutenção de Pessoas",
			Descricao = "Actualização de registos, infracções e dados associados.",
			Icone = "\ue90f",
			NivelMinimo = NivelAcesso.Expert
		},
		new Funcionalidade
		{
			Codigo = "SIS-INT-API",
			Area = "",
			Titulo = "Integrações e APIs",
			Descricao = "Conectores externos, sincronização e serviços do sistema.",
			Icone = "\ue943",
			NivelMinimo = NivelAcesso.SuperAdmin
		}
	};

	private Panel pnlHeader;

	private Label lblIcone;

	private Label lblTitulo;

	private Label lblSubtitulo;

	private Label lblSessao;

	private Panel pnlIndicadores;

	private FlowLayoutPanel flowIndicadores;

	private Panel pnlConteudo;

	private FlowLayoutPanel flowFuncionalidades;

	private Panel pnlRodape;

	private Label lblRodapeInfo;

	public FormPaginaPrincipal()
	{
		InitializeComponent();
		EstiloSibinac.AplicarBase(this);
	}

	internal FormPaginaPrincipal(ModuloSistema modulo, Usuario utilizador, ServidoresLocais servidoresLocais)
		: this()
	{
		_modulo = modulo;
		_utilizador = utilizador;
		_servidoresLocais = servidoresLocais;
	}

	public void ConfigurarArea(Rectangle area)
	{
		StartPosition = FormStartPosition.Manual;
		Location = area.Location;
		Size = area.Size;
		MinimumSize = new Size(720, 480);
	}

	private void FormPaginaPrincipal_Load(object sender, EventArgs e)
	{
		if (!DesignMode)
		{
			Text = "SIBINAC — Dashboard Geral";
			lblTitulo.Text = "DASHBOARD GERAL";
			lblSubtitulo.Text = _modulo?.Titulo ?? "Visão global do sistema";
			lblSessao.Text = "Sessão: " + (_utilizador?.NomeExibicao ?? "—") + " • " + (_utilizador?.Perfil ?? "Sem perfil");
			MontarIndicadores();
			MontarFuncionalidades();
			lblRodapeInfo.Text = "© 2026 SERNIC • SIBINAC • República de Moçambique";
		}
	}

	private void MontarIndicadores()
	{
		int num = Funcionalidades.Length;
		int num2 = 0;
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		Funcionalidade[] funcionalidades = Funcionalidades;
		foreach (Funcionalidade funcionalidade in funcionalidades)
		{
			if (TemAcesso(funcionalidade))
			{
				num2++;
				if (!string.IsNullOrWhiteSpace(funcionalidade.Area))
				{
					hashSet.Add(funcionalidade.Area);
				}
			}
		}
		AdicionarIndicador("Funcionalidades", num2 + " / " + num);
		AdicionarIndicador("Áreas com acesso", hashSet.Count.ToString());
		AdicionarIndicador("Nível", NomeNivel(NivelDoPerfil(_utilizador?.Perfil)));
	}

	private void AdicionarIndicador(string titulo, string valor)
	{
		Panel panel = new Panel
		{
			Width = 210,
			Height = 74,
			BackColor = CorCartao,
			Margin = new Padding(10, 8, 10, 8)
		};
		Label value = new Label
		{
			Text = valor,
			Font = new Font("Segoe UI Semibold", 18f, FontStyle.Bold),
			ForeColor = CorAco,
			AutoSize = true,
			Location = new Point(14, 10)
		};
		Label value2 = new Label
		{
			Text = titulo.ToUpperInvariant(),
			Font = new Font("Segoe UI", 8f, FontStyle.Bold),
			ForeColor = CorTextoFraco,
			AutoSize = true,
			Location = new Point(14, 44)
		};
		panel.Controls.Add(value);
		panel.Controls.Add(value2);
		flowIndicadores.Controls.Add(panel);
	}

	private void MontarFuncionalidades()
	{
		Funcionalidade[] funcionalidades = Funcionalidades;
		foreach (Funcionalidade f in funcionalidades)
		{
			if (TemAcesso(f))
			{
				flowFuncionalidades.Controls.Add(CriarCartaoFuncionalidade(f));
			}
		}
		if (flowFuncionalidades.Controls.Count == 0)
		{
			Label value = new Label
			{
				Text = "Não existem funcionalidades disponíveis para o nível de acesso actual.",
				Font = new Font("Segoe UI", 11f),
				ForeColor = CorTextoFraco,
				AutoSize = true,
				Margin = new Padding(12)
			};
			flowFuncionalidades.Controls.Add(value);
		}
	}

	private Control CriarCartaoFuncionalidade(Funcionalidade f)
	{
		Panel panel = new Panel
		{
			Width = 264,
			Height = 148,
			BackColor = CorCartao,
			Margin = new Padding(10),
			Cursor = Cursors.Hand,
			Tag = f
		};
		Panel pnlIcone = new Panel
		{
			Width = 44,
			Height = 44,
			BackColor = CorAco,
			Location = new Point(14, 14)
		};
		pnlIcone.Paint += (object s, PaintEventArgs e) =>
		{
			e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, pnlIcone.Width - 1, pnlIcone.Height - 1), 10))
			{
				using SolidBrush brush = new SolidBrush(CorAco);
				e.Graphics.FillPath(brush, path);
			}
			TextRenderer.DrawText(e.Graphics, f.Icone ?? "\ue80f", new Font("Segoe MDL2 Assets", 18f), pnlIcone.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
		};
		Label value = new Label
		{
			Text = f.Titulo,
			Font = new Font("Segoe UI Semibold", 10.5f, FontStyle.Bold),
			ForeColor = Color.FromArgb(30, 41, 59),
			AutoSize = true,
			Location = new Point(70, 16),
			MaximumSize = new Size(180, 0)
		};
		Label value2 = new Label
		{
			Text = NomeArea(f.Area),
			Font = new Font("Segoe UI", 8f, FontStyle.Bold),
			ForeColor = CorCiano,
			AutoSize = true,
			Location = new Point(70, 38)
		};
		Label value3 = new Label
		{
			Text = f.Descricao,
			Font = new Font("Segoe UI", 8.5f),
			ForeColor = CorTextoFraco,
			Location = new Point(14, 74),
			Size = new Size(236, 48)
		};
		Label value4 = new Label
		{
			Text = f.Codigo == "SIS-INT-API" ? "GERIR SERVIÇO" : "EM IMPLEMENTAÇÃO",
			Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
			ForeColor = f.Codigo == "SIS-INT-API" ? Paleta.Sucesso : CorDourado,
			AutoSize = true,
			Location = new Point(14, 126)
		};
		panel.Controls.Add(pnlIcone);
		panel.Controls.Add(value);
		panel.Controls.Add(value2);
		panel.Controls.Add(value3);
		panel.Controls.Add(value4);
		foreach (Control controlo in panel.Controls)
		{
			controlo.Click += CartaoFuncionalidade_Click;
		}
		panel.Click += CartaoFuncionalidade_Click;
		return panel;
	}

	private void CartaoFuncionalidade_Click(object sender, EventArgs e)
	{
		Control control = sender as Control;
		while (control != null && (!(control is Panel panel) || !(panel.Tag is Funcionalidade)))
		{
			control = control.Parent;
		}
		if (control is Panel panel2 && panel2.Tag is Funcionalidade funcionalidade)
		{
			if (funcionalidade.Codigo == "SIS-INT-API")
			{
				if (_servidoresLocais == null)
				{
					MessageBox.Show(this, "O gestor da API não está disponível nesta sessão.",
						"SIBINAC — Gestão da API", MessageBoxButtons.OK, MessageBoxIcon.Error);
					return;
				}

				using (FormGestaoApi gestaoApi = new FormGestaoApi(_servidoresLocais))
				{
					gestaoApi.ShowDialog(this);
				}
				return;
			}

			if (funcionalidade.Codigo == "LAT-PER-ANA")
			{
				using (PeritoDashboardForm dashboard = new PeritoDashboardForm(_utilizador?.NomeExibicao ?? "Perito SIBINAC"))
				{
					dashboard.ConfigurarArea(SibinacDesktop.Services.AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea));
					dashboard.ShowDialog(this);
				}
				return;
			}

			MessageBox.Show("Funcionalidade: " + funcionalidade.Titulo + "\r\nÁrea: " + NomeArea(funcionalidade.Area) + "\r\n\r\n" + funcionalidade.Descricao + "\r\n\r\nEsta funcionalidade está planeada para uma próxima iteração do SIBINAC.", "SIBINAC — Dashboard", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private bool TemAcesso(Funcionalidade f)
	{
		string perfil = _utilizador?.Perfil ?? "";
		NivelAcesso nivelAcesso = NivelDoPerfil(perfil);
		if (nivelAcesso < f.NivelMinimo)
		{
			return false;
		}
		if (nivelAcesso >= NivelAcesso.SuperAdmin)
		{
			return true;
		}
		if (f.NivelMinimo == NivelAcesso.Consulta || string.IsNullOrWhiteSpace(f.Area))
		{
			return nivelAcesso >= f.NivelMinimo;
		}
		if (!PerfilGenerico(perfil))
		{
			return AreaCombina(perfil, f.Area);
		}
		return true;
	}

	private static NivelAcesso NivelDoPerfil(string perfil)
	{
		return (NivelAcesso)Acesso.NivelDoPerfil(perfil);
	}

	private static bool PerfilGenerico(string perfil)
	{
		string text = (perfil ?? "").ToLowerInvariant();
		if (!text.Contains("operador") && !text.Contains("analista") && !text.Contains("tecnico"))
		{
			return text.Contains("especialista");
		}
		return true;
	}

	private static bool AreaCombina(string perfil, string area)
	{
		string text = (perfil ?? "").ToLowerInvariant();
		switch ((area ?? "").ToUpperInvariant())
		{
		case "GER":
			if (!text.Contains("gerenciador") && !text.Contains("gerente") && !text.Contains("administrador"))
			{
				return text.Contains("sistema");
			}
			return true;
		case "LAT":
			if (!text.Contains("latente") && !text.Contains("perito") && !text.Contains("biometr"))
			{
				return text.Contains("digital");
			}
			return true;
		case "PES":
			if (!text.Contains("pessoa") && !text.Contains("pessoas") && !text.Contains("registo") && !text.Contains("civil"))
			{
				return text.Contains("expert");
			}
			return true;
		default:
			return true;
		}
	}

	private static string NomeArea(string area)
	{
		return (area ?? "").ToUpperInvariant() switch
		{
			"GER" => "Gerenciador", 
			"LAT" => "Latente", 
			"PES" => "Pessoa", 
			_ => "Geral", 
		};
	}

	private static string NomeNivel(NivelAcesso nivel)
	{
		return Acesso.NomeNivel((int)nivel);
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

	private void InitializeComponentLegacy()
	{
		this.pnlHeader = new System.Windows.Forms.Panel();
		this.lblIcone = new System.Windows.Forms.Label();
		this.lblTitulo = new System.Windows.Forms.Label();
		this.lblSubtitulo = new System.Windows.Forms.Label();
		this.lblSessao = new System.Windows.Forms.Label();
		this.pnlIndicadores = new System.Windows.Forms.Panel();
		this.flowIndicadores = new System.Windows.Forms.FlowLayoutPanel();
		this.pnlConteudo = new System.Windows.Forms.Panel();
		this.flowFuncionalidades = new System.Windows.Forms.FlowLayoutPanel();
		this.pnlRodape = new System.Windows.Forms.Panel();
		this.lblRodapeInfo = new System.Windows.Forms.Label();
		this.pnlHeader.SuspendLayout();
		this.pnlIndicadores.SuspendLayout();
		this.pnlConteudo.SuspendLayout();
		this.pnlRodape.SuspendLayout();
		base.SuspendLayout();
		this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.pnlHeader.Controls.Add(this.lblIcone);
		this.pnlHeader.Controls.Add(this.lblTitulo);
		this.pnlHeader.Controls.Add(this.lblSubtitulo);
		this.pnlHeader.Controls.Add(this.lblSessao);
		this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlHeader.Location = new System.Drawing.Point(0, 0);
		this.pnlHeader.Name = "pnlHeader";
		this.pnlHeader.Size = new System.Drawing.Size(1180, 96);
		this.pnlHeader.TabIndex = 0;
		this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 26f);
		this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(212, 160, 23);
		this.lblIcone.Location = new System.Drawing.Point(24, 26);
		this.lblIcone.Name = "lblIcone";
		this.lblIcone.Size = new System.Drawing.Size(44, 44);
		this.lblIcone.TabIndex = 0;
		this.lblIcone.Text = "\ue80f";
		this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblTitulo.AutoSize = true;
		this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18f, System.Drawing.FontStyle.Bold);
		this.lblTitulo.ForeColor = System.Drawing.Color.White;
		this.lblTitulo.Location = new System.Drawing.Point(86, 22);
		this.lblTitulo.Name = "lblTitulo";
		this.lblTitulo.Size = new System.Drawing.Size(220, 32);
		this.lblTitulo.TabIndex = 1;
		this.lblTitulo.Text = "DASHBOARD GERAL";
		this.lblSubtitulo.AutoSize = true;
		this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(198, 212, 255);
		this.lblSubtitulo.Location = new System.Drawing.Point(88, 58);
		this.lblSubtitulo.Name = "lblSubtitulo";
		this.lblSubtitulo.Size = new System.Drawing.Size(180, 15);
		this.lblSubtitulo.TabIndex = 2;
		this.lblSubtitulo.Text = "Visão global do sistema";
		this.lblSessao.AutoSize = true;
		this.lblSessao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblSessao.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		this.lblSessao.ForeColor = System.Drawing.Color.FromArgb(198, 212, 255);
		this.lblSessao.Location = new System.Drawing.Point(880, 58);
		this.lblSessao.Name = "lblSessao";
		this.lblSessao.Size = new System.Drawing.Size(260, 15);
		this.lblSessao.TabIndex = 3;
		this.lblSessao.Text = "Sessão: — • Sem perfil";
		this.pnlIndicadores.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlIndicadores.Controls.Add(this.flowIndicadores);
		this.pnlIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlIndicadores.Location = new System.Drawing.Point(0, 96);
		this.pnlIndicadores.Name = "pnlIndicadores";
		this.pnlIndicadores.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
		this.pnlIndicadores.Size = new System.Drawing.Size(1180, 96);
		this.pnlIndicadores.TabIndex = 1;
		this.flowIndicadores.AutoScroll = false;
		this.flowIndicadores.BackColor = System.Drawing.Color.Transparent;
		this.flowIndicadores.Dock = System.Windows.Forms.DockStyle.Fill;
		this.flowIndicadores.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
		this.flowIndicadores.Location = new System.Drawing.Point(14, 8);
		this.flowIndicadores.Name = "flowIndicadores";
		this.flowIndicadores.Size = new System.Drawing.Size(1152, 80);
		this.flowIndicadores.TabIndex = 0;
		this.flowIndicadores.WrapContents = true;
		this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlConteudo.Controls.Add(this.flowFuncionalidades);
		this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlConteudo.Location = new System.Drawing.Point(0, 192);
		this.pnlConteudo.Name = "pnlConteudo";
		this.pnlConteudo.Padding = new System.Windows.Forms.Padding(18);
		this.pnlConteudo.Size = new System.Drawing.Size(1180, 494);
		this.pnlConteudo.TabIndex = 2;
		this.flowFuncionalidades.AutoScroll = true;
		this.flowFuncionalidades.BackColor = System.Drawing.Color.Transparent;
		this.flowFuncionalidades.Dock = System.Windows.Forms.DockStyle.Fill;
		this.flowFuncionalidades.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
		this.flowFuncionalidades.Location = new System.Drawing.Point(18, 18);
		this.flowFuncionalidades.Name = "flowFuncionalidades";
		this.flowFuncionalidades.Size = new System.Drawing.Size(1144, 458);
		this.flowFuncionalidades.TabIndex = 0;
		this.flowFuncionalidades.WrapContents = true;
		this.pnlRodape.BackColor = System.Drawing.Color.White;
		this.pnlRodape.Controls.Add(this.lblRodapeInfo);
		this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pnlRodape.Location = new System.Drawing.Point(0, 686);
		this.pnlRodape.Name = "pnlRodape";
		this.pnlRodape.Size = new System.Drawing.Size(1180, 34);
		this.pnlRodape.TabIndex = 3;
		this.lblRodapeInfo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblRodapeInfo.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.lblRodapeInfo.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblRodapeInfo.Name = "lblRodapeInfo";
		this.lblRodapeInfo.Size = new System.Drawing.Size(1180, 34);
		this.lblRodapeInfo.TabIndex = 0;
		this.lblRodapeInfo.Text = "© 2026 SERNIC • SIBINAC • República de Moçambique";
		this.lblRodapeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		base.ClientSize = new System.Drawing.Size(1180, 720);
		base.Controls.Add(this.pnlConteudo);
		base.Controls.Add(this.pnlRodape);
		base.Controls.Add(this.pnlIndicadores);
		base.Controls.Add(this.pnlHeader);
		this.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.MinimumSize = new System.Drawing.Size(720, 480);
		base.Name = "FormPaginaPrincipal";
		this.Text = "SIBINAC — Dashboard Geral";
		base.Load += new System.EventHandler(this.FormPaginaPrincipal_Load);
		this.pnlHeader.ResumeLayout(false);
		this.pnlHeader.PerformLayout();
		this.pnlIndicadores.ResumeLayout(false);
		this.pnlConteudo.ResumeLayout(false);
		this.pnlRodape.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
