using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Modules;

public class FormCapturaBoletim : Form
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

	private static readonly Color CorObrigatorio = Color.FromArgb(255, 245, 157);

	private static readonly Color CorAdquirido = Color.FromArgb(222, 238, 247);

	private static readonly Color CorCarregando = Color.FromArgb(216, 241, 249);

	private static readonly Color CorPendente = Color.FromArgb(229, 234, 240);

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

	private bool _aAdquirir;

	private bool _cancelamentoPeloUtilizador;

	private bool _popupExibido;

	private const float TamanhoFonteBase = 7.5f;

	private const float EscalaMinima = 0.8f;

	private const float EscalaMaxima = 1f;

	private float _ultimaEscalaEsquerda = -1f;

	private float _ultimaEscalaCentro = -1f;

	private float _ultimaEscalaDireita = -1f;

	private SplitContainer _splitEsquerda;

	private SplitContainer _splitDireita;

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

	private IContainer components;

	private Panel pnlEsquerda;

	private GroupBox pnlParametrosAquisicao;

	private Label lblFonteDesc;

	private Button btnFonteScanner;

	private Label lblBoletimDesc;

	private Label lblBoletimRotulo;

	private ComboBox cmbBoletim;

	private Label lblImpressoesRotulo;

	private ComboBox cmbImpressoes;

	private Label lblParametrosInfo;

	private GroupBox pnlControloAquisicao;

	private Label lblControloSub;

	private ProgressBar prgAquisicao;

	private Button btnIniciarAquisicao;

	private Button btnAdquirir;

	private Button btnReaquisicao;

	private GroupBox pnlImagensAdquiridas;

	private Label lblItemFormMz;

	private Label lblItemFoto;

	private Label lblItemFoto1;

	private Label lblItemFoto2;

	private Panel pnlTratamentoEsquerda;

	private GroupBox grpControloGrupo;

	private CheckBox chkSelecionarLinha;

	private CheckBox chkSelecionarTudo;

	private GroupBox grpIsencoes;

	private Label lblIsencoesRotulo;

	private ComboBox cmbIsencoes;

	private GroupBox grpMostrarZonas;

	private CheckBox chkMostrarZonasDedos;

	private Button btnCancelarInferior;

	private Panel pnlDireita;

	private GroupBox grpDadosDemograficos;

	private Panel pnlCamposDemograficos;

	private Label lblTipoRegisto;

	private ComboBox cmbTipoRegisto;

	private Label lblProcurado;

	private ComboBox cmbProcurado;

	private Label lblNumeroRegisto;

	private TextBox txtNumeroRegisto;

	private Label lblNumeroAuto;

	private TextBox txtNumeroAuto;

	private Label lblNumeroProcesso;

	private TextBox txtNumeroProcesso;

	private Label lblNomeCompleto;

	private TextBox txtNomeCompleto;

	private Label lblAlcunha;

	private TextBox txtAlcunha;

	private Label lblNomePai;

	private TextBox txtNomePai;

	private Label lblNomeMae;

	private TextBox txtNomeMae;

	private Label lblDataNascimento;

	private TextBox txtDataNascimento;

	private Label lblNumeroBi;

	private TextBox txtNumeroBi;

	private Label lblNacionalidade;

	private ComboBox cmbNacionalidade;

	private Label lblNaturalidade;

	private TextBox txtNaturalidade;

	private Label lblProvincia;

	private TextBox txtProvincia;

	private Label lblDistrito;

	private TextBox txtDistrito;

	private Label lblPostoAdm;

	private TextBox txtPostoAdm;

	private Label lblLocalidade;

	private TextBox txtLocalidade;

	private TextBox txtResidencia;

	private Label lblResidencia;

	private Label lblEstadoCivil;

	private ComboBox cmbEstadoCivil;

	private Label lblSexo;

	private ComboBox cmbSexo;

	private Label lblInfracoes;

	private CheckedListBox clbInfracoes;

	private Panel pnlFerramentasDireita;

	private Button btnTabFotos;

	private Button btnFerramentasEdicao;

	private Label lblSemFotoSelecionada;

	private CheckBox chkOpcaoRosto;

	private Panel pnlPesquisaDireita;

	private GroupBox grpParametrosPesquisa;

	private Label lblAdicionarUlf;

	private ComboBox cmbAdicionarUlf;

	private Label lblBasesPesquisa;

	private CheckedListBox clbBasesPesquisa;

	private Panel pnlRodapeDireita;

	private Button btnVoltar;

	private Button btnSeguinte;

	private Panel pnlCentro;

	private GroupBox grpImagem;

	private Label lblImagemMeta;

	private PictureBox picImagemBoletim;

	private Panel pnlRodapeCentro;

	private GroupBox grpNavegador;

	private PictureBox picNavegador;

	private GroupBox grpZoom;

	private Label lblZoomModo;

	private TrackBar trkZoom;

	private NumericUpDown numZoom;

	private Timer tmrAquisicao;

	public FormCapturaBoletim()
	{
		InitializeComponent();
		TornarPaineisRedimensionaveis();
		PrepararEscalaResponsiva();
		PopularNacionalidades();
		_menuFonte = CriarMenuFonte();
		_scanner.DigitalizacaoConcluida += Scanner_DigitalizacaoConcluida;
		_scanner.EstadoAlterado += Scanner_EstadoAlterado;
		FormClosed += (object s, FormClosedEventArgs e) =>
		{
			_scanner.Dispose();
		};
		picImagemBoletim.MouseDown += PicImagemBoletim_MouseDown;
		picImagemBoletim.MouseMove += PicImagemBoletim_MouseMove;
		picImagemBoletim.MouseUp += PicImagemBoletim_MouseUp;
		picImagemBoletim.MouseWheel += PicImagemBoletim_MouseWheel;
	}

	public FormCapturaBoletim(Usuario utilizador)
		: this()
	{
		_utilizador = utilizador;
	}

	public void ConfigurarArea(Rectangle area)
	{
		StartPosition = FormStartPosition.Manual;
		Location = area.Location;
		MinimumSize = new Size(640, 360);
		Size = area.Size;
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
		txtNumeroRegisto.Text = _idRegisto;
	}

	private void AplicarEtapa(EtapaFluxo etapa)
	{
		_etapaAtual = etapa;
		bool visible = etapa == EtapaFluxo.AquisicaoEDemograficos;
		bool visible2 = etapa == EtapaFluxo.TratamentoESegmentacao;
		bool flag = etapa == EtapaFluxo.PesquisaESubmeter;
		pnlParametrosAquisicao.Visible = visible;
		pnlControloAquisicao.Visible = visible;
		pnlImagensAdquiridas.Visible = visible;
		pnlTratamentoEsquerda.Visible = visible2;
		grpDadosDemograficos.Visible = visible;
		pnlFerramentasDireita.Visible = visible2;
		pnlPesquisaDireita.Visible = flag;
		if (_splitEsquerda != null)
		{
			_splitEsquerda.Panel1Collapsed = flag;
		}
		btnSeguinte.Text = (flag ? "Submeter" : "Seguinte");
		picImagemBoletim.Invalidate();
		AtualizarEscalaResponsiva();
	}

	private void AtualizarCabecalho()
	{
		string text = _utilizador?.NomeExibicao ?? "Utilizador";
		string text2 = _utilizador?.Perfil ?? "Sem Perfil";
		Text = "SIBINAC - Captura de boletim -- Usuário Actual: " + text + "@" + text2 + " / Registo, ID: " + _idRegisto;
	}

	private void AtualizarResumoParametros()
	{
		string text = cmbBoletim.SelectedItem?.ToString() ?? "Cartão MZ";
		string text2 = cmbImpressoes.SelectedItem?.ToString() ?? "Somente dedos";
		lblBoletimDesc.Text = "• boletim (" + text + ", " + text2 + ")\r\nSelecionar o formato e impressões.";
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
			btnIniciarAquisicao.BackColor = Color.FromArgb(200, 50, 50);
			btnIniciarAquisicao.ForeColor = Color.White;
			prgAquisicao.Visible = true;
			prgAquisicao.Style = ProgressBarStyle.Marquee;
			lblControloSub.Text = "A digitalizar...";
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
				string resolucao = (string.IsNullOrWhiteSpace(resultado.Resolucao) ? "500 ppi" : resultado.Resolucao);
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
		btnIniciarAquisicao.UseVisualStyleBackColor = true;
		btnIniciarAquisicao.BackColor = Color.Empty;
		btnIniciarAquisicao.ForeColor = SystemColors.ControlText;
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
		label.Text = text + "\r\n" + estado + "\r\nResolução: " + resolucao + "\r\nTamanho: " + tamanho;
	}

	private void MostrarImagemSlot(string slot)
	{
		_slotAtivo = slot;
		if (_imagensPorSlot.TryGetValue(slot, out var value))
		{
			picImagemBoletim.Image = value;
			picNavegador.Image = value;
			lblImagemMeta.Text = _metaPorSlot[slot];
		}
		else
		{
			picImagemBoletim.Image = null;
			picNavegador.Image = null;
			lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
		}
		picImagemBoletim.Invalidate();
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
		picImagemBoletim.Invalidate();
	}

	private void ChkSelecionarTudo_CheckedChanged(object sender, EventArgs e)
	{
		picImagemBoletim.Invalidate();
	}

	private void ChkMostrarZonasDedos_CheckedChanged(object sender, EventArgs e)
	{
		picImagemBoletim.Invalidate();
	}

	private void BtnTabFotos_Click(object sender, EventArgs e)
	{
		btnTabFotos.BackColor = CorAdquirido;
		btnFerramentasEdicao.BackColor = CorPendente;
		lblSemFotoSelecionada.Text = (_imagensPorSlot.ContainsKey("Foto") ? "Foto do boletim disponível" : "Nenhuma foto selecionada");
	}

	private void BtnFerramentasEdicao_Click(object sender, EventArgs e)
	{
		btnFerramentasEdicao.BackColor = CorAdquirido;
		btnTabFotos.BackColor = CorPendente;
		lblSemFotoSelecionada.Text = "Segmentação e zonas ativas no boletim";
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
		if (_etapaAtual != EtapaFluxo.PesquisaESubmeter && chkMostrarZonasDedos.Checked)
		{
			DesenharRois(graphics, rectangleF);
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
			Image image = Image.FromFile(openFileDialog.FileName);
			string tamanho = $"{image.Width} x {image.Height}";
			ConcluirAquisicaoSlot(_slotAtivo, image, tamanho, "500 ppi");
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
			string tamanho = $"{image.Width} x {image.Height}";
			ConcluirAquisicaoSlot(_slotAtivo, image, tamanho, "500 ppi");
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
			ConcluirAquisicaoSlot(_slotAtivo, GerarBoletimDemonstracao(), $"{fileInfo.Length} bytes", "500 ppi");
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
			if (ValidarDadosDemograficos())
			{
				if (picImagemBoletim.Image == null)
				{
					ConcluirAquisicaoSlot(_slotAtivo, GerarBoletimDemonstracao(), "4150 x 5850", "500 ppi");
				}
				AplicarEtapa(EtapaFluxo.TratamentoESegmentacao);
			}
		}
		else if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
		{
			AplicarEtapa(EtapaFluxo.PesquisaESubmeter);
		}
		else
		{
			SubmeterBoletim();
		}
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
		List<string> list = new List<string>();
		foreach (object checkedItem in clbBasesPesquisa.CheckedItems)
		{
			list.Add(checkedItem.ToString());
		}
		try
		{
			BoletimCaptura boletimCaptura = MontarBoletimCaptura();
			DatabaseService.RegistarBoletim(boletimCaptura, _utilizador?.Id);
			MessageBox.Show("Boletim registado com sucesso.\r\n\r\nNúmero de Registo: " + boletimCaptura.NumeroRegisto + "\r\nAdicionar ao ULF: " + boletimCaptura.AdicionarUlf + "\r\nBases a pesquisar: " + string.Join(", ", boletimCaptura.BasesPesquisa) + "\r\n" + $"Zonas de segmentação: {boletimCaptura.Zonas.Count}", "SIBINAC — Submeter Boletim", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Não foi possível gravar o boletim na base de dados.\r\n" + ex.Message, "SIBINAC — Erro de Base de Dados", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	private BoletimCaptura MontarBoletimCaptura()
	{
		BoletimCaptura boletimCaptura = new BoletimCaptura
		{
			NumeroRegisto = txtNumeroRegisto.Text.Trim(),
			TipoRegisto = cmbTipoRegisto.SelectedItem?.ToString(),
			Procurado = cmbProcurado.SelectedItem?.ToString(),
			Workflow = "Captura de Boletim",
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
			Fonte = _fonteAtual,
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
		foreach (RoiRegiao roi in _rois)
		{
			boletimCaptura.Zonas.Add(new ZonaSegmentacao
			{
				Codigo = roi.Codigo,
				X = roi.Area.X,
				Y = roi.Area.Y,
				Largura = roi.Area.Width,
				Altura = roi.Area.Height,
				Angulo = roi.Angulo,
				Selecionada = roi.Selecionada
			});
		}
		foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
		{
			boletimCaptura.Zonas.Add(new ZonaSegmentacao
			{
				Codigo = za.Codigo,
				X = za.Area.X,
				Y = za.Area.Y,
				Largura = za.Area.Width,
				Altura = za.Area.Height,
				Angulo = za.Angulo,
				Selecionada = za.Selecionada
			});
		}
		foreach (KeyValuePair<string, Image> item in _imagensPorSlot)
		{
			boletimCaptura.ImagensPorSlot[item.Key] = $"{item.Value?.Width ?? 0}x{item.Value?.Height ?? 0}";
		}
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
				RoiRegiao roiRegiao = _rois.Find((RoiRegiao r) => r.Codigo == z.Codigo);
				if (roiRegiao != null)
				{
					roiRegiao.Area = new RectangleF(z.X, z.Y, z.Largura, z.Altura);
					roiRegiao.Angulo = z.Angulo;
					roiRegiao.Selecionada = z.Selecionada;
					continue;
				}
				ZonaAmarelaRegiao za = _zonasAmarelas.Find((ZonaAmarelaRegiao a) => a.Codigo == z.Codigo);
				if (za != null)
				{
					za.Area = new RectangleF(z.X, z.Y, z.Largura, z.Altura);
					za.Angulo = z.Angulo;
					za.Selecionada = z.Selecionada;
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
		int num = Math.Max(360, ClientSize.Height);
		int num2 = pnlEsquerda.Width;
		int num3 = pnlDireita.Width;
		int num4 = Math.Max(400, ClientSize.Width - num2 - num3 - 12);
		Controls.Remove(pnlEsquerda);
		Controls.Remove(pnlCentro);
		Controls.Remove(pnlDireita);
		pnlEsquerda.Dock = DockStyle.Fill;
		pnlCentro.Dock = DockStyle.Fill;
		pnlDireita.Dock = DockStyle.Fill;
		int num5 = num4 + num3 + 6;
		_splitDireita = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 6,
			BackColor = Color.FromArgb(203, 213, 225),
			Size = new Size(num5, num)
		};
		_splitDireita.Panel1MinSize = 280;
		_splitDireita.Panel2MinSize = 160;
		_splitDireita.Panel1.Controls.Add(pnlCentro);
		_splitDireita.Panel2.Controls.Add(pnlDireita);
		DefinirSplitterDistance(_splitDireita, num4);
		_splitEsquerda = new SplitContainer
		{
			Dock = DockStyle.Fill,
			Orientation = Orientation.Vertical,
			SplitterWidth = 6,
			BackColor = Color.FromArgb(203, 213, 225),
			Size = new Size(ClientSize.Width, num)
		};
		_splitEsquerda.Panel1MinSize = 150;
		_splitEsquerda.Panel2MinSize = 460;
		_splitEsquerda.Panel1.Controls.Add(pnlEsquerda);
		_splitEsquerda.Panel2.Controls.Add(_splitDireita);
		DefinirSplitterDistance(_splitEsquerda, num2);
		Controls.Add(_splitEsquerda);
		_splitEsquerda.BringToFront();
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
			int num = _splitEsquerda.Width - _splitEsquerda.Panel2MinSize - _splitEsquerda.SplitterWidth;
			if (num >= _splitEsquerda.Panel1MinSize)
			{
				_splitEsquerda.SplitterDistance = Math.Min(252, num);
			}
			int val = _splitDireita.Width - _splitDireita.Panel1MinSize - _splitDireita.SplitterWidth;
			int num2 = Math.Max(_splitDireita.Panel2MinSize, Math.Min(368, val));
			int val2 = _splitDireita.Width - num2 - _splitDireita.SplitterWidth;
			int val3 = _splitDireita.Width - _splitDireita.Panel2MinSize - _splitDireita.SplitterWidth;
			_splitDireita.SplitterDistance = Math.Max(_splitDireita.Panel1MinSize, Math.Min(val2, val3));
		}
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
			AplicarEscalaPainelSeMudou(pnlEsquerda, 252, 720, ref _ultimaEscalaEsquerda);
			AplicarEscalaPainelSeMudou(pnlCentro, 628, 720, ref _ultimaEscalaCentro);
			AplicarEscalaPainelSeMudou(pnlDireita, 368, 720, ref _ultimaEscalaDireita);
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

	private RectangleF RoiParaCliente(RoiRegiao roi)
	{
		return NormalizadoParaCliente(roi.Area);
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

	private static bool ZonaAmarelaBloqueada(string codigo)
	{
		return codigo == "RT" || codigo == "RI" || codigo == "RM" || codigo == "RR" || codigo == "RL"
			|| codigo == "LT" || codigo == "LI" || codigo == "LM" || codigo == "LR" || codigo == "LL";
	}

	private ZonaAmarelaRegiao ZonaAmarelaNaPosicao(Point p)
	{
		if (_etapaAtual != EtapaFluxo.TratamentoESegmentacao)
		{
			return null;
		}
		for (int num = _zonasAmarelas.Count - 1; num >= 0; num--)
		{
			if (ZonaAmarelaBloqueada(_zonasAmarelas[num].Codigo))
			{
				continue;
			}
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
				float margemAzul = 0.008f;
				if (roi.Codigo == "LT-S" || roi.Codigo == "RT-S")
				{
					float cx = det.CaixaAlinhada.X + det.CaixaAlinhada.Width / 2f;
					float cy = det.CaixaAlinhada.Y + det.CaixaAlinhada.Height / 2f;
					float w = Math.Max(0.05f, det.LarguraRotacionada + margemAzul * 2f);
					float h = Math.Max(0.06f, det.AlturaRotacionada + margemAzul * 2f);
					roi.Area = LimitarRectNormalizado(new RectangleF(cx - w / 2f, cy - h / 2f, w, h));
					roi.Angulo = det.Angulo;
				}
				else
				{
					RectangleF azul = new RectangleF(
						det.CaixaAlinhada.X - margemAzul,
						det.CaixaAlinhada.Y - margemAzul,
						det.CaixaAlinhada.Width + margemAzul * 2f,
						det.CaixaAlinhada.Height + margemAzul * 2f);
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
			float margem = 0.010f;
			RectangleF caixa = new RectangleF(
				minX - margem,
				minY - margem,
				(maxX - minX) + margem * 2f,
				(maxY - minY) + margem * 2f);
			roi.Area = LimitarRectNormalizado(caixa);
			roi.Angulo = (float)(somaAng / encontrados);
		}
	}

	private static RectangleF LimitarRectNormalizado(RectangleF r)
	{
		float x = Math.Max(0f, Math.Min(0.98f, r.X));
		float y = Math.Max(0f, Math.Min(0.98f, r.Y));
		float w = Math.Max(0.02f, Math.Min(1f - x, r.Width));
		float h = Math.Max(0.02f, Math.Min(1f - y, r.Height));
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
		// Ângulos base de cada uma das 8 alças (0=TL, 1=TC, 2=TR, 3=BR, 4=BC, 5=BL, 6=ML, 7=MR)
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
		if (_etapaAtual != EtapaFluxo.PesquisaESubmeter)
		{
			// 1. Verificar primeiro as alças (handles) de caixas já selecionadas (amarelas primeiro, depois azuis)
			if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
			{
				for (int i = _zonasAmarelas.Count - 1; i >= 0; i--)
				{
					ZonaAmarelaRegiao za = _zonasAmarelas[i];
					if (!za.Selecionada || ZonaAmarelaBloqueada(za.Codigo)) continue;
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
			}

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

			// 2. Verificar clique no interior ou borda de uma sub-zona amarela
			if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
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

			// 3. Verificar clique numa delimitação azul (mãe)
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

			// Clique fora desmarca seleção ativa
			DesmarcarTodasSelecoes();
			picImagemBoletim.Invalidate();
		}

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
			if (_etapaAtual != EtapaFluxo.PesquisaESubmeter)
			{
				// Verificar hover nas alças das caixas amarelas selecionadas
				if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
				{
					for (int i = _zonasAmarelas.Count - 1; i >= 0; i--)
					{
						ZonaAmarelaRegiao za = _zonasAmarelas[i];
						if (!za.Selecionada || ZonaAmarelaBloqueada(za.Codigo)) continue;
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
				}

				// Verificar hover nas alças das caixas azuis selecionadas (seta dupla em cada ponto)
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

				// Hover sobre sub-zona amarela
				if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
				{
					ZonaAmarelaRegiao zaHover = ZonaAmarelaNaPosicao(e.Location);
					if (zaHover != null)
					{
						picImagemBoletim.Cursor = Cursors.SizeAll;
						return;
					}
				}

				// Hover sobre caixa azul
				RoiRegiao roiHover = RoiNaPosicao(e.Location);
				if (roiHover != null)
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
			picImagemBoletim.Cursor = Cursors.Default;
			return;
		}

		RectangleF rectImg = RectImagemCliente();
		if (rectImg.IsEmpty || rectImg.Width <= 0f || rectImg.Height <= 0f)
		{
			return;
		}

		// Manipulação de sub-zona amarela (independente das delimitações azuis mães)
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

		// Manipulação de delimitação azul (mãe)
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

		// Alças: 0=TL, 1=TC, 2=TR, 3=BR, 4=BC, 5=BL, 6=ML, 7=MR
		switch (handleAtivo)
		{
			case 0: // Top-Left
				left = Math.Min(right - 8f, rat.X);
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 1: // Top-Center
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 2: // Top-Right
				right = Math.Max(left + 8f, rat.X);
				top = Math.Min(bottom - 8f, rat.Y);
				break;
			case 3: // Bottom-Right
				right = Math.Max(left + 8f, rat.X);
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 4: // Bottom-Center
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 5: // Bottom-Left
				left = Math.Min(right - 8f, rat.X);
				bottom = Math.Max(top + 8f, rat.Y);
				break;
			case 6: // Middle-Left
				left = Math.Min(right - 8f, rat.X);
				break;
			case 7: // Middle-Right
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

	private void DesenharRois(Graphics g, RectangleF rectImagem)
	{
		InicializarRois();
		GarantirRoisAjustados();
		GarantirZonasInteresse();
		using Pen pen = new Pen(Color.FromArgb(0, 140, 220), 2f);
		using Pen penSelecionado = new Pen(Color.FromArgb(0, 90, 160), 3f);
		using Pen penAmarelo = new Pen(Color.FromArgb(235, 200, 30), 2.2f);
		using Pen penAmareloSelecionado = new Pen(Color.FromArgb(217, 119, 6), 3f);
		using Pen caneta = new Pen(Color.FromArgb(30, 41, 59), 1.2f);
		using Font font = new Font("Segoe UI", 8f, FontStyle.Bold);
		using SolidBrush brush = new SolidBrush(Color.FromArgb(15, 35, 60));
		using SolidBrush brushEtiqueta = new SolidBrush(Color.FromArgb(245, 248, 252));
		using SolidBrush fundoAlca = new SolidBrush(Color.White);
		using SolidBrush fundoAlcaAmarela = new SolidBrush(Color.FromArgb(254, 249, 195));

		// Desenhar delimitações azuis (mães)
		foreach (RoiRegiao roi in _rois)
		{
			RectangleF rectangleF = NormalizadoParaCliente(roi.Area);
			if (rectangleF.IsEmpty)
			{
				continue;
			}
			DesenharEtiqueta(g, font, brushEtiqueta, brush, roi.Codigo, rectangleF.X + 2f, rectangleF.Y + 2f);
			if (Math.Abs(roi.Angulo) > 0.01f)
			{
				DrawRotatedRectangle(g, rectangleF, roi.Angulo, roi.Selecionada ? penSelecionado : pen);
			}
			else
			{
				g.DrawRectangle(roi.Selecionada ? penSelecionado : pen, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
			}
			if (roi.Selecionada)
			{
				PointF[] alcas = PosicoesAlcas(roi.Angulo, rectangleF);
				PointF topo = PontoRotacionado(rectangleF, roi.Angulo, rectangleF.X + rectangleF.Width / 2f, rectangleF.Y);
				g.DrawLine(caneta, topo.X, topo.Y, alcas[8].X, alcas[8].Y);
				DesenharAlcasCaixa(g, roi.Angulo, rectangleF, caneta, fundoAlca);
			}
		}

		// Desenhar sub-zonas amarelas em todas as impressões (mão direita, mão esquerda, polegares e blocos simultâneos) na etapa de tratamento
		if (_etapaAtual != EtapaFluxo.TratamentoESegmentacao || _zonasAmarelas == null)
		{
			return;
		}
		foreach (ZonaAmarelaRegiao za in _zonasAmarelas)
		{
			RectangleF rectangleF2 = NormalizadoParaCliente(za.Area);
			if (rectangleF2.IsEmpty)
			{
				continue;
			}
			PointF posEtiqueta = PontoRotacionado(rectangleF2, za.Angulo, rectangleF2.X + 2f, rectangleF2.Bottom - 16f);
			DesenharEtiqueta(g, font, brushEtiqueta, brush, za.Codigo + " •", posEtiqueta.X, posEtiqueta.Y);
			if (Math.Abs(za.Angulo) > 0.01f)
			{
				DrawRotatedRectangle(g, rectangleF2, za.Angulo, za.Selecionada ? penAmareloSelecionado : penAmarelo);
			}
			else
			{
				g.DrawRectangle(za.Selecionada ? penAmareloSelecionado : penAmarelo, rectangleF2.X, rectangleF2.Y, rectangleF2.Width, rectangleF2.Height);
			}
			if (za.Selecionada && !ZonaAmarelaBloqueada(za.Codigo))
			{
				PointF[] alcasZa = PosicoesAlcas(za.Angulo, rectangleF2);
				PointF topoZa = PontoRotacionado(rectangleF2, za.Angulo, rectangleF2.X + rectangleF2.Width / 2f, rectangleF2.Y);
				g.DrawLine(caneta, topoZa.X, topoZa.Y, alcasZa[8].X, alcasZa[8].Y);
				DesenharAlcasCaixa(g, za.Angulo, rectangleF2, caneta, fundoAlcaAmarela);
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
			RectangleF rectangleF = new RectangleF(alcas[i].X - 3.5f, alcas[i].Y - 3.5f, 7f, 7f);
			g.FillRectangle(fundo, rectangleF);
			g.DrawRectangle(caneta, rectangleF.X, rectangleF.Y, rectangleF.Width, rectangleF.Height);
		}
		RectangleF rectangleF2 = new RectangleF(alcas[8].X - 4.5f, alcas[8].Y - 4.5f, 9f, 9f);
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
			float num = ((i == 8) ? 8f : 7f);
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
		RectangleF rectangleF = new RectangleF(x, y, sizeF.Width + 6f, sizeF.Height + 2f);
		g.FillRectangle(fundo, rectangleF);
		g.DrawString(rotulo, font, texto, x + 3f, y);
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

		// Preservar ajustes manuais nas delimitações amarelas se a imagem for a mesma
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
						anterior.Area = ConterDentroDoRoiAzul(anterior, roi);
						_zonasAmarelas.Add(anterior);
					}
					else
					{
						RectangleF areaAmarela = (detSub != null && !detSub.CaixaAlinhada.IsEmpty)
							? detSub.CaixaAlinhada
							: sub;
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

			// Criar delimitação amarela interna para cada impressão individual (mão direita, mão esquerda e polegares)
			if (existentes.TryGetValue(roi.Codigo, out ZonaAmarelaRegiao anteriorIndividual))
			{
				anteriorIndividual.Area = ConterDentroDoRoiAzul(anteriorIndividual, roi);
				_zonasAmarelas.Add(anteriorIndividual);
			}
			else
			{
				RectangleF areaPadraoInterna = EncaixarZonaInternaPadrao(roi.Area, roi.Codigo);
				RectangleF areaAmarelaIndiv = (det != null && !det.CaixaAlinhada.IsEmpty)
					? det.CaixaAlinhada
					: areaPadraoInterna;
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

	private static RectangleF ConterDentroDoRoiAzul(ZonaAmarelaRegiao za, RoiRegiao roiAzul)
	{
		RectangleF a = za.Area;
		RectangleF p = roiAzul.Area;
		float w = Math.Min(a.Width, p.Width);
		float h = Math.Min(a.Height, p.Height);
		float cx = Math.Max(p.X + w / 2f, Math.Min(p.X + p.Width - w / 2f, a.X + a.Width / 2f));
		float cy = Math.Max(p.Y + h / 2f, Math.Min(p.Y + p.Height - h / 2f, a.Y + a.Height / 2f));
		return new RectangleF(cx - w / 2f, cy - h / 2f, w, h);
	}

	private static RectangleF EncaixarZonaInternaPadrao(RectangleF areaRoi, string codigo)
	{
		float padX = areaRoi.Width * 0.10f;
		float padTop = areaRoi.Height * 0.16f;
		float padBottom = areaRoi.Height * 0.10f;
		if (codigo == "LT-S" || codigo == "RT-S")
		{
			padX = areaRoi.Width * 0.12f;
			padTop = areaRoi.Height * 0.18f;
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
			float escala = Math.Min(1f, 260f / Math.Max(rw, rh));
			int sw = Math.Max(20, (int)(rw * escala));
			int sh = Math.Max(20, (int)(rh * escala));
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

			// Suavizar projeção horizontal para localizar os 3 vales entre os 4 dedos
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
				int janela = Math.Max(4, (int)(sw * 0.085f));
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
					float pad = 0.012f;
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

	private static RectangleF DetetarZonaInteresse(Image imagem, RectangleF areaRoi)
	{
		ZonaDetetada det = DetetarZonaInteresseDetalhada(imagem, areaRoi, ignorarTopoCabecalho: true);
		return det != null ? det.CaixaAlinhada : RectangleF.Empty;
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

		float num = Math.Min(1f, 240f / (float)Math.Max(rw, rh));
		int sw = Math.Max(10, (int)(rw * num));
		int sh = Math.Max(10, (int)(rh * num));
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

		// Filtrar píxeis isolados (exige densidade local numa vizinhança 3x3)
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

		if (escuro < sw * sh * 0.015 || escuro > sw * sh * 0.85)
		{
			return null;
		}

		int[] contagemLinha = new int[sh];
		int[] contagemColuna = new int[sw];
		int maxLinha = 0;
		int maxColuna = 0;

		for (int j = 0; j < sh; j++)
		{
			int c = 0;
			for (int k = 0; k < sw; k++)
			{
				if (limpa[j, k])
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

		// Cortar margens com ruído residual usando projeção horizontal e vertical
		int corteLinha = Math.Max(2, (int)(maxLinha * 0.18f));
		int corteColuna = Math.Max(2, (int)(maxColuna * 0.15f));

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

		// Refinar limites exatos dentro da janela recortada e acumular momentos para ângulo
		int exactMinX = sw, exactMaxX = -1, exactMinY = sh, exactMaxY = -1;
		double sumX = 0, sumY = 0;
		int countPts = 0;

		for (int n = minY; n <= maxY; n++)
		{
			for (int c = minX; c <= maxX; c++)
			{
				if (limpa[n, c])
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

		if (countPts < 30 || exactMaxX <= exactMinX || exactMaxY <= exactMinY)
		{
			return null;
		}

		int num4 = exactMaxX - exactMinX + 1;
		int num5 = exactMaxY - exactMinY + 1;
		if (num4 < sw * 0.10f || num5 < sh * 0.08f)
		{
			return null;
		}

		// Calcular orientação principal (PCA / covariância) e dimensões no eixo principal
		double meanX = sumX / countPts;
		double meanY = sumY / countPts;
		double sxx = 0, syy = 0, sxy = 0;

		for (int n = exactMinY; n <= exactMaxY; n++)
		{
			for (int c = exactMinX; c <= exactMaxX; c++)
			{
				if (limpa[n, c])
				{
					double dx = c - meanX;
					double dy = n - meanY;
					sxx += dx * dx;
					syy += dy * dy;
					sxy += dx * dy;
				}
			}
		}

		// Ângulo do eixo maior em relação à vertical do dedo
		double theta = 0.5 * Math.Atan2(2.0 * sxy, sxx - syy);
		double anguloGraus = theta * (180.0 / Math.PI);
		// Normalizar para que dedos verticais fiquem próximos de 0°
		if (anguloGraus > 45.0) anguloGraus -= 90.0;
		else if (anguloGraus < -45.0) anguloGraus += 90.0;

		// Ignorar micro-inclinações (< 4°) para manter caixas limpas nos dedos retos
		if (Math.Abs(anguloGraus) < 4.0)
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
				if (limpa[n, c])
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
		float padNorm = 0.003f;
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

	private static bool[,] ConstruirMascaraTintaLimpa(byte[] lum, int sw, int sh, bool ignorarTopoCabecalho)
	{
		int[] histograma = new int[256];
		for (int i = 0; i < lum.Length; i++)
		{
			histograma[lum[i]]++;
		}
		int limiarOtsu = LimiarOtsu(histograma);
		// Ajustar ligeiramente o limiar de Otsu para não capturar sombras cinzentas do papel
		int limiar = Math.Max(45, Math.Min(195, limiarOtsu - 6));

		bool[,] mask = new bool[sh, sw];
		int topoIgnorado = ignorarTopoCabecalho ? Math.Max(1, (int)(sh * 0.07f)) : 0;
		int rodapeIgnorado = ignorarTopoCabecalho ? Math.Max(1, (int)(sh * 0.05f)) : 0;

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

		// Remover linhas horizontais e verticais contínuas (bordas da grelha do boletim)
		for (int j = 0; j < sh; j++)
		{
			int escurosLinha = 0;
			for (int k = 0; k < sw; k++)
			{
				if (mask[j, k]) escurosLinha++;
			}
			if (escurosLinha > sw * 0.72f)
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
			if (escurosColuna > sh * 0.72f)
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

	protected override void Dispose(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SibinacDesktop.Forms.Modules.FormCapturaBoletim));
		this.pnlEsquerda = new System.Windows.Forms.Panel();
		this.pnlTratamentoEsquerda = new System.Windows.Forms.Panel();
		this.grpMostrarZonas = new System.Windows.Forms.GroupBox();
		this.chkMostrarZonasDedos = new System.Windows.Forms.CheckBox();
		this.grpIsencoes = new System.Windows.Forms.GroupBox();
		this.cmbIsencoes = new System.Windows.Forms.ComboBox();
		this.lblIsencoesRotulo = new System.Windows.Forms.Label();
		this.grpControloGrupo = new System.Windows.Forms.GroupBox();
		this.chkSelecionarTudo = new System.Windows.Forms.CheckBox();
		this.chkSelecionarLinha = new System.Windows.Forms.CheckBox();
		this.pnlImagensAdquiridas = new System.Windows.Forms.GroupBox();
		this.lblItemFoto2 = new System.Windows.Forms.Label();
		this.lblItemFoto1 = new System.Windows.Forms.Label();
		this.lblItemFoto = new System.Windows.Forms.Label();
		this.lblItemFormMz = new System.Windows.Forms.Label();
		this.pnlControloAquisicao = new System.Windows.Forms.GroupBox();
		this.prgAquisicao = new System.Windows.Forms.ProgressBar();
		this.btnReaquisicao = new System.Windows.Forms.Button();
		this.btnAdquirir = new System.Windows.Forms.Button();
		this.btnIniciarAquisicao = new System.Windows.Forms.Button();
		this.lblControloSub = new System.Windows.Forms.Label();
		this.pnlParametrosAquisicao = new System.Windows.Forms.GroupBox();
		this.lblParametrosInfo = new System.Windows.Forms.Label();
		this.cmbImpressoes = new System.Windows.Forms.ComboBox();
		this.lblImpressoesRotulo = new System.Windows.Forms.Label();
		this.cmbBoletim = new System.Windows.Forms.ComboBox();
		this.lblBoletimRotulo = new System.Windows.Forms.Label();
		this.lblBoletimDesc = new System.Windows.Forms.Label();
		this.btnFonteScanner = new System.Windows.Forms.Button();
		this.lblFonteDesc = new System.Windows.Forms.Label();
		this.btnCancelarInferior = new System.Windows.Forms.Button();
		this.pnlDireita = new System.Windows.Forms.Panel();
		this.pnlPesquisaDireita = new System.Windows.Forms.Panel();
		this.grpParametrosPesquisa = new System.Windows.Forms.GroupBox();
		this.clbBasesPesquisa = new System.Windows.Forms.CheckedListBox();
		this.lblBasesPesquisa = new System.Windows.Forms.Label();
		this.cmbAdicionarUlf = new System.Windows.Forms.ComboBox();
		this.lblAdicionarUlf = new System.Windows.Forms.Label();
		this.pnlFerramentasDireita = new System.Windows.Forms.Panel();
		this.chkOpcaoRosto = new System.Windows.Forms.CheckBox();
		this.lblSemFotoSelecionada = new System.Windows.Forms.Label();
		this.btnFerramentasEdicao = new System.Windows.Forms.Button();
		this.btnTabFotos = new System.Windows.Forms.Button();
		this.grpDadosDemograficos = new System.Windows.Forms.GroupBox();
		this.pnlCamposDemograficos = new System.Windows.Forms.Panel();
		this.clbInfracoes = new System.Windows.Forms.CheckedListBox();
		this.lblInfracoes = new System.Windows.Forms.Label();
		this.cmbSexo = new System.Windows.Forms.ComboBox();
		this.lblSexo = new System.Windows.Forms.Label();
		this.cmbEstadoCivil = new System.Windows.Forms.ComboBox();
		this.lblEstadoCivil = new System.Windows.Forms.Label();
		this.txtResidencia = new System.Windows.Forms.TextBox();
		this.lblResidencia = new System.Windows.Forms.Label();
		this.txtLocalidade = new System.Windows.Forms.TextBox();
		this.lblLocalidade = new System.Windows.Forms.Label();
		this.txtPostoAdm = new System.Windows.Forms.TextBox();
		this.lblPostoAdm = new System.Windows.Forms.Label();
		this.txtDistrito = new System.Windows.Forms.TextBox();
		this.lblDistrito = new System.Windows.Forms.Label();
		this.txtProvincia = new System.Windows.Forms.TextBox();
		this.lblProvincia = new System.Windows.Forms.Label();
		this.txtNaturalidade = new System.Windows.Forms.TextBox();
		this.lblNaturalidade = new System.Windows.Forms.Label();
		this.cmbNacionalidade = new System.Windows.Forms.ComboBox();
		this.lblNacionalidade = new System.Windows.Forms.Label();
		this.txtNumeroBi = new System.Windows.Forms.TextBox();
		this.lblNumeroBi = new System.Windows.Forms.Label();
		this.txtDataNascimento = new System.Windows.Forms.TextBox();
		this.lblDataNascimento = new System.Windows.Forms.Label();
		this.txtNomeMae = new System.Windows.Forms.TextBox();
		this.lblNomeMae = new System.Windows.Forms.Label();
		this.txtNomePai = new System.Windows.Forms.TextBox();
		this.lblNomePai = new System.Windows.Forms.Label();
		this.txtAlcunha = new System.Windows.Forms.TextBox();
		this.lblAlcunha = new System.Windows.Forms.Label();
		this.txtNomeCompleto = new System.Windows.Forms.TextBox();
		this.lblNomeCompleto = new System.Windows.Forms.Label();
		this.txtNumeroProcesso = new System.Windows.Forms.TextBox();
		this.lblNumeroProcesso = new System.Windows.Forms.Label();
		this.txtNumeroAuto = new System.Windows.Forms.TextBox();
		this.lblNumeroAuto = new System.Windows.Forms.Label();
		this.txtNumeroRegisto = new System.Windows.Forms.TextBox();
		this.lblNumeroRegisto = new System.Windows.Forms.Label();
		this.cmbProcurado = new System.Windows.Forms.ComboBox();
		this.lblProcurado = new System.Windows.Forms.Label();
		this.cmbTipoRegisto = new System.Windows.Forms.ComboBox();
		this.lblTipoRegisto = new System.Windows.Forms.Label();
		this.pnlRodapeDireita = new System.Windows.Forms.Panel();
		this.btnSeguinte = new System.Windows.Forms.Button();
		this.btnVoltar = new System.Windows.Forms.Button();
		this.pnlCentro = new System.Windows.Forms.Panel();
		this.grpImagem = new System.Windows.Forms.GroupBox();
		this.picImagemBoletim = new System.Windows.Forms.PictureBox();
		this.lblImagemMeta = new System.Windows.Forms.Label();
		this.pnlRodapeCentro = new System.Windows.Forms.Panel();
		this.grpZoom = new System.Windows.Forms.GroupBox();
		this.numZoom = new System.Windows.Forms.NumericUpDown();
		this.trkZoom = new System.Windows.Forms.TrackBar();
		this.lblZoomModo = new System.Windows.Forms.Label();
		this.grpNavegador = new System.Windows.Forms.GroupBox();
		this.picNavegador = new System.Windows.Forms.PictureBox();
		this.tmrAquisicao = new System.Windows.Forms.Timer(this.components);
		this.pnlEsquerda.SuspendLayout();
		this.pnlTratamentoEsquerda.SuspendLayout();
		this.grpMostrarZonas.SuspendLayout();
		this.grpIsencoes.SuspendLayout();
		this.grpControloGrupo.SuspendLayout();
		this.pnlImagensAdquiridas.SuspendLayout();
		this.pnlControloAquisicao.SuspendLayout();
		this.pnlParametrosAquisicao.SuspendLayout();
		this.pnlDireita.SuspendLayout();
		this.pnlPesquisaDireita.SuspendLayout();
		this.grpParametrosPesquisa.SuspendLayout();
		this.pnlFerramentasDireita.SuspendLayout();
		this.grpDadosDemograficos.SuspendLayout();
		this.pnlCamposDemograficos.SuspendLayout();
		this.pnlRodapeDireita.SuspendLayout();
		this.pnlCentro.SuspendLayout();
		this.grpImagem.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picImagemBoletim).BeginInit();
		this.pnlRodapeCentro.SuspendLayout();
		this.grpZoom.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.numZoom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.trkZoom).BeginInit();
		this.grpNavegador.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.picNavegador).EndInit();
		base.SuspendLayout();
		this.pnlEsquerda.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlEsquerda.Controls.Add(this.pnlTratamentoEsquerda);
		this.pnlEsquerda.Controls.Add(this.pnlImagensAdquiridas);
		this.pnlEsquerda.Controls.Add(this.pnlControloAquisicao);
		this.pnlEsquerda.Controls.Add(this.pnlParametrosAquisicao);
		this.pnlEsquerda.Controls.Add(this.btnCancelarInferior);
		this.pnlEsquerda.Dock = System.Windows.Forms.DockStyle.Left;
		this.pnlEsquerda.Location = new System.Drawing.Point(0, 24);
		this.pnlEsquerda.Name = "pnlEsquerda";
		this.pnlEsquerda.Padding = new System.Windows.Forms.Padding(4);
		this.pnlEsquerda.Size = new System.Drawing.Size(252, 720);
		this.pnlEsquerda.TabIndex = 1;
		this.pnlTratamentoEsquerda.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlTratamentoEsquerda.Controls.Add(this.grpMostrarZonas);
		this.pnlTratamentoEsquerda.Controls.Add(this.grpIsencoes);
		this.pnlTratamentoEsquerda.Controls.Add(this.grpControloGrupo);
		this.pnlTratamentoEsquerda.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlTratamentoEsquerda.Location = new System.Drawing.Point(4, 334);
		this.pnlTratamentoEsquerda.Name = "pnlTratamentoEsquerda";
		this.pnlTratamentoEsquerda.Size = new System.Drawing.Size(244, 318);
		this.pnlTratamentoEsquerda.TabIndex = 4;
		this.pnlTratamentoEsquerda.Visible = false;
		this.grpMostrarZonas.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpMostrarZonas.Controls.Add(this.chkMostrarZonasDedos);
		this.grpMostrarZonas.Dock = System.Windows.Forms.DockStyle.Top;
		this.grpMostrarZonas.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpMostrarZonas.Location = new System.Drawing.Point(0, 144);
		this.grpMostrarZonas.Name = "grpMostrarZonas";
		this.grpMostrarZonas.Size = new System.Drawing.Size(244, 62);
		this.grpMostrarZonas.TabIndex = 2;
		this.grpMostrarZonas.TabStop = false;
		this.grpMostrarZonas.Text = "Mostrar Zonas Selecionadas";
		this.chkMostrarZonasDedos.AutoSize = true;
		this.chkMostrarZonasDedos.Checked = true;
		this.chkMostrarZonasDedos.CheckState = System.Windows.Forms.CheckState.Checked;
		this.chkMostrarZonasDedos.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkMostrarZonasDedos.Location = new System.Drawing.Point(10, 24);
		this.chkMostrarZonasDedos.Name = "chkMostrarZonasDedos";
		this.chkMostrarZonasDedos.Size = new System.Drawing.Size(52, 16);
		this.chkMostrarZonasDedos.TabIndex = 0;
		this.chkMostrarZonasDedos.Text = "Dedos";
		this.chkMostrarZonasDedos.UseVisualStyleBackColor = true;
		this.chkMostrarZonasDedos.CheckedChanged += new System.EventHandler(this.ChkMostrarZonasDedos_CheckedChanged);
		this.grpIsencoes.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpIsencoes.Controls.Add(this.cmbIsencoes);
		this.grpIsencoes.Controls.Add(this.lblIsencoesRotulo);
		this.grpIsencoes.Dock = System.Windows.Forms.DockStyle.Top;
		this.grpIsencoes.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpIsencoes.Location = new System.Drawing.Point(0, 72);
		this.grpIsencoes.Name = "grpIsencoes";
		this.grpIsencoes.Size = new System.Drawing.Size(244, 72);
		this.grpIsencoes.TabIndex = 1;
		this.grpIsencoes.TabStop = false;
		this.grpIsencoes.Text = "Isenções";
		this.cmbIsencoes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbIsencoes.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbIsencoes.Items.AddRange(new object[4] { "Nenhuma", "Amputação", "Cicatriz / Bandagem", "Impossibilidade temporária" });
		this.cmbIsencoes.Location = new System.Drawing.Point(68, 23);
		this.cmbIsencoes.Name = "cmbIsencoes";
		this.cmbIsencoes.Size = new System.Drawing.Size(164, 20);
		this.cmbIsencoes.TabIndex = 1;
		this.lblIsencoesRotulo.AutoSize = true;
		this.lblIsencoesRotulo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblIsencoesRotulo.Location = new System.Drawing.Point(10, 26);
		this.lblIsencoesRotulo.Name = "lblIsencoesRotulo";
		this.lblIsencoesRotulo.Size = new System.Drawing.Size(45, 12);
		this.lblIsencoesRotulo.TabIndex = 0;
		this.lblIsencoesRotulo.Text = "Isenções:";
		this.grpControloGrupo.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpControloGrupo.Controls.Add(this.chkSelecionarTudo);
		this.grpControloGrupo.Controls.Add(this.chkSelecionarLinha);
		this.grpControloGrupo.Dock = System.Windows.Forms.DockStyle.Top;
		this.grpControloGrupo.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpControloGrupo.Location = new System.Drawing.Point(0, 0);
		this.grpControloGrupo.Name = "grpControloGrupo";
		this.grpControloGrupo.Size = new System.Drawing.Size(244, 72);
		this.grpControloGrupo.TabIndex = 0;
		this.grpControloGrupo.TabStop = false;
		this.grpControloGrupo.Text = "Controlo de grupo";
		this.chkSelecionarTudo.AutoSize = true;
		this.chkSelecionarTudo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkSelecionarTudo.Location = new System.Drawing.Point(108, 22);
		this.chkSelecionarTudo.Name = "chkSelecionarTudo";
		this.chkSelecionarTudo.Size = new System.Drawing.Size(94, 16);
		this.chkSelecionarTudo.TabIndex = 1;
		this.chkSelecionarTudo.Text = "Selecionar Tudo";
		this.chkSelecionarTudo.UseVisualStyleBackColor = true;
		this.chkSelecionarTudo.CheckedChanged += new System.EventHandler(this.ChkSelecionarTudo_CheckedChanged);
		this.chkSelecionarLinha.AutoSize = true;
		this.chkSelecionarLinha.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkSelecionarLinha.Location = new System.Drawing.Point(10, 22);
		this.chkSelecionarLinha.Name = "chkSelecionarLinha";
		this.chkSelecionarLinha.Size = new System.Drawing.Size(95, 16);
		this.chkSelecionarLinha.TabIndex = 0;
		this.chkSelecionarLinha.Text = "Selecionar Linha";
		this.chkSelecionarLinha.UseVisualStyleBackColor = true;
		this.chkSelecionarLinha.CheckedChanged += new System.EventHandler(this.ChkSelecionarLinha_CheckedChanged);
		this.pnlImagensAdquiridas.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlImagensAdquiridas.Controls.Add(this.lblItemFoto2);
		this.pnlImagensAdquiridas.Controls.Add(this.lblItemFoto1);
		this.pnlImagensAdquiridas.Controls.Add(this.lblItemFoto);
		this.pnlImagensAdquiridas.Controls.Add(this.lblItemFormMz);
		this.pnlImagensAdquiridas.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlImagensAdquiridas.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.pnlImagensAdquiridas.Location = new System.Drawing.Point(4, 334);
		this.pnlImagensAdquiridas.Name = "pnlImagensAdquiridas";
		this.pnlImagensAdquiridas.Size = new System.Drawing.Size(244, 318);
		this.pnlImagensAdquiridas.TabIndex = 2;
		this.pnlImagensAdquiridas.TabStop = false;
		this.pnlImagensAdquiridas.Text = "Imagens adquiridas (0 de 4)";
		this.lblItemFoto2.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.lblItemFoto2.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblItemFoto2.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblItemFoto2.Location = new System.Drawing.Point(8, 234);
		this.lblItemFoto2.Name = "lblItemFoto2";
		this.lblItemFoto2.Size = new System.Drawing.Size(228, 68);
		this.lblItemFoto2.TabIndex = 3;
		this.lblItemFoto2.Text = "Cartão de Foto 2 - Frente\r\nNão adquirido\r\nResolução: ----\r\nTamanho: ----";
		this.lblItemFoto2.Click += new System.EventHandler(this.LblItemFoto2_Click);
		this.lblItemFoto1.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.lblItemFoto1.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblItemFoto1.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblItemFoto1.Location = new System.Drawing.Point(8, 162);
		this.lblItemFoto1.Name = "lblItemFoto1";
		this.lblItemFoto1.Size = new System.Drawing.Size(228, 68);
		this.lblItemFoto1.TabIndex = 2;
		this.lblItemFoto1.Text = "Cartão de Foto 1 - Frente\r\nNão adquirido\r\nResolução: ----\r\nTamanho: ----";
		this.lblItemFoto1.Click += new System.EventHandler(this.LblItemFoto1_Click);
		this.lblItemFoto.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.lblItemFoto.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblItemFoto.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblItemFoto.Location = new System.Drawing.Point(8, 90);
		this.lblItemFoto.Name = "lblItemFoto";
		this.lblItemFoto.Size = new System.Drawing.Size(228, 68);
		this.lblItemFoto.TabIndex = 1;
		this.lblItemFoto.Text = "Cartão de Foto - Frente\r\nNão adquirido\r\nResolução: ----\r\nTamanho: ----";
		this.lblItemFoto.Click += new System.EventHandler(this.LblItemFoto_Click);
		this.lblItemFormMz.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.lblItemFormMz.Cursor = System.Windows.Forms.Cursors.Hand;
		this.lblItemFormMz.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblItemFormMz.Location = new System.Drawing.Point(8, 18);
		this.lblItemFormMz.Name = "lblItemFormMz";
		this.lblItemFormMz.Size = new System.Drawing.Size(228, 68);
		this.lblItemFormMz.TabIndex = 0;
		this.lblItemFormMz.Text = "Formulário de Dados MZ - Frente\r\nNão adquirido\r\nResolução: ----\r\nTamanho: ----";
		this.lblItemFormMz.Click += new System.EventHandler(this.LblItemFormMz_Click);
		this.pnlControloAquisicao.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlControloAquisicao.Controls.Add(this.prgAquisicao);
		this.pnlControloAquisicao.Controls.Add(this.btnReaquisicao);
		this.pnlControloAquisicao.Controls.Add(this.btnAdquirir);
		this.pnlControloAquisicao.Controls.Add(this.btnIniciarAquisicao);
		this.pnlControloAquisicao.Controls.Add(this.lblControloSub);
		this.pnlControloAquisicao.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlControloAquisicao.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.pnlControloAquisicao.Location = new System.Drawing.Point(4, 216);
		this.pnlControloAquisicao.Name = "pnlControloAquisicao";
		this.pnlControloAquisicao.Size = new System.Drawing.Size(244, 118);
		this.pnlControloAquisicao.TabIndex = 1;
		this.pnlControloAquisicao.TabStop = false;
		this.pnlControloAquisicao.Text = "Controlo de aquisição";
		this.prgAquisicao.Location = new System.Drawing.Point(8, 46);
		this.prgAquisicao.Name = "prgAquisicao";
		this.prgAquisicao.Size = new System.Drawing.Size(228, 7);
		this.prgAquisicao.TabIndex = 1;
		this.prgAquisicao.Visible = false;
		this.btnReaquisicao.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnReaquisicao.Location = new System.Drawing.Point(160, 58);
		this.btnReaquisicao.Name = "btnReaquisicao";
		this.btnReaquisicao.Size = new System.Drawing.Size(76, 34);
		this.btnReaquisicao.TabIndex = 4;
		this.btnReaquisicao.Text = "Reaquisição";
		this.btnReaquisicao.UseVisualStyleBackColor = true;
		this.btnReaquisicao.Click += new System.EventHandler(this.BtnReaquisicao_Click);
		this.btnAdquirir.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnAdquirir.Location = new System.Drawing.Point(86, 58);
		this.btnAdquirir.Name = "btnAdquirir";
		this.btnAdquirir.Size = new System.Drawing.Size(72, 34);
		this.btnAdquirir.TabIndex = 3;
		this.btnAdquirir.Text = "Adquirir";
		this.btnAdquirir.UseVisualStyleBackColor = true;
		this.btnAdquirir.Click += new System.EventHandler(this.BtnAdquirir_Click);
		this.btnIniciarAquisicao.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnIniciarAquisicao.Location = new System.Drawing.Point(8, 58);
		this.btnIniciarAquisicao.Name = "btnIniciarAquisicao";
		this.btnIniciarAquisicao.Size = new System.Drawing.Size(76, 34);
		this.btnIniciarAquisicao.TabIndex = 2;
		this.btnIniciarAquisicao.Text = "Iniciar aquisição";
		this.btnIniciarAquisicao.UseVisualStyleBackColor = true;
		this.btnIniciarAquisicao.Click += new System.EventHandler(this.BtnIniciarAquisicao_Click);
		this.lblControloSub.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblControloSub.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblControloSub.Location = new System.Drawing.Point(8, 16);
		this.lblControloSub.Name = "lblControloSub";
		this.lblControloSub.Size = new System.Drawing.Size(228, 28);
		this.lblControloSub.TabIndex = 0;
		this.lblControloSub.Text = "Controlo e Monitorização\r\nControlar e monitorizar o processo de aquisição.";
		this.pnlParametrosAquisicao.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlParametrosAquisicao.Controls.Add(this.lblParametrosInfo);
		this.pnlParametrosAquisicao.Controls.Add(this.cmbImpressoes);
		this.pnlParametrosAquisicao.Controls.Add(this.lblImpressoesRotulo);
		this.pnlParametrosAquisicao.Controls.Add(this.cmbBoletim);
		this.pnlParametrosAquisicao.Controls.Add(this.lblBoletimRotulo);
		this.pnlParametrosAquisicao.Controls.Add(this.lblBoletimDesc);
		this.pnlParametrosAquisicao.Controls.Add(this.btnFonteScanner);
		this.pnlParametrosAquisicao.Controls.Add(this.lblFonteDesc);
		this.pnlParametrosAquisicao.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlParametrosAquisicao.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.pnlParametrosAquisicao.Location = new System.Drawing.Point(4, 4);
		this.pnlParametrosAquisicao.Name = "pnlParametrosAquisicao";
		this.pnlParametrosAquisicao.Size = new System.Drawing.Size(244, 212);
		this.pnlParametrosAquisicao.TabIndex = 7;
		this.pnlParametrosAquisicao.TabStop = false;
		this.pnlParametrosAquisicao.Text = "Parâmetros de aquisição";
		this.lblParametrosInfo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblParametrosInfo.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblParametrosInfo.Location = new System.Drawing.Point(8, 166);
		this.lblParametrosInfo.Name = "lblParametrosInfo";
		this.lblParametrosInfo.Size = new System.Drawing.Size(228, 34);
		this.lblParametrosInfo.TabIndex = 0;
		this.lblParametrosInfo.Text = "▸ Parâmetros (500 PPI, ADF não disponível)";
		this.cmbImpressoes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbImpressoes.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbImpressoes.Items.AddRange(new object[2] { "Somente dedos", "Dedos/Palmas" });
		this.cmbImpressoes.Location = new System.Drawing.Point(74, 135);
		this.cmbImpressoes.Name = "cmbImpressoes";
		this.cmbImpressoes.Size = new System.Drawing.Size(124, 20);
		this.cmbImpressoes.TabIndex = 6;
		this.cmbImpressoes.SelectedIndexChanged += new System.EventHandler(this.CmbImpressoes_SelectedIndexChanged);
		this.lblImpressoesRotulo.AutoSize = true;
		this.lblImpressoesRotulo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblImpressoesRotulo.Location = new System.Drawing.Point(8, 138);
		this.lblImpressoesRotulo.Name = "lblImpressoesRotulo";
		this.lblImpressoesRotulo.Size = new System.Drawing.Size(56, 12);
		this.lblImpressoesRotulo.TabIndex = 5;
		this.lblImpressoesRotulo.Text = "Impressões:";
		this.cmbBoletim.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBoletim.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBoletim.Items.AddRange(new object[2] { "Cartão MZ", "Boletim Latente" });
		this.cmbBoletim.Location = new System.Drawing.Point(74, 108);
		this.cmbBoletim.Name = "cmbBoletim";
		this.cmbBoletim.Size = new System.Drawing.Size(124, 20);
		this.cmbBoletim.TabIndex = 4;
		this.cmbBoletim.SelectedIndexChanged += new System.EventHandler(this.CmbBoletim_SelectedIndexChanged);
		this.lblBoletimRotulo.AutoSize = true;
		this.lblBoletimRotulo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBoletimRotulo.Location = new System.Drawing.Point(8, 111);
		this.lblBoletimRotulo.Name = "lblBoletimRotulo";
		this.lblBoletimRotulo.Size = new System.Drawing.Size(40, 12);
		this.lblBoletimRotulo.TabIndex = 3;
		this.lblBoletimRotulo.Text = "boletim:";
		this.lblBoletimDesc.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBoletimDesc.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblBoletimDesc.Location = new System.Drawing.Point(8, 75);
		this.lblBoletimDesc.Name = "lblBoletimDesc";
		this.lblBoletimDesc.Size = new System.Drawing.Size(228, 28);
		this.lblBoletimDesc.TabIndex = 2;
		this.lblBoletimDesc.Text = "• boletim (Cartão MZ, Somente dedos)\r\nSelecionar o formato e impressões.";
		this.btnFonteScanner.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.btnFonteScanner.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
		this.btnFonteScanner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnFonteScanner.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFonteScanner.Location = new System.Drawing.Point(8, 48);
		this.btnFonteScanner.Name = "btnFonteScanner";
		this.btnFonteScanner.Size = new System.Drawing.Size(148, 22);
		this.btnFonteScanner.TabIndex = 1;
		this.btnFonteScanner.Text = "IQS Scanner (CTRL+1) ▾";
		this.btnFonteScanner.UseVisualStyleBackColor = false;
		this.btnFonteScanner.Click += new System.EventHandler(this.BtnFonteScanner_Click);
		this.lblFonteDesc.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblFonteDesc.ForeColor = System.Drawing.Color.FromArgb(29, 91, 140);
		this.lblFonteDesc.Location = new System.Drawing.Point(8, 16);
		this.lblFonteDesc.Name = "lblFonteDesc";
		this.lblFonteDesc.Size = new System.Drawing.Size(228, 30);
		this.lblFonteDesc.TabIndex = 0;
		this.lblFonteDesc.Text = "• Fonte (IQS Scanner (CTRL+1))\r\nSelecionar a fonte ou importar ficheiro.";
		this.btnCancelarInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.btnCancelarInferior.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancelarInferior.Location = new System.Drawing.Point(4, 652);
		this.btnCancelarInferior.Name = "btnCancelarInferior";
		this.btnCancelarInferior.Size = new System.Drawing.Size(244, 40);
		this.btnCancelarInferior.TabIndex = 3;
		this.btnCancelarInferior.Text = "Cancelar";
		this.btnCancelarInferior.UseVisualStyleBackColor = true;
		this.btnCancelarInferior.Click += new System.EventHandler(this.BtnCancelarInferior_Click);
		this.pnlDireita.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlDireita.Controls.Add(this.pnlPesquisaDireita);
		this.pnlDireita.Controls.Add(this.pnlFerramentasDireita);
		this.pnlDireita.Controls.Add(this.grpDadosDemograficos);
		this.pnlDireita.Controls.Add(this.pnlRodapeDireita);
		this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Right;
		this.pnlDireita.Location = new System.Drawing.Point(892, 24);
		this.pnlDireita.Name = "pnlDireita";
		this.pnlDireita.Padding = new System.Windows.Forms.Padding(4);
		this.pnlDireita.Size = new System.Drawing.Size(368, 720);
		this.pnlDireita.TabIndex = 2;
		this.pnlPesquisaDireita.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlPesquisaDireita.Controls.Add(this.grpParametrosPesquisa);
		this.pnlPesquisaDireita.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlPesquisaDireita.Location = new System.Drawing.Point(4, 4);
		this.pnlPesquisaDireita.Name = "pnlPesquisaDireita";
		this.pnlPesquisaDireita.Size = new System.Drawing.Size(360, 644);
		this.pnlPesquisaDireita.TabIndex = 3;
		this.pnlPesquisaDireita.Visible = false;
		this.grpParametrosPesquisa.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpParametrosPesquisa.Controls.Add(this.clbBasesPesquisa);
		this.grpParametrosPesquisa.Controls.Add(this.lblBasesPesquisa);
		this.grpParametrosPesquisa.Controls.Add(this.cmbAdicionarUlf);
		this.grpParametrosPesquisa.Controls.Add(this.lblAdicionarUlf);
		this.grpParametrosPesquisa.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpParametrosPesquisa.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpParametrosPesquisa.Location = new System.Drawing.Point(0, 0);
		this.grpParametrosPesquisa.Name = "grpParametrosPesquisa";
		this.grpParametrosPesquisa.Size = new System.Drawing.Size(360, 644);
		this.grpParametrosPesquisa.TabIndex = 0;
		this.grpParametrosPesquisa.TabStop = false;
		this.grpParametrosPesquisa.Text = "Parâmetros de Pesquisa";
		this.clbBasesPesquisa.CheckOnClick = true;
		this.clbBasesPesquisa.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.clbBasesPesquisa.Items.AddRange(new object[4] { "Dedo Latente", "Palma latente", "Pessoa", "Rosto Latente" });
		this.clbBasesPesquisa.Location = new System.Drawing.Point(128, 92);
		this.clbBasesPesquisa.Name = "clbBasesPesquisa";
		this.clbBasesPesquisa.Size = new System.Drawing.Size(176, 89);
		this.clbBasesPesquisa.TabIndex = 3;
		this.lblBasesPesquisa.AutoSize = true;
		this.lblBasesPesquisa.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblBasesPesquisa.Location = new System.Drawing.Point(14, 96);
		this.lblBasesPesquisa.Name = "lblBasesPesquisa";
		this.lblBasesPesquisa.Size = new System.Drawing.Size(144, 13);
		this.lblBasesPesquisa.TabIndex = 2;
		this.lblBasesPesquisa.Text = "Base de dados a pesquisar";
		this.cmbAdicionarUlf.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.cmbAdicionarUlf.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbAdicionarUlf.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.cmbAdicionarUlf.Items.AddRange(new object[2] { "Sim", "Não" });
		this.cmbAdicionarUlf.Location = new System.Drawing.Point(128, 45);
		this.cmbAdicionarUlf.Name = "cmbAdicionarUlf";
		this.cmbAdicionarUlf.Size = new System.Drawing.Size(176, 21);
		this.cmbAdicionarUlf.TabIndex = 1;
		this.lblAdicionarUlf.AutoSize = true;
		this.lblAdicionarUlf.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblAdicionarUlf.Location = new System.Drawing.Point(14, 48);
		this.lblAdicionarUlf.Name = "lblAdicionarUlf";
		this.lblAdicionarUlf.Size = new System.Drawing.Size(94, 13);
		this.lblAdicionarUlf.TabIndex = 0;
		this.lblAdicionarUlf.Text = "Adicionar ao ULF";
		this.pnlFerramentasDireita.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.pnlFerramentasDireita.Controls.Add(this.chkOpcaoRosto);
		this.pnlFerramentasDireita.Controls.Add(this.lblSemFotoSelecionada);
		this.pnlFerramentasDireita.Controls.Add(this.btnFerramentasEdicao);
		this.pnlFerramentasDireita.Controls.Add(this.btnTabFotos);
		this.pnlFerramentasDireita.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlFerramentasDireita.Location = new System.Drawing.Point(4, 4);
		this.pnlFerramentasDireita.Name = "pnlFerramentasDireita";
		this.pnlFerramentasDireita.Size = new System.Drawing.Size(360, 644);
		this.pnlFerramentasDireita.TabIndex = 2;
		this.pnlFerramentasDireita.Visible = false;
		this.chkOpcaoRosto.AutoSize = true;
		this.chkOpcaoRosto.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.chkOpcaoRosto.Location = new System.Drawing.Point(16, 300);
		this.chkOpcaoRosto.Name = "chkOpcaoRosto";
		this.chkOpcaoRosto.Size = new System.Drawing.Size(56, 17);
		this.chkOpcaoRosto.TabIndex = 3;
		this.chkOpcaoRosto.Text = "Rosto";
		this.chkOpcaoRosto.UseVisualStyleBackColor = true;
		this.lblSemFotoSelecionada.AutoSize = true;
		this.lblSemFotoSelecionada.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSemFotoSelecionada.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblSemFotoSelecionada.Location = new System.Drawing.Point(132, 46);
		this.lblSemFotoSelecionada.Name = "lblSemFotoSelecionada";
		this.lblSemFotoSelecionada.Size = new System.Drawing.Size(146, 13);
		this.lblSemFotoSelecionada.TabIndex = 2;
		this.lblSemFotoSelecionada.Text = "Nenhuma foto selecionada";
		this.btnFerramentasEdicao.BackColor = System.Drawing.Color.FromArgb(229, 234, 240);
		this.btnFerramentasEdicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnFerramentasEdicao.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.btnFerramentasEdicao.Location = new System.Drawing.Point(96, 4);
		this.btnFerramentasEdicao.Name = "btnFerramentasEdicao";
		this.btnFerramentasEdicao.Size = new System.Drawing.Size(130, 26);
		this.btnFerramentasEdicao.TabIndex = 1;
		this.btnFerramentasEdicao.Text = "Ferramentas de Edição";
		this.btnFerramentasEdicao.UseVisualStyleBackColor = false;
		this.btnFerramentasEdicao.Click += new System.EventHandler(this.BtnFerramentasEdicao_Click);
		this.btnTabFotos.BackColor = System.Drawing.Color.FromArgb(222, 238, 247);
		this.btnTabFotos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this.btnTabFotos.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.btnTabFotos.Location = new System.Drawing.Point(4, 4);
		this.btnTabFotos.Name = "btnTabFotos";
		this.btnTabFotos.Size = new System.Drawing.Size(90, 26);
		this.btnTabFotos.TabIndex = 0;
		this.btnTabFotos.Text = "Fotos";
		this.btnTabFotos.UseVisualStyleBackColor = false;
		this.btnTabFotos.Click += new System.EventHandler(this.BtnTabFotos_Click);
		this.grpDadosDemograficos.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpDadosDemograficos.Controls.Add(this.pnlCamposDemograficos);
		this.grpDadosDemograficos.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpDadosDemograficos.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpDadosDemograficos.Location = new System.Drawing.Point(4, 4);
		this.grpDadosDemograficos.Name = "grpDadosDemograficos";
		this.grpDadosDemograficos.Size = new System.Drawing.Size(360, 644);
		this.grpDadosDemograficos.TabIndex = 0;
		this.grpDadosDemograficos.TabStop = false;
		this.grpDadosDemograficos.Text = "Dados Demográficos";
		this.pnlCamposDemograficos.AutoScroll = true;
		this.pnlCamposDemograficos.Controls.Add(this.clbInfracoes);
		this.pnlCamposDemograficos.Controls.Add(this.lblInfracoes);
		this.pnlCamposDemograficos.Controls.Add(this.cmbSexo);
		this.pnlCamposDemograficos.Controls.Add(this.lblSexo);
		this.pnlCamposDemograficos.Controls.Add(this.cmbEstadoCivil);
		this.pnlCamposDemograficos.Controls.Add(this.lblEstadoCivil);
		this.pnlCamposDemograficos.Controls.Add(this.txtResidencia);
		this.pnlCamposDemograficos.Controls.Add(this.lblResidencia);
		this.pnlCamposDemograficos.Controls.Add(this.txtLocalidade);
		this.pnlCamposDemograficos.Controls.Add(this.lblLocalidade);
		this.pnlCamposDemograficos.Controls.Add(this.txtPostoAdm);
		this.pnlCamposDemograficos.Controls.Add(this.lblPostoAdm);
		this.pnlCamposDemograficos.Controls.Add(this.txtDistrito);
		this.pnlCamposDemograficos.Controls.Add(this.lblDistrito);
		this.pnlCamposDemograficos.Controls.Add(this.txtProvincia);
		this.pnlCamposDemograficos.Controls.Add(this.lblProvincia);
		this.pnlCamposDemograficos.Controls.Add(this.txtNaturalidade);
		this.pnlCamposDemograficos.Controls.Add(this.lblNaturalidade);
		this.pnlCamposDemograficos.Controls.Add(this.cmbNacionalidade);
		this.pnlCamposDemograficos.Controls.Add(this.lblNacionalidade);
		this.pnlCamposDemograficos.Controls.Add(this.txtNumeroBi);
		this.pnlCamposDemograficos.Controls.Add(this.lblNumeroBi);
		this.pnlCamposDemograficos.Controls.Add(this.txtDataNascimento);
		this.pnlCamposDemograficos.Controls.Add(this.lblDataNascimento);
		this.pnlCamposDemograficos.Controls.Add(this.txtNomeMae);
		this.pnlCamposDemograficos.Controls.Add(this.lblNomeMae);
		this.pnlCamposDemograficos.Controls.Add(this.txtNomePai);
		this.pnlCamposDemograficos.Controls.Add(this.lblNomePai);
		this.pnlCamposDemograficos.Controls.Add(this.txtAlcunha);
		this.pnlCamposDemograficos.Controls.Add(this.lblAlcunha);
		this.pnlCamposDemograficos.Controls.Add(this.txtNomeCompleto);
		this.pnlCamposDemograficos.Controls.Add(this.lblNomeCompleto);
		this.pnlCamposDemograficos.Controls.Add(this.txtNumeroProcesso);
		this.pnlCamposDemograficos.Controls.Add(this.lblNumeroProcesso);
		this.pnlCamposDemograficos.Controls.Add(this.txtNumeroAuto);
		this.pnlCamposDemograficos.Controls.Add(this.lblNumeroAuto);
		this.pnlCamposDemograficos.Controls.Add(this.txtNumeroRegisto);
		this.pnlCamposDemograficos.Controls.Add(this.lblNumeroRegisto);
		this.pnlCamposDemograficos.Controls.Add(this.cmbProcurado);
		this.pnlCamposDemograficos.Controls.Add(this.lblProcurado);
		this.pnlCamposDemograficos.Controls.Add(this.cmbTipoRegisto);
		this.pnlCamposDemograficos.Controls.Add(this.lblTipoRegisto);
		this.pnlCamposDemograficos.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlCamposDemograficos.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.pnlCamposDemograficos.Location = new System.Drawing.Point(3, 18);
		this.pnlCamposDemograficos.Name = "pnlCamposDemograficos";
		this.pnlCamposDemograficos.Size = new System.Drawing.Size(354, 623);
		this.pnlCamposDemograficos.TabIndex = 0;
		this.clbInfracoes.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.clbInfracoes.CheckOnClick = true;
		this.clbInfracoes.Items.AddRange(new object[10] { "Abuso de cargo ou funções", "Abuso de confiança", "Abuso de meios de pagamento electrónico", "Acesso ilegítimo", "Acolhimento", "Acolhimentos de malfeitores", "Administração danosa", "Agiotagem", "Aliciamento e instigação", "Aliciamento material pela fé" });
		this.clbInfracoes.Location = new System.Drawing.Point(8, 554);
		this.clbInfracoes.Name = "clbInfracoes";
		this.clbInfracoes.Size = new System.Drawing.Size(328, 116);
		this.clbInfracoes.TabIndex = 41;
		this.lblInfracoes.AutoSize = true;
		this.lblInfracoes.Location = new System.Drawing.Point(8, 536);
		this.lblInfracoes.Name = "lblInfracoes";
		this.lblInfracoes.Size = new System.Drawing.Size(99, 12);
		this.lblInfracoes.TabIndex = 40;
		this.lblInfracoes.Text = "Infração / Ocorrência";
		this.cmbSexo.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbSexo.Items.AddRange(new object[2] { "Masculino", "Feminino" });
		this.cmbSexo.Location = new System.Drawing.Point(132, 507);
		this.cmbSexo.Name = "cmbSexo";
		this.cmbSexo.Size = new System.Drawing.Size(204, 20);
		this.cmbSexo.TabIndex = 39;
		this.lblSexo.AutoSize = true;
		this.lblSexo.Location = new System.Drawing.Point(8, 510);
		this.lblSexo.Name = "lblSexo";
		this.lblSexo.Size = new System.Drawing.Size(26, 12);
		this.lblSexo.TabIndex = 38;
		this.lblSexo.Text = "Sexo";
		this.cmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbEstadoCivil.Items.AddRange(new object[4] { "Solteiro(a)", "Casado(a)", "Divorciado(a)", "Viúvo(a)" });
		this.cmbEstadoCivil.Location = new System.Drawing.Point(132, 480);
		this.cmbEstadoCivil.Name = "cmbEstadoCivil";
		this.cmbEstadoCivil.Size = new System.Drawing.Size(204, 20);
		this.cmbEstadoCivil.TabIndex = 37;
		this.lblEstadoCivil.AutoSize = true;
		this.lblEstadoCivil.Location = new System.Drawing.Point(8, 483);
		this.lblEstadoCivil.Name = "lblEstadoCivil";
		this.lblEstadoCivil.Size = new System.Drawing.Size(54, 12);
		this.lblEstadoCivil.TabIndex = 36;
		this.lblEstadoCivil.Text = "Estado Civil";
		this.txtResidencia.Location = new System.Drawing.Point(132, 454);
		this.txtResidencia.Name = "txtResidencia";
		this.txtResidencia.Size = new System.Drawing.Size(204, 21);
		this.txtResidencia.TabIndex = 35;
		this.lblResidencia.AutoSize = true;
		this.lblResidencia.Location = new System.Drawing.Point(8, 457);
		this.lblResidencia.Name = "lblResidencia";
		this.lblResidencia.Size = new System.Drawing.Size(51, 12);
		this.lblResidencia.TabIndex = 34;
		this.lblResidencia.Text = "Residência";
		this.txtLocalidade.Location = new System.Drawing.Point(132, 428);
		this.txtLocalidade.Name = "txtLocalidade";
		this.txtLocalidade.Size = new System.Drawing.Size(204, 21);
		this.txtLocalidade.TabIndex = 33;
		this.lblLocalidade.AutoSize = true;
		this.lblLocalidade.Location = new System.Drawing.Point(8, 431);
		this.lblLocalidade.Name = "lblLocalidade";
		this.lblLocalidade.Size = new System.Drawing.Size(52, 12);
		this.lblLocalidade.TabIndex = 32;
		this.lblLocalidade.Text = "Localidade";
		this.txtPostoAdm.Location = new System.Drawing.Point(132, 402);
		this.txtPostoAdm.Name = "txtPostoAdm";
		this.txtPostoAdm.Size = new System.Drawing.Size(204, 21);
		this.txtPostoAdm.TabIndex = 31;
		this.lblPostoAdm.AutoSize = true;
		this.lblPostoAdm.Location = new System.Drawing.Point(8, 405);
		this.lblPostoAdm.Name = "lblPostoAdm";
		this.lblPostoAdm.Size = new System.Drawing.Size(95, 12);
		this.lblPostoAdm.TabIndex = 30;
		this.lblPostoAdm.Text = "Posto Administrativo";
		this.txtDistrito.Location = new System.Drawing.Point(132, 376);
		this.txtDistrito.Name = "txtDistrito";
		this.txtDistrito.Size = new System.Drawing.Size(204, 21);
		this.txtDistrito.TabIndex = 29;
		this.lblDistrito.AutoSize = true;
		this.lblDistrito.Location = new System.Drawing.Point(8, 379);
		this.lblDistrito.Name = "lblDistrito";
		this.lblDistrito.Size = new System.Drawing.Size(35, 12);
		this.lblDistrito.TabIndex = 28;
		this.lblDistrito.Text = "Distrito";
		this.txtProvincia.Location = new System.Drawing.Point(132, 350);
		this.txtProvincia.Name = "txtProvincia";
		this.txtProvincia.Size = new System.Drawing.Size(204, 21);
		this.txtProvincia.TabIndex = 27;
		this.lblProvincia.AutoSize = true;
		this.lblProvincia.Location = new System.Drawing.Point(8, 353);
		this.lblProvincia.Name = "lblProvincia";
		this.lblProvincia.Size = new System.Drawing.Size(45, 12);
		this.lblProvincia.TabIndex = 26;
		this.lblProvincia.Text = "Província";
		this.txtNaturalidade.Location = new System.Drawing.Point(132, 324);
		this.txtNaturalidade.Name = "txtNaturalidade";
		this.txtNaturalidade.Size = new System.Drawing.Size(204, 21);
		this.txtNaturalidade.TabIndex = 25;
		this.lblNaturalidade.AutoSize = true;
		this.lblNaturalidade.Location = new System.Drawing.Point(8, 327);
		this.lblNaturalidade.Name = "lblNaturalidade";
		this.lblNaturalidade.Size = new System.Drawing.Size(60, 12);
		this.lblNaturalidade.TabIndex = 24;
		this.lblNaturalidade.Text = "Naturalidade";
		this.cmbNacionalidade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbNacionalidade.Items.AddRange(new object[2] { "Moçambicana", "Outra" });
		this.cmbNacionalidade.Location = new System.Drawing.Point(132, 297);
		this.cmbNacionalidade.Name = "cmbNacionalidade";
		this.cmbNacionalidade.Size = new System.Drawing.Size(204, 20);
		this.cmbNacionalidade.TabIndex = 23;
		this.lblNacionalidade.AutoSize = true;
		this.lblNacionalidade.Location = new System.Drawing.Point(8, 300);
		this.lblNacionalidade.Name = "lblNacionalidade";
		this.lblNacionalidade.Size = new System.Drawing.Size(67, 12);
		this.lblNacionalidade.TabIndex = 22;
		this.lblNacionalidade.Text = "Nacionalidade";
		this.txtNumeroBi.Location = new System.Drawing.Point(132, 271);
		this.txtNumeroBi.Name = "txtNumeroBi";
		this.txtNumeroBi.Size = new System.Drawing.Size(204, 21);
		this.txtNumeroBi.TabIndex = 21;
		this.lblNumeroBi.AutoSize = true;
		this.lblNumeroBi.Location = new System.Drawing.Point(8, 274);
		this.lblNumeroBi.Name = "lblNumeroBi";
		this.lblNumeroBi.Size = new System.Drawing.Size(67, 12);
		this.lblNumeroBi.TabIndex = 20;
		this.lblNumeroBi.Text = "Número de BI";
		this.txtDataNascimento.Location = new System.Drawing.Point(132, 245);
		this.txtDataNascimento.Name = "txtDataNascimento";
		this.txtDataNascimento.Size = new System.Drawing.Size(204, 21);
		this.txtDataNascimento.TabIndex = 19;
		this.lblDataNascimento.AutoSize = true;
		this.lblDataNascimento.Location = new System.Drawing.Point(8, 248);
		this.lblDataNascimento.Name = "lblDataNascimento";
		this.lblDataNascimento.Size = new System.Drawing.Size(94, 12);
		this.lblDataNascimento.TabIndex = 18;
		this.lblDataNascimento.Text = "Data de Nascimento";
		this.txtNomeMae.Location = new System.Drawing.Point(132, 219);
		this.txtNomeMae.Name = "txtNomeMae";
		this.txtNomeMae.Size = new System.Drawing.Size(204, 21);
		this.txtNomeMae.TabIndex = 17;
		this.lblNomeMae.AutoSize = true;
		this.lblNomeMae.Location = new System.Drawing.Point(8, 222);
		this.lblNomeMae.Name = "lblNomeMae";
		this.lblNomeMae.Size = new System.Drawing.Size(68, 12);
		this.lblNomeMae.TabIndex = 16;
		this.lblNomeMae.Text = "Nome da Mãe";
		this.txtNomePai.Location = new System.Drawing.Point(132, 193);
		this.txtNomePai.Name = "txtNomePai";
		this.txtNomePai.Size = new System.Drawing.Size(204, 21);
		this.txtNomePai.TabIndex = 15;
		this.lblNomePai.AutoSize = true;
		this.lblNomePai.Location = new System.Drawing.Point(8, 196);
		this.lblNomePai.Name = "lblNomePai";
		this.lblNomePai.Size = new System.Drawing.Size(63, 12);
		this.lblNomePai.TabIndex = 14;
		this.lblNomePai.Text = "Nome do Pai";
		this.txtAlcunha.Location = new System.Drawing.Point(132, 167);
		this.txtAlcunha.Name = "txtAlcunha";
		this.txtAlcunha.Size = new System.Drawing.Size(204, 21);
		this.txtAlcunha.TabIndex = 13;
		this.lblAlcunha.AutoSize = true;
		this.lblAlcunha.Location = new System.Drawing.Point(8, 170);
		this.lblAlcunha.Name = "lblAlcunha";
		this.lblAlcunha.Size = new System.Drawing.Size(41, 12);
		this.lblAlcunha.TabIndex = 12;
		this.lblAlcunha.Text = "Alcunha";
		this.txtNomeCompleto.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.txtNomeCompleto.Location = new System.Drawing.Point(132, 141);
		this.txtNomeCompleto.Name = "txtNomeCompleto";
		this.txtNomeCompleto.Size = new System.Drawing.Size(204, 21);
		this.txtNomeCompleto.TabIndex = 11;
		this.lblNomeCompleto.AutoSize = true;
		this.lblNomeCompleto.Location = new System.Drawing.Point(8, 144);
		this.lblNomeCompleto.Name = "lblNomeCompleto";
		this.lblNomeCompleto.Size = new System.Drawing.Size(78, 12);
		this.lblNomeCompleto.TabIndex = 10;
		this.lblNomeCompleto.Text = "Nome Completo";
		this.txtNumeroProcesso.Location = new System.Drawing.Point(132, 115);
		this.txtNumeroProcesso.Name = "txtNumeroProcesso";
		this.txtNumeroProcesso.Size = new System.Drawing.Size(204, 21);
		this.txtNumeroProcesso.TabIndex = 9;
		this.lblNumeroProcesso.AutoSize = true;
		this.lblNumeroProcesso.Location = new System.Drawing.Point(8, 118);
		this.lblNumeroProcesso.Name = "lblNumeroProcesso";
		this.lblNumeroProcesso.Size = new System.Drawing.Size(98, 12);
		this.lblNumeroProcesso.TabIndex = 8;
		this.lblNumeroProcesso.Text = "Número do Processo";
		this.txtNumeroAuto.Location = new System.Drawing.Point(132, 89);
		this.txtNumeroAuto.Name = "txtNumeroAuto";
		this.txtNumeroAuto.Size = new System.Drawing.Size(204, 21);
		this.txtNumeroAuto.TabIndex = 7;
		this.lblNumeroAuto.AutoSize = true;
		this.lblNumeroAuto.Location = new System.Drawing.Point(8, 92);
		this.lblNumeroAuto.Name = "lblNumeroAuto";
		this.lblNumeroAuto.Size = new System.Drawing.Size(79, 12);
		this.lblNumeroAuto.TabIndex = 6;
		this.lblNumeroAuto.Text = "Número de Auto";
		this.txtNumeroRegisto.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.txtNumeroRegisto.Location = new System.Drawing.Point(132, 63);
		this.txtNumeroRegisto.Name = "txtNumeroRegisto";
		this.txtNumeroRegisto.Size = new System.Drawing.Size(204, 21);
		this.txtNumeroRegisto.TabIndex = 5;
		this.lblNumeroRegisto.AutoSize = true;
		this.lblNumeroRegisto.Location = new System.Drawing.Point(8, 66);
		this.lblNumeroRegisto.Name = "lblNumeroRegisto";
		this.lblNumeroRegisto.Size = new System.Drawing.Size(90, 12);
		this.lblNumeroRegisto.TabIndex = 4;
		this.lblNumeroRegisto.Text = "Número de Registo";
		this.cmbProcurado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbProcurado.Items.AddRange(new object[2] { "Não", "Sim" });
		this.cmbProcurado.Location = new System.Drawing.Point(132, 36);
		this.cmbProcurado.Name = "cmbProcurado";
		this.cmbProcurado.Size = new System.Drawing.Size(204, 20);
		this.cmbProcurado.TabIndex = 3;
		this.lblProcurado.AutoSize = true;
		this.lblProcurado.Location = new System.Drawing.Point(8, 39);
		this.lblProcurado.Name = "lblProcurado";
		this.lblProcurado.Size = new System.Drawing.Size(51, 12);
		this.lblProcurado.TabIndex = 2;
		this.lblProcurado.Text = "Procurado";
		this.cmbTipoRegisto.BackColor = System.Drawing.Color.FromArgb(255, 245, 157);
		this.cmbTipoRegisto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbTipoRegisto.Items.AddRange(new object[8] { "Abertura de Empresa", "Crime", "Demente", "Identificação Pessoal", "Licença de Arma de Fogo", "Outros", "Pedido de Emprego", "Refugiados" });
		this.cmbTipoRegisto.Location = new System.Drawing.Point(132, 9);
		this.cmbTipoRegisto.Name = "cmbTipoRegisto";
		this.cmbTipoRegisto.Size = new System.Drawing.Size(204, 20);
		this.cmbTipoRegisto.TabIndex = 1;
		this.lblTipoRegisto.AutoSize = true;
		this.lblTipoRegisto.Location = new System.Drawing.Point(8, 12);
		this.lblTipoRegisto.Name = "lblTipoRegisto";
		this.lblTipoRegisto.Size = new System.Drawing.Size(73, 12);
		this.lblTipoRegisto.TabIndex = 0;
		this.lblTipoRegisto.Text = "Tipo de Registo";
		this.pnlRodapeDireita.Controls.Add(this.btnSeguinte);
		this.pnlRodapeDireita.Controls.Add(this.btnVoltar);
		this.pnlRodapeDireita.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pnlRodapeDireita.Location = new System.Drawing.Point(4, 648);
		this.pnlRodapeDireita.Name = "pnlRodapeDireita";
		this.pnlRodapeDireita.Size = new System.Drawing.Size(360, 44);
		this.pnlRodapeDireita.TabIndex = 1;
		this.btnSeguinte.Location = new System.Drawing.Point(184, 4);
		this.btnSeguinte.Name = "btnSeguinte";
		this.btnSeguinte.Size = new System.Drawing.Size(172, 36);
		this.btnSeguinte.TabIndex = 1;
		this.btnSeguinte.Text = "Seguinte";
		this.btnSeguinte.UseVisualStyleBackColor = true;
		this.btnSeguinte.Click += new System.EventHandler(this.BtnSeguinte_Click);
		this.btnVoltar.Location = new System.Drawing.Point(4, 4);
		this.btnVoltar.Name = "btnVoltar";
		this.btnVoltar.Size = new System.Drawing.Size(172, 36);
		this.btnVoltar.TabIndex = 0;
		this.btnVoltar.Text = "Voltar";
		this.btnVoltar.UseVisualStyleBackColor = true;
		this.btnVoltar.Click += new System.EventHandler(this.BtnVoltar_Click);
		this.pnlCentro.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlCentro.Controls.Add(this.grpImagem);
		this.pnlCentro.Controls.Add(this.pnlRodapeCentro);
		this.pnlCentro.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlCentro.Location = new System.Drawing.Point(252, 24);
		this.pnlCentro.Name = "pnlCentro";
		this.pnlCentro.Padding = new System.Windows.Forms.Padding(4);
		this.pnlCentro.Size = new System.Drawing.Size(640, 720);
		this.pnlCentro.TabIndex = 3;
		this.grpImagem.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpImagem.Controls.Add(this.picImagemBoletim);
		this.grpImagem.Controls.Add(this.lblImagemMeta);
		this.grpImagem.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpImagem.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpImagem.Location = new System.Drawing.Point(4, 4);
		this.grpImagem.Name = "grpImagem";
		this.grpImagem.Size = new System.Drawing.Size(632, 544);
		this.grpImagem.TabIndex = 0;
		this.grpImagem.TabStop = false;
		this.grpImagem.Text = "Imagem";
		this.picImagemBoletim.BackColor = System.Drawing.Color.White;
		this.picImagemBoletim.Dock = System.Windows.Forms.DockStyle.Fill;
		this.picImagemBoletim.Location = new System.Drawing.Point(3, 18);
		this.picImagemBoletim.Name = "picImagemBoletim";
		this.picImagemBoletim.Size = new System.Drawing.Size(626, 523);
		this.picImagemBoletim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.picImagemBoletim.TabIndex = 1;
		this.picImagemBoletim.TabStop = false;
		this.picImagemBoletim.Paint += new System.Windows.Forms.PaintEventHandler(this.PicImagemBoletim_Paint);
		this.lblImagemMeta.AutoSize = true;
		this.lblImagemMeta.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblImagemMeta.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
		this.lblImagemMeta.Location = new System.Drawing.Point(8, 18);
		this.lblImagemMeta.Name = "lblImagemMeta";
		this.lblImagemMeta.Size = new System.Drawing.Size(153, 12);
		this.lblImagemMeta.TabIndex = 0;
		this.lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
		this.pnlRodapeCentro.Controls.Add(this.grpZoom);
		this.pnlRodapeCentro.Controls.Add(this.grpNavegador);
		this.pnlRodapeCentro.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pnlRodapeCentro.Location = new System.Drawing.Point(4, 548);
		this.pnlRodapeCentro.Name = "pnlRodapeCentro";
		this.pnlRodapeCentro.Size = new System.Drawing.Size(632, 144);
		this.pnlRodapeCentro.TabIndex = 1;
		this.grpZoom.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpZoom.Controls.Add(this.numZoom);
		this.grpZoom.Controls.Add(this.trkZoom);
		this.grpZoom.Controls.Add(this.lblZoomModo);
		this.grpZoom.Dock = System.Windows.Forms.DockStyle.Fill;
		this.grpZoom.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpZoom.Location = new System.Drawing.Point(260, 0);
		this.grpZoom.Name = "grpZoom";
		this.grpZoom.Size = new System.Drawing.Size(372, 144);
		this.grpZoom.TabIndex = 1;
		this.grpZoom.TabStop = false;
		this.grpZoom.Text = "Zoom";
		this.numZoom.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.numZoom.Location = new System.Drawing.Point(278, 22);
		this.numZoom.Maximum = new decimal(new int[4] { 400, 0, 0, 0 });
		this.numZoom.Minimum = new decimal(new int[4] { 25, 0, 0, 0 });
		this.numZoom.Name = "numZoom";
		this.numZoom.Size = new System.Drawing.Size(64, 21);
		this.numZoom.TabIndex = 2;
		this.numZoom.Value = new decimal(new int[4] { 100, 0, 0, 0 });
		this.numZoom.ValueChanged += new System.EventHandler(this.NumZoom_ValueChanged);
		this.trkZoom.LargeChange = 25;
		this.trkZoom.Location = new System.Drawing.Point(82, 20);
		this.trkZoom.Maximum = 400;
		this.trkZoom.Minimum = 25;
		this.trkZoom.Name = "trkZoom";
		this.trkZoom.Size = new System.Drawing.Size(188, 45);
		this.trkZoom.SmallChange = 5;
		this.trkZoom.TabIndex = 1;
		this.trkZoom.TickFrequency = 25;
		this.trkZoom.Value = 100;
		this.trkZoom.Scroll += new System.EventHandler(this.TrkZoom_Scroll);
		this.lblZoomModo.AutoSize = true;
		this.lblZoomModo.Font = new System.Drawing.Font("Segoe UI", 7.5f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblZoomModo.Location = new System.Drawing.Point(10, 24);
		this.lblZoomModo.Name = "lblZoomModo";
		this.lblZoomModo.Size = new System.Drawing.Size(66, 12);
		this.lblZoomModo.TabIndex = 0;
		this.lblZoomModo.Text = "Personalizado";
		this.grpNavegador.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
		this.grpNavegador.Controls.Add(this.picNavegador);
		this.grpNavegador.Dock = System.Windows.Forms.DockStyle.Left;
		this.grpNavegador.Font = new System.Drawing.Font("Segoe UI", 8f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.grpNavegador.Location = new System.Drawing.Point(0, 0);
		this.grpNavegador.Name = "grpNavegador";
		this.grpNavegador.Size = new System.Drawing.Size(260, 144);
		this.grpNavegador.TabIndex = 0;
		this.grpNavegador.TabStop = false;
		this.grpNavegador.Text = "Navegador";
		this.picNavegador.BackColor = System.Drawing.Color.White;
		this.picNavegador.Dock = System.Windows.Forms.DockStyle.Fill;
		this.picNavegador.Location = new System.Drawing.Point(3, 18);
		this.picNavegador.Name = "picNavegador";
		this.picNavegador.Size = new System.Drawing.Size(254, 123);
		this.picNavegador.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
		this.picNavegador.TabIndex = 0;
		this.picNavegador.TabStop = false;
		this.tmrAquisicao.Interval = 250;
		this.tmrAquisicao.Tick += new System.EventHandler(this.TmrAquisicao_Tick);
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		base.ClientSize = new System.Drawing.Size(1260, 720);
		base.Controls.Add(this.pnlCentro);
		base.Controls.Add(this.pnlDireita);
		base.Controls.Add(this.pnlEsquerda);
		this.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.KeyPreview = true;
		base.MaximizeBox = false;
		this.MinimumSize = new System.Drawing.Size(640, 360);
		base.Name = "FormCapturaBoletim";
		this.Text = "SIBINAC - Captura de boletim";
		base.Load += new System.EventHandler(this.FormCapturaBoletim_Load);
		base.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormCapturaBoletim_KeyDown);
		this.pnlEsquerda.ResumeLayout(false);
		this.pnlTratamentoEsquerda.ResumeLayout(false);
		this.grpMostrarZonas.ResumeLayout(false);
		this.grpMostrarZonas.PerformLayout();
		this.grpIsencoes.ResumeLayout(false);
		this.grpIsencoes.PerformLayout();
		this.grpControloGrupo.ResumeLayout(false);
		this.grpControloGrupo.PerformLayout();
		this.pnlImagensAdquiridas.ResumeLayout(false);
		this.pnlControloAquisicao.ResumeLayout(false);
		this.pnlParametrosAquisicao.ResumeLayout(false);
		this.pnlParametrosAquisicao.PerformLayout();
		this.pnlDireita.ResumeLayout(false);
		this.pnlPesquisaDireita.ResumeLayout(false);
		this.grpParametrosPesquisa.ResumeLayout(false);
		this.grpParametrosPesquisa.PerformLayout();
		this.pnlFerramentasDireita.ResumeLayout(false);
		this.pnlFerramentasDireita.PerformLayout();
		this.grpDadosDemograficos.ResumeLayout(false);
		this.pnlCamposDemograficos.ResumeLayout(false);
		this.pnlCamposDemograficos.PerformLayout();
		this.pnlRodapeDireita.ResumeLayout(false);
		this.pnlCentro.ResumeLayout(false);
		this.grpImagem.ResumeLayout(false);
		this.grpImagem.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.picImagemBoletim).BeginInit();
		this.pnlRodapeCentro.ResumeLayout(false);
		this.grpZoom.ResumeLayout(false);
		this.grpZoom.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.numZoom).BeginInit();
		((System.ComponentModel.ISupportInitialize)this.trkZoom).BeginInit();
		this.grpNavegador.ResumeLayout(false);
		((System.ComponentModel.ISupportInitialize)this.picNavegador).EndInit();
		base.ResumeLayout(false);
	}
}
