namespace SibinacDesktop.Forms.AoVivo.MonitorizacaoTempoReal
{
    partial class FormMonitorizacaoTempoReal
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnSincronizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlEstadoDb;
        private System.Windows.Forms.Label lblEstadoDbTitulo;
        private System.Windows.Forms.Label lblEstadoDbValor;
        private System.Windows.Forms.Panel pnlLatencia;
        private System.Windows.Forms.Label lblLatenciaTitulo;
        private System.Windows.Forms.Label lblLatenciaValor;
        private System.Windows.Forms.Panel pnlFila;
        private System.Windows.Forms.Label lblFilaTitulo;
        private System.Windows.Forms.Label lblFilaValor;
        private System.Windows.Forms.Panel pnlErros;
        private System.Windows.Forms.Label lblErrosTitulo;
        private System.Windows.Forms.Label lblErrosValor;
        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.ListBox lstEventos;
        private System.Windows.Forms.Timer timerMonitor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnSincronizar = new System.Windows.Forms.Button();
            this.flpKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlEstadoDb = new System.Windows.Forms.Panel();
            this.lblEstadoDbTitulo = new System.Windows.Forms.Label();
            this.lblEstadoDbValor = new System.Windows.Forms.Label();
            this.pnlLatencia = new System.Windows.Forms.Panel();
            this.lblLatenciaTitulo = new System.Windows.Forms.Label();
            this.lblLatenciaValor = new System.Windows.Forms.Label();
            this.pnlFila = new System.Windows.Forms.Panel();
            this.lblFilaTitulo = new System.Windows.Forms.Label();
            this.lblFilaValor = new System.Windows.Forms.Label();
            this.pnlErros = new System.Windows.Forms.Panel();
            this.lblErrosTitulo = new System.Windows.Forms.Label();
            this.lblErrosValor = new System.Windows.Forms.Label();
            this.grpLog = new System.Windows.Forms.GroupBox();
            this.lstEventos = new System.Windows.Forms.ListBox();
            this.timerMonitor = new System.Windows.Forms.Timer(this.components);
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlEstadoDb.SuspendLayout();
            this.pnlLatencia.SuspendLayout();
            this.pnlFila.SuspendLayout();
            this.pnlErros.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnPausar);
            this.pnlTopo.Controls.Add(this.btnSincronizar);

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE9D9";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Ao Vivo — Monitorização em Tempo Real";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Telemetria de PostgreSQL, latência de rede, fila offline e eventos da estação (ciclo 5s)";

            this.btnSincronizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSincronizar.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnSincronizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSincronizar.FlatAppearance.BorderSize = 0;
            this.btnSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSincronizar.ForeColor = System.Drawing.Color.White;
            this.btnSincronizar.Location = new System.Drawing.Point(740, 22);
            this.btnSincronizar.Size = new System.Drawing.Size(155, 34);
            this.btnSincronizar.Text = "↻  Sincronizar Agora";
            this.btnSincronizar.UseVisualStyleBackColor = false;
            this.btnSincronizar.Click += new System.EventHandler(this.btnSincronizar_Click);

            this.btnPausar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnPausar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnPausar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPausar.FlatAppearance.BorderSize = 0;
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPausar.ForeColor = System.Drawing.Color.White;
            this.btnPausar.Location = new System.Drawing.Point(905, 22);
            this.btnPausar.Size = new System.Drawing.Size(125, 34);
            this.btnPausar.Text = "⏸  Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);

            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Height = 118;
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Controls.Add(this.pnlEstadoDb);
            this.flpKpis.Controls.Add(this.pnlLatencia);
            this.flpKpis.Controls.Add(this.pnlFila);
            this.flpKpis.Controls.Add(this.pnlErros);

            ConfigurarCardKpi(this.pnlEstadoDb, this.lblEstadoDbTitulo, this.lblEstadoDbValor, "POSTGRESQL CENTRAL", "—", System.Drawing.Color.FromArgb(5, 150, 105));
            ConfigurarCardKpi(this.pnlLatencia, this.lblLatenciaTitulo, this.lblLatenciaValor, "LATÊNCIA DE RESPOSTA", "— ms", System.Drawing.Color.FromArgb(40, 25, 18));
            ConfigurarCardKpi(this.pnlFila, this.lblFilaTitulo, this.lblFilaValor, "ITENS NA FILA OFFLINE", "0", System.Drawing.Color.FromArgb(217, 119, 6));
            ConfigurarCardKpi(this.pnlErros, this.lblErrosTitulo, this.lblErrosValor, "CONFLITOS / ERROS", "0", System.Drawing.Color.FromArgb(200, 60, 60));

            this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLog.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpLog.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpLog.Padding = new System.Windows.Forms.Padding(12);
            this.grpLog.Text = "Eventos de Monitorização em Tempo Real";
            this.grpLog.Controls.Add(this.lstEventos);

            this.lstEventos.BackColor = System.Drawing.Color.FromArgb(24, 15, 11);
            this.lstEventos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstEventos.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstEventos.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);

            this.timerMonitor.Interval = 5000;
            this.timerMonitor.Tick += new System.EventHandler(this.timerMonitor_Tick);

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormMonitorizacaoTempoReal";
            this.Text = "SIBINAC — Ao Vivo | Monitorização em Tempo Real";
            this.Load += new System.EventHandler(this.FormMonitorizacaoTempoReal_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlEstadoDb.ResumeLayout(false);
            this.pnlLatencia.ResumeLayout(false);
            this.pnlFila.ResumeLayout(false);
            this.pnlErros.ResumeLayout(false);
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private static void ConfigurarCardKpi(System.Windows.Forms.Panel card, System.Windows.Forms.Label titulo, System.Windows.Forms.Label valor, string textoTitulo, string textoValor, System.Drawing.Color corValor)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            card.Size = new System.Drawing.Size(235, 86);
            titulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            titulo.ForeColor = System.Drawing.Color.FromArgb(118, 90, 70);
            titulo.Location = new System.Drawing.Point(14, 12);
            titulo.Size = new System.Drawing.Size(208, 18);
            titulo.Text = textoTitulo;
            valor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            valor.ForeColor = corValor;
            valor.Location = new System.Drawing.Point(12, 34);
            valor.Size = new System.Drawing.Size(210, 40);
            valor.Text = textoValor;
            card.Controls.Add(titulo);
            card.Controls.Add(valor);
        }
    }
}
