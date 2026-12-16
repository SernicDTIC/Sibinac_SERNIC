using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Latente;

public partial class FormCapturaBoletim : Form
{
	private enum EtapaFluxo
	{
		AquisicaoEDemograficos,
		TratamentoESegmentacao,
		PesquisaESubmeter
	}

	private class RoiRegiao
	{
		public string Codigo;

		public RectangleF Area;

		public float Angulo;

		public bool Selecionada;
	}

	private class ZonaAmarelaRegiao
	{
		public string Codigo;

		public string PaiCodigo;

		public RectangleF Area;

		public float Angulo;

		public bool Selecionada;

		public bool AjustadaManualmente;
	}

	// Cores oficiais extraídas de «Sibinac logo.png».
	private static readonly Color CorSernicNavy = Paleta.CastanhoPetroleo;
	private static readonly Color CorSernicVermelho = Paleta.Vermelho;
	private static readonly Color CorSernicDourado = Paleta.Dourado;
	private static readonly Color CorSernicAzulClaro = Paleta.CianoLogo;
	private static readonly Color CorFundoBase = Paleta.FundoAvinado;
	private static readonly Color CorBordaSuave = Paleta.Borda;

	private static readonly Color CorObrigatorio = Color.FromArgb(255, 248, 196);
	private static readonly Color CorAdquirido = Color.FromArgb(224, 242, 254);
	private static readonly Color CorCarregando = Color.FromArgb(254, 243, 199);
	private static readonly Color CorPendente = Color.FromArgb(236, 239, 244);

	private readonly Usuario _utilizador;
	private readonly ContextMenuStrip _menuFonte;
	private readonly Dictionary<string, Image> _imagensPorSlot = new Dictionary<string, Image>();
	private readonly Dictionary<string, string> _metaPorSlot = new Dictionary<string, string>();
	private readonly ScannerService _scanner = new ScannerService();

	private string _fonteScannerNome;
	private EtapaFluxo _etapaAtual;
	private string _idRegisto = "1101-00-1332-04-00-2026";
	private string _fonteAtual = "IQS Scanner (CTRL+1)";
	private string _slotAtivo = "FormMz";
	private int _resolucaoPpi = 500;
	private bool _usarAdf;
	private bool _aAdquirir;
	private bool _cancelamentoPeloUtilizador;
	private bool _popupExibido;
	private bool _parametrosRecolhidos;
	private bool _mostrarDelimitadoresAmarelos;
	private Button _btnAlternarParametros;

	private const float TamanhoFonteBase = 7.5f;
	private const float EscalaMinima = 0.8f;
	private const float EscalaMaxima = 1f;
	private float _ultimaEscalaEsquerda = -1f;
	private float _ultimaEscalaCentro = -1f;
	private float _ultimaEscalaDireita = -1f;

	private SplitContainer _splitEsquerda;
	private SplitContainer _splitDireita;

	private Panel pnlTopoInstitucional;
	private Panel pnlFaixaSernic;
	private PictureBox picLogoSernic;
	private Label lblTopoTitulo;
	private Label lblTopoSubtitulo;
	private Label lblTopoFluxo;
	private Label lblTopoRegisto;

	private readonly List<RoiRegiao> _rois = new List<RoiRegiao>();
	private readonly List<ZonaAmarelaRegiao> _zonasAmarelas = new List<ZonaAmarelaRegiao>();

	private RoiRegiao _roiArrastando;
	private ZonaAmarelaRegiao _zonaAmarelaArrastando;
	private int _modoToque;
	private int _handleAtivo = -1;
	private float _anguloArrasto;
	private bool _roisAjustados;
	private Point _pontoArrastoInicial;
	private RectangleF _areaArrastoInicial;

	private int _zoomPct = 100;
	private float _panX;
	private float _panY;
	private bool _panAtivo;
	private Point _pontoPan;
	private bool _zoomSync;
	private bool _zonasInvalidas = true;
	private Image _imagemZonas;
	private Image _imagemVista;

	private static readonly string[] Nacionalidades = new string[251]
	{
		"Afeganistão", "África do Sul", "Albânia", "Alemanha", "Andorra", "Angola", "Anguila", "Antártica", "Antígua e Barbuda", "Arábia Saudita",
		"Argélia", "Argentina", "Arménia", "Aruba", "Austrália", "Áustria", "Azerbaijão", "Bahamas", "Bangladexe", "Barbados",
		"Barém", "Bélgica", "Belize", "Benim", "Bermudas", "Bielorrússia", "Bolívia", "Bonaire, Sint Eustáquio e Saba", "Bósnia e Herzegovina", "Botsuana",
		"Brasil", "Brunei", "Bulgária", "Burkina Faso", "Burundi", "Butão", "Cabo Verde", "Camarões", "Camboja", "Canadá",
		"Catar", "Cazaquistão", "Chade", "Chile", "China", "Chipre", "Colômbia", "Comores", "Congo", "Coreia do Norte",
		"Coreia do Sul", "Costa do Marfim", "Costa Rica", "Croácia", "Cuba", "Curaçao", "Dinamarca", "Djibouti", "Dominica", "Egito",
		"El Salvador", "Emiratos Árabes Unidos", "Equador", "Eritreia", "Eslováquia", "Eslovénia", "Espanha", "Essuatíni", "Estónia", "Estados Unidos",
		"Etiópia", "Fiji", "Filipinas", "Finlândia", "França", "Gabão", "Gâmbia", "Gana", "Geórgia", "Gibraltar",
		"Granada", "Grécia", "Gronelândia", "Guadalupe", "Guam", "Guatemala", "Guernsey", "Guiné", "Guiné-Bissau", "Guiné Equatorial",
		"Guiana", "Guiana Francesa", "Haiti", "Honduras", "Hong Kong", "Hungria", "Iémen", "Ilha de Man", "Ilha Bouvet", "Ilha Christmas",
		"Ilhas Aland", "Ilhas Cocos", "Ilhas Cook", "Ilhas Cayman", "Ilhas Falkland", "Ilhas Faroé", "Ilhas Geórgia do Sul e Sandwich do Sul", "Ilhas Heard e McDonald", "Ilhas Marshall", "Ilhas Menores Distantes dos Estados Unidos",
		"Ilhas Norfolk", "Ilhas Pitcairn", "Ilhas Turcas e Caicos", "Ilhas Virgens Americanas", "Ilhas Virgens Britânicas", "Ilhas Marianas do Norte", "Índia", "Indonésia", "Irão", "Iraque",
		"Irlanda", "Islândia", "Israel", "Itália", "Jamaica", "Japão", "Jersey", "Jordânia", "Kiribati", "Kosovo",
		"Kuwait", "Laos", "Lesoto", "Letónia", "Líbano", "Libéria", "Líbia", "Listenstaine", "Lituânia", "Luxemburgo",
		"Macau", "Macedónia do Norte", "Madagáscar", "Malásia", "Malavi", "Maldivas", "Mali", "Malta", "Marrocos", "Martinica",
		"Maurícia", "Mauritânia", "Mayotte", "México", "Micronésia", "Mianmar", "Moçambique", "Moldávia", "Mónaco", "Mongólia",
		"Montenegro", "Montserrat", "Namíbia", "Nauru", "Nepal", "Nicarágua", "Níger", "Nigéria", "Niue", "Noruega",
		"Nova Caledónia", "Nova Zelândia", "Omã", "Países Baixos", "Palau", "Paquistão", "Panamá", "Papua-Nova Guiné", "Paraguai", "Peru",
		"Pitcairn", "Polónia", "Polinésia Francesa", "Porto Rico", "Portugal", "Quénia", "Quirguistão", "Reino Unido", "República Centro-Africana", "República Checa",
		"República Democrática do Congo", "República Dominicana", "Reunião", "Roménia", "Ruanda", "Rússia", "Saara Ocidental", "Estado da Palestina", "Saint-Martin (França)", "Saint-Pierre e Miquelão",
		"Salomão", "Samoa", "Samoa Americana", "Santa Helena", "Santa Lúcia", "São Bartolomeu", "São Cristóvão e Neves", "São Marinho", "São Tomé e Príncipe", "São Vicente e Granadinas",
		"Seicheles", "Senegal", "Serra Leoa", "Sérvia", "Sint Maarten", "Singapura", "Síria", "Somália", "Sri Lanka", "Sudão",
		"Sudão do Sul", "Suécia", "Suíça", "Suriname", "Svalbard e Jan Mayen", "Tailândia", "Taiwan", "Tajiquistão", "Tanzânia", "Terras Austrais e Antárticas Francesas",
		"Território Britânico do Oceano Índico", "Timor-Leste", "Togo", "Tonga", "Tokelau", "Trindade e Tobago", "Tunísia", "Turquia", "Turquemenistão", "Tuvalu",
		"Ucrânia", "Uganda", "Uruguai", "Usbequistão", "Vanuatu", "Vaticano", "Venezuela", "Vietname", "Wallis e Futuna", "Zâmbia",
		"Zimbabwe"
	};

	public FormCapturaBoletim()
	{
		InitializeComponent();
		AplicarIdentidadeVisualSernic();
		EstiloSibinac.AplicarBase(this);
		TornarPaineisRedimensionaveis();
		PrepararEscalaResponsiva();
		PopularNacionalidades();
		_menuFonte = CriarMenuFonte();
		_scanner.DigitalizacaoConcluida += Scanner_DigitalizacaoConcluida;
		_scanner.EstadoAlterado += Scanner_EstadoAlterado;
		_scanner.ImagemEmProcessamento += Scanner_ImagemEmProcessamento;
		FormClosed += (object s, FormClosedEventArgs e) =>
		{
			_scanner.Dispose();
		};
		ConfirmacaoFecho.Registar(this);
		picImagemBoletim.MouseDown += PicImagemBoletim_MouseDown;
		picImagemBoletim.MouseMove += PicImagemBoletim_MouseMove;
		picImagemBoletim.MouseUp += PicImagemBoletim_MouseUp;
		picImagemBoletim.MouseWheel += PicImagemBoletim_MouseWheel;
		ConfigurarPainelParametros();
		EstilizarControlesCaptura();
	}

	public FormCapturaBoletim(Usuario utilizador)
		: this()
	{
		_utilizador = utilizador;
	}

	private void AplicarIdentidadeVisualSernic()
	{
		BackColor = CorFundoBase;
		pnlEsquerda.BackColor = CorFundoBase;
		pnlCentro.BackColor = CorFundoBase;
		pnlDireita.BackColor = CorFundoBase;
		pnlTratamentoEsquerda.BackColor = CorFundoBase;
		pnlRodapeDireita.BackColor = CorFundoBase;
		pnlRodapeCentro.BackColor = CorFundoBase;

		// Cabeçalho institucional SERNIC / SIBINAC com espaço reservado para o logotipo oficial
		pnlTopoInstitucional = new Panel
		{
			Dock = DockStyle.Top,
			Height = 56,
			BackColor = CorSernicNavy,
			Padding = new Padding(10, 0, 12, 0)
		};

		pnlFaixaSernic = new Panel
		{
			Dock = DockStyle.Bottom,
			Height = 4,
			BackColor = CorSernicVermelho
		};
		pnlFaixaSernic.Paint += (object s, PaintEventArgs e) =>
		{
			int w = pnlFaixaSernic.Width;
			using SolidBrush bVermelho = new SolidBrush(CorSernicVermelho);
			using SolidBrush bDourado = new SolidBrush(CorSernicDourado);
			using SolidBrush bAzul = new SolidBrush(CorSernicAzulClaro);
			e.Graphics.FillRectangle(bVermelho, 0, 0, (int)(w * 0.65f), 4);
			e.Graphics.FillRectangle(bDourado, (int)(w * 0.65f), 0, (int)(w * 0.25f), 4);
			e.Graphics.FillRectangle(bAzul, (int)(w * 0.90f), 0, w - (int)(w * 0.90f), 4);
		};

		// Espaço dedicado ao logotipo oficial do SERNIC (carrega automaticamente se existir na pasta do executável ou mostra emblema vetorial)
		picLogoSernic = new PictureBox
		{
			Name = "picLogoSernic",
			Size = new Size(42, 42),
			Location = new Point(10, 5),
			SizeMode = PictureBoxSizeMode.Zoom,
			BackColor = Color.Transparent,
			Cursor = Cursors.Hand
		};
		TentarCarregarLogotipoSernic();
		picLogoSernic.Paint += PicLogoSernic_Paint;

		lblTopoTitulo = new Label
		{
			Name = "lblTopoTitulo",
			AutoSize = true,
			Font = new Font("Segoe UI", 9.8f, FontStyle.Bold),
			ForeColor = Color.White,
			Location = new Point(60, 7),
			Text = "SERNIC • SIBINAC — Captura e Segmentação Biométrica"
		};

		lblTopoSubtitulo = new Label
		{
			Name = "lblTopoSubtitulo",
			AutoSize = true,
			Font = new Font("Segoe UI", 7.4f, FontStyle.Regular),
			ForeColor = Color.FromArgb(245, 208, 118),
			Location = new Point(61, 27),
			Text = "SERVIÇO NACIONAL DE INVESTIGAÇÃO CRIMINAL • REPÚBLICA DE MOÇAMBIQUE"
		};

		lblTopoFluxo = new Label
		{
			Name = "lblTopoFluxo",
			AutoSize = false,
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Font = new Font("Segoe UI", 8f, FontStyle.Bold),
			ForeColor = Color.White,
			TextAlign = ContentAlignment.MiddleRight,
			Size = new Size(430, 20),
			Location = new Point(Math.Max(460, ClientSize.Width - 444), 6),
			Text = "① Aquisição & Demográficos  ▸  ② Segmentação & Tratamento  ▸  ③ Pesquisa & Submeter"
		};

		lblTopoRegisto = new Label
		{
			Name = "lblTopoRegisto",
			AutoSize = false,
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Font = new Font("Segoe UI", 8f, FontStyle.Bold),
			ForeColor = Color.FromArgb(186, 230, 253),
			TextAlign = ContentAlignment.MiddleRight,
			Size = new Size(340, 20),
			Location = new Point(Math.Max(550, ClientSize.Width - 354), 27),
			Text = "Etapa 1/3  |  Registo ID: " + _idRegisto
		};

		pnlTopoInstitucional.Controls.Add(picLogoSernic);
		pnlTopoInstitucional.Controls.Add(lblTopoTitulo);
		pnlTopoInstitucional.Controls.Add(lblTopoSubtitulo);
		pnlTopoInstitucional.Controls.Add(lblTopoFluxo);
		pnlTopoInstitucional.Controls.Add(lblTopoRegisto);
		pnlTopoInstitucional.Controls.Add(pnlFaixaSernic);
		Controls.Add(pnlTopoInstitucional);

		// Estilização dos botões principais com paleta institucional
		EstilizarBotaoPrimario(btnSeguinte, CorSernicVermelho, Color.White);
		EstilizarBotaoSecundario(btnVoltar);
		EstilizarBotaoSecundario(btnCancelarInferior);
		EstilizarBotaoPrimario(btnIniciarAquisicao, CorSernicNavy, Color.White);
		EstilizarBotaoPrimario(btnAdquirir, CorSernicAzulClaro, Color.White);
		EstilizarBotaoSecundario(btnReaquisicao);
		EstilizarBotaoPrimario(btnEditarImagemBoletim, CorSernicNavy, Color.White);
		EstilizarBotaoSecundario(btnReajustarAutomatico);

		btnFonteScanner.BackColor = Color.FromArgb(238, 242, 247);
		btnFonteScanner.ForeColor = CorSernicNavy;
		btnFonteScanner.FlatAppearance.BorderColor = CorBordaSuave;

		EstilizarGroupBox(pnlParametrosAquisicao);
		EstilizarGroupBox(pnlControloAquisicao);
		EstilizarGroupBox(pnlImagensAdquiridas);
		EstilizarGroupBox(grpControloGrupo);
		EstilizarGroupBox(grpIsencoes);
		EstilizarGroupBox(grpMostrarZonas);
		EstilizarGroupBox(grpDadosDemograficos);
		EstilizarGroupBox(grpParametrosPesquisa);
		EstilizarGroupBox(grpResumoPericia);
		EstilizarGroupBox(grpResumoSegmentacao);
		EstilizarGroupBox(grpImagem);
		EstilizarGroupBox(grpNavegador);
		EstilizarGroupBox(grpZoom);

		lblFonteDesc.ForeColor = CorSernicNavy;
		lblBoletimDesc.ForeColor = CorSernicNavy;
		lblControloSub.ForeColor = CorSernicNavy;
		lblParametrosInfo.ForeColor = CorSernicVermelho;
	}

	private void ConfigurarPainelParametros()
	{
		_btnAlternarParametros = new Button
		{
			Text = "▲",
			FlatStyle = FlatStyle.Flat,
			FlatAppearance = { BorderSize = 0 },
			BackColor = Paleta.Dourado,
			ForeColor = Paleta.CastanhoPetroleo,
			Font = new Font("Segoe UI", 10f, FontStyle.Bold),
			Size = new Size(34, 26),
			Location = new Point(pnlParametrosAquisicao.Width - 42, 7),
			Anchor = AnchorStyles.Top | AnchorStyles.Right,
			Cursor = Cursors.Hand,
			TextAlign = ContentAlignment.MiddleCenter
		};
		_btnAlternarParametros.Click += BtnAlternarParametros_Click;
		pnlParametrosAquisicao.Controls.Add(_btnAlternarParametros);
		_btnAlternarParametros.BringToFront();
		pnlEsquerda.AutoScroll = true;
	}

	private void BtnAlternarParametros_Click(object sender, EventArgs e)
	{
		_parametrosRecolhidos = !_parametrosRecolhidos;
		pnlParametrosAquisicao.Height = _parametrosRecolhidos ? 34 : 294;
		_btnAlternarParametros.Text = _parametrosRecolhidos ? "▼" : "▲";
		_btnAlternarParametros.Location = new Point(pnlParametrosAquisicao.Width - 42, 7);
		AtualizarEstadoParametros();
	}

	private void AtualizarEstadoParametros()
	{
		if (_btnAlternarParametros == null) return;
		foreach (Control controlo in pnlParametrosAquisicao.Controls)
		{
			if (!ReferenceEquals(controlo, _btnAlternarParametros))
				controlo.Visible = !_parametrosRecolhidos;
		}
		_btnAlternarParametros.Visible = true;
	}

	private void EstilizarControlesCaptura()
	{
		foreach (Control controlo in Controls)
		{
			EstilizarControlesCapturaRecursivo(controlo);
		}
	}

	private static void EstilizarControlesCapturaRecursivo(Control controlo)
	{
		if (controlo is ComboBox combo)
		{
			combo.FlatStyle = FlatStyle.Flat;
			combo.BackColor = Color.White;
			combo.ForeColor = Paleta.Texto;
			combo.Font = new Font("Segoe UI", 8.5f);
			combo.DropDownHeight = 180;
			combo.Height = Math.Max(combo.Height, 24);
		}
		else if (controlo is GroupBox grupo)
		{
			grupo.ForeColor = Paleta.Texto;
			grupo.BackColor = Paleta.Cartao;
		}
		else if (controlo is Panel painel)
		{
			painel.BorderStyle = BorderStyle.None;
		}

		foreach (Control filho in controlo.Controls)
			EstilizarControlesCapturaRecursivo(filho);
	}

	private void TentarCarregarLogotipoSernic()
	{
		try
		{
			string baseDir = AppDomain.CurrentDomain.BaseDirectory;
			string[] candidatos = new string[]
			{
				Path.Combine(baseDir, "sernic_logo.png"),
				Path.Combine(baseDir, "logo_sernic.png"),
				Path.Combine(baseDir, "Assets", "sernic_logo.png"),
				Path.Combine(baseDir, "Resources", "sernic_logo.png"),
				Path.Combine(baseDir, "Resources", "Sibinac logo.png"),
				Path.Combine(baseDir, "Resources", "Sibinac.png")
			};
			foreach (string caminho in candidatos)
			{
				if (File.Exists(caminho))
				{
					picLogoSernic.Image = Image.FromFile(caminho);
					break;
				}
			}
		}
		catch
		{
		}
	}

	private void PicLogoSernic_Paint(object sender, PaintEventArgs e)
	{
		if (picLogoSernic.Image != null)
		{
			return;
		}
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;
		Rectangle rect = new Rectangle(2, 2, picLogoSernic.Width - 5, picLogoSernic.Height - 5);
		using SolidBrush bFundo = new SolidBrush(Color.FromArgb(24, 38, 64));
		using Pen pDourado = new Pen(CorSernicDourado, 2f);
		using Pen pVermelho = new Pen(CorSernicVermelho, 1.6f);
		using Font fSigla = new Font("Segoe UI", 6.8f, FontStyle.Bold);
		using SolidBrush bTexto = new SolidBrush(Color.White);
		g.FillEllipse(bFundo, rect);
		g.DrawEllipse(pDourado, rect);
		Rectangle inner = new Rectangle(6, 6, picLogoSernic.Width - 13, picLogoSernic.Height - 13);
		g.DrawEllipse(pVermelho, inner);
		StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
		g.DrawString("SERNIC", fSigla, bTexto, rect, sf);
	}

	private static void EstilizarGroupBox(GroupBox grp)
	{
		if (grp != null)
		{
			grp.BackColor = Color.White;
			grp.ForeColor = CorSernicNavy;
		}
	}

	private static void EstilizarBotaoPrimario(Button btn, Color fundo, Color texto)
	{
		if (btn == null) return;
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 0;
		btn.BackColor = fundo;
		btn.ForeColor = texto;
		btn.Cursor = Cursors.Hand;
	}

	private static void EstilizarBotaoSecundario(Button btn)
	{
		if (btn == null) return;
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderColor = CorBordaSuave;
		btn.FlatAppearance.BorderSize = 1;
		btn.BackColor = Color.White;
		btn.ForeColor = CorSernicNavy;
		btn.Cursor = Cursors.Hand;
	}

	public void ConfigurarArea(Rectangle area)
	{
		StartPosition = FormStartPosition.Manual;
		Location = area.Location;
		MinimumSize = new Size(Math.Min(640, area.Width), Math.Min(360, area.Height));
		Size = area.Size;
		MaximumSize = area.Size;
		PerformLayout();
		AjustarSplitters();
		AtualizarEscalaResponsiva();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		AjustarSplitters();
		AtualizarEscalaResponsiva();
	}

	private ContextMenuStrip CriarMenuFonte()
	{
		ContextMenuStrip contextMenuStrip = new ContextMenuStrip();
		ToolStripMenuItem scanners = new ToolStripMenuItem("Scanners");
		scanners.DropDownOpening += (object s, EventArgs e) =>
		{
			PopularFontesScanner(scanners.DropDownItems);
		};
		contextMenuStrip.Items.Add(scanners);
		contextMenuStrip.Items.Add(new ToolStripSeparator());
		contextMenuStrip.Items.Add("Importar uma imagem de um boletim digitalizado (CTRL+C)", null, (object s, EventArgs e) =>
		{
			ImportarImagemBoletim();
		});
		contextMenuStrip.Items.Add("Importar imagens individuais de impressões digitais (CTRL+P)", null, (object s, EventArgs e) =>
		{
			ImportarImpressoesIndividuais();
		});
		contextMenuStrip.Items.Add("Importar um ficheiro NIST (CTRL+N)", null, (object s, EventArgs e) =>
		{
			ImportarFicheiroNist();
		});
		return contextMenuStrip;
	}

	private void PopularFontesScanner(ToolStripItemCollection itens)
	{
		while (itens.Count > 0)
		{
			itens.RemoveAt(0);
		}
		try
		{
			IReadOnlyList<string> readOnlyList = _scanner.ListarFontes();
			if (readOnlyList.Count == 0)
			{
				ToolStripMenuItem value = new ToolStripMenuItem("(sem scanners TWAIN)")
				{
					Enabled = false
				};
				itens.Add(value);
				return;
			}
			foreach (string item in readOnlyList)
			{
				string nomeFonte = item;
				ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(nomeFonte);
				toolStripMenuItem.Click += (object s, EventArgs e) =>
				{
					SelecionarFonteScanner(nomeFonte);
				};
				itens.Add(toolStripMenuItem);
			}
			itens.Add(new ToolStripSeparator());
			ToolStripMenuItem toolStripMenuItem2 = new ToolStripMenuItem("Automático (predefinido)");
			toolStripMenuItem2.Click += (object s, EventArgs e) =>
			{
				SelecionarFonteScanner(null);
			};
			itens.Add(toolStripMenuItem2);
		}
		catch (Exception ex)
		{
			itens.Add(new ToolStripMenuItem("(erro ao listar scanners)")
			{
				Enabled = false
			});
			itens.Add(new ToolStripMenuItem(ex.Message)
			{
				Enabled = false
			});
		}
	}

	private void SelecionarFonteScanner(string nomeFonte)
	{
		_fonteScannerNome = nomeFonte;
		_fonteAtual = (string.IsNullOrWhiteSpace(nomeFonte) ? "Scanner TWAIN (automático)" : nomeFonte);
		btnFonteScanner.Text = _fonteAtual + " ▾";
		lblFonteDesc.Text = "▾ Fonte (" + _fonteAtual + ")\r\nSelecionar a fonte ou importar ficheiro.";
	}

	private void FormCapturaBoletim_Load(object sender, EventArgs e)
	{
		if (!DesignMode)
		{
			MarcarCamposObrigatorios();
			ConfigurarValoresPadrao();
			AplicarEtapa(EtapaFluxo.AquisicaoEDemograficos);
			AtualizarCabecalho();
			AtualizarContadorImagens();
			AtualizarResumoParametros();
			AtualizarEscalaResponsiva();
			Shown += FormCapturaBoletim_Shown;
		}
	}

	private void FormCapturaBoletim_Shown(object sender, EventArgs e)
	{
		Shown -= FormCapturaBoletim_Shown;
		if (!_popupExibido)
		{
			_popupExibido = true;
			AbrirPopupIntroduzirId();
		}
	}

	private void AbrirPopupIntroduzirId()
	{
		using FormIntroduzirId formIntroduzirId = new FormIntroduzirId(_idRegisto);
		if (formIntroduzirId.ShowDialog(this) == DialogResult.OK)
		{
			_idRegisto = formIntroduzirId.NumeroRegisto;
			txtNumeroRegisto.Text = _idRegisto;
			AtualizarCabecalho();
			TentarCarregarRegistoExistente();
		}
	}

	private void MarcarCamposObrigatorios()
	{
		cmbTipoRegisto.BackColor = CorObrigatorio;
		txtNumeroRegisto.BackColor = CorObrigatorio;
		txtNomeCompleto.BackColor = CorObrigatorio;
		cmbSexo.BackColor = CorObrigatorio;
		clbInfracoes.BackColor = CorObrigatorio;
		cmbAdicionarUlf.BackColor = CorObrigatorio;
	}

	private void ConfigurarValoresPadrao()
	{
		if (cmbBoletim.Items.Count > 0 && cmbBoletim.SelectedIndex < 0)
		{
			cmbBoletim.SelectedIndex = 0;
		}
		if (cmbImpressoes.Items.Count > 0 && cmbImpressoes.SelectedIndex < 0)
		{
			cmbImpressoes.SelectedIndex = 0;
		}
		if (cmbProcurado.Items.Count > 0 && cmbProcurado.SelectedIndex < 0)
		{
			cmbProcurado.SelectedIndex = 0;
		}
		if (cmbIsencoes.Items.Count > 0 && cmbIsencoes.SelectedIndex < 0)
		{
			cmbIsencoes.SelectedIndex = 0;
		}
		if (cmbAdicionarUlf.Items.Count > 0 && cmbAdicionarUlf.SelectedIndex < 0)
		{
			cmbAdicionarUlf.SelectedIndex = 0;
		}
		if (clbBasesPesquisa.Items.Count > 2)
		{
			clbBasesPesquisa.SetItemChecked(0, value: true);
			clbBasesPesquisa.SetItemChecked(2, value: true);
		}
		chkMostrarZonasDedos.Checked = true;
		chkMostrarDelimitadoresAzuis.Checked = true;
		rdoResolucao500.Checked = true;
		chkUsarAdf.Checked = false;
		txtNumeroRegisto.Text = _idRegisto;
	}

	private void AplicarEtapa(EtapaFluxo etapa)
	{
		_etapaAtual = etapa;
		bool isEtapa1 = etapa == EtapaFluxo.AquisicaoEDemograficos;
		bool isEtapa2 = etapa == EtapaFluxo.TratamentoESegmentacao;
		bool isEtapa3 = etapa == EtapaFluxo.PesquisaESubmeter;

		pnlParametrosAquisicao.Visible = isEtapa1;
		pnlControloAquisicao.Visible = isEtapa1;
		pnlImagensAdquiridas.Visible = isEtapa1;
		pnlTratamentoEsquerda.Visible = isEtapa2;
		pnlTratamentoEsquerda.Dock = isEtapa2 ? DockStyle.Fill : DockStyle.Top;

		grpDadosDemograficos.Visible = isEtapa1;
		pnlFerramentasDireita.Visible = isEtapa2;
		pnlPesquisaDireita.Visible = isEtapa3;
		AtualizarEstadoParametros();

		if (_splitEsquerda != null)
		{
			_splitEsquerda.Panel1Collapsed = isEtapa3;
		}

		if (isEtapa2)
		{
			pnlTratamentoEsquerda.BringToFront();
			pnlTratamentoEsquerda.Focus();
		}

		btnVoltar.Text = (isEtapa1 ? "Fechar" : "Voltar");
		btnSeguinte.Text = (isEtapa3 ? "Submeter" : "Seguinte");
		btnSeguinte.BackColor = (isEtapa3 ? CorSernicDourado : CorSernicVermelho);
		btnSeguinte.ForeColor = (isEtapa3 ? CorSernicNavy : Color.White);

		if (isEtapa3)
		{
			AtualizarResumoSubmissaoPericial();
		}

		AtualizarCabecalho();
		picImagemBoletim.Invalidate();
		AtualizarEscalaResponsiva();
	}

	private void AtualizarResumoSubmissaoPericial()
	{
		if (lblResumoPericiaTexto == null)
		{
			return;
		}
		InicializarRois();
		GarantirRoisAjustados();
		GarantirZonasInteresse();

		lblResumoPericiaTexto.Text =
			"Pacote pronto para classificação de qualidade pela Perícia Criminal:\r\n\r\n" +
			$"• Registo ID: {_idRegisto}\r\n" +
			$"• Resolução de Captura: {_resolucaoPpi} PPI ({(_usarAdf ? "ADF Ativo" : "Mesa Plana / Manual")})\r\n" +
			$"• Impressões Digitais (Delimitadores Amarelos): {_zonasAmarelas.Count} recortes individuais\r\n" +
			$"• Blocos / Campos (Delimitadores Azuis): {_rois.Count} regiões\r\n" +
			$"• Documentos Scaneados Integrais: {_imagensPorSlot.Count} folha(s)\r\n\r\n" +
			"Após aprovação da qualidade pelo Perito, o registo é gravado na Base de Dados AFIS para pesquisas e comparações futuras.";
	}

	private void AtualizarCabecalho()
	{
		string text = _utilizador?.NomeExibicao ?? "Utilizador";
		string text2 = _utilizador?.Perfil ?? "Sem Perfil";
		Text = "SIBINAC - Captura de boletim -- Usuário Actual: " + text + "@" + text2 + " / Registo, ID: " + _idRegisto;
		if (lblTopoRegisto != null)
		{
			string nomeEtapa = _etapaAtual switch
			{
				EtapaFluxo.AquisicaoEDemograficos => "Etapa 1/3: Aquisição",
				EtapaFluxo.TratamentoESegmentacao => "Etapa 2/3: Segmentação",
				_ => "Etapa 3/3: Submissão Pericial"
			};
			lblTopoRegisto.Text = nomeEtapa + "  |  ID: " + _idRegisto;
		}
		if (lblTopoFluxo != null)
		{
			lblTopoFluxo.Text = _etapaAtual switch
			{
				EtapaFluxo.AquisicaoEDemograficos => "【① Aquisição】  ▸  ② Segmentação  ▸  ③ Pesquisa & Submeter",
				EtapaFluxo.TratamentoESegmentacao => "① Aquisição  ▸  【② Segmentação】  ▸  ③ Pesquisa & Submeter",
				_ => "① Aquisição  ▸  ② Segmentação  ▸  【③ Pesquisa & Submeter】"
			};
		}
	}

	private void ParametrosScanner_Changed(object sender, EventArgs e)
	{
		_resolucaoPpi = rdoResolucao1000.Checked ? 1000 : 500;
		_usarAdf = chkUsarAdf.Checked;
		AtualizarResumoParametros();
	}

	private void AtualizarResumoParametros()
	{
		string text = cmbBoletim.SelectedItem?.ToString() ?? "Cartão MZ";
		string text2 = cmbImpressoes.SelectedItem?.ToString() ?? "Somente dedos";
		lblBoletimDesc.Text = "▾ Boletim (" + text + ", " + text2 + ")\r\nSelecionar o formato e impressões.";
		string estadoAdf = _usarAdf ? "ADF Ativo" : "ADF Desativado";
		lblParametrosInfo.Text = $"▾ Parâmetros ({_resolucaoPpi} PPI, {estadoAdf})";
		AtualizarContadorImagens();
	}

	private void AtualizarContadorImagens()
	{
		int num = (string.Equals(cmbImpressoes.SelectedItem?.ToString(), "Dedos/Palmas", StringComparison.OrdinalIgnoreCase) ? 5 : 4);
		int count = _imagensPorSlot.Count;
		pnlImagensAdquiridas.Text = $"Imagens adquiridas ({count} de {num})";
	}

	private void BtnFonteScanner_Click(object sender, EventArgs e)
	{
		_menuFonte.Show(btnFonteScanner, new Point(0, btnFonteScanner.Height));
	}

	private void CmbBoletim_SelectedIndexChanged(object sender, EventArgs e)
	{
		AtualizarResumoParametros();
	}

	private void CmbImpressoes_SelectedIndexChanged(object sender, EventArgs e)
	{
		AtualizarResumoParametros();
	}

	private void BtnIniciarAquisicao_Click(object sender, EventArgs e)
	{
		if (!_aAdquirir)
		{
			IniciarAquisicaoScanner();
			return;
		}
		_cancelamentoPeloUtilizador = true;
		_scanner.Cancelar();
		PararAquisicao();
	}

	private void BtnAdquirir_Click(object sender, EventArgs e)
	{
		if (!_aAdquirir)
		{
			IniciarAquisicaoScanner();
		}
	}

	private void IniciarAquisicaoScanner()
	{
		try
		{
			_aAdquirir = true;
			_cancelamentoPeloUtilizador = false;
			btnIniciarAquisicao.Text = "Parar";
			btnIniciarAquisicao.BackColor = CorSernicVermelho;
			btnIniciarAquisicao.ForeColor = Color.White;
			prgAquisicao.Visible = true;
			prgAquisicao.Style = ProgressBarStyle.Marquee;
			lblControloSub.Text = $"A digitalizar a {_resolucaoPpi} PPI...";
			DefinirEstadoSlot(_slotAtivo, "A carregar...", CorCarregando, "----", "----");
			_scanner.IniciarAquisicao(_fonteScannerNome, Handle);
		}
		catch (Exception ex)
		{
			PararAquisicao();
			MessageBox.Show(this, "Não foi possível iniciar a aquisição do scanner.\n\n" + ex.Message, "Aquisição", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}
	}

	private void Scanner_EstadoAlterado(string estado)
	{
		if (!IsDisposed && !Disposing)
		{
			lblControloSub.Text = estado;
		}
	}

		private void Scanner_ImagemEmProcessamento(Image imagem)
		{
			if (IsDisposed || Disposing || imagem == null) return;
			if (InvokeRequired)
			{
				BeginInvoke(new Action<Image>(Scanner_ImagemEmProcessamento), imagem);
				return;
			}

			Image anterior = picImagemBoletim.Image;
			Image anteriorNavegador = picNavegador.Image;
			picImagemBoletim.Image = (Image)imagem.Clone();
			picNavegador.Image = (Image)imagem.Clone();
			lblImagemMeta.Text = $"A processar: {imagem.Width} x {imagem.Height}px";
			AtualizarDelimitadoresAposImagem();
			if (anterior != null && !ReferenceEquals(anterior, imagem))
				anterior.Dispose();
			if (anteriorNavegador != null && !ReferenceEquals(anteriorNavegador, anterior))
				anteriorNavegador.Dispose();
			imagem.Dispose();
			picImagemBoletim.Invalidate();
		}

		private void AtualizarDelimitadoresAposImagem()
		{
			if (picImagemBoletim.Image == null) return;
			_rois.Clear();
			_zonasAmarelas.Clear();
			_zonasDetetadasDetalhe = null;
			_roisAjustados = false;
			_zonasInvalidas = true;
			InicializarRois();
			GarantirRoisAjustados();
			picImagemBoletim.Invalidate();
		}

	private void Scanner_DigitalizacaoConcluida(ResultadoDigitalizacao resultado)
	{
		if (!IsDisposed && !Disposing)
		{
			PararAquisicao();
			lblControloSub.Text = "Controlo e Monitorização\r\nControlar e monitorizar o processo de aquisição.";
			if (resultado.Imagem != null)
			{
				Image imagem = resultado.Imagem;
				string tamanho = $"{imagem.Width} x {imagem.Height}";
				string resolucao = (string.IsNullOrWhiteSpace(resultado.Resolucao) ? $"{_resolucaoPpi} ppi" : resultado.Resolucao);
				ConcluirAquisicaoSlot(_slotAtivo, imagem, tamanho, resolucao);
			}
			else if (!string.IsNullOrWhiteSpace(resultado.Erro) && !_cancelamentoPeloUtilizador)
			{
				MessageBox.Show(this, resultado.Erro, "Aquisição", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}
	}

	private void PararAquisicao()
	{
		_aAdquirir = false;
		tmrAquisicao.Stop();
		btnIniciarAquisicao.Text = "Iniciar aquisição";
		EstilizarBotaoPrimario(btnIniciarAquisicao, CorSernicNavy, Color.White);
		prgAquisicao.Visible = false;
		prgAquisicao.Style = ProgressBarStyle.Blocks;
		prgAquisicao.Value = 0;
	}

	private void TmrAquisicao_Tick(object sender, EventArgs e)
	{
		PararAquisicao();
	}

	private void BtnReaquisicao_Click(object sender, EventArgs e)
	{
		_imagensPorSlot.Remove(_slotAtivo);
		_metaPorSlot.Remove(_slotAtivo);
		DefinirEstadoSlot(_slotAtivo, "Não adquirido", CorPendente, "----", "----");
		picImagemBoletim.Image = null;
		picNavegador.Image = null;
		lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
		AtualizarContadorImagens();
		picImagemBoletim.Invalidate();
	}

	private void ConcluirAquisicaoSlot(string slot, Image imagem, string tamanho, string resolucao)
	{
		_imagensPorSlot[slot] = imagem;
		_metaPorSlot[slot] = "Tamanho: " + tamanho + "   |   Resolução: " + resolucao;
		DefinirEstadoSlot(slot, "Adquirido", CorAdquirido, resolucao, tamanho);
		MostrarImagemSlot(slot);
		AtualizarContadorImagens();
	}

	private void DefinirEstadoSlot(string slot, string estado, Color cor, string resolucao, string tamanho)
	{
		Label label = ObterLabelSlot(slot);
		string text = ObterTituloSlot(slot);
		label.BackColor = cor;
		label.ForeColor = CorSernicNavy;
		label.Text = text + "\r\n" + estado + "\r\nResolução: " + resolucao + "\r\nTamanho: " + tamanho;
	}

	private void MostrarImagemSlot(string slot)
	{
		_slotAtivo = slot;
		grpImagem.Text = ObterTituloSlot(slot);
		if (_imagensPorSlot.TryGetValue(slot, out var value))
		{
			picImagemBoletim.Image = value;
			picNavegador.Image = value;
			lblImagemMeta.Text = _metaPorSlot[slot];
			AtualizarDelimitadoresAposImagem();
		}
		else
		{
			picImagemBoletim.Image = null;
			picNavegador.Image = null;
			lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
		}
		AtualizarDestaqueSlotAtivo();
		picImagemBoletim.Invalidate();
	}

	private void AtualizarDestaqueSlotAtivo()
	{
		string[] slots = new string[] { "FormMz", "Foto", "Foto1", "Foto2" };
		foreach (string s in slots)
		{
			Label lbl = ObterLabelSlot(s);
			bool adquirido = _imagensPorSlot.ContainsKey(s);
			if (s == _slotAtivo)
			{
				lbl.BackColor = CorSernicNavy;
				lbl.ForeColor = Color.White;
			}
			else
			{
				lbl.BackColor = adquirido ? CorAdquirido : CorPendente;
				lbl.ForeColor = CorSernicNavy;
			}
		}
	}

	private Label ObterLabelSlot(string slot)
	{
		return slot switch
		{
			"Foto" => lblItemFoto,
			"Foto1" => lblItemFoto1,
			"Foto2" => lblItemFoto2,
			_ => lblItemFormMz,
		};
	}

	private static string ObterTituloSlot(string slot)
	{
		return slot switch
		{
			"Foto" => "Cartão de Foto - Frente",
			"Foto1" => "Cartão de Foto 1 - Frente",
			"Foto2" => "Cartão de Foto 2 - Frente",
			_ => "Formulário de Dados MZ - Frente",
		};
	}

	private void LblItemFormMz_Click(object sender, EventArgs e)
	{
		MostrarImagemSlot("FormMz");
	}

	private void LblItemFoto_Click(object sender, EventArgs e)
	{
		MostrarImagemSlot("Foto");
	}

	private void LblItemFoto1_Click(object sender, EventArgs e)
	{
		MostrarImagemSlot("Foto1");
	}

	private void LblItemFoto2_Click(object sender, EventArgs e)
	{
		MostrarImagemSlot("Foto2");
	}

	private void ChkSelecionarLinha_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSelecionarLinha.Checked)
		{
			foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
			{
				if (za.Codigo.StartsWith("R", StringComparison.OrdinalIgnoreCase) && !za.Codigo.Contains("-S"))
				{
					za.Selecionada = true;
				}
			}
		}
		else if (!chkSelecionarTudo.Checked)
		{
			DesmarcarTodasSelecoes();
		}
		picImagemBoletim.Invalidate();
	}

	private void ChkSelecionarTudo_CheckedChanged(object sender, EventArgs e)
	{
		bool sel = chkSelecionarTudo.Checked;
		foreach (RoiRegiao r in _rois)
		{
			r.Selecionada = sel;
		}
		foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
		{
			za.Selecionada = sel;
		}
		picImagemBoletim.Invalidate();
	}

	private void ChkMostrarZonasDedos_CheckedChanged(object sender, EventArgs e)
	{
		picImagemBoletim.Invalidate();
	}

	private void BtnReajustarAutomatico_Click(object sender, EventArgs e)
	{
		_rois.Clear();
		_zonasAmarelas.Clear();
		_zonasDetetadasDetalhe = null;
		_roisAjustados = false;
		_zonasInvalidas = true;
		_roisAjustados = false;
		picImagemBoletim.Invalidate();
	}

	private void BtnEditarImagemBoletim_Click(object sender, EventArgs e)
	{
		Image imgAtual = picImagemBoletim.Image;
		if (imgAtual == null && !_imagensPorSlot.TryGetValue(_slotAtivo, out imgAtual))
		{
			MessageBox.Show(this, "Importe ou digitalize primeiro o boletim para abrir o estúdio de aprimoramento.", "SERNIC / SIBINAC", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		AbrirPopupImportarEEditarBoletim(
			imgAtual,
			_slotAtivo == "Foto" ? imgAtual : (_imagensPorSlot.TryGetValue("Foto", out Image f) ? f : null),
			iniciarDiretoNoEditor: true,
			slotDestino: _slotAtivo);
	}

	private void BtnTabFotos_Click(object sender, EventArgs e)
	{
		btnTabFotos.BackColor = CorSernicNavy;
		btnTabFotos.ForeColor = Color.White;
		btnFerramentasEdicao.BackColor = CorPendente;
		btnFerramentasEdicao.ForeColor = CorSernicNavy;
		lblSemFotoSelecionada.Text = (_imagensPorSlot.ContainsKey("Foto") ? "Foto do boletim disponível" : "Nenhuma foto selecionada");
	}

	private void BtnFerramentasEdicao_Click(object sender, EventArgs e)
	{
		btnFerramentasEdicao.BackColor = CorSernicNavy;
		btnFerramentasEdicao.ForeColor = Color.White;
		btnTabFotos.BackColor = CorPendente;
		btnTabFotos.ForeColor = CorSernicNavy;
		lblSemFotoSelecionada.Text = "Arraste ou redimensione qualquer caixa amarela ou azul sobre o boletim.";
		BtnEditarImagemBoletim_Click(sender, e);
	}

	private void PicImagemBoletim_Paint(object sender, PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		Image image = picImagemBoletim.Image;
		if (image != null && !ReferenceEquals(image, _imagemVista))
		{
			_imagemVista = image;
			_zoomPct = 100;
			_panX = 0f;
			_panY = 0f;
			_roisAjustados = false;
			_zonasInvalidas = true;
			if (trkZoom != null && trkZoom.Value != 100)
			{
				_zoomSync = true;
				trkZoom.Value = 100;
				numZoom.Value = 100;
				_zoomSync = false;
			}
			lblZoomModo.Text = "100%";
		}
		graphics.Clear(picImagemBoletim.BackColor);
		if (image == null)
		{
			return;
		}
		RectangleF rectangleF = RectImagemCliente();
		if (rectangleF.IsEmpty)
		{
			return;
		}
		graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
		graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
		graphics.DrawImage(image, rectangleF);

		bool exibirAzuis = _rois.Count > 0 && chkMostrarDelimitadoresAzuis.Checked;
		bool exibirAmarelos = _mostrarDelimitadoresAmarelos &&
			(_etapaAtual == EtapaFluxo.TratamentoESegmentacao ||
			 _etapaAtual == EtapaFluxo.PesquisaESubmeter);
		if (exibirAzuis || exibirAmarelos)
		{
			DesenharRois(graphics, rectangleF, exibirAmarelos);
		}
	}

	private RectangleF RectImagemCliente()
	{
		Image image = picImagemBoletim.Image;
		float width = picImagemBoletim.ClientSize.Width;
		float height = picImagemBoletim.ClientSize.Height;
		if (image == null || image.Width <= 0 || image.Height <= 0 || width <= 0f || height <= 0f)
		{
			return RectangleF.Empty;
		}
		float num = Math.Min(width / (float)image.Width, height / (float)image.Height);
		float num2 = num * ((float)_zoomPct / 100f);
		float num3 = (float)image.Width * num2;
		float num4 = (float)image.Height * num2;
		return new RectangleF((width - num3) / 2f + _panX, (height - num4) / 2f + _panY, num3, num4);
	}

	private RectangleF NormalizadoParaCliente(RectangleF zona)
	{
		RectangleF rectangleF = RectImagemCliente();
		if (rectangleF.IsEmpty)
		{
			return RectangleF.Empty;
		}
		return new RectangleF(rectangleF.X + zona.X * rectangleF.Width, rectangleF.Y + zona.Y * rectangleF.Height, zona.Width * rectangleF.Width, zona.Height * rectangleF.Height);
	}

	private bool ImagemZoomada()
	{
		RectangleF rectangleF = RectImagemCliente();
		return !rectangleF.IsEmpty && (rectangleF.Width > (float)picImagemBoletim.ClientSize.Width + 1f || rectangleF.Height > (float)picImagemBoletim.ClientSize.Height + 1f);
	}

	private bool PontoSobreImagem(Point p)
	{
		RectangleF rectangleF = RectImagemCliente();
		if (rectangleF.IsEmpty)
		{
			return false;
		}
		float num = ((float)p.X - rectangleF.X) / rectangleF.Width;
		float num2 = ((float)p.Y - rectangleF.Y) / rectangleF.Height;
		return num >= -0.02f && num <= 1.02f && num2 >= -0.02f && num2 <= 1.02f;
	}

	private void LimitarPan()
	{
		RectangleF rectangleF = RectImagemCliente();
		if (rectangleF.IsEmpty)
		{
			_panX = 0f;
			_panY = 0f;
			return;
		}
		float width = picImagemBoletim.ClientSize.Width;
		float height = picImagemBoletim.ClientSize.Height;
		const float margem = 20f;
		if (rectangleF.Width > width + 1f)
		{
			float num = (rectangleF.Width - width) / 2f;
			_panX = Math.Max(-margem - num, Math.Min(margem + num, _panX));
		}
		else
		{
			_panX = 0f;
		}
		if (rectangleF.Height > height + 1f)
		{
			float num2 = (rectangleF.Height - height) / 2f;
			_panY = Math.Max(-margem - num2, Math.Min(margem + num2, _panY));
		}
		else
		{
			_panY = 0f;
		}
	}

	private void ImportarImagemBoletim()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Importar uma imagem de um boletim digitalizado";
		openFileDialog.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			Image imgBoletim = Image.FromFile(openFileDialog.FileName);
			_imagensPorSlot.TryGetValue("Foto", out Image imgFotoExistente);
			AbrirPopupImportarEEditarBoletim(imgBoletim, imgFotoExistente, iniciarDiretoNoEditor: false);
		}
	}

	private void AbrirPopupImportarEEditarBoletim(Image imgBoletimInicial, Image imgFotoInicial,
		bool iniciarDiretoNoEditor, string slotDestino = "FormMz")
	{
		using FormImportarBoletimEstudio popup = new FormImportarBoletimEstudio(
			imgBoletimInicial, imgFotoInicial, iniciarDiretoNoEditor, slotDestino);
		if (popup.ShowDialog(this) == DialogResult.OK)
		{
			if (popup.ImagemBoletimFinal != null)
			{
				Image finalBol = popup.ImagemBoletimFinal;
				string tam = $"{finalBol.Width} x {finalBol.Height}";
				_rois.Clear();
				_zonasAmarelas.Clear();
				_zonasDetetadasDetalhe = null;
				_roisAjustados = false;
				_zonasInvalidas = true;
				ConcluirAquisicaoSlot(
					popup.SlotDestino == "Foto" ? "Foto" : popup.SlotDestino,
					finalBol, tam, $"{_resolucaoPpi} ppi");
				_fonteAtual = "Importar uma imagem de um boletim digitalizado (CTRL+C)";
				btnFonteScanner.Text = "Importar boletim (CTRL+C) ▾";
				lblFonteDesc.Text = "▾ Fonte (Importação de Boletim)\r\nImagem tratada no estúdio SERNIC.";
			}
			if (popup.ImagemFotoFinal != null)
			{
				Image finalFoto = popup.ImagemFotoFinal;
				string tamFoto = $"{finalFoto.Width} x {finalFoto.Height}";
				_imagensPorSlot["Foto"] = finalFoto;
				_metaPorSlot["Foto"] = "Tamanho: " + tamFoto + $"   |   Resolução: {_resolucaoPpi} ppi";
				DefinirEstadoSlot("Foto", "Adquirido", CorAdquirido, $"{_resolucaoPpi} ppi", tamFoto);
				AtualizarContadorImagens();
				AtualizarDestaqueSlotAtivo();
			}
		}
	}

	private void ImportarImpressoesIndividuais()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Importar imagens individuais de impressões digitais";
		openFileDialog.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
		openFileDialog.Multiselect = true;
		if (openFileDialog.ShowDialog(this) == DialogResult.OK && openFileDialog.FileNames.Length != 0)
		{
			Image image = Image.FromFile(openFileDialog.FileNames[0]);
			AbrirPopupImportarEEditarBoletim(image, null, iniciarDiretoNoEditor: false);
		}
	}

	private void ImportarFicheiroNist()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog();
		openFileDialog.Title = "Importar um ficheiro NIST";
		openFileDialog.Filter = "Ficheiros NIST (*.nst;*.nist)|*.nst;*.nist|Todos os ficheiros|*.*";
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			FileInfo fileInfo = new FileInfo(openFileDialog.FileName);
			ConcluirAquisicaoSlot(_slotAtivo, GerarBoletimDemonstracao(), $"{fileInfo.Length} bytes", $"{_resolucaoPpi} ppi");
		}
	}

	private Image GerarBoletimDemonstracao()
	{
		Bitmap bitmap = new Bitmap(900, 1200);
		using Graphics graphics = Graphics.FromImage(bitmap);
		graphics.Clear(Color.White);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		using Pen pen = new Pen(Color.FromArgb(30, 41, 59), 2f);
		using Pen pen2 = new Pen(Color.FromArgb(148, 163, 184), 1f);
		using Font font = new Font("Segoe UI", 13f, FontStyle.Bold);
		using Font font2 = new Font("Segoe UI", 9f, FontStyle.Regular);
		using SolidBrush brush = new SolidBrush(Color.FromArgb(30, 41, 59));
		using SolidBrush brush2 = new SolidBrush(Color.FromArgb(255, 255, 255));
		graphics.DrawRectangle(pen, 24, 24, 852, 1152);
		graphics.DrawString("FORMULÁRIO DE DADOS MZ - FRENTE", font, brush, 44f, 42f);
		graphics.DrawString("Registo: " + _idRegisto + "   |   Fonte: " + _fonteAtual, font2, brush, 44f, 70f);
		for (int i = 0; i < 2; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				int num = 44 + j * 164;
				int num2 = 115 + i * 210;
				graphics.FillRectangle(brush2, num, num2, 148, 180);
				graphics.DrawRectangle(pen, num, num2, 148, 180);
				graphics.DrawEllipse(pen2, num + 22, num2 + 25, 104, 130);
			}
		}
		graphics.DrawRectangle(pen, 44, 560, 812, 560);
		graphics.DrawString("DADOS DO REGISTO E IMPRESSÕES ADQUIRIDAS", font, brush, 60f, 578f);
		return bitmap;
	}

	private void TrkZoom_Scroll(object sender, EventArgs e)
	{
		if (_zoomSync)
		{
			return;
		}
		if (numZoom.Value != (decimal)trkZoom.Value)
		{
			numZoom.Value = trkZoom.Value;
		}
		AplicarZoom(trkZoom.Value);
	}

	private void NumZoom_ValueChanged(object sender, EventArgs e)
	{
		if (_zoomSync)
		{
			return;
		}
		int num = (int)numZoom.Value;
		if (trkZoom.Value != num)
		{
			trkZoom.Value = num;
		}
		AplicarZoom(num);
	}

	private void PicImagemBoletim_MouseWheel(object sender, MouseEventArgs e)
	{
		if (picImagemBoletim.Image == null)
		{
			return;
		}
		int num = _zoomPct + ((e.Delta > 0) ? 25 : (-25));
		AplicarZoomEmPonto(num, e.Location);
		if (trkZoom.Value != _zoomPct)
		{
			_zoomSync = true;
			trkZoom.Value = _zoomPct;
			numZoom.Value = _zoomPct;
			_zoomSync = false;
		}
	}

	private void AplicarZoom(int percentual)
	{
		AplicarZoomEmPonto(percentual, new Point(picImagemBoletim.ClientSize.Width / 2, picImagemBoletim.ClientSize.Height / 2));
	}

	private void AplicarZoomEmPonto(int percentual, Point pontoCliente)
	{
		percentual = Math.Max(25, Math.Min(400, percentual));
		RectangleF rectangleF = RectImagemCliente();
		float num = 0.5f;
		float num2 = 0.5f;
		if (!rectangleF.IsEmpty && rectangleF.Width > 0f && rectangleF.Height > 0f)
		{
			num = ((float)pontoCliente.X - rectangleF.X) / rectangleF.Width;
			num2 = ((float)pontoCliente.Y - rectangleF.Y) / rectangleF.Height;
		}
		_zoomPct = percentual;
		RectangleF rectangleF2 = RectImagemCliente();
		if (!rectangleF2.IsEmpty)
		{
			_panX += (float)pontoCliente.X - (rectangleF2.X + num * rectangleF2.Width);
			_panY += (float)pontoCliente.Y - (rectangleF2.Y + num2 * rectangleF2.Height);
		}
		LimitarPan();
		lblZoomModo.Text = ((_zoomPct == 100) ? "100%" : "Personalizado");
		picImagemBoletim.Invalidate();
	}

	private void FormCapturaBoletim_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control && e.KeyCode == Keys.D1)
		{
			_fonteAtual = "IQS Scanner (CTRL+1)";
			btnFonteScanner.Text = "IQS Scanner (CTRL+1) ▾";
			e.Handled = true;
		}
		else if (e.Control && e.KeyCode == Keys.C)
		{
			ImportarImagemBoletim();
			e.Handled = true;
		}
		else if (e.Control && e.KeyCode == Keys.P)
		{
			ImportarImpressoesIndividuais();
			e.Handled = true;
		}
		else if (e.Control && e.KeyCode == Keys.N)
		{
			ImportarFicheiroNist();
			e.Handled = true;
		}
	}

	private void BtnSeguinte_Click(object sender, EventArgs e)
	{
		if (_etapaAtual == EtapaFluxo.AquisicaoEDemograficos)
		{
			if (!ValidarDadosDemograficos()) return;
			if (!ValidarImagemAdquirida()) return;
			AplicarEtapa(EtapaFluxo.TratamentoESegmentacao);
		}
		else if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
		{
			if (!ValidarSegmentacao()) return;
			_mostrarDelimitadoresAmarelos = true;
			AplicarEtapa(EtapaFluxo.PesquisaESubmeter);
		}
		else
		{
			if (!ValidarSubmissao()) return;
			SubmeterBoletim();
		}
	}

	private bool ValidarImagemAdquirida()
	{
		if (picImagemBoletim.Image != null || _imagensPorSlot.Count > 0)
			return true;

		MessageBox.Show(
			"Digitalize ou importe pelo menos uma imagem do boletim antes de avançar.",
			"Etapa 1 — Aquisição obrigatória",
			MessageBoxButtons.OK,
			MessageBoxIcon.Warning);
		return false;
	}

	private bool ValidarSegmentacao()
	{
		Image imagem = picImagemBoletim.Image;
		if (imagem == null)
		{
			MessageBox.Show(
				"Não existe uma imagem para segmentar.",
				"Etapa 2 — Segmentação obrigatória",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning);
			return false;
		}

		InicializarRois();
		GarantirRoisAjustados();
		GarantirZonasInteresse();

		if (_rois.Count == 0)
		{
			MessageBox.Show(
				"Posicione pelo menos uma caixa azul sobre os campos do boletim.",
				"Etapa 2 — Delimitadores azuis",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning);
			return false;
		}

		if (_zonasAmarelas.Count == 0)
		{
			MessageBox.Show(
				"Posicione os delimitadores amarelos sobre as impressões digitais.",
				"Etapa 2 — Delimitadores amarelos",
				MessageBoxButtons.OK,
				MessageBoxIcon.Warning);
			return false;
		}

		foreach (ZonaAmarelaRegiao zona in _zonasAmarelas)
		{
			RoiRegiao pai = _rois.FirstOrDefault(r =>
				string.Equals(r.Codigo, zona.PaiCodigo, StringComparison.OrdinalIgnoreCase));
			if (pai == null || !ZonaContidaEmRoi(zona.Area, pai.Area))
			{
				MessageBox.Show(
					"Cada delimitador amarelo deve permanecer dentro da caixa azul correspondente.",
					"Etapa 2 — Posicionamento inválido",
					MessageBoxButtons.OK,
					MessageBoxIcon.Warning);
				return false;
			}
		}

		return true;
	}

	private static bool ZonaContidaEmRoi(RectangleF zona, RectangleF roi)
	{
		const float margem = 0.002f;
		return zona.Left >= roi.Left - margem &&
		       zona.Top >= roi.Top - margem &&
		       zona.Right <= roi.Right + margem &&
		       zona.Bottom <= roi.Bottom + margem;
	}

	private bool ValidarSubmissao()
	{
		List<string> pendencias = new List<string>();
		if (cmbAdicionarUlf.SelectedIndex < 0)
			pendencias.Add("Adicionar ao ULF");
		if (clbBasesPesquisa.CheckedItems.Count == 0)
			pendencias.Add("Base de pesquisa");

		if (pendencias.Count == 0)
			return true;

		MessageBox.Show(
			"Preencha os campos obrigatórios da etapa final:\r\n\r\n• " +
			string.Join("\r\n• ", pendencias),
			"Etapa 3 — Submissão",
			MessageBoxButtons.OK,
			MessageBoxIcon.Warning);
		return false;
	}

	private bool ValidarDadosDemograficos()
	{
		List<string> list = new List<string>();
		if (cmbTipoRegisto.SelectedIndex < 0)
		{
			list.Add("Tipo de Registo");
		}
		if (string.IsNullOrWhiteSpace(txtNumeroRegisto.Text))
		{
			list.Add("Número de Registo");
		}
		if (string.IsNullOrWhiteSpace(txtNomeCompleto.Text))
		{
			list.Add("Nome Completo");
		}
		if (cmbSexo.SelectedIndex < 0)
		{
			list.Add("Sexo");
		}
		if (clbInfracoes.CheckedItems.Count == 0)
		{
			list.Add("Infração / Ocorrência");
		}
		if (list.Count == 0)
		{
			return true;
		}
		StringBuilder stringBuilder = new StringBuilder("Preencha os campos obrigatórios (marcados a amarelo):\r\n\r\n");
		foreach (string item in list)
		{
			stringBuilder.AppendLine("• " + item);
		}
		MessageBox.Show(stringBuilder.ToString(), "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		return false;
	}

	private void SubmeterBoletim()
	{
		if (cmbAdicionarUlf.SelectedIndex < 0)
		{
			MessageBox.Show("Selecione uma opção no campo obrigatório «Adicionar ao ULF».", "Campos Obrigatórios", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		try
		{
			BoletimCaptura boletimCaptura = MontarBoletimCaptura();
			DatabaseService.RegistarBoletim(boletimCaptura, _utilizador?.Id);

			int qtdAmarelas = _zonasAmarelas.Count;
			int qtdAzuis = _rois.Count;
			int qtdDocs = _imagensPorSlot.Count;

			using var popup = new FormSubmissaoBoletim(true,
				boletimCaptura.NumeroRegisto,
				_resolucaoPpi + " PPI",
				boletimCaptura.AdicionarUlf,
				string.Join(", ", boletimCaptura.BasesPesquisa),
				qtdAmarelas, qtdAzuis, qtdDocs);
			if (popup.ShowDialog(this) == DialogResult.Retry)
			{
				IniciarNovaAquisicao();
			}
		}
		catch (Exception ex)
		{
			using var popup = new FormSubmissaoBoletim(false,
				txtNumeroRegisto.Text.Trim(), _resolucaoPpi + " PPI",
				cmbAdicionarUlf.SelectedItem?.ToString(),
				string.Join(", ", clbBasesPesquisa.CheckedItems.Cast<object>().Select(item => item.ToString())),
				_zonasAmarelas.Count, _rois.Count, _imagensPorSlot.Count, ex.Message);
			if (popup.ShowDialog(this) == DialogResult.Retry)
			{
				IniciarNovaAquisicao();
			}
		}
	}

	private void IniciarNovaAquisicao()
	{
		Rectangle area = Bounds;
		Usuario utilizador = _utilizador;
		BeginInvoke(new Action(() =>
		{
			var novoFormulario = new FormCapturaBoletim(utilizador);
			novoFormulario.ConfigurarArea(area);
			novoFormulario.Show();
			ConfirmacaoFecho.IgnorarProximoFecho(this);
			Close();
		}));
	}

	private static byte[] ImagemParaBytesPng(Image img)
	{
		if (img == null)
		{
			return null;
		}
		using MemoryStream ms = new MemoryStream();
		img.Save(ms, ImageFormat.Png);
		return ms.ToArray();
	}

	private static string ImagemParaBase64Png(Image img)
	{
		byte[] bytes = ImagemParaBytesPng(img);
		return bytes != null ? Convert.ToBase64String(bytes) : null;
	}

	private static Bitmap RecortarRegiaoImagem(Image origem, RectangleF areaNorm, float anguloGraus, float resolucaoPpi)
	{
		if (origem == null || areaNorm.Width <= 0f || areaNorm.Height <= 0f)
		{
			return null;
		}
		float cx = (areaNorm.X + areaNorm.Width / 2f) * origem.Width;
		float cy = (areaNorm.Y + areaNorm.Height / 2f) * origem.Height;
		int outW = Math.Max(16, (int)Math.Round(areaNorm.Width * origem.Width));
		int outH = Math.Max(16, (int)Math.Round(areaNorm.Height * origem.Height));

		Bitmap destino = new Bitmap(outW, outH, PixelFormat.Format24bppRgb);
		destino.SetResolution(resolucaoPpi, resolucaoPpi);
		using (Graphics g = Graphics.FromImage(destino))
		{
			g.Clear(Color.White);
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.PixelOffsetMode = PixelOffsetMode.HighQuality;
			g.SmoothingMode = SmoothingMode.HighQuality;

			g.TranslateTransform(outW / 2f, outH / 2f);
			if (Math.Abs(anguloGraus) > 0.01f)
			{
				g.RotateTransform(-anguloGraus);
			}
			g.TranslateTransform(-cx, -cy);
			g.DrawImage(origem, new RectangleF(0f, 0f, origem.Width, origem.Height));
		}
		return destino;
	}

	private BoletimCaptura MontarBoletimCaptura()
	{
		BoletimCaptura boletimCaptura = new BoletimCaptura
		{
			NumeroRegisto = txtNumeroRegisto.Text.Trim(),
			TipoRegisto = cmbTipoRegisto.SelectedItem?.ToString(),
			Procurado = cmbProcurado.SelectedItem?.ToString(),
			Workflow = "Captura de Boletim — Aguardando Classificação Pericial",
			NomeCompleto = txtNomeCompleto.Text.Trim(),
			Alcunha = txtAlcunha.Text.Trim(),
			NomePai = txtNomePai.Text.Trim(),
			NomeMae = txtNomeMae.Text.Trim(),
			DataNascimento = txtDataNascimento.Text.Trim(),
			NumeroBI = txtNumeroBi.Text.Trim(),
			Naturalidade = txtNaturalidade.Text.Trim(),
			Nacionalidade = cmbNacionalidade.SelectedItem?.ToString(),
			Provincia = txtProvincia.Text.Trim(),
			Distrito = txtDistrito.Text.Trim(),
			PostoAdministrativo = txtPostoAdm.Text.Trim(),
			Localidade = txtLocalidade.Text.Trim(),
			Residencia = txtResidencia.Text.Trim(),
			EstadoCivil = cmbEstadoCivil.SelectedItem?.ToString(),
			Sexo = cmbSexo.SelectedItem?.ToString(),
			NumeroProcesso = txtNumeroProcesso.Text.Trim(),
			NumeroAuto = txtNumeroAuto.Text.Trim(),
			Boletim = cmbBoletim.SelectedItem?.ToString(),
			Impressoes = cmbImpressoes.SelectedItem?.ToString(),
			Fonte = $"{_fonteAtual} [{_resolucaoPpi} PPI]",
			AdicionarUlf = cmbAdicionarUlf.SelectedItem?.ToString(),
			Isencoes = cmbIsencoes.SelectedItem?.ToString()
		};
		foreach (object checkedItem in clbInfracoes.CheckedItems)
		{
			boletimCaptura.Infracoes.Add(checkedItem.ToString());
		}
		foreach (object checkedItem2 in clbBasesPesquisa.CheckedItems)
		{
			boletimCaptura.BasesPesquisa.Add(checkedItem2.ToString());
		}

		InicializarRois();
		GarantirRoisAjustados();
		GarantirZonasInteresse();

		Image imagemBase = picImagemBoletim.Image;
		if (imagemBase == null && _imagensPorSlot.TryGetValue("FormMz", out Image imgSlot))
		{
			imagemBase = imgSlot;
		}

		// 1. Armazenar todo o boletim scaneado integral (todos os slots adquiridos)
		foreach (KeyValuePair<string, Image> item in _imagensPorSlot)
		{
			if (item.Value == null) continue;
			string b64Doc = ImagemParaBase64Png(item.Value);
			boletimCaptura.ImagensPorSlot[item.Key] = $"{item.Value.Width}x{item.Value.Height}@{_resolucaoPpi}ppi";
			if (!string.IsNullOrEmpty(b64Doc))
			{
				boletimCaptura.ImagensPorSlot[item.Key + "_BOLETIM_INTEGRAL_BASE64"] = b64Doc;
			}
		}

		// 2. Armazenar as partes colhidas dos delimitadores azuis (campos completos)
		foreach (RoiRegiao roi in _rois)
		{
			string b64Azul = null;
			if (imagemBase != null)
			{
				using Bitmap recorteAzul = RecortarRegiaoImagem(imagemBase, roi.Area, roi.Angulo, _resolucaoPpi);
				b64Azul = ImagemParaBase64Png(recorteAzul);
			}

			boletimCaptura.Zonas.Add(new ZonaSegmentacao
			{
				Codigo = "CAMPO_AZUL:" + roi.Codigo,
				X = roi.Area.X,
				Y = roi.Area.Y,
				Largura = roi.Area.Width,
				Altura = roi.Area.Height,
				Angulo = roi.Angulo,
				Selecionada = roi.Selecionada
			});

			if (!string.IsNullOrEmpty(b64Azul))
			{
				boletimCaptura.ImagensPorSlot["CAMPO_AZUL_" + roi.Codigo + "_BASE64"] = b64Azul;
			}
		}

		// 3. Armazenar as zonas de interesse (delimitadores amarelos) como impressões digitais individuais para a Perícia
		foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
		{
			string b64Impressao = null;
			if (imagemBase != null)
			{
				using Bitmap recorteDedo = RecortarRegiaoImagem(imagemBase, za.Area, za.Angulo, _resolucaoPpi);
				b64Impressao = ImagemParaBase64Png(recorteDedo);
			}

			boletimCaptura.Zonas.Add(new ZonaSegmentacao
			{
				Codigo = "IMPRESSAO_DIGITAL:" + za.Codigo,
				X = za.Area.X,
				Y = za.Area.Y,
				Largura = za.Area.Width,
				Altura = za.Area.Height,
				Angulo = za.Angulo,
				Selecionada = true
			});

			if (!string.IsNullOrEmpty(b64Impressao))
			{
				boletimCaptura.ImagensPorSlot["IMPRESSAO_DIGITAL_" + za.Codigo + "_BASE64"] = b64Impressao;
			}
		}

		boletimCaptura.ImagensPorSlot["ESTADO_PERICIA"] = "PENDENTE_CLASSIFICACAO_QUALIDADE";
		return boletimCaptura;
	}

	private void TentarCarregarRegistoExistente()
	{
		try
		{
			BoletimCaptura boletimCaptura = DatabaseService.ObterBoletimPorRegisto(_idRegisto);
			if (boletimCaptura == null)
			{
				return;
			}
			txtNomeCompleto.Text = boletimCaptura.NomeCompleto ?? "";
			txtAlcunha.Text = boletimCaptura.Alcunha ?? "";
			txtNomePai.Text = boletimCaptura.NomePai ?? "";
			txtNomeMae.Text = boletimCaptura.NomeMae ?? "";
			txtDataNascimento.Text = boletimCaptura.DataNascimento ?? "";
			txtNumeroBi.Text = boletimCaptura.NumeroBI ?? "";
			txtNaturalidade.Text = boletimCaptura.Naturalidade ?? "";
			txtProvincia.Text = boletimCaptura.Provincia ?? "";
			txtDistrito.Text = boletimCaptura.Distrito ?? "";
			txtPostoAdm.Text = boletimCaptura.PostoAdministrativo ?? "";
			txtLocalidade.Text = boletimCaptura.Localidade ?? "";
			txtResidencia.Text = boletimCaptura.Residencia ?? "";
			txtNumeroProcesso.Text = boletimCaptura.NumeroProcesso ?? "";
			txtNumeroAuto.Text = boletimCaptura.NumeroAuto ?? "";
			SelecionarComboPorTexto(cmbTipoRegisto, boletimCaptura.TipoRegisto);
			SelecionarComboPorTexto(cmbProcurado, boletimCaptura.Procurado);
			SelecionarComboPorTexto(cmbSexo, boletimCaptura.Sexo);
			SelecionarComboPorTexto(cmbEstadoCivil, boletimCaptura.EstadoCivil);
			SelecionarComboPorTexto(cmbNacionalidade, boletimCaptura.Nacionalidade);
			SelecionarComboPorTexto(cmbBoletim, boletimCaptura.Boletim);
			SelecionarComboPorTexto(cmbImpressoes, boletimCaptura.Impressoes);
			SelecionarComboPorTexto(cmbAdicionarUlf, boletimCaptura.AdicionarUlf);
			SelecionarComboPorTexto(cmbIsencoes, boletimCaptura.Isencoes);
			foreach (string infraco in boletimCaptura.Infracoes)
			{
				MarcarItem(clbInfracoes, infraco, marcado: true);
			}
			foreach (string item in boletimCaptura.BasesPesquisa)
			{
				MarcarItem(clbBasesPesquisa, item, marcado: true);
			}
			InicializarRois();
			foreach (ZonaSegmentacao z in boletimCaptura.Zonas)
			{
				if (z.Codigo == null) continue;
				if (z.Codigo.StartsWith("CAMPO_AZUL:", StringComparison.OrdinalIgnoreCase) || z.Codigo.StartsWith("AZUL:", StringComparison.OrdinalIgnoreCase))
				{
					string codLimpo = z.Codigo.Substring(z.Codigo.IndexOf(':') + 1);
					RoiRegiao roiRegiao = _rois.Find((RoiRegiao r) => r.Codigo == codLimpo);
					if (roiRegiao != null)
					{
						roiRegiao.Area = new RectangleF(z.X, z.Y, z.Largura, z.Altura);
						roiRegiao.Angulo = z.Angulo;
						roiRegiao.Selecionada = z.Selecionada;
						_roisAjustados = true;
					}
					continue;
				}

				string codAmarelo = z.Codigo.StartsWith("IMPRESSAO_DIGITAL:", StringComparison.OrdinalIgnoreCase)
					? z.Codigo.Substring(z.Codigo.IndexOf(':') + 1)
					: z.Codigo;

				ZonaAmarelaRegiao za = _zonasAmarelas.Find((ZonaAmarelaRegiao a) => a.Codigo == codAmarelo);
				if (za != null)
				{
					za.Area = new RectangleF(z.X, z.Y, z.Largura, z.Altura);
					za.Angulo = z.Angulo;
					za.Selecionada = z.Selecionada;
					za.AjustadaManualmente = true;
				}
			}
			picImagemBoletim.Invalidate();
		}
		catch
		{
		}
	}

	private static void SelecionarComboPorTexto(ComboBox combo, string texto)
	{
		if (string.IsNullOrWhiteSpace(texto))
		{
			return;
		}
		for (int i = 0; i < combo.Items.Count; i++)
		{
			if (string.Equals(combo.Items[i].ToString(), texto, StringComparison.OrdinalIgnoreCase))
			{
				combo.SelectedIndex = i;
				break;
			}
		}
	}

	private static void MarcarItem(CheckedListBox list, string texto, bool marcado)
	{
		for (int i = 0; i < list.Items.Count; i++)
		{
			if (string.Equals(list.Items[i].ToString(), texto, StringComparison.OrdinalIgnoreCase))
			{
				list.SetItemChecked(i, marcado);
				break;
			}
		}
	}

	private void BtnVoltar_Click(object sender, EventArgs e)
	{
		if (_etapaAtual == EtapaFluxo.PesquisaESubmeter)
		{
			AplicarEtapa(EtapaFluxo.TratamentoESegmentacao);
		}
		else if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
		{
			AplicarEtapa(EtapaFluxo.AquisicaoEDemograficos);
		}
		else
		{
			Close();
		}
	}

	private void BtnCancelarInferior_Click(object sender, EventArgs e)
	{
		Close();
	}

	private void TornarPaineisRedimensionaveis()
	{
		int altura = Math.Max(360, ClientSize.Height - (pnlTopoInstitucional?.Height ?? 0));
		int largura = ClientSize.Width;
		int larguraMinimaEsquerda = Math.Min(260, Math.Max(120, largura / 4));
		int larguraMinimaCentro = Math.Min(280, Math.Max(120, largura / 4));
		int larguraMinimaDireita = Math.Min(360, Math.Max(120, largura / 4));
		CalcularLargurasLaterais(largura, larguraMinimaEsquerda, larguraMinimaCentro, larguraMinimaDireita, out int larguraEsquerda, out int larguraDireita);

		Controls.Remove(pnlEsquerda);
		Controls.Remove(pnlCentro);
		Controls.Remove(pnlDireita);
		pnlEsquerda.Dock = DockStyle.Fill;
		pnlCentro.Dock = DockStyle.Fill;
		pnlDireita.Dock = DockStyle.Fill;
		_splitDireita = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 6,
			BackColor = CorBordaSuave,
			Size = new Size(Math.Max(1, largura - larguraEsquerda - 6), altura)
		};
		_splitDireita.Panel1MinSize = larguraMinimaCentro;
		_splitDireita.Panel2MinSize = larguraMinimaDireita;
		_splitDireita.Panel1.Controls.Add(pnlCentro);
		_splitDireita.Panel2.Controls.Add(pnlDireita);
		DefinirSplitterDistance(_splitDireita, _splitDireita.Width - larguraDireita - _splitDireita.SplitterWidth);
		_splitEsquerda = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 6,
			BackColor = CorBordaSuave,
			Size = new Size(largura, altura)
		};
		_splitEsquerda.Panel1MinSize = larguraMinimaEsquerda;
		_splitEsquerda.Panel2MinSize = larguraMinimaCentro + larguraMinimaDireita + _splitDireita.SplitterWidth;
		_splitEsquerda.Panel1.Controls.Add(pnlEsquerda);
		_splitEsquerda.Panel2.Controls.Add(_splitDireita);
		DefinirSplitterDistance(_splitEsquerda, larguraEsquerda);
		Controls.Add(_splitEsquerda);
		_splitEsquerda.BringToFront();
		AjustarSplitters();
		_splitEsquerda.SplitterMoved += (object s, SplitterEventArgs e) =>
		{
			AtualizarEscalaResponsiva();
		};
		_splitDireita.SplitterMoved += (object s, SplitterEventArgs e) =>
		{
			AtualizarEscalaResponsiva();
		};
	}

	private static void DefinirSplitterDistance(SplitContainer split, int distancia)
	{
		int num = split.Width - split.Panel2MinSize - split.SplitterWidth;
		int panel1MinSize = split.Panel1MinSize;
		split.SplitterDistance = ((num < panel1MinSize) ? panel1MinSize : Math.Max(panel1MinSize, Math.Min(distancia, num)));
	}

	private void AjustarSplitters()
	{
		if (_splitEsquerda != null && _splitDireita != null)
		{
			CalcularLargurasLaterais(
				ClientSize.Width,
				_splitEsquerda.Panel1MinSize,
				_splitDireita.Panel1MinSize,
				_splitDireita.Panel2MinSize,
				out int larguraEsquerda,
				out int larguraDireita);

			int larguraEsquerdaMaxima = _splitEsquerda.Width - _splitEsquerda.Panel2MinSize - _splitEsquerda.SplitterWidth;
			if (larguraEsquerdaMaxima >= _splitEsquerda.Panel1MinSize)
			{
				int distanciaEsquerda = Math.Max(_splitEsquerda.Panel1MinSize, Math.Min(larguraEsquerda, larguraEsquerdaMaxima));
				if (_splitEsquerda.SplitterDistance != distanciaEsquerda)
					_splitEsquerda.SplitterDistance = distanciaEsquerda;
			}

			int larguraDireitaMaxima = _splitDireita.Width - _splitDireita.Panel1MinSize - _splitDireita.SplitterWidth;
			if (larguraDireitaMaxima >= _splitDireita.Panel2MinSize)
			{
				int larguraDireitaReal = Math.Max(_splitDireita.Panel2MinSize, Math.Min(larguraDireita, larguraDireitaMaxima));
				int distanciaDireita = _splitDireita.Width - larguraDireitaReal - _splitDireita.SplitterWidth;
				if (_splitDireita.SplitterDistance != distanciaDireita)
					_splitDireita.SplitterDistance = distanciaDireita;
			}
		}
	}

	private static void CalcularLargurasLaterais(int larguraDisponivel, int larguraMinimaEsquerda, int larguraMinimaCentro, int larguraMinimaDireita, out int larguraEsquerda, out int larguraDireita)
	{
		larguraEsquerda = Math.Min(320, Math.Max(larguraMinimaEsquerda, larguraDisponivel * 22 / 100));
		int larguraEsquerdaMaxima = larguraDisponivel - larguraMinimaCentro - larguraMinimaDireita - 12;
		larguraEsquerda = Math.Max(larguraMinimaEsquerda, Math.Min(larguraEsquerda, larguraEsquerdaMaxima));

		larguraDireita = Math.Min(400, Math.Max(larguraMinimaDireita, larguraDisponivel * 28 / 100));
		int larguraDireitaMaxima = larguraDisponivel - larguraEsquerda - larguraMinimaCentro - 12;
		larguraDireita = Math.Max(larguraMinimaDireita, Math.Min(larguraDireita, larguraDireitaMaxima));
	}

	private void PrepararEscalaResponsiva()
	{
		NormalizarFontes(this);
		AtualizarEscalaResponsiva();
	}

	private static void NormalizarFontes(Control raiz)
	{
		foreach (Control control in raiz.Controls)
		{
			if (DeveEscalarFonte(control) && control.Font != null)
			{
				control.Font = new Font(control.Font.FontFamily, 7.5f, control.Font.Style, control.Font.Unit);
			}
			NormalizarFontes(control);
		}
	}

	private static bool DeveEscalarFonte(Control c)
	{
		if (c is Label lbl && (lbl.Name == "lblTopoTitulo" || lbl.Name == "lblTopoSubtitulo" || lbl.Name == "lblTopoRegisto" || lbl.Name == "lblTopoFluxo"))
		{
			return false;
		}
		if (!(c is Label) && !(c is Button) && !(c is CheckBox) && !(c is RadioButton) && !(c is GroupBox) && !(c is ComboBox) && !(c is TextBox) && !(c is ListBox) && !(c is CheckedListBox) && !(c is NumericUpDown))
		{
			return c is LinkLabel;
		}
		return true;
	}

	private void AtualizarEscalaResponsiva()
	{
		if (!IsDisposed)
		{
			AplicarEscalaPainelSeMudou(pnlEsquerda, 268, 740, ref _ultimaEscalaEsquerda);
			AplicarEscalaPainelSeMudou(pnlCentro, 644, 740, ref _ultimaEscalaCentro);
			AplicarEscalaPainelSeMudou(pnlDireita, 368, 740, ref _ultimaEscalaDireita);
		}
	}

	private void AplicarEscalaPainelSeMudou(Control painel, int larguraDesenho, int alturaDesenho, ref float ultimaEscala)
	{
		if (painel != null && painel.Width > 0 && painel.Height > 0)
		{
			float escala = LimitarEscala((float)Math.Sqrt((float)painel.Width / (float)larguraDesenho * ((float)painel.Height / (float)alturaDesenho)));
			AplicarEscalaSeMudou(painel, escala, ref ultimaEscala);
		}
	}

	private static void AplicarEscalaSeMudou(Control raiz, float escala, ref float ultimaEscala)
	{
		if (!(Math.Abs(escala - ultimaEscala) <= 0.01f))
		{
			ultimaEscala = escala;
			AplicarEscalaControles(raiz, escala);
		}
	}

	private static float LimitarEscala(float escala)
	{
		return Math.Max(0.8f, Math.Min(1f, escala));
	}

	private static void AplicarEscalaControles(Control raiz, float escala)
	{
		foreach (Control control in raiz.Controls)
		{
			if (DeveEscalarFonte(control) && control.Font != null)
			{
				float num = 7.5f * escala;
				if (Math.Abs(control.Font.Size - num) > 0.05f)
				{
					control.Font = new Font(control.Font.FontFamily, num, control.Font.Style, control.Font.Unit);
				}
				GarantirAlturaMinima(control);
				control.Invalidate();
			}
			AplicarEscalaControles(control, escala);
		}
	}

	private static void GarantirAlturaMinima(Control c)
	{
		if ((c is Button || c is ComboBox || c is TextBox || c is NumericUpDown) && c.Font != null)
		{
			int num = c.Font.Height + 6;
			if (c.Height < num)
			{
				c.Height = num;
			}
		}
	}

	// =========================================================================
	// DELIMITADORES AZUIS (CAMPOS) E AMARELOS (IMPRESSÕES DIGITAIS)
	// Baseados exatamente nas imagens IMG_20261126_131248 e IMG_20261126_131311
	// =========================================================================

	private void InicializarRois()
	{
		if (_rois.Count <= 0)
		{
			string[] array = new string[5] { "RT", "RI", "RM", "RR", "RL" };
			string[] array2 = new string[5] { "LT", "LI", "LM", "LR", "LL" };
			for (int i = 0; i < 5; i++)
			{
				float num = 0.025f + (float)i * 0.193f;
				_rois.Add(new RoiRegiao
				{
					Codigo = array[i],
					Area = new RectangleF(num, 0.145f, 0.180f, 0.215f)
				});
				_rois.Add(new RoiRegiao
				{
					Codigo = array2[i],
					Area = new RectangleF(num, 0.375f, 0.180f, 0.215f)
				});
			}
			_rois.Add(new RoiRegiao
			{
				Codigo = "LFF-S",
				Area = new RectangleF(0.025f, 0.625f, 0.365f, 0.275f)
			});
			_rois.Add(new RoiRegiao
			{
				Codigo = "LT-S",
				Area = new RectangleF(0.400f, 0.625f, 0.115f, 0.275f)
			});
			_rois.Add(new RoiRegiao
			{
				Codigo = "RT-S",
				Area = new RectangleF(0.520f, 0.625f, 0.115f, 0.275f)
			});
			_rois.Add(new RoiRegiao
			{
				Codigo = "RFF-S",
				Area = new RectangleF(0.640f, 0.625f, 0.335f, 0.275f)
			});
		}
	}

	private RoiRegiao RoiNaPosicao(Point p)
	{
		for (int num = _rois.Count - 1; num >= 0; num--)
		{
			if (DentroDeRectRotacionado(_rois[num].Area, _rois[num].Angulo, p))
			{
				return _rois[num];
			}
		}
		return null;
	}

	private ZonaAmarelaRegiao ZonaAmarelaNaPosicao(Point p)
	{
		for (int num = _zonasAmarelas.Count - 1; num >= 0; num--)
		{
			if (DentroDeRectRotacionado(_zonasAmarelas[num].Area, _zonasAmarelas[num].Angulo, p))
			{
				return _zonasAmarelas[num];
			}
		}
		return null;
	}

	private sealed class ZonaDetetada
	{
		public RectangleF CaixaAlinhada;
		public float Angulo;
		public float LarguraRotacionada;
		public float AlturaRotacionada;
	}

	private Dictionary<string, ZonaDetetada> _zonasDetetadasDetalhe;

	private void GarantirRoisAjustados()
	{
		Image image = picImagemBoletim.Image;
		if (image == null)
		{
			return;
		}
		InicializarRois();
		if (_roisAjustados)
		{
			return;
		}
		GarantirZonasInteresse();
		if (_zonasDetetadasDetalhe == null || _zonasDetetadasDetalhe.Count == 0)
		{
			_roisAjustados = true;
			return;
		}

		foreach (RoiRegiao roi in _rois)
		{
			if (roi.Codigo == "LFF-S" || roi.Codigo == "RFF-S")
			{
				AjustarBlocoQuatroDedos(roi);
				continue;
			}

			if (_zonasDetetadasDetalhe.TryGetValue(roi.Codigo, out ZonaDetetada det))
			{
				float margemAzulX = 0.014f;
				float margemAzulTop = 0.022f;
				float margemAzulBottom = 0.012f;
				if (roi.Codigo == "LT-S" || roi.Codigo == "RT-S")
				{
					float cx = det.CaixaAlinhada.X + det.CaixaAlinhada.Width / 2f;
					float cy = det.CaixaAlinhada.Y + det.CaixaAlinhada.Height / 2f;
					float w = Math.Max(0.055f, det.LarguraRotacionada + margemAzulX * 2f);
					float h = Math.Max(0.070f, det.AlturaRotacionada + margemAzulTop + margemAzulBottom);
					roi.Area = LimitarRectNormalizado(new RectangleF(cx - w / 2f, cy - h / 2f, w, h));
					roi.Angulo = det.Angulo;
				}
				else
				{
					RectangleF azul = new RectangleF(
						det.CaixaAlinhada.X - margemAzulX,
						det.CaixaAlinhada.Y - margemAzulTop,
						det.CaixaAlinhada.Width + margemAzulX * 2f,
						det.CaixaAlinhada.Height + margemAzulTop + margemAzulBottom);
					roi.Area = LimitarRectNormalizado(azul);
					roi.Angulo = 0f;
				}
			}
		}

		_roisAjustados = true;
	}

	private void AjustarBlocoQuatroDedos(RoiRegiao roi)
	{
		float minX = float.MaxValue;
		float minY = float.MaxValue;
		float maxX = float.MinValue;
		float maxY = float.MinValue;
		double somaAng = 0.0;
		int encontrados = 0;

		for (int i = 1; i <= 4; i++)
		{
			string chave = roi.Codigo + i;
			if (_zonasDetetadasDetalhe != null && _zonasDetetadasDetalhe.TryGetValue(chave, out ZonaDetetada det))
			{
				if (det.CaixaAlinhada.Left < minX) minX = det.CaixaAlinhada.Left;
				if (det.CaixaAlinhada.Top < minY) minY = det.CaixaAlinhada.Top;
				if (det.CaixaAlinhada.Right > maxX) maxX = det.CaixaAlinhada.Right;
				if (det.CaixaAlinhada.Bottom > maxY) maxY = det.CaixaAlinhada.Bottom;
				somaAng += det.Angulo;
				encontrados++;
			}
		}

		if (encontrados > 0 && maxX > minX && maxY > minY)
		{
			float margemX = 0.014f;
			float margemTop = 0.022f;
			float margemBottom = 0.014f;
			RectangleF caixa = new RectangleF(
				minX - margemX,
				minY - margemTop,
				(maxX - minX) + margemX * 2f,
				(maxY - minY) + margemTop + margemBottom);
			roi.Area = LimitarRectNormalizado(caixa);
			roi.Angulo = (float)(somaAng / encontrados);
		}
	}

	private static RectangleF LimitarRectNormalizado(RectangleF r)
	{
		float x = Math.Max(0f, Math.Min(0.98f, r.X));
		float y = Math.Max(0f, Math.Min(0.98f, r.Y));
		float w = Math.Max(0.015f, Math.Min(1f - x, r.Width));
		float h = Math.Max(0.015f, Math.Min(1f - y, r.Height));
		return new RectangleF(x, y, w, h);
	}

	private void DesmarcarTodasSelecoes()
	{
		foreach (RoiRegiao r in _rois)
		{
			r.Selecionada = false;
		}
		foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
		{
			za.Selecionada = false;
		}
	}

	private static Cursor CursorParaAlca(int alca, float angulo)
	{
		if (alca == 8)
		{
			return CursorRodar;
		}
		if (alca < 0 || alca >= 8)
		{
			return Cursors.SizeAll;
		}
		float[] baseAng = new float[8] { 135f, 90f, 45f, 135f, 90f, 45f, 0f, 0f };
		float total = (baseAng[alca] - angulo) % 180f;
		if (total < 0f) total += 180f;

		if (total < 22.5f || total >= 157.5f)
		{
			return Cursors.SizeWE;
		}
		if (total < 67.5f)
		{
			return Cursors.SizeNESW;
		}
		if (total < 112.5f)
		{
			return Cursors.SizeNS;
		}
		return Cursors.SizeNWSE;
	}

	private void PicImagemBoletim_MouseDown(object sender, MouseEventArgs e)
	{
		if (e.Button != MouseButtons.Left || picImagemBoletim.Image == null)
		{
			return;
		}

		// 1. Verificar alças de rotação e redimensionamento (8 alças + rotação) nas caixas amarelas selecionadas
		for (int i = _zonasAmarelas.Count - 1; i >= 0; i--)
		{
			ZonaAmarelaRegiao za = _zonasAmarelas[i];
			if (!za.Selecionada) continue;
			RectangleF rectZa = NormalizadoParaCliente(za.Area);
			if (rectZa.IsEmpty) continue;
			int h = AlcaEmPosicao(za.Area, za.Angulo, rectZa, e.Location);
			if (h >= 0)
			{
				_zonaAmarelaArrastando = za;
				_roiArrastando = null;
				_handleAtivo = h;
				_modoToque = ((h == 8) ? 3 : 2);
				_pontoArrastoInicial = e.Location;
				_areaArrastoInicial = za.Area;
				_anguloArrasto = za.Angulo;
				picImagemBoletim.Cursor = CursorParaAlca(h, za.Angulo);
				picImagemBoletim.Invalidate();
				return;
			}
		}

		// 2. Verificar alças de rotação e redimensionamento nas caixas azuis selecionadas
		for (int i = _rois.Count - 1; i >= 0; i--)
		{
			RoiRegiao candidato = _rois[i];
			if (!candidato.Selecionada) continue;
			RectangleF rectCandidato = NormalizadoParaCliente(candidato.Area);
			if (rectCandidato.IsEmpty) continue;
			int h = AlcaEmPosicao(candidato.Area, candidato.Angulo, rectCandidato, e.Location);
			if (h >= 0)
			{
				_roiArrastando = candidato;
				_zonaAmarelaArrastando = null;
				_handleAtivo = h;
				_modoToque = ((h == 8) ? 3 : 2);
				_pontoArrastoInicial = e.Location;
				_areaArrastoInicial = candidato.Area;
				_anguloArrasto = candidato.Angulo;
				picImagemBoletim.Cursor = CursorParaAlca(h, candidato.Angulo);
				picImagemBoletim.Invalidate();
				return;
			}
		}

		// 3. Clique em qualquer delimitador amarelo (todos possuem rotatividade e redimensionamento)
		if (chkMostrarZonasDedos.Checked)
		{
			ZonaAmarelaRegiao zaClicada = ZonaAmarelaNaPosicao(e.Location);
			if (zaClicada != null)
			{
				RectangleF rectZa = NormalizadoParaCliente(zaClicada.Area);
				int h = AlcaEmPosicao(zaClicada.Area, zaClicada.Angulo, rectZa, e.Location);
				DesmarcarTodasSelecoes();
				zaClicada.Selecionada = true;
				_zonaAmarelaArrastando = zaClicada;
				_roiArrastando = null;
				_handleAtivo = h;
				_modoToque = ((h == 8) ? 3 : ((h >= 0) ? 2 : 1));
				_pontoArrastoInicial = e.Location;
				_areaArrastoInicial = zaClicada.Area;
				_anguloArrasto = zaClicada.Angulo;
				picImagemBoletim.Cursor = CursorParaAlca(h, zaClicada.Angulo);
				picImagemBoletim.Invalidate();
				return;
			}
		}

		// 4. Clique em qualquer delimitador azul (todos possuem rotatividade e redimensionamento)
		if (chkMostrarDelimitadoresAzuis.Checked)
		{
			RoiRegiao roiClicado = RoiNaPosicao(e.Location);
			if (roiClicado != null)
			{
				RectangleF rect = NormalizadoParaCliente(roiClicado.Area);
				if (!rect.IsEmpty)
				{
					int alca = AlcaEmPosicao(roiClicado.Area, roiClicado.Angulo, rect, e.Location);
					DesmarcarTodasSelecoes();
					roiClicado.Selecionada = true;
					_roiArrastando = roiClicado;
					_zonaAmarelaArrastando = null;
					_handleAtivo = alca;
					_modoToque = ((alca == 8) ? 3 : ((alca >= 0) ? 2 : 1));
					_pontoArrastoInicial = e.Location;
					_areaArrastoInicial = roiClicado.Area;
					_anguloArrasto = roiClicado.Angulo;
					picImagemBoletim.Cursor = CursorParaAlca(alca, roiClicado.Angulo);
					picImagemBoletim.Invalidate();
					return;
				}
			}
		}

		DesmarcarTodasSelecoes();
		picImagemBoletim.Invalidate();

		if (ImagemZoomada())
		{
			_panAtivo = true;
			_pontoPan = e.Location;
			picImagemBoletim.Cursor = Cursors.Hand;
		}
	}

	private void PicImagemBoletim_MouseMove(object sender, MouseEventArgs e)
	{
		if (_panAtivo)
		{
			_panX += (float)(e.X - _pontoPan.X);
			_panY += (float)(e.Y - _pontoPan.Y);
			_pontoPan = e.Location;
			LimitarPan();
			picImagemBoletim.Invalidate();
			return;
		}

		if (_roiArrastando == null && _zonaAmarelaArrastando == null)
		{
			for (int i = _zonasAmarelas.Count - 1; i >= 0; i--)
			{
				ZonaAmarelaRegiao za = _zonasAmarelas[i];
				if (!za.Selecionada) continue;
				RectangleF rectZa = NormalizadoParaCliente(za.Area);
				if (!rectZa.IsEmpty)
				{
					int h = AlcaEmPosicao(za.Area, za.Angulo, rectZa, e.Location);
					if (h >= 0)
					{
						picImagemBoletim.Cursor = CursorParaAlca(h, za.Angulo);
						return;
					}
				}
			}

			for (int i = _rois.Count - 1; i >= 0; i--)
			{
				RoiRegiao candidato = _rois[i];
				if (!candidato.Selecionada) continue;
				RectangleF rectHover = NormalizadoParaCliente(candidato.Area);
				if (!rectHover.IsEmpty)
				{
					int h = AlcaEmPosicao(candidato.Area, candidato.Angulo, rectHover, e.Location);
					if (h >= 0)
					{
						picImagemBoletim.Cursor = CursorParaAlca(h, candidato.Angulo);
						return;
					}
				}
			}

			if (chkMostrarZonasDedos.Checked && ZonaAmarelaNaPosicao(e.Location) != null)
			{
				picImagemBoletim.Cursor = Cursors.SizeAll;
				return;
			}

			if (chkMostrarDelimitadoresAzuis.Checked && RoiNaPosicao(e.Location) != null)
			{
				picImagemBoletim.Cursor = Cursors.SizeAll;
			}
			else if (ImagemZoomada() && PontoSobreImagem(e.Location))
			{
				picImagemBoletim.Cursor = Cursors.Hand;
			}
			else
			{
				picImagemBoletim.Cursor = Cursors.Default;
			}
			return;
		}

		RectangleF rectImg = RectImagemCliente();
		if (rectImg.IsEmpty || rectImg.Width <= 0f || rectImg.Height <= 0f)
		{
			return;
		}

		if (_zonaAmarelaArrastando != null)
		{
			ZonaAmarelaRegiao za = _zonaAmarelaArrastando;
			if (_modoToque == 3)
			{
				RectangleF rc = NormalizadoParaCliente(za.Area);
				PointF centro = new PointF(rc.X + rc.Width / 2f, rc.Y + rc.Height / 2f);
				float ang0 = (float)Math.Atan2((double)(_pontoArrastoInicial.Y - centro.Y), (double)(_pontoArrastoInicial.X - centro.X));
				float ang1 = (float)Math.Atan2((double)(e.Y - centro.Y), (double)(e.X - centro.X));
				za.Angulo = _anguloArrasto + (ang1 - ang0) * 180f / (float)Math.PI;
				za.AjustadaManualmente = true;
				picImagemBoletim.Invalidate();
				return;
			}
			if (_modoToque == 2 && _handleAtivo >= 0 && _handleAtivo < 8)
			{
				za.Area = CalcularAreaRedimensionada(_areaArrastoInicial, za.Angulo, _handleAtivo, e.Location, rectImg);
				za.AjustadaManualmente = true;
				picImagemBoletim.Invalidate();
				return;
			}
			float dx = (float)(e.X - _pontoArrastoInicial.X) / rectImg.Width;
			float dy = (float)(e.Y - _pontoArrastoInicial.Y) / rectImg.Height;
			RectangleF novaAreaZa = _areaArrastoInicial;
			novaAreaZa.X = Math.Max(0f, Math.Min(1f - novaAreaZa.Width, novaAreaZa.X + dx));
			novaAreaZa.Y = Math.Max(0f, Math.Min(1f - novaAreaZa.Height, novaAreaZa.Y + dy));
			za.Area = novaAreaZa;
			za.Angulo = _anguloArrasto;
			za.AjustadaManualmente = true;
			picImagemBoletim.Invalidate();
			return;
		}

		RoiRegiao roi = _roiArrastando;
		if (_modoToque == 3)
		{
			RectangleF rc = NormalizadoParaCliente(roi.Area);
			PointF centro = new PointF(rc.X + rc.Width / 2f, rc.Y + rc.Height / 2f);
			float ang0 = (float)Math.Atan2((double)(_pontoArrastoInicial.Y - centro.Y), (double)(_pontoArrastoInicial.X - centro.X));
			float ang1 = (float)Math.Atan2((double)(e.Y - centro.Y), (double)(e.X - centro.X));
			roi.Angulo = _anguloArrasto + (ang1 - ang0) * 180f / (float)Math.PI;
			_zonasInvalidas = true;
			picImagemBoletim.Invalidate();
			return;
		}
		if (_modoToque == 2 && _handleAtivo >= 0 && _handleAtivo < 8)
		{
			roi.Area = CalcularAreaRedimensionada(_areaArrastoInicial, roi.Angulo, _handleAtivo, e.Location, rectImg);
			_zonasInvalidas = true;
			picImagemBoletim.Invalidate();
			return;
		}

		float num = (float)(e.X - _pontoArrastoInicial.X) / rectImg.Width;
		float num2 = (float)(e.Y - _pontoArrastoInicial.Y) / rectImg.Height;
		RectangleF areaArrastoInicial = _areaArrastoInicial;
		areaArrastoInicial.X = Math.Max(0f, Math.Min(1f - areaArrastoInicial.Width, areaArrastoInicial.X + num));
		areaArrastoInicial.Y = Math.Max(0f, Math.Min(1f - areaArrastoInicial.Height, areaArrastoInicial.Y + num2));
		roi.Area = areaArrastoInicial;
		roi.Angulo = _anguloArrasto;
		_zonasInvalidas = true;
		picImagemBoletim.Invalidate();
	}

	private RectangleF CalcularAreaRedimensionada(RectangleF areaInicial, float angulo, int handleAtivo, Point mousePos, RectangleF rectImg)
	{
		RectangleF rc0 = NormalizadoParaCliente(areaInicial);
		PointF c0 = new PointF(rc0.X + rc0.Width / 2f, rc0.Y + rc0.Height / 2f);
		PointF rat = Rotacionar(mousePos.X - c0.X, mousePos.Y - c0.Y, -angulo);

		float left = -rc0.Width / 2f;
		float right = rc0.Width / 2f;
		float top = -rc0.Height / 2f;
		float bottom = rc0.Height / 2f;

		switch (handleAtivo)
		{
			case 0:
				left = Math.Min(right - 8f, rat.X);
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 1:
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 2:
				right = Math.Max(left + 8f, rat.X);
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 3:
				right = Math.Max(left + 8f, rat.X);
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 4:
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 5:
				left = Math.Min(right - 8f, rat.X);
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 6:
				left = Math.Min(right - 8f, rat.X);
				break;
			case 7:
				right = Math.Max(left + 8f, rat.X);
				break;
		}

		float w = Math.Max(8f, right - left);
		float h = Math.Max(8f, bottom - top);
		float mcx = (left + right) / 2f;
		float mcy = (top + bottom) / 2f;
		PointF cc = RotacionarDeslocamento(mcx, mcy, angulo);
		PointF centroCli = new PointF(c0.X + cc.X, c0.Y + cc.Y);

		float nw = Math.Min(1f, w / rectImg.Width);
		float nh = Math.Min(1f, h / rectImg.Height);
		float ncx = (centroCli.X - rectImg.X) / rectImg.Width;
		float ncy = (centroCli.Y - rectImg.Y) / rectImg.Height;
		ncx = Math.Max(nw / 2f, Math.Min(1f - nw / 2f, ncx));
		ncy = Math.Max(nh / 2f, Math.Min(1f - nh / 2f, ncy));

		return new RectangleF(ncx - nw / 2f, ncy - nh / 2f, nw, nh);
	}

	private static PointF Rotacionar(float x, float y, float graus)
	{
		float num = graus * (float)Math.PI / 180f;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		return new PointF(x * num2 - y * num3, x * num3 + y * num2);
	}

	private static PointF RotacionarDeslocamento(float x, float y, float graus)
	{
		return Rotacionar(x, y, graus);
	}

	private void PicImagemBoletim_MouseUp(object sender, MouseEventArgs e)
	{
		bool num = _panAtivo || _roiArrastando != null || _zonaAmarelaArrastando != null;
		if (_panAtivo)
		{
			_panAtivo = false;
			picImagemBoletim.Cursor = Cursors.Default;
		}
		if (_roiArrastando != null)
		{
			_roiArrastando = null;
			_modoToque = 0;
			_handleAtivo = -1;
			_zonasInvalidas = true;
			picImagemBoletim.Cursor = Cursors.Default;
		}
		if (_zonaAmarelaArrastando != null)
		{
			_zonaAmarelaArrastando = null;
			_modoToque = 0;
			_handleAtivo = -1;
			picImagemBoletim.Cursor = Cursors.Default;
		}
		if (num)
		{
			picImagemBoletim.Invalidate();
		}
	}

	private void DesenharRois(Graphics g, RectangleF rectImagem, bool mostrarAmarelos)
	{
		InicializarRois();
		GarantirRoisAjustados();
		GarantirZonasInteresse();

		// Cores fiéis às imagens IMG_20261126_131248 e IMG_20261126_131311
		using Pen penAzul = new Pen(Color.FromArgb(0, 174, 239), 2f);
		using Pen penAzulSelecionado = new Pen(Color.FromArgb(0, 102, 204), 3f);
		using Pen penAmarelo = new Pen(Color.FromArgb(245, 208, 12), 2.3f);
		using Pen penAmareloSelecionado = new Pen(Color.FromArgb(206, 46, 28), 3f);
		using Pen canetaAlca = new Pen(Color.FromArgb(17, 27, 46), 1.4f);

		using Font fontAzul = new Font("Segoe UI", 8.2f, FontStyle.Bold);
		using Font fontAmarelo = new Font("Segoe UI", 8f, FontStyle.Bold);
		using SolidBrush brushTextoEscuro = new SolidBrush(Color.FromArgb(17, 27, 46));
		using SolidBrush brushTextoAzul = new SolidBrush(Color.FromArgb(0, 82, 148));
		using SolidBrush brushTextoAmarelo = new SolidBrush(Color.FromArgb(120, 82, 0));
		using SolidBrush fundoEtiquetaAzul = new SolidBrush(Color.FromArgb(225, 244, 250, 255));
		using SolidBrush fundoEtiquetaAmarela = new SolidBrush(Color.FromArgb(235, 254, 249, 195));
		using SolidBrush fundoAlcaAzul = new SolidBrush(Color.White);
		using SolidBrush fundoAlcaAmarela = new SolidBrush(Color.FromArgb(253, 224, 71));

		// 1. Delimitadores Azuis (caixas externas com rótulo no canto superior esquerdo)
		if (chkMostrarDelimitadoresAzuis.Checked)
		{
			foreach (RoiRegiao roi in _rois)
			{
				RectangleF rectangleF = NormalizadoParaCliente(roi.Area);
				if (rectangleF.IsEmpty)
				{
					continue;
				}
				PointF posTagAzul = PontoRotacionado(rectangleF, roi.Angulo, rectangleF.X + 2f, rectangleF.Y + 2f);
				DesenharEtiqueta(g, fontAzul, fundoEtiquetaAzul, brushTextoAzul, roi.Codigo, posTagAzul.X, posTagAzul.Y);
				if (Math.Abs(roi.Angulo) > 0.01f)
				{
					DrawRotatedRectangle(g, rectangleF, roi.Angulo, roi.Selecionada ? penAzulSelecionado : penAzul);
				}
				else
				{
					g.DrawRectangle(roi.Selecionada ? penAzulSelecionado : penAzul, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
				}
				if (roi.Selecionada)
				{
					PointF[] alcas = PosicoesAlcas(roi.Angulo, rectangleF);
					PointF topo = PontoRotacionado(rectangleF, roi.Angulo, rectangleF.X + rectangleF.Width / 2f, rectangleF.Y);
					g.DrawLine(canetaAlca, topo.X, topo.Y, alcas[8].X, alcas[8].Y);
					DesenharAlcasCaixa(g, roi.Angulo, rectangleF, canetaAlca, fundoAlcaAzul);
				}
			}
		}

		// 2. Delimitadores Amarelos (caixas internas ajustadas exatamente à impressão digital)
		if (mostrarAmarelos && chkMostrarZonasDedos.Checked && _zonasAmarelas != null)
		{
			foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
			{
				RectangleF rectangleF2 = NormalizadoParaCliente(za.Area);
				if (rectangleF2.IsEmpty)
				{
					continue;
				}
				// Etiqueta no canto superior esquerdo dentro da caixa amarela (como na foto IMG_20261126_131311: RT, RI, RM, RR, RL, LT...)
				PointF posEtiqueta = PontoRotacionado(rectangleF2, za.Angulo, rectangleF2.X + 2f, rectangleF2.Y + 2f);
				DesenharEtiqueta(g, fontAmarelo, fundoEtiquetaAmarela, brushTextoAmarelo, za.Codigo, posEtiqueta.X, posEtiqueta.Y);
				if (Math.Abs(za.Angulo) > 0.01f)
				{
					DrawRotatedRectangle(g, rectangleF2, za.Angulo, za.Selecionada ? penAmareloSelecionado : penAmarelo);
				}
				else
				{
					g.DrawRectangle(za.Selecionada ? penAmareloSelecionado : penAmarelo, rectangleF2.X, rectangleF2.Y, rectangleF2.Width, rectangleF2.Height);
				}
				if (za.Selecionada)
				{
					PointF[] alcasZa = PosicoesAlcas(za.Angulo, rectangleF2);
					PointF topoZa = PontoRotacionado(rectangleF2, za.Angulo, rectangleF2.X + rectangleF2.Width / 2f, rectangleF2.Y);
					g.DrawLine(canetaAlca, topoZa.X, topoZa.Y, alcasZa[8].X, alcasZa[8].Y);
					DesenharAlcasCaixa(g, za.Angulo, rectangleF2, canetaAlca, fundoAlcaAmarela);
				}
			}
		}
	}

	private static void DrawRotatedRectangle(Graphics g, RectangleF rect, float angulo, Pen caneta)
	{
		float num = angulo * (float)Math.PI / 180f;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		PointF[] array = new PointF[5];
		PointF[] array2 = new PointF[4]
		{
			new PointF(rect.Left, rect.Top),
			new PointF(rect.Right, rect.Top),
			new PointF(rect.Right, rect.Bottom),
			new PointF(rect.Left, rect.Bottom)
		};
		PointF pointF = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
		for (int i = 0; i < 4; i++)
		{
			float num4 = array2[i].X - pointF.X;
			float num5 = array2[i].Y - pointF.Y;
			array[i] = new PointF(pointF.X + num4 * num2 - num5 * num3, pointF.Y + num4 * num3 + num5 * num2);
		}
		array[4] = array[0];
		g.DrawLines(caneta, array);
	}

	private static PointF PontoRotacionado(RectangleF rect, float angulo, float x, float y)
	{
		PointF centro = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
		PointF rodado = Rotacionar(x - centro.X, y - centro.Y, angulo);
		return new PointF(centro.X + rodado.X, centro.Y + rodado.Y);
	}

	private static void DesenharAlcasCaixa(Graphics g, float angulo, RectangleF rect, Pen caneta, Brush fundo)
	{
		PointF[] alcas = PosicoesAlcas(angulo, rect);
		for (int i = 0; i < 8; i++)
		{
			RectangleF rectangleF = new RectangleF(alcas[i].X - 4f, alcas[i].Y - 4f, 8f, 8f);
			g.FillRectangle(fundo, rectangleF);
			g.DrawRectangle(caneta, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		}
		RectangleF rectangleF2 = new RectangleF(alcas[8].X - 5f, alcas[8].Y - 5f, 10f, 10f);
		g.FillEllipse(fundo, rectangleF2);
		g.DrawEllipse(caneta, rectangleF2.X, rectangleF2.Y, rectangleF2.Width, rectangleF2.Height);
	}

	private static PointF[] PosicoesAlcas(float angulo, RectangleF rect)
	{
		PointF[] array = new PointF[9];
		PointF[] array2 = new PointF[9]
		{
			new PointF(rect.Left, rect.Top),
			new PointF(rect.Left + rect.Width / 2f, rect.Top),
			new PointF(rect.Right, rect.Top),
			new PointF(rect.Right, rect.Bottom),
			new PointF(rect.Left + rect.Width / 2f, rect.Bottom),
			new PointF(rect.Left, rect.Bottom),
			new PointF(rect.Left, rect.Top + rect.Height / 2f),
			new PointF(rect.Right, rect.Top + rect.Height / 2f),
			new PointF(rect.Left + rect.Width / 2f, rect.Top - 22f)
		};
		float num = angulo * (float)Math.PI / 180f;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		PointF pointF = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
		for (int i = 0; i < 9; i++)
		{
			float num4 = array2[i].X - pointF.X;
			float num5 = array2[i].Y - pointF.Y;
			array[i] = new PointF(pointF.X + num4 * num2 - num5 * num3, pointF.Y + num4 * num3 + num5 * num2);
		}
		return array;
	}

	private PointF ParaLocalCaixa(RectangleF areaNorm, float angulo, Point p)
	{
		RectangleF rectangleF = NormalizadoParaCliente(areaNorm);
		PointF pointF = new PointF(rectangleF.X + rectangleF.Width / 2f, rectangleF.Y + rectangleF.Height / 2f);
		float num = angulo * (float)Math.PI / 180f;
		float num2 = (float)Math.Cos(num);
		float num3 = (float)Math.Sin(num);
		float num4 = (float)p.X - pointF.X;
		float num5 = (float)p.Y - pointF.Y;
		return new PointF(num4 * num2 + num5 * num3 + rectangleF.Width / 2f, -num4 * num3 + num5 * num2 + rectangleF.Height / 2f);
	}

	private static int AlcaEmPosicao(RectangleF areaNorm, float angulo, RectangleF rect, Point p)
	{
		PointF[] array = PosicoesAlcas(angulo, rect);
		for (int i = 8; i >= 0; i--)
		{
			float num = ((i == 8) ? 9f : 8f);
			float num2 = array[i].X - (float)p.X;
			float num3 = array[i].Y - (float)p.Y;
			if (num2 * num2 + num3 * num3 <= num * num)
			{
				return i;
			}
		}
		return -1;
	}

	private bool DentroDeRectRotacionado(RectangleF areaNorm, float angulo, Point p)
	{
		PointF pointF = ParaLocalCaixa(areaNorm, angulo, p);
		RectangleF rectangleF = NormalizadoParaCliente(areaNorm);
		return pointF.X >= -4f && pointF.X <= rectangleF.Width + 4f && pointF.Y >= -4f && pointF.Y <= rectangleF.Height + 4f;
	}

	private static void DesenharEtiqueta(Graphics g, Font font, Brush fundo, Brush texto, string rotulo, float x, float y)
	{
		SizeF sizeF = g.MeasureString(rotulo, font);
		RectangleF rectangleF = new RectangleF(x, y, sizeF.Width + 4f, sizeF.Height + 1f);
		g.FillRectangle(fundo, rectangleF);
		g.DrawString(rotulo, font, texto, x + 2f, y);
	}

	private static Cursor _cursorRodar;

	private static Cursor CursorRodar
	{
		get
		{
			if (_cursorRodar == null)
			{
				Bitmap bitmap = new Bitmap(32, 32);
				using (Graphics graphics = Graphics.FromImage(bitmap))
				{
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					using Pen pen = new Pen(Color.FromArgb(30, 41, 59), 2.5f);
					graphics.DrawArc(pen, 6f, 6f, 20f, 20f, 20f, 300f);
					PointF[] arrow = new PointF[3]
					{
						new PointF(26f, 8f),
						new PointF(18f, 10f),
						new PointF(24f, 16f)
					};
					graphics.FillPolygon(Brushes.Black, arrow);
				}
				_cursorRodar = new Cursor(bitmap.GetHicon());
				bitmap.Dispose();
			}
			return _cursorRodar;
		}
	}

	private void GarantirZonasInteresse()
	{
		Image image = picImagemBoletim.Image;
		if (image == null)
		{
			_zonasAmarelas.Clear();
			_zonasDetetadasDetalhe = null;
			return;
		}
		bool imagemMudou = !ReferenceEquals(_imagemZonas, image);
		if (!_zonasInvalidas && _zonasDetetadasDetalhe != null && !imagemMudou)
		{
			return;
		}

		Dictionary<string, ZonaAmarelaRegiao> existentes = new Dictionary<string, ZonaAmarelaRegiao>();
		if (!imagemMudou)
		{
			foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
			{
				if (za.AjustadaManualmente)
				{
					existentes[za.Codigo] = za;
				}
			}
		}

		_zonasAmarelas.Clear();
		_zonasDetetadasDetalhe = new Dictionary<string, ZonaDetetada>();
		_imagemZonas = image;
		InicializarRois();

		foreach (RoiRegiao roi in _rois)
		{
			if (roi.Codigo == "LFF-S" || roi.Codigo == "RFF-S")
			{
				List<RectangleF> fatias = SegmentarQuatroDedosPorVales(image, roi.Area);
				for (int i = 0; i < 4; i++)
				{
					string chave = roi.Codigo + (i + 1);
					RectangleF sub = fatias[i];
					ZonaDetetada detSub = DetetarZonaInteresseDetalhada(image, sub, ignorarTopoCabecalho: true);
					if (detSub != null && !detSub.CaixaAlinhada.IsEmpty)
					{
						_zonasDetetadasDetalhe[chave] = detSub;
					}

					if (existentes.TryGetValue(chave, out ZonaAmarelaRegiao anterior))
					{
						_zonasAmarelas.Add(anterior);
					}
					else
					{
						RectangleF areaAmarela = (detSub != null && !detSub.CaixaAlinhada.IsEmpty)
							? detSub.CaixaAlinhada
							: sub;
						areaAmarela = LimitarZonaAoRoi(areaAmarela, roi.Area);
						float angAmarelo = (detSub != null) ? detSub.Angulo : 0f;
						_zonasAmarelas.Add(new ZonaAmarelaRegiao
						{
							Codigo = chave,
							PaiCodigo = roi.Codigo,
							Area = areaAmarela,
							Angulo = angAmarelo
						});
					}
				}
				continue;
			}

			ZonaDetetada det = DetetarZonaInteresseDetalhada(image, roi.Area, ignorarTopoCabecalho: true);
			if (det != null && !det.CaixaAlinhada.IsEmpty)
			{
				_zonasDetetadasDetalhe[roi.Codigo] = det;
			}

			if (existentes.TryGetValue(roi.Codigo, out ZonaAmarelaRegiao anteriorIndividual))
			{
				_zonasAmarelas.Add(anteriorIndividual);
			}
			else
			{
				RectangleF areaPadraoInterna = EncaixarZonaInternaPadrao(roi.Area, roi.Codigo);
				RectangleF areaAmarelaIndiv = (det != null && !det.CaixaAlinhada.IsEmpty)
					? det.CaixaAlinhada
					: areaPadraoInterna;
				areaAmarelaIndiv = LimitarZonaAoRoi(areaAmarelaIndiv, roi.Area);
				float angAmareloIndiv = (det != null) ? det.Angulo : roi.Angulo;
				_zonasAmarelas.Add(new ZonaAmarelaRegiao
				{
					Codigo = roi.Codigo,
					PaiCodigo = roi.Codigo,
					Area = areaAmarelaIndiv,
					Angulo = angAmareloIndiv
				});
			}
		}
		_zonasInvalidas = false;
	}

	private static RectangleF LimitarZonaAoRoi(RectangleF zona, RectangleF roi)
	{
		float esquerda = Math.Max(zona.Left, roi.Left);
		float topo = Math.Max(zona.Top, roi.Top);
		float direita = Math.Min(zona.Right, roi.Right);
		float fundo = Math.Min(zona.Bottom, roi.Bottom);
		if (direita <= esquerda || fundo <= topo)
			return roi;
		return RectangleF.FromLTRB(esquerda, topo, direita, fundo);
	}

	private static RectangleF EncaixarZonaInternaPadrao(RectangleF areaRoi, string codigo)
	{
		float padX = areaRoi.Width * 0.12f;
		float padTop = areaRoi.Height * 0.18f;
		float padBottom = areaRoi.Height * 0.10f;
		if (codigo == "LT-S" || codigo == "RT-S")
		{
			padX = areaRoi.Width * 0.14f;
			padTop = areaRoi.Height * 0.20f;
			padBottom = areaRoi.Height * 0.12f;
		}
		float w = Math.Max(0.02f, areaRoi.Width - padX * 2f);
		float h = Math.Max(0.02f, areaRoi.Height - padTop - padBottom);
		return new RectangleF(areaRoi.X + padX, areaRoi.Y + padTop, w, h);
	}

	private static List<RectangleF> SegmentarQuatroDedosPorVales(Image imagem, RectangleF areaBloco)
	{
		var resultado = new List<RectangleF>(4);
		int width = imagem.Width;
		int height = imagem.Height;
		int x = Math.Max(0, Math.Min(width - 1, (int)(areaBloco.X * width)));
		int y = Math.Max(0, Math.Min(height - 1, (int)(areaBloco.Y * height)));
		int x2 = Math.Max(x + 1, Math.Min(width, (int)((areaBloco.X + areaBloco.Width) * width)));
		int y2 = Math.Max(y + 1, Math.Min(height, (int)((areaBloco.Y + areaBloco.Height) * height)));
		int rw = x2 - x;
		int rh = y2 - y;

		if (rw >= 60 && rh >= 40)
		{
			float escala = Math.Min(1f, 300f / Math.Max(rw, rh));
			int sw = Math.Max(24, (int)(rw * escala));
			int sh = Math.Max(24, (int)(rh * escala));
			byte[] lum;
			using (Bitmap bmp = new Bitmap(sw, sh, PixelFormat.Format24bppRgb))
			{
				using (Graphics g = Graphics.FromImage(bmp))
				{
					g.InterpolationMode = InterpolationMode.HighQualityBicubic;
					g.DrawImage(imagem, new Rectangle(0, 0, sw, sh), new Rectangle(x, y, rw, rh), GraphicsUnit.Pixel);
				}
				lum = ExtrairLuminancia(bmp);
			}

			bool[,] tinta = ConstruirMascaraTintaLimpa(lum, sw, sh, ignorarTopoCabecalho: true);
			int[] projX = new int[sw];
			for (int cx = 0; cx < sw; cx++)
			{
				int soma = 0;
				for (int cy = 0; cy < sh; cy++)
				{
					if (tinta[cy, cx]) soma++;
				}
				projX[cx] = soma;
			}

			float[] suav = new float[sw];
			for (int cx = 0; cx < sw; cx++)
			{
				float acc = 0f;
				int cnt = 0;
				for (int k = -2; k <= 2; k++)
				{
					int idx = cx + k;
					if (idx >= 0 && idx < sw)
					{
						acc += projX[idx];
						cnt++;
					}
				}
				suav[cx] = acc / Math.Max(1, cnt);
			}

			int[] cortes = new int[5];
			cortes[0] = 0;
			cortes[4] = sw;
			bool valesValidos = true;

			for (int v = 1; v <= 3; v++)
			{
				int centroEsperado = (int)(sw * (v / 4.0));
				int janela = Math.Max(4, (int)(sw * 0.095f));
				int ini = Math.Max(cortes[v - 1] + 4, centroEsperado - janela);
				int fim = Math.Min(sw - 4, centroEsperado + janela);
				if (fim <= ini)
				{
					valesValidos = false;
					break;
				}

				int melhorX = centroEsperado;
				float menorVal = float.MaxValue;
				for (int cx = ini; cx <= fim; cx++)
				{
					if (suav[cx] < menorVal)
					{
						menorVal = suav[cx];
						melhorX = cx;
					}
				}
				cortes[v] = melhorX;
			}

			if (valesValidos)
			{
				for (int i = 0; i < 4; i++)
				{
					float f0 = (float)cortes[i] / sw;
					float f1 = (float)cortes[i + 1] / sw;
					float pad = 0.008f;
					float sx = areaBloco.X + Math.Max(0f, f0 - pad) * areaBloco.Width;
					float ex = areaBloco.X + Math.Min(1f, f1 + pad) * areaBloco.Width;
					resultado.Add(new RectangleF(sx, areaBloco.Y, Math.Max(0.02f, ex - sx), areaBloco.Height));
				}
				return resultado;
			}
		}

		for (int i = 0; i < 4; i++)
		{
			resultado.Add(new RectangleF(
				areaBloco.X + areaBloco.Width * i / 4f,
				areaBloco.Y,
				areaBloco.Width / 4f,
				areaBloco.Height));
		}
		return resultado;
	}

	private static ZonaDetetada DetetarZonaInteresseDetalhada(Image imagem, RectangleF areaRoi, bool ignorarTopoCabecalho)
	{
		int width = imagem.Width;
		int height = imagem.Height;
		int x = Math.Max(0, Math.Min(width - 1, (int)(areaRoi.X * (float)width)));
		int y = Math.Max(0, Math.Min(height - 1, (int)(areaRoi.Y * (float)height)));
		int x2 = Math.Max(x + 1, Math.Min(width, (int)((areaRoi.X + areaRoi.Width) * (float)width)));
		int y2 = Math.Max(y + 1, Math.Min(height, (int)((areaRoi.Y + areaRoi.Height) * (float)height)));
		int rw = x2 - x;
		int rh = y2 - y;
		if (rw < 20 || rh < 20)
		{
			return null;
		}

		float num = Math.Min(1f, 320f / (float)Math.Max(rw, rh));
		int sw = Math.Max(12, (int)(rw * num));
		int sh = Math.Max(12, (int)(rh * num));
		byte[] lum;
		using (Bitmap bitmap = new Bitmap(sw, sh, PixelFormat.Format24bppRgb))
		{
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.DrawImage(imagem, new Rectangle(0, 0, sw, sh), new Rectangle(x, y, rw, rh), GraphicsUnit.Pixel);
			}
			lum = ExtrairLuminancia(bitmap);
		}

		bool[,] tinta = ConstruirMascaraTintaLimpa(lum, sw, sh, ignorarTopoCabecalho);

		bool[,] limpa = new bool[sh, sw];
		int escuro = 0;
		for (int cy = 1; cy < sh - 1; cy++)
		{
			for (int cx = 1; cx < sw - 1; cx++)
			{
				if (!tinta[cy, cx]) continue;
				int vizinhos = 0;
				for (int dy = -1; dy <= 1; dy++)
				{
					for (int dx = -1; dx <= 1; dx++)
					{
						if ((dx != 0 || dy != 0) && tinta[cy + dy, cx + dx])
						{
							vizinhos++;
						}
					}
				}
				if (vizinhos >= 3)
				{
					limpa[cy, cx] = true;
					escuro++;
				}
			}
		}

		if (escuro < sw * sh * 0.012 || escuro > sw * sh * 0.85)
		{
			return null;
		}

		bool[,] componentePrincipal = ExtrairMaiorComponenteConexo(limpa, sw, sh);

		int[] contagemLinha = new int[sh];
		int[] contagemColuna = new int[sw];
		int maxLinha = 0;
		int maxColuna = 0;

		for (int j = 0; j < sh; j++)
		{
			int c = 0;
			for (int k = 0; k < sw; k++)
			{
				if (componentePrincipal[j, k])
				{
					c++;
					contagemColuna[k]++;
				}
			}
			contagemLinha[j] = c;
			if (c > maxLinha) maxLinha = c;
		}

		for (int k = 0; k < sw; k++)
		{
			if (contagemColuna[k] > maxColuna) maxColuna = contagemColuna[k];
		}

		int corteLinha = Math.Max(2, (int)(maxLinha * 0.10f));
		int corteColuna = Math.Max(2, (int)(maxColuna * 0.10f));

		int minY = sh;
		int maxY = -1;
		for (int m = 0; m < sh; m++)
		{
			if (contagemLinha[m] >= corteLinha)
			{
				if (m < minY) minY = m;
				maxY = m;
			}
		}

		int minX = sw;
		int maxX = -1;
		for (int k = 0; k < sw; k++)
		{
			if (contagemColuna[k] >= corteColuna)
			{
				if (k < minX) minX = k;
				maxX = k;
			}
		}

		if (maxX <= minX || maxY <= minY)
		{
			return null;
		}

		int exactMinX = sw, exactMaxX = -1, exactMinY = sh, exactMaxY = -1;
		double sumX = 0, sumY = 0;
		int countPts = 0;

		for (int n = minY; n <= maxY; n++)
		{
			for (int c = minX; c <= maxX; c++)
			{
				if (componentePrincipal[n, c])
				{
					if (c < exactMinX) exactMinX = c;
					if (c > exactMaxX) exactMaxX = c;
					if (n < exactMinY) exactMinY = n;
					if (n > exactMaxY) exactMaxY = n;
					sumX += c;
					sumY += n;
					countPts++;
				}
			}
		}

		if (countPts < 25 || exactMaxX <= exactMinX || exactMaxY <= exactMinY)
		{
			return null;
		}

		int num4 = exactMaxX - exactMinX + 1;
		int num5 = exactMaxY - exactMinY + 1;
		if (num4 < sw * 0.08f || num5 < sh * 0.08f)
		{
			return null;
		}

		double meanX = sumX / countPts;
		double meanY = sumY / countPts;
		double sxx = 0, syy = 0, sxy = 0;

		for (int n = exactMinY; n <= exactMaxY; n++)
		{
			for (int c = exactMinX; c <= exactMaxX; c++)
			{
				if (componentePrincipal[n, c])
				{
					double dx = c - meanX;
					double dy = n - meanY;
					sxx += dx * dx;
					syy += dy * dy;
					sxy += dx * dy;
				}
			}
		}

		double theta = 0.5 * Math.Atan2(2.0 * sxy, sxx - syy);
		double anguloGraus = theta * (180.0 / Math.PI);
		if (anguloGraus > 45.0) anguloGraus -= 90.0;
		else if (anguloGraus < -45.0) anguloGraus += 90.0;

		if (Math.Abs(anguloGraus) < 4.5)
		{
			anguloGraus = 0.0;
		}
		else
		{
			anguloGraus = Math.Max(-35.0, Math.Min(35.0, anguloGraus));
		}

		double rad = anguloGraus * (Math.PI / 180.0);
		double cosA = Math.Cos(rad);
		double sinA = Math.Sin(rad);
		double minU = double.MaxValue, maxU = double.MinValue;
		double minV = double.MaxValue, maxV = double.MinValue;

		for (int n = exactMinY; n <= exactMaxY; n++)
		{
			for (int c = exactMinX; c <= exactMaxX; c++)
			{
				if (componentePrincipal[n, c])
				{
					double dx = c - meanX;
					double dy = n - meanY;
					double u = dx * cosA + dy * sinA;
					double v = -dx * sinA + dy * cosA;
					if (u < minU) minU = u;
					if (u > maxU) maxU = u;
					if (v < minV) minV = v;
					if (v > maxV) maxV = v;
				}
			}
		}

		float num6 = 1f / num;
		float padNorm = 0.002f;
		float nx = ((float)x + ((float)exactMinX - padNorm * (float)sw) * num6) / (float)width;
		float ny = ((float)y + ((float)exactMinY - padNorm * (float)sh) * num6) / (float)height;
		float nw = ((float)num4 + padNorm * 2f * (float)sw) * num6 / (float)width;
		float nh = ((float)num5 + padNorm * 2f * (float)sh) * num6 / (float)height;

		nx = Math.Max(areaRoi.X, Math.Min(areaRoi.X + areaRoi.Width - nw, nx));
		ny = Math.Max(areaRoi.Y, Math.Min(areaRoi.Y + areaRoi.Height - nh, ny));
		RectangleF caixaAlinhada = new RectangleF(nx, ny, Math.Min(nw, areaRoi.Width), Math.Min(nh, areaRoi.Height));

		float rotW = (float)((maxU - minU + 1.0) * num6 / width);
		float rotH = (float)((maxV - minV + 1.0) * num6 / height);

		return new ZonaDetetada
		{
			CaixaAlinhada = caixaAlinhada,
			Angulo = (float)anguloGraus,
			LarguraRotacionada = rotW > 0.01f ? rotW : caixaAlinhada.Width,
			AlturaRotacionada = rotH > 0.01f ? rotH : caixaAlinhada.Height
		};
	}

	private static bool[,] ExtrairMaiorComponenteConexo(bool[,] mask, int sw, int sh)
	{
		bool[,] visitado = new bool[sh, sw];
		bool[,] melhorComp = new bool[sh, sw];
		int melhorTamanho = 0;

		int[] qx = new int[sw * sh];
		int[] qy = new int[sw * sh];

		for (int y = 0; y < sh; y++)
		{
			for (int x = 0; x < sw; x++)
			{
				if (!mask[y, x] || visitado[y, x]) continue;

				int head = 0;
				int tail = 0;
				qx[tail] = x;
				qy[tail] = y;
				tail++;
				visitado[y, x] = true;

				while (head < tail)
				{
					int cx = qx[head];
					int cy = qy[head];
					head++;

					for (int dy = -2; dy <= 2; dy++)
					{
						int ny = cy + dy;
						if (ny < 0 || ny >= sh) continue;
						for (int dx = -2; dx <= 2; dx++)
						{
							int nx = cx + dx;
							if (nx < 0 || nx >= sw) continue;
							if (mask[ny, nx] && !visitado[ny, nx])
							{
								visitado[ny, nx] = true;
								qx[tail] = nx;
								qy[tail] = ny;
								tail++;
							}
						}
					}
				}

				if (tail > melhorTamanho)
				{
					melhorTamanho = tail;
					Array.Clear(melhorComp, 0, melhorComp.Length);
					for (int i = 0; i < tail; i++)
					{
						melhorComp[qy[i], qx[i]] = true;
					}
				}
			}
		}

		return melhorTamanho > 0 ? melhorComp : mask;
	}

	private static bool[,] ConstruirMascaraTintaLimpa(byte[] lum, int sw, int sh, bool ignorarTopoCabecalho)
	{
		int[] histograma = new int[256];
		for (int i = 0; i < lum.Length; i++)
		{
			histograma[lum[i]]++;
		}
		int limiarOtsu = LimiarOtsu(histograma);
		int limiar = Math.Max(45, Math.Min(192, limiarOtsu - 8));

		bool[,] mask = new bool[sh, sw];
		int topoIgnorado = ignorarTopoCabecalho ? Math.Max(1, (int)(sh * 0.11f)) : 0;
		int rodapeIgnorado = ignorarTopoCabecalho ? Math.Max(1, (int)(sh * 0.04f)) : 0;

		for (int j = topoIgnorado; j < sh - rodapeIgnorado; j++)
		{
			int rowOffset = j * sw;
			for (int k = 0; k < sw; k++)
			{
				if (lum[rowOffset + k] < limiar)
				{
					mask[j, k] = true;
				}
			}
		}

		for (int j = 0; j < sh; j++)
		{
			int escurosLinha = 0;
			for (int k = 0; k < sw; k++)
			{
				if (mask[j, k]) escurosLinha++;
			}
			if (escurosLinha > sw * 0.68f)
			{
				for (int k = 0; k < sw; k++) mask[j, k] = false;
			}
		}

		for (int k = 0; k < sw; k++)
		{
			int escurosColuna = 0;
			for (int j = 0; j < sh; j++)
			{
				if (mask[j, k]) escurosColuna++;
			}
			if (escurosColuna > sh * 0.68f)
			{
				for (int j = 0; j < sh; j++) mask[j, k] = false;
			}
		}

		return mask;
	}

	private static byte[] ExtrairLuminancia(Bitmap bitmap)
	{
		int width = bitmap.Width;
		int height = bitmap.Height;
		byte[] result = new byte[width * height];
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
		int stride = Math.Abs(bitmapData.Stride);
		byte[] array = new byte[stride * height];
		Marshal.Copy(bitmapData.Scan0, array, 0, array.Length);
		bitmap.UnlockBits(bitmapData);
		for (int i = 0; i < height; i++)
		{
			int num = i * stride;
			int num2 = i * width;
			for (int j = 0; j < width; j++)
			{
				int num3 = num + j * 3;
				result[num2 + j] = (byte)((array[num3 + 2] * 299 + array[num3 + 1] * 587 + array[num3] * 114) / 1000);
			}
		}
		return result;
	}

	private static int LimiarOtsu(int[] histograma)
	{
		double num = 0.0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			num += (double)i * (double)histograma[i];
			num2 += histograma[i];
		}
		if (num2 == 0)
		{
			return 128;
		}
		double num3 = 0.0;
		double num4 = 0.0;
		double num5 = -1.0;
		int num6 = 128;
		for (int j = 0; j < 256; j++)
		{
			num4 += histograma[j];
			if (num4 == 0.0)
			{
				continue;
			}
			double num7 = num2 - num4;
			if (num7 == 0.0)
			{
				break;
			}
			num3 += (double)j * (double)histograma[j];
			double num8 = num3 / num4;
			double num9 = (num - num3) / num7;
			double num10 = num4 * num7 * (num8 - num9) * (num8 - num9);
			if (num10 > num5)
			{
				num5 = num10;
				num6 = j;
			}
		}
		return num6;
	}

	private void PopularNacionalidades()
	{
		if (cmbNacionalidade.Items.Count == 0)
		{
			ComboBox.ObjectCollection items = cmbNacionalidade.Items;
			object[] nacionalidades = Nacionalidades;
			items.AddRange(nacionalidades);
		}
	}

	// =========================================================================
	// POPUP LATERAL DE IMPORTAÇÃO E ESTÚDIO DE APRIMORAMENTO DE IMAGEM
	// Inspirado na IMG_20261209_122508 + Ferramentas Periciais Avançadas
	// =========================================================================
	private sealed class FormImportarBoletimEstudio : Form
	{
		private Image _origBoletim;
		private Image _origFoto;
		private Bitmap _procBoletim;
		private Bitmap _procFoto;

		private int _rotBoletim;
		private int _rotFoto;
		private bool _flipHBoletim;
		private bool _flipVBoletim;
		private bool _editarFoto;
		private bool _cropAtivo;
		private Point _cropInicio;
		private Point _cropFim;

		private PictureBox _picBoletim;
		private PictureBox _picFoto;
		private PictureBox _picPreviewAtivo;
		private Button _btnCrop;

		private TrackBar _trkBrilho;
		private TrackBar _trkContraste;
		private TrackBar _trkSaturacao;
		private TrackBar _trkDehaze;
		private TrackBar _trkNitidez;
		private TrackBar _trkGama;
		private ComboBox _cmbColorizacao;
		private CheckBox _chkEqualizarHist;
		private CheckBox _chkInverter;
		private CheckBox _chkBinarizar;

		private Label _lblValBrilho;
		private Label _lblValContraste;
		private Label _lblValSaturacao;
		private Label _lblValDehaze;
		private Label _lblValNitidez;
		private Label _lblValGama;

		private bool _atualizando;

		public Image ImagemBoletimFinal { get; private set; }
		public Image ImagemFotoFinal { get; private set; }
		public string SlotDestino { get; }

		public FormImportarBoletimEstudio(Image boletimInicial, Image fotoInicial,
			bool iniciarDiretoNoEditor, string slotDestino)
		{
			_origBoletim = boletimInicial != null ? (Image)boletimInicial.Clone() : null;
			_origFoto = fotoInicial != null ? (Image)fotoInicial.Clone() : null;
			SlotDestino = string.IsNullOrWhiteSpace(slotDestino) ? "FormMz" : slotDestino;

			Text = "SERNIC / SIBINAC — Importar e Aprimorar Imagem do Boletim";
			StartPosition = FormStartPosition.CenterParent;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ClientSize = new Size(1060, 650);
			BackColor = CorFundoBase;
			Font = new Font("Segoe UI", 8.5f);

			ConstruirInterface();
			_cropAtivo = true;
			AtualizarPrevisualizacao();
		}

		private void ConstruirInterface()
		{
			// Cabeçalho institucional SERNIC
			Panel pnlHeader = new Panel
			{
				Dock = DockStyle.Top,
				Height = 46,
				BackColor = CorSernicNavy,
				Padding = new Padding(14, 0, 14, 0)
			};
			Panel pnlLinha = new Panel
			{
				Dock = DockStyle.Bottom,
				Height = 3,
				BackColor = CorSernicVermelho
			};
			Label lblTit = new Label
			{
				AutoSize = true,
				Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
				ForeColor = Color.White,
				Location = new Point(14, 6),
				Text = "Importar Imagem do Boletim & Estúdio de Aprimoramento Biométrico"
			};
			Label lblSub = new Label
			{
				AutoSize = true,
				Font = new Font("Segoe UI", 7.5f),
				ForeColor = Color.FromArgb(245, 208, 118),
				Location = new Point(14, 25),
				Text = "Ajuste rotação, brilho, contraste, dehaze, nitidez e colorização antes de segmentar as impressões digitais"
			};
			pnlHeader.Controls.Add(lblTit);
			pnlHeader.Controls.Add(lblSub);
			pnlHeader.Controls.Add(pnlLinha);

			// Rodapé OK / Cancelar
			Panel pnlFooter = new Panel
			{
				Dock = DockStyle.Bottom,
				Height = 52,
				BackColor = Color.White,
				Padding = new Padding(12, 8, 12, 8)
			};
			Button btnOk = new Button
			{
				Text = "OK — Usar imagem editada",
				Size = new Size(190, 36),
				Location = new Point(ClientSize.Width - 396, 8),
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				Font = new Font("Segoe UI", 8.5f, FontStyle.Bold)
			};
			EstilizarBotaoPrimario(btnOk, CorSernicVermelho, Color.White);
			AcceptButton = btnOk;
			btnOk.Click += (object s, EventArgs e) =>
			{
				ImagemBoletimFinal = _procBoletim != null ? (Image)_procBoletim.Clone() : (_origBoletim != null ? (Image)_origBoletim.Clone() : null);
				ImagemFotoFinal = _procFoto != null ? (Image)_procFoto.Clone() : (_origFoto != null ? (Image)_origFoto.Clone() : null);
				DialogResult = DialogResult.OK;
				Close();
			};

			Button btnCancel = new Button
			{
				Text = "Cancelar",
				Size = new Size(180, 36),
				Location = new Point(ClientSize.Width - 196, 8),
				Anchor = AnchorStyles.Top | AnchorStyles.Right,
				Font = new Font("Segoe UI", 8.5f)
			};
			EstilizarBotaoSecundario(btnCancel);
			btnCancel.Click += (object s, EventArgs e) =>
			{
				DialogResult = DialogResult.Cancel;
				Close();
			};

			Button btnReset = new Button
			{
				Text = "Repor Original",
				Size = new Size(140, 36),
				Location = new Point(14, 8),
				Font = new Font("Segoe UI", 8.2f)
			};
			EstilizarBotaoSecundario(btnReset);
			btnReset.Click += (object s, EventArgs e) => ResetarParametros();

			_btnCrop = new Button
			{
				Text = "✓ Aplicar recorte",
				Size = new Size(150, 36),
				Location = new Point(164, 8),
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold)
			};
			EstilizarBotaoSecundario(_btnCrop);
			_btnCrop.Click += (object s, EventArgs e) =>
			{
				if (_cropAtivo)
				{
					AplicarCropSelecionado();
				}
				else
				{
					_cropAtivo = true;
					_cropInicio = Point.Empty;
					_cropFim = Point.Empty;
					_btnCrop.Text = "✓ Aplicar recorte";
					_picPreviewAtivo.Cursor = Cursors.Cross;
					AtualizarPrevisualizacao();
				}
			};

			pnlFooter.Controls.Add(btnReset);
			pnlFooter.Controls.Add(_btnCrop);
			pnlFooter.Controls.Add(btnOk);
			pnlFooter.Controls.Add(btnCancel);

			// Painel Esquerdo: Slots de Importação (exatamente como IMG_20261209_122508)
			Panel pnlSlots = new Panel
			{
				Dock = DockStyle.Left,
				Width = 370,
				Padding = new Padding(10),
				BackColor = CorFundoBase
			};

			// Bloco 1: Formulário de Dados MZ - Frente
			GroupBox grpSlot1 = new GroupBox
			{
				Text = "Formulário de Dados MZ - Frente",
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
				ForeColor = CorSernicNavy,
				BackColor = Color.White,
				Location = new Point(10, 10),
				Size = new Size(350, 260)
			};
			_picBoletim = new PictureBox
			{
				Location = new Point(10, 22),
				Size = new Size(210, 226),
				BorderStyle = BorderStyle.FixedSingle,
				BackColor = Color.FromArgb(248, 250, 252),
				SizeMode = PictureBoxSizeMode.Zoom,
				Cursor = Cursors.Hand
			};
			_picBoletim.Click += (object s, EventArgs e) =>
			{
				_editarFoto = false;
				AtualizarPrevisualizacao();
			};

			Button btnRotEsq1 = CriarBotaoIcone("↺", new Point(228, 44));
			btnRotEsq1.Click += (object s, EventArgs e) => { _rotBoletim = (_rotBoletim + 270) % 360; AtualizarPrevisualizacao(); };
			Button btnRotDir1 = CriarBotaoIcone("↻", new Point(228, 86));
			btnRotDir1.Click += (object s, EventArgs e) => { _rotBoletim = (_rotBoletim + 90) % 360; AtualizarPrevisualizacao(); };

			Button btnAdd1 = new Button { Text = "Adicionar", Location = new Point(272, 44), Size = new Size(68, 34), Font = new Font("Segoe UI", 7.8f) };
			EstilizarBotaoPrimario(btnAdd1, CorSernicNavy, Color.White);
			btnAdd1.Click += (object s, EventArgs e) => CarregarImagemSlot(isFoto: false);

			Button btnDel1 = new Button { Text = "Remover", Location = new Point(272, 86), Size = new Size(68, 34), Font = new Font("Segoe UI", 7.8f) };
			EstilizarBotaoSecundario(btnDel1);
			btnDel1.Click += (object s, EventArgs e) => { _origBoletim = null; _procBoletim = null; AtualizarPrevisualizacao(); };

			Button btnFlipH = new Button { Text = "Espelhar H", Location = new Point(228, 134), Size = new Size(112, 28), Font = new Font("Segoe UI", 7.5f) };
			EstilizarBotaoSecundario(btnFlipH);
			btnFlipH.Click += (object s, EventArgs e) => { _flipHBoletim = !_flipHBoletim; AtualizarPrevisualizacao(); };

			Button btnFlipV = new Button { Text = "Espelhar V", Location = new Point(228, 168), Size = new Size(112, 28), Font = new Font("Segoe UI", 7.5f) };
			EstilizarBotaoSecundario(btnFlipV);
			btnFlipV.Click += (object s, EventArgs e) => { _flipVBoletim = !_flipVBoletim; AtualizarPrevisualizacao(); };

			grpSlot1.Controls.AddRange(new Control[] { _picBoletim, btnRotEsq1, btnRotDir1, btnAdd1, btnDel1, btnFlipH, btnFlipV });

			// Bloco 2: Cartão de Foto - Frente
			GroupBox grpSlot2 = new GroupBox
			{
				Text = "Cartão de Foto - Frente",
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
				ForeColor = CorSernicNavy,
				BackColor = Color.White,
				Location = new Point(10, 278),
				Size = new Size(350, 252)
			};
			_picFoto = new PictureBox
			{
				Location = new Point(10, 22),
				Size = new Size(210, 218),
				BorderStyle = BorderStyle.FixedSingle,
				BackColor = Color.FromArgb(248, 250, 252),
				SizeMode = PictureBoxSizeMode.Zoom,
				Cursor = Cursors.Hand
			};
			_picFoto.Click += (object s, EventArgs e) =>
			{
				if (_origFoto != null)
				{
					_editarFoto = true;
					AtualizarPrevisualizacao();
				}
			};

			Button btnRotEsq2 = CriarBotaoIcone("↺", new Point(228, 54));
			btnRotEsq2.Click += (object s, EventArgs e) => { _rotFoto = (_rotFoto + 270) % 360; AtualizarPrevisualizacao(); };
			Button btnRotDir2 = CriarBotaoIcone("↻", new Point(228, 96));
			btnRotDir2.Click += (object s, EventArgs e) => { _rotFoto = (_rotFoto + 90) % 360; AtualizarPrevisualizacao(); };

			Button btnAdd2 = new Button { Text = "Adicionar", Location = new Point(272, 54), Size = new Size(68, 34), Font = new Font("Segoe UI", 7.8f) };
			EstilizarBotaoPrimario(btnAdd2, CorSernicNavy, Color.White);
			btnAdd2.Click += (object s, EventArgs e) => CarregarImagemSlot(isFoto: true);

			Button btnDel2 = new Button { Text = "Remover", Location = new Point(272, 96), Size = new Size(68, 34), Font = new Font("Segoe UI", 7.8f) };
			EstilizarBotaoSecundario(btnDel2);
			btnDel2.Click += (object s, EventArgs e) => { _origFoto = null; _procFoto = null; _editarFoto = false; AtualizarPrevisualizacao(); };

			grpSlot2.Controls.AddRange(new Control[] { _picFoto, btnRotEsq2, btnRotDir2, btnAdd2, btnDel2 });

			pnlSlots.Controls.Add(grpSlot1);
			pnlSlots.Controls.Add(grpSlot2);

			// Painel Direito: Ferramentas Avançadas de Aprimoramento e Edição
			Panel pnlFerramentas = new Panel
			{
				Dock = DockStyle.Right,
				Width = 310,
				Padding = new Padding(8, 10, 10, 10),
				BackColor = CorFundoBase
			};

			GroupBox grpAjustes = new GroupBox
			{
				Text = "Aprimoramento & Edição Pericial",
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
				ForeColor = CorSernicNavy,
				BackColor = Color.White,
				Dock = DockStyle.Fill
			};

			int y = 26;
			_trkBrilho = CriarSlider(grpAjustes, "Brilho:", -100, 100, 0, ref y, out _lblValBrilho);
			_trkContraste = CriarSlider(grpAjustes, "Contraste:", -100, 100, 0, ref y, out _lblValContraste);
			_trkSaturacao = CriarSlider(grpAjustes, "Saturação:", -100, 100, 0, ref y, out _lblValSaturacao);
			_trkDehaze = CriarSlider(grpAjustes, "Dehaze (Desembaçar):", 0, 100, 0, ref y, out _lblValDehaze);
			_trkNitidez = CriarSlider(grpAjustes, "Sharpness (Nitidez):", 0, 100, 0, ref y, out _lblValNitidez);
			_trkGama = CriarSlider(grpAjustes, "Gama / Exposição:", 50, 220, 100, ref y, out _lblValGama);

			Label lblCol = new Label
			{
				Text = "Colorização / Filtro Espectral:",
				Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
				Location = new Point(12, y),
				AutoSize = true
			};
			y += 18;
			_cmbColorizacao = new ComboBox
			{
				DropDownStyle = ComboBoxStyle.DropDownList,
				Font = new Font("Segoe UI", 8f),
				Location = new Point(12, y),
				Size = new Size(266, 22)
			};
			_cmbColorizacao.Items.AddRange(new object[]
			{
				"Original (Sem filtro)",
				"Escala de Cinza Forense (500 PPI)",
				"Realce de Cristas Papilares (Azul Cobalto)",
				"Sépia Documental",
				"Canal Verde (Remoção de Fundo)",
				"Canal Vermelho (Contraste de Tinta)"
			});
			_cmbColorizacao.SelectedIndex = 0;
			_cmbColorizacao.SelectedIndexChanged += (object s, EventArgs e) => AtualizarPrevisualizacao();
			y += 32;

			_chkEqualizarHist = new CheckBox
			{
				Text = "Aprimoramento Automático (Realce Adaptativo)",
				Font = new Font("Segoe UI", 7.8f),
				Location = new Point(12, y),
				AutoSize = true
			};
			_chkEqualizarHist.CheckedChanged += (object s, EventArgs e) => AtualizarPrevisualizacao();
			y += 24;

			_chkBinarizar = new CheckBox
			{
				Text = "Binarização Limpa (Preto/Branco Otsu)",
				Font = new Font("Segoe UI", 7.8f),
				Location = new Point(12, y),
				AutoSize = true
			};
			_chkBinarizar.CheckedChanged += (object s, EventArgs e) => AtualizarPrevisualizacao();
			y += 24;

			_chkInverter = new CheckBox
			{
				Text = "Inverter Polaridade (Negativo / Latente)",
				Font = new Font("Segoe UI", 7.8f),
				Location = new Point(12, y),
				AutoSize = true
			};
			_chkInverter.CheckedChanged += (object s, EventArgs e) => AtualizarPrevisualizacao();
			y += 30;

			Button btnPresetForense = new Button
			{
				Text = "Aplicar Preset Pericial (Cristas Nítidas)",
				Location = new Point(12, y),
				Size = new Size(266, 30),
				Font = new Font("Segoe UI", 7.8f, FontStyle.Bold)
			};
			EstilizarBotaoPrimario(btnPresetForense, CorSernicDourado, CorSernicNavy);
			btnPresetForense.Click += (object s, EventArgs e) =>
			{
				_atualizando = true;
				_trkBrilho.Value = 8;
				_trkContraste.Value = 32;
				_trkSaturacao.Value = -100;
				_trkDehaze.Value = 35;
				_trkNitidez.Value = 45;
				_trkGama.Value = 105;
				_cmbColorizacao.SelectedIndex = 1;
				_chkEqualizarHist.Checked = true;
				_chkBinarizar.Checked = false;
				_chkInverter.Checked = false;
				_atualizando = false;
				AtualizarPrevisualizacao();
			};

			grpAjustes.Controls.Add(lblCol);
			grpAjustes.Controls.Add(_cmbColorizacao);
			grpAjustes.Controls.Add(_chkEqualizarHist);
			grpAjustes.Controls.Add(_chkBinarizar);
			grpAjustes.Controls.Add(_chkInverter);
			grpAjustes.Controls.Add(btnPresetForense);
			pnlFerramentas.Controls.Add(grpAjustes);

			// Painel Central: Pré-visualização em Alta Definição
			Panel pnlCentroPrev = new Panel
			{
				Dock = DockStyle.Fill,
				Padding = new Padding(4, 10, 4, 10),
				BackColor = CorFundoBase
			};
			GroupBox grpPrev = new GroupBox
			{
				Text = "Pré-visualização em Tempo Real (Alta Definição)",
				Font = new Font("Segoe UI", 8.2f, FontStyle.Bold),
				ForeColor = CorSernicNavy,
				BackColor = Color.White,
				Dock = DockStyle.Fill
			};
			_picPreviewAtivo = new PictureBox
			{
				Dock = DockStyle.Fill,
				BackColor = Color.FromArgb(241, 245, 249),
				SizeMode = PictureBoxSizeMode.Zoom
			};
			_picPreviewAtivo.Paint += PicPreviewAtivo_Paint;
			_picPreviewAtivo.MouseDown += PicPreviewAtivo_MouseDown;
			_picPreviewAtivo.MouseMove += PicPreviewAtivo_MouseMove;
			_picPreviewAtivo.MouseUp += PicPreviewAtivo_MouseUp;
			grpPrev.Controls.Add(_picPreviewAtivo);
			pnlCentroPrev.Controls.Add(grpPrev);

			Controls.Add(pnlCentroPrev);
			Controls.Add(pnlFerramentas);
			Controls.Add(pnlSlots);
			Controls.Add(pnlFooter);
			Controls.Add(pnlHeader);
		}

		private static Button CriarBotaoIcone(string texto, Point loc)
		{
			Button b = new Button
			{
				Text = texto,
				Location = loc,
				Size = new Size(36, 34),
				Font = new Font("Segoe UI", 12f, FontStyle.Bold),
				FlatStyle = FlatStyle.Flat,
				BackColor = Color.FromArgb(238, 242, 247),
				ForeColor = CorSernicNavy,
				Cursor = Cursors.Hand
			};
			b.FlatAppearance.BorderColor = CorBordaSuave;
			return b;
		}

		private TrackBar CriarSlider(GroupBox pai, string titulo, int min, int max, int val, ref int y, out Label lblVal)
		{
			Label lblTit = new Label
			{
				Text = titulo,
				Font = new Font("Segoe UI", 7.8f, FontStyle.Regular),
				Location = new Point(12, y),
				AutoSize = true
			};
			lblVal = new Label
			{
				Text = val.ToString(),
				Font = new Font("Segoe UI", 7.8f, FontStyle.Bold),
				ForeColor = CorSernicVermelho,
				Location = new Point(236, y),
				Size = new Size(42, 15),
				TextAlign = ContentAlignment.MiddleRight
			};
			y += 16;
			TrackBar trk = new TrackBar
			{
				Minimum = min,
				Maximum = max,
				Value = val,
				TickFrequency = Math.Max(1, (max - min) / 10),
				Location = new Point(10, y),
				Size = new Size(270, 30),
				AutoSize = false
			};
			Label refLbl = lblVal;
			trk.Scroll += (object s, EventArgs e) =>
			{
				refLbl.Text = trk.Value.ToString();
				AtualizarPrevisualizacao();
			};
			pai.Controls.Add(lblTit);
			pai.Controls.Add(lblVal);
			pai.Controls.Add(trk);
			y += 32;
			return trk;
		}

		private void CarregarImagemSlot(bool isFoto)
		{
			using OpenFileDialog ofd = new OpenFileDialog();
			ofd.Title = isFoto ? "Selecionar Cartão de Foto" : "Selecionar Imagem do Boletim";
			ofd.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
			if (ofd.ShowDialog(this) == DialogResult.OK)
			{
				Image img = Image.FromFile(ofd.FileName);
				if (isFoto)
				{
					_origFoto = img;
					_editarFoto = true;
				}
				else
				{
					_origBoletim = img;
					_editarFoto = false;
				}
				AtualizarPrevisualizacao();
			}
		}

		private void ResetarParametros()
		{
			_atualizando = true;
			_rotBoletim = 0;
			_rotFoto = 0;
			_flipHBoletim = false;
			_flipVBoletim = false;
			_trkBrilho.Value = 0;
			_trkContraste.Value = 0;
			_trkSaturacao.Value = 0;
			_trkDehaze.Value = 0;
			_trkNitidez.Value = 0;
			_trkGama.Value = 100;
			_cmbColorizacao.SelectedIndex = 0;
			_chkEqualizarHist.Checked = false;
			_chkBinarizar.Checked = false;
			_chkInverter.Checked = false;
			_atualizando = false;
			AtualizarPrevisualizacao();
		}

		private void AtualizarPrevisualizacao()
		{
			if (_atualizando) return;

			_lblValBrilho.Text = _trkBrilho.Value.ToString();
			_lblValContraste.Text = _trkContraste.Value.ToString();
			_lblValSaturacao.Text = _trkSaturacao.Value.ToString();
			_lblValDehaze.Text = _trkDehaze.Value + "%";
			_lblValNitidez.Text = _trkNitidez.Value + "%";
			_lblValGama.Text = (_trkGama.Value / 100f).ToString("0.00");

			if (_origBoletim != null)
			{
				_procBoletim?.Dispose();
				_procBoletim = ProcessarImagem(_origBoletim, _rotBoletim, _flipHBoletim, _flipVBoletim);
				_picBoletim.Image = _procBoletim;
			}
			else
			{
				_picBoletim.Image = null;
			}

			if (_origFoto != null)
			{
				_procFoto?.Dispose();
				_procFoto = ProcessarImagem(_origFoto, _rotFoto, false, false);
				_picFoto.Image = _procFoto;
			}
			else
			{
				_picFoto.Image = null;
			}

			_picPreviewAtivo.Image = (_editarFoto && _procFoto != null) ? _procFoto : _procBoletim;
			if (_cropAtivo && _cropInicio.IsEmpty && _picPreviewAtivo.Image != null)
			{
				RectangleF rect = RectImagemPreview();
				float margemX = rect.Width * 0.08f;
				float margemY = rect.Height * 0.08f;
				_cropInicio = new Point((int)(rect.Left + margemX), (int)(rect.Top + margemY));
				_cropFim = new Point((int)(rect.Right - margemX), (int)(rect.Bottom - margemY));
			}
		}

		private RectangleF RectImagemPreview()
		{
			Image imagem = _picPreviewAtivo.Image;
			if (imagem == null || imagem.Width <= 0 || imagem.Height <= 0)
				return RectangleF.Empty;
			float escala = Math.Min(
				_picPreviewAtivo.ClientSize.Width / (float)imagem.Width,
				_picPreviewAtivo.ClientSize.Height / (float)imagem.Height);
			float largura = imagem.Width * escala;
			float altura = imagem.Height * escala;
			return new RectangleF(
				(_picPreviewAtivo.ClientSize.Width - largura) / 2f,
				(_picPreviewAtivo.ClientSize.Height - altura) / 2f,
				largura, altura);
		}

		private Point PontoNormalizadoPreview(Point ponto)
		{
			RectangleF rect = RectImagemPreview();
			if (rect.Width <= 0 || rect.Height <= 0) return Point.Empty;
			return new Point(
				(int)Math.Max(rect.Left, Math.Min(rect.Right, ponto.X)),
				(int)Math.Max(rect.Top, Math.Min(rect.Bottom, ponto.Y)));
		}

		private void PicPreviewAtivo_MouseDown(object sender, MouseEventArgs e)
		{
			if (!_cropAtivo || e.Button != MouseButtons.Left || _picPreviewAtivo.Image == null) return;
			_cropInicio = PontoNormalizadoPreview(e.Location);
			_cropFim = _cropInicio;
			_picPreviewAtivo.Capture = true;
		}

		private void PicPreviewAtivo_MouseMove(object sender, MouseEventArgs e)
		{
			if (!_cropAtivo || !_picPreviewAtivo.Capture) return;
			_cropFim = PontoNormalizadoPreview(e.Location);
			_picPreviewAtivo.Invalidate();
		}

		private void PicPreviewAtivo_MouseUp(object sender, MouseEventArgs e)
		{
			if (!_cropAtivo || !_picPreviewAtivo.Capture) return;
			_picPreviewAtivo.Capture = false;
			_cropFim = PontoNormalizadoPreview(e.Location);
			AplicarCropSelecionado();
		}

		private void PicPreviewAtivo_Paint(object sender, PaintEventArgs e)
		{
			if (!_cropAtivo || _cropInicio.IsEmpty || _cropFim.IsEmpty) return;
			Rectangle rect = Rectangle.FromLTRB(
				Math.Min(_cropInicio.X, _cropFim.X),
				Math.Min(_cropInicio.Y, _cropFim.Y),
				Math.Max(_cropInicio.X, _cropFim.X),
				Math.Max(_cropInicio.Y, _cropFim.Y));
			using var pen = new Pen(CorSernicVermelho, 2f);
			using var brush = new SolidBrush(Color.FromArgb(70, CorSernicDourado));
			e.Graphics.FillRectangle(brush, rect);
			e.Graphics.DrawRectangle(pen, rect);
		}

		private void AplicarCropSelecionado()
		{
			RectangleF rectImagem = RectImagemPreview();
			Image origem = _editarFoto ? _origFoto : _origBoletim;
			if (origem == null || rectImagem.Width <= 0 || rectImagem.Height <= 0) return;

			int x1 = Math.Min(_cropInicio.X, _cropFim.X);
			int y1 = Math.Min(_cropInicio.Y, _cropFim.Y);
			int x2 = Math.Max(_cropInicio.X, _cropFim.X);
			int y2 = Math.Max(_cropInicio.Y, _cropFim.Y);
			if (x2 - x1 < 20 || y2 - y1 < 20) return;

			int xOrigem = (int)((x1 - rectImagem.X) / rectImagem.Width * origem.Width);
			int yOrigem = (int)((y1 - rectImagem.Y) / rectImagem.Height * origem.Height);
			int largura = (int)((x2 - x1) / rectImagem.Width * origem.Width);
			int altura = (int)((y2 - y1) / rectImagem.Height * origem.Height);
			xOrigem = Math.Max(0, Math.Min(origem.Width - 1, xOrigem));
			yOrigem = Math.Max(0, Math.Min(origem.Height - 1, yOrigem));
			largura = Math.Max(1, Math.Min(origem.Width - xOrigem, largura));
			altura = Math.Max(1, Math.Min(origem.Height - yOrigem, altura));

			using var imagemRecortada = new Bitmap(origem);
			var recorte = new Bitmap(largura, altura, PixelFormat.Format24bppRgb);
			using (Graphics graphics = Graphics.FromImage(recorte))
			{
				graphics.DrawImage(imagemRecortada,
					new Rectangle(0, 0, largura, altura),
					new Rectangle(xOrigem, yOrigem, largura, altura),
					GraphicsUnit.Pixel);
			}

			if (_editarFoto)
			{
				_origFoto?.Dispose();
				_origFoto = recorte;
				_rotFoto = 0;
			}
			else
			{
				_origBoletim?.Dispose();
				_origBoletim = recorte;
				_rotBoletim = 0;
				_flipHBoletim = false;
				_flipVBoletim = false;
			}

			_cropAtivo = false;
			_btnCrop.Text = "✂ Selecionar recorte";
			_picPreviewAtivo.Cursor = Cursors.Hand;
			AtualizarPrevisualizacao();
		}

		private Bitmap ProcessarImagem(Image origem, int rotacao, bool flipH, bool flipV)
		{
			Bitmap bmp = new Bitmap(origem.Width, origem.Height, PixelFormat.Format24bppRgb);
			using (Graphics g = Graphics.FromImage(bmp))
			{
				g.InterpolationMode = InterpolationMode.HighQualityBicubic;
				g.DrawImage(origem, 0, 0, origem.Width, origem.Height);
			}

			RotateFlipType rf = RotateFlipType.RotateNoneFlipNone;
			if (rotacao == 90) rf = RotateFlipType.Rotate90FlipNone;
			else if (rotacao == 180) rf = RotateFlipType.Rotate180FlipNone;
			else if (rotacao == 270) rf = RotateFlipType.Rotate270FlipNone;
			if (rf != RotateFlipType.RotateNoneFlipNone) bmp.RotateFlip(rf);
			if (flipH) bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
			if (flipV) bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);

			int w = bmp.Width;
			int h = bmp.Height;
			BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
			int stride = Math.Abs(data.Stride);
			byte[] buf = new byte[stride * h];
			Marshal.Copy(data.Scan0, buf, 0, buf.Length);

			float brilho = _trkBrilho.Value * 1.25f;
			float contrasteFator = (259f * (_trkContraste.Value + 255f)) / (255f * (259f - _trkContraste.Value));
			float satFator = 1f + (_trkSaturacao.Value / 100f);
			float dehaze = _trkDehaze.Value / 100f;
			float gama = Math.Max(0.2f, _trkGama.Value / 100f);
			int modoCor = _cmbColorizacao.SelectedIndex;
			bool equalizar = _chkEqualizarHist.Checked;
			bool binarizar = _chkBinarizar.Checked;
			bool inverter = _chkInverter.Checked;

			byte minLum = 255, maxLum = 0;
			if (equalizar || binarizar)
			{
				for (int y = 0; y < h; y++)
				{
					int row = y * stride;
					for (int x = 0; x < w; x++)
					{
						int idx = row + x * 3;
						byte lum = (byte)((buf[idx + 2] * 299 + buf[idx + 1] * 587 + buf[idx] * 114) / 1000);
						if (lum < minLum) minLum = lum;
						if (lum > maxLum) maxLum = lum;
					}
				}
			}
			float spanLum = Math.Max(1f, maxLum - minLum);
			byte limiarBin = (byte)((minLum + maxLum) / 2);

			byte[] lutGama = new byte[256];
			for (int i = 0; i < 256; i++)
			{
				double norm = i / 255.0;
				lutGama[i] = (byte)Math.Max(0, Math.Min(255, Math.Round(Math.Pow(norm, 1.0 / gama) * 255.0)));
			}

			for (int y = 0; y < h; y++)
			{
				int row = y * stride;
				for (int x = 0; x < w; x++)
				{
					int idx = row + x * 3;
					float b = buf[idx];
					float g = buf[idx + 1];
					float r = buf[idx + 2];

					// Dehaze (aumento de contraste local e remoção de véu acinzentado)
					if (dehaze > 0.01f)
					{
						float minC = Math.Min(r, Math.Min(g, b));
						float airlight = 235f;
						float t = Math.Max(0.25f, 1f - dehaze * 0.75f * (minC / airlight));
						r = (r - airlight * (1f - t)) / t;
						g = (g - airlight * (1f - t)) / t;
						b = (b - airlight * (1f - t)) / t;
					}

					// Brilho e Contraste
					r = contrasteFator * (r + brilho - 128f) + 128f;
					g = contrasteFator * (g + brilho - 128f) + 128f;
					b = contrasteFator * (b + brilho - 128f) + 128f;

					// Saturação
					float lum = 0.299f * r + 0.587f * g + 0.114f * b;
					r = lum + satFator * (r - lum);
					g = lum + satFator * (g - lum);
					b = lum + satFator * (b - lum);

					// Equalização adaptativa linear
					if (equalizar)
					{
						r = (r - minLum) * (255f / spanLum);
						g = (g - minLum) * (255f / spanLum);
						b = (b - minLum) * (255f / spanLum);
					}

					// Colorização / Filtro Espectral
					if (modoCor == 1) // Escala de Cinza Forense
					{
						float gray = 0.299f * r + 0.587f * g + 0.114f * b;
						r = g = b = gray;
					}
					else if (modoCor == 2) // Realce Azul Cobalto
					{
						float gray = 0.299f * r + 0.587f * g + 0.114f * b;
						r = gray * 0.78f;
						g = gray * 0.92f;
						b = Math.Min(255f, gray * 1.15f + 18f);
					}
					else if (modoCor == 3) // Sépia Documental
					{
						float sr = r * 0.393f + g * 0.769f + b * 0.189f;
						float sg = r * 0.349f + g * 0.686f + b * 0.168f;
						float sb = r * 0.272f + g * 0.534f + b * 0.131f;
						r = sr; g = sg; b = sb;
					}
					else if (modoCor == 4) // Canal Verde
					{
						r = b = g;
					}
					else if (modoCor == 5) // Canal Vermelho
					{
						g = b = r;
					}

					byte rb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)r))];
					byte gb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)g))];
					byte bb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)b))];

					if (binarizar)
					{
						byte lFinal = (byte)((rb * 299 + gb * 587 + bb * 114) / 1000);
						byte vBin = (lFinal < limiarBin) ? (byte)0 : (byte)255;
						rb = gb = bb = vBin;
					}

					if (inverter)
					{
						rb = (byte)(255 - rb);
						gb = (byte)(255 - gb);
						bb = (byte)(255 - bb);
					}

					buf[idx] = bb;
					buf[idx + 1] = gb;
					buf[idx + 2] = rb;
				}
			}

			// Sharpness (Nitidez Unsharp Mask 3x3 para realçar cristas papilares)
			float sharp = _trkNitidez.Value / 100f;
			if (sharp > 0.02f && w > 3 && h > 3)
			{
				byte[] copia = (byte[])buf.Clone();
				float amount = sharp * 1.6f;
				for (int y = 1; y < h - 1; y++)
				{
					int row = y * stride;
					int rowUp = (y - 1) * stride;
					int rowDn = (y + 1) * stride;
					for (int x = 1; x < w - 1; x++)
					{
						int c = row + x * 3;
						for (int ch = 0; ch < 3; ch++)
						{
							int center = copia[c + ch];
							int blur = (copia[rowUp + x * 3 + ch] + copia[rowDn + x * 3 + ch] + copia[c - 3 + ch] + copia[c + 3 + ch]) >> 2;
							int val = (int)(center + amount * (center - blur));
							buf[c + ch] = (byte)Math.Max(0, Math.Min(255, val));
						}
					}
				}
			}

			Marshal.Copy(buf, 0, data.Scan0, buf.Length);
			bmp.UnlockBits(data);
			return bmp;
		}
	}
}
