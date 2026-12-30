namespace SibinacDesktop.Forms.Pessoa.PaginaPrincipal
{
    partial class FormPaginaPrincipalPessoa
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiPessoas;
        private System.Windows.Forms.Label lblKpiPessoasTitulo;
        private System.Windows.Forms.Label lblKpiPessoasValor;
        private System.Windows.Forms.Panel pnlKpiAnalises;
        private System.Windows.Forms.Label lblKpiAnalisesTitulo;
        private System.Windows.Forms.Label lblKpiAnalisesValor;
        private System.Windows.Forms.Panel pnlKpiBoletins;
        private System.Windows.Forms.Label lblKpiBoletinsTitulo;
        private System.Windows.Forms.Label lblKpiBoletinsValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnPeritoLatentes;
        private System.Windows.Forms.Button btnCompararPessoa;
        private System.Windows.Forms.GroupBox grpPessoas;
        private System.Windows.Forms.DataGridView dgvPessoas;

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
            this.pnlKpiPessoas = new System.Windows.Forms.Panel();
            this.lblKpiPessoasTitulo = new System.Windows.Forms.Label();
            this.lblKpiPessoasValor = new System.Windows.Forms.Label();
            this.pnlKpiAnalises = new System.Windows.Forms.Panel();
            this.lblKpiAnalisesTitulo = new System.Windows.Forms.Label();
            this.lblKpiAnalisesValor = new System.Windows.Forms.Label();
            this.pnlKpiBoletins = new System.Windows.Forms.Panel();
            this.lblKpiBoletinsTitulo = new System.Windows.Forms.Label();
            this.lblKpiBoletinsValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnPeritoLatentes = new System.Windows.Forms.Button();
            this.btnCompararPessoa = new System.Windows.Forms.Button();
            this.grpPessoas = new System.Windows.Forms.GroupBox();
            this.dgvPessoas = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiPessoas.SuspendLayout();
            this.pnlKpiAnalises.SuspendLayout();
            this.pnlKpiBoletins.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpPessoas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPessoas)).BeginInit();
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
            this.lblIcone.Text = "\uE77B";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(277, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Pessoa — Página Principal";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(372, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Identidades registadas, fila pericial e comparação biográfica";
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
            this.flpKpis.Controls.Add(this.pnlKpiPessoas);
            this.flpKpis.Controls.Add(this.pnlKpiAnalises);
            this.flpKpis.Controls.Add(this.pnlKpiBoletins);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(0, 76);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Size = new System.Drawing.Size(1050, 118);
            this.flpKpis.TabIndex = 1;
            // 
            // pnlKpiPessoas
            // 
            this.pnlKpiPessoas.BackColor = System.Drawing.Color.White;
            this.pnlKpiPessoas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiPessoas.Controls.Add(this.lblKpiPessoasTitulo);
            this.pnlKpiPessoas.Controls.Add(this.lblKpiPessoasValor);
            this.pnlKpiPessoas.Location = new System.Drawing.Point(18, 16);
            this.pnlKpiPessoas.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiPessoas.Name = "pnlKpiPessoas";
            this.pnlKpiPessoas.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiPessoas.TabIndex = 0;
            // 
            // lblKpiPessoasTitulo
            // 
            this.lblKpiPessoasTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiPessoasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiPessoasTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiPessoasTitulo.Name = "lblKpiPessoasTitulo";
            this.lblKpiPessoasTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiPessoasTitulo.TabIndex = 0;
            this.lblKpiPessoasTitulo.Text = "PESSOAS REGISTADAS";
            // 
            // lblKpiPessoasValor
            // 
            this.lblKpiPessoasValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiPessoasValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiPessoasValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiPessoasValor.Name = "lblKpiPessoasValor";
            this.lblKpiPessoasValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiPessoasValor.TabIndex = 1;
            this.lblKpiPessoasValor.Text = "—";
            // 
            // pnlKpiAnalises
            // 
            this.pnlKpiAnalises.BackColor = System.Drawing.Color.White;
            this.pnlKpiAnalises.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiAnalises.Controls.Add(this.lblKpiAnalisesTitulo);
            this.pnlKpiAnalises.Controls.Add(this.lblKpiAnalisesValor);
            this.pnlKpiAnalises.Location = new System.Drawing.Point(292, 16);
            this.pnlKpiAnalises.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiAnalises.Name = "pnlKpiAnalises";
            this.pnlKpiAnalises.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiAnalises.TabIndex = 1;
            // 
            // lblKpiAnalisesTitulo
            // 
            this.lblKpiAnalisesTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiAnalisesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiAnalisesTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiAnalisesTitulo.Name = "lblKpiAnalisesTitulo";
            this.lblKpiAnalisesTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiAnalisesTitulo.TabIndex = 0;
            this.lblKpiAnalisesTitulo.Text = "ANÁLISES PERICIAIS";
            // 
            // lblKpiAnalisesValor
            // 
            this.lblKpiAnalisesValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiAnalisesValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblKpiAnalisesValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiAnalisesValor.Name = "lblKpiAnalisesValor";
            this.lblKpiAnalisesValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiAnalisesValor.TabIndex = 1;
            this.lblKpiAnalisesValor.Text = "—";
            // 
            // pnlKpiBoletins
            // 
            this.pnlKpiBoletins.BackColor = System.Drawing.Color.White;
            this.pnlKpiBoletins.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiBoletins.Controls.Add(this.lblKpiBoletinsTitulo);
            this.pnlKpiBoletins.Controls.Add(this.lblKpiBoletinsValor);
            this.pnlKpiBoletins.Location = new System.Drawing.Point(566, 16);
            this.pnlKpiBoletins.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiBoletins.Name = "pnlKpiBoletins";
            this.pnlKpiBoletins.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiBoletins.TabIndex = 2;
            // 
            // lblKpiBoletinsTitulo
            // 
            this.lblKpiBoletinsTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiBoletinsTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiBoletinsTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiBoletinsTitulo.Name = "lblKpiBoletinsTitulo";
            this.lblKpiBoletinsTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiBoletinsTitulo.TabIndex = 0;
            this.lblKpiBoletinsTitulo.Text = "BOLETINS ASSOCIADOS";
            // 
            // lblKpiBoletinsValor
            // 
            this.lblKpiBoletinsValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiBoletinsValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(178)))), ((int)(((byte)(228)))));
            this.lblKpiBoletinsValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiBoletinsValor.Name = "lblKpiBoletinsValor";
            this.lblKpiBoletinsValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiBoletinsValor.TabIndex = 1;
            this.lblKpiBoletinsValor.Text = "—";
            // 
            // flpAtalhos
            // 
            this.flpAtalhos.Controls.Add(this.btnPeritoLatentes);
            this.flpAtalhos.Controls.Add(this.btnCompararPessoa);
            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Location = new System.Drawing.Point(0, 194);
            this.flpAtalhos.Name = "flpAtalhos";
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Size = new System.Drawing.Size(1050, 66);
            this.flpAtalhos.TabIndex = 2;
            // 
            // btnPeritoLatentes
            // 
            this.btnPeritoLatentes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnPeritoLatentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPeritoLatentes.FlatAppearance.BorderSize = 0;
            this.btnPeritoLatentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeritoLatentes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPeritoLatentes.ForeColor = System.Drawing.Color.White;
            this.btnPeritoLatentes.Location = new System.Drawing.Point(18, 6);
            this.btnPeritoLatentes.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnPeritoLatentes.Name = "btnPeritoLatentes";
            this.btnPeritoLatentes.Size = new System.Drawing.Size(230, 44);
            this.btnPeritoLatentes.TabIndex = 0;
            this.btnPeritoLatentes.Text = "\uE77B   Revisor Pericial";
            this.btnPeritoLatentes.UseVisualStyleBackColor = false;
            this.btnPeritoLatentes.Click += new System.EventHandler(this.btnPeritoLatentes_Click);
            // 
            // btnCompararPessoa
            // 
            this.btnCompararPessoa.BackColor = System.Drawing.Color.White;
            this.btnCompararPessoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCompararPessoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnCompararPessoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompararPessoa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCompararPessoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCompararPessoa.Location = new System.Drawing.Point(260, 6);
            this.btnCompararPessoa.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnCompararPessoa.Name = "btnCompararPessoa";
            this.btnCompararPessoa.Size = new System.Drawing.Size(230, 44);
            this.btnCompararPessoa.TabIndex = 1;
            this.btnCompararPessoa.Text = "\uE8C8   Comparar Registo";
            this.btnCompararPessoa.UseVisualStyleBackColor = false;
            this.btnCompararPessoa.Click += new System.EventHandler(this.btnCompararPessoa_Click);
            // 
            // grpPessoas
            // 
            this.grpPessoas.Controls.Add(this.dgvPessoas);
            this.grpPessoas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPessoas.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpPessoas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.grpPessoas.Location = new System.Drawing.Point(0, 260);
            this.grpPessoas.Name = "grpPessoas";
            this.grpPessoas.Padding = new System.Windows.Forms.Padding(12);
            this.grpPessoas.Size = new System.Drawing.Size(1050, 390);
            this.grpPessoas.TabIndex = 3;
            this.grpPessoas.TabStop = false;
            this.grpPessoas.Text = "Registos Recentes de Pessoas";
            // 
            // dgvPessoas
            // 
            this.dgvPessoas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPessoas.Location = new System.Drawing.Point(12, 30);
            this.dgvPessoas.Name = "dgvPessoas";
            this.dgvPessoas.Size = new System.Drawing.Size(1026, 348);
            this.dgvPessoas.TabIndex = 0;
            // 
            // FormPaginaPrincipalPessoa
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpPessoas);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalPessoa";
            this.Text = "SIBINAC — Pessoa | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalPessoa_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiPessoas.ResumeLayout(false);
            this.pnlKpiAnalises.ResumeLayout(false);
            this.pnlKpiBoletins.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpPessoas.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPessoas)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
