namespace SibinacDesktop.Forms.Gerenciador.VisualizadorCentral
{
    partial class FormVisualizadorCentral
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblFonte;
        private System.Windows.Forms.ComboBox cboFonte;
        private System.Windows.Forms.Label lblPesquisa;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.SplitContainer splitPrincipal;
        private System.Windows.Forms.DataGridView dgvRegistos;
        private System.Windows.Forms.GroupBox grpDetalhe;
        private System.Windows.Forms.TextBox txtDetalhe;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblFonte = new System.Windows.Forms.Label();
            this.cboFonte = new System.Windows.Forms.ComboBox();
            this.lblPesquisa = new System.Windows.Forms.Label();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.dgvRegistos = new System.Windows.Forms.DataGridView();
            this.grpDetalhe = new System.Windows.Forms.GroupBox();
            this.txtDetalhe = new System.Windows.Forms.TextBox();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTopo.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistos)).BeginInit();
            this.grpDetalhe.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE8A1";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Gerenciador — Visualizador Central";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Pesquisa unificada sobre boletins, pessoas, análises periciais e aquisições ao vivo";

            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(255, 248, 235);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Height = 52;
            this.pnlFiltros.Controls.Add(this.lblFonte);
            this.pnlFiltros.Controls.Add(this.cboFonte);
            this.pnlFiltros.Controls.Add(this.lblPesquisa);
            this.pnlFiltros.Controls.Add(this.txtPesquisa);
            this.pnlFiltros.Controls.Add(this.btnPesquisar);
            this.pnlFiltros.Controls.Add(this.btnExportar);

            this.lblFonte.AutoSize = true;
            this.lblFonte.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblFonte.Location = new System.Drawing.Point(16, 16);
            this.lblFonte.Text = "Fonte:";

            this.cboFonte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFonte.Items.AddRange(new object[] { "Boletins", "Pessoas", "Análises Periciais", "Aquisições ao Vivo" });
            this.cboFonte.Location = new System.Drawing.Point(64, 13);
            this.cboFonte.Size = new System.Drawing.Size(165, 23);

            this.lblPesquisa.AutoSize = true;
            this.lblPesquisa.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblPesquisa.Location = new System.Drawing.Point(246, 16);
            this.lblPesquisa.Text = "Filtro:";

            this.txtPesquisa.Location = new System.Drawing.Point(292, 13);
            this.txtPesquisa.Size = new System.Drawing.Size(300, 23);

            this.btnPesquisar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnPesquisar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnPesquisar.ForeColor = System.Drawing.Color.White;
            this.btnPesquisar.Location = new System.Drawing.Point(604, 10);
            this.btnPesquisar.Size = new System.Drawing.Size(115, 30);
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);

            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.White;
            this.btnExportar.Location = new System.Drawing.Point(729, 10);
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            this.splitPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPrincipal.SplitterDistance = 710;
            this.splitPrincipal.Panel1.Padding = new System.Windows.Forms.Padding(12);
            this.splitPrincipal.Panel1.Controls.Add(this.dgvRegistos);
            this.splitPrincipal.Panel2.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            this.splitPrincipal.Panel2.Controls.Add(this.grpDetalhe);

            this.dgvRegistos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRegistos.SelectionChanged += new System.EventHandler(this.dgvRegistos_SelectionChanged);

            this.grpDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpDetalhe.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDetalhe.Text = "Detalhes do Registo";
            this.grpDetalhe.Controls.Add(this.txtDetalhe);

            this.txtDetalhe.BackColor = System.Drawing.Color.White;
            this.txtDetalhe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDetalhe.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtDetalhe.Multiline = true;
            this.txtDetalhe.ReadOnly = true;
            this.txtDetalhe.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus });
            this.lblStatus.Text = "Pronto.";

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.splitPrincipal);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormVisualizadorCentral";
            this.Text = "SIBINAC — Gerenciador | Visualizador Central";
            this.Load += new System.EventHandler(this.FormVisualizadorCentral_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistos)).EndInit();
            this.grpDetalhe.ResumeLayout(false);
            this.grpDetalhe.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
