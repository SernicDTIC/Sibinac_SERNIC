namespace SibinacDesktop.Forms.Pessoa.CompararRegisto
{
    partial class FormCompararRegistoPessoa
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Panel pnlSelecao;
        private System.Windows.Forms.Label lblPessoaA;
        private System.Windows.Forms.ComboBox cboPessoaA;
        private System.Windows.Forms.Label lblPessoaB;
        private System.Windows.Forms.ComboBox cboPessoaB;
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Label lblSemelhanca;
        private System.Windows.Forms.DataGridView dgvComparacao;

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
            this.pnlSelecao = new System.Windows.Forms.Panel();
            this.lblPessoaA = new System.Windows.Forms.Label();
            this.cboPessoaA = new System.Windows.Forms.ComboBox();
            this.lblPessoaB = new System.Windows.Forms.Label();
            this.cboPessoaB = new System.Windows.Forms.ComboBox();
            this.btnComparar = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.lblSemelhanca = new System.Windows.Forms.Label();
            this.dgvComparacao = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.pnlSelecao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComparacao)).BeginInit();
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
            this.lblIcone.Text = "\uE8C8";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Pessoa — Comparar Registo";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Comparação automática de dados biográficos com destaque de coincidências e divergências";

            this.pnlSelecao.BackColor = System.Drawing.Color.FromArgb(255, 248, 235);
            this.pnlSelecao.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSelecao.Height = 68;
            this.pnlSelecao.Controls.Add(this.lblPessoaA);
            this.pnlSelecao.Controls.Add(this.cboPessoaA);
            this.pnlSelecao.Controls.Add(this.lblPessoaB);
            this.pnlSelecao.Controls.Add(this.cboPessoaB);
            this.pnlSelecao.Controls.Add(this.btnComparar);
            this.pnlSelecao.Controls.Add(this.btnAtualizar);
            this.pnlSelecao.Controls.Add(this.lblSemelhanca);

            this.lblPessoaA.AutoSize = true;
            this.lblPessoaA.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPessoaA.Location = new System.Drawing.Point(16, 10);
            this.lblPessoaA.Text = "Registo A:";
            this.cboPessoaA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPessoaA.Location = new System.Drawing.Point(16, 30);
            this.cboPessoaA.Size = new System.Drawing.Size(290, 23);

            this.lblPessoaB.AutoSize = true;
            this.lblPessoaB.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPessoaB.Location = new System.Drawing.Point(320, 10);
            this.lblPessoaB.Text = "Registo B:";
            this.cboPessoaB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPessoaB.Location = new System.Drawing.Point(320, 30);
            this.cboPessoaB.Size = new System.Drawing.Size(290, 23);

            this.btnComparar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnComparar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComparar.FlatAppearance.BorderSize = 0;
            this.btnComparar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComparar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnComparar.ForeColor = System.Drawing.Color.White;
            this.btnComparar.Location = new System.Drawing.Point(626, 24);
            this.btnComparar.Size = new System.Drawing.Size(120, 32);
            this.btnComparar.Text = "Comparar";
            this.btnComparar.UseVisualStyleBackColor = false;
            this.btnComparar.Click += new System.EventHandler(this.btnComparar_Click);

            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(754, 24);
            this.btnAtualizar.Size = new System.Drawing.Size(105, 32);
            this.btnAtualizar.Text = "Recarregar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.lblSemelhanca.AutoSize = true;
            this.lblSemelhanca.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSemelhanca.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.lblSemelhanca.Location = new System.Drawing.Point(876, 29);
            this.lblSemelhanca.Text = "—";

            this.dgvComparacao.Dock = System.Windows.Forms.DockStyle.Fill;

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.dgvComparacao);
            this.Controls.Add(this.pnlSelecao);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormCompararRegistoPessoa";
            this.Text = "SIBINAC — Pessoa | Comparar Registo";
            this.Load += new System.EventHandler(this.FormCompararRegistoPessoa_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlSelecao.ResumeLayout(false);
            this.pnlSelecao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComparacao)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
