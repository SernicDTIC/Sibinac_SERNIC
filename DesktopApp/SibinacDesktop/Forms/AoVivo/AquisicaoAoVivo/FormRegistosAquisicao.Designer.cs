namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormRegistosAquisicao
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
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.dgvRegistos = new System.Windows.Forms.DataGridView();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();

            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistos)).BeginInit();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Controls.Add(this.btnAtualizar);
            this.pnlTopo.Controls.Add(this.txtPesquisa);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Size = new System.Drawing.Size(960, 56);

            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Size = new System.Drawing.Size(960, 3);

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblTitulo.Location = new System.Drawing.Point(14, 15);
            this.lblTitulo.Text = "Registos de Aquisição ao Vivo";

            this.txtPesquisa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPesquisa.Location = new System.Drawing.Point(568, 15);
            this.txtPesquisa.Size = new System.Drawing.Size(272, 23);
            this.txtPesquisa.TextChanged += new System.EventHandler(this.txtPesquisa_TextChanged);

            this.btnAtualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(112, 208, 240);
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.Location = new System.Drawing.Point(848, 14);
            this.btnAtualizar.Size = new System.Drawing.Size(96, 26);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.dgvRegistos.AllowUserToAddRows = false;
            this.dgvRegistos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRegistos.BackgroundColor = System.Drawing.Color.White;
            this.dgvRegistos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRegistos.ReadOnly = true;
            this.dgvRegistos.RowHeadersVisible = false;
            this.dgvRegistos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(240, 231, 214);
            this.pnlRodape.Controls.Add(this.lblInfo);
            this.pnlRodape.Controls.Add(this.btnImprimir);
            this.pnlRodape.Controls.Add(this.btnFechar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Size = new System.Drawing.Size(960, 48);

            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblInfo.Location = new System.Drawing.Point(14, 16);
            this.lblInfo.Text = "0 registos";

            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.FlatAppearance.BorderSize = 0;
            this.btnImprimir.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.Location = new System.Drawing.Point(674, 10);
            this.btnImprimir.Size = new System.Drawing.Size(176, 28);
            this.btnImprimir.Text = "Imprimir Boletim (2 págs)";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);

            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.Location = new System.Drawing.Point(858, 10);
            this.btnFechar.Size = new System.Drawing.Size(86, 28);
            this.btnFechar.Text = "Fechar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);

            this.ClientSize = new System.Drawing.Size(960, 540);
            this.Controls.Add(this.dgvRegistos);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.MaximizeBox = false;
            this.Name = "FormRegistosAquisicao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Registos de Aquisição";
            this.Load += new System.EventHandler(this.FormRegistosAquisicao_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRegistos)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.DataGridView dgvRegistos;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnFechar;
    }
}
