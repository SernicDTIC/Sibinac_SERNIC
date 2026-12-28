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
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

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

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnAtualizar);

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE77B";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Pessoa — Página Principal";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Identidades registadas, fila pericial e comparação biográfica";

            this.btnAtualizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(915, 22);
            this.btnAtualizar.Size = new System.Drawing.Size(115, 34);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Height = 118;
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Controls.Add(this.pnlKpiPessoas);
            this.flpKpis.Controls.Add(this.pnlKpiAnalises);
            this.flpKpis.Controls.Add(this.pnlKpiBoletins);

            ConfigurarCardKpi(this.pnlKpiPessoas, this.lblKpiPessoasTitulo, this.lblKpiPessoasValor, "PESSOAS REGISTADAS", "—", System.Drawing.Color.FromArgb(40, 25, 18));
            ConfigurarCardKpi(this.pnlKpiAnalises, this.lblKpiAnalisesTitulo, this.lblKpiAnalisesValor, "ANÁLISES PERICIAIS", "—", System.Drawing.Color.FromArgb(236, 61, 13));
            ConfigurarCardKpi(this.pnlKpiBoletins, this.lblKpiBoletinsTitulo, this.lblKpiBoletinsValor, "BOLETINS ASSOCIADOS", "—", System.Drawing.Color.FromArgb(64, 178, 228));

            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Height = 66;
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Controls.Add(this.btnPeritoLatentes);
            this.flpAtalhos.Controls.Add(this.btnCompararPessoa);

            this.btnPeritoLatentes.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnPeritoLatentes.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPeritoLatentes.FlatAppearance.BorderSize = 0;
            this.btnPeritoLatentes.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPeritoLatentes.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPeritoLatentes.ForeColor = System.Drawing.Color.White;
            this.btnPeritoLatentes.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnPeritoLatentes.Size = new System.Drawing.Size(230, 44);
            this.btnPeritoLatentes.Text = "   Revisor Pericial";
            this.btnPeritoLatentes.UseVisualStyleBackColor = false;
            this.btnPeritoLatentes.Click += new System.EventHandler(this.btnPeritoLatentes_Click);

            this.btnCompararPessoa.BackColor = System.Drawing.Color.White;
            this.btnCompararPessoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCompararPessoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnCompararPessoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompararPessoa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCompararPessoa.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnCompararPessoa.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnCompararPessoa.Size = new System.Drawing.Size(230, 44);
            this.btnCompararPessoa.Text = "   Comparar Registo";
            this.btnCompararPessoa.UseVisualStyleBackColor = false;
            this.btnCompararPessoa.Click += new System.EventHandler(this.btnCompararPessoa_Click);

            this.grpPessoas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPessoas.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpPessoas.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpPessoas.Padding = new System.Windows.Forms.Padding(12);
            this.grpPessoas.Text = "Registos Recentes de Pessoas";
            this.grpPessoas.Controls.Add(this.dgvPessoas);
            this.dgvPessoas.Dock = System.Windows.Forms.DockStyle.Fill;

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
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

        private static void ConfigurarCardKpi(System.Windows.Forms.Panel card, System.Windows.Forms.Label titulo, System.Windows.Forms.Label valor, string textoTitulo, string textoValor, System.Drawing.Color corValor)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            card.Size = new System.Drawing.Size(260, 86);
            titulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            titulo.ForeColor = System.Drawing.Color.FromArgb(118, 90, 70);
            titulo.Location = new System.Drawing.Point(14, 12);
            titulo.Size = new System.Drawing.Size(232, 18);
            titulo.Text = textoTitulo;
            valor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            valor.ForeColor = corValor;
            valor.Location = new System.Drawing.Point(12, 34);
            valor.Size = new System.Drawing.Size(232, 40);
            valor.Text = textoValor;
            card.Controls.Add(titulo);
            card.Controls.Add(valor);
        }
    }
}
