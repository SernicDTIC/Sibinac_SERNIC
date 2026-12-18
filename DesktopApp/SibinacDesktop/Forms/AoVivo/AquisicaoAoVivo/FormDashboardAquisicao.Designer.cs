namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormDashboardAquisicao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDashboardAquisicao));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblBadgeRede = new System.Windows.Forms.Label();
            this.lblUnidade = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnConfigUnidade = new System.Windows.Forms.Button();
            this.btnEditor = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnSincronizar = new System.Windows.Forms.Button();
            this.btnRegistos = new System.Windows.Forms.Button();
            this.btnNovaAquisicao = new System.Windows.Forms.Button();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.dgvRecentes = new System.Windows.Forms.DataGridView();
            this.flpKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.lblKpiTotal = new System.Windows.Forms.Label();
            this.lblKpiHoje = new System.Windows.Forms.Label();
            this.lblKpiPendentes = new System.Windows.Forms.Label();
            this.lblKpiQualidade = new System.Windows.Forms.Label();
            this.pnlTopo.SuspendLayout();
            this.pnlMenu.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).BeginInit();
            this.flpKpis.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblBadgeRede);
            this.pnlTopo.Controls.Add(this.lblUnidade);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1200, 62);
            this.pnlTopo.TabIndex = 2;
            // 
            // lblBadgeRede
            // 
            this.lblBadgeRede.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadgeRede.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblBadgeRede.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblBadgeRede.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblBadgeRede.Location = new System.Drawing.Point(1010, 17);
            this.lblBadgeRede.Name = "lblBadgeRede";
            this.lblBadgeRede.Size = new System.Drawing.Size(172, 26);
            this.lblBadgeRede.TabIndex = 0;
            this.lblBadgeRede.Text = "BD • Pronta";
            this.lblBadgeRede.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUnidade
            // 
            this.lblUnidade.AutoSize = true;
            this.lblUnidade.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.lblUnidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(222)))), ((int)(((byte)(206)))));
            this.lblUnidade.Location = new System.Drawing.Point(19, 34);
            this.lblUnidade.Name = "lblUnidade";
            this.lblUnidade.Size = new System.Drawing.Size(234, 15);
            this.lblUnidade.TabIndex = 1;
            this.lblUnidade.Text = "Unidade: DIRP • Scanner: IDEMIA Live-Scan";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(18, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(404, 25);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "SIBINAC | SERNIC — Aquisição ao Vivo (DIRP)";
            // 
            // pnlFilete
            // 
            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Location = new System.Drawing.Point(0, 59);
            this.pnlFilete.Name = "pnlFilete";
            this.pnlFilete.Size = new System.Drawing.Size(1200, 3);
            this.pnlFilete.TabIndex = 3;
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(34)))), ((int)(((byte)(24)))));
            this.pnlMenu.Controls.Add(this.btnConfigUnidade);
            this.pnlMenu.Controls.Add(this.btnEditor);
            this.pnlMenu.Controls.Add(this.btnImprimir);
            this.pnlMenu.Controls.Add(this.btnSincronizar);
            this.pnlMenu.Controls.Add(this.btnRegistos);
            this.pnlMenu.Controls.Add(this.btnNovaAquisicao);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 62);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Padding = new System.Windows.Forms.Padding(12, 18, 12, 12);
            this.pnlMenu.Size = new System.Drawing.Size(244, 638);
            this.pnlMenu.TabIndex = 1;
            // 
            // btnConfigUnidade
            // 
            this.btnConfigUnidade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnConfigUnidade.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnConfigUnidade.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(72)))), ((int)(((byte)(56)))));
            this.btnConfigUnidade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfigUnidade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnConfigUnidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.btnConfigUnidade.Location = new System.Drawing.Point(12, 212);
            this.btnConfigUnidade.Name = "btnConfigUnidade";
            this.btnConfigUnidade.Size = new System.Drawing.Size(220, 38);
            this.btnConfigUnidade.TabIndex = 0;
            this.btnConfigUnidade.Text = "Configurar Unidade";
            this.btnConfigUnidade.UseVisualStyleBackColor = false;
            this.btnConfigUnidade.Click += new System.EventHandler(this.btnConfigUnidade_Click);
            // 
            // btnEditor
            // 
            this.btnEditor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnEditor.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnEditor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(72)))), ((int)(((byte)(56)))));
            this.btnEditor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditor.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnEditor.ForeColor = System.Drawing.Color.White;
            this.btnEditor.Location = new System.Drawing.Point(12, 174);
            this.btnEditor.Name = "btnEditor";
            this.btnEditor.Size = new System.Drawing.Size(220, 38);
            this.btnEditor.TabIndex = 1;
            this.btnEditor.Text = "Editor de Imagem";
            this.btnEditor.UseVisualStyleBackColor = false;
            this.btnEditor.Click += new System.EventHandler(this.btnEditor_Click);
            // 
            // btnImprimir
            // 
            this.btnImprimir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnImprimir.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnImprimir.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(72)))), ((int)(((byte)(56)))));
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(12, 136);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(220, 38);
            this.btnImprimir.TabIndex = 2;
            this.btnImprimir.Text = "Imprimir Boletim (2 págs)";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // btnSincronizar
            // 
            this.btnSincronizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnSincronizar.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnSincronizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(72)))), ((int)(((byte)(56)))));
            this.btnSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnSincronizar.ForeColor = System.Drawing.Color.White;
            this.btnSincronizar.Location = new System.Drawing.Point(12, 98);
            this.btnSincronizar.Name = "btnSincronizar";
            this.btnSincronizar.Size = new System.Drawing.Size(220, 38);
            this.btnSincronizar.TabIndex = 3;
            this.btnSincronizar.Text = "Sincronizar Pendentes";
            this.btnSincronizar.UseVisualStyleBackColor = false;
            this.btnSincronizar.Click += new System.EventHandler(this.btnSincronizar_Click);
            // 
            // btnRegistos
            // 
            this.btnRegistos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnRegistos.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnRegistos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(72)))), ((int)(((byte)(56)))));
            this.btnRegistos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRegistos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnRegistos.Location = new System.Drawing.Point(12, 60);
            this.btnRegistos.Name = "btnRegistos";
            this.btnRegistos.Size = new System.Drawing.Size(220, 38);
            this.btnRegistos.TabIndex = 4;
            this.btnRegistos.Text = "Registos Capturados";
            this.btnRegistos.UseVisualStyleBackColor = false;
            this.btnRegistos.Click += new System.EventHandler(this.btnRegistos_Click);
            // 
            // btnNovaAquisicao
            // 
            this.btnNovaAquisicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnNovaAquisicao.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnNovaAquisicao.FlatAppearance.BorderSize = 0;
            this.btnNovaAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaAquisicao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNovaAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnNovaAquisicao.Location = new System.Drawing.Point(12, 18);
            this.btnNovaAquisicao.Name = "btnNovaAquisicao";
            this.btnNovaAquisicao.Size = new System.Drawing.Size(220, 42);
            this.btnNovaAquisicao.TabIndex = 5;
            this.btnNovaAquisicao.Text = "Nova Aquisição";
            this.btnNovaAquisicao.UseVisualStyleBackColor = false;
            this.btnNovaAquisicao.Click += new System.EventHandler(this.btnNovaAquisicao_Click);
            // 
            // pnlConteudo
            // 
            this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlConteudo.Controls.Add(this.dgvRecentes);
            this.pnlConteudo.Controls.Add(this.flpKpis);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(244, 62);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Padding = new System.Windows.Forms.Padding(16);
            this.pnlConteudo.Size = new System.Drawing.Size(956, 638);
            this.pnlConteudo.TabIndex = 0;
            // 
            // dgvRecentes
            // 
            this.dgvRecentes.AllowUserToAddRows = false;
            this.dgvRecentes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecentes.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecentes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecentes.Location = new System.Drawing.Point(16, 120);
            this.dgvRecentes.Name = "dgvRecentes";
            this.dgvRecentes.ReadOnly = true;
            this.dgvRecentes.RowHeadersVisible = false;
            this.dgvRecentes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecentes.Size = new System.Drawing.Size(924, 502);
            this.dgvRecentes.TabIndex = 0;
            // 
            // flpKpis
            // 
            this.flpKpis.Controls.Add(this.lblKpiTotal);
            this.flpKpis.Controls.Add(this.lblKpiHoje);
            this.flpKpis.Controls.Add(this.lblKpiPendentes);
            this.flpKpis.Controls.Add(this.lblKpiQualidade);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(16, 16);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Size = new System.Drawing.Size(924, 104);
            this.flpKpis.TabIndex = 1;
            // 
            // lblKpiTotal
            // 
            this.lblKpiTotal.BackColor = System.Drawing.Color.White;
            this.lblKpiTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKpiTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiTotal.Location = new System.Drawing.Point(0, 0);
            this.lblKpiTotal.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.lblKpiTotal.Name = "lblKpiTotal";
            this.lblKpiTotal.Size = new System.Drawing.Size(218, 84);
            this.lblKpiTotal.TabIndex = 0;
            this.lblKpiTotal.Text = "Total Capturados\r\n0";
            this.lblKpiTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiHoje
            // 
            this.lblKpiHoje.BackColor = System.Drawing.Color.White;
            this.lblKpiHoje.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiHoje.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKpiHoje.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblKpiHoje.Location = new System.Drawing.Point(230, 0);
            this.lblKpiHoje.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.lblKpiHoje.Name = "lblKpiHoje";
            this.lblKpiHoje.Size = new System.Drawing.Size(218, 84);
            this.lblKpiHoje.TabIndex = 1;
            this.lblKpiHoje.Text = "Capturados Hoje\r\n0";
            this.lblKpiHoje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiPendentes
            // 
            this.lblKpiPendentes.BackColor = System.Drawing.Color.White;
            this.lblKpiPendentes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiPendentes.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKpiPendentes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblKpiPendentes.Location = new System.Drawing.Point(460, 0);
            this.lblKpiPendentes.Margin = new System.Windows.Forms.Padding(0, 0, 12, 8);
            this.lblKpiPendentes.Name = "lblKpiPendentes";
            this.lblKpiPendentes.Size = new System.Drawing.Size(218, 84);
            this.lblKpiPendentes.TabIndex = 2;
            this.lblKpiPendentes.Text = "Pendentes Sync\r\n0";
            this.lblKpiPendentes.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKpiQualidade
            // 
            this.lblKpiQualidade.BackColor = System.Drawing.Color.White;
            this.lblKpiQualidade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblKpiQualidade.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKpiQualidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiQualidade.Location = new System.Drawing.Point(690, 0);
            this.lblKpiQualidade.Margin = new System.Windows.Forms.Padding(0, 0, 0, 8);
            this.lblKpiQualidade.Name = "lblKpiQualidade";
            this.lblKpiQualidade.Size = new System.Drawing.Size(218, 84);
            this.lblKpiQualidade.TabIndex = 3;
            this.lblKpiQualidade.Text = "Qualidade Média\r\n0%";
            this.lblKpiQualidade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FormDashboardAquisicao
            // 
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.pnlMenu);
            this.Controls.Add(this.pnlTopo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(960, 580);
            this.Name = "FormDashboardAquisicao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIBINAC | SERNIC — Dashboard de Aquisição ao Vivo";
            this.Load += new System.EventHandler(this.FormDashboardAquisicao_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlMenu.ResumeLayout(false);
            this.pnlConteudo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).EndInit();
            this.flpKpis.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblUnidade;
        private System.Windows.Forms.Label lblBadgeRede;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnNovaAquisicao;
        private System.Windows.Forms.Button btnRegistos;
        private System.Windows.Forms.Button btnSincronizar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnEditor;
        private System.Windows.Forms.Button btnConfigUnidade;
        private System.Windows.Forms.Panel pnlConteudo;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Label lblKpiTotal;
        private System.Windows.Forms.Label lblKpiHoje;
        private System.Windows.Forms.Label lblKpiPendentes;
        private System.Windows.Forms.Label lblKpiQualidade;
        private System.Windows.Forms.DataGridView dgvRecentes;
    }
}
