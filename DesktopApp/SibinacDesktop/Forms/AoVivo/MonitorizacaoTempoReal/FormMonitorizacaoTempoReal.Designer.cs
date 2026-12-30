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
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMonitorizacaoTempoReal));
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
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnPausar);
            this.pnlTopo.Controls.Add(this.btnSincronizar);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1050, 76);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblIcone
            // 
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(439, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Ao Vivo — Monitorização em Tempo Real";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(507, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Telemetria de PostgreSQL, latência de rede, fila offline e eventos da estação (ci" +
    "clo 5s)";
            // 
            // btnPausar
            // 
            this.btnPausar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPausar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnPausar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPausar.FlatAppearance.BorderSize = 0;
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPausar.ForeColor = System.Drawing.Color.White;
            this.btnPausar.Location = new System.Drawing.Point(905, 22);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(125, 34);
            this.btnPausar.TabIndex = 4;
            this.btnPausar.Text = "⏸  Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // btnSincronizar
            // 
            this.btnSincronizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSincronizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnSincronizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSincronizar.FlatAppearance.BorderSize = 0;
            this.btnSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSincronizar.ForeColor = System.Drawing.Color.White;
            this.btnSincronizar.Location = new System.Drawing.Point(740, 22);
            this.btnSincronizar.Name = "btnSincronizar";
            this.btnSincronizar.Size = new System.Drawing.Size(155, 34);
            this.btnSincronizar.TabIndex = 3;
            this.btnSincronizar.Text = "↻  Sincronizar Agora";
            this.btnSincronizar.UseVisualStyleBackColor = false;
            this.btnSincronizar.Click += new System.EventHandler(this.btnSincronizar_Click);
            // 
            // flpKpis
            // 
            this.flpKpis.Controls.Add(this.pnlEstadoDb);
            this.flpKpis.Controls.Add(this.pnlLatencia);
            this.flpKpis.Controls.Add(this.pnlFila);
            this.flpKpis.Controls.Add(this.pnlErros);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(0, 76);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Size = new System.Drawing.Size(1050, 118);
            this.flpKpis.TabIndex = 1;
            // 
            // pnlEstadoDb
            // 
            this.pnlEstadoDb.BackColor = System.Drawing.Color.White;
            this.pnlEstadoDb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEstadoDb.Controls.Add(this.lblEstadoDbTitulo);
            this.pnlEstadoDb.Controls.Add(this.lblEstadoDbValor);
            this.pnlEstadoDb.Location = new System.Drawing.Point(18, 16);
            this.pnlEstadoDb.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlEstadoDb.Name = "pnlEstadoDb";
            this.pnlEstadoDb.Size = new System.Drawing.Size(235, 86);
            this.pnlEstadoDb.TabIndex = 0;
            // 
            // lblEstadoDbTitulo
            // 
            this.lblEstadoDbTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblEstadoDbTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEstadoDbTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblEstadoDbTitulo.Name = "lblEstadoDbTitulo";
            this.lblEstadoDbTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblEstadoDbTitulo.TabIndex = 0;
            this.lblEstadoDbTitulo.Text = "POSTGRESQL CENTRAL";
            // 
            // lblEstadoDbValor
            // 
            this.lblEstadoDbValor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblEstadoDbValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblEstadoDbValor.Location = new System.Drawing.Point(12, 34);
            this.lblEstadoDbValor.Name = "lblEstadoDbValor";
            this.lblEstadoDbValor.Size = new System.Drawing.Size(210, 40);
            this.lblEstadoDbValor.TabIndex = 1;
            this.lblEstadoDbValor.Text = "—";
            // 
            // pnlLatencia
            // 
            this.pnlLatencia.BackColor = System.Drawing.Color.White;
            this.pnlLatencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLatencia.Controls.Add(this.lblLatenciaTitulo);
            this.pnlLatencia.Controls.Add(this.lblLatenciaValor);
            this.pnlLatencia.Location = new System.Drawing.Point(267, 16);
            this.pnlLatencia.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlLatencia.Name = "pnlLatencia";
            this.pnlLatencia.Size = new System.Drawing.Size(235, 86);
            this.pnlLatencia.TabIndex = 1;
            // 
            // lblLatenciaTitulo
            // 
            this.lblLatenciaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblLatenciaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblLatenciaTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblLatenciaTitulo.Name = "lblLatenciaTitulo";
            this.lblLatenciaTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblLatenciaTitulo.TabIndex = 0;
            this.lblLatenciaTitulo.Text = "LATÊNCIA DE RESPOSTA";
            // 
            // lblLatenciaValor
            // 
            this.lblLatenciaValor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblLatenciaValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblLatenciaValor.Location = new System.Drawing.Point(12, 34);
            this.lblLatenciaValor.Name = "lblLatenciaValor";
            this.lblLatenciaValor.Size = new System.Drawing.Size(210, 40);
            this.lblLatenciaValor.TabIndex = 1;
            this.lblLatenciaValor.Text = "— ms";
            // 
            // pnlFila
            // 
            this.pnlFila.BackColor = System.Drawing.Color.White;
            this.pnlFila.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFila.Controls.Add(this.lblFilaTitulo);
            this.pnlFila.Controls.Add(this.lblFilaValor);
            this.pnlFila.Location = new System.Drawing.Point(516, 16);
            this.pnlFila.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlFila.Name = "pnlFila";
            this.pnlFila.Size = new System.Drawing.Size(235, 86);
            this.pnlFila.TabIndex = 2;
            // 
            // lblFilaTitulo
            // 
            this.lblFilaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblFilaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblFilaTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblFilaTitulo.Name = "lblFilaTitulo";
            this.lblFilaTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblFilaTitulo.TabIndex = 0;
            this.lblFilaTitulo.Text = "ITENS NA FILA OFFLINE";
            // 
            // lblFilaValor
            // 
            this.lblFilaValor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblFilaValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblFilaValor.Location = new System.Drawing.Point(12, 34);
            this.lblFilaValor.Name = "lblFilaValor";
            this.lblFilaValor.Size = new System.Drawing.Size(210, 40);
            this.lblFilaValor.TabIndex = 1;
            this.lblFilaValor.Text = "0";
            // 
            // pnlErros
            // 
            this.pnlErros.BackColor = System.Drawing.Color.White;
            this.pnlErros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlErros.Controls.Add(this.lblErrosTitulo);
            this.pnlErros.Controls.Add(this.lblErrosValor);
            this.pnlErros.Location = new System.Drawing.Point(765, 16);
            this.pnlErros.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlErros.Name = "pnlErros";
            this.pnlErros.Size = new System.Drawing.Size(235, 86);
            this.pnlErros.TabIndex = 3;
            // 
            // lblErrosTitulo
            // 
            this.lblErrosTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblErrosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblErrosTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblErrosTitulo.Name = "lblErrosTitulo";
            this.lblErrosTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblErrosTitulo.TabIndex = 0;
            this.lblErrosTitulo.Text = "CONFLITOS / ERROS";
            // 
            // lblErrosValor
            // 
            this.lblErrosValor.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblErrosValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblErrosValor.Location = new System.Drawing.Point(12, 34);
            this.lblErrosValor.Name = "lblErrosValor";
            this.lblErrosValor.Size = new System.Drawing.Size(210, 40);
            this.lblErrosValor.TabIndex = 1;
            this.lblErrosValor.Text = "0";
            // 
            // grpLog
            // 
            this.grpLog.Controls.Add(this.lstEventos);
            this.grpLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLog.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpLog.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.grpLog.Location = new System.Drawing.Point(0, 194);
            this.grpLog.Name = "grpLog";
            this.grpLog.Padding = new System.Windows.Forms.Padding(12);
            this.grpLog.Size = new System.Drawing.Size(1050, 456);
            this.grpLog.TabIndex = 2;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Eventos de Monitorização em Tempo Real";
            // 
            // lstEventos
            // 
            this.lstEventos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this.lstEventos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstEventos.Font = new System.Drawing.Font("Consolas", 9.5F);
            this.lstEventos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lstEventos.ItemHeight = 15;
            this.lstEventos.Location = new System.Drawing.Point(12, 30);
            this.lstEventos.Name = "lstEventos";
            this.lstEventos.Size = new System.Drawing.Size(1026, 414);
            this.lstEventos.TabIndex = 0;
            // 
            // timerMonitor
            // 
            this.timerMonitor.Interval = 5000;
            this.timerMonitor.Tick += new System.EventHandler(this.timerMonitor_Tick);
            // 
            // FormMonitorizacaoTempoReal
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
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

        #endregion
    }
}
