namespace SibinacDesktop.Forms.Latente.PaginaPrincipal
{
    partial class FormPaginaPrincipalLatente
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiTotal;
        private System.Windows.Forms.Label lblKpiTotalTitulo;
        private System.Windows.Forms.Label lblKpiTotalValor;
        private System.Windows.Forms.Panel pnlKpiZonas;
        private System.Windows.Forms.Label lblKpiZonasTitulo;
        private System.Windows.Forms.Label lblKpiZonasValor;
        private System.Windows.Forms.Panel pnlKpiOffline;
        private System.Windows.Forms.Label lblKpiOfflineTitulo;
        private System.Windows.Forms.Label lblKpiOfflineValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnNovaAquisicao;
        private System.Windows.Forms.Button btnManutencao;
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.GroupBox grpRecentes;
        private System.Windows.Forms.DataGridView dgvRecentes;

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
            this.pnlKpiTotal = new System.Windows.Forms.Panel();
            this.lblKpiTotalTitulo = new System.Windows.Forms.Label();
            this.lblKpiTotalValor = new System.Windows.Forms.Label();
            this.pnlKpiZonas = new System.Windows.Forms.Panel();
            this.lblKpiZonasTitulo = new System.Windows.Forms.Label();
            this.lblKpiZonasValor = new System.Windows.Forms.Label();
            this.pnlKpiOffline = new System.Windows.Forms.Panel();
            this.lblKpiOfflineTitulo = new System.Windows.Forms.Label();
            this.lblKpiOfflineValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnNovaAquisicao = new System.Windows.Forms.Button();
            this.btnManutencao = new System.Windows.Forms.Button();
            this.btnComparar = new System.Windows.Forms.Button();
            this.grpRecentes = new System.Windows.Forms.GroupBox();
            this.dgvRecentes = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiTotal.SuspendLayout();
            this.pnlKpiZonas.SuspendLayout();
            this.pnlKpiOffline.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpRecentes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).BeginInit();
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
            this.lblIcone.Text = "\uE928";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Latente — Página Principal";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Centro de captura de boletins, gestão de impressões latentes e comparação 1:1";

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
            this.flpKpis.Controls.Add(this.pnlKpiTotal);
            this.flpKpis.Controls.Add(this.pnlKpiZonas);
            this.flpKpis.Controls.Add(this.pnlKpiOffline);

            ConfigurarCardKpi(this.pnlKpiTotal, this.lblKpiTotalTitulo, this.lblKpiTotalValor, "BOLETINS SUBMETIDOS", "—", System.Drawing.Color.FromArgb(236, 61, 13));
            ConfigurarCardKpi(this.pnlKpiZonas, this.lblKpiZonasTitulo, this.lblKpiZonasValor, "ZONAS / IMPRESSÕES", "—", System.Drawing.Color.FromArgb(40, 25, 18));
            ConfigurarCardKpi(this.pnlKpiOffline, this.lblKpiOfflineTitulo, this.lblKpiOfflineValor, "BOLETINS NA FILA OFFLINE", "0", System.Drawing.Color.FromArgb(217, 119, 6));

            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Height = 66;
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Controls.Add(this.btnNovaAquisicao);
            this.flpAtalhos.Controls.Add(this.btnManutencao);
            this.flpAtalhos.Controls.Add(this.btnComparar);

            this.btnNovaAquisicao.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnNovaAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaAquisicao.FlatAppearance.BorderSize = 0;
            this.btnNovaAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaAquisicao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNovaAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnNovaAquisicao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnNovaAquisicao.Size = new System.Drawing.Size(230, 44);
            this.btnNovaAquisicao.Text = "   Aquisição de Boletim";
            this.btnNovaAquisicao.UseVisualStyleBackColor = false;
            this.btnNovaAquisicao.Click += new System.EventHandler(this.btnNovaAquisicao_Click);

            this.btnManutencao.BackColor = System.Drawing.Color.White;
            this.btnManutencao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnManutencao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnManutencao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnManutencao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnManutencao.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnManutencao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnManutencao.Size = new System.Drawing.Size(230, 44);
            this.btnManutencao.Text = "   Manutenção de Dados";
            this.btnManutencao.UseVisualStyleBackColor = false;
            this.btnManutencao.Click += new System.EventHandler(this.btnManutencao_Click);

            this.btnComparar.BackColor = System.Drawing.Color.White;
            this.btnComparar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnComparar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnComparar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnComparar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnComparar.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnComparar.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnComparar.Size = new System.Drawing.Size(230, 44);
            this.btnComparar.Text = "   Comparar Registo";
            this.btnComparar.UseVisualStyleBackColor = false;
            this.btnComparar.Click += new System.EventHandler(this.btnComparar_Click);

            this.grpRecentes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpRecentes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpRecentes.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpRecentes.Padding = new System.Windows.Forms.Padding(12);
            this.grpRecentes.Text = "Últimos Boletins Registados";
            this.grpRecentes.Controls.Add(this.dgvRecentes);
            this.dgvRecentes.Dock = System.Windows.Forms.DockStyle.Fill;

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpRecentes);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalLatente";
            this.Text = "SIBINAC — Latente | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalLatente_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiTotal.ResumeLayout(false);
            this.pnlKpiZonas.ResumeLayout(false);
            this.pnlKpiOffline.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpRecentes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentes)).EndInit();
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
