using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class DetalhesTransacaoForm
    {
        private System.ComponentModel.IContainer components;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            this.pnlTopo = new Panel();
            this.lblTituloDetalhes = new Label();
            this.tabDetalhes = new TabControl();
            this.tabTransactionDetails = new TabPage();
            this.dgvDetalhesTransacao = new DataGridView();
            this.tabWorkflowHistory = new TabPage();
            this.dgvWorkflowHistory = new DataGridView();
            this.pnlTempos = new Panel();
            this.txtTotalElapsed = new TextBox();
            this.txtActiveTime = new TextBox();
            this.txtIdleTime = new TextBox();
            this.txtElapsedCurrentState = new TextBox();
            this.btnFechar = new Button();
            this.lblTempoTotal = new Label();
            this.lblTempoAtivo = new Label();
            this.lblTempoInativo = new Label();
            this.lblTempoEstadoAtual = new Label();

            this.pnlTopo.SuspendLayout();
            this.tabDetalhes.SuspendLayout();
            this.tabTransactionDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalhesTransacao)).BeginInit();
            this.tabWorkflowHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkflowHistory)).BeginInit();
            this.pnlTempos.SuspendLayout();
            this.SuspendLayout();

            this.pnlTopo.BackColor = Color.FromArgb(24, 34, 56);
            this.pnlTopo.Dock = DockStyle.Top;
            this.pnlTopo.Height = 44;
            this.pnlTopo.Controls.Add(this.lblTituloDetalhes);

            this.lblTituloDetalhes.AutoSize = true;
            this.lblTituloDetalhes.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.lblTituloDetalhes.ForeColor = Color.White;
            this.lblTituloDetalhes.Location = new Point(14, 12);
            this.lblTituloDetalhes.Text = "Detalhes da Transação";

            this.tabDetalhes.Dock = DockStyle.Fill;
            this.tabDetalhes.Controls.Add(this.tabTransactionDetails);
            this.tabDetalhes.Controls.Add(this.tabWorkflowHistory);

            this.tabTransactionDetails.Text = "Dados da transação";
            this.tabTransactionDetails.Controls.Add(this.dgvDetalhesTransacao);

            this.dgvDetalhesTransacao.Dock = DockStyle.Fill;
            this.dgvDetalhesTransacao.AllowUserToAddRows = false;
            this.dgvDetalhesTransacao.ReadOnly = true;
            this.dgvDetalhesTransacao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalhesTransacao.Columns.Add("Name", "Campo");
            this.dgvDetalhesTransacao.Columns.Add("Value", "Valor");

            this.tabWorkflowHistory.Text = "Histórico de fluxo";
            this.tabWorkflowHistory.Controls.Add(this.dgvWorkflowHistory);
            this.tabWorkflowHistory.Controls.Add(this.pnlTempos);

            this.dgvWorkflowHistory.Dock = DockStyle.Fill;
            this.dgvWorkflowHistory.AllowUserToAddRows = false;
            this.dgvWorkflowHistory.ReadOnly = true;
            this.dgvWorkflowHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWorkflowHistory.Columns.Add("From", "Origem");
            this.dgvWorkflowHistory.Columns.Add("To", "Destino");
            this.dgvWorkflowHistory.Columns.Add("Event", "Evento");
            this.dgvWorkflowHistory.Columns.Add("Operator", "Operador");
            this.dgvWorkflowHistory.Columns.Add("Host", "Servidor");
            this.dgvWorkflowHistory.Columns.Add("Date", "Data");

            this.pnlTempos.Dock = DockStyle.Bottom;
            this.pnlTempos.Height = 110;
            this.lblTempoTotal.AutoSize = true;
            this.lblTempoTotal.Location = new Point(12, 12);
            this.lblTempoTotal.Text = "Tempo total";
            this.pnlTempos.Controls.Add(this.lblTempoTotal);
            this.txtTotalElapsed.Location = new Point(150, 10); this.txtTotalElapsed.Size = new Size(180, 22); this.txtTotalElapsed.ReadOnly = true;

            this.lblTempoAtivo.AutoSize = true;
            this.lblTempoAtivo.Location = new Point(12, 38);
            this.lblTempoAtivo.Text = "Tempo ativo";
            this.pnlTempos.Controls.Add(this.lblTempoAtivo);
            this.txtActiveTime.Location = new Point(150, 36); this.txtActiveTime.Size = new Size(180, 22); this.txtActiveTime.ReadOnly = true;

            this.lblTempoInativo.AutoSize = true;
            this.lblTempoInativo.Location = new Point(12, 64);
            this.lblTempoInativo.Text = "Tempo inativo";
            this.pnlTempos.Controls.Add(this.lblTempoInativo);
            this.txtIdleTime.Location = new Point(150, 62); this.txtIdleTime.Size = new Size(180, 22); this.txtIdleTime.ReadOnly = true;

            this.lblTempoEstadoAtual.AutoSize = true;
            this.lblTempoEstadoAtual.Location = new Point(360, 12);
            this.lblTempoEstadoAtual.Text = "Tempo no estado atual";
            this.pnlTempos.Controls.Add(this.lblTempoEstadoAtual);
            this.txtElapsedCurrentState.Location = new Point(505, 10); this.txtElapsedCurrentState.Size = new Size(180, 22); this.txtElapsedCurrentState.ReadOnly = true;

            this.btnFechar.Location = new Point(880, 72);
            this.btnFechar.Size = new Size(95, 28);
            this.btnFechar.Text = "OK";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.pnlTempos.Controls.Add(this.txtTotalElapsed);
            this.pnlTempos.Controls.Add(this.txtActiveTime);
            this.pnlTempos.Controls.Add(this.txtIdleTime);
            this.pnlTempos.Controls.Add(this.txtElapsedCurrentState);
            this.pnlTempos.Controls.Add(this.btnFechar);

            this.ClientSize = new Size(1000, 650);
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.MinimumSize = new Size(820, 560);
            this.Name = "DetalhesTransacaoForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Controls.Add(this.tabDetalhes);
            this.Controls.Add(this.pnlTopo);
            this.Text = "SIBINAC — Detalhes da Transação e Workflow";

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.tabDetalhes.ResumeLayout(false);
            this.tabTransactionDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalhesTransacao)).EndInit();
            this.tabWorkflowHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkflowHistory)).EndInit();
            this.pnlTempos.ResumeLayout(false);
            this.Load += new System.EventHandler(this.DetalhesTransacaoForm_Load);
            this.ResumeLayout(false);
        }

        private Panel pnlTopo;
        private Label lblTituloDetalhes;
        private TabControl tabDetalhes;
        private TabPage tabTransactionDetails;
        private DataGridView dgvDetalhesTransacao;
        private TabPage tabWorkflowHistory;
        private DataGridView dgvWorkflowHistory;
        private Panel pnlTempos;
        private TextBox txtTotalElapsed;
        private TextBox txtActiveTime;
        private TextBox txtIdleTime;
        private TextBox txtElapsedCurrentState;
        private Button btnFechar;
        private Label lblTempoTotal;
        private Label lblTempoAtivo;
        private Label lblTempoInativo;
        private Label lblTempoEstadoAtual;
    }
}
