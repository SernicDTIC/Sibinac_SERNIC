namespace SibinacDesktop.Forms.Latente.PaginaPrincipal
{
    partial class FormPaginaPrincipalLatente
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiTotal;
        private System.Windows.Forms.Label lblKpiTotalTitulo;
        private System.Windows.Forms.Label lblKpiTotalValor;
        private System.Windows.Forms.Panel pnlKpiZonas;
        private System.Windows.Forms.Label lblKpiZonasTitulo;
        private System.Windows.Forms.Label lblKpiZonasValor;
        private System.Windows.Forms.Panel pnlKpiOffline;
        private System.Windows.Forms.Label lblKpiOfflineTitulo;
        private System.Windows.Forms.Label lblKpiOfflineValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnNovaAquisicao;
        private System.Windows.Forms.Button btnManutencao;
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.GroupBox grpRecentes;
        private System.Windows.Forms.DataGridView dgvRecentes;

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
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.flpKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKpiTotal = new System.Windows.Forms.Panel();
            this.lblKpiTotalTitulo = new System.Windows.Forms.Label();
            this.lblKpiTotalValor = new System.Windows.Forms.Label();
            this.pnlKpiZonas = new System.Windows.Forms.Panel();
            this.lblKpiZonasTitulo = new System.Windows.Forms.Label();
            this.lblKpiZonasValor = new System.Windows.Forms.Label();
            this.pnlKpiOffline = new System.Windows.Forms.Panel();
            this.lblKpiOfflineTitulo = new System.Windows.Forms.Label();
            this.lblKpiOfflineValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNovaAquisicao = new System.Windows.Forms.Button();
            this.btnManutencao = new System.Windows.Forms.Button();
            this.btnComparar = new System.Windows.Forms.Button();
            this.grpRecentes = new System.Windows.Forms.GroupBox();
            this.dgvRecentes = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiTotal.SuspendLayout();
            this.pnlKpiZonas.SuspendLayout();
            this.pnlKpiOffline.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpRecentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnAtualizar);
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
            this.lblIcone.Text = "\uE928";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(284, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Latente — Página Principal";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(492, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Centro de captura de boletins, gestão de impressões latentes e comparação 1:1";
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(915, 22);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(115, 34);
            this.btnAtualizar.TabIndex = 3;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // flpKpis
            // 
            this.flpKpis.Controls.Add(this.pnlKpiTotal);
            this.flpKpis.Controls.Add(this.pnlKpiZonas);
            this.flpKpis.Controls.Add(this.pnlKpiOffline);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(0, 76);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Size = new System.Drawing.Size(1050, 118);
            this.flpKpis.TabIndex = 1;
            // 
            // pnlKpiTotal
            // 
            this.pnlKpiTotal.BackColor = System.Drawing.Color.White;
            this.pnlKpiTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalTitulo);
            this.pnlKpiTotal.Controls.Add(this.lblKpiTotalValor);
            this.pnlKpiTotal.Location = new System.Drawing.Point(18, 16);
            this.pnlKpiTotal.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiTotal.Name = "pnlKpiTotal";
            this.pnlKpiTotal.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiTotal.TabIndex = 0;
            // 
            // lblKpiTotalTitulo
            // 
            this.lblKpiTotalTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotalTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiTotalTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiTotalTitulo.Name = "lblKpiTotalTitulo";
            this.lblKpiTotalTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiTotalTitulo.TabIndex = 0;
            this.lblKpiTotalTitulo.Text = "BOLETINS SUBMETIDOS";
            // 
            // lblKpiTotalValor
            // 
            this.lblKpiTotalValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotalValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblKpiTotalValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiTotalValor.Name = "lblKpiTotalValor";
            this.lblKpiTotalValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiTotalValor.TabIndex = 1;
            this.lblKpiTotalValor.Text = "—";
            // 
            // pnlKpiZonas
            // 
            this.pnlKpiZonas.BackColor = System.Drawing.Color.White;
            this.pnlKpiZonas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiZonas.Controls.Add(this.lblKpiZonasTitulo);
            this.pnlKpiZonas.Controls.Add(this.lblKpiZonasValor);
            this.pnlKpiZonas.Location = new System.Drawing.Point(292, 16);
            this.pnlKpiZonas.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiZonas.Name = "pnlKpiZonas";
            this.pnlKpiZonas.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiZonas.TabIndex = 1;
            // 
            // lblKpiZonasTitulo
            // 
            this.lblKpiZonasTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiZonasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiZonasTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiZonasTitulo.Name = "lblKpiZonasTitulo";
            this.lblKpiZonasTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiZonasTitulo.TabIndex = 0;
            this.lblKpiZonasTitulo.Text = "ZONAS / IMPRESSÕES";
            // 
            // lblKpiZonasValor
            // 
            this.lblKpiZonasValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiZonasValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiZonasValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiZonasValor.Name = "lblKpiZonasValor";
            this.lblKpiZonasValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiZonasValor.TabIndex = 1;
            this.lblKpiZonasValor.Text = "—";
            // 
            // pnlKpiOffline
            // 
            this.pnlKpiOffline.BackColor = System.Drawing.Color.White;
            this.pnlKpiOffline.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiOffline.Controls.Add(this.lblKpiOfflineTitulo);
            this.pnlKpiOffline.Controls.Add(this.lblKpiOfflineValor);
            this.pnlKpiOffline.Location = new System.Drawing.Point(566, 16);
            this.pnlKpiOffline.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiOffline.Name = "pnlKpiOffline";
            this.pnlKpiOffline.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiOffline.TabIndex = 2;
            // 
            // lblKpiOfflineTitulo
            // 
            this.lblKpiOfflineTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiOfflineTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiOfflineTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiOfflineTitulo.Name = "lblKpiOfflineTitulo";
            this.lblKpiOfflineTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiOfflineTitulo.TabIndex = 0;
            this.lblKpiOfflineTitulo.Text = "BOLETINS NA FILA OFFLINE";
            // 
            // lblKpiOfflineValor
            // 
            this.lblKpiOfflineValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiOfflineValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblKpiOfflineValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiOfflineValor.Name = "lblKpiOfflineValor";
            this.lblKpiOfflineValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiOfflineValor.TabIndex = 1;
            this.lblKpiOfflineValor.Text = "0";
            // 
            // flpAtalhos
            // 
            this.flpAtalhos.Controls.Add(this.btnNovaAquisicao);
            this.flpAtalhos.Controls.Add(this.btnManutencao);
            this.flpAtalhos.Controls.Add(this.btnComparar);
            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Location = new System.Drawing.Point(0, 194);
            this.flpAtalhos.Name = "flpAtalhos";
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Size = new System.Drawing.Size(1050, 66);
            this.flpAtalhos.TabIndex = 2;
            // 
            // btnNovaAquisicao
            // 
            this.btnNovaAquisicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnNovaAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaAquisicao.FlatAppearance.BorderSize = 0;
            this.btnNovaAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaAquisicao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNovaAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnNovaAquisicao.Location = new System.Drawing.Point(18, 6);
            this.btnNovaAquisicao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnNovaAquisicao.Name = "btnNovaAquisicao";
            this.btnNovaAquisicao.Size = new System.Drawing.Size(230, 44);
            this.btnNovaAquisicao.TabIndex = 0;
            this.btnNovaAquisicao.Text = "\uE896   Aquisição de Boletim";
            this.btnNovaAquisicao.UseVisualStyleBackColor = false;
            this.btnNovaAquisicao.Click += new System.EventHandler(this.btnNovaAquisicao_Click);
            // 
            // btnManutencao
            // 
            this.btnManutencao.BackColor = System.Drawing.Color.White;
            this.btnManutencao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManutencao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnManutencao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManutencao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnManutencao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnManutencao.Location = new System.Drawing.Point(260, 6);
            this.btnManutencao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnManutencao.Name = "btnManutencao";
            this.btnManutencao.Size = new System.Drawing.Size(230, 44);
            this.btnManutencao.TabIndex = 1;
            this.btnManutencao.Text = "\uE90F   Manutenção de Dados";
            this.btnManutencao.UseVisualStyleBackColor = false;
            this.btnManutencao.Click += new System.EventHandler(this.btnManutencao_Click);
            // 
            // btnComparar
            // 
            this.btnComparar.BackColor = System.Drawing.Color.White;
            this.btnComparar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComparar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnComparar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComparar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnComparar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnComparar.Location = new System.Drawing.Point(502, 6);
            this.btnComparar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnComparar.Name = "btnComparar";
            this.btnComparar.Size = new System.Drawing.Size(230, 44);
            this.btnComparar.TabIndex = 2;
            this.btnComparar.Text = "\uE8C8   Comparar Registo";
            this.btnComparar.UseVisualStyleBackColor = false;
            this.btnComparar.Click += new System.EventHandler(this.btnComparar_Click);
            // 
            // grpRecentes
            // 
            this.grpRecentes.Controls.Add(this.dgvRecentes);
            this.grpRecentes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRecentes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecentes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.grpRecentes.Location = new System.Drawing.Point(0, 260);
            this.grpRecentes.Name = "grpRecentes";
            this.grpRecentes.Padding = new System.Windows.Forms.Padding(12);
            this.grpRecentes.Size = new System.Drawing.Size(1050, 390);
            this.grpRecentes.TabIndex = 3;
            this.grpRecentes.TabStop = false;
            this.grpRecentes.Text = "Últimos Boletins Registados";
            // 
            // dgvRecentes
            // 
            this.dgvRecentes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentes.Location = new System.Drawing.Point(12, 30);
            this.dgvRecentes.Name = "dgvRecentes";
            this.dgvRecentes.Size = new System.Drawing.Size(1026, 348);
            this.dgvRecentes.TabIndex = 0;
            // 
            // FormPaginaPrincipalLatente
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpRecentes);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalLatente";
            this.Text = "SIBINAC — Latente | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalLatente_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiTotal.ResumeLayout(false);
            this.pnlKpiZonas.ResumeLayout(false);
            this.pnlKpiOffline.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpRecentes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
