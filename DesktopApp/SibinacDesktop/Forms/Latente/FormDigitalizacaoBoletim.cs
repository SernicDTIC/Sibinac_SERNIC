using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Latente
{
    /// <summary>
    /// Formulário de Digitalização Simples de Boletim (Frente e Verso).
    /// Permite digitalizar (TWAIN) ou importar frente e verso, melhorar a imagem
    /// em tempo real (brilho, contraste, nitidez, escala de cinza, auto-realce, rotação),
    /// preencher os dados demográficos e armazenar em sibinac.tbl_boletim_digitalizado,
    /// SEM delimitadores nem extração de impressões digitais.
    /// </summary>
    public partial class FormDigitalizacaoBoletim : Form
    {
        private const string SlotFrente = "Frente";
        private const string SlotVerso = "Verso";

        private static readonly Color CorNavy = Paleta.CastanhoPetroleo;
        private static readonly Color CorVermelho = Paleta.Vermelho;
        private static readonly Color CorDourado = Paleta.Dourado;
        private static readonly Color CorCiano = Paleta.CianoLogo;
        private static readonly Color CorFundo = Paleta.FundoAvinado;
        private static readonly Color CorBorda = Paleta.Borda;
        private static readonly Color CorObrigatorio = Color.FromArgb(255, 248, 196);
        private static readonly Color CorAdquirido = Color.FromArgb(224, 242, 254);
        private static readonly Color CorPendente = Color.FromArgb(236, 239, 244);
        private static readonly Color CorCarregando = Color.FromArgb(254, 243, 199);
        private static readonly Color CorCanvasEscuro = Color.FromArgb(30, 36, 43);

        private static readonly string[] ListaNacionalidades =
        {
            "Moçambique", "África do Sul", "Angola", "Brasil", "Cabo Verde", "China",
            "Estados Unidos", "Guiné-Bissau", "Índia", "Malavi", "Namíbia", "Portugal",
            "Quénia", "Reino Unido", "República Democrática do Congo", "São Tomé e Príncipe",
            "Tanzânia", "Timor-Leste", "Zâmbia", "Zimbabwe"
        };

        private static readonly string[] ListaInfracoes =
        {
            "Furto", "Roubo", "Homicídio", "Agressão Física", "Burla / Fraude",
            "Tráfico de Estupefacientes", "Corrupção", "Vandalismo", "Violência Doméstica",
            "Falsificação de Documentos", "Posse Ilegal de Arma", "Outro Crime"
        };

        private class EstadoSlot
        {
            public Image Original { get; set; }
            public Bitmap Processada { get; set; }
            public int Rotacao { get; set; }
            public bool FlipH { get; set; }
            public bool FlipV { get; set; }
            public int Brilho { get; set; }
            public int Contraste { get; set; }
            public int Nitidez { get; set; }
            public bool EscalaCinza { get; set; }
            public string Resolucao { get; set; } = "500 ppi";
            public string Tamanho { get; set; } = "----";

            public void Dispose()
            {
                Original?.Dispose();
                Original = null;
                Processada?.Dispose();
                Processada = null;
            }
        }

        private readonly Usuario _utilizador;
        private readonly ScannerService _scanner = new ScannerService();
        private readonly Dictionary<string, EstadoSlot> _slots = new Dictionary<string, EstadoSlot>
        {
            { SlotFrente, new EstadoSlot() },
            { SlotVerso, new EstadoSlot() }
        };

        private string _slotAtivo = SlotFrente;
        private string _fonteScannerNome;
        private string _fonteAtual = "IQS Scanner (CTRL+1)";
        private int _resolucaoPpi = 500;
        private bool _usarAdf;
        private bool _aAdquirir;
        private bool _canceladoPeloUtilizador;
        private bool _atualizandoControles;
        private string _numeroRegistoAtual = "";

        // Visualização (zoom & pan)
        private float _zoom = 1f;
        private float _panX;
        private float _panY;
        private bool _panAtivo;
        private Point _panInicio;
        private bool _ajustarAuto = true;


        public FormDigitalizacaoBoletim()
            : this(null)
        {
        }

        public FormDigitalizacaoBoletim(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            VincularEventosEVisuais();
            ConstruirMenuFonte();
            ConfigurarValoresPadrao();
            EstiloSibinac.AplicarBase(this);

            _scanner.DigitalizacaoConcluida += Scanner_DigitalizacaoConcluida;
            _scanner.EstadoAlterado += Scanner_EstadoAlterado;
            _scanner.ImagemEmProcessamento += Scanner_ImagemEmProcessamento;

            KeyPreview = true;
            KeyDown += FormDigitalizacaoBoletim_KeyDown;
            FormClosed += (s, e) =>
            {
                _scanner.Dispose();
                foreach (var st in _slots.Values) st.Dispose();
            };

            ConfirmacaoFecho.Registar(this);
            AtualizarDestaqueSlot();
            AtualizarResumoParametros();
            AtualizarContadorSlots();
        }

        public void ConfigurarArea(Rectangle area)
        {
            StartPosition = FormStartPosition.Manual;
            Bounds = area;
        }

        private void VincularEventosEVisuais()
        {
            _lblTopoSessao.Text = $"Operador: {_utilizador?.NomeExibicao ?? "—"} • {_utilizador?.Perfil ?? "—"}";

            _cmbNacionalidade.Items.Clear();
            _cmbNacionalidade.Items.AddRange(ListaNacionalidades);
            _clbInfracoes.Items.Clear();
            _clbInfracoes.Items.AddRange(ListaInfracoes);

            _pnlFaixa.Paint += (s, e) =>
            {
                int w = _pnlFaixa.Width;
                using var b1 = new SolidBrush(CorVermelho);
                using var b2 = new SolidBrush(CorDourado);
                using var b3 = new SolidBrush(CorCiano);
                e.Graphics.FillRectangle(b1, 0, 0, (int)(w * 0.65f), 4);
                e.Graphics.FillRectangle(b2, (int)(w * 0.65f), 0, (int)(w * 0.25f), 4);
                e.Graphics.FillRectangle(b3, (int)(w * 0.90f), 0, w - (int)(w * 0.90f), 4);
            };

            _pnlRodape.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawLine(pen, 0, 0, _pnlRodape.Width, 0);
            };
            _pnlRodape.Resize += (s, e) =>
            {
                int r = _pnlRodape.ClientSize.Width - 16;
                _btnGuardar.Location = new Point(r - _btnGuardar.Width, 9);
                _btnNovoBoletim.Location = new Point(_btnGuardar.Left - _btnNovoBoletim.Width - 10, 9);
                _btnCancelar.Location = new Point(_btnNovoBoletim.Left - _btnCancelar.Width - 10, 9);
            };

            _btnCancelar.Click += (s, e) => Close();
            _btnNovoBoletim.Click += (s, e) => LimparParaNovoBoletim();
            _btnGuardar.Click += BtnGuardar_Click;

            _btnFonte.Click += (s, e) => _menuFonte.Show(_btnFonte, new Point(0, _btnFonte.Height));
            _cmbBoletim.SelectedIndexChanged += (s, e) => AtualizarResumoParametros();
            _cmbImpressoes.SelectedIndexChanged += (s, e) => AtualizarResumoParametros();
            _rdo500.CheckedChanged += ParametrosScanner_Changed;
            _rdo1000.CheckedChanged += ParametrosScanner_Changed;
            _chkAdf.CheckedChanged += ParametrosScanner_Changed;

            _btnIniciarScan.Click += BtnIniciarScan_Click;
            _btnImportarFicheiro.Click += (s, e) => ImportarImagemParaSlot(_slotAtivo);
            _btnLimparSlot.Click += (s, e) => LimparSlot(_slotAtivo);

            VincularCardSlot(_cardFrente, _picThumbFrente, _lblInfoFrente, SlotFrente);
            VincularCardSlot(_cardVerso, _picThumbVerso, _lblInfoVerso, SlotVerso);

            _txtNumeroRegisto.TextChanged += (s, e) =>
            {
                _numeroRegistoAtual = _txtNumeroRegisto.Text.Trim();
                _lblTopoRegisto.Text = "Registo ID: " + (string.IsNullOrEmpty(_numeroRegistoAtual) ? "—" : _numeroRegistoAtual);
            };

            _molduraCentro.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawRectangle(pen, 0, 0, _molduraCentro.Width - 1, _molduraCentro.Height - 1);
            };
            _pnlToolbarCentro.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawLine(pen, 0, _pnlToolbarCentro.Height - 1, _pnlToolbarCentro.Width, _pnlToolbarCentro.Height - 1);
            };
            _pnlMelhoria.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawLine(pen, 0, 0, _pnlMelhoria.Width, 0);
            };

            _btnVerFrente.Click += (s, e) => SelecionarSlot(SlotFrente);
            _btnVerVerso.Click += (s, e) => SelecionarSlot(SlotVerso);
            _btnZoomMenos.Click += (s, e) => AlterarZoom(-0.15f);
            _btnZoomMais.Click += (s, e) => AlterarZoom(+0.15f);
            _btnZoomAjustar.Click += (s, e) => { _ajustarAuto = true; _panX = 0; _panY = 0; _pnlCanvas.Invalidate(); };
            _btnRodarEsq.Click += (s, e) => RodarSlot(-90);
            _btnRodarDir.Click += (s, e) => RodarSlot(+90);
            _btnFlipH.Click += (s, e) => { var st = SlotAtual(); st.FlipH = !st.FlipH; ReprocessarSlotAtivo(); };
            _btnFlipV.Click += (s, e) => { var st = SlotAtual(); st.FlipV = !st.FlipV; ReprocessarSlotAtivo(); };
            _btnEstudio.Click += BtnEstudio_Click;

            _chkCinza.CheckedChanged += AjusteImagem_Changed;
            _trkBrilho.Scroll += AjusteImagem_Changed;
            _trkContraste.Scroll += AjusteImagem_Changed;
            _trkNitidez.Scroll += AjusteImagem_Changed;
            _btnAutoRealce.Click += BtnAutoRealce_Click;
            _btnReporImagem.Click += BtnReporImagem_Click;

            SetDoubleBuffered(_pnlCanvas);
            _pnlCanvas.Paint += PnlCanvas_Paint;
            _pnlCanvas.Resize += (s, e) => _pnlCanvas.Invalidate();
            _pnlCanvas.MouseDown += PnlCanvas_MouseDown;
            _pnlCanvas.MouseMove += PnlCanvas_MouseMove;
            _pnlCanvas.MouseUp += PnlCanvas_MouseUp;
            _pnlCanvas.MouseWheel += PnlCanvas_MouseWheel;
        }

        private void VincularCardSlot(Panel card, PictureBox pic, Label lbl, string slot)
        {
            pic.Paint += (s, e) =>
            {
                if (pic.Image != null) return;
                using var pen = new Pen(Color.FromArgb(180, 192, 208), 1f) { DashStyle = DashStyle.Dash };
                e.Graphics.DrawRectangle(pen, 2, 2, pic.Width - 5, pic.Height - 5);
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                using var f = new Font("Segoe UI", 7f);
                using var br = new SolidBrush(Color.FromArgb(148, 163, 184));
                e.Graphics.DrawString("Sem\nimagem", f, br, pic.ClientRectangle, sf);
            };

            EventHandler click = (s, e) => SelecionarSlot(slot);
            card.Click += click;
            pic.Click += click;
            lbl.Click += click;
        }

        private void ConstruirMenuFonte()
        {
            _menuFonte.Items.Clear();
            var scanners = new ToolStripMenuItem("🖨️ Scanners TWAIN");
            scanners.DropDownOpening += (s, e) => PopularFontesScanner(scanners.DropDownItems);
            _menuFonte.Items.Add(scanners);
            _menuFonte.Items.Add(new ToolStripSeparator());
            _menuFonte.Items.Add("📄 Importar imagem para Frente", null, (s, e) => ImportarImagemParaSlot(SlotFrente));
            _menuFonte.Items.Add("📄 Importar imagem para Verso", null, (s, e) => ImportarImagemParaSlot(SlotVerso));
            _menuFonte.Items.Add(new ToolStripSeparator());
            _menuFonte.Items.Add("✨ Abrir Estúdio de Edição (Frente/Verso)", null, BtnEstudio_Click);
        }

        private void PopularFontesScanner(ToolStripItemCollection itens)
        {
            itens.Clear();
            try
            {
                var fontes = _scanner.ListarFontes();
                if (fontes.Count == 0)
                {
                    itens.Add(new ToolStripMenuItem("⚠️ (sem scanners TWAIN detetados)") { Enabled = false });
                    return;
                }
                foreach (var nome in fontes)
                {
                    string f = nome;
                    itens.Add("🖨️ " + f, null, (s, e) => SelecionarFonteScanner(f));
                }
                itens.Add(new ToolStripSeparator());
                itens.Add("⚡ Automático (predefinido)", null, (s, e) => SelecionarFonteScanner(null));
            }
            catch (Exception ex)
            {
                itens.Add(new ToolStripMenuItem("⚠️ Erro: " + ex.Message) { Enabled = false });
            }
        }

        private void SelecionarFonteScanner(string nomeFonte)
        {
            _fonteScannerNome = nomeFonte;
            _fonteAtual = string.IsNullOrWhiteSpace(nomeFonte) ? "Scanner TWAIN (automático)" : nomeFonte;
            _btnFonte.Text = "🖨️ " + _fonteAtual + " ▾";
            _lblFonteDesc.Text = "▾ Fonte (" + _fonteAtual + ")\r\nPronto para digitalizar.";
        }

        private void ConfigurarValoresPadrao()
        {
            _cmbBoletim.SelectedIndex = 0;
            _cmbImpressoes.SelectedIndex = 0;
            _cmbTipoRegisto.SelectedIndex = 0;
            _cmbProcurado.SelectedIndex = 0;
            _cmbNacionalidade.SelectedIndex = 0;
            _cmbSexo.SelectedIndex = 0;
            _cmbEstadoCivil.SelectedIndex = 0;

            try
            {
                _numeroRegistoAtual = DatabaseService.GerarProximoNumeroRegisto();
            }
            catch
            {
                _numeroRegistoAtual = $"DIG-{DateTime.Now:yyyyMMdd-HHmmss}";
            }
            _txtNumeroRegisto.Text = _numeroRegistoAtual;
            _lblTopoRegisto.Text = "Registo ID: " + _numeroRegistoAtual;
        }

        private void FormDigitalizacaoBoletim_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                e.Handled = true;
                BtnIniciarScan_Click(sender, e);
            }
            else if (e.Control && e.KeyCode == Keys.S)
            {
                e.Handled = true;
                BtnGuardar_Click(sender, e);
            }
        }

        private void ParametrosScanner_Changed(object sender, EventArgs e)
        {
            _resolucaoPpi = _rdo1000.Checked ? 1000 : 500;
            _usarAdf = _chkAdf.Checked;
            AtualizarResumoParametros();
        }

        private void AtualizarResumoParametros()
        {
            string adf = _usarAdf ? "ADF Ativo" : "ADF Desativado";
            _lblResumoParams.Text = $"▾ Resolução ({_resolucaoPpi} PPI, {adf})";
        }

        private EstadoSlot SlotAtual() => _slots[_slotAtivo];

        private void SelecionarSlot(string slot)
        {
            _slotAtivo = slot;
            _ajustarAuto = true;
            _panX = 0;
            _panY = 0;
            SincronizarSlidersComSlot();
            AtualizarDestaqueSlot();
            AtualizarBarraMeta();
            _pnlCanvas.Invalidate();
        }

        private void AtualizarDestaqueSlot()
        {
            bool frenteAtiva = _slotAtivo == SlotFrente;
            bool temFrente = _slots[SlotFrente].Original != null;
            bool temVerso = _slots[SlotVerso].Original != null;

            _btnVerFrente.BackColor = frenteAtiva ? CorNavy : Color.White;
            _btnVerFrente.ForeColor = frenteAtiva ? Color.White : CorNavy;
            _btnVerVerso.BackColor = !frenteAtiva ? CorNavy : Color.White;
            _btnVerVerso.ForeColor = !frenteAtiva ? Color.White : CorNavy;

            _cardFrente.BackColor = frenteAtiva ? CorNavy : (temFrente ? CorAdquirido : CorPendente);
            _lblInfoFrente.ForeColor = frenteAtiva ? Color.White : CorNavy;

            _cardVerso.BackColor = !frenteAtiva ? CorNavy : (temVerso ? CorAdquirido : CorPendente);
            _lblInfoVerso.ForeColor = !frenteAtiva ? Color.White : CorNavy;

            AtualizarTextoCard(SlotFrente);
            AtualizarTextoCard(SlotVerso);
        }

        private void AtualizarTextoCard(string slot)
        {
            var st = _slots[slot];
            string titulo = slot == SlotFrente ? "1. Frente (Formulário Principal)" : "2. Verso (Página Traseira)";
            string estado = st.Original != null ? "Adquirido ✔" : "Não adquirido";
            Label lbl = slot == SlotFrente ? _lblInfoFrente : _lblInfoVerso;
            lbl.Text = $"{titulo}\r\n{estado}\r\nResolução: {st.Resolucao}\r\nTamanho: {st.Tamanho}";
        }

        private void AtualizarContadorSlots()
        {
            int count = _slots.Values.Count(s => s.Original != null);
            _grpSlots.Text = $"Páginas Digitalizadas ({count} de 2)";
        }

        private void AtualizarBarraMeta()
        {
            var st = SlotAtual();
            string lado = _slotAtivo == SlotFrente ? "Formulário de Dados MZ — Frente" : "Formulário de Dados MZ — Verso";
            if (st.Processada != null)
            {
                _lblCanvasMeta.Text = $"{lado}  |  {st.Processada.Width} × {st.Processada.Height} px  |  {st.Resolucao}  |  Rotação: {st.Rotacao}°  |  Zoom: {(int)(_zoom * 100)}%";
            }
            else
            {
                _lblCanvasMeta.Text = $"{lado}  |  Sem imagem digitalizada";
            }
        }

        private void SincronizarSlidersComSlot()
        {
            _atualizandoControles = true;
            try
            {
                var st = SlotAtual();
                _trkBrilho.Value = Math.Max(-100, Math.Min(100, st.Brilho));
                _trkContraste.Value = Math.Max(-100, Math.Min(100, st.Contraste));
                _trkNitidez.Value = Math.Max(0, Math.Min(100, st.Nitidez));
                _chkCinza.Checked = st.EscalaCinza;
                _lblValBrilho.Text = $"Brilho: {st.Brilho}";
                _lblValContraste.Text = $"Contraste: {st.Contraste}";
                _lblValNitidez.Text = $"Nitidez: {st.Nitidez}";
            }
            finally
            {
                _atualizandoControles = false;
            }
        }

        // ---------------- AQUISIÇÃO / SCANNER ----------------
        private void BtnIniciarScan_Click(object sender, EventArgs e)
        {
            if (!_aAdquirir)
            {
                try
                {
                    _aAdquirir = true;
                    _canceladoPeloUtilizador = false;
                    _btnIniciarScan.Text = "⏹  Parar Digitalização";
                    _btnIniciarScan.BackColor = CorVermelho;
                    _prgScan.Visible = true;
                    _prgScan.Style = ProgressBarStyle.Marquee;
                    _lblStatusScan.Text = $"A digitalizar {_slotAtivo} a {_resolucaoPpi} PPI...";
                    var card = _slotAtivo == SlotFrente ? _cardFrente : _cardVerso;
                    card.BackColor = CorCarregando;
                    _scanner.IniciarAquisicao(_fonteScannerNome, Handle);
                }
                catch (Exception ex)
                {
                    PararScan();
                    AtualizarDestaqueSlot();
                    MessageBox.Show(this,
                        ScannerService.FormatarMensagemErroAmigavel(_fonteScannerNome, ex.Message),
                        "SIBINAC — Problema com o Scanner", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                _canceladoPeloUtilizador = true;
                _scanner.Cancelar();
                PararScan();
                AtualizarDestaqueSlot();
            }
        }

        private void Scanner_EstadoAlterado(string estado)
        {
            if (!IsDisposed && !Disposing)
            {
                if (InvokeRequired) BeginInvoke(new Action<string>(Scanner_EstadoAlterado), estado);
                else _lblStatusScan.Text = estado;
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
            DefinirImagemSlot(_slotAtivo, (Image)imagem.Clone(), $"{_resolucaoPpi} ppi");
            imagem.Dispose();
        }

        private void Scanner_DigitalizacaoConcluida(ResultadoDigitalizacao resultado)
        {
            if (IsDisposed || Disposing) return;
            PararScan();
            if (resultado.Imagem != null)
            {
                string res = string.IsNullOrWhiteSpace(resultado.Resolucao) ? $"{_resolucaoPpi} ppi" : resultado.Resolucao;
                DefinirImagemSlot(_slotAtivo, resultado.Imagem, res);
                _lblStatusScan.Text = $"Página «{_slotAtivo}» digitalizada com sucesso.";
            }
            else if (!string.IsNullOrWhiteSpace(resultado.Erro) && !_canceladoPeloUtilizador)
            {
                AtualizarDestaqueSlot();
                _lblStatusScan.Text = "Não foi possível concluir a digitalização.";
                string msg = resultado.Erro.IndexOf("cancelad", StringComparison.OrdinalIgnoreCase) >= 0
                    ? resultado.Erro
                    : (resultado.Erro.IndexOf("O que pode fazer", StringComparison.OrdinalIgnoreCase) >= 0 ||
                       resultado.Erro.IndexOf("Por favor, verifique", StringComparison.OrdinalIgnoreCase) >= 0
                        ? resultado.Erro
                        : ScannerService.FormatarMensagemErroAmigavel(_fonteScannerNome, resultado.Erro));
                MessageBox.Show(this,
                    msg,
                    "SIBINAC — Problema com o Scanner", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PararScan()
        {
            _aAdquirir = false;
            _btnIniciarScan.Text = "▶  Digitalizar Slot (F5)";
            _btnIniciarScan.BackColor = CorNavy;
            _prgScan.Visible = false;
        }

        private void ImportarImagemParaSlot(string slot)
        {
            using var ofd = new OpenFileDialog
            {
                Title = $"Selecionar imagem — {slot}",
                Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*"
            };
            if (ofd.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                using var temp = Image.FromFile(ofd.FileName);
                var clone = new Bitmap(temp);
                SelecionarSlot(slot);
                DefinirImagemSlot(slot, clone, $"{_resolucaoPpi} ppi");
                _fonteAtual = "Importação de ficheiro";
                _btnFonte.Text = "📄 Importação de ficheiro ▾";
                _lblStatusScan.Text = $"Imagem carregada para «{slot}».";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao abrir imagem: " + ex.Message, "SIBINAC — Digitalização",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DefinirImagemSlot(string slot, Image novaImagem, string resolucao)
        {
            var st = _slots[slot];
            st.Dispose();
            st.Original = novaImagem;
            st.Rotacao = 0;
            st.FlipH = false;
            st.FlipV = false;
            st.Brilho = 0;
            st.Contraste = 0;
            st.Nitidez = 0;
            st.EscalaCinza = false;
            st.Resolucao = resolucao;
            st.Tamanho = $"{novaImagem.Width} x {novaImagem.Height}";
            ReprocessarSlot(slot);
            if (slot == _slotAtivo)
            {
                _ajustarAuto = true;
                _panX = 0;
                _panY = 0;
                SincronizarSlidersComSlot();
            }
            AtualizarDestaqueSlot();
            AtualizarContadorSlots();
            AtualizarBarraMeta();
            _pnlCanvas.Invalidate();
        }

        private void LimparSlot(string slot)
        {
            _slots[slot].Dispose();
            _slots[slot].Resolucao = "----";
            _slots[slot].Tamanho = "----";
            AtualizarMiniatura(slot, null);
            AtualizarDestaqueSlot();
            AtualizarContadorSlots();
            AtualizarBarraMeta();
            _pnlCanvas.Invalidate();
        }

        private void BtnEstudio_Click(object sender, EventArgs e)
        {
            Image imgFrente = _slots[SlotFrente].Processada != null ? (Image)_slots[SlotFrente].Processada.Clone() : null;
            Image imgVerso = _slots[SlotVerso].Processada != null ? (Image)_slots[SlotVerso].Processada.Clone() : null;

            using var estudio = new FormImportarBoletimEstudio(imgFrente, imgVerso, false, SlotFrente);
            if (estudio.ShowDialog(this) == DialogResult.OK)
            {
                if (estudio.ImagemBoletimFinal != null)
                {
                    DefinirImagemSlot(SlotFrente, (Image)estudio.ImagemBoletimFinal.Clone(), $"{_resolucaoPpi} ppi");
                }
                if (estudio.ImagemFotoFinal != null)
                {
                    DefinirImagemSlot(SlotVerso, (Image)estudio.ImagemFotoFinal.Clone(), $"{_resolucaoPpi} ppi");
                }
            }
            imgFrente?.Dispose();
            imgVerso?.Dispose();
        }

        // ---------------- PROCESSAMENTO / MELHORIA DE IMAGEM ----------------
        private void AjusteImagem_Changed(object sender, EventArgs e)
        {
            if (_atualizandoControles) return;
            var st = SlotAtual();
            st.Brilho = _trkBrilho.Value;
            st.Contraste = _trkContraste.Value;
            st.Nitidez = _trkNitidez.Value;
            st.EscalaCinza = _chkCinza.Checked;

            _lblValBrilho.Text = $"Brilho: {st.Brilho}";
            _lblValContraste.Text = $"Contraste: {st.Contraste}";
            _lblValNitidez.Text = $"Nitidez: {st.Nitidez}";

            ReprocessarSlotAtivo();
        }

        private void BtnAutoRealce_Click(object sender, EventArgs e)
        {
            var st = SlotAtual();
            if (st.Original == null) return;
            st.Brilho = 10;
            st.Contraste = 32;
            st.Nitidez = 45;
            st.EscalaCinza = true;
            SincronizarSlidersComSlot();
            ReprocessarSlotAtivo();
        }

        private void BtnReporImagem_Click(object sender, EventArgs e)
        {
            var st = SlotAtual();
            if (st.Original == null) return;
            st.Rotacao = 0;
            st.FlipH = false;
            st.FlipV = false;
            st.Brilho = 0;
            st.Contraste = 0;
            st.Nitidez = 0;
            st.EscalaCinza = false;
            SincronizarSlidersComSlot();
            ReprocessarSlotAtivo();
        }

        private void RodarSlot(int deltaGraus)
        {
            var st = SlotAtual();
            if (st.Original == null) return;
            st.Rotacao = (st.Rotacao + deltaGraus + 360) % 360;
            _ajustarAuto = true;
            ReprocessarSlotAtivo();
        }

        private void ReprocessarSlotAtivo() => ReprocessarSlot(_slotAtivo);

        private void ReprocessarSlot(string slot)
        {
            var st = _slots[slot];
            if (st.Original == null)
            {
                st.Processada?.Dispose();
                st.Processada = null;
                AtualizarMiniatura(slot, null);
                return;
            }

            Bitmap bmp = new Bitmap(st.Original);

            // Rotação e espelhamento
            RotateFlipType rf = RotateFlipType.RotateNoneFlipNone;
            if (st.Rotacao == 90) rf = RotateFlipType.Rotate90FlipNone;
            else if (st.Rotacao == 180) rf = RotateFlipType.Rotate180FlipNone;
            else if (st.Rotacao == 270) rf = RotateFlipType.Rotate270FlipNone;
            if (rf != RotateFlipType.RotateNoneFlipNone) bmp.RotateFlip(rf);
            if (st.FlipH) bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
            if (st.FlipV) bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);

            // Brilho, contraste e escala de cinza via ColorMatrix
            if (st.Brilho != 0 || st.Contraste != 0 || st.EscalaCinza)
            {
                Bitmap ajustado = AplicarMatrizCor(bmp, st.Brilho, st.Contraste, st.EscalaCinza);
                bmp.Dispose();
                bmp = ajustado;
            }

            // Nitidez (unsharp/sharpen simples e rápido)
            if (st.Nitidez > 0)
            {
                Bitmap nitido = AplicarNitidez(bmp, st.Nitidez / 100f);
                bmp.Dispose();
                bmp = nitido;
            }

            st.Processada?.Dispose();
            st.Processada = bmp;
            st.Tamanho = $"{bmp.Width} x {bmp.Height}";
            AtualizarMiniatura(slot, bmp);
            AtualizarTextoCard(slot);
            AtualizarBarraMeta();
            _pnlCanvas.Invalidate();
        }

        private static Bitmap AplicarMatrizCor(Bitmap src, int brilho, int contraste, bool cinza)
        {
            float b = brilho / 200f;
            float c = 1f + (contraste / 100f);
            float t = 0.5f * (1f - c) + b;

            ColorMatrix cm;
            if (cinza)
            {
                float r = 0.299f * c, g = 0.587f * c, bl = 0.114f * c;
                cm = new ColorMatrix(new[]
                {
                    new[] { r, r, r, 0, 0 },
                    new[] { g, g, g, 0, 0 },
                    new[] { bl, bl, bl, 0, 0 },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { t, t, t, 0f, 1f }
                });
            }
            else
            {
                cm = new ColorMatrix(new[]
                {
                    new[] { c, 0f, 0f, 0f, 0f },
                    new[] { 0f, c, 0f, 0f, 0f },
                    new[] { 0f, 0f, c, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { t, t, t, 0f, 1f }
                });
            }

            var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(dst))
            using (var attr = new ImageAttributes())
            {
                attr.SetColorMatrix(cm);
                g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height),
                    0, 0, src.Width, src.Height, GraphicsUnit.Pixel, attr);
            }
            return dst;
        }

        private static Bitmap AplicarNitidez(Bitmap src, float intensidade)
        {
            // Limita para manter resposta fluida em imagens grandes
            float k = Math.Min(1.5f, intensidade * 0.9f);
            var dst = new Bitmap(src.Width, src.Height, PixelFormat.Format24bppRgb);
            var rect = new Rectangle(0, 0, src.Width, src.Height);
            using (var g = Graphics.FromImage(dst))
            {
                g.DrawImage(src, rect);
            }

            BitmapData dataSrc = src.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            BitmapData dataDst = dst.LockBits(rect, ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
            try
            {
                int stride = dataSrc.Stride;
                int bytes = stride * src.Height;
                byte[] bufSrc = new byte[bytes];
                byte[] bufDst = new byte[bytes];
                Marshal.Copy(dataSrc.Scan0, bufSrc, 0, bytes);
                Buffer.BlockCopy(bufSrc, 0, bufDst, 0, bytes);

                int w = src.Width;
                int h = src.Height;
                for (int y = 1; y < h - 1; y++)
                {
                    int row = y * stride;
                    int rowUp = (y - 1) * stride;
                    int rowDn = (y + 1) * stride;
                    for (int x = 1; x < w - 1; x++)
                    {
                        int idx = row + x * 3;
                        for (int ch = 0; ch < 3; ch++)
                        {
                            int center = bufSrc[idx + ch];
                            int avg = (bufSrc[rowUp + x * 3 + ch] +
                                       bufSrc[rowDn + x * 3 + ch] +
                                       bufSrc[idx - 3 + ch] +
                                       bufSrc[idx + 3 + ch]) >> 2;
                            int val = (int)(center + (center - avg) * k);
                            bufDst[idx + ch] = (byte)(val < 0 ? 0 : (val > 255 ? 255 : val));
                        }
                    }
                }
                Marshal.Copy(bufDst, 0, dataDst.Scan0, bytes);
            }
            finally
            {
                src.UnlockBits(dataSrc);
                dst.UnlockBits(dataDst);
            }
            return dst;
        }

        private void AtualizarMiniatura(string slot, Image imagem)
        {
            PictureBox pic = slot == SlotFrente ? _picThumbFrente : _picThumbVerso;
            Image old = pic.Image;
            if (imagem != null)
            {
                var thumb = new Bitmap(96, 120);
                using (var g = Graphics.FromImage(thumb))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.Clear(Color.White);
                    float esc = Math.Min(96f / imagem.Width, 120f / imagem.Height);
                    int w = Math.Max(1, (int)(imagem.Width * esc));
                    int h = Math.Max(1, (int)(imagem.Height * esc));
                    g.DrawImage(imagem, (96 - w) / 2, (120 - h) / 2, w, h);
                }
                pic.Image = thumb;
            }
            else
            {
                pic.Image = null;
            }
            old?.Dispose();
            pic.Invalidate();
        }

        // ---------------- CANVAS (ZOOM, PAN, SEM DELIMITADORES) ----------------
        private void PnlCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(CorCanvasEscuro);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            var img = SlotAtual().Processada;
            if (img == null)
            {
                string side = _slotAtivo == SlotFrente ? "FRENTE" : "VERSO";
                Rectangle box = new Rectangle(
                    Math.Max(40, (_pnlCanvas.Width - 360) / 2),
                    Math.Max(40, (_pnlCanvas.Height - 160) / 2),
                    Math.Min(360, _pnlCanvas.Width - 80),
                    160);
                using (var pen = new Pen(Color.FromArgb(90, 110, 130), 1.5f) { DashStyle = DashStyle.Dash })
                    g.DrawRectangle(pen, box);
                using (var f1 = new Font("Segoe UI Semibold", 13f, FontStyle.Bold))
                using (var f2 = new Font("Segoe UI", 9f))
                using (var b1 = new SolidBrush(Color.FromArgb(220, 230, 240)))
                using (var b2 = new SolidBrush(Color.FromArgb(148, 163, 184)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString($"Sem imagem digitalizada ({side})", f1, b1,
                        new Rectangle(box.X, box.Y + 34, box.Width, 34), sf);
                    g.DrawString("Clique em «Digitalizar Slot (F5)» ou\n«Importar Imagem» para carregar esta página.",
                        f2, b2, new Rectangle(box.X + 16, box.Y + 78, box.Width - 32, 54), sf);
                }
                _lblZoomPct.Text = "—";
                return;
            }

            if (_ajustarAuto)
            {
                float sx = (_pnlCanvas.Width - 32f) / img.Width;
                float sy = (_pnlCanvas.Height - 32f) / img.Height;
                _zoom = Math.Max(0.05f, Math.Min(2f, Math.Min(sx, sy)));
                _panX = 0;
                _panY = 0;
            }

            float drawW = img.Width * _zoom;
            float drawH = img.Height * _zoom;
            float x = (_pnlCanvas.Width - drawW) / 2f + _panX;
            float y = (_pnlCanvas.Height - drawH) / 2f + _panY;

            // Sombra suave sob o documento
            using (var sombra = new SolidBrush(Color.FromArgb(75, 0, 0, 0)))
                g.FillRectangle(sombra, x + 5, y + 6, drawW, drawH);

            g.DrawImage(img, x, y, drawW, drawH);
            _lblZoomPct.Text = $"{(int)Math.Round(_zoom * 100)}%";
            AtualizarBarraMeta();
        }

        private void AlterarZoom(float delta)
        {
            if (SlotAtual().Processada == null) return;
            _ajustarAuto = false;
            _zoom = Math.Max(0.1f, Math.Min(5f, _zoom + delta));
            _pnlCanvas.Invalidate();
        }

        private void PnlCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left && SlotAtual().Processada != null)
            {
                _panAtivo = true;
                _ajustarAuto = false;
                _panInicio = e.Location;
                _pnlCanvas.Cursor = Cursors.SizeAll;
            }
        }

        private void PnlCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_panAtivo) return;
            _panX += e.X - _panInicio.X;
            _panY += e.Y - _panInicio.Y;
            _panInicio = e.Location;
            _pnlCanvas.Invalidate();
        }

        private void PnlCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            _panAtivo = false;
            _pnlCanvas.Cursor = Cursors.Hand;
        }

        private void PnlCanvas_MouseWheel(object sender, MouseEventArgs e)
        {
            AlterarZoom(e.Delta > 0 ? +0.12f : -0.12f);
        }

        // ---------------- GUARDAR NA BASE DE DADOS ----------------
        private async void BtnGuardar_Click(object sender, EventArgs e)
        {
            string nr = _txtNumeroRegisto.Text.Trim();
            string nome = _txtNomeCompleto.Text.Trim();
            bool temFrente = _slots[SlotFrente].Processada != null;
            bool temVerso = _slots[SlotVerso].Processada != null;

            if (string.IsNullOrWhiteSpace(nr))
            {
                MessageBox.Show(this, "Informe o Número de Registo antes de guardar.", "SIBINAC — Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNumeroRegisto.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show(this, "Informe o Nome Completo antes de guardar.", "SIBINAC — Validação",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _txtNomeCompleto.Focus();
                return;
            }
            if (!temFrente && !temVerso)
            {
                MessageBox.Show(this, "Digitalize ou importe pelo menos uma página (Frente ou Verso) antes de guardar.",
                    "SIBINAC — Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var infracoes = new List<string>();
            foreach (var item in _clbInfracoes.CheckedItems)
                infracoes.Add(item.ToString());

            var registo = new BoletimDigitalizado
            {
                NumeroRegisto = nr,
                TipoRegisto = _cmbTipoRegisto.SelectedItem?.ToString(),
                Procurado = _cmbProcurado.SelectedItem?.ToString(),
                NumeroProcesso = _txtNumeroProcesso.Text.Trim(),
                NumeroAuto = _txtNumeroAuto.Text.Trim(),
                TipoBoletim = _cmbBoletim.SelectedItem?.ToString(),
                TipoImpressoes = _cmbImpressoes.SelectedItem?.ToString(),
                ResolucaoPpi = _resolucaoPpi,
                UsarAdf = _usarAdf,
                Fonte = _fonteAtual,
                NomeCompleto = nome,
                Alcunha = _txtAlcunha.Text.Trim(),
                NomePai = _txtNomePai.Text.Trim(),
                NomeMae = _txtNomeMae.Text.Trim(),
                DataNascimento = _txtDataNascimento.Text.Trim(),
                NumeroBI = _txtNumeroBi.Text.Trim(),
                Naturalidade = _txtNaturalidade.Text.Trim(),
                Nacionalidade = _cmbNacionalidade.SelectedItem?.ToString(),
                Provincia = _txtProvincia.Text.Trim(),
                Distrito = _txtDistrito.Text.Trim(),
                PostoAdministrativo = _txtPostoAdm.Text.Trim(),
                Localidade = _txtLocalidade.Text.Trim(),
                Residencia = _txtResidencia.Text.Trim(),
                EstadoCivil = _cmbEstadoCivil.SelectedItem?.ToString(),
                Sexo = _cmbSexo.SelectedItem?.ToString(),
                Infracoes = string.Join("; ", infracoes),
                ImagemFrente = BoletimDigitalizado.ImagemParaBytesPng(_slots[SlotFrente].Processada),
                ImagemVerso = BoletimDigitalizado.ImagemParaBytesPng(_slots[SlotVerso].Processada),
                FrenteDimensoes = temFrente ? _slots[SlotFrente].Tamanho : null,
                VersoDimensoes = temVerso ? _slots[SlotVerso].Tamanho : null,
                TemFrente = temFrente,
                TemVerso = temVerso,
                Status = "Digitalizado",
                OperadorNome = _utilizador?.NomeExibicao ?? "Operador",
                OperadorPerfil = _utilizador?.Perfil ?? "—"
            };

            try
            {
                long id = await SibinacDesktop.Forms.Main.FormProgressBar.ExecutarAsync(
                    this,
                    "A guardar boletim digitalizado...",
                    "A preparar imagens e dados demográficos...",
                    async dlg =>
                    {
                        dlg.AtualizarProgresso(25, "A validar informações do boletim...");
                        await System.Threading.Tasks.Task.Delay(120);

                        dlg.AtualizarProgresso(60, "A gravar na base de dados...");
                        long novoId = await System.Threading.Tasks.Task.Run(() => DatabaseService.SalvarBoletimDigitalizado(registo));

                        dlg.AtualizarProgresso(100, "Boletim guardado com sucesso!");
                        await System.Threading.Tasks.Task.Delay(180);
                        return novoId;
                    },
                    indeterminado: false);

                var resp = MessageBox.Show(this,
                    $"Boletim digitalizado guardado com sucesso!\r\n\r\n" +
                    $"• ID Interno: {id}\r\n" +
                    $"• Nº de Registo: {registo.NumeroRegisto}\r\n" +
                    $"• Nome: {registo.NomeCompleto}\r\n" +
                    $"• Páginas: {registo.ResumoPaginas}\r\n\r\n" +
                    "Este boletim já está disponível na opção «Carregar Boletins Digitalizados» da Captura de Boletim.\r\n\r\n" +
                    "Deseja digitalizar um novo boletim?",
                    "SIBINAC — Digitalização Guardada",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (resp == DialogResult.Yes)
                {
                    LimparParaNovoBoletim();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this,
                    "Não foi possível guardar o boletim digitalizado na base de dados.\r\n\r\n" +
                    "Verifique a ligação com o servidor e tente novamente.\r\n\r\nDetalhe: " + ex.Message,
                    "SIBINAC — Erro ao Guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimparParaNovoBoletim()
        {
            LimparSlot(SlotFrente);
            LimparSlot(SlotVerso);
            _slotAtivo = SlotFrente;
            _txtNumeroProcesso.Clear();
            _txtNumeroAuto.Clear();
            _txtNomeCompleto.Clear();
            _txtAlcunha.Clear();
            _txtNomePai.Clear();
            _txtNomeMae.Clear();
            _txtDataNascimento.Clear();
            _txtNumeroBi.Clear();
            _txtNaturalidade.Clear();
            _txtProvincia.Clear();
            _txtDistrito.Clear();
            _txtPostoAdm.Clear();
            _txtLocalidade.Clear();
            _txtResidencia.Clear();
            for (int i = 0; i < _clbInfracoes.Items.Count; i++)
                _clbInfracoes.SetItemChecked(i, false);
            ConfigurarValoresPadrao();
            SincronizarSlidersComSlot();
            AtualizarDestaqueSlot();
            AtualizarContadorSlots();
            AtualizarBarraMeta();
            _lblStatusScan.Text = "Pronto para digitalizar novo boletim.";
            _pnlCanvas.Invalidate();
        }

        private static void SetDoubleBuffered(Control c)
        {
            typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
                ?.SetValue(c, true, null);
        }
    }
}
