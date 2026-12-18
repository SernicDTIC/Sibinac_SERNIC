using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;
using SibinacPaleta = SibinacDesktop.Controls.Paleta;

namespace SIBINAC.Pericia
{
    [System.ComponentModel.DesignerCategory("Form")]
    public partial class ComparacaoBiometricaForm : Form
    {
        private enum ModoVisualizacao
        {
            UmaImpressao,
            UmCandidato,
            TresCandidatos,
            Mao
        }

        private readonly CasoPericial _caso;
        private readonly string _peritoAtual;
        private CandidatoComparacao _candidatoSelecionado;
        private List<CandidatoComparacao> _candidatosTrabalho;
        private List<ImpressaoDedo> _impressoesComparacao;

        // Estado das ferramentas visuais
        private ModoVisualizacao _modoAtual = ModoVisualizacao.UmCandidato;
        private ModoVisualizacao _modoAnterior = ModoVisualizacao.UmCandidato;
        private bool _mostrarGrade;
        private bool _mostrarMinucias = true;
        private bool _mostrarDelimitadores = true;
        private bool _mostrarMira;
        private bool _espelharHorizontal;
        private bool _sincronizarVistas = true;
        private int _modoContraste; // 0 = normal, 1 = alto contraste, 2 = invertido
        private int _anguloRotacao; // 0, 90, 180, 270
        private float _zoom = 1.0f;
        private PointF _panSonda = PointF.Empty;
        private PointF _panCand = PointF.Empty;

        // Arraste do rato
        private bool _arrastando;
        private Point _pontoArrasteInicial;
        private bool _arrastandoSonda;

        // Hit-test para clique no modo Três Candidatos
        private readonly List<Tuple<RectangleF, CandidatoComparacao>> _rectsTresCandSup = new List<Tuple<RectangleF, CandidatoComparacao>>();
        private readonly List<Tuple<RectangleF, CandidatoComparacao>> _rectsTresCandInf = new List<Tuple<RectangleF, CandidatoComparacao>>();

        // Cache de imagens decodificadas e fontes da grelha
        private readonly Dictionary<int, Bitmap> _cacheImagens = new Dictionary<int, Bitmap>();
        private readonly Font _fonteEstadoNormal = new Font("Segoe UI", 8F, FontStyle.Regular);
        private readonly Font _fonteEstadoNegrito = new Font("Segoe UI", 8F, FontStyle.Bold);
        private readonly ToolTip _toolTip = new ToolTip();
        private bool _carregandoLista;

        private static readonly string[] NomesDedos =
        {
            "1. Polegar Direito",
            "2. Indicador Direito",
            "3. Médio Direito",
            "4. Anelar Direito",
            "5. Mínimo Direito",
            "6. Polegar Esquerdo",
            "7. Indicador Esquerdo",
            "8. Médio Esquerdo",
            "9. Anelar Esquerdo",
            "10. Mínimo Esquerdo"
        };

        public ComparacaoBiometricaForm()
        {
            _caso = new CasoPericial
            {
                Id = "000000000010",
                DetalhesTransacao = new DetalhesTransacaoMBIS(),
                Candidatos = new List<CandidatoComparacao>(),
                Impressoes = new List<ImpressaoDedo>()
            };
            _peritoAtual = "Designer";
            _candidatosTrabalho = new List<CandidatoComparacao>();
            _impressoesComparacao = new List<ImpressaoDedo>();
            InitializeComponent();
        }

        public ComparacaoBiometricaForm(CasoPericial caso, string peritoAtual)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            _peritoAtual = string.IsNullOrWhiteSpace(peritoAtual) ? "perito" : peritoAtual;
            _candidatosTrabalho = (_caso.Candidatos ?? new List<CandidatoComparacao>())
                .Select(c => new CandidatoComparacao
                {
                    Posicao = c.Posicao,
                    IdCandidato = c.IdCandidato,
                    EstadoDecisao = string.IsNullOrWhiteSpace(c.EstadoDecisao) ? "Sem decisão" : c.EstadoDecisao,
                    Score = c.Score,
                    Visualizado = c.Visualizado,
                    Decisao = c.Decisao,
                    Observacao = c.Observacao
                }).ToList();
            _impressoesComparacao = (_caso.Impressoes ?? new List<ImpressaoDedo>())
                .Where(i => i != null).ToList();

            InitializeComponent();
            ConfigurarTooltips();
            ConfigurarEventosRato(picSondaSup, true);
            ConfigurarEventosRato(picSondaInf, true);
            ConfigurarEventosRato(picCandSup, false);
            ConfigurarEventosRato(picCandInf, false);
        }

        private void ConfigurarTooltips()
        {
            _toolTip.SetToolTip(btnDetalhesCaso, "Detalhes da transação / ficha do caso");
            _toolTip.SetToolTip(btnAlternarVista, "Alternar entre vista panorâmica (Mão) e modo anterior");
            _toolTip.SetToolTip(btnAlternarPar, "Alternar para o próximo par de dedos");
            _toolTip.SetToolTip(btnGrafico, "Gráfico de pontuações dos candidatos");
            _toolTip.SetToolTip(btnToolGrade, "Mostrar/ocultar grade de alinhamento");
            _toolTip.SetToolTip(btnToolInfo, "Detalhes da transação MBIS/SIBINAC");
            _toolTip.SetToolTip(btnToolZoomMais, "Aproximar (+25%)");
            _toolTip.SetToolTip(btnToolZoomMenos, "Afastar (-25%)");
            _toolTip.SetToolTip(btnToolMinucias, "Mostrar/ocultar minúcias");
            _toolTip.SetToolTip(btnToolContraste, "Alternar contraste (Normal / Alto / Invertido)");
            _toolTip.SetToolTip(btnToolRodar, "Rodar vista 90°");
            _toolTip.SetToolTip(btnToolDelimitadores, "Mostrar/ocultar delimitadores");
            _toolTip.SetToolTip(btnToolAjustar, "Ajustar / repor zoom, posição e rotação");
            _toolTip.SetToolTip(btnToolEspelhar, "Espelhar candidato horizontalmente");
            _toolTip.SetToolTip(btnToolSincronizar, "Sincronizar zoom e deslocamento entre Sonda e Candidato");
            _toolTip.SetToolTip(btnToolMira, "Mostrar/ocultar mira central");
            _toolTip.SetToolTip(btnZoomFit, "Repor zoom (100%)");
            _toolTip.SetToolTip(chkProximo, "Avançar automaticamente para o próximo candidato após decidir");
            _toolTip.SetToolTip(btnPausa, "Guardar decisões parciais na base de dados e pausar revisão");
        }

        private void ConfigurarEventosRato(PictureBox pic, bool isSonda)
        {
            pic.MouseEnter += (s, e) =>
            {
                if (!pic.Focused && ActiveForm == this) pic.Focus();
            };
            pic.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left) return;
                pic.Focus();

                if (!isSonda && _modoAtual == ModoVisualizacao.TresCandidatos)
                {
                    var listaRects = pic == picCandSup ? _rectsTresCandSup : _rectsTresCandInf;
                    var hit = listaRects.FirstOrDefault(r => r.Item1.Contains(e.Location));
                    if (hit != null)
                    {
                        SelecionarCandidatoNaGrelha(hit.Item2);
                        return;
                    }
                }

                _arrastando = true;
                _arrastandoSonda = isSonda;
                _pontoArrasteInicial = e.Location;
                pic.Capture = true;
            };
            pic.MouseMove += (s, e) =>
            {
                if (!_arrastando) return;
                float dx = e.X - _pontoArrasteInicial.X;
                float dy = e.Y - _pontoArrasteInicial.Y;
                _pontoArrasteInicial = e.Location;

                if (_sincronizarVistas)
                {
                    _panSonda = new PointF(_panSonda.X + dx, _panSonda.Y + dy);
                    _panCand = new PointF(_panCand.X + dx, _panCand.Y + dy);
                }
                else if (_arrastandoSonda)
                {
                    _panSonda = new PointF(_panSonda.X + dx, _panSonda.Y + dy);
                }
                else
                {
                    _panCand = new PointF(_panCand.X + dx, _panCand.Y + dy);
                }
                RedesenharPaineis();
            };
            pic.MouseUp += (s, e) =>
            {
                _arrastando = false;
                pic.Capture = false;
            };
            pic.MouseWheel += (s, e) =>
            {
                int novo = trkZoom.Value + (e.Delta > 0 ? 25 : -25);
                novo = Math.Max(trkZoom.Minimum, Math.Min(trkZoom.Maximum, novo));
                DefinirZoom(novo);
            };
        }

        private void SelecionarCandidatoNaGrelha(CandidatoComparacao cand)
        {
            if (cand == null) return;
            foreach (DataGridViewRow row in dgvCandidatos.Rows)
            {
                if (ReferenceEquals(row.Tag, cand))
                {
                    dgvCandidatos.ClearSelection();
                    row.Selected = true;
                    dgvCandidatos.CurrentCell = row.Cells[0];
                    SelecionarCandidato(cand);
                    return;
                }
            }
        }

        private void ComparacaoBiometricaForm_Load(object sender, EventArgs e)
        {
            string host = !string.IsNullOrWhiteSpace(_caso.DetalhesTransacao?.BiosHost)
                ? _caso.DetalhesTransacao.BiosHost
                : "sernic-est01";
            txtIdSonda.Text = string.IsNullOrWhiteSpace(_caso.Id) ? "000000000010" : _caso.Id;
            lblStatusSondaId.Text = $"Sonda: {txtIdSonda.Text}";
            lblStatusSondaQtd.Text = _impressoesComparacao.Count.ToString();
            lblPeritoWork.Text = $"👤 {_peritoAtual} | {host}";
            Text = $"SIBINAC — Comparação Biométrica ({txtIdSonda.Text})";

            EstilizarGradeCandidatos();
            if (cmbDedoComparado.Items.Count > 0 && cmbDedoComparado.SelectedIndex < 0)
            {
                cmbDedoComparado.SelectedIndex = 0;
            }

            CarregarDecisoesGuardadasDoBanco();
            CarregarListaCandidatos();
            AtualizarVisualModo();
            AtualizarBotaoFerramenta(btnToolMinucias, _mostrarMinucias);
            AtualizarBotaoFerramenta(btnToolDelimitadores, _mostrarDelimitadores);
            AtualizarBotaoFerramenta(btnToolSincronizar, _sincronizarVistas);
            AtualizarEtiquetasPar();
            RedesenharPaineis();
        }

        private void CarregarDecisoesGuardadasDoBanco()
        {
            if (string.IsNullOrWhiteSpace(_caso?.Id)) return;
            try
            {
                var persistidos = DatabaseService.CarregarDecisoesComparacao(_caso.Id);
                if (persistidos == null || persistidos.Count == 0) return;

                if (_candidatosTrabalho.Count == 0)
                {
                    _candidatosTrabalho = persistidos;
                    if (_caso.Candidatos == null) _caso.Candidatos = new List<CandidatoComparacao>();
                    _caso.Candidatos.AddRange(persistidos.Select(c => new CandidatoComparacao
                    {
                        Posicao = c.Posicao,
                        IdCandidato = c.IdCandidato,
                        EstadoDecisao = c.EstadoDecisao,
                        Decisao = c.Decisao,
                        Score = c.Score,
                        Visualizado = c.Visualizado,
                        Observacao = c.Observacao
                    }));
                    return;
                }

                foreach (var p in persistidos)
                {
                    var local = _candidatosTrabalho.FirstOrDefault(c =>
                        c.Posicao == p.Posicao && string.Equals(c.IdCandidato, p.IdCandidato, StringComparison.Ordinal));
                    if (local == null) continue;
                    local.Decisao = p.Decisao;
                    local.EstadoDecisao = p.EstadoDecisao;
                    local.Visualizado = p.Visualizado;
                    local.Observacao = p.Observacao;
                }
            }
            catch
            {
                // Mantém dados em memória caso a base de dados não esteja disponível.
            }
        }

        private void EstilizarGradeCandidatos()
        {
            dgvCandidatos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(62, 42, 32);
            dgvCandidatos.ColumnHeadersDefaultCellStyle.ForeColor = SibinacPaleta.Dourado;
            dgvCandidatos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            dgvCandidatos.ColumnHeadersHeight = 24;
            dgvCandidatos.RowTemplate.Height = 24;
            dgvCandidatos.GridColor = SibinacPaleta.Borda;
            dgvCandidatos.DefaultCellStyle.ForeColor = SibinacPaleta.Texto;
            dgvCandidatos.DefaultCellStyle.SelectionBackColor = SibinacPaleta.VermelhoEscuro;
            dgvCandidatos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCandidatos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 245, 236);
        }

        private void CarregarListaCandidatos()
        {
            _carregandoLista = true;
            dgvCandidatos.Rows.Clear();

            string dedoAbrev = ObterCodigoCurtoPar().Item1;
            foreach (var c in _candidatosTrabalho)
            {
                int idx = dgvCandidatos.Rows.Add(
                    c.Posicao,
                    c.IdCandidato,
                    c.EstadoDecisao,
                    c.Score,
                    c.Visualizado ? "✓" : "—",
                    dedoAbrev);
                dgvCandidatos.Rows[idx].Tag = c;
                AplicarCorEstadoLinha(dgvCandidatos.Rows[idx], c);
            }
            _carregandoLista = false;

            if (_candidatosTrabalho.Count > 0)
            {
                dgvCandidatos.ClearSelection();
                dgvCandidatos.Rows[0].Selected = true;
                dgvCandidatos.CurrentCell = dgvCandidatos.Rows[0].Cells[0];
                SelecionarCandidato(_candidatosTrabalho[0]);
            }
            else
            {
                _candidatoSelecionado = null;
                lblInfoCandidato.Text = "Sem candidatos carregados neste caso";
                lblStatusCandId.Text = "Sem candidato";
                lblStatusCandScore.Text = "Score: —";
                AtualizarBotoesDecisao();
            }
        }

        private void AplicarCorEstadoLinha(DataGridViewRow row, CandidatoComparacao cand)
        {
            if (cand.Decisao == TipoDecisaoComparacao.Ident)
            {
                row.Cells[2].Style.ForeColor = Color.FromArgb(5, 150, 105);
                row.Cells[2].Style.Font = _fonteEstadoNegrito;
            }
            else if (cand.Decisao == TipoDecisaoComparacao.Nonident)
            {
                row.Cells[2].Style.ForeColor = Color.FromArgb(196, 52, 14);
                row.Cells[2].Style.Font = _fonteEstadoNegrito;
            }
            else
            {
                row.Cells[2].Style.ForeColor = Color.FromArgb(100, 72, 54);
                row.Cells[2].Style.Font = _fonteEstadoNormal;
            }
        }

        private void SelecionarCandidato(CandidatoComparacao cand)
        {
            if (cand == null) return;
            _candidatoSelecionado = cand;
            cand.Visualizado = true;

            if (dgvCandidatos.CurrentRow != null && ReferenceEquals(dgvCandidatos.CurrentRow.Tag, cand))
            {
                dgvCandidatos.CurrentRow.Cells[4].Value = "✓";
            }

            lblInfoCandidato.Text = $"{cand.IdCandidato}  •  Score: {cand.Score:N0}  •  {cand.EstadoDecisao}";
            lblStatusCandId.Text = $"{cand.Posicao}) {cand.IdCandidato} ▲";
            lblStatusCandScore.Text = $"Score: {cand.Score:N0}";
            AtualizarBotoesDecisao();
            RedesenharPaineis();
        }

        private void dgvCandidatos_SelectionChanged(object sender, EventArgs e)
        {
            if (_carregandoLista) return;
            if (dgvCandidatos.CurrentRow?.Tag is CandidatoComparacao cand)
            {
                SelecionarCandidato(cand);
            }
        }

        private void AtualizarBotoesDecisao()
        {
            var dec = _candidatoSelecionado?.Decisao ?? TipoDecisaoComparacao.NoDecision;

            // Identificado
            btnIdent.BackColor = dec == TipoDecisaoComparacao.Ident
                ? Color.FromArgb(5, 150, 105)
                : Color.FromArgb(241, 245, 249);
            btnIdent.ForeColor = dec == TipoDecisaoComparacao.Ident
                ? Color.White
                : Color.FromArgb(5, 150, 105);

            // Não identificado
            btnNonident.BackColor = dec == TipoDecisaoComparacao.Nonident
                ? Color.FromArgb(196, 52, 14)
                : Color.FromArgb(241, 245, 249);
            btnNonident.ForeColor = dec == TipoDecisaoComparacao.Nonident
                ? Color.White
                : Color.FromArgb(196, 52, 14);

            // Sem decisão
            btnNoDecision.BackColor = dec == TipoDecisaoComparacao.NoDecision
                ? Color.FromArgb(233, 172, 0)
                : Color.FromArgb(241, 245, 249);
            btnNoDecision.ForeColor = dec == TipoDecisaoComparacao.NoDecision
                ? Color.FromArgb(40, 25, 18)
                : Color.FromArgb(100, 72, 54);
        }

        private Tuple<int, int> ObterIndicesPar()
        {
            int idx = Math.Max(0, Math.Min(4, cmbDedoComparado.SelectedIndex));
            return Tuple.Create(idx + 1, idx + 6); // 1&6, 2&7, 3&8, 4&9, 5&10
        }

        private Tuple<string, string> ObterCodigoCurtoPar()
        {
            var par = ObterIndicesPar();
            return Tuple.Create($"f{par.Item1}", $"f{par.Item2}");
        }

        private ImpressaoDedo ObterImpressao(int numeroDedo)
        {
            return _impressoesComparacao.FirstOrDefault(i => i.NumeroDedo == numeroDedo || i.CodigoDedo == numeroDedo);
        }

        private void AtualizarEtiquetasPar()
        {
            var par = ObterIndicesPar();
            int sup = par.Item1;
            int inf = par.Item2;
            var impSup = ObterImpressao(sup);
            var impInf = ObterImpressao(inf);

            string pSup = !string.IsNullOrWhiteSpace(impSup?.Padrao) ? impSup.Padrao : "W";
            string pInf = !string.IsNullOrWhiteSpace(impInf?.Padrao) ? impInf.Padrao : "W";

            lblCodSondaSup.Text = $"f{sup}";
            lblPadraoSondaSup.Text = pSup;
            lblNomeSondaSup.Text = NomesDedos[sup - 1];

            lblCodSondaInf.Text = $"f{inf}";
            lblPadraoSondaInf.Text = pInf;
            lblNomeSondaInf.Text = NomesDedos[inf - 1];

            lblCodCandSup.Text = $"f{sup}";
            lblPadraoCandSup.Text = pSup;
            lblNomeCandSup.Text = NomesDedos[sup - 1];

            lblCodCandInf.Text = $"f{inf}";
            lblPadraoCandInf.Text = pInf;
            lblNomeCandInf.Text = NomesDedos[inf - 1];

            foreach (DataGridViewRow row in dgvCandidatos.Rows)
            {
                row.Cells[5].Value = $"f{sup}";
            }
        }

        private void cmbDedoComparado_SelectedIndexChanged(object sender, EventArgs e)
        {
            AtualizarEtiquetasPar();
            RedesenharPaineis();
        }

        private void btnAlternarPar_Click(object sender, EventArgs e)
        {
            if (cmbDedoComparado.Items.Count == 0) return;
            cmbDedoComparado.SelectedIndex = (cmbDedoComparado.SelectedIndex + 1) % cmbDedoComparado.Items.Count;
        }

        private void AtualizarVisualModo()
        {
            bool uma = _modoAtual == ModoVisualizacao.UmaImpressao;
            bool umCand = _modoAtual == ModoVisualizacao.UmCandidato;
            bool tres = _modoAtual == ModoVisualizacao.TresCandidatos;
            bool mao = _modoAtual == ModoVisualizacao.Mao;

            AtivarBotaoModo(btnModoUmaImpressao, uma);
            AtivarBotaoModo(btnModoUmCandidato, umCand);
            AtivarBotaoModo(btnModoTresCandidatos, tres);
            AtivarBotaoModo(btnModoMao, mao);

            if (uma)
            {
                pnlSondaInf.Visible = false;
                pnlCandInf.Visible = false;
                tblSonda.RowStyles[0].Height = 100F;
                tblSonda.RowStyles[1].Height = 0F;
                tblCand.RowStyles[0].Height = 100F;
                tblCand.RowStyles[1].Height = 0F;
            }
            else
            {
                pnlSondaInf.Visible = true;
                pnlCandInf.Visible = true;
                tblSonda.RowStyles[0].Height = 50F;
                tblSonda.RowStyles[1].Height = 50F;
                tblCand.RowStyles[0].Height = 50F;
                tblCand.RowStyles[1].Height = 50F;
            }

            RedesenharPaineis();
        }

        private void AtivarBotaoModo(Button btn, bool ativo)
        {
            if (ativo)
            {
                btn.BackColor = SibinacPaleta.Vermelho;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(40, 25, 18);
                btn.FlatAppearance.BorderColor = Color.FromArgb(152, 126, 106);
                btn.FlatAppearance.BorderSize = 1;
            }
        }

        private void AtualizarBotaoFerramenta(Button btn, bool ativo)
        {
            if (ativo)
            {
                btn.BackColor = SibinacPaleta.Vermelho;
                btn.FlatAppearance.BorderColor = SibinacPaleta.Dourado;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.FromArgb(62, 42, 32);
                btn.FlatAppearance.BorderColor = Color.FromArgb(118, 90, 70);
                btn.ForeColor = Color.FromArgb(255, 248, 235);
            }
        }

        private void RedesenharPaineis()
        {
            picSondaSup.Invalidate();
            picSondaInf.Invalidate();
            picCandSup.Invalidate();
            picCandInf.Invalidate();
        }

        private void DefinirZoom(int valor)
        {
            valor = Math.Max(trkZoom.Minimum, Math.Min(trkZoom.Maximum, valor));
            trkZoom.Value = valor;
            _zoom = valor / 100f;
            lblZoomValor.Text = $"{valor}%";
            RedesenharPaineis();
        }

        // Modos de visualização
        private void AlterarModo(ModoVisualizacao novoModo)
        {
            if (novoModo == _modoAtual) return;
            if (_modoAtual != ModoVisualizacao.Mao)
                _modoAnterior = _modoAtual;
            _modoAtual = novoModo;
            AtualizarVisualModo();
        }

        private void btnAlternarVista_Click(object sender, EventArgs e)
        {
            if (_modoAtual == ModoVisualizacao.Mao)
            {
                _modoAtual = _modoAnterior == ModoVisualizacao.Mao ? ModoVisualizacao.UmCandidato : _modoAnterior;
                AtualizarVisualModo();
            }
            else
            {
                AlterarModo(ModoVisualizacao.Mao);
            }
        }

        private void btnModoUmaImpressao_Click(object sender, EventArgs e) => AlterarModo(ModoVisualizacao.UmaImpressao);
        private void btnModoUmCandidato_Click(object sender, EventArgs e) => AlterarModo(ModoVisualizacao.UmCandidato);
        private void btnModoTresCandidatos_Click(object sender, EventArgs e) => AlterarModo(ModoVisualizacao.TresCandidatos);
        private void btnModoMao_Click(object sender, EventArgs e) => AlterarModo(ModoVisualizacao.Mao);

        // Barra lateral
        private void btnToolGrade_Click(object sender, EventArgs e)
        {
            _mostrarGrade = !_mostrarGrade;
            AtualizarBotaoFerramenta(btnToolGrade, _mostrarGrade);
            RedesenharPaineis();
        }

        private void btnToolInfo_Click(object sender, EventArgs e)
        {
            using (var dlg = new DetalhesTransacaoForm(_caso))
            {
                PeritoDashboardForm.AjustarDialogoDentroDoPai(dlg, this, 48, 42);
                dlg.ShowDialog(this);
            }
        }

        private void btnToolZoomMais_Click(object sender, EventArgs e) => DefinirZoom(trkZoom.Value + 25);
        private void btnToolZoomMenos_Click(object sender, EventArgs e) => DefinirZoom(trkZoom.Value - 25);

        private void btnToolMinucias_Click(object sender, EventArgs e)
        {
            _mostrarMinucias = !_mostrarMinucias;
            AtualizarBotaoFerramenta(btnToolMinucias, _mostrarMinucias);
            RedesenharPaineis();
        }

        private void btnToolContraste_Click(object sender, EventArgs e)
        {
            _modoContraste = (_modoContraste + 1) % 3;
            AtualizarBotaoFerramenta(btnToolContraste, _modoContraste != 0);
            RedesenharPaineis();
        }

        private void btnToolRodar_Click(object sender, EventArgs e)
        {
            _anguloRotacao = (_anguloRotacao + 90) % 360;
            AtualizarBotaoFerramenta(btnToolRodar, _anguloRotacao != 0);
            RedesenharPaineis();
        }

        private void btnToolDelimitadores_Click(object sender, EventArgs e)
        {
            _mostrarDelimitadores = !_mostrarDelimitadores;
            AtualizarBotaoFerramenta(btnToolDelimitadores, _mostrarDelimitadores);
            RedesenharPaineis();
        }

        private void btnToolAjustar_Click(object sender, EventArgs e)
        {
            _panSonda = PointF.Empty;
            _panCand = PointF.Empty;
            _anguloRotacao = 0;
            _espelharHorizontal = false;
            _modoContraste = 0;
            AtualizarBotaoFerramenta(btnToolRodar, false);
            AtualizarBotaoFerramenta(btnToolEspelhar, false);
            AtualizarBotaoFerramenta(btnToolContraste, false);
            DefinirZoom(100);
        }

        private void btnToolEspelhar_Click(object sender, EventArgs e)
        {
            _espelharHorizontal = !_espelharHorizontal;
            AtualizarBotaoFerramenta(btnToolEspelhar, _espelharHorizontal);
            RedesenharPaineis();
        }

        private void btnToolSincronizar_Click(object sender, EventArgs e)
        {
            _sincronizarVistas = !_sincronizarVistas;
            AtualizarBotaoFerramenta(btnToolSincronizar, _sincronizarVistas);
        }

        private void btnToolMira_Click(object sender, EventArgs e)
        {
            _mostrarMira = !_mostrarMira;
            AtualizarBotaoFerramenta(btnToolMira, _mostrarMira);
            RedesenharPaineis();
        }

        private void trkZoom_Scroll(object sender, EventArgs e)
        {
            DefinirZoom(trkZoom.Value);
        }

        // Renderização dos painéis biométricos
        private void picImpressao_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is PictureBox pic)) return;
            string tag = pic.Tag as string ?? string.Empty;
            bool isSonda = tag.StartsWith("SONDA_", StringComparison.Ordinal);
            bool isSup = tag.EndsWith("_SUP", StringComparison.Ordinal);

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Color fundo = _modoContraste == 2 ? Color.FromArgb(24, 24, 28) : Color.FromArgb(246, 248, 250);
            g.Clear(fundo);

            var rect = pic.ClientRectangle;
            if (rect.Width < 10 || rect.Height < 10) return;

            if (_modoAtual == ModoVisualizacao.Mao)
            {
                DesenharVistaMao(g, rect, isSonda, isSup);
                DesenharSobreposicoes(g, rect);
                return;
            }

            if (_modoAtual == ModoVisualizacao.TresCandidatos && !isSonda)
            {
                DesenharTresCandidatos(g, rect, isSup);
                DesenharSobreposicoes(g, rect);
                return;
            }

            var par = ObterIndicesPar();
            int numDedo = isSup ? par.Item1 : par.Item2;
            var imp = ObterImpressao(numDedo);
            var pan = isSonda ? _panSonda : _panCand;

            var state = g.Save();
            g.TranslateTransform(rect.Width / 2f + pan.X, rect.Height / 2f + pan.Y);
            g.ScaleTransform((_espelharHorizontal && !isSonda ? -1f : 1f) * _zoom, _zoom);
            if (_anguloRotacao != 0)
                g.RotateTransform(_anguloRotacao);

            RectangleF area = new RectangleF(-rect.Width * 0.44f, -rect.Height * 0.44f, rect.Width * 0.88f, rect.Height * 0.88f);

            Bitmap bmp = ObterImagemCache(imp);
            if (isSonda && bmp != null)
            {
                DesenharImagemComFiltro(g, bmp, area);
            }
            else
            {
                int seed = isSonda ? numDedo * 17 : ((_candidatoSelecionado?.Posicao ?? 1) * 97 + numDedo * 17);
                DesenharImpressaoSintetica(g, area, seed, !isSonda && _candidatoSelecionado == null);
            }

            if (_mostrarDelimitadores)
            {
                using (var penDel = new Pen(_modoContraste == 2 ? SibinacPaleta.Dourado : Color.FromArgb(40, 25, 18), 1.6f))
                {
                    g.DrawLine(penDel, area.Left + 8, area.Bottom - 8, area.Right - 8, area.Bottom - 8);
                    g.DrawLine(penDel, area.Right - 8, area.Top + 8, area.Right - 8, area.Bottom - 8);
                }
            }

            if (_mostrarMinucias)
            {
                DesenharMinucias(g, area, isSonda ? numDedo * 13 : numDedo * 13 + 7, imp?.Minucias);
            }

            g.Restore(state);

            DesenharSobreposicoes(g, rect);

            if (!isSonda)
            {
                string aviso = _candidatoSelecionado == null
                    ? "Sem candidato selecionado"
                    : "Ref. demonstrativa (sem imagem AFIS)";
                using (var fAviso = new Font("Segoe UI", 6.8F, FontStyle.Italic))
                using (var br = new SolidBrush(_modoContraste == 2 ? Color.FromArgb(220, 220, 220) : Color.FromArgb(110, 88, 72)))
                {
                    g.DrawString(aviso, fAviso, br, 6, 4);
                }
            }
        }

        private void DesenharSobreposicoes(Graphics g, Rectangle rect)
        {
            if (_mostrarGrade)
            {
                using (var penG = new Pen(Color.FromArgb(55, 112, 208, 240), 1f))
                {
                    for (int x = 32; x < rect.Width; x += 32) g.DrawLine(penG, x, 0, x, rect.Height);
                    for (int y = 32; y < rect.Height; y += 32) g.DrawLine(penG, 0, y, rect.Width, y);
                }
            }

            if (_mostrarMira)
            {
                using (var penM = new Pen(Color.FromArgb(180, 236, 61, 13), 1f) { DashStyle = DashStyle.Dash })
                {
                    g.DrawLine(penM, rect.Width / 2f, 0, rect.Width / 2f, rect.Height);
                    g.DrawLine(penM, 0, rect.Height / 2f, rect.Width, rect.Height / 2f);
                }
            }
        }

        private void DesenharVistaMao(Graphics g, Rectangle rect, bool isSonda, bool isSup)
        {
            int inicio = isSup ? 1 : 6;
            float cellW = (rect.Width - 16f) / 5f;
            float cellH = rect.Height - 28f;
            string titulo = isSup ? (isSonda ? "Sonda — Mão Direita (f1–f5)" : "Candidato — Mão Direita") : (isSonda ? "Sonda — Mão Esquerda (f6–f10)" : "Candidato — Mão Esquerda");

            using (var fTit = new Font("Segoe UI", 7.8F, FontStyle.Bold))
            using (var brTit = new SolidBrush(_modoContraste == 2 ? Color.FromArgb(240, 240, 240) : Color.FromArgb(40, 25, 18)))
            {
                g.DrawString(titulo, fTit, brTit, 8, 4);
            }

            using (var fLbl = new Font("Segoe UI", 6.8F, FontStyle.Bold))
            using (var brFundoLbl = new SolidBrush(Color.FromArgb(200, 40, 25, 18)))
            using (var brTxtLbl = new SolidBrush(SibinacPaleta.Dourado))
            using (var brFundoCell = new SolidBrush(_modoContraste == 2 ? Color.FromArgb(32, 32, 38) : Color.White))
            using (var penB = new Pen(Color.FromArgb(180, 160, 140), 1f))
            {
                for (int i = 0; i < 5; i++)
                {
                    int dedo = inicio + i;
                    var cell = new RectangleF(8 + i * cellW, 22, cellW - 4, Math.Max(20, cellH));
                    g.FillRectangle(brFundoCell, cell);
                    g.DrawRectangle(penB, cell.X, cell.Y, cell.Width, cell.Height);

                    var imp = ObterImpressao(dedo);
                    Bitmap bmp = ObterImagemCache(imp);
                    var inner = RectangleF.Inflate(cell, -3, -3);
                    if (isSonda && bmp != null)
                    {
                        DesenharImagemComFiltro(g, bmp, inner);
                    }
                    else
                    {
                        int seed = isSonda ? dedo * 23 : ((_candidatoSelecionado?.Posicao ?? 1) * 71 + dedo * 23);
                        DesenharImpressaoSintetica(g, inner, seed, false);
                    }

                    g.FillRectangle(brFundoLbl, cell.X, cell.Bottom - 16, cell.Width, 16);
                    g.DrawString($"f{dedo}", fLbl, brTxtLbl, cell.X + 4, cell.Bottom - 14);
                }
            }
        }

        private void DesenharTresCandidatos(Graphics g, Rectangle rect, bool isSup)
        {
            var rects = isSup ? _rectsTresCandSup : _rectsTresCandInf;
            rects.Clear();

            var par = ObterIndicesPar();
            int dedo = isSup ? par.Item1 : par.Item2;
            if (_candidatosTrabalho.Count == 0)
            {
                TextRenderer.DrawText(g, "Sem candidatos para comparação tripla", Font, rect, SibinacPaleta.TextoSuave,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            int idxSel = _candidatoSelecionado == null ? 0 : Math.Max(0, _candidatosTrabalho.IndexOf(_candidatoSelecionado));
            int inicio = Math.Max(0, Math.Min(idxSel - 1, Math.Max(0, _candidatosTrabalho.Count - 3)));
            var janela = _candidatosTrabalho.Skip(inicio).Take(3).ToList();

            float cellW = (rect.Width - 12f) / 3f;
            using (var fH = new Font("Segoe UI", 6.8F, FontStyle.Bold))
            using (var brHeader = new SolidBrush(Color.FromArgb(40, 25, 18)))
            using (var brDourado = new SolidBrush(SibinacPaleta.Dourado))
            using (var brRodape = new SolidBrush(_modoContraste == 2 ? Color.FromArgb(230, 230, 230) : Color.FromArgb(40, 25, 18)))
            using (var brFundoCell = new SolidBrush(_modoContraste == 2 ? Color.FromArgb(32, 32, 38) : Color.White))
            {
                for (int i = 0; i < janela.Count; i++)
                {
                    var c = janela[i];
                    var cell = new RectangleF(6 + i * cellW, 6, cellW - 4, rect.Height - 12);
                    rects.Add(Tuple.Create(cell, c));

                    bool selecionado = _candidatoSelecionado != null && c.Posicao == _candidatoSelecionado.Posicao && c.IdCandidato == _candidatoSelecionado.IdCandidato;
                    g.FillRectangle(brFundoCell, cell);
                    using (var penB = new Pen(selecionado ? SibinacPaleta.Vermelho : Color.FromArgb(180, 160, 140), selecionado ? 2f : 1f))
                    {
                        g.DrawRectangle(penB, cell.X, cell.Y, cell.Width, cell.Height);
                    }

                    var inner = new RectangleF(cell.X + 4, cell.Y + 20, cell.Width - 8, Math.Max(20, cell.Height - 38));
                    DesenharImpressaoSintetica(g, inner, c.Posicao * 89 + dedo * 17, false);
                    if (_mostrarDelimitadores)
                    {
                        using (var penDel = new Pen(_modoContraste == 2 ? SibinacPaleta.Dourado : Color.FromArgb(40, 25, 18), 1.2f))
                        {
                            g.DrawLine(penDel, inner.Left + 4, inner.Bottom - 4, inner.Right - 4, inner.Bottom - 4);
                            g.DrawLine(penDel, inner.Right - 4, inner.Top + 4, inner.Right - 4, inner.Bottom - 4);
                        }
                    }
                    if (_mostrarMinucias)
                    {
                        DesenharMinucias(g, inner, c.Posicao * 17 + dedo * 13, null);
                    }

                    g.FillRectangle(brHeader, cell.X, cell.Y, cell.Width, 18);
                    g.DrawString($"#{c.Posicao} • Score {c.Score}", fH, brDourado, cell.X + 4, cell.Y + 3);
                    g.DrawString(c.EstadoDecisao, fH, brRodape, cell.X + 4, cell.Bottom - 16);
                }
            }
        }

        private void DesenharImagemComFiltro(Graphics g, Bitmap bmp, RectangleF area)
        {
            float escala = Math.Min(area.Width / bmp.Width, area.Height / bmp.Height);
            float w = bmp.Width * escala;
            float h = bmp.Height * escala;
            var destino = new RectangleF(area.X + (area.Width - w) / 2f, area.Y + (area.Height - h) / 2f, w, h);

            if (_modoContraste == 0)
            {
                g.DrawImage(bmp, destino);
                return;
            }

            ColorMatrix cm = _modoContraste == 1
                ? new ColorMatrix(new float[][]
                {
                    new float[] { 1.45f, 0, 0, 0, 0 },
                    new float[] { 0, 1.45f, 0, 0, 0 },
                    new float[] { 0, 0, 1.45f, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { -0.22f, -0.22f, -0.22f, 0, 1 }
                })
                : new ColorMatrix(new float[][]
                {
                    new float[] { -1, 0, 0, 0, 0 },
                    new float[] { 0, -1, 0, 0, 0 },
                    new float[] { 0, 0, -1, 0, 0 },
                    new float[] { 0, 0, 0, 1, 0 },
                    new float[] { 1, 1, 1, 0, 1 }
                });

            using (var attr = new ImageAttributes())
            {
                attr.SetColorMatrix(cm);
                var pts = new[]
                {
                    new PointF(destino.Left, destino.Top),
                    new PointF(destino.Right, destino.Top),
                    new PointF(destino.Left, destino.Bottom)
                };
                g.DrawImage(bmp, pts, new RectangleF(0, 0, bmp.Width, bmp.Height), GraphicsUnit.Pixel, attr);
            }
        }

        private void DesenharImpressaoSintetica(Graphics g, RectangleF area, int seed, bool esmaecido)
        {
            float cx = area.X + area.Width / 2f;
            float cy = area.Y + area.Height / 2f;
            float rx = area.Width * 0.36f;
            float ry = area.Height * 0.44f;

            var corCrista = _modoContraste == 2
                ? Color.FromArgb(esmaecido ? 90 : 210, 235, 240, 245)
                : Color.FromArgb(esmaecido ? 60 : 195, 32, 42, 56);

            using (var pen = new Pen(corCrista, 1.35f))
            {
                int aneis = Math.Max(8, (int)(Math.Min(rx, ry) / 4.2f));
                for (int i = 1; i <= aneis; i++)
                {
                    float f = i / (float)aneis;
                    float w = rx * 2f * f;
                    float h = ry * 2f * f;
                    float offX = (float)Math.Sin(seed + i * 0.6) * 2.2f;
                    float offY = (float)Math.Cos(seed + i * 0.4) * 1.8f;
                    float startAngle = (i % 3 == 0) ? 10 : -15;
                    float sweep = 325 + ((seed + i * 11) % 30);
                    g.DrawArc(pen, cx - w / 2f + offX, cy - h / 2f + offY, Math.Max(4, w), Math.Max(4, h), startAngle, sweep);
                }
            }
        }

        private void DesenharMinucias(Graphics g, RectangleF area, int seed, List<PointF> minuciasReais)
        {
            using (var penM = new Pen(SibinacPaleta.Vermelho, 1.2f))
            using (var brM = new SolidBrush(Color.FromArgb(200, 236, 61, 13)))
            {
                if (minuciasReais != null && minuciasReais.Count > 0)
                {
                    foreach (var m in minuciasReais)
                    {
                        float x = area.X + m.X * area.Width;
                        float y = area.Y + m.Y * area.Height;
                        g.DrawEllipse(penM, x - 3, y - 3, 6, 6);
                        g.DrawLine(penM, x, y, x + 5, y - 4);
                    }
                    return;
                }

                var rng = new Random(seed);
                for (int i = 0; i < 10; i++)
                {
                    float x = area.X + area.Width * (0.22f + (float)rng.NextDouble() * 0.56f);
                    float y = area.Y + area.Height * (0.18f + (float)rng.NextDouble() * 0.64f);
                    double ang = rng.NextDouble() * Math.PI * 2;
                    g.DrawEllipse(penM, x - 3f, y - 3f, 6f, 6f);
                    g.FillEllipse(brM, x - 1.5f, y - 1.5f, 3f, 3f);
                    g.DrawLine(penM, x, y, x + (float)Math.Cos(ang) * 7f, y + (float)Math.Sin(ang) * 7f);
                }
            }
        }

        private Bitmap ObterImagemCache(ImpressaoDedo imp)
        {
            if (imp?.ImagemBrutaBytes == null || imp.ImagemBrutaBytes.Length == 0) return null;
            int key = imp.NumeroDedo > 0 ? imp.NumeroDedo : imp.CodigoDedo;
            if (_cacheImagens.TryGetValue(key, out var existente)) return existente;

            try
            {
                using (var ms = new MemoryStream(imp.ImagemBrutaBytes))
                using (var tmp = Image.FromStream(ms))
                {
                    var bmp = new Bitmap(tmp);
                    _cacheImagens[key] = bmp;
                    return bmp;
                }
            }
            catch
            {
                return null;
            }
        }

        // Gráfico comparativo de pontuações
        private void btnGrafico_Click(object sender, EventArgs e)
        {
            using (var dlg = new Form())
            {
                dlg.Text = $"Gráfico de Pontuações — {_caso.Id}";
                dlg.Size = new Size(560, 360);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = SibinacPaleta.FundoApp;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var pnlChart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(12) };
                pnlChart.Paint += (s, pe) =>
                {
                    var g = pe.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Color.White);

                    using (var fTit = new Font("Segoe UI", 10F, FontStyle.Bold))
                    using (var brTit = new SolidBrush(Color.FromArgb(40, 25, 18)))
                    {
                        g.DrawString("Pontuação AFIS por Candidato", fTit, brTit, 16, 12);
                    }

                    if (_candidatosTrabalho.Count == 0)
                    {
                        TextRenderer.DrawText(g, "Sem candidatos disponíveis para gerar gráfico.", Font, pnlChart.ClientRectangle,
                            SibinacPaleta.TextoSuave, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                        return;
                    }

                    int maxScore = Math.Max(1, _candidatosTrabalho.Max(c => c.Score));
                    int y = 50;
                    int barMaxW = pnlChart.Width - 220;

                    using (var fLbl = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                    using (var brTxt = new SolidBrush(Color.FromArgb(40, 25, 18)))
                    using (var brTrilha = new SolidBrush(Color.FromArgb(240, 232, 220)))
                    {
                        foreach (var c in _candidatosTrabalho.Take(8))
                        {
                            float ratio = Math.Min(1f, c.Score / (float)maxScore);
                            int barW = Math.Max(6, (int)(barMaxW * ratio));
                            Color barColor = c.Decisao == TipoDecisaoComparacao.Ident
                                ? Color.FromArgb(5, 150, 105)
                                : c.Decisao == TipoDecisaoComparacao.Nonident
                                    ? Color.FromArgb(196, 52, 14)
                                    : SibinacPaleta.Vermelho;

                            g.DrawString($"#{c.Posicao}  {c.IdCandidato}", fLbl, brTxt, 16, y + 4);
                            g.FillRectangle(brTrilha, 148, y + 2, barMaxW, 20);
                            using (var brBarra = new SolidBrush(barColor))
                            {
                                g.FillRectangle(brBarra, 148, y + 2, barW, 20);
                            }
                            g.DrawString($"{c.Score:N0}", fLbl, brTxt, 154 + barMaxW, y + 4);
                            y += 32;
                        }
                    }
                };

                var btnOk = new Button
                {
                    Text = "Fechar",
                    Dock = DockStyle.Bottom,
                    Height = 36,
                    BackColor = SibinacPaleta.CastanhoPetroleo,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnOk.Click += (s, ev) => dlg.Close();

                dlg.Controls.Add(pnlChart);
                dlg.Controls.Add(btnOk);
                dlg.ShowDialog(this);
            }
        }

        // Decisões periciais
        private void AplicarDecisao(TipoDecisaoComparacao decisao, string rotulo)
        {
            if (_candidatoSelecionado == null) return;
            _candidatoSelecionado.Decisao = decisao;
            _candidatoSelecionado.EstadoDecisao = rotulo;

            int rowIdx = -1;
            if (dgvCandidatos.CurrentRow != null && ReferenceEquals(dgvCandidatos.CurrentRow.Tag, _candidatoSelecionado))
            {
                rowIdx = dgvCandidatos.CurrentRow.Index;
                dgvCandidatos.CurrentRow.Cells[2].Value = rotulo;
                dgvCandidatos.CurrentRow.Cells[4].Value = "✓";
                AplicarCorEstadoLinha(dgvCandidatos.CurrentRow, _candidatoSelecionado);
            }

            lblInfoCandidato.Text = $"{_candidatoSelecionado.IdCandidato}  •  Score: {_candidatoSelecionado.Score:N0}  •  {rotulo}";
            AtualizarBotoesDecisao();

            if (chkProximo.Checked && rowIdx >= 0)
            {
                if (rowIdx + 1 < dgvCandidatos.Rows.Count)
                {
                    dgvCandidatos.ClearSelection();
                    dgvCandidatos.Rows[rowIdx + 1].Selected = true;
                    dgvCandidatos.CurrentCell = dgvCandidatos.Rows[rowIdx + 1].Cells[0];
                }
                else
                {
                    lblInfoCandidato.Text = $"{_candidatoSelecionado.IdCandidato}  •  Último candidato revisado — clique em Guardar.";
                    RedesenharPaineis();
                }
            }
            else
            {
                RedesenharPaineis();
            }
        }

        private void btnIdent_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.Ident, "Identificado");
        private void btnNonident_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.Nonident, "Não identificado");
        private void btnNoDecision_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.NoDecision, "Sem decisão");

        private bool PersistirDecisoesNoCaso()
        {
            foreach (CandidatoComparacao candidato in _caso.Candidatos ?? new List<CandidatoComparacao>())
            {
                CandidatoComparacao atualizado = _candidatosTrabalho.FirstOrDefault(c =>
                    c.Posicao == candidato.Posicao && string.Equals(c.IdCandidato, candidato.IdCandidato, StringComparison.Ordinal));
                if (atualizado == null) continue;
                candidato.Decisao = atualizado.Decisao;
                candidato.EstadoDecisao = atualizado.EstadoDecisao;
                candidato.Visualizado = atualizado.Visualizado;
                candidato.Observacao = atualizado.Observacao;
            }

            if (string.IsNullOrWhiteSpace(_caso?.Id)) return false;
            try
            {
                DatabaseService.GuardarDecisoesComparacao(_caso.Id, _candidatosTrabalho, _peritoAtual);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"As decisões ficaram na sessão, mas não foi possível gravar na base de dados:\n{ex.Message}",
                    "SIBINAC — Aviso de Base de Dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
        }

        private void btnPausa_Click(object sender, EventArgs e)
        {
            bool gravadoDb = PersistirDecisoesNoCaso();
            string msg = gravadoDb
                ? "Revisão pausada. As decisões foram guardadas na base de dados e na sessão."
                : "Revisão pausada. As decisões foram guardadas na sessão atual.";
            MessageBox.Show(msg, "SIBINAC — Comparação Biométrica", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnGuardarComparacao_Click(object sender, EventArgs e)
        {
            bool gravadoDb = PersistirDecisoesNoCaso();
            string msg = gravadoDb
                ? "Decisões guardadas com sucesso na base de dados."
                : "Decisões guardadas no registo da sessão.";
            MessageBox.Show(msg, "SIBINAC — Comparação Biométrica", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (var bmp in _cacheImagens.Values)
            {
                bmp?.Dispose();
            }
            _cacheImagens.Clear();
            _fonteEstadoNormal?.Dispose();
            _fonteEstadoNegrito?.Dispose();
            _toolTip?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
