namespace SibinacDesktop.Forms.Gerenciador.PaginaPrincipal
{
    partial class FormPaginaPrincipalGerenciador
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnSincronizar;
        private System.Windows.Forms.Label lblEstadoRede;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiUtilizadores;
        private System.Windows.Forms.Label lblKpiUtilizadoresTitulo;
        private System.Windows.Forms.Label lblKpiUtilizadoresValor;
        private System.Windows.Forms.Panel pnlKpiBoletins;
        private System.Windows.Forms.Label lblKpiBoletinsTitulo;
        private System.Windows.Forms.Label lblKpiBoletinsValor;
        private System.Windows.Forms.Panel pnlKpiFila;
        private System.Windows.Forms.Label lblKpiFilaTitulo;
        private System.Windows.Forms.Label lblKpiFilaValor;
        private System.Windows.Forms.Panel pnlKpiSessoes;
        private System.Windows.Forms.Label lblKpiSessoesTitulo;
        private System.Windows.Forms.Label lblKpiSessoesValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnAbrirManutencao;
        private System.Windows.Forms.Button btnAbrirVisualizador;
        private System.Windows.Forms.Button btnAbrirPreferencias;
        private System.Windows.Forms.GroupBox grpAuditoria;
        private System.Windows.Forms.DataGridView dgvAuditoria;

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
            this.lblEstadoRede = new System.Windows.Forms.Label();
            this.btnSincronizar = new System.Windows.Forms.Button();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.flpKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKpiUtilizadores = new System.Windows.Forms.Panel();
            this.lblKpiUtilizadoresTitulo = new System.Windows.Forms.Label();
            this.lblKpiUtilizadoresValor = new System.Windows.Forms.Label();
            this.pnlKpiBoletins = new System.Windows.Forms.Panel();
            this.lblKpiBoletinsTitulo = new System.Windows.Forms.Label();
            this.lblKpiBoletinsValor = new System.Windows.Forms.Label();
            this.pnlKpiFila = new System.Windows.Forms.Panel();
            this.lblKpiFilaTitulo = new System.Windows.Forms.Label();
            this.lblKpiFilaValor = new System.Windows.Forms.Label();
            this.pnlKpiSessoes = new System.Windows.Forms.Panel();
            this.lblKpiSessoesTitulo = new System.Windows.Forms.Label();
            this.lblKpiSessoesValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAbrirManutencao = new System.Windows.Forms.Button();
            this.btnAbrirVisualizador = new System.Windows.Forms.Button();
            this.btnAbrirPreferencias = new System.Windows.Forms.Button();
            this.grpAuditoria = new System.Windows.Forms.GroupBox();
            this.dgvAuditoria = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiUtilizadores.SuspendLayout();
            this.pnlKpiBoletins.SuspendLayout();
            this.pnlKpiFila.SuspendLayout();
            this.pnlKpiSessoes.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpAuditoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).BeginInit();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblEstadoRede);
            this.pnlTopo.Controls.Add(this.btnSincronizar);
            this.pnlTopo.Controls.Add(this.btnAtualizar);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE80F";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Gerenciador — Página Principal";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Visão geral executiva do ecossistema SIBINAC / SERNIC";

            this.lblEstadoRede.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblEstadoRede.BackColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.lblEstadoRede.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoRede.ForeColor = System.Drawing.Color.White;
            this.lblEstadoRede.Location = new System.Drawing.Point(620, 25);
            this.lblEstadoRede.Size = new System.Drawing.Size(150, 28);
            this.lblEstadoRede.Text = "● PostgreSQL";
            this.lblEstadoRede.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.btnSincronizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSincronizar.BackColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.btnSincronizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSincronizar.FlatAppearance.BorderSize = 0;
            this.btnSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSincronizar.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnSincronizar.Location = new System.Drawing.Point(780, 22);
            this.btnSincronizar.Size = new System.Drawing.Size(130, 34);
            this.btnSincronizar.Text = "↻  Sincronizar";
            this.btnSincronizar.UseVisualStyleBackColor = false;
            this.btnSincronizar.Click += new System.EventHandler(this.btnSincronizar_Click);

            this.btnAtualizar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(920, 22);
            this.btnAtualizar.Size = new System.Drawing.Size(110, 34);
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);

            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Height = 118;
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Controls.Add(this.pnlKpiUtilizadores);
            this.flpKpis.Controls.Add(this.pnlKpiBoletins);
            this.flpKpis.Controls.Add(this.pnlKpiSessoes);
            this.flpKpis.Controls.Add(this.pnlKpiFila);

            ConfigurarCardKpi(this.pnlKpiUtilizadores, this.lblKpiUtilizadoresTitulo, this.lblKpiUtilizadoresValor, "UTILIZADORES REGISTADOS", "—", System.Drawing.Color.FromArgb(40, 25, 18));
            ConfigurarCardKpi(this.pnlKpiBoletins, this.lblKpiBoletinsTitulo, this.lblKpiBoletinsValor, "BOLETINS NO SISTEMA", "—", System.Drawing.Color.FromArgb(236, 61, 13));
            ConfigurarCardKpi(this.pnlKpiSessoes, this.lblKpiSessoesTitulo, this.lblKpiSessoesValor, "SESSÕES REGISTADAS", "—", System.Drawing.Color.FromArgb(64, 178, 228));
            ConfigurarCardKpi(this.pnlKpiFila, this.lblKpiFilaTitulo, this.lblKpiFilaValor, "FILA OFFLINE PENDENTE", "0", System.Drawing.Color.FromArgb(217, 119, 6));

            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Height = 66;
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Controls.Add(this.btnAbrirManutencao);
            this.flpAtalhos.Controls.Add(this.btnAbrirVisualizador);
            this.flpAtalhos.Controls.Add(this.btnAbrirPreferencias);

            this.btnAbrirManutencao.BackColor = System.Drawing.Color.White;
            this.btnAbrirManutencao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirManutencao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAbrirManutencao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirManutencao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirManutencao.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAbrirManutencao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirManutencao.Size = new System.Drawing.Size(230, 44);
            this.btnAbrirManutencao.Text = "   Manutenção de Dados";
            this.btnAbrirManutencao.UseVisualStyleBackColor = false;
            this.btnAbrirManutencao.Click += new System.EventHandler(this.btnAbrirManutencao_Click);

            this.btnAbrirVisualizador.BackColor = System.Drawing.Color.White;
            this.btnAbrirVisualizador.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirVisualizador.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAbrirVisualizador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirVisualizador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirVisualizador.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAbrirVisualizador.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirVisualizador.Size = new System.Drawing.Size(230, 44);
            this.btnAbrirVisualizador.Text = "   Visualizador Central";
            this.btnAbrirVisualizador.UseVisualStyleBackColor = false;
            this.btnAbrirVisualizador.Click += new System.EventHandler(this.btnAbrirVisualizador_Click);

            this.btnAbrirPreferencias.BackColor = System.Drawing.Color.White;
            this.btnAbrirPreferencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirPreferencias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnAbrirPreferencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirPreferencias.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirPreferencias.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnAbrirPreferencias.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirPreferencias.Size = new System.Drawing.Size(240, 44);
            this.btnAbrirPreferencias.Text = "   Preferências do Usuário";
            this.btnAbrirPreferencias.UseVisualStyleBackColor = false;
            this.btnAbrirPreferencias.Click += new System.EventHandler(this.btnAbrirPreferencias_Click);

            this.grpAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAuditoria.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpAuditoria.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpAuditoria.Padding = new System.Windows.Forms.Padding(12);
            this.grpAuditoria.Text = "Registo Recente de Auditoria do Sistema";
            this.grpAuditoria.Controls.Add(this.dgvAuditoria);

            this.dgvAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpAuditoria);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalGerenciador";
            this.Text = "SIBINAC — Gerenciador | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalGerenciador_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiUtilizadores.ResumeLayout(false);
            this.pnlKpiBoletins.ResumeLayout(false);
            this.pnlKpiFila.ResumeLayout(false);
            this.pnlKpiSessoes.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpAuditoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).EndInit();
            this.ResumeLayout(false);
        }

        private static void ConfigurarCardKpi(System.Windows.Forms.Panel card, System.Windows.Forms.Label titulo, System.Windows.Forms.Label valor, string textoTitulo, string textoValor, System.Drawing.Color corValor)
        {
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            card.Size = new System.Drawing.Size(235, 86);
            titulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            titulo.ForeColor = System.Drawing.Color.FromArgb(118, 90, 70);
            titulo.Location = new System.Drawing.Point(14, 12);
            titulo.Size = new System.Drawing.Size(208, 18);
            titulo.Text = textoTitulo;
            valor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            valor.ForeColor = corValor;
            valor.Location = new System.Drawing.Point(12, 34);
            valor.Size = new System.Drawing.Size(210, 40);
            valor.Text = textoValor;
            card.Controls.Add(titulo);
            card.Controls.Add(valor);
        }
    }
}
