using System;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SIBINAC.Pericia
{
    public partial class DetalhesTransacaoForm : Form
    {
        private readonly CasoPericial _caso;

        public DetalhesTransacaoForm()
        {
            _caso = CriarCasoDesign();
            InitializeComponent();
        }

        private static CasoPericial CriarCasoDesign()
        {
            return new CasoPericial
            {
                Id = "(design)",
                DetalhesTransacao = new SIBINAC.Pericia.DetalhesTransacaoMBIS
                {
                    Id = "-",
                    HistoricoWorkflow = new System.Collections.Generic.List<SIBINAC.Pericia.EventoWorkflowTransacao>()
                },
                Candidatos = new System.Collections.Generic.List<CandidatoComparacao>(),
                Impressoes = new System.Collections.Generic.List<ImpressaoDedo>()
            };
        }

        public DetalhesTransacaoForm(CasoPericial caso)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            InitializeComponent();
            AplicarTema();
            EstiloSibinac.AplicarBase(this);
        }

        private void AplicarTema()
        {
            pnlTopo.BackColor = Paleta.CastanhoPetroleo;
            lblTituloDetalhes.ForeColor = Paleta.Dourado;
            tabDetalhes.BackColor = Paleta.FundoAvinado;
            dgvDetalhesTransacao.BackgroundColor = Paleta.Cartao;
            dgvWorkflowHistory.BackgroundColor = Paleta.Cartao;
            dgvDetalhesTransacao.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvDetalhesTransacao.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            dgvWorkflowHistory.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvWorkflowHistory.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            pnlTempos.BackColor = Paleta.FundoSuave;
            btnFechar.BackColor = Paleta.Vermelho;
            btnFechar.ForeColor = System.Drawing.Color.White;
            btnFechar.Text = "Fechar";
        }

        private void DetalhesTransacaoForm_Load(object sender, EventArgs e)
        {
            var det = _caso.DetalhesTransacao;
            lblTituloDetalhes.Text = $"Detalhes da Transação e Histórico de Workflow — ID: {det.Id}";

            dgvDetalhesTransacao.Rows.Clear();
            dgvDetalhesTransacao.Rows.Add("ID", det.Id);
            dgvDetalhesTransacao.Rows.Add("WFO ID", det.WfoId);
            dgvDetalhesTransacao.Rows.Add("State ID", det.StateId);
            dgvDetalhesTransacao.Rows.Add("Workflow ID", det.WorkflowId);
            dgvDetalhesTransacao.Rows.Add("Person ID", det.PersonId);
            dgvDetalhesTransacao.Rows.Add("Incident ID", det.IncidentId);
            dgvDetalhesTransacao.Rows.Add("Digital Justice ID", det.DigitalJusticeId);
            dgvDetalhesTransacao.Rows.Add("Data da transação", det.DataTransacao.ToString("dd/MM/yyyy HH:mm:ss"));
            dgvDetalhesTransacao.Rows.Add("Data de recolha", det.CollectionDate.ToString("dd/MM/yyyy HH:mm:ss"));
            dgvDetalhesTransacao.Rows.Add("Ficheiro de trabalho", det.CbdWorkFile);
            dgvDetalhesTransacao.Rows.Add("Destino DPS", det.DpsDestinationUrl);
            dgvDetalhesTransacao.Rows.Add("Origem DPS", det.DpsSourceUrl);
            dgvDetalhesTransacao.Rows.Add("Servidor biométrico", det.BiosHost);
            dgvDetalhesTransacao.Rows.Add("Primeiro utilizador manual", det.FirstManualUser);

            dgvWorkflowHistory.Rows.Clear();
            foreach (var ev in det.HistoricoWorkflow)
            {
                dgvWorkflowHistory.Rows.Add(ev.From, ev.To, ev.Event, ev.Operator, ev.Host, ev.DataHora.ToString("dd/MM/yyyy HH:mm:ss"));
            }

            txtTotalElapsed.Text = det.TotalElapsed;
            txtActiveTime.Text = det.ActiveTime;
            txtIdleTime.Text = det.IdleTime;
            txtElapsedCurrentState.Text = det.ElapsedCurrentState;
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
