namespace SibinacDesktop.Forms.AoVivo.PaginaPrincipal
{
    partial class FormPaginaPrincipalAoVivo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiAquisicoes;
        private System.Windows.Forms.Label lblKpiAquisicoesTitulo;
        private System.Windows.Forms.Label lblKpiAquisicoesValor;
        private System.Windows.Forms.Panel pnlKpiCasos;
        private System.Windows.Forms.Label lblKpiCasosTitulo;
        private System.Windows.Forms.Label lblKpiCasosValor;
        private System.Windows.Forms.Panel pnlKpiLatencia;
        private System.Windows.Forms.Label lblKpiLatenciaTitulo;
        private System.Windows.Forms.Label lblKpiLatenciaValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnAbrirAquisicao;
        private System.Windows.Forms.Button btnAbrirFaceExpert;
        private System.Windows.Forms.Button btnAbrirMonitorizacao;
        private System.Windows.Forms.GroupBox grpAquisicoes;
        private System.Windows.Forms.DataGridView dgvAquisicoes;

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
            this.pnlKpiAquisicoes = new System.Windows.Forms.Panel();
            this.lblKpiAquisicoesTitulo = new System.Windows.Forms.Label();
            this.lblKpiAquisicoesValor = new System.Windows.Forms.Label();
            this.pnlKpiCasos = new System.Windows.Forms.Panel();
            this.lblKpiCasosTitulo = new System.Windows.Forms.Label();
            this.lblKpiCasosValor = new System.Windows.Forms.Label();
            this.pnlKpiLatencia = new System.Windows.Forms.Panel();
            this.lblKpiLatenciaTitulo = new System.Windows.Forms.Label();
            this.lblKpiLatenciaValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAbrirAquisicao = new System.Windows.Forms.Button();
            this.btnAbrirFaceExpert = new System.Windows.Forms.Button();
            this.btnAbrirMonitorizacao = new System.Windows.Forms.Button();
            this.grpAquisicoes = new System.Windows.Forms.GroupBox();
            this.dgvAquisicoes = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiAquisicoes.SuspendLayout();
            this.pnlKpiCasos.SuspendLayout();
            this.pnlKpiLatencia.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpAquisicoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAquisicoes)).BeginInit();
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
            this.lblIcone.Text = "\uE960";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Ao Vivo — Página Principal";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Captura biométrica em tempo real, Face Expert e monitorização operacional";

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
            this.flpKpis.Controls.Add(this.pnlKpiAquisicoes);
            this.flpKpis.Controls.Add(this.pnlKpiCasos);
            this.flpKpis.Controls.Add(this.pnlKpiLatencia);

            ConfigurarCardKpi(this.pnlKpiAquisicoes, this.lblKpiAquisicoesTitulo, this.lblKpiAquisicoesValor, "AQUISIÇÕES AO VIVO", "—", System.Drawing.Color.FromArgb(236, 61, 13));
            ConfigurarCardKpi(this.pnlKpiCasos, this.lblKpiCasosTitulo, this.lblKpiCasosValor, "CASOS FACE EXPERT", "—", System.Drawing.Color.FromArgb(40, 25, 18));
            ConfigurarCardKpi(this.pnlKpiLatencia, this.lblKpiLatenciaTitulo, this.lblKpiLatenciaValor, "LATÊNCIA POSTGRESQL", "—", System.Drawing.Color.FromArgb(5, 150, 105));

            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Height = 66;
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Controls.Add(this.btnAbrirAquisicao);
            this.flpAtalhos.Controls.Add(this.btnAbrirFaceExpert);
            this.flpAtalhos.Controls.Add(this.btnAbrirMonitorizacao);

            this.btnAbrirAquisicao.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnAbrirAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirAquisicao.FlatAppearance.BorderSize = 0;
            this.btnAbrirAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirAquisicao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnAbrirAquisicao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirAquisicao.Size = new System.Drawing.Size(220, 44);
            this.btnAbrirAquisicao.Text = "   Aquisição ao Vivo";
            this.btnAbrirAquisicao.UseVisualStyleBackColor = false;
            this.btnAbrirAquisicao.Click += new System.EventHandler(this.btnAbrirAquisicao_Click);

            this.btnAbrirFaceExpert.BackColor = System.Drawing.Color.White;
            this.btnAbrirFaceExpert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirFaceExpert.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAbrirFaceExpert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirFaceExpert.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirFaceExpert.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAbrirFaceExpert.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirFaceExpert.Size = new System.Drawing.Size(210, 44);
            this.btnAbrirFaceExpert.Text = "   Face Expert";
            this.btnAbrirFaceExpert.UseVisualStyleBackColor = false;
            this.btnAbrirFaceExpert.Click += new System.EventHandler(this.btnAbrirFaceExpert_Click);

            this.btnAbrirMonitorizacao.BackColor = System.Drawing.Color.White;
            this.btnAbrirMonitorizacao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirMonitorizacao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAbrirMonitorizacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirMonitorizacao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirMonitorizacao.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAbrirMonitorizacao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirMonitorizacao.Size = new System.Drawing.Size(260, 44);
            this.btnAbrirMonitorizacao.Text = "   Monitorização em Tempo Real";
            this.btnAbrirMonitorizacao.UseVisualStyleBackColor = false;
            this.btnAbrirMonitorizacao.Click += new System.EventHandler(this.btnAbrirMonitorizacao_Click);

            this.grpAquisicoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAquisicoes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpAquisicoes.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpAquisicoes.Padding = new System.Windows.Forms.Padding(12);
            this.grpAquisicoes.Text = "Últimas Aquisições ao Vivo";
            this.grpAquisicoes.Controls.Add(this.dgvAquisicoes);
            this.dgvAquisicoes.Dock = System.Windows.Forms.DockStyle.Fill;

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpAquisicoes);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalAoVivo";
            this.Text = "SIBINAC — Ao Vivo | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalAoVivo_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiAquisicoes.ResumeLayout(false);
            this.pnlKpiCasos.ResumeLayout(false);
            this.pnlKpiLatencia.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpAquisicoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAquisicoes)).EndInit();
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
