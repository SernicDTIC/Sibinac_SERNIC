namespace SibinacDesktop.Forms.Gerenciador.ManutencaoDados
{
    partial class FormManutencaoDadosGerenciador
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnTestarLigacao;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.TabControl tabManutencao;
        private System.Windows.Forms.TabPage tabUtilizadores;
        private System.Windows.Forms.DataGridView dgvUtilizadores;
        private System.Windows.Forms.TabPage tabFilaOffline;
        private System.Windows.Forms.Panel pnlFilaAcoes;
        private System.Windows.Forms.Button btnSincronizarFila;
        private System.Windows.Forms.Button btnReagendarItem;
        private System.Windows.Forms.Button btnExportarFila;
        private System.Windows.Forms.DataGridView dgvFilaOffline;
        private System.Windows.Forms.TabPage tabBaseDados;
        private System.Windows.Forms.DataGridView dgvTabelas;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormManutencaoDadosGerenciador));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnTestarLigacao = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.tabManutencao = new System.Windows.Forms.TabControl();
            this.tabUtilizadores = new System.Windows.Forms.TabPage();
            this.dgvUtilizadores = new System.Windows.Forms.DataGridView();
            this.tabFilaOffline = new System.Windows.Forms.TabPage();
            this.dgvFilaOffline = new System.Windows.Forms.DataGridView();
            this.pnlFilaAcoes = new System.Windows.Forms.Panel();
            this.btnSincronizarFila = new System.Windows.Forms.Button();
            this.btnReagendarItem = new System.Windows.Forms.Button();
            this.btnExportarFila = new System.Windows.Forms.Button();
            this.tabBaseDados = new System.Windows.Forms.TabPage();
            this.dgvTabelas = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTopo.SuspendLayout();
            this.tabManutencao.SuspendLayout();
            this.tabUtilizadores.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilizadores)).BeginInit();
            this.tabFilaOffline.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilaOffline)).BeginInit();
            this.pnlFilaAcoes.SuspendLayout();
            this.tabBaseDados.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabelas)).BeginInit();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnTestarLigacao);
            this.pnlTopo.Controls.Add(this.btnAtualizar);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1050, 76);
            this.pnlTopo.TabIndex = 1;
            // 
            // lblIcone
            // 
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(406, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Gerenciador — Manutenção de Dados";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(501, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Administração de utilizadores, integridade PostgreSQL e fila de sincronização off" +
    "line";
            // 
            // btnTestarLigacao
            // 
            this.btnTestarLigacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTestarLigacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnTestarLigacao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestarLigacao.FlatAppearance.BorderSize = 0;
            this.btnTestarLigacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestarLigacao.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnTestarLigacao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnTestarLigacao.Location = new System.Drawing.Point(1590, 22);
            this.btnTestarLigacao.Name = "btnTestarLigacao";
            this.btnTestarLigacao.Size = new System.Drawing.Size(165, 34);
            this.btnTestarLigacao.TabIndex = 3;
            this.btnTestarLigacao.Text = "Testar PostgreSQL";
            this.btnTestarLigacao.UseVisualStyleBackColor = false;
            this.btnTestarLigacao.Click += new System.EventHandler(this.btnTestarLigacao_Click);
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
            this.btnAtualizar.Location = new System.Drawing.Point(1765, 22);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(115, 34);
            this.btnAtualizar.TabIndex = 4;
            this.btnAtualizar.Text = "Atualizar Tudo";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // tabManutencao
            // 
            this.tabManutencao.Controls.Add(this.tabUtilizadores);
            this.tabManutencao.Controls.Add(this.tabFilaOffline);
            this.tabManutencao.Controls.Add(this.tabBaseDados);
            this.tabManutencao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabManutencao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabManutencao.Location = new System.Drawing.Point(0, 76);
            this.tabManutencao.Name = "tabManutencao";
            this.tabManutencao.SelectedIndex = 0;
            this.tabManutencao.Size = new System.Drawing.Size(1050, 552);
            this.tabManutencao.TabIndex = 0;
            // 
            // tabUtilizadores
            // 
            this.tabUtilizadores.Controls.Add(this.dgvUtilizadores);
            this.tabUtilizadores.Location = new System.Drawing.Point(4, 26);
            this.tabUtilizadores.Name = "tabUtilizadores";
            this.tabUtilizadores.Padding = new System.Windows.Forms.Padding(10);
            this.tabUtilizadores.Size = new System.Drawing.Size(1042, 522);
            this.tabUtilizadores.TabIndex = 0;
            this.tabUtilizadores.Text = "Utilizadores";
            // 
            // dgvUtilizadores
            // 
            this.dgvUtilizadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUtilizadores.Location = new System.Drawing.Point(10, 10);
            this.dgvUtilizadores.Name = "dgvUtilizadores";
            this.dgvUtilizadores.Size = new System.Drawing.Size(1022, 502);
            this.dgvUtilizadores.TabIndex = 0;
            // 
            // tabFilaOffline
            // 
            this.tabFilaOffline.Controls.Add(this.dgvFilaOffline);
            this.tabFilaOffline.Controls.Add(this.pnlFilaAcoes);
            this.tabFilaOffline.Location = new System.Drawing.Point(4, 26);
            this.tabFilaOffline.Name = "tabFilaOffline";
            this.tabFilaOffline.Padding = new System.Windows.Forms.Padding(10);
            this.tabFilaOffline.Size = new System.Drawing.Size(1042, 522);
            this.tabFilaOffline.TabIndex = 1;
            this.tabFilaOffline.Text = "Fila Offline & Sync";
            // 
            // dgvFilaOffline
            // 
            this.dgvFilaOffline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFilaOffline.Location = new System.Drawing.Point(10, 56);
            this.dgvFilaOffline.Name = "dgvFilaOffline";
            this.dgvFilaOffline.Size = new System.Drawing.Size(1022, 456);
            this.dgvFilaOffline.TabIndex = 0;
            // 
            // pnlFilaAcoes
            // 
            this.pnlFilaAcoes.Controls.Add(this.btnSincronizarFila);
            this.pnlFilaAcoes.Controls.Add(this.btnReagendarItem);
            this.pnlFilaAcoes.Controls.Add(this.btnExportarFila);
            this.pnlFilaAcoes.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilaAcoes.Location = new System.Drawing.Point(10, 10);
            this.pnlFilaAcoes.Name = "pnlFilaAcoes";
            this.pnlFilaAcoes.Size = new System.Drawing.Size(1022, 46);
            this.pnlFilaAcoes.TabIndex = 1;
            // 
            // btnSincronizarFila
            // 
            this.btnSincronizarFila.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnSincronizarFila.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSincronizarFila.FlatAppearance.BorderSize = 0;
            this.btnSincronizarFila.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizarFila.ForeColor = System.Drawing.Color.White;
            this.btnSincronizarFila.Location = new System.Drawing.Point(0, 4);
            this.btnSincronizarFila.Name = "btnSincronizarFila";
            this.btnSincronizarFila.Size = new System.Drawing.Size(175, 34);
            this.btnSincronizarFila.TabIndex = 0;
            this.btnSincronizarFila.Text = "↻  Sincronizar Agora";
            this.btnSincronizarFila.UseVisualStyleBackColor = false;
            this.btnSincronizarFila.Click += new System.EventHandler(this.btnSincronizarFila_Click);
            // 
            // btnReagendarItem
            // 
            this.btnReagendarItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.btnReagendarItem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReagendarItem.FlatAppearance.BorderSize = 0;
            this.btnReagendarItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReagendarItem.ForeColor = System.Drawing.Color.White;
            this.btnReagendarItem.Location = new System.Drawing.Point(185, 4);
            this.btnReagendarItem.Name = "btnReagendarItem";
            this.btnReagendarItem.Size = new System.Drawing.Size(195, 34);
            this.btnReagendarItem.TabIndex = 1;
            this.btnReagendarItem.Text = "Reagendar Seleccionado";
            this.btnReagendarItem.UseVisualStyleBackColor = false;
            this.btnReagendarItem.Click += new System.EventHandler(this.btnReagendarItem_Click);
            // 
            // btnExportarFila
            // 
            this.btnExportarFila.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnExportarFila.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportarFila.FlatAppearance.BorderSize = 0;
            this.btnExportarFila.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarFila.ForeColor = System.Drawing.Color.White;
            this.btnExportarFila.Location = new System.Drawing.Point(390, 4);
            this.btnExportarFila.Name = "btnExportarFila";
            this.btnExportarFila.Size = new System.Drawing.Size(150, 34);
            this.btnExportarFila.TabIndex = 2;
            this.btnExportarFila.Text = "Exportar CSV";
            this.btnExportarFila.UseVisualStyleBackColor = false;
            this.btnExportarFila.Click += new System.EventHandler(this.btnExportarFila_Click);
            // 
            // tabBaseDados
            // 
            this.tabBaseDados.Controls.Add(this.dgvTabelas);
            this.tabBaseDados.Location = new System.Drawing.Point(4, 26);
            this.tabBaseDados.Name = "tabBaseDados";
            this.tabBaseDados.Padding = new System.Windows.Forms.Padding(10);
            this.tabBaseDados.Size = new System.Drawing.Size(1042, 522);
            this.tabBaseDados.TabIndex = 2;
            this.tabBaseDados.Text = "Tabelas PostgreSQL";
            // 
            // dgvTabelas
            // 
            this.dgvTabelas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTabelas.Location = new System.Drawing.Point(10, 10);
            this.dgvTabelas.Name = "dgvTabelas";
            this.dgvTabelas.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTabelas.Size = new System.Drawing.Size(1022, 502);
            this.dgvTabelas.TabIndex = 0;
            // 
            // statusStrip
            // 
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblStatus});
            this.statusStrip.Location = new System.Drawing.Point(0, 628);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1050, 22);
            this.statusStrip.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(46, 17);
            this.lblStatus.Text = "Pronto.";
            // 
            // FormManutencaoDadosGerenciador
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.tabManutencao);
            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormManutencaoDadosGerenciador";
            this.Text = "SIBINAC — Gerenciador | Manutenção de Dados";
            this.Load += new System.EventHandler(this.FormManutencaoDadosGerenciador_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.tabManutencao.ResumeLayout(false);
            this.tabUtilizadores.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilizadores)).EndInit();
            this.tabFilaOffline.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFilaOffline)).EndInit();
            this.pnlFilaAcoes.ResumeLayout(false);
            this.tabBaseDados.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabelas)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
