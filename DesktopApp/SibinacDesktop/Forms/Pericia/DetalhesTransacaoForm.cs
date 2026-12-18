using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SIBINAC.Pericia
{
    public partial class DetalhesTransacaoForm : Form
    {
        private const string PlaceholderPesquisa = "Introduzir texto de pesquisa...";

        private readonly CasoPericial _caso;
        private readonly List<int> _indicesCorrespondencia = new List<int>();
        private int _correspondenciaAtual = -1;
        private bool _placeholderAtivo = true;
        private Timer _timerFeedback;

        public DetalhesTransacaoForm()
        {
            _caso = CriarCasoDesign();
            InitializeComponent();
        }

        public DetalhesTransacaoForm(CasoPericial caso)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            InitializeComponent();
            AplicarTema();
            EstiloSibinac.AplicarBase(this);
        }

        private static CasoPericial CriarCasoDesign()
        {
            return new CasoPericial
            {
                Id = "000000000001",
                DetalhesTransacao = new DetalhesTransacaoMBIS
                {
                    Id = "000000000001",
                    WfoId = "102",
                    StateId = "7304",
                    WorkflowId = "000000000001",
                    PersonId = "000000000001",
                    IncidentId = "000000000001",
                    DigitalJusticeId = "—",
                    DataTransacao = DateTime.Now,
                    CollectionDate = DateTime.Now,
                    HistoricoWorkflow = new List<EventoWorkflowTransacao>()
                },
                Candidatos = new List<CandidatoComparacao>(),
                Impressoes = new List<ImpressaoDedo>()
            };
        }

        private void AplicarTema()
        {
            pnlTopo.BackColor = Paleta.CastanhoPetroleo;
            pnlFileteOuro.BackColor = Paleta.Dourado;
            lblTituloDetalhes.ForeColor = Paleta.Dourado;
            lblBadgeDb.BackColor = Paleta.CianoLogo;
            lblBadgeDb.ForeColor = Paleta.CastanhoPetroleo;

            BackColor = Paleta.FundoApp;
            pnlIdentificacao.BackColor = Paleta.FundoApp;
            tabTransactionDetails.BackColor = Paleta.FundoApp;
            tabWorkflowHistory.BackColor = Paleta.FundoApp;
            pnlTempos.BackColor = Paleta.FundoSuave;
            pnlRodape.BackColor = Paleta.FundoSuave;

            dgvDetalhesTransacao.BackgroundColor = Paleta.Cartao;
            dgvDetalhesTransacao.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvDetalhesTransacao.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;

            dgvWorkflowHistory.BackgroundColor = Paleta.Cartao;
            dgvWorkflowHistory.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvWorkflowHistory.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;

            btnCopiar.BackColor = Paleta.CastanhoPetroleo;
            btnCopiar.ForeColor = Paleta.Dourado;
            btnOk.BackColor = Paleta.Vermelho;
            btnOk.ForeColor = Color.White;
        }

        private void DetalhesTransacaoForm_Load(object sender, EventArgs e)
        {
            var det = _caso.DetalhesTransacao ?? new DetalhesTransacaoMBIS { Id = _caso.Id };

            txtId.Text = ValorOuTraco(det.Id ?? _caso.Id);
            txtWfoId.Text = ValorOuTraco(det.WfoId);
            txtStateId.Text = ValorOuTraco(det.StateId);
            txtWorkflowId.Text = ValorOuTraco(det.WorkflowId);
            txtPersonId.Text = ValorOuTraco(det.PersonId ?? _caso.Id);
            txtIncidentId.Text = ValorOuTraco(det.IncidentId);
            txtDigitalJusticeId.Text = ValorOuTraco(det.DigitalJusticeId);

            lblTituloDetalhes.Text = $"Detalhes da Transação — {ValorOuTraco(det.Id ?? _caso.Id)}";

            CarregarPropriedades(det);
            CarregarHistoricoWorkflow(det);

            txtTotalElapsed.Text = ValorOuTraco(det.TotalElapsed);
            txtActiveTime.Text = ValorOuTraco(det.ActiveTime);
            txtIdleTime.Text = ValorOuTraco(det.IdleTime);
            txtElapsedCurrentState.Text = ValorOuTraco(det.ElapsedCurrentState);

            AtualizarEstadoBotoesPesquisa();
        }

        private void CarregarPropriedades(DetalhesTransacaoMBIS det)
        {
            dgvDetalhesTransacao.Rows.Clear();

            DateTime dataTransacao = det.DataTransacao != DateTime.MinValue ? det.DataTransacao : _caso.DataSubmissao;
            AdicionarLinha("date", dataTransacao != DateTime.MinValue ? dataTransacao.ToString("yyyy-MM-dd HH:mm:ss") : "—");
            AdicionarLinha("dateSort", dataTransacao != DateTime.MinValue ? dataTransacao.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ") : "—");

            if (det.CollectionDate != DateTime.MinValue)
                AdicionarLinha("collectionDate", det.CollectionDate.ToString("yyyy-MM-dd HH:mm:ss"));

            AdicionarLinha("DbDataFile", det.CbdWorkFile);
            AdicionarLinha("dps.destination-url", det.DpsDestinationUrl);
            AdicionarLinha("dps.source-url", det.DpsSourceUrl);
            AdicionarLinha("fes.host", det.BiosHost);
            AdicionarLinha("FirstManualUser", string.IsNullOrWhiteSpace(det.FirstManualUser) ? _caso.UsuarioOperador : det.FirstManualUser);

            // Sincronização em tempo real com a base de dados SQLite
            try
            {
                string chave = !string.IsNullOrWhiteSpace(_caso.Id) ? _caso.Id : det.Id;
                var metadadosDb = DatabaseService.ObterMetadadosTransacao(chave);

                if (metadadosDb.Count > 0)
                {
                    lblBadgeDb.Text = "SQLite • Sincronizado";
                    lblBadgeDb.BackColor = Paleta.CianoLogo;
                    lblBadgeDb.ForeColor = Paleta.CastanhoPetroleo;

                    foreach (var kv in metadadosDb)
                    {
                        if (string.Equals(kv.Key, "db.encontrado", StringComparison.OrdinalIgnoreCase))
                            continue;

                        AdicionarLinha(kv.Key, kv.Value);
                    }
                }
                else
                {
                    lblBadgeDb.Text = "Memória • Local";
                    lblBadgeDb.BackColor = Paleta.Dourado;
                    lblBadgeDb.ForeColor = Paleta.CastanhoPetroleo;
                }
            }
            catch (Exception)
            {
                lblBadgeDb.Text = "Base • Offline";
                lblBadgeDb.BackColor = Paleta.Aviso;
                lblBadgeDb.ForeColor = Color.White;
            }
        }

        private void CarregarHistoricoWorkflow(DetalhesTransacaoMBIS det)
        {
            dgvWorkflowHistory.Rows.Clear();
            if (det.HistoricoWorkflow == null) return;

            foreach (var ev in det.HistoricoWorkflow)
            {
                dgvWorkflowHistory.Rows.Add(
                    ValorOuTraco(ev.From),
                    ValorOuTraco(ev.To),
                    ValorOuTraco(ev.Event),
                    ValorOuTraco(ev.Operator),
                    ValorOuTraco(ev.Host),
                    ev.DataHora != DateTime.MinValue ? ev.DataHora.ToString("dd/MM/yyyy HH:mm:ss") : "—");
            }
        }

        private void AdicionarLinha(string nome, string valor)
        {
            if (string.IsNullOrWhiteSpace(nome)) return;
            dgvDetalhesTransacao.Rows.Add(nome, ValorOuTraco(valor));
        }

        private static string ValorOuTraco(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? "—" : valor.Trim();
        }

        private void txtPesquisa_Enter(object sender, EventArgs e)
        {
            if (!_placeholderAtivo) return;
            _placeholderAtivo = false;
            txtPesquisa.Text = string.Empty;
            txtPesquisa.ForeColor = Paleta.Texto;
        }

        private void txtPesquisa_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPesquisa.Text)) return;
            _placeholderAtivo = true;
            txtPesquisa.Text = PlaceholderPesquisa;
            txtPesquisa.ForeColor = Color.Gray;
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e)
        {
            ExecutarPesquisa(selecionarPrimeiro: true);
        }

        private void txtPesquisa_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (e.Shift)
                    NavegarCorrespondencia(-1);
                else
                    NavegarCorrespondencia(1);
            }
        }

        private void DetalhesTransacaoForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.F)
            {
                e.SuppressKeyPress = true;
                tabDetalhes.SelectedTab = tabTransactionDetails;
                txtPesquisa.Focus();
                txtPesquisa.SelectAll();
            }
            else if (e.KeyCode == Keys.F3)
            {
                e.SuppressKeyPress = true;
                NavegarCorrespondencia(e.Shift ? -1 : 1);
            }
        }

        private void ExecutarPesquisa(bool selecionarPrimeiro)
        {
            _indicesCorrespondencia.Clear();
            _correspondenciaAtual = -1;

            string termo = _placeholderAtivo ? string.Empty : (txtPesquisa.Text ?? string.Empty).Trim();
            DataGridView tabelaAtiva = ObterTabelaAtiva();

            for (int i = 0; i < tabelaAtiva.Rows.Count; i++)
            {
                var row = tabelaAtiva.Rows[i];
                row.DefaultCellStyle.BackColor = (i % 2 == 0) ? Color.White : Color.FromArgb(253, 246, 233);

                if (termo.Length == 0) continue;

                bool corresponde = false;
                for (int c = 0; c < row.Cells.Count; c++)
                {
                    string cel = row.Cells[c].Value?.ToString() ?? string.Empty;
                    if (cel.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        corresponde = true;
                        break;
                    }
                }

                if (corresponde)
                {
                    _indicesCorrespondencia.Add(i);
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 243, 196);
                }
            }

            if (_indicesCorrespondencia.Count > 0 && selecionarPrimeiro)
            {
                _correspondenciaAtual = 0;
                SelecionarLinha(tabelaAtiva, _indicesCorrespondencia[0]);
            }

            AtualizarEstadoBotoesPesquisa();
        }

        private void NavegarCorrespondencia(int direcao)
        {
            if (_indicesCorrespondencia.Count == 0) return;

            _correspondenciaAtual = (_correspondenciaAtual + direcao + _indicesCorrespondencia.Count)
                                    % _indicesCorrespondencia.Count;

            DataGridView tabelaAtiva = ObterTabelaAtiva();
            SelecionarLinha(tabelaAtiva, _indicesCorrespondencia[_correspondenciaAtual]);
            AtualizarEstadoBotoesPesquisa();
        }

        private void SelecionarLinha(DataGridView tabela, int indiceLinha)
        {
            if (indiceLinha < 0 || indiceLinha >= tabela.Rows.Count) return;

            tabela.ClearSelection();
            tabela.Rows[indiceLinha].Selected = true;
            if (tabela.Rows[indiceLinha].Cells.Count > 0)
                tabela.CurrentCell = tabela.Rows[indiceLinha].Cells[0];
            tabela.FirstDisplayedScrollingRowIndex = Math.Max(0, indiceLinha - 1);
        }

        private void AtualizarEstadoBotoesPesquisa()
        {
            bool temResultados = _indicesCorrespondencia.Count > 0;
            btnAnterior.Enabled = temResultados;
            btnProximo.Enabled = temResultados;

            if (_placeholderAtivo || string.IsNullOrWhiteSpace(txtPesquisa.Text))
            {
                lblResultados.Text = string.Empty;
            }
            else if (temResultados)
            {
                lblResultados.Text = $"{_correspondenciaAtual + 1}/{_indicesCorrespondencia.Count}";
                lblResultados.ForeColor = Paleta.CastanhoPetroleo;
            }
            else
            {
                lblResultados.Text = "0/0";
                lblResultados.ForeColor = Paleta.VermelhoEscuro;
            }
        }

        private DataGridView ObterTabelaAtiva()
        {
            return tabDetalhes.SelectedTab == tabWorkflowHistory
                ? dgvWorkflowHistory
                : dgvDetalhesTransacao;
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            NavegarCorrespondencia(-1);
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            NavegarCorrespondencia(1);
        }

        private void CampoIdentificacao_DoubleClick(object sender, EventArgs e)
        {
            if (sender is TextBox tb && !string.IsNullOrWhiteSpace(tb.Text) && tb.Text != "—")
            {
                CopiarParaClipboard(tb.Text, "ID copiado");
            }
        }

        private void dgvDetalhesTransacao_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string valor = dgvDetalhesTransacao.Rows[e.RowIndex].Cells[1].Value?.ToString();
            if (!string.IsNullOrWhiteSpace(valor) && valor != "—")
            {
                CopiarParaClipboard(valor, "Valor copiado");
            }
        }

        private void mnuCopiarValor_Click(object sender, EventArgs e)
        {
            if (dgvDetalhesTransacao.CurrentRow == null) return;
            string valor = dgvDetalhesTransacao.CurrentRow.Cells[1].Value?.ToString() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(valor))
                CopiarParaClipboard(valor, "Valor copiado");
        }

        private void mnuCopiarLinha_Click(object sender, EventArgs e)
        {
            if (dgvDetalhesTransacao.CurrentRow == null) return;
            string nome = dgvDetalhesTransacao.CurrentRow.Cells[0].Value?.ToString() ?? string.Empty;
            string valor = dgvDetalhesTransacao.CurrentRow.Cells[1].Value?.ToString() ?? string.Empty;
            CopiarParaClipboard($"{nome}: {valor}", "Linha copiada");
        }

        private void mnuCopiarTudo_Click(object sender, EventArgs e)
        {
            CopiarTodosDetalhes();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            if (dgvDetalhesTransacao.CurrentRow != null && tabDetalhes.SelectedTab == tabTransactionDetails)
            {
                string nome = dgvDetalhesTransacao.CurrentRow.Cells[0].Value?.ToString() ?? string.Empty;
                string valor = dgvDetalhesTransacao.CurrentRow.Cells[1].Value?.ToString() ?? string.Empty;
                CopiarParaClipboard($"{nome}: {valor}", "Linha copiada");
            }
            else
            {
                CopiarTodosDetalhes();
            }
        }

        private void CopiarTodosDetalhes()
        {
            var sb = new StringBuilder();
            sb.AppendLine($"ID: {txtId.Text}");
            sb.AppendLine($"ID WFO: {txtWfoId.Text}");
            sb.AppendLine($"ID Estado: {txtStateId.Text}");
            sb.AppendLine($"ID Fluxo: {txtWorkflowId.Text}");
            sb.AppendLine($"ID Pessoa: {txtPersonId.Text}");
            sb.AppendLine($"ID Incidente: {txtIncidentId.Text}");
            sb.AppendLine($"ID Justiça Digital: {txtDigitalJusticeId.Text}");
            sb.AppendLine();

            foreach (DataGridViewRow row in dgvDetalhesTransacao.Rows)
            {
                sb.AppendLine($"{row.Cells[0].Value}: {row.Cells[1].Value}");
            }

            CopiarParaClipboard(sb.ToString(), "Tudo copiado");
        }

        private void CopiarParaClipboard(string texto, string feedback)
        {
            try
            {
                Clipboard.SetText(texto);
                MostrarFeedbackTemporario(feedback);
            }
            catch (Exception)
            {
                MostrarFeedbackTemporario("Erro ao copiar");
            }
        }

        private void MostrarFeedbackTemporario(string mensagem)
        {
            string textoAnterior = btnCopiar.Text;
            btnCopiar.Text = mensagem;

            if (_timerFeedback == null)
            {
                _timerFeedback = new Timer { Interval = 1600 };
                _timerFeedback.Tick += (s, e) =>
                {
                    _timerFeedback.Stop();
                    btnCopiar.Text = "Copiar";
                };
            }

            _timerFeedback.Stop();
            _timerFeedback.Start();
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (_timerFeedback != null)
            {
                _timerFeedback.Stop();
                _timerFeedback.Dispose();
                _timerFeedback = null;
            }
            base.OnFormClosed(e);
        }
    }
}
