namespace SibinacDesktop.Forms.Latente.ManutencaoDados
{
    partial class FormManutencaoDadosLatente
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblFiltro;
        private System.Windows.Forms.TextBox txtFiltro;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.TabControl tabDados;
        private System.Windows.Forms.TabPage tabBoletins;
        private System.Windows.Forms.DataGridView dgvBoletins;
        private System.Windows.Forms.TabPage tabZonas;
        private System.Windows.Forms.DataGridView dgvZonas;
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
            this.lblFiltro = new System.Windows.Forms.Label();
            this.txtFiltro = new System.Windows.Forms.TextBox();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.tabDados = new System.Windows.Forms.TabControl();
            this.tabBoletins = new System.Windows.Forms.TabPage();
            this.dgvBoletins = new System.Windows.Forms.DataGridView();
            this.tabZonas = new System.Windows.Forms.TabPage();
            this.dgvZonas = new System.Windows.Forms.DataGridView();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlTopo.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.tabDados.SuspendLayout();
            this.tabBoletins.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoletins)).BeginInit();
            this.tabZonas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvZonas)).BeginInit();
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
            this.lblIcone.Text = "\uE90F";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Latente — Manutenção de Dados";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Gestão de boletins decadactilares, zonas segmentadas e exportação";

            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(255, 248, 235);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Height = 52;
            this.pnlFiltros.Controls.Add(this.lblFiltro);
            this.pnlFiltros.Controls.Add(this.txtFiltro);
            this.pnlFiltros.Controls.Add(this.btnAtualizar);
            this.pnlFiltros.Controls.Add(this.btnExportar);

            this.lblFiltro.AutoSize = true;
            this.lblFiltro.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltro.Location = new System.Drawing.Point(16, 16);
            this.lblFiltro.Text = "Pesquisar:";
            this.txtFiltro.Location = new System.Drawing.Point(90, 13);
            this.txtFiltro.Size = new System.Drawing.Size(340, 23);
            this.txtFiltro.TextChanged += new System.EventHandler(this.txtFiltro_TextChanged);

            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(445, 10);
            this.btnAtualizar.Size = new System.Drawing.Size(120, 30);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.White;
            this.btnExportar.Location = new System.Drawing.Point(575, 10);
            this.btnExportar.Size = new System.Drawing.Size(130, 30);
            this.btnExportar.Text = "Exportar CSV";
            this.btnExportar.UseVisualStyleBackColor = false;
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            this.tabDados.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDados.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabDados.Controls.Add(this.tabBoletins);
            this.tabDados.Controls.Add(this.tabZonas);

            this.tabBoletins.Text = "Boletins";
            this.tabBoletins.Padding = new System.Windows.Forms.Padding(10);
            this.tabBoletins.Controls.Add(this.dgvBoletins);
            this.dgvBoletins.Dock = System.Windows.Forms.DockStyle.Fill;

            this.tabZonas.Text = "Zonas / Segmentação";
            this.tabZonas.Padding = new System.Windows.Forms.Padding(10);
            this.tabZonas.Controls.Add(this.dgvZonas);
            this.dgvZonas.Dock = System.Windows.Forms.DockStyle.Fill;

            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.lblStatus });
            this.lblStatus.Text = "Pronto.";

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.tabDados);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.statusStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormManutencaoDadosLatente";
            this.Text = "SIBINAC — Latente | Manutenção de Dados";
            this.Load += new System.EventHandler(this.FormManutencaoDadosLatente_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.tabDados.ResumeLayout(false);
            this.tabBoletins.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBoletins)).EndInit();
            this.tabZonas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvZonas)).EndInit();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
