using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Modules
{
    public partial class FormCapturaBoletim : Form
    {
        private enum EtapaFluxo
        {
            AquisicaoEDemograficos = 0,
            TratamentoESegmentacao = 1,
            PesquisaESubmeter = 2
        }

        private enum ModoManipulacaoRoi
        {
            Nenhum,
            Mover,
            Rodar,
            RedimensionarN,
            RedimensionarS,
            RedimensionarE,
            RedimensionarO,
            RedimensionarNE,
            RedimensionarNO,
            RedimensionarSE,
            RedimensionarSO
        }

        private enum TipoIconeFonte
        {
            Scanner,
            BoletimDigitalizado,
            ImpressoesIndividuais,
            FicheiroNist
        }

        private class EstadoCartaoSlot
        {
            public string EstadoTexto = "Não adquirido";
            public string Resolucao = "----";
            public string Tamanho = "----";
            public Color CorFundo = CorPendente;
            public bool Carregando;
        }

        private static readonly Color CorObrigatorio = Color.FromArgb(255, 245, 157);
        private static readonly Color CorAdquirido = Color.FromArgb(222, 238, 247);
        private static readonly Color CorCarregando = Color.FromArgb(216, 241, 249);
        private static readonly Color CorPendente = Color.FromArgb(229, 234, 240);

        private readonly Usuario _utilizador;
        private readonly ContextMenuStrip _menuFonte;
        private readonly Dictionary<string, Image> _imagensPorSlot = new Dictionary<string, Image>();
        private readonly Dictionary<string, string> _metaPorSlot = new Dictionary<string, string>();
        private readonly Dictionary<string, EstadoCartaoSlot> _estadoCartaoPorSlot = new Dictionary<string, EstadoCartaoSlot>();
        private readonly ScannerService _scanner = new ScannerService();
        private string _fonteScannerNome;

        private Image _iconeScannerMenu;
        private Image _iconeBoletimMenu;
        private Image _iconeDedosMenu;
        private Image _iconeNistMenu;

        private EtapaFluxo _etapaAtual = EtapaFluxo.AquisicaoEDemograficos;
        private string _idRegisto = "1101-00-1332-04-00-2026";
        private string _fonteAtual = "IQS Scanner (CTRL+1)";
        private TipoIconeFonte _tipoIconeAtual = TipoIconeFonte.Scanner;
        private string _slotAtivo = "FormMz";
        private Image _imagemAtual;
        private int _zoomPct = 100;
        private readonly Services.OnnxFingerprintSegmenter _onnxSegmenter =
            new Services.OnnxFingerprintSegmenter();
        private bool _deteccaoOnnxEmCurso;
        private bool _arrastandoImagem;
        private Point _pontoPan;
        private float _panIniX;
        private float _panIniY;
        private float _panX = 0.5f;
        private float _panY = 0.5f;
        private bool _navArrastando;
        private bool _aAdquirir;
        private bool _cancelamentoPeloUtilizador;
        private bool _popupExibido;
        private bool _parametrosExpandido;
        private int _progressoCartaoPct;

        private const float TamanhoFonteBase = 8.5f;
        private const float EscalaMinima = 0.8f;
        private const float EscalaMaxima = 1.0f;
        private float _ultimaEscalaEsquerda = -1f;
        private float _ultimaEscalaCentro = -1f;
        private float _ultimaEscalaDireita = -1f;

        private SplitContainer _splitEsquerda;
        private SplitContainer _splitDireita;

        public FormCapturaBoletim()
        {
            InitializeComponent();
            SibinacDesktop.Services.ConfirmacaoFecho.Registar(this);
            DefinirBotoesSemDialogResult(this);
            ConfigurarPaineisRecolhiveis();
            InicializarIconesFonte();
            InicializarCartoesImagensAdquiridas();
            AtualizarTextoParametrosInfo();
            TornarPaineisRedimensionaveis();
            PrepararEscalaResponsiva();
            PopularNacionalidades();
            _menuFonte = CriarMenuFonte();
            _scanner.DigitalizacaoConcluida += Scanner_DigitalizacaoConcluida;
            _scanner.EstadoAlterado += Scanner_EstadoAlterado;
            FormClosed += (s, e) =>
            {
                _scanner.Dispose();
                _iconeScannerMenu?.Dispose();
                _iconeBoletimMenu?.Dispose();
                _iconeDedosMenu?.Dispose();
                _iconeNistMenu?.Dispose();
            };

            picImagemBoletim.MouseDown += PicImagemBoletim_MouseDown;
            picImagemBoletim.MouseMove += PicImagemBoletim_MouseMove;
            picImagemBoletim.MouseUp += PicImagemBoletim_MouseUp;
            picImagemBoletim.MouseWheel += PicImagemBoletim_MouseWheel;

            picNavegador.Paint += PicNavegador_Paint;
            picNavegador.MouseDown += PicNavegador_MouseDown;
            picNavegador.MouseMove += PicNavegador_MouseMove;
            picNavegador.MouseUp += PicNavegador_MouseUp;
            picNavegador.MouseWheel += PicNavegador_MouseWheel;
        }

        public FormCapturaBoletim(Usuario utilizador) : this()
        {
            _utilizador = utilizador;
        }

        private void InicializarIconesFonte()
        {
            _iconeScannerMenu = CriarIconeFonteBitmap(TipoIconeFonte.Scanner, 18);
            _iconeBoletimMenu = CriarIconeFonteBitmap(TipoIconeFonte.BoletimDigitalizado, 18);
            _iconeDedosMenu = CriarIconeFonteBitmap(TipoIconeFonte.ImpressoesIndividuais, 18);
            _iconeNistMenu = CriarIconeFonteBitmap(TipoIconeFonte.FicheiroNist, 18);

            AtualizarIconeBotaoFonte(TipoIconeFonte.Scanner);
        }

        private void AtualizarIconeBotaoFonte(TipoIconeFonte tipo)
        {
            _tipoIconeAtual = tipo;
            var antigo = btnFonteScanner.Image;
            btnFonteScanner.Image = CriarIconeFonteBitmap(tipo, 20);
            antigo?.Dispose();
        }

        private static Bitmap CriarIconeFonteBitmap(TipoIconeFonte tipo, int tamanho)
        {
            var bmp = new Bitmap(tamanho, tamanho, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                Color azulEscuro = Color.FromArgb(29, 91, 140);
                Color azulClaro = Color.FromArgb(147, 197, 253);
                Color laranja = Color.FromArgb(234, 88, 12);

                using (var penAzul = new Pen(azulEscuro, 1.3f))
                using (var brushAzul = new SolidBrush(azulEscuro))
                using (var brushClaro = new SolidBrush(azulClaro))
                using (var brushLaranja = new SolidBrush(laranja))
                {
                    if (tipo == TipoIconeFonte.Scanner)
                    {
                        g.FillRectangle(brushClaro, 2, 5, tamanho - 5, tamanho - 7);
                        g.DrawRectangle(penAzul, 2, 5, tamanho - 5, tamanho - 7);
                        g.FillRectangle(brushAzul, 4, 8, tamanho - 9, 4);
                        g.FillRectangle(brushLaranja, tamanho - 6, 2, 4, 4);
                    }
                    else if (tipo == TipoIconeFonte.BoletimDigitalizado)
                    {
                        g.FillRectangle(brushAzul, 2, 3, tamanho - 4, tamanho - 6);
                        g.DrawRectangle(penAzul, 2, 3, tamanho - 4, tamanho - 6);
                        using (var penLinha = new Pen(Color.White, 1f))
                        {
                            int y1 = 6;
                            int y2 = tamanho - 6;
                            g.DrawLine(penLinha, 4, y1, tamanho - 5, y1);
                            g.DrawLine(penLinha, 4, (y1 + y2) / 2, tamanho - 5, (y1 + y2) / 2);
                            g.DrawLine(penLinha, tamanho / 2, y1, tamanho / 2, y2);
                        }
                    }
                    else if (tipo == TipoIconeFonte.ImpressoesIndividuais)
                    {
                        g.FillEllipse(brushAzul, 3, 4, tamanho - 7, tamanho - 6);
                        using (var penArco = new Pen(Color.White, 1.1f))
                        {
                            g.DrawArc(penArco, 5, 6, tamanho - 11, tamanho - 10, 190, 160);
                            g.DrawArc(penArco, 7, 8, tamanho - 15, tamanho - 14, 190, 160);
                        }
                        g.FillEllipse(brushLaranja, tamanho - 7, 2, 5, 5);
                    }
                    else
                    {
                        g.FillRectangle(brushAzul, 2, 5, tamanho - 5, tamanho - 7);
                        g.FillRectangle(brushClaro, 2, 3, (tamanho - 5) / 2, 3);
                        g.DrawRectangle(penAzul, 2, 5, tamanho - 5, tamanho - 7);
                        g.FillRectangle(brushLaranja, tamanho - 7, 3, 5, 4);
                    }
                }
            }
            return bmp;
        }

        private int ResolucaoSelecionadaPpi => rb1000Ppi != null && rb1000Ppi.Checked ? 1000 : 500;

        private void LblParametrosInfo_Click(object sender, EventArgs e)
        {
            _parametrosExpandido = !_parametrosExpandido;
            pnlParametrosDetalhes.Visible = _parametrosExpandido;
            pnlParametrosAquisicao.Height = _parametrosExpandido ? 316 : 204;
            AtualizarTextoParametrosInfo();
            AtualizarEscalaResponsiva();
        }

        private void ParametrosAquisicaoOpcao_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarTextoParametrosInfo();
        }

        private void AtualizarTextoParametrosInfo()
        {
            if (lblParametrosInfo == null)
                return;

            string seta = _parametrosExpandido ? "▾" : "▸";
            string ppi = ResolucaoSelecionadaPpi == 1000 ? "1000 PPI" : "500 PPI";
            string adf = (chkUsarAdf != null && chkUsarAdf.Checked) ? "ADF ativo" : "ADF não disponível";
            lblParametrosInfo.Text = $"{seta} Parâmetros ({ppi}, {adf})";
        }

        private void InicializarCartoesImagensAdquiridas()
        {
            string[] slots = { "FormMz", "Foto", "Foto1", "Foto2" };
            foreach (string slot in slots)
            {
                _estadoCartaoPorSlot[slot] = new EstadoCartaoSlot();
                Label lbl = ObterLabelSlot(slot);
                lbl.Tag = slot;
                lbl.AutoSize = false;
                lbl.Paint -= CartaoSlot_Paint;
                lbl.Paint += CartaoSlot_Paint;
            }
        }

        private void CartaoSlot_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Label lbl))
                return;

            string slot = lbl.Tag as string ?? "FormMz";
            if (!_estadoCartaoPorSlot.TryGetValue(slot, out var estado))
                estado = new EstadoCartaoSlot();

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle rectTotal = new Rectangle(0, 0, lbl.Width - 1, lbl.Height - 1);
            bool selecionado = string.Equals(_slotAtivo, slot, StringComparison.Ordinal);

            Color corBase = estado.Carregando
                ? Color.FromArgb(236, 246, 252)
                : (selecionado ? Color.FromArgb(238, 245, 252) : Color.FromArgb(245, 247, 250));

            using (var brushFundo = new SolidBrush(corBase))
                g.FillRectangle(brushFundo, rectTotal);

            if (estado.Carregando)
            {
                int larguraProgresso = (int)Math.Round(rectTotal.Width * (Math.Max(8, Math.Min(100, _progressoCartaoPct)) / 100.0));
                var rectProgresso = new Rectangle(1, 1, Math.Max(4, larguraProgresso - 1), rectTotal.Height - 1);

                using (var grad = new LinearGradientBrush(
                    rectProgresso,
                    Color.FromArgb(187, 237, 196),
                    Color.FromArgb(142, 222, 158),
                    LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(grad, rectProgresso);
                }

                using (var penBordaProg = new Pen(Color.FromArgb(95, 190, 115), 1f))
                {
                    g.DrawLine(penBordaProg, rectProgresso.Right, 1, rectProgresso.Right, rectTotal.Height - 1);
                }
            }

            int margem = 4;
            int larguraBox = Math.Min(76, Math.Max(62, lbl.Width / 3));
            var rectBox = new Rectangle(margem, margem, larguraBox, lbl.Height - margem * 2 - 1);

            if (_imagensPorSlot.TryGetValue(slot, out Image imgSlot) && imgSlot != null)
            {
                using (var brushImgBg = new SolidBrush(Color.White))
                    g.FillRectangle(brushImgBg, rectBox);

                float fit = Math.Min(rectBox.Width / (float)imgSlot.Width, rectBox.Height / (float)imgSlot.Height);
                float iw = imgSlot.Width * fit;
                float ih = imgSlot.Height * fit;
                float ix = rectBox.X + (rectBox.Width - iw) / 2f;
                float iy = rectBox.Y + (rectBox.Height - ih) / 2f;
                g.DrawImage(imgSlot, ix, iy, iw, ih);
            }
            else
            {
                Color corCaixa = estado.Carregando
                    ? Color.FromArgb(204, 242, 212)
                    : Color.FromArgb(228, 232, 238);

                using (var brushBox = new SolidBrush(corCaixa))
                    g.FillRectangle(brushBox, rectBox);

                using (var fonteEstado = new Font(lbl.Font.FontFamily, Math.Max(6.8f, lbl.Font.Size - 0.3f), FontStyle.Regular))
                using (var brushEstado = new SolidBrush(Color.FromArgb(51, 65, 85)))
                using (var sfEstado = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                })
                {
                    g.DrawString(estado.EstadoTexto, fonteEstado, brushEstado, rectBox, sfEstado);
                }
            }

            using (var penBox = new Pen(Color.FromArgb(148, 163, 184), 1f))
                g.DrawRectangle(penBox, rectBox);

            int xTexto = rectBox.Right + 7;
            int wTexto = Math.Max(20, lbl.Width - xTexto - 4);
            string titulo = ObterTituloSlot(slot);

            using (var fonteTitulo = new Font(lbl.Font.FontFamily, lbl.Font.Size, FontStyle.Bold))
            using (var fonteMeta = new Font(lbl.Font.FontFamily, Math.Max(6.8f, lbl.Font.Size - 0.3f), FontStyle.Regular))
            using (var brushTitulo = new SolidBrush(Color.FromArgb(30, 41, 59)))
            using (var brushMeta = new SolidBrush(Color.FromArgb(71, 85, 105)))
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
            {
                g.DrawString(titulo, fonteTitulo, brushTitulo, new RectangleF(xTexto, 6, wTexto, 16), sf);
                g.DrawString($"Resolução: {estado.Resolucao}", fonteMeta, brushMeta, new RectangleF(xTexto, 28, wTexto, 15), sf);
                g.DrawString($"Tamanho: {estado.Tamanho}", fonteMeta, brushMeta, new RectangleF(xTexto, 44, wTexto, 15), sf);
            }

            Color corBorda = selecionado
                ? Color.FromArgb(29, 91, 140)
                : Color.FromArgb(180, 190, 202);
            using (var penCartao = new Pen(corBorda, selecionado ? 1.4f : 1f))
                g.DrawRectangle(penCartao, rectTotal);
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
            var menu = new ContextMenuStrip();
            var scanners = new ToolStripMenuItem("Scanners", _iconeScannerMenu);
            scanners.DropDownOpening += (s, e) => PopularFontesScanner(scanners.DropDownItems);
            menu.Items.Add(scanners);
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem(
                "Importar uma imagem de um boletim digitalizado (CTRL+C)",
                _iconeBoletimMenu,
                (s, e) => ImportarImagemBoletim()));
            menu.Items.Add(new ToolStripMenuItem(
                "Importar imagens individuais de impressões digitais (CTRL+P)",
                _iconeDedosMenu,
                (s, e) => ImportarImpressoesIndividuais()));
            menu.Items.Add(new ToolStripMenuItem(
                "Importar um ficheiro NIST (CTRL+N)",
                _iconeNistMenu,
                (s, e) => ImportarFicheiroNist()));
            return menu;
        }

        private void PopularFontesScanner(ToolStripItemCollection itens)
        {
            while (itens.Count > 0)
                itens.RemoveAt(0);

            try
            {
                var fontes = _scanner.ListarFontes();
                if (fontes.Count == 0)
                {
                    var vazio = new ToolStripMenuItem("(sem scanners TWAIN)") { Enabled = false };
                    itens.Add(vazio);
                    return;
                }

                foreach (var nome in fontes)
                {
                    var nomeFonte = nome;
                    var item = new ToolStripMenuItem(nomeFonte, _iconeScannerMenu);
                    item.Click += (s, e) => SelecionarFonteScanner(nomeFonte);
                    itens.Add(item);
                }

                itens.Add(new ToolStripSeparator());
                var automatico = new ToolStripMenuItem("Automático (predefinido)", _iconeScannerMenu);
                automatico.Click += (s, e) => SelecionarFonteScanner(null);
                itens.Add(automatico);
            }
            catch (Exception ex)
            {
                itens.Add(new ToolStripMenuItem("(erro ao listar scanners)") { Enabled = false });
                itens.Add(new ToolStripMenuItem(ex.Message) { Enabled = false });
            }
        }

        private void SelecionarFonteScanner(string nomeFonte)
        {
            _fonteScannerNome = nomeFonte;
            GuardarFonteScanner(nomeFonte);
            _fonteAtual = string.IsNullOrWhiteSpace(nomeFonte)
                ? "IQS Scanner (CTRL+1)"
                : nomeFonte;
            AtualizarIconeBotaoFonte(TipoIconeFonte.Scanner);
            btnFonteScanner.Text = _fonteAtual + " ▾";
            lblFonteDesc.Text = $"▾ Fonte ({_fonteAtual})\r\nSelecionar a fonte ou importar ficheiro.";
        }

        private static string FicheiroFonteScanner()
        {
            string pasta = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SibinacDesktop");
            return Path.Combine(pasta, "scanner.txt");
        }

        private static void GuardarFonteScanner(string nomeFonte)
        {
            try
            {
                string ficheiro = FicheiroFonteScanner();
                Directory.CreateDirectory(Path.GetDirectoryName(ficheiro));
                File.WriteAllText(ficheiro, nomeFonte ?? string.Empty);
            }
            catch { }
        }

        private void RestaurarFonteScanner()
        {
            try
            {
                string ficheiro = FicheiroFonteScanner();
                if (!File.Exists(ficheiro))
                    return;

                string gravada = File.ReadAllText(ficheiro).Trim();
                if (string.IsNullOrEmpty(gravada))
                {
                    SelecionarFonteScanner(null);
                    return;
                }

                SelecionarFonteScanner(gravada);
            }
            catch { }
        }

        private void FormCapturaBoletim_Load(object sender, EventArgs e)
        {
            if (DesignMode)
                return;

            MarcarCamposObrigatorios();
            ConfigurarValoresPadrao();
            RestaurarFonteScanner();
            AplicarEtapa(EtapaFluxo.AquisicaoEDemograficos);
            AtualizarCabecalho();
            AtualizarContadorImagens();
            AtualizarEscalaResponsiva();
            Shown += FormCapturaBoletim_Shown;
        }

        private void FormCapturaBoletim_Shown(object sender, EventArgs e)
        {
            Shown -= FormCapturaBoletim_Shown;

            if (_popupExibido)
                return;

            _popupExibido = true;
            AbrirPopupIntroduzirId();
        }

        private void AbrirPopupIntroduzirId()
        {
            using (var popup = new FormIntroduzirId(_idRegisto))
            {
                if (popup.ShowDialog(this) == DialogResult.OK)
                {
                    _idRegisto = popup.NumeroRegisto;
                    txtNumeroRegisto.Text = _idRegisto;
                    AtualizarCabecalho();
                    TentarCarregarRegistoExistente();
                }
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
                cmbBoletim.SelectedIndex = 0;

            if (cmbImpressoes.Items.Count > 0 && cmbImpressoes.SelectedIndex < 0)
                cmbImpressoes.SelectedIndex = 0;

            if (cmbProcurado.Items.Count > 0 && cmbProcurado.SelectedIndex < 0)
                cmbProcurado.SelectedIndex = 0;

            if (cmbIsencoes.Items.Count > 0 && cmbIsencoes.SelectedIndex < 0)
                cmbIsencoes.SelectedIndex = 0;

            if (clbBasesPesquisa.Items.Count > 2)
            {
                clbBasesPesquisa.SetItemChecked(0, true);
                clbBasesPesquisa.SetItemChecked(2, true);
            }

            chkMostrarZonasDedos.Checked = true;
            txtNumeroRegisto.Text = _idRegisto;
        }

        private void AplicarEtapa(EtapaFluxo etapa)
        {
            _etapaAtual = etapa;

            bool etapa1 = etapa == EtapaFluxo.AquisicaoEDemograficos;
            bool etapa2 = etapa == EtapaFluxo.TratamentoESegmentacao;
            bool etapa3 = etapa == EtapaFluxo.PesquisaESubmeter;

            pnlParametrosAquisicao.Visible = etapa1;
            pnlControloAquisicao.Visible = etapa1;
            pnlTratamentoEsquerda.Visible = etapa2;

            pnlImagensAdquiridas.Visible = etapa1 || etapa2;

            grpDadosDemograficos.Visible = etapa1;
            pnlFerramentasDireita.Visible = etapa2;
            pnlPesquisaDireita.Visible = etapa3;

            if (_splitEsquerda != null)
                _splitEsquerda.Panel1Collapsed = etapa3;

            btnSeguinte.Text = etapa3 ? "Submeter" : "Seguinte";
            if (etapa2)
                ExecutarDeteccaoOnnx();
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
            AtualizarEscalaResponsiva();
        }

        private void AtualizarCabecalho()
        {
            string operador = _utilizador?.NomeExibicao ?? "Utilizador";
            string perfil = _utilizador?.Perfil ?? "Sem Perfil";

            Text = $"SIBINAC - Captura de boletim -- Usuário Actual: {operador}@{perfil} / Registo, ID: {_idRegisto}";
        }

        private void AtualizarResumoParametros()
        {
            string boletim = cmbBoletim.SelectedItem?.ToString() ?? "Cartão MZ";
            string impressoes = cmbImpressoes.SelectedItem?.ToString() ?? "Somente dedos";
            lblBoletimDesc.Text = $"• boletim ({boletim}, {impressoes})\r\nSelecionar o formato e impressões.";
            AtualizarContadorImagens();
        }

        private void AtualizarContadorImagens()
        {
            int totalSlots = string.Equals(cmbImpressoes.SelectedItem?.ToString(), "Dedos/Palmas", StringComparison.OrdinalIgnoreCase) ? 5 : 4;
            int adquiridas = _imagensPorSlot.Count;
            pnlImagensAdquiridas.Text = $"Imagens adquiridas ({adquiridas} de {totalSlots})";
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
            }
            else
            {
                _cancelamentoPeloUtilizador = true;
                _scanner.Cancelar();
                PararAquisicao();
                DefinirEstadoSlot(_slotAtivo, "Não adquirido", CorPendente, "----", "----", false);
            }
        }

        private void BtnAdquirir_Click(object sender, EventArgs e)
        {
            if (!_aAdquirir)
                IniciarAquisicaoScanner();
        }

        private void IniciarAquisicaoScanner()
        {
            try
            {
                _aAdquirir = true;
                _cancelamentoPeloUtilizador = false;
                _progressoCartaoPct = 10;
                btnIniciarAquisicao.Text = "Parar";
                prgAquisicao.Visible = true;
                prgAquisicao.Style = ProgressBarStyle.Marquee;
                lblControloSub.Text = "A digitalizar...";
                DefinirEstadoSlot(_slotAtivo, "A carregar...", CorCarregando, "----", "----", true);
                tmrAquisicao.Start();
                _scanner.IniciarAquisicao(_fonteScannerNome, Handle);
            }
            catch (Exception ex)
            {
                PararAquisicao();
                DefinirEstadoSlot(_slotAtivo, "Não adquirido", CorPendente, "----", "----", false);
                MessageBox.Show(this,
                    "Não foi possível iniciar a aquisição do scanner.\n\n" + ex.Message,
                    "Aquisição", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Scanner_EstadoAlterado(string estado)
        {
            if (IsDisposed || Disposing)
                return;

            lblControloSub.Text = estado;
        }

        private void Scanner_DigitalizacaoConcluida(ResultadoDigitalizacao resultado)
        {
            if (IsDisposed || Disposing)
                return;

            PararAquisicao();
            lblControloSub.Text = "Controlo e Monitorização\r\nControlar e monitorizar o processo de aquisição.";

            if (resultado.Imagem != null)
            {
                var imagem = resultado.Imagem;
                var tamanho = $"{imagem.Width} x {imagem.Height}";
                var resolucao = string.IsNullOrWhiteSpace(resultado.Resolucao)
                    ? $"{ResolucaoSelecionadaPpi} ppi"
                    : resultado.Resolucao;
                ConcluirAquisicaoSlot(_slotAtivo, imagem, tamanho, resolucao);
                return;
            }

            if (!string.IsNullOrWhiteSpace(resultado.Erro) && !_cancelamentoPeloUtilizador)
            {
                DefinirEstadoSlot(_slotAtivo, "Não adquirido", CorPendente, "----", "----", false);
                MessageBox.Show(this, resultado.Erro, "Aquisição",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PararAquisicao()
        {
            _aAdquirir = false;
            _progressoCartaoPct = 0;
            tmrAquisicao.Stop();
            btnIniciarAquisicao.Text = "Iniciar aquisição";
            prgAquisicao.Visible = false;
            prgAquisicao.Style = ProgressBarStyle.Blocks;
            prgAquisicao.Value = 0;

            foreach (var par in _estadoCartaoPorSlot)
            {
                if (par.Value.Carregando)
                {
                    par.Value.Carregando = false;
                    ObterLabelSlot(par.Key).Invalidate();
                }
            }
        }

        private void TmrAquisicao_Tick(object sender, EventArgs e)
        {
            if (!_aAdquirir)
            {
                PararAquisicao();
                return;
            }

            if (_progressoCartaoPct < 92)
                _progressoCartaoPct += 3;
            else
                _progressoCartaoPct = 18;

            ObterLabelSlot(_slotAtivo).Invalidate();
        }

        private void BtnReaquisicao_Click(object sender, EventArgs e)
        {
            _imagensPorSlot.Remove(_slotAtivo);
            _metaPorSlot.Remove(_slotAtivo);
            DefinirEstadoSlot(_slotAtivo, "Não adquirido", CorPendente, "----", "----", false);
            _imagemAtual = null;
            picImagemBoletim.Image = null;
            picNavegador.Image = null;
            lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
            AtualizarContadorImagens();
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void ConcluirAquisicaoSlot(string slot, Image imagem, string tamanho, string resolucao)
        {
            _imagensPorSlot[slot] = imagem;
            _metaPorSlot[slot] = $"Tamanho: {tamanho}   |   Resolução: {resolucao}";

            DefinirEstadoSlot(slot, "Adquirido", CorAdquirido, resolucao, tamanho, false);
            MostrarImagemSlot(slot);
            AtualizarContadorImagens();
        }

        private void DefinirEstadoSlot(string slot, string estado, Color cor, string resolucao, string tamanho, bool carregando = false)
        {
            if (!_estadoCartaoPorSlot.TryGetValue(slot, out var info))
            {
                info = new EstadoCartaoSlot();
                _estadoCartaoPorSlot[slot] = info;
            }

            info.EstadoTexto = estado;
            info.CorFundo = cor;
            info.Resolucao = resolucao;
            info.Tamanho = tamanho;
            info.Carregando = carregando;

            Label alvo = ObterLabelSlot(slot);
            string titulo = ObterTituloSlot(slot);
            alvo.BackColor = cor;
            alvo.Text = $"{titulo}\r\n{estado}\r\nResolução: {resolucao}\r\nTamanho: {tamanho}";
            alvo.Invalidate();
        }

        private void MostrarImagemSlot(string slot)
        {
            _slotAtivo = slot;
            if (_imagensPorSlot.TryGetValue(slot, out Image img))
            {
                _imagemAtual = img;
                _panX = _panY = 0.5f;
                picNavegador.Image = img;
                lblImagemMeta.Text = _metaPorSlot[slot];
            }
            else
            {
                _imagemAtual = null;
                picNavegador.Image = null;
                lblImagemMeta.Text = "Tamanho: ----   |   Resolução: ----";
            }

            InvalidarCacheRois();
            lblItemFormMz.Invalidate();
            lblItemFoto.Invalidate();
            lblItemFoto1.Invalidate();
            lblItemFoto2.Invalidate();

            picImagemBoletim.Image = null;
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private Label ObterLabelSlot(string slot)
        {
            switch (slot)
            {
                case "Foto": return lblItemFoto;
                case "Foto1": return lblItemFoto1;
                case "Foto2": return lblItemFoto2;
                default: return lblItemFormMz;
            }
        }

        private static string ObterTituloSlot(string slot)
        {
            switch (slot)
            {
                case "Foto": return "Cartão de Foto - Frente";
                case "Foto1": return "Cartão de Foto 1 - Frente";
                case "Foto2": return "Cartão de Foto 2 - Frente";
                default: return "Formulário de Dados MZ - Frente";
            }
        }

        private void LblItemFormMz_Click(object sender, EventArgs e) => MostrarImagemSlot("FormMz");
        private void LblItemFoto_Click(object sender, EventArgs e) => MostrarImagemSlot("Foto");
        private void LblItemFoto1_Click(object sender, EventArgs e) => MostrarImagemSlot("Foto1");
        private void LblItemFoto2_Click(object sender, EventArgs e) => MostrarImagemSlot("Foto2");

        private void ChkSelecionarLinha_CheckedChanged(object sender, EventArgs e)
        {
            InicializarRois();
            if (chkSelecionarLinha.Checked && _roiSelecionado != null)
            {
                bool topo = _roiSelecionado.Linha == 0;
                bool baseLinha = _roiSelecionado.Linha == 1;
                bool chapa = _roiSelecionado.Linha == 2;
                foreach (var r in _rois)
                {
                    if ((topo && r.Linha == 0) || (baseLinha && r.Linha == 1) || (chapa && r.Linha == 2))
                        r.Selecionada = true;
                }
            }
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void ChkSelecionarTudo_CheckedChanged(object sender, EventArgs e)
        {
            InicializarRois();
            foreach (var r in _rois)
                r.Selecionada = chkSelecionarTudo.Checked;
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void ChkMostrarZonasDedos_CheckedChanged(object sender, EventArgs e)
        {
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void BtnTabFotos_Click(object sender, EventArgs e)
        {
            btnTabFotos.BackColor = CorAdquirido;
            btnFerramentasEdicao.BackColor = CorPendente;
            lblSemFotoSelecionada.Text = _imagensPorSlot.ContainsKey("Foto")
                ? "Foto do boletim disponível"
                : "Nenhuma foto selecionada";
        }

        private void BtnFerramentasEdicao_Click(object sender, EventArgs e)
        {
            btnFerramentasEdicao.BackColor = CorAdquirido;
            btnTabFotos.BackColor = CorPendente;
            lblSemFotoSelecionada.Text = "Segmentação e zonas ativas no boletim (arraste cantos para redimensionar ou pega superior para rodar)";
        }

        private void PicImagemBoletim_Paint(object sender, PaintEventArgs e)
        {
            if (_imagemAtual != null)
            {
                CalcularVista(out _, out float ox, out float oy, out float dispW, out float dispH);
                e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                e.Graphics.DrawImage(_imagemAtual, ox, oy, dispW, dispH);
            }

            if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao && chkMostrarZonasDedos.Checked)
                DesenharRois(e.Graphics);
            else if (_etapaAtual == EtapaFluxo.PesquisaESubmeter && chkMostrarZonasDedos.Checked)
                DesenharRoisResultado(e.Graphics);
        }

        private void ImportarImagemBoletim()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Importar uma imagem de um boletim digitalizado";
                dlg.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _fonteAtual = "Importar uma imagem de um boletim digitalizado (CTRL+C)";
                    AtualizarIconeBotaoFonte(TipoIconeFonte.BoletimDigitalizado);
                    btnFonteScanner.Text = _fonteAtual + " ▾";
                    lblFonteDesc.Text = $"▾ Fonte ({_fonteAtual})\r\nSelecionar a fonte ou importar ficheiro.";

                    Image carregada = Image.FromFile(dlg.FileName);
                    string tamanho = $"{carregada.Width} x {carregada.Height}";
                    ConcluirAquisicaoSlot(_slotAtivo, carregada, tamanho, $"{ResolucaoSelecionadaPpi} ppi");
                }
            }
        }

        private void ImportarImpressoesIndividuais()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Importar imagens individuais de impressões digitais";
                dlg.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
                dlg.Multiselect = true;
                if (dlg.ShowDialog(this) == DialogResult.OK && dlg.FileNames.Length > 0)
                {
                    _fonteAtual = "Importar imagens individuais de impressões digitais (CTRL+P)";
                    AtualizarIconeBotaoFonte(TipoIconeFonte.ImpressoesIndividuais);
                    btnFonteScanner.Text = _fonteAtual + " ▾";
                    lblFonteDesc.Text = $"▾ Fonte ({_fonteAtual})\r\nSelecionar a fonte ou importar ficheiro.";

                    Image carregada = Image.FromFile(dlg.FileNames[0]);
                    string tamanho = $"{carregada.Width} x {carregada.Height}";
                    ConcluirAquisicaoSlot(_slotAtivo, carregada, tamanho, $"{ResolucaoSelecionadaPpi} ppi");
                }
            }
        }

        private void ImportarFicheiroNist()
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Title = "Importar um ficheiro NIST";
                dlg.Filter = "Ficheiros NIST (*.nst;*.nist)|*.nst;*.nist|Todos os ficheiros|*.*";
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _fonteAtual = "Importar um ficheiro NIST (CTRL+N)";
                    AtualizarIconeBotaoFonte(TipoIconeFonte.FicheiroNist);
                    btnFonteScanner.Text = _fonteAtual + " ▾";
                    lblFonteDesc.Text = $"▾ Fonte ({_fonteAtual})\r\nSelecionar a fonte ou importar ficheiro.";

                    var info = new FileInfo(dlg.FileName);
                    ConcluirAquisicaoSlot(_slotAtivo, GerarBoletimDemonstracao(), $"{info.Length} bytes", $"{ResolucaoSelecionadaPpi} ppi");
                }
            }
        }

        private Image GerarBoletimDemonstracao()
        {
            var bmp = new Bitmap(900, 1200);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var penEscuro = new Pen(Color.FromArgb(71, 85, 105), 2))
                using (var penFino = new Pen(Color.FromArgb(148, 163, 184), 1))
                using (var fonteTitulo = new Font("Segoe UI", 13, FontStyle.Bold))
                using (var fonteSub = new Font("Segoe UI", 9, FontStyle.Regular))
                using (var pincelTexto = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (var pincelCelula = new SolidBrush(Color.FromArgb(255, 255, 255)))
                {
                    g.DrawRectangle(penEscuro, 24, 24, 852, 1152);
                    g.DrawString("FORMULÁRIO DE DADOS MZ - FRENTE", fonteTitulo, pincelTexto, 44, 42);
                    g.DrawString($"Registo: {_idRegisto}   |   Fonte: {_fonteAtual}", fonteSub, pincelTexto, 44, 70);

                    for (int fila = 0; fila < 2; fila++)
                    {
                        for (int col = 0; col < 5; col++)
                        {
                            int x = 44 + col * 164;
                            int y = 115 + fila * 210;
                            g.FillRectangle(pincelCelula, x, y, 148, 180);
                            g.DrawRectangle(penEscuro, x, y, 148, 180);
                            g.DrawEllipse(penFino, x + 22, y + 25, 104, 130);
                        }
                    }

                    g.DrawRectangle(penEscuro, 44, 560, 812, 560);
                    g.DrawString("DADOS DO REGISTO E IMPRESSÕES ADQUIRIDAS", fonteTitulo, pincelTexto, 60, 578);
                }
            }
            return bmp;
        }

        private void TrkZoom_Scroll(object sender, EventArgs e)
        {
            if (numZoom.Value != trkZoom.Value)
                numZoom.Value = trkZoom.Value;

            AplicarZoom(trkZoom.Value);
        }

        private void NumZoom_ValueChanged(object sender, EventArgs e)
        {
            int val = (int)numZoom.Value;
            if (trkZoom.Value != val)
                trkZoom.Value = val;

            AplicarZoom(val);
        }

        private void AplicarZoom(int percentual)
        {
            _zoomPct = Math.Max((int)numZoom.Minimum, Math.Min((int)numZoom.Maximum, percentual));
            LimitarPan();
            lblZoomModo.Text = _zoomPct == 100 ? "100%" : "Personalizado";
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void AlterarZoomPorDelta(int delta)
        {
            int novoZoom = Math.Max((int)numZoom.Minimum, Math.Min((int)numZoom.Maximum, _zoomPct + delta));
            if (numZoom.Value != novoZoom)
                numZoom.Value = novoZoom;
            else
                AplicarZoom(novoZoom);
        }

        private void PicImagemBoletim_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_imagemAtual == null)
                return;

            int passo = e.Delta > 0 ? 15 : -15;
            AlterarZoomPorDelta(passo);
        }

        private void PicNavegador_MouseWheel(object sender, MouseEventArgs e)
        {
            if (_imagemAtual == null)
                return;

            if (PontoNavegadorParaImagem(e.Location, out float nx, out float ny))
            {
                _panX = nx;
                _panY = ny;
            }

            int passo = e.Delta > 0 ? 15 : -15;
            AlterarZoomPorDelta(passo);
        }

        private void CalcularVista(out float escala, out float ox, out float oy, out float dispW, out float dispH)
        {
            escala = 1f; ox = oy = 0f; dispW = dispH = 0f;
            if (_imagemAtual == null || _imagemAtual.Width <= 0 || _imagemAtual.Height <= 0)
                return;
            if (picImagemBoletim.Width <= 0 || picImagemBoletim.Height <= 0)
                return;

            float fit = Math.Min(
                picImagemBoletim.Width / (float)_imagemAtual.Width,
                picImagemBoletim.Height / (float)_imagemAtual.Height);
            escala = fit * (_zoomPct / 100f);
            dispW = _imagemAtual.Width * escala;
            dispH = _imagemAtual.Height * escala;

            float cx = _panX * _imagemAtual.Width;
            float cy = _panY * _imagemAtual.Height;
            ox = picImagemBoletim.Width / 2f - cx * escala;
            oy = picImagemBoletim.Height / 2f - cy * escala;
        }

        private void LimitarPan()
        {
            if (_imagemAtual == null) { _panX = _panY = 0.5f; return; }
            CalcularVista(out float escala, out _, out _, out _, out _);
            if (escala <= 0) return;

            float meiaViewX = picImagemBoletim.Width / 2f / escala;
            float meiaViewY = picImagemBoletim.Height / 2f / escala;

            float cx = _panX * _imagemAtual.Width;
            float cy = _panY * _imagemAtual.Height;

            if (_imagemAtual.Width * escala <= picImagemBoletim.Width)
                cx = _imagemAtual.Width / 2f;
            else
                cx = Math.Max(meiaViewX, Math.Min(_imagemAtual.Width - meiaViewX, cx));

            if (_imagemAtual.Height * escala <= picImagemBoletim.Height)
                cy = _imagemAtual.Height / 2f;
            else
                cy = Math.Max(meiaViewY, Math.Min(_imagemAtual.Height - meiaViewY, cy));

            _panX = cx / _imagemAtual.Width;
            _panY = cy / _imagemAtual.Height;
        }

        private bool PontoNavegadorParaImagem(Point p, out float nx, out float ny)
        {
            nx = ny = 0f;
            if (_imagemAtual == null || picNavegador.Width <= 0 || picNavegador.Height <= 0)
                return false;

            float fit = Math.Min(
                picNavegador.Width / (float)_imagemAtual.Width,
                picNavegador.Height / (float)_imagemAtual.Height);
            float w = _imagemAtual.Width * fit;
            float h = _imagemAtual.Height * fit;
            float ox = (picNavegador.Width - w) / 2f;
            float oy = (picNavegador.Height - h) / 2f;

            if (p.X < ox || p.X > ox + w || p.Y < oy || p.Y > oy + h)
                return false;

            nx = (p.X - ox) / w;
            ny = (p.Y - oy) / h;
            return true;
        }

        private bool RoiNaPosicaoNavegador(Point p, out RoiRegiao roiAlvo)
        {
            roiAlvo = null;
            if (_imagemAtual == null || _etapaAtual != EtapaFluxo.TratamentoESegmentacao ||
                !chkMostrarZonasDedos.Checked || picNavegador.Width <= 0 || picNavegador.Height <= 0)
                return false;

            float fit = Math.Min(
                picNavegador.Width / (float)_imagemAtual.Width,
                picNavegador.Height / (float)_imagemAtual.Height);
            float w = _imagemAtual.Width * fit;
            float h = _imagemAtual.Height * fit;
            float ox = (picNavegador.Width - w) / 2f;
            float oy = (picNavegador.Height - h) / 2f;

            InicializarRois();
            var pt = new PointF(p.X, p.Y);
            for (int i = _rois.Count - 1; i >= 0; i--)
            {
                var roi = _rois[i];
                float rx = ox + roi.Area.X * w;
                float ry = oy + roi.Area.Y * h;
                float rw = roi.Area.Width * w;
                float rh = roi.Area.Height * h;
                var centro = new PointF(rx + rw / 2f, ry + rh / 2f);
                var local = RodarPonto(pt, centro, -roi.AnguloGraus);
                if (local.X >= rx && local.X <= rx + rw && local.Y >= ry && local.Y <= ry + rh)
                {
                    roiAlvo = roi;
                    return true;
                }
            }
            return false;
        }

        private void PicNavegador_MouseDown(object sender, MouseEventArgs e)
        {
            picNavegador.Focus();

            if (e.Button == MouseButtons.Left && RoiNaPosicaoNavegador(e.Location, out RoiRegiao roi))
            {
                roi.Selecionada = true;
                _roiSelecionado = roi;
                FocarRoi(roi);
                picNavegador.Invalidate();
                return;
            }

            if (e.Button == MouseButtons.Left && PontoNavegadorParaImagem(e.Location, out float nx, out float ny))
            {
                _navArrastando = true;
                _panX = nx;
                _panY = ny;
                LimitarPan();
                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
            }
        }

        private void PicNavegador_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_navArrastando) return;
            if (PontoNavegadorParaImagem(e.Location, out float nx, out float ny))
            {
                _panX = nx;
                _panY = ny;
                LimitarPan();
                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
            }
        }

        private void PicNavegador_MouseUp(object sender, MouseEventArgs e)
        {
            _navArrastando = false;
            picNavegador.Invalidate();
        }

        private void PicNavegador_Paint(object sender, PaintEventArgs e)
        {
            if (_imagemAtual == null || picNavegador.Image == null)
                return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            CalcularVista(out float escala, out float oxm, out float oym, out float dispW, out float dispH);
            float vx0 = Math.Max(0f, (0f - oxm) / dispW);
            float vy0 = Math.Max(0f, (0f - oym) / dispH);
            float vx1 = Math.Min(1f, (picImagemBoletim.Width - oxm) / dispW);
            float vy1 = Math.Min(1f, (picImagemBoletim.Height - oym) / dispH);
            if (vx1 <= vx0 || vy1 <= vy0 || dispW <= 0) return;

            float fit = Math.Min(
                picNavegador.Width / (float)_imagemAtual.Width,
                picNavegador.Height / (float)_imagemAtual.Height);
            float w = _imagemAtual.Width * fit;
            float h = _imagemAtual.Height * fit;
            float ox = (picNavegador.Width - w) / 2f;
            float oy = (picNavegador.Height - h) / 2f;

            if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao && chkMostrarZonasDedos.Checked)
            {
                InicializarRois();
                using (var penRoi = new Pen(Color.FromArgb(180, 0, 195, 225), 1f))
                using (var penRoiSel = new Pen(Color.FromArgb(235, 210, 40), 1.5f))
                {
                    foreach (var roi in _rois)
                    {
                        var rr = new RectangleF(
                            ox + roi.Area.X * w,
                            oy + roi.Area.Y * h,
                            roi.Area.Width * w,
                            roi.Area.Height * h);

                        var estado = e.Graphics.Save();
                        float cx = rr.X + rr.Width / 2f;
                        float cy = rr.Y + rr.Height / 2f;
                        e.Graphics.TranslateTransform(cx, cy);
                        e.Graphics.RotateTransform(roi.AnguloGraus);
                        e.Graphics.DrawRectangle(
                            roi.Selecionada ? penRoiSel : penRoi,
                            -rr.Width / 2f, -rr.Height / 2f, rr.Width, rr.Height);
                        e.Graphics.Restore(estado);
                    }
                }
            }

            var r = new RectangleF(ox + vx0 * w, oy + vy0 * h, (vx1 - vx0) * w, (vy1 - vy0) * h);
            using (var brush = new SolidBrush(Color.FromArgb(24, 220, 38, 38)))
                e.Graphics.FillRectangle(brush, r);
            using (var pen = new Pen(Color.FromArgb(220, 38, 38), 1.6f))
                e.Graphics.DrawRectangle(pen, r.X, r.Y, r.Width, r.Height);
        }

        private void FormCapturaBoletim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.D1)
            {
                SelecionarFonteScanner(null);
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
            else if (e.Control && (e.KeyCode == Keys.Oemplus || e.KeyCode == Keys.Add))
            {
                AlterarZoomPorDelta(15);
                e.Handled = true;
            }
            else if (e.Control && (e.KeyCode == Keys.OemMinus || e.KeyCode == Keys.Subtract))
            {
                AlterarZoomPorDelta(-15);
                e.Handled = true;
            }
        }

        private void BtnSeguinte_Click(object sender, EventArgs e)
        {
            if (_etapaAtual == EtapaFluxo.AquisicaoEDemograficos)
            {
                if (!ValidarDadosDemograficos())
                    return;

                if (_imagemAtual == null)
                {
                    MessageBox.Show(
                        this,
                        "É obrigatório adquirir ou importar a imagem do boletim antes de avançar para a segmentação.",
                        "Imagem Obrigatória",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                AplicarEtapa(EtapaFluxo.TratamentoESegmentacao);
                return;
            }

            if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
            {
                InicializarRois();
                if (!_rois.Any(r => r.Selecionada))
                {
                    MessageBox.Show(
                        this,
                        "Selecione pelo menos uma zona de segmentação (clique numa caixa do boletim) antes de continuar.",
                        "Zonas de Segmentação",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                AplicarEtapa(EtapaFluxo.PesquisaESubmeter);
                return;
            }

            SubmeterBoletim();
        }

        private bool ValidarDadosDemograficos()
        {
            var faltas = new List<string>();
            Control primeiroFoco = null;

            if (cmbTipoRegisto.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cmbTipoRegisto.Text))
            {
                faltas.Add("Tipo de Registo");
                primeiroFoco = primeiroFoco ?? cmbTipoRegisto;
            }

            if (string.IsNullOrWhiteSpace(txtNumeroRegisto.Text))
            {
                faltas.Add("Número de Registo");
                primeiroFoco = primeiroFoco ?? txtNumeroRegisto;
            }

            if (string.IsNullOrWhiteSpace(txtNomeCompleto.Text))
            {
                faltas.Add("Nome Completo");
                primeiroFoco = primeiroFoco ?? txtNomeCompleto;
            }

            if (cmbSexo.SelectedIndex < 0 || string.IsNullOrWhiteSpace(cmbSexo.Text))
            {
                faltas.Add("Sexo");
                primeiroFoco = primeiroFoco ?? cmbSexo;
            }

            if (clbInfracoes.CheckedItems.Count == 0)
            {
                faltas.Add("Infração / Ocorrência (selecione pelo menos uma)");
                primeiroFoco = primeiroFoco ?? clbInfracoes;
            }

            if (faltas.Count == 0)
                return true;

            var sb = new StringBuilder("Não é possível avançar. Preencha todos os campos obrigatórios (marcados a amarelo):\r\n\r\n");
            foreach (string campo in faltas)
                sb.AppendLine("• " + campo);

            MessageBox.Show(this, sb.ToString(), "Campos Obrigatórios em Falta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            primeiroFoco?.Focus();
            return false;
        }

        private void SubmeterBoletim()
        {
            if (cmbAdicionarUlf.SelectedIndex < 0)
            {
                MessageBox.Show(
                    this,
                    "Selecione uma opção no campo obrigatório «Adicionar ao ULF».",
                    "Campos Obrigatórios",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cmbAdicionarUlf.Focus();
                return;
            }

            var bases = new List<string>();
            foreach (object item in clbBasesPesquisa.CheckedItems)
                bases.Add(item.ToString());

            try
            {
                var dados = MontarBoletimCaptura();
                DatabaseService.RegistarBoletim(dados, _utilizador?.Id);

                MessageBox.Show(
                    this,
                    $"Boletim registado com sucesso.\r\n\r\n" +
                    $"Número de Registo: {dados.NumeroRegisto}\r\n" +
                    $"Adicionar ao ULF: {dados.AdicionarUlf}\r\n" +
                    $"Bases a pesquisar: {string.Join(", ", dados.BasesPesquisa)}\r\n" +
                    $"Zonas de segmentação: {dados.Zonas.Count}",
                    "SIBINAC — Submeter Boletim",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Não foi possível gravar o boletim na base de dados.\r\n" + ex.Message,
                    "SIBINAC — Erro de Base de Dados",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private BoletimCaptura MontarBoletimCaptura()
        {
            var dados = new BoletimCaptura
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

            foreach (object item in clbInfracoes.CheckedItems)
                dados.Infracoes.Add(item.ToString());

            foreach (object item in clbBasesPesquisa.CheckedItems)
                dados.BasesPesquisa.Add(item.ToString());

            InicializarRois();
            foreach (var roi in _rois)
            {
                dados.Zonas.Add(new ZonaSegmentacao
                {
                    Codigo = roi.Codigo,
                    X = roi.Area.X,
                    Y = roi.Area.Y,
                    Largura = roi.Area.Width,
                    Altura = roi.Area.Height,
                    Selecionada = roi.Selecionada
                });
            }

            foreach (var par in _imagensPorSlot)
                dados.ImagensPorSlot[par.Key] =
                    $"{par.Value?.Width ?? 0}x{par.Value?.Height ?? 0}";

            foreach (var par in _imagensPorSlot)
                if (par.Value != null)
                    dados.ImagensBitmap[par.Key] = par.Value;

            return dados;
        }

        private void TentarCarregarRegistoExistente()
        {
            try
            {
                var dados = DatabaseService.ObterBoletimPorRegisto(_idRegisto);
                if (dados == null) return;

                txtNomeCompleto.Text = dados.NomeCompleto ?? "";
                txtAlcunha.Text = dados.Alcunha ?? "";
                txtNomePai.Text = dados.NomePai ?? "";
                txtNomeMae.Text = dados.NomeMae ?? "";
                txtDataNascimento.Text = dados.DataNascimento ?? "";
                txtNumeroBi.Text = dados.NumeroBI ?? "";
                txtNaturalidade.Text = dados.Naturalidade ?? "";
                txtProvincia.Text = dados.Provincia ?? "";
                txtDistrito.Text = dados.Distrito ?? "";
                txtPostoAdm.Text = dados.PostoAdministrativo ?? "";
                txtLocalidade.Text = dados.Localidade ?? "";
                txtResidencia.Text = dados.Residencia ?? "";
                txtNumeroProcesso.Text = dados.NumeroProcesso ?? "";
                txtNumeroAuto.Text = dados.NumeroAuto ?? "";

                SelecionarComboPorTexto(cmbTipoRegisto, dados.TipoRegisto);
                SelecionarComboPorTexto(cmbProcurado, dados.Procurado);
                SelecionarComboPorTexto(cmbSexo, dados.Sexo);
                SelecionarComboPorTexto(cmbEstadoCivil, dados.EstadoCivil);
                SelecionarComboPorTexto(cmbNacionalidade, dados.Nacionalidade);
                SelecionarComboPorTexto(cmbBoletim, dados.Boletim);
                SelecionarComboPorTexto(cmbImpressoes, dados.Impressoes);
                SelecionarComboPorTexto(cmbAdicionarUlf, dados.AdicionarUlf);
                SelecionarComboPorTexto(cmbIsencoes, dados.Isencoes);

                foreach (var infr in dados.Infracoes)
                    MarcarItem(clbInfracoes, infr, true);

                foreach (var b in dados.BasesPesquisa)
                    MarcarItem(clbBasesPesquisa, b, true);

                InicializarRois();
                foreach (var z in dados.Zonas)
                {
                    if (string.Equals(z.Codigo, "DTS", StringComparison.OrdinalIgnoreCase))
                        continue;

                    var roi = _rois.Find(r => r.Codigo == z.Codigo);
                    if (roi != null)
                    {
                        roi.Area = new RectangleF(z.X, z.Y, z.Largura, z.Altura);
                        roi.Selecionada = z.Selecionada;
                        roi.CacheValido = false;
                    }
                }
                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
            }
            catch { }
        }

        private static void SelecionarComboPorTexto(ComboBox combo, string texto)
        {
            if (string.IsNullOrWhiteSpace(texto)) return;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i].ToString(), texto, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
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
                    return;
                }
            }
        }

        private void BtnVoltar_Click(object sender, EventArgs e)
        {
            if (_etapaAtual == EtapaFluxo.PesquisaESubmeter)
            {
                AplicarEtapa(EtapaFluxo.TratamentoESegmentacao);
                return;
            }

            if (_etapaAtual == EtapaFluxo.TratamentoESegmentacao)
            {
                AplicarEtapa(EtapaFluxo.AquisicaoEDemograficos);
                return;
            }

            Close();
        }

        private void BtnCancelarInferior_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TornarPaineisRedimensionaveis()
        {
            int altura = Math.Max(360, ClientSize.Height);
            int larguraEsquerda = pnlEsquerda.Width;
            int larguraDireita = pnlDireita.Width;
            int larguraCentro = Math.Max(400, ClientSize.Width - larguraEsquerda - larguraDireita - 12);

            Controls.Remove(pnlEsquerda);
            Controls.Remove(Centro);
            Controls.Remove(pnlDireita);

            pnlEsquerda.Dock = DockStyle.Fill;
            Centro.Dock = DockStyle.Fill;
            pnlDireita.Dock = DockStyle.Fill;

            int larguraSplitDireita = larguraCentro + larguraDireita + 6;

            _splitDireita = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 6,
                BackColor = Color.FromArgb(203, 213, 225),
                Size = new Size(larguraSplitDireita, altura)
            };
            _splitDireita.Panel1MinSize = 280;
            _splitDireita.Panel2MinSize = 160;
            _splitDireita.Panel1.Controls.Add(Centro);
            _splitDireita.Panel2.Controls.Add(pnlDireita);
            DefinirSplitterDistance(_splitDireita, larguraCentro);

            _splitEsquerda = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterWidth = 6,
                BackColor = Color.FromArgb(203, 213, 225),
                Size = new Size(ClientSize.Width, altura)
            };
            _splitEsquerda.Panel1MinSize = 150;
            _splitEsquerda.Panel2MinSize = 460;
            _splitEsquerda.Panel1.Controls.Add(pnlEsquerda);
            _splitEsquerda.Panel2.Controls.Add(_splitDireita);
            DefinirSplitterDistance(_splitEsquerda, larguraEsquerda);

            Controls.Add(_splitEsquerda);
            _splitEsquerda.BringToFront();
            _splitEsquerda.SplitterMoved += (s, e) => AtualizarEscalaResponsiva();
            _splitDireita.SplitterMoved += (s, e) => AtualizarEscalaResponsiva();
        }

        private static void DefinirSplitterDistance(SplitContainer split, int distancia)
        {
            int maximo = split.Width - split.Panel2MinSize - split.SplitterWidth;
            int minimo = split.Panel1MinSize;
            split.SplitterDistance = maximo < minimo
                ? minimo
                : Math.Max(minimo, Math.Min(distancia, maximo));
        }

        private void AjustarSplitters()
        {
            if (_splitEsquerda == null || _splitDireita == null)
                return;

            int maxEsquerda = _splitEsquerda.Width - _splitEsquerda.Panel2MinSize - _splitEsquerda.SplitterWidth;
            if (maxEsquerda >= _splitEsquerda.Panel1MinSize)
                _splitEsquerda.SplitterDistance = Math.Min(252, maxEsquerda);

            int maxPainel2 = _splitDireita.Width - _splitDireita.Panel1MinSize - _splitDireita.SplitterWidth;
            int larguraDireita = Math.Max(_splitDireita.Panel2MinSize, Math.Min(368, maxPainel2));
            int distanciaCentro = _splitDireita.Width - larguraDireita - _splitDireita.SplitterWidth;
            int maxCentro = _splitDireita.Width - _splitDireita.Panel2MinSize - _splitDireita.SplitterWidth;
            _splitDireita.SplitterDistance = Math.Max(_splitDireita.Panel1MinSize, Math.Min(distanciaCentro, maxCentro));
        }

        private void PrepararEscalaResponsiva()
        {
            NormalizarFontes(this);
            AtualizarEscalaResponsiva();
        }

        private static void NormalizarFontes(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                if (DeveEscalarFonte(c) && c.Font != null)
                {
                    c.Font = new Font(c.Font.FontFamily, TamanhoFonteBase, c.Font.Style, c.Font.Unit);
                }
                NormalizarFontes(c);
            }
        }

        private static bool DeveEscalarFonte(Control c)
        {
            return c is Label || c is Button || c is CheckBox || c is RadioButton ||
                   c is GroupBox || c is ComboBox || c is TextBox || c is ListBox ||
                   c is CheckedListBox || c is NumericUpDown || c is LinkLabel;
        }

        private void AtualizarEscalaResponsiva()
        {
            if (IsDisposed)
                return;

            AplicarEscalaPainelSeMudou(pnlEsquerda, 252, 720, ref _ultimaEscalaEsquerda);
            AplicarEscalaPainelSeMudou(Centro, 628, 720, ref _ultimaEscalaCentro);
            AplicarEscalaPainelSeMudou(pnlDireita, 368, 720, ref _ultimaEscalaDireita);
        }

        private void AplicarEscalaPainelSeMudou(Control painel, int larguraDesenho, int alturaDesenho, ref float ultimaEscala)
        {
            if (painel == null || painel.Width <= 0 || painel.Height <= 0)
                return;

            float escala = LimitarEscala((float)Math.Sqrt(
                (painel.Width / (float)larguraDesenho) *
                (painel.Height / (float)alturaDesenho)));

            AplicarEscalaSeMudou(painel, escala, ref ultimaEscala);
        }

        private static void AplicarEscalaSeMudou(Control raiz, float escala, ref float ultimaEscala)
        {
            if (Math.Abs(escala - ultimaEscala) <= 0.01f)
                return;

            ultimaEscala = escala;
            AplicarEscalaControles(raiz, escala);
        }

        private static float LimitarEscala(float escala)
        {
            return Math.Max(EscalaMinima, Math.Min(EscalaMaxima, escala));
        }

        private static void AplicarEscalaControles(Control raiz, float escala)
        {
            foreach (Control c in raiz.Controls)
            {
                if (DeveEscalarFonte(c) && c.Font != null)
                {
                    float tamanho = TamanhoFonteBase * escala;
                    if (Math.Abs(c.Font.Size - tamanho) > 0.05f)
                        c.Font = new Font(c.Font.FontFamily, tamanho, c.Font.Style, c.Font.Unit);

                    GarantirAlturaMinima(c);
                    c.Invalidate();
                }

                AplicarEscalaControles(c, escala);
            }
        }

        /// <summary>
        /// Garante que nenhum botão fecha o formulário via DialogResult —
        /// este formulário não é um diálogo; sem isto, botões com DialogResult
        /// definido no Designer faziam o form pedir confirmação de saída.
        /// </summary>
        private static void DefinirBotoesSemDialogResult(Control raiz)
        {
            foreach (Control c in raiz.Controls)
            {
                var btn = c as Button;
                if (btn != null && btn.DialogResult != DialogResult.None)
                    btn.DialogResult = DialogResult.None;
                DefinirBotoesSemDialogResult(c);
            }
        }

        private static void GarantirAlturaMinima(Control c)
        {
            if (!(c is Button || c is ComboBox || c is TextBox || c is NumericUpDown) || c.Font == null)
                return;

            if (c.Name == "btnFonteScanner")
                return;

            int alturaMinima = c.Font.Height + 6;
            if (c.Height < alturaMinima)
                c.Height = alturaMinima;
        }

        // =====================================================================
        // PAINÉIS RECOLHÍVEIS / MAXIMIZÁVEIS
        // =====================================================================
        // Cada painel alvo ganha uma barra superior própria com botões:
        //   «–»  → minimiza: o painel vira uma faixa fina na base do formulário.
        //   «□»  → maximiza: o painel sobrepõe-se a todo o formulário.
        //   «❐»  → repõe o estado (volta ao sítio e tamanho originais).
        // =====================================================================

        private class EstadoPainel
        {
            public Control Painel;
            public Control PaiOriginal;
            public int IndiceOriginal;
            public DockStyle DockOriginal;
            public Size TamanhoOriginal;
            public bool Minimizado;
            public bool Maximizado;
            public Panel Barra;
            public Button BtnRecolher;
            public Button BtnMaximizar;
            public readonly Dictionary<Control, bool> Visibilidade = new Dictionary<Control, bool>();
        }

        private readonly Dictionary<string, EstadoPainel> _paineisRecolhiveis =
            new Dictionary<string, EstadoPainel>();

        private void ConfigurarPaineisRecolhiveis()
        {
            ConfigurarPainelRecolhivel(pnlEsquerda, "PAINEL ESQUERDO");
            ConfigurarPainelRecolhivel(grpImagem, "IMAGEM DO BOLETIM");
            ConfigurarPainelRecolhivel(pnlDireita, "PAINEL DIREITO");
            TornarNavegadorZoomRedimensionavel();
        }

        // ------------------------------------------------------------------
        // Navegador/Zoom redimensionáveis: arrastar a borda direita do
        // grpNavegador ajusta a sua largura; o grpZoom ocupa o resto.
        // ------------------------------------------------------------------
        private bool _arrastandoNavegador;
        private int _larguraNavegadorInicial;
        private int _xMouseInicial;

        private void TornarNavegadorZoomRedimensionavel()
        {
            if (grpNavegador == null || grpZoom == null || pnlRodapeCentro == null)
                return;

            grpNavegador.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left && e.X >= grpNavegador.Width - 8)
                {
                    _arrastandoNavegador = true;
                    _larguraNavegadorInicial = grpNavegador.Width;
                    _xMouseInicial = Cursor.Position.X;
                    grpNavegador.Capture = true;
                }
            };
            grpNavegador.MouseMove += (s, e) =>
            {
                if (_arrastandoNavegador) return;
                grpNavegador.Cursor = e.X >= grpNavegador.Width - 8 ? Cursors.SizeWE : Cursors.Default;
            };
            grpNavegador.MouseUp += (s, e) =>
            {
                if (_arrastandoNavegador)
                {
                    _arrastandoNavegador = false;
                    grpNavegador.Capture = false;
                }
            };

            // Arrasto ao nível do form para não depender do Capture do painel.
            MouseMove += (s, e) =>
            {
                if (!_arrastandoNavegador) return;
                int dx = Cursor.Position.X - _xMouseInicial;
                int nova = Math.Max(80, Math.Min(pnlRodapeCentro.Width - 220, _larguraNavegadorInicial + dx));
                grpNavegador.Width = nova;
            };
            MouseUp += (s, e) =>
            {
                if (_arrastandoNavegador)
                {
                    _arrastandoNavegador = false;
                    grpNavegador.Capture = false;
                }
            };
        }

        private void ConfigurarPainelRecolhivel(Control painel, string titulo)
        {
            if (painel == null)
                return;

            var estado = new EstadoPainel { Painel = painel };
            _paineisRecolhiveis[painel.Name] = estado;

            // Barra de controlo flutuante — sobrepõe-se ao canto superior
            // direito do painel sem ocupar espaço nem esconder conteúdo.
            var barra = new Panel
            {
                Dock = DockStyle.None,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Height = 24,
                Width = 168,
                BackColor = Color.FromArgb(13, 27, 42),
                Padding = new Padding(4, 0, 2, 0)
            };

            var lbl = new Label
            {
                Text = titulo,
                ForeColor = Color.FromArgb(0, 200, 230),
                Font = new Font("Segoe UI Semibold", 6.5F),
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            estado.BtnRecolher = CriarBotaoBarra("–", "Recolher para a base");
            estado.BtnMaximizar = CriarBotaoBarra("□", "Maximizar sobre o formulário");
            estado.BtnRecolher.Click += (s, e) => AlternarRecolhido(estado);
            estado.BtnMaximizar.Click += (s, e) => AlternarMaximizado(estado);

            barra.Controls.Add(estado.BtnMaximizar);
            barra.Controls.Add(estado.BtnRecolher);
            barra.Controls.Add(lbl);
            estado.BtnMaximizar.Dock = DockStyle.Right;
            estado.BtnMaximizar.Width = 30;
            estado.BtnRecolher.Dock = DockStyle.Right;
            estado.BtnRecolher.Width = 30;
            lbl.Dock = DockStyle.Fill;

            // Posição inicial: canto superior direito do painel.
            barra.Location = new Point(
                Math.Max(0, painel.Width - barra.Width - 4), 4);

            painel.Controls.Add(barra);
            barra.BringToFront();
            estado.Barra = barra;
        }

        private static Button CriarBotaoBarra(string texto, string dica)
        {
            var b = new Button
            {
                Text = texto,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(13, 27, 42),
                ForeColor = Color.FromArgb(0, 200, 230),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(0, 200, 230);
            b.FlatAppearance.BorderSize = 1;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 91, 140);
            b.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 170, 220);
            return b;
        }

        private void AlternarRecolhido(EstadoPainel estado)
        {
            if (estado.Maximizado)
                RestaurarPainel(estado);
            else if (estado.Minimizado)
                RestaurarPainel(estado);
            else
                MinimizarPainel(estado);
        }

        private void AlternarMaximizado(EstadoPainel estado)
        {
            if (estado.Maximizado || estado.Minimizado)
            {
                if (estado.Maximizado)
                    RestaurarPainel(estado);
                else
                    MaximizarPainel(estado);
            }
            else
                MaximizarPainel(estado);
        }

        /// <summary>Guarda o estado original (na primeira alteração) e afasta o painel para a base do formulário.</summary>
        private void MinimizarPainel(EstadoPainel estado)
        {
            var painel = estado.Painel;
            if (estado.PaiOriginal == null)
            {
                estado.PaiOriginal = painel.Parent;
                estado.IndiceOriginal = estado.PaiOriginal.Controls.GetChildIndex(painel);
                estado.DockOriginal = painel.Dock;
                estado.TamanhoOriginal = painel.Size;
            }

            // Esconde todo o conteúdo excepto a barra de controlo.
            estado.Visibilidade.Clear();
            foreach (Control c in painel.Controls)
            {
                if (c == estado.Barra) continue;
                estado.Visibilidade[c] = c.Visible;
                c.Visible = false;
            }

            // Move para o nível do formulário como faixa overlay na base —
            // fica POR CIMA de tudo (incluindo Navegador/Zoom), nunca escondida.
            if (painel.Parent != this)
            {
                painel.Parent.Controls.Remove(painel);
                Controls.Add(painel);
            }

            painel.Dock = DockStyle.None;
            painel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            int hBarra = estado.Barra != null ? estado.Barra.Height : 24;
            painel.Bounds = new Rectangle(0, ClientSize.Height - hBarra, ClientSize.Width, hBarra);
            estado.Minimizado = true;
            estado.Maximizado = false;
            estado.BtnRecolher.Text = "▲";
            estado.BtnMaximizar.Text = "□";
            painel.BringToFront();
        }

        /// <summary>Faz o painel ocupar todo o formulário, por cima dos restantes.</summary>
        private void MaximizarPainel(EstadoPainel estado)
        {
            var painel = estado.Painel;
            if (estado.PaiOriginal == null)
            {
                estado.PaiOriginal = painel.Parent;
                estado.IndiceOriginal = estado.PaiOriginal.Controls.GetChildIndex(painel);
                estado.DockOriginal = painel.Dock;
                estado.TamanhoOriginal = painel.Size;
            }

            // Repõe a visibilidade do conteúdo.
            foreach (var kv in estado.Visibilidade)
                kv.Key.Visible = kv.Value;
            estado.Visibilidade.Clear();

            if (painel.Parent != this)
            {
                painel.Parent.Controls.Remove(painel);
                Controls.Add(painel);
            }

            painel.Dock = DockStyle.Fill;
            painel.Size = ClientSize;
            estado.Minimizado = false;
            estado.Maximizado = true;
            estado.BtnRecolher.Text = "–";
            estado.BtnMaximizar.Text = "❐";
            painel.BringToFront();
        }

        /// <summary>Devolve o painel ao pai, posição e tamanho originais.</summary>
        private void RestaurarPainel(EstadoPainel estado)
        {
            var painel = estado.Painel;
            if (estado.PaiOriginal == null)
                return;

            foreach (var kv in estado.Visibilidade)
                kv.Key.Visible = kv.Value;
            estado.Visibilidade.Clear();

            if (painel.Parent != estado.PaiOriginal)
            {
                painel.Parent?.Controls.Remove(painel);
                estado.PaiOriginal.Controls.Add(painel);
                estado.PaiOriginal.Controls.SetChildIndex(painel, estado.IndiceOriginal);
            }

            painel.Size = estado.TamanhoOriginal;
            painel.Dock = estado.DockOriginal;
            painel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            estado.Minimizado = false;
            estado.Maximizado = false;
            estado.BtnRecolher.Text = "–";
            estado.BtnMaximizar.Text = "□";
        }

        /// <summary>Caixa amarela de conteúdo: retângulo normalizado + rotação local (graus).</summary>
        private class CaixaAmarela
        {
            public RectangleF Area;
            public float AnguloLocalGraus;
        }

        /// <summary>
        /// Deteção automática ONNX: corre a inferência em background e aplica
        /// as caixas às ROIs por código. Uma vez por imagem; ajuste manual
        /// posterior continua possível.
        /// </summary>
        private void ExecutarDeteccaoOnnx()
        {
            if (_deteccaoOnnxEmCurso || !ImagemUtilizavel(_imagemAtual) || DesignMode)
                return;

            if (!_onnxSegmenter.ModeloDisponivel)
            {
                lblControloSub.Text = "Deteção automática ONNX: modelo 'Models/fingerprint_detector.onnx' não encontrado na pasta de execução.";
                return;
            }

            _deteccaoOnnxEmCurso = true;
            lblControloSub.Text = "Deteção automática ONNX em curso...";
            var img = _imagemAtual;

            System.Threading.Tasks.Task.Run(() =>
            {
                List<Services.OnnxFingerprintSegmenter.Deteccao> dets;
                try
                {
                    using (var bmp = img as Bitmap ?? new Bitmap(img))
                        dets = _onnxSegmenter.Detetar(bmp);
                }
                catch { dets = new List<Services.OnnxFingerprintSegmenter.Deteccao>(); }

                if (IsDisposed || Disposing) return;
                try { BeginInvoke((Action)(() => AplicarDeteccoesOnnx(dets))); }
                catch { }
            });
        }

        private void AplicarDeteccoesOnnx(List<Services.OnnxFingerprintSegmenter.Deteccao> dets)
        {
            _deteccaoOnnxEmCurso = false;
            if (dets == null || dets.Count == 0)
            {
                lblControloSub.Text = "Deteção automática ONNX: nenhuma impressão detetada.";
                return;
            }

            InicializarRois();
            int aplicadas = 0;
            foreach (var det in dets)
            {
                var roi = _rois.FirstOrDefault(r =>
                    string.Equals(r.Codigo, det.Codigo, StringComparison.OrdinalIgnoreCase));
                if (roi == null || det.Confianca < 0.20f) continue;

                roi.Area = det.Area;
                roi.AnguloGraus = Math.Max(-35f, Math.Min(35f, det.AnguloGraus));
                roi.CacheValido = false;
                aplicadas++;
            }

            lblControloSub.Text = aplicadas > 0
                ? $"Deteção automática ONNX: {aplicadas} impressões localizadas."
                : "Deteção automática ONNX: impressão detetada mas sem correspondência na grelha.";
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        /// <summary>True se a imagem existe e está válida (não disposta).</summary>
        private static bool ImagemUtilizavel(Image img)
        {
            if (img == null) return false;
            try { return img.Width > 0 && img.Height > 0; }
            catch { return false; }
        }

        private class RoiRegiao
        {
            public string Codigo;
            public int Linha;
            public RectangleF Area;
            public float AnguloGraus;
            public bool Selecionada;

            public RectangleF? Conteudo;
            public List<CaixaAmarela> Conteudos;
            public RectangleF AreaCache;
            public float AnguloCache;
            public bool CacheValido;
        }

        private readonly List<RoiRegiao> _rois = new List<RoiRegiao>();
        private RoiRegiao _roiSelecionado;
        private RoiRegiao _roiAtivoManipulacao;
        private ModoManipulacaoRoi _modoManipulacao = ModoManipulacaoRoi.Nenhum;
        private Point _pontoArrastoInicial;
        private RectangleF _areaArrastoInicial;
        private float _anguloInicial;
        private bool _roiClicado;
        private bool _roiMovido;

        private const float RaioPega = 5.5f;
        private const float DistanciaPegaRotacao = 22f;

        private void InvalidarCacheRois()
        {
            foreach (var roi in _rois)
            {
                roi.CacheValido = false;
                roi.Conteudos = null;
                roi.Conteudo = null;
            }
        }

        private void InicializarRois()
        {
            if (_rois.Count > 0) return;

            string[] dedosTopo = { "RT", "RI", "RM", "RR", "RL" };
            string[] dedosBase = { "LT", "LI", "LM", "LR", "LL" };

            for (int i = 0; i < 5; i++)
            {
                float x = 0.055f + i * 0.182f;
                _rois.Add(new RoiRegiao
                {
                    Codigo = dedosTopo[i],
                    Linha = 0,
                    Area = new RectangleF(x, 0.145f, 0.155f, 0.125f)
                });
                _rois.Add(new RoiRegiao
                {
                    Codigo = dedosBase[i],
                    Linha = 1,
                    Area = new RectangleF(x, 0.285f, 0.155f, 0.125f)
                });
            }

            _rois.Add(new RoiRegiao
            {
                Codigo = "LFF-S",
                Linha = 2,
                Area = new RectangleF(0.045f, 0.445f, 0.305f, 0.145f)
            });
            _rois.Add(new RoiRegiao
            {
                Codigo = "LT-S",
                Linha = 2,
                Area = new RectangleF(0.365f, 0.445f, 0.125f, 0.165f)
            });
            _rois.Add(new RoiRegiao
            {
                Codigo = "RT-S",
                Linha = 2,
                Area = new RectangleF(0.505f, 0.445f, 0.125f, 0.165f)
            });
            _rois.Add(new RoiRegiao
            {
                Codigo = "RFF-S",
                Linha = 2,
                Area = new RectangleF(0.645f, 0.445f, 0.310f, 0.145f)
            });
        }

        private RectangleF RoiParaCliente(RoiRegiao roi)
        {
            CalcularVista(out _, out float ox, out float oy, out float dispW, out float dispH);
            return new RectangleF(
                ox + roi.Area.X * dispW,
                oy + roi.Area.Y * dispH,
                roi.Area.Width * dispW,
                roi.Area.Height * dispH);
        }

        private static PointF RodarPonto(PointF ponto, PointF centro, float graus)
        {
            if (Math.Abs(graus) < 0.001f)
                return ponto;

            double rad = graus * Math.PI / 180.0;
            float cos = (float)Math.Cos(rad);
            float sin = (float)Math.Sin(rad);
            float dx = ponto.X - centro.X;
            float dy = ponto.Y - centro.Y;
            return new PointF(
                centro.X + dx * cos - dy * sin,
                centro.Y + dx * sin + dy * cos);
        }

        private static float Distancia(PointF a, PointF b)
        {
            float dx = a.X - b.X;
            float dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        private ModoManipulacaoRoi DetectarAlcaRoi(RoiRegiao roi, Point pCliente)
        {
            RectangleF rect = RoiParaCliente(roi);
            if (rect.Width <= 0 || rect.Height <= 0)
                return ModoManipulacaoRoi.Nenhum;

            PointF centro = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
            PointF pLocal = RodarPonto(pCliente, centro, -roi.AnguloGraus);

            PointF pRotacao = new PointF(centro.X, rect.Top - DistanciaPegaRotacao);
            if (Distancia(pLocal, pRotacao) <= RaioPega + 3f)
                return ModoManipulacaoRoi.Rodar;

            PointF no = new PointF(rect.Left, rect.Top);
            PointF ne = new PointF(rect.Right, rect.Top);
            PointF se = new PointF(rect.Right, rect.Bottom);
            PointF so = new PointF(rect.Left, rect.Bottom);
            PointF n = new PointF(centro.X, rect.Top);
            PointF s = new PointF(centro.X, rect.Bottom);
            PointF e = new PointF(rect.Right, centro.Y);
            PointF o = new PointF(rect.Left, centro.Y);

            float tol = RaioPega + 2.5f;
            if (Distancia(pLocal, no) <= tol) return ModoManipulacaoRoi.RedimensionarNO;
            if (Distancia(pLocal, ne) <= tol) return ModoManipulacaoRoi.RedimensionarNE;
            if (Distancia(pLocal, se) <= tol) return ModoManipulacaoRoi.RedimensionarSE;
            if (Distancia(pLocal, so) <= tol) return ModoManipulacaoRoi.RedimensionarSO;
            if (Distancia(pLocal, n) <= tol) return ModoManipulacaoRoi.RedimensionarN;
            if (Distancia(pLocal, s) <= tol) return ModoManipulacaoRoi.RedimensionarS;
            if (Distancia(pLocal, e) <= tol) return ModoManipulacaoRoi.RedimensionarE;
            if (Distancia(pLocal, o) <= tol) return ModoManipulacaoRoi.RedimensionarO;

            if (rect.Contains(pLocal))
                return ModoManipulacaoRoi.Mover;

            return ModoManipulacaoRoi.Nenhum;
        }

        private Cursor ObterCursorParaModo(ModoManipulacaoRoi modo)
        {
            switch (modo)
            {
                case ModoManipulacaoRoi.Mover: return Cursors.SizeAll;
                case ModoManipulacaoRoi.Rodar: return Cursors.UpArrow;
                case ModoManipulacaoRoi.RedimensionarN:
                case ModoManipulacaoRoi.RedimensionarS: return Cursors.SizeNS;
                case ModoManipulacaoRoi.RedimensionarE:
                case ModoManipulacaoRoi.RedimensionarO: return Cursors.SizeWE;
                case ModoManipulacaoRoi.RedimensionarNO:
                case ModoManipulacaoRoi.RedimensionarSE: return Cursors.SizeNWSE;
                case ModoManipulacaoRoi.RedimensionarNE:
                case ModoManipulacaoRoi.RedimensionarSO: return Cursors.SizeNESW;
                default: return Cursors.Default;
            }
        }

        private bool HitTestRois(Point p, out RoiRegiao roiAlvo, out ModoManipulacaoRoi modoAlvo)
        {
            if (_roiSelecionado != null)
            {
                var mSel = DetectarAlcaRoi(_roiSelecionado, p);
                if (mSel != ModoManipulacaoRoi.Nenhum)
                {
                    roiAlvo = _roiSelecionado;
                    modoAlvo = mSel;
                    return true;
                }
            }

            for (int i = _rois.Count - 1; i >= 0; i--)
            {
                var m = DetectarAlcaRoi(_rois[i], p);
                if (m != ModoManipulacaoRoi.Nenhum)
                {
                    roiAlvo = _rois[i];
                    modoAlvo = m;
                    return true;
                }
            }

            roiAlvo = null;
            modoAlvo = ModoManipulacaoRoi.Nenhum;
            return false;
        }

        private void PicImagemBoletim_MouseDown(object sender, MouseEventArgs e)
        {
            picImagemBoletim.Focus();

            // Com zoom >100%, clique fora das ROIs arrasta a imagem (cursor de mão).
            if (_imagemAtual != null && e.Button == MouseButtons.Left && _zoomPct > 100)
            {
                bool modoRoi = _etapaAtual == EtapaFluxo.TratamentoESegmentacao && chkMostrarZonasDedos.Checked;
                bool atingiuRoi = false;
                if (modoRoi)
                {
                    InicializarRois();
                    atingiuRoi = HitTestRois(e.Location, out _, out _);
                }

                if (!atingiuRoi)
                {
                    _arrastandoImagem = true;
                    _pontoPan = e.Location;
                    _panIniX = _panX;
                    _panIniY = _panY;
                    picImagemBoletim.Cursor = Cursors.Hand;
                    return;
                }
            }

            if (_etapaAtual != EtapaFluxo.TratamentoESegmentacao || !chkMostrarZonasDedos.Checked || e.Button != MouseButtons.Left)
                return;

            InicializarRois();

            if (HitTestRois(e.Location, out RoiRegiao roi, out ModoManipulacaoRoi modo))
            {
                if (!chkSelecionarTudo.Checked && !chkSelecionarLinha.Checked)
                {
                    foreach (var r in _rois)
                        r.Selecionada = false;
                }

                roi.Selecionada = true;
                _roiSelecionado = roi;
                _roiAtivoManipulacao = roi;
                _modoManipulacao = modo;
                _roiClicado = true;
                _roiMovido = false;
                _pontoArrastoInicial = e.Location;
                _areaArrastoInicial = roi.Area;
                _anguloInicial = roi.AnguloGraus;
                picImagemBoletim.Cursor = ObterCursorParaModo(modo);
            }
            else
            {
                _roiSelecionado = null;
            }

            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void PicImagemBoletim_MouseMove(object sender, MouseEventArgs e)
        {
            // Arrasto da imagem ampliada (pan).
            if (_arrastandoImagem && _imagemAtual != null)
            {
                CalcularVista(out _, out _, out _, out float dispWP, out float dispHP);
                if (dispWP > 0 && dispHP > 0)
                {
                    _panX = _panIniX - (e.X - _pontoPan.X) / dispWP;
                    _panY = _panIniY - (e.Y - _pontoPan.Y) / dispHP;
                    LimitarPan();
                    picImagemBoletim.Invalidate();
                    picNavegador.Invalidate();
                }
                picImagemBoletim.Cursor = Cursors.Hand;
                return;
            }

            if (_etapaAtual != EtapaFluxo.TratamentoESegmentacao || !chkMostrarZonasDedos.Checked)
            {
                picImagemBoletim.Cursor = _zoomPct > 100 ? Cursors.Hand : Cursors.Default;
                return;
            }

            if (_roiAtivoManipulacao == null || _modoManipulacao == ModoManipulacaoRoi.Nenhum)
            {
                if (HitTestRois(e.Location, out _, out ModoManipulacaoRoi modoHover))
                    picImagemBoletim.Cursor = ObterCursorParaModo(modoHover);
                else
                    picImagemBoletim.Cursor = _zoomPct > 100 ? Cursors.Hand : Cursors.Default;
                return;
            }

            CalcularVista(out _, out _, out _, out float dispW, out float dispH);
            if (dispW <= 0 || dispH <= 0) return;

            if (Math.Abs(e.X - _pontoArrastoInicial.X) > 2 || Math.Abs(e.Y - _pontoArrastoInicial.Y) > 2)
                _roiMovido = true;

            if (_modoManipulacao == ModoManipulacaoRoi.Rodar)
            {
                RectangleF rect = RoiParaCliente(_roiAtivoManipulacao);
                PointF centro = new PointF(rect.X + rect.Width / 2f, rect.Y + rect.Height / 2f);
                double angAtual = Math.Atan2(e.Y - centro.Y, e.X - centro.X) * 180.0 / Math.PI;
                double angIni = Math.Atan2(_pontoArrastoInicial.Y - centro.Y, _pontoArrastoInicial.X - centro.X) * 180.0 / Math.PI;
                float novoAngulo = _anguloInicial + (float)(angAtual - angIni);
                while (novoAngulo > 180f) novoAngulo -= 360f;
                while (novoAngulo < -180f) novoAngulo += 360f;
                _roiAtivoManipulacao.AnguloGraus = novoAngulo;
                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
                return;
            }

            float dx = (e.X - _pontoArrastoInicial.X) / dispW;
            float dy = (e.Y - _pontoArrastoInicial.Y) / dispH;

            if (_modoManipulacao == ModoManipulacaoRoi.Mover)
            {
                var a = _areaArrastoInicial;
                a.X = Math.Max(0f, Math.Min(1f - a.Width, a.X + dx));
                a.Y = Math.Max(0f, Math.Min(1f - a.Height, a.Y + dy));
                _roiAtivoManipulacao.Area = a;
            }
            else
            {
                double rad = -_roiAtivoManipulacao.AnguloGraus * Math.PI / 180.0;
                float cos = (float)Math.Cos(rad);
                float sin = (float)Math.Sin(rad);
                float dxPx = (e.X - _pontoArrastoInicial.X) * cos - (e.Y - _pontoArrastoInicial.Y) * sin;
                float dyPx = (e.X - _pontoArrastoInicial.X) * sin + (e.Y - _pontoArrastoInicial.Y) * cos;
                float ldx = dxPx / dispW;
                float ldy = dyPx / dispH;

                const float minW = 0.03f;
                const float minH = 0.03f;

                float left = _areaArrastoInicial.Left;
                float top = _areaArrastoInicial.Top;
                float right = _areaArrastoInicial.Right;
                float bottom = _areaArrastoInicial.Bottom;

                if (_modoManipulacao == ModoManipulacaoRoi.RedimensionarO ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarNO ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarSO)
                {
                    left = Math.Max(0f, Math.Min(right - minW, left + ldx));
                }

                if (_modoManipulacao == ModoManipulacaoRoi.RedimensionarE ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarNE ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarSE)
                {
                    right = Math.Min(1f, Math.Max(left + minW, right + ldx));
                }

                if (_modoManipulacao == ModoManipulacaoRoi.RedimensionarN ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarNO ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarNE)
                {
                    top = Math.Max(0f, Math.Min(bottom - minH, top + ldy));
                }

                if (_modoManipulacao == ModoManipulacaoRoi.RedimensionarS ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarSO ||
                    _modoManipulacao == ModoManipulacaoRoi.RedimensionarSE)
                {
                    bottom = Math.Min(1f, Math.Max(top + minH, bottom + ldy));
                }

                _roiAtivoManipulacao.Area = new RectangleF(left, top, right - left, bottom - top);
            }

            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private void PicImagemBoletim_MouseUp(object sender, MouseEventArgs e)
        {
            if (_arrastandoImagem)
            {
                _arrastandoImagem = false;
                picImagemBoletim.Cursor = _zoomPct > 100 ? Cursors.Hand : Cursors.Default;
                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
                return;
            }

            if (_roiAtivoManipulacao != null)
            {
                var roi = _roiAtivoManipulacao;
                bool foiCliqueSimples = _roiClicado && !_roiMovido && _modoManipulacao == ModoManipulacaoRoi.Mover;

                _roiAtivoManipulacao = null;
                _modoManipulacao = ModoManipulacaoRoi.Nenhum;
                _roiClicado = false;
                _roiMovido = false;
                picImagemBoletim.Cursor = Cursors.Default;

                if (foiCliqueSimples && e.Clicks == 2)
                {
                    if (!AjustarRoiAoConteudo(roi))
                        FocarRoi(roi);
                }

                picImagemBoletim.Invalidate();
                picNavegador.Invalidate();
            }
        }

        private void FocarRoi(RoiRegiao roi)
        {
            if (_imagemAtual == null || roi == null)
                return;
            if (picImagemBoletim.Width <= 0 || picImagemBoletim.Height <= 0)
                return;

            float fit = Math.Min(
                picImagemBoletim.Width / (float)_imagemAtual.Width,
                picImagemBoletim.Height / (float)_imagemAtual.Height);
            if (fit <= 0)
                return;

            float roiW = roi.Area.Width * _imagemAtual.Width;
            float roiH = roi.Area.Height * _imagemAtual.Height;
            if (roiW <= 0 || roiH <= 0)
                return;

            float escala = Math.Min(
                picImagemBoletim.Width * 0.70f / roiW,
                picImagemBoletim.Height * 0.70f / roiH);

            int zoom = (int)Math.Round(escala / fit * 100f);
            zoom = Math.Max((int)numZoom.Minimum, Math.Min((int)numZoom.Maximum, zoom));

            if (trkZoom.Value != zoom)
                trkZoom.Value = zoom;
            else
                AplicarZoom(zoom);

            _panX = roi.Area.X + roi.Area.Width * 0.5f;
            _panY = roi.Area.Y + roi.Area.Height * 0.5f;
            LimitarPan();
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
        }

        private bool AjustarRoiAoConteudo(RoiRegiao roi)
        {
            if (_imagemAtual == null || roi == null)
                return false;

            int imgW = _imagemAtual.Width;
            int imgH = _imagemAtual.Height;
            var r = new RectangleF(
                roi.Area.X * imgW, roi.Area.Y * imgH,
                roi.Area.Width * imgW, roi.Area.Height * imgH);
            if (r.Width < 8 || r.Height < 8)
                return false;

            float padX = r.Width * 0.9f;
            float padY = r.Height * 0.9f;
            int jx0 = Math.Max(0, (int)Math.Floor(r.X - padX));
            int jy0 = Math.Max(0, (int)Math.Floor(r.Y - padY));
            int jx1 = Math.Min(imgW, (int)Math.Ceiling(r.Right + padX));
            int jy1 = Math.Min(imgH, (int)Math.Ceiling(r.Bottom + padY));
            int jw = jx1 - jx0, jh = jy1 - jy0;
            if (jw < 30 || jh < 30)
                return false;

            float esc = Math.Min(1f, 220f / Math.Max(jw, jh));
            int aw = Math.Max(10, (int)(jw * esc));
            int ah = Math.Max(10, (int)(jh * esc));

            RectangleF caixa;
            using (var amostra = new Bitmap(aw, ah, PixelFormat.Format24bppRgb))
            {
                var src = new RectangleF(jx0, jy0, jw, jh);
                using (var g = Graphics.FromImage(amostra))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(_imagemAtual, new RectangleF(0, 0, aw, ah), src, GraphicsUnit.Pixel);
                }

                caixa = DetetarCaixaConteudoCinza(amostra);
            }

            if (caixa.IsEmpty)
                return false;

            float fx = jw / (float)aw;
            float fy = jh / (float)ah;
            float nx = (jx0 + caixa.Left * fx) / imgW;
            float ny = (jy0 + caixa.Top * fy) / imgH;
            float nw = caixa.Width * fx / imgW;
            float nh = caixa.Height * fy / imgH;

            nx = Math.Max(0f, Math.Min(1f - nw, nx));
            ny = Math.Max(0f, Math.Min(1f - nh, ny));

            roi.Area = new RectangleF(nx, ny, nw, nh);
            roi.AnguloGraus = 0f;
            roi.Selecionada = true;
            roi.CacheValido = false;
            _roiSelecionado = roi;
            picImagemBoletim.Invalidate();
            picNavegador.Invalidate();
            return true;
        }

        private static RectangleF DetetarCaixaConteudoCinza(Bitmap amostra)
        {
            int w = amostra.Width;
            int h = amostra.Height;
            if (w < 20 || h < 20)
                return RectangleF.Empty;

            var dados = amostra.LockBits(
                new Rectangle(0, 0, w, h),
                ImageLockMode.ReadOnly,
                PixelFormat.Format24bppRgb);
            int stride = Math.Abs(dados.Stride);
            byte[] pixels = new byte[stride * h];
            Marshal.Copy(dados.Scan0, pixels, 0, pixels.Length);
            amostra.UnlockBits(dados);

            var cinza = new bool[w * h];
            for (int y = 0; y < h; y++)
            {
                int linha = y * stride;
                int baseIdx = y * w;
                for (int x = 0; x < w; x++)
                {
                    int i = linha + x * 3;
                    int l = (pixels[i + 2] * 299 + pixels[i + 1] * 587 + pixels[i] * 114) / 1000;
                    cinza[baseIdx + x] = l >= 55 && l <= 215;
                }
            }

            int limiarLinha = Math.Max(3, (int)(w * 0.05));
            int limiarCol = Math.Max(3, (int)(h * 0.05));

            int minY = h, maxY = -1, minX = w, maxX = -1;
            for (int y = 0; y < h; y++)
            {
                int contagem = 0;
                int baseIdx = y * w;
                for (int x = 0; x < w; x++)
                    if (cinza[baseIdx + x]) contagem++;
                if (contagem >= limiarLinha)
                {
                    if (y < minY) minY = y;
                    maxY = y;
                }
            }
            for (int x = 0; x < w; x++)
            {
                int contagem = 0;
                for (int y = 0; y < h; y++)
                    if (cinza[y * w + x]) contagem++;
                if (contagem >= limiarCol)
                {
                    if (x < minX) minX = x;
                    maxX = x;
                }
            }

            if (maxX < minX || maxY < minY)
                return RectangleF.Empty;

            int bw = maxX - minX + 1;
            int bh = maxY - minY + 1;
            if (bw < w * 0.08f || bh < h * 0.08f)
                return RectangleF.Empty;

            int dentro = 0;
            for (int y = minY; y <= maxY; y++)
            {
                int baseIdx = y * w;
                for (int x = minX; x <= maxX; x++)
                    if (cinza[baseIdx + x]) dentro++;
            }
            if (dentro < bw * bh * 0.08)
                return RectangleF.Empty;

            return new RectangleF(minX, minY, bw, bh);
        }

        private RectangleF? ObterConteudoRoi(RoiRegiao roi)
        {
            var lista = ObterConteudosRoi(roi);
            return lista.Count > 0 ? lista[0].Area : (RectangleF?)null;
        }

        /// <summary>
        /// Devolve as caixas de conteúdo (delimitadores amarelos) da ROI.
        /// LFF-S e RFF-S produzem 4 caixas ajustadas a cada impressão simultânea;
        /// LT-S e RT-S produzem 2 caixas para os polegares inferiores;
        /// ROIs individuais produzem 1 caixa centrada no núcleo/impressão.
        /// </summary>
        private List<CaixaAmarela> ObterConteudosRoi(RoiRegiao roi)
        {
            if (roi.CacheValido && roi.Area.Equals(roi.AreaCache) &&
                Math.Abs(roi.AnguloCache - roi.AnguloGraus) < 0.01f &&
                roi.Conteudos != null)
                return roi.Conteudos;

            roi.Conteudos = DetetarConteudosNaRoi(roi);
            roi.Conteudo = roi.Conteudos.Count > 0 ? roi.Conteudos[0].Area : (RectangleF?)null;
            roi.AreaCache = roi.Area;
            roi.AnguloCache = roi.AnguloGraus;
            roi.CacheValido = true;
            return roi.Conteudos;
        }

        private static int DedosEsperadosNaRoi(string codigo)
        {
            if (codigo == "LFF-S" || codigo == "RFF-S") return 4;
            if (codigo == "LT-S" || codigo == "RT-S") return 2;
            return 1;
        }

        private struct ComponenteImpressao
        {
            public int MinX;
            public int MinY;
            public int MaxX;
            public int MaxY;
            public int AreaPx;
            public double CentroX;
            public double CentroY;
            public float AnguloGraus;
            public bool Valido;
        }

        private static bool[] ExtrairMascaraTintaLimpa(
            Image imagem, float rx, float ry, float rw, float rh, float anguloRoiGraus,
            out int aw, out int ah, out int jx0, out int jy0, out int jw, out int jh)
        {
            aw = ah = jx0 = jy0 = jw = jh = 0;
            int imgW = imagem.Width;
            int imgH = imagem.Height;

            float mx = rw * 0.035f;
            float my = rh * 0.04f;
            jx0 = Math.Max(0, (int)Math.Floor(rx + mx));
            jy0 = Math.Max(0, (int)Math.Floor(ry + my));
            int jx1 = Math.Min(imgW, (int)Math.Ceiling(rx + rw - mx));
            int jy1 = Math.Min(imgH, (int)Math.Ceiling(ry + rh - my));
            jw = jx1 - jx0;
            jh = jy1 - jy0;
            if (jw < 24 || jh < 18)
                return null;

            float esc = Math.Min(1f, 280f / Math.Max(jw, jh));
            aw = Math.Max(20, (int)Math.Round(jw * esc));
            ah = Math.Max(16, (int)Math.Round(jh * esc));

            byte[] pixels;
            int stride;
            using (var amostra = new Bitmap(aw, ah, PixelFormat.Format24bppRgb))
            {
                var src = new RectangleF(jx0, jy0, jw, jh);
                using (var g = Graphics.FromImage(amostra))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(imagem, new RectangleF(0, 0, aw, ah), src, GraphicsUnit.Pixel);
                }

                var dados = amostra.LockBits(
                    new Rectangle(0, 0, aw, ah),
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format24bppRgb);
                stride = Math.Abs(dados.Stride);
                pixels = new byte[stride * ah];
                Marshal.Copy(dados.Scan0, pixels, 0, pixels.Length);
                amostra.UnlockBits(dados);
            }

            // Calcula luminância média do fundo do papel (percentil alto / bordas)
            // para adaptar o limiar de tinta ao contraste real de cada fotografia.
            var lumas = new int[aw * ah];
            for (int y = 0; y < ah; y++)
            {
                int linha = y * stride;
                int baseIdx = y * aw;
                for (int x = 0; x < aw; x++)
                {
                    int i = linha + x * 3;
                    lumas[baseIdx + x] = (pixels[i + 2] * 299 + pixels[i + 1] * 587 + pixels[i] * 114) / 1000;
                }
            }

            int fundoEst = EstimarLuminanciaFundo(lumas, aw, ah);
            int limiarEscuro = Math.Max(110, Math.Min(212, (int)(fundoEst * 0.82f)));

            var tinta = new bool[aw * ah];
            for (int idx = 0; idx < lumas.Length; idx++)
                tinta[idx] = lumas[idx] <= limiarEscuro;

            // Remove linhas horizontais contínuas de grade/texto fino que atravessem toda a largura
            int limiarLinhaGrade = (int)(aw * 0.72f);
            for (int y = 0; y < ah; y++)
            {
                int baseIdx = y * aw;
                int cnt = 0;
                for (int x = 0; x < aw; x++)
                    if (tinta[baseIdx + x]) cnt++;
                if (cnt >= limiarLinhaGrade)
                {
                    for (int x = 0; x < aw; x++)
                        tinta[baseIdx + x] = false;
                }
            }

            // Remove ruído isolado (despeckle 3x3) e aplica fechamento suave (dilatação + erosão)
            // para unir cristas papilares dentro da mesma impressão sem fundir dedos separados.
            var limpo = new bool[aw * ah];
            for (int y = 1; y < ah - 1; y++)
            {
                for (int x = 1; x < aw - 1; x++)
                {
                    int idx = y * aw + x;
                    if (!tinta[idx]) continue;
                    int viz = 0;
                    for (int dy = -1; dy <= 1; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if ((dx != 0 || dy != 0) && tinta[idx + dy * aw + dx]) viz++;
                    if (viz >= 2)
                        limpo[idx] = true;
                }
            }

            var dilatada = new bool[aw * ah];
            for (int y = 1; y < ah - 1; y++)
            {
                for (int x = 1; x < aw - 1; x++)
                {
                    int idx = y * aw + x;
                    bool tem = false;
                    for (int dy = -1; dy <= 1 && !tem; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if (limpo[(y + dy) * aw + (x + dx)]) { tem = true; break; }
                    dilatada[idx] = tem;
                }
            }

            var fechada = new bool[aw * ah];
            for (int y = 1; y < ah - 1; y++)
            {
                for (int x = 1; x < aw - 1; x++)
                {
                    int idx = y * aw + x;
                    bool todos = true;
                    for (int dy = -1; dy <= 1 && todos; dy++)
                        for (int dx = -1; dx <= 1; dx++)
                            if (!dilatada[(y + dy) * aw + (x + dx)]) { todos = false; break; }
                    fechada[idx] = todos;
                }
            }

            // Se a ROI estiver rodada pelo utilizador, compensa na máscara de análise
            if (Math.Abs(anguloRoiGraus) > 0.5f)
            {
                var rotada = new bool[aw * ah];
                double rad = anguloRoiGraus * Math.PI / 180.0;
                float cos = (float)Math.Cos(rad);
                float sin = (float)Math.Sin(rad);
                float cx = (aw - 1) * 0.5f;
                float cy = (ah - 1) * 0.5f;

                for (int y = 0; y < ah; y++)
                {
                    for (int x = 0; x < aw; x++)
                    {
                        float dx = x - cx;
                        float dy = y - cy;
                        int sx = (int)Math.Round(cx + dx * cos - dy * sin);
                        int sy = (int)Math.Round(cy + dx * sin + dy * cos);
                        if (sx >= 0 && sx < aw && sy >= 0 && sy < ah)
                            rotada[y * aw + x] = fechada[sy * aw + sx];
                    }
                }
                return rotada;
            }

            return fechada;
        }

        private static int EstimarLuminanciaFundo(int[] lumas, int aw, int ah)
        {
            var hist = new int[256];
            int total = 0;
            for (int y = 0; y < ah; y++)
            {
                bool bordaY = y < 2 || y >= ah - 2;
                int baseIdx = y * aw;
                for (int x = 0; x < aw; x++)
                {
                    if (bordaY || x < 2 || x >= aw - 2)
                    {
                        int v = Math.Max(0, Math.Min(255, lumas[baseIdx + x]));
                        hist[v]++;
                        total++;
                    }
                }
            }

            if (total == 0)
                return 225;

            int alvo = (int)(total * 0.65);
            int acum = 0;
            for (int v = 255; v >= 0; v--)
            {
                acum += hist[v];
                if (acum >= alvo)
                    return v;
            }
            return 225;
        }

        private static List<ComponenteImpressao> ExtrairComponentesConectadas(
            bool[] mascara, int aw, int ah, int minAreaPx)
        {
            var componentes = new List<ComponenteImpressao>();
            var visitado = new bool[aw * ah];
            var fila = new Queue<int>();

            int[] dx8 = { -1, 0, 1, -1, 1, -1, 0, 1 };
            int[] dy8 = { -1, -1, -1, 0, 0, 1, 1, 1 };

            for (int y0 = 0; y0 < ah; y0++)
            {
                for (int x0 = 0; x0 < aw; x0++)
                {
                    int start = y0 * aw + x0;
                    if (!mascara[start] || visitado[start])
                        continue;

                    visitado[start] = true;
                    fila.Clear();
                    fila.Enqueue(start);

                    int minX = x0, maxX = x0, minY = y0, maxY = y0;
                    int area = 0;
                    double sumX = 0, sumY = 0;
                    var pts = new List<Point>();

                    while (fila.Count > 0)
                    {
                        int cur = fila.Dequeue();
                        int cx = cur % aw;
                        int cy = cur / aw;
                        area++;
                        sumX += cx;
                        sumY += cy;
                        pts.Add(new Point(cx, cy));

                        if (cx < minX) minX = cx;
                        if (cx > maxX) maxX = cx;
                        if (cy < minY) minY = cy;
                        if (cy > maxY) maxY = cy;

                        for (int k = 0; k < 8; k++)
                        {
                            int nx = cx + dx8[k];
                            int ny = cy + dy8[k];
                            if (nx < 0 || nx >= aw || ny < 0 || ny >= ah)
                                continue;
                            int nIdx = ny * aw + nx;
                            if (mascara[nIdx] && !visitado[nIdx])
                            {
                                visitado[nIdx] = true;
                                fila.Enqueue(nIdx);
                            }
                        }
                    }

                    if (area < minAreaPx)
                        continue;

                    double meanX = sumX / area;
                    double meanY = sumY / area;
                    double sxx = 0, syy = 0, sxy = 0;
                    for (int i = 0; i < pts.Count; i++)
                    {
                        double dx = pts[i].X - meanX;
                        double dy = pts[i].Y - meanY;
                        sxx += dx * dx;
                        syy += dy * dy;
                        sxy += dx * dy;
                    }

                    float ang = 0f;
                    if (pts.Count >= 12)
                    {
                        double theta = 0.5 * Math.Atan2(2.0 * sxy, sxx - syy) * 180.0 / Math.PI;
                        // Eixo principal vertical corresponde a ~90° ou -90°
                        double desvio = theta >= 0 ? theta - 90.0 : theta + 90.0;
                        if (Math.Abs(desvio) <= 52.0)
                            ang = (float)desvio;
                    }

                    componentes.Add(new ComponenteImpressao
                    {
                        MinX = minX,
                        MinY = minY,
                        MaxX = maxX,
                        MaxY = maxY,
                        AreaPx = area,
                        CentroX = meanX,
                        CentroY = meanY,
                        AnguloGraus = ang,
                        Valido = true
                    });
                }
            }

            return componentes;
        }

        private List<CaixaAmarela> DetetarConteudosNaRoi(RoiRegiao roi)
        {
            var resultado = new List<CaixaAmarela>();
            if (_imagemAtual == null || roi == null)
                return resultado;

            int imgW = _imagemAtual.Width;
            int imgH = _imagemAtual.Height;
            float rx = roi.Area.X * imgW;
            float ry = roi.Area.Y * imgH;
            float rw = roi.Area.Width * imgW;
            float rh = roi.Area.Height * imgH;
            if (rw < 20 || rh < 16)
                return resultado;

            var mascara = ExtrairMascaraTintaLimpa(
                _imagemAtual, rx, ry, rw, rh, roi.AnguloGraus,
                out int aw, out int ah, out int jx0, out int jy0, out int jw, out int jh);
            if (mascara == null)
                return resultado;

            int esperados = DedosEsperadosNaRoi(roi.Codigo);
            int minArea = Math.Max(14, (int)(aw * ah * 0.012f));
            var comps = ExtrairComponentesConectadas(mascara, aw, ah, minArea);

            if (esperados <= 1)
            {
                if (comps.Count == 0)
                {
                    var fallback = DetetarConteudoNaRoi(roi);
                    if (fallback.HasValue)
                        resultado.Add(new CaixaAmarela { Area = fallback.Value, AnguloLocalGraus = 0f });
                    return resultado;
                }

                // Escolhe o componente principal mais central e com maior área
                double cxRoi = aw * 0.5;
                double cyRoi = ah * 0.5;
                var melhor = comps
                    .OrderByDescending(c => c.AreaPx / (1.0 + 0.002 * (Math.Pow(c.CentroX - cxRoi, 2) + Math.Pow(c.CentroY - cyRoi, 2))))
                    .First();

                // Se houver componentes adjacentes próximos do mesmo dedo, funde os que estão dentro de 14% da largura
                int minX = melhor.MinX, maxX = melhor.MaxX, minY = melhor.MinY, maxY = melhor.MaxY;
                foreach (var outro in comps)
                {
                    if (outro.CentroX == melhor.CentroX && outro.CentroY == melhor.CentroY) continue;
                    double distX = Math.Abs(outro.CentroX - melhor.CentroX);
                    double distY = Math.Abs(outro.CentroY - melhor.CentroY);
                    if (distX <= aw * 0.14 && distY <= ah * 0.22 && outro.AreaPx >= minArea * 0.7)
                    {
                        minX = Math.Min(minX, outro.MinX);
                        maxX = Math.Max(maxX, outro.MaxX);
                        minY = Math.Min(minY, outro.MinY);
                        maxY = Math.Max(maxY, outro.MaxY);
                    }
                }

                var rectUnico = RectAmostraParaRoi(
                    minX, minY, maxX + 1, maxY + 1,
                    aw, ah, jx0, jy0, jw, jh, rx, ry, rw, rh);
                if (!rectUnico.IsEmpty)
                {
                    resultado.Add(new CaixaAmarela
                    {
                        Area = rectUnico,
                        AnguloLocalGraus = melhor.AnguloGraus
                    });
                }
                return resultado;
            }

            // Regiões multi-dedo (LFF-S, RFF-S com 4 dedos; LT-S, RT-S com 2 polegares)
            // Filtra componentes com altura/área compatíveis com impressões digitais (ignora rótulos pequenos/ruído)
            var candidatos = comps
                .Where(c => (c.MaxY - c.MinY + 1) >= Math.Max(5, (int)(ah * 0.18f)) &&
                            (c.MaxX - c.MinX + 1) >= Math.Max(4, (int)(aw * 0.04f)))
                .OrderByDescending(c => c.AreaPx)
                .Take(esperados * 2)
                .OrderBy(c => c.CentroX)
                .ToList();

            // Funde sub-fragmentos muito próximos no eixo X (mesmo dedo partido em duas manchas)
            var agrupados = new List<ComponenteImpressao>();
            double separacaoMinX = (aw / (double)esperados) * 0.55;
            foreach (var c in candidatos)
            {
                if (agrupados.Count == 0)
                {
                    agrupados.Add(c);
                    continue;
                }

                var ultimo = agrupados[agrupados.Count - 1];
                if (Math.Abs(c.CentroX - ultimo.CentroX) < separacaoMinX)
                {
                    int fMinX = Math.Min(ultimo.MinX, c.MinX);
                    int fMaxX = Math.Max(ultimo.MaxX, c.MaxX);
                    int fMinY = Math.Min(ultimo.MinY, c.MinY);
                    int fMaxY = Math.Max(ultimo.MaxY, c.MaxY);
                    int fArea = ultimo.AreaPx + c.AreaPx;
                    agrupados[agrupados.Count - 1] = new ComponenteImpressao
                    {
                        MinX = fMinX,
                        MaxX = fMaxX,
                        MinY = fMinY,
                        MaxY = fMaxY,
                        AreaPx = fArea,
                        CentroX = (ultimo.CentroX * ultimo.AreaPx + c.CentroX * c.AreaPx) / fArea,
                        CentroY = (ultimo.CentroY * ultimo.AreaPx + c.CentroY * c.AreaPx) / fArea,
                        AnguloGraus = ultimo.AreaPx >= c.AreaPx ? ultimo.AnguloGraus : c.AnguloGraus,
                        Valido = true
                    };
                }
                else
                {
                    agrupados.Add(c);
                }
            }

            // Se houver mais grupos que o esperado, mantém os `esperados` de maior área e ordena esquerda -> direita
            if (agrupados.Count > esperados)
            {
                agrupados = agrupados
                    .OrderByDescending(g => g.AreaPx)
                    .Take(esperados)
                    .OrderBy(g => g.CentroX)
                    .ToList();
            }

            // Se algum dedo não formou componente isolado (ex.: dedos colados em LFF-S/RFF-S),
            // divide o bloco total de tinta em `esperados` colunas anatómicas preservando a altura real de cada dedo.
            if (agrupados.Count < esperados && comps.Count > 0)
            {
                int gMinX = comps.Min(c => c.MinX);
                int gMaxX = comps.Max(c => c.MaxX);
                int gMinY = comps.Min(c => c.MinY);
                int gMaxY = comps.Max(c => c.MaxY);
                float larguraFaixa = (gMaxX - gMinX + 1) / (float)esperados;

                resultado.Clear();
                for (int i = 0; i < esperados; i++)
                {
                    int fx0 = gMinX + (int)Math.Round(i * larguraFaixa);
                    int fx1 = (i == esperados - 1) ? gMaxX + 1 : gMinX + (int)Math.Round((i + 1) * larguraFaixa);
                    if (fx1 <= fx0) continue;

                    int fy0 = gMinY, fy1 = gMaxY;
                    bool achouY = false;
                    for (int y = gMinY; y <= gMaxY; y++)
                    {
                        for (int x = fx0; x < fx1; x++)
                        {
                            if (mascara[y * aw + x])
                            {
                                if (!achouY) { fy0 = y; achouY = true; }
                                fy1 = y;
                                break;
                            }
                        }
                    }
                    if (!achouY) { fy0 = gMinY; fy1 = gMaxY; }

                    var rectFaixa = RectAmostraParaRoi(
                        fx0, fy0, fx1, fy1 + 1,
                        aw, ah, jx0, jy0, jw, jh, rx, ry, rw, rh);
                    if (!rectFaixa.IsEmpty)
                    {
                        float angFaixa = EstimarAnguloLocal(
                            mascara, aw, ah, fx0, fy0, fx1, fy1 + 1, roi.AnguloGraus);
                        resultado.Add(new CaixaAmarela
                        {
                            Area = rectFaixa,
                            AnguloLocalGraus = angFaixa
                        });
                    }
                }
                return resultado;
            }

            foreach (var comp in agrupados)
            {
                // Expande ligeiramente (4%) para não cortar bordas da crista papilar
                int padX = Math.Max(1, (int)Math.Round((comp.MaxX - comp.MinX + 1) * 0.04f));
                int padY = Math.Max(1, (int)Math.Round((comp.MaxY - comp.MinY + 1) * 0.04f));
                int x0 = Math.Max(0, comp.MinX - padX);
                int y0 = Math.Max(0, comp.MinY - padY);
                int x1 = Math.Min(aw, comp.MaxX + 1 + padX);
                int y1 = Math.Min(ah, comp.MaxY + 1 + padY);

                var rectDedo = RectAmostraParaRoi(
                    x0, y0, x1, y1,
                    aw, ah, jx0, jy0, jw, jh, rx, ry, rw, rh);
                if (rectDedo.IsEmpty)
                    continue;

                resultado.Add(new CaixaAmarela
                {
                    Area = rectDedo,
                    AnguloLocalGraus = comp.AnguloGraus
                });
            }

            return resultado;
        }

        /// <summary>
        /// Estima a rotação local da impressão dentro da ROI via PCA dos pixels
        /// de conteúdo. Devolve o desvio em graus face à vertical, expresso no
        /// referencial da ROI (já descontando roi.AnguloGraus). Valores
        /// implausíveis (>52°) são rejeitados → 0.
        /// </summary>
        private static float EstimarAnguloLocal(
            bool[] mascara, int aw, int ah,
            int x0, int y0, int x1, int y1, float anguloRoiGraus)
        {
            double sx = 0, sy = 0, sxx = 0, syy = 0, sxy = 0;
            int n = 0;
            for (int y = Math.Max(0, y0); y < Math.Min(ah, y1); y++)
                for (int x = Math.Max(0, x0); x < Math.Min(aw, x1); x++)
                    if (mascara[y * aw + x]) { sx += x; sy += y; n++; }
            if (n < 10)
                return 0f;

            sx /= n; sy /= n;
            for (int y = Math.Max(0, y0); y < Math.Min(ah, y1); y++)
                for (int x = Math.Max(0, x0); x < Math.Min(aw, x1); x++)
                    if (mascara[y * aw + x])
                    {
                        double dx = x - sx, dy = y - sy;
                        sxx += dx * dx; syy += dy * dy; sxy += dx * dy;
                    }

            double theta = 0.5 * Math.Atan2(2.0 * sxy, sxx - syy) * 180.0 / Math.PI;
            double desvio = theta >= 0 ? theta - 90.0 : theta + 90.0;
            desvio -= anguloRoiGraus;
            while (desvio > 90) desvio -= 180;
            while (desvio < -90) desvio += 180;
            if (Math.Abs(desvio) > 52)
                return 0f;
            return (float)desvio;
        }

        /// <summary>Converte um retângulo em coordenadas da amostra para fração normalizada da ROI.</summary>
        private static RectangleF RectAmostraParaRoi(
            int ax0, int ay0, int ax1, int ay1,
            int aw, int ah, int jx0, int jy0, int jw, int jh,
            float rx, float ry, float rw, float rh)
        {
            float fx0 = Math.Max(0f, ax0);
            float fy0 = Math.Max(0f, ay0);
            float fx1 = Math.Min(aw, ax1);
            float fy1 = Math.Min(ah, ay1);
            if (fx1 - fx0 < 2 || fy1 - fy0 < 2)
                return RectangleF.Empty;

            float rx0 = jx0 + (fx0 / aw) * jw;
            float ry0 = jy0 + (fy0 / ah) * jh;
            float rx1 = jx0 + (fx1 / aw) * jw;
            float ry1 = jy0 + (fy1 / ah) * jh;

            float nx0 = (rx0 - rx) / rw;
            float ny0 = (ry0 - ry) / rh;
            float nx1 = (rx1 - rx) / rw;
            float ny1 = (ry1 - ry) / rh;

            nx0 = Math.Max(0f, nx0); ny0 = Math.Max(0f, ny0);
            nx1 = Math.Min(1f, nx1); ny1 = Math.Min(1f, ny1);
            if (nx1 - nx0 < 0.02f || ny1 - ny0 < 0.02f)
                return RectangleF.Empty;
            return new RectangleF(nx0, ny0, nx1 - nx0, ny1 - ny0);
        }

        private RectangleF? DetetarConteudoNaRoi(RoiRegiao roi)
        {
            if (_imagemAtual == null)
                return null;

            int imgW = _imagemAtual.Width;
            int imgH = _imagemAtual.Height;
            float rx = roi.Area.X * imgW;
            float ry = roi.Area.Y * imgH;
            float rw = roi.Area.Width * imgW;
            float rh = roi.Area.Height * imgH;
            if (rw < 20 || rh < 20)
                return null;

            float mx = rw * 0.04f;
            float my = rh * 0.04f;
            int jx0 = Math.Max(0, (int)Math.Floor(rx + mx));
            int jy0 = Math.Max(0, (int)Math.Floor(ry + my));
            int jx1 = Math.Min(imgW, (int)Math.Ceiling(rx + rw - mx));
            int jy1 = Math.Min(imgH, (int)Math.Ceiling(ry + rh - my));
            int jw = jx1 - jx0, jh = jy1 - jy0;
            if (jw < 16 || jh < 16)
                return null;

            float esc = Math.Min(1f, 200f / Math.Max(jw, jh));
            int aw = Math.Max(10, (int)(jw * esc));
            int ah = Math.Max(10, (int)(jh * esc));

            using (var amostra = new Bitmap(aw, ah, PixelFormat.Format24bppRgb))
            {
                var src = new RectangleF(jx0, jy0, jw, jh);
                using (var g = Graphics.FromImage(amostra))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(_imagemAtual, new RectangleF(0, 0, aw, ah), src, GraphicsUnit.Pixel);
                }

                var dados = amostra.LockBits(
                    new Rectangle(0, 0, aw, ah),
                    ImageLockMode.ReadOnly,
                    PixelFormat.Format24bppRgb);
                int stride = Math.Abs(dados.Stride);
                byte[] pixels = new byte[stride * ah];
                Marshal.Copy(dados.Scan0, pixels, 0, pixels.Length);
                amostra.UnlockBits(dados);

                var cinza = new bool[aw * ah];
                for (int y = 0; y < ah; y++)
                {
                    int linha = y * stride;
                    int baseIdx = y * aw;
                    for (int x = 0; x < aw; x++)
                    {
                        int i = linha + x * 3;
                        int l = (pixels[i + 2] * 299 + pixels[i + 1] * 587 + pixels[i] * 114) / 1000;
                        cinza[baseIdx + x] = l >= 55 && l <= 215;
                    }
                }

                int limiarLinha = Math.Max(2, (int)(aw * 0.05));
                int limiarCol = Math.Max(2, (int)(ah * 0.05));

                int minY = ah, maxY = -1, minX = aw, maxX = -1;
                for (int y = 0; y < ah; y++)
                {
                    int contagem = 0;
                    int baseIdx = y * aw;
                    for (int x = 0; x < aw; x++)
                        if (cinza[baseIdx + x]) contagem++;
                    if (contagem >= limiarLinha)
                    {
                        if (y < minY) minY = y;
                        maxY = y;
                    }
                }
                for (int x = 0; x < aw; x++)
                {
                    int contagem = 0;
                    for (int y = 0; y < ah; y++)
                        if (cinza[y * aw + x]) contagem++;
                    if (contagem >= limiarCol)
                    {
                        if (x < minX) minX = x;
                        maxX = x;
                    }
                }

                if (maxX < minX || maxY < minY)
                    return null;

                int bw = maxX - minX + 1;
                int bh = maxY - minY + 1;
                if (bw < aw * 0.10f || bh < ah * 0.10f)
                    return null;

                int dentro = 0;
                for (int y = minY; y <= maxY; y++)
                {
                    int baseIdx = y * aw;
                    for (int x = minX; x <= maxX; x++)
                        if (cinza[baseIdx + x]) dentro++;
                }
                if (dentro < bw * bh * 0.08)
                    return null;

                float fx0 = (float)minX / aw;
                float fy0 = (float)minY / ah;
                float fx1 = (float)(maxX + 1) / aw;
                float fy1 = (float)(maxY + 1) / ah;

                float respiro = 0.015f;
                fx0 = Math.Max(0f, fx0 + respiro);
                fy0 = Math.Max(0f, fy0 + respiro);
                fx1 = Math.Min(1f, fx1 - respiro);
                fy1 = Math.Min(1f, fy1 - respiro);
                if (fx1 - fx0 < 0.05f || fy1 - fy0 < 0.05f)
                    return null;

                return new RectangleF(fx0, fy0, fx1 - fx0, fy1 - fy0);
            }
        }

        private void DesenharRoisResultado(Graphics g)
        {
            InicializarRois();
            CalcularVista(out _, out _, out _, out float dispW, out float dispH);
            if (dispW <= 0 || dispH <= 0) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var penAzul = new Pen(Color.FromArgb(30, 144, 255), 2.2f))
            using (var penAmarelo = new Pen(Color.FromArgb(235, 210, 40), 2.2f))
            using (var fonte = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (var brushTexto = new SolidBrush(Color.FromArgb(30, 90, 160)))
            {
                foreach (var roi in _rois)
                {
                    var r = RoiParaCliente(roi);
                    float cx = r.X + r.Width / 2f;
                    float cy = r.Y + r.Height / 2f;
                    float hw = r.Width / 2f;
                    float hh = r.Height / 2f;

                    var estado = g.Save();
                    g.TranslateTransform(cx, cy);
                    g.RotateTransform(roi.AnguloGraus);

                    g.DrawRectangle(penAzul, -hw, -hh, r.Width, r.Height);

                    foreach (var c in ObterConteudosRoi(roi))
                    {
                        var area = c.Area;
                        if (area.IsEmpty) continue;
                        float bw = area.Width * r.Width;
                        float bh = area.Height * r.Height;
                        float bx = -hw + (area.X + area.Width / 2f) * r.Width;
                        float by = -hh + (area.Y + area.Height / 2f) * r.Height;

                        var st = g.Save();
                        g.TranslateTransform(bx, by);
                        g.RotateTransform(c.AnguloLocalGraus);
                        g.DrawRectangle(penAmarelo, -bw / 2f, -bh / 2f, bw, bh);
                        g.Restore(st);
                    }

                    g.DrawString(roi.Codigo, fonte, brushTexto, -hw + 2f, -hh - 15f);
                    g.Restore(estado);
                }
            }
        }

        private void DesenharRois(Graphics g)
        {
            InicializarRois();
            CalcularVista(out _, out _, out _, out float dispW, out float dispH);
            if (dispW <= 0 || dispH <= 0) return;

            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var penNormal = new Pen(Color.FromArgb(0, 195, 225), 1.6f))
            using (var penSelecionada = new Pen(Color.FromArgb(235, 210, 40), 2.2f))
            using (var penAlca = new Pen(Color.FromArgb(15, 35, 60), 1.2f))
            using (var brushAlca = new SolidBrush(Color.White))
            using (var brushRotacao = new SolidBrush(Color.FromArgb(235, 210, 40)))
            using (var fonte = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (var brushTexto = new SolidBrush(Color.FromArgb(13, 27, 42)))
            {
                foreach (var roi in _rois)
                {
                    var r = RoiParaCliente(roi);
                    float cx = r.X + r.Width / 2f;
                    float cy = r.Y + r.Height / 2f;
                    float hw = r.Width / 2f;
                    float hh = r.Height / 2f;

                    var estado = g.Save();
                    g.TranslateTransform(cx, cy);
                    g.RotateTransform(roi.AnguloGraus);

                    Pen penAtual = roi.Selecionada ? penSelecionada : penNormal;
                    g.DrawRectangle(penAtual, -hw, -hh, r.Width, r.Height);
                    g.DrawString(roi.Codigo, fonte, brushTexto, -hw + 2f, -hh - 15f);

                    if (roi.Selecionada || roi == _roiSelecionado)
                    {
                        float d = RaioPega;
                        PointF[] alcas =
                        {
                            new PointF(-hw, -hh),
                            new PointF(0f, -hh),
                            new PointF(hw, -hh),
                            new PointF(hw, 0f),
                            new PointF(hw, hh),
                            new PointF(0f, hh),
                            new PointF(-hw, hh),
                            new PointF(-hw, 0f)
                        };

                        foreach (var pt in alcas)
                        {
                            g.FillRectangle(brushAlca, pt.X - d / 2f, pt.Y - d / 2f, d, d);
                            g.DrawRectangle(penAlca, pt.X - d / 2f, pt.Y - d / 2f, d, d);
                        }

                        float yRot = -hh - DistanciaPegaRotacao;
                        g.DrawLine(penSelecionada, 0f, -hh, 0f, yRot);
                        g.FillEllipse(brushRotacao, -d, yRot - d, d * 2f, d * 2f);
                        g.DrawEllipse(penAlca, -d, yRot - d, d * 2f, d * 2f);
                    }

                    g.Restore(estado);
                }
            }
        }

        private static readonly string[] Nacionalidades =
        {
            "Afegã", "Sul-africana", "Albanesa", "Alemã", "Andorrana", "Angolana", "Anguilana",
            "Antárctica", "Antiguana e barbudana", "Saudita", "Argelina", "Argentina", "Arménia",
            "Arubana", "Australiana", "Austríaca", "Azerbaijana", "Baamense", "Bangladexiana",
            "Barbadense", "Bareinita", "Belga", "Belizenha", "Beninense", "Bermudense", "Bielorrussa",
            "Boliviana", "Bósnia ou herzegovina", "Botsuanesa", "Brasileira", "Bruneiana", "Búlgara",
            "Burquinense", "Burundiana", "Butanesa", "Cabo-verdiana", "Camaronesa", "Cambojana",
            "Canadiana", "Catariana", "Cazaque", "Chadiana", "Chilena", "Chinesa", "Cipriota",
            "Colombiana", "Comorense", "Congolesa", "Norte-coreana", "Sul-coreana", "Marfinense",
            "Costa-riquenha", "Croata", "Cubana", "Curaçauense", "Dinamarquesa", "Jibutiana",
            "Dominiquense", "Egípcia", "Salvadorenha", "Emiradense", "Equatoriana", "Eritreia",
            "Eslovaca", "Eslovena", "Espanhola", "Essuatiniana", "Estoniana", "Norte-americana",
            "Etíope", "Fijiana", "Filipina", "Finlandesa", "Francesa", "Gabonesa", "Gambiana",
            "Ganesa", "Georgiana", "Gibraltina", "Granadina", "Grega", "Gronelandesa", "Guadalupense",
            "Guamesa", "Guatemalteca", "Guernesiana", "Guineense", "Guineense (Guiné-Bissau)",
            "Equato-guineense", "Guianense", "Guianense francesa", "Haitiana", "Hondurenha",
            "Honconguesa", "Húngara", "Iemenita", "Manesa", "Indiana", "Indonésia", "Iraniana",
            "Iraquiana", "Irlandesa", "Islandesa", "Israelita", "Italiana", "Jamaicana", "Japonesa",
            "Jersiana", "Jordana", "Quiribatiana", "Kosovar", "Kuwaitiana", "Laociana", "Lesotiana",
            "Letã", "Libanesa", "Liberiana", "Líbia", "Listenstainiana", "Lituana", "Luxemburguesa",
            "Macaense", "Norte-macedónica", "Malgaxe", "Malaia", "Malauiana", "Maldiva", "Maliana",
            "Maltesa", "Marroquina", "Martinicana", "Mauriciana", "Mauritana", "Maiotense", "Mexicana",
            "Micronésia", "Birmanesa", "Moçambicana", "Moldava", "Monegasca", "Mongol", "Montenegrina",
            "Montserratense", "Namibiana", "Nauruana", "Nepalesa", "Nicaraguense", "Nigerina",
            "Nigeriana", "Niuana", "Norueguesa", "Neocaledónia", "Neozelandesa", "Omanense",
            "Neerlandesa", "Palauana", "Paquistanesa", "Panamiana", "Papuásia", "Paraguaia",
            "Peruana", "Pitcairnesa", "Polaca", "Polinésia francesa", "Porto-riquenha", "Portuguesa",
            "Queniana", "Quirguiz", "Britânica", "Centro-africana", "Checa", "Congolesa (RDC)",
            "Dominicana", "Reunionense", "Romena", "Ruandesa", "Russa", "Saariana", "Palestiniana",
            "São-martinhense", "São-pedrense", "Salomónica", "Samoana", "Samoana americana",
            "Santa-helenense", "Santa-lucense", "São-bartolomeense", "Nevisiana", "São-marinhense",
            "São-tomense", "São-vicentina", "Seichelense", "Senegalesa", "Serra-leonina", "Sérvia",
            "São-martinhense (Sint Maarten)", "Singapurense", "Síria", "Somali", "Cingalesa",
            "Sudanesa", "Sul-sudanesa", "Sueca", "Suíça", "Surinamesa", "Tailandesa", "Taiwanesa",
            "Tajique", "Tanzaniana", "Timorense", "Togolesa", "Tonganesa", "Toquelauana", "Trinitária",
            "Tunisina", "Turca", "Turquemena", "Tuvaluana", "Ucraniana", "Ugandesa", "Uruguaia",
            "Usbeque", "Vanuatuense", "Vaticana", "Venezuelana", "Vietnamita", "Wallisiana",
            "Zambiana", "Zimbabueana", "Outra"
        };

        private void PopularNacionalidades()
        {
            cmbNacionalidade.Items.Clear();
            cmbNacionalidade.Items.AddRange(Nacionalidades);
        }
    }
}
