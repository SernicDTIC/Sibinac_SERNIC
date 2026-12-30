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
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPaginaPrincipalGerenciador));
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
            this.pnlKpiSessoes = new System.Windows.Forms.Panel();
            this.lblKpiSessoesTitulo = new System.Windows.Forms.Label();
            this.lblKpiSessoesValor = new System.Windows.Forms.Label();
            this.pnlKpiFila = new System.Windows.Forms.Panel();
            this.lblKpiFilaTitulo = new System.Windows.Forms.Label();
            this.lblKpiFilaValor = new System.Windows.Forms.Label();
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
            this.pnlKpiSessoes.SuspendLayout();
            this.pnlKpiFila.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpAuditoria.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblEstadoRede);
            this.pnlTopo.Controls.Add(this.btnSincronizar);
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
            this.lblIcone.Text = "";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(341, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Gerenciador — Página Principal";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(332, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Visão geral executiva do ecossistema SIBINAC / SERNIC";
            // 
            // lblEstadoRede
            // 
            this.lblEstadoRede.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEstadoRede.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblEstadoRede.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoRede.ForeColor = System.Drawing.Color.White;
            this.lblEstadoRede.Location = new System.Drawing.Point(620, 25);
            this.lblEstadoRede.Name = "lblEstadoRede";
            this.lblEstadoRede.Size = new System.Drawing.Size(150, 28);
            this.lblEstadoRede.TabIndex = 3;
            this.lblEstadoRede.Text = "● Base de Dados";
            this.lblEstadoRede.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnSincronizar
            // 
            this.btnSincronizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSincronizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnSincronizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSincronizar.FlatAppearance.BorderSize = 0;
            this.btnSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSincronizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnSincronizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnSincronizar.Location = new System.Drawing.Point(780, 22);
            this.btnSincronizar.Name = "btnSincronizar";
            this.btnSincronizar.Size = new System.Drawing.Size(130, 34);
            this.btnSincronizar.TabIndex = 4;
            this.btnSincronizar.Text = "↻  Sincronizar";
            this.btnSincronizar.UseVisualStyleBackColor = false;
            this.btnSincronizar.Click += new System.EventHandler(this.btnSincronizar_Click);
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
            this.btnAtualizar.Location = new System.Drawing.Point(920, 22);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(110, 34);
            this.btnAtualizar.TabIndex = 5;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // flpKpis
            // 
            this.flpKpis.Controls.Add(this.pnlKpiUtilizadores);
            this.flpKpis.Controls.Add(this.pnlKpiBoletins);
            this.flpKpis.Controls.Add(this.pnlKpiSessoes);
            this.flpKpis.Controls.Add(this.pnlKpiFila);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(0, 76);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Size = new System.Drawing.Size(1050, 118);
            this.flpKpis.TabIndex = 1;
            // 
            // pnlKpiUtilizadores
            // 
            this.pnlKpiUtilizadores.BackColor = System.Drawing.Color.White;
            this.pnlKpiUtilizadores.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiUtilizadores.Controls.Add(this.lblKpiUtilizadoresTitulo);
            this.pnlKpiUtilizadores.Controls.Add(this.lblKpiUtilizadoresValor);
            this.pnlKpiUtilizadores.Location = new System.Drawing.Point(18, 16);
            this.pnlKpiUtilizadores.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiUtilizadores.Name = "pnlKpiUtilizadores";
            this.pnlKpiUtilizadores.Size = new System.Drawing.Size(235, 86);
            this.pnlKpiUtilizadores.TabIndex = 0;
            // 
            // lblKpiUtilizadoresTitulo
            // 
            this.lblKpiUtilizadoresTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiUtilizadoresTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiUtilizadoresTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiUtilizadoresTitulo.Name = "lblKpiUtilizadoresTitulo";
            this.lblKpiUtilizadoresTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblKpiUtilizadoresTitulo.TabIndex = 0;
            this.lblKpiUtilizadoresTitulo.Text = "UTILIZADORES REGISTADOS";
            // 
            // lblKpiUtilizadoresValor
            // 
            this.lblKpiUtilizadoresValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiUtilizadoresValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiUtilizadoresValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiUtilizadoresValor.Name = "lblKpiUtilizadoresValor";
            this.lblKpiUtilizadoresValor.Size = new System.Drawing.Size(210, 40);
            this.lblKpiUtilizadoresValor.TabIndex = 1;
            this.lblKpiUtilizadoresValor.Text = "—";
            // 
            // pnlKpiBoletins
            // 
            this.pnlKpiBoletins.BackColor = System.Drawing.Color.White;
            this.pnlKpiBoletins.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiBoletins.Controls.Add(this.lblKpiBoletinsTitulo);
            this.pnlKpiBoletins.Controls.Add(this.lblKpiBoletinsValor);
            this.pnlKpiBoletins.Location = new System.Drawing.Point(267, 16);
            this.pnlKpiBoletins.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiBoletins.Name = "pnlKpiBoletins";
            this.pnlKpiBoletins.Size = new System.Drawing.Size(235, 86);
            this.pnlKpiBoletins.TabIndex = 1;
            // 
            // lblKpiBoletinsTitulo
            // 
            this.lblKpiBoletinsTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiBoletinsTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiBoletinsTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiBoletinsTitulo.Name = "lblKpiBoletinsTitulo";
            this.lblKpiBoletinsTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblKpiBoletinsTitulo.TabIndex = 0;
            this.lblKpiBoletinsTitulo.Text = "BOLETINS NO SISTEMA";
            // 
            // lblKpiBoletinsValor
            // 
            this.lblKpiBoletinsValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiBoletinsValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblKpiBoletinsValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiBoletinsValor.Name = "lblKpiBoletinsValor";
            this.lblKpiBoletinsValor.Size = new System.Drawing.Size(210, 40);
            this.lblKpiBoletinsValor.TabIndex = 1;
            this.lblKpiBoletinsValor.Text = "—";
            // 
            // pnlKpiSessoes
            // 
            this.pnlKpiSessoes.BackColor = System.Drawing.Color.White;
            this.pnlKpiSessoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiSessoes.Controls.Add(this.lblKpiSessoesTitulo);
            this.pnlKpiSessoes.Controls.Add(this.lblKpiSessoesValor);
            this.pnlKpiSessoes.Location = new System.Drawing.Point(516, 16);
            this.pnlKpiSessoes.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiSessoes.Name = "pnlKpiSessoes";
            this.pnlKpiSessoes.Size = new System.Drawing.Size(235, 86);
            this.pnlKpiSessoes.TabIndex = 2;
            // 
            // lblKpiSessoesTitulo
            // 
            this.lblKpiSessoesTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiSessoesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiSessoesTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiSessoesTitulo.Name = "lblKpiSessoesTitulo";
            this.lblKpiSessoesTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblKpiSessoesTitulo.TabIndex = 0;
            this.lblKpiSessoesTitulo.Text = "SESSÕES REGISTADAS";
            // 
            // lblKpiSessoesValor
            // 
            this.lblKpiSessoesValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiSessoesValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(178)))), ((int)(((byte)(228)))));
            this.lblKpiSessoesValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiSessoesValor.Name = "lblKpiSessoesValor";
            this.lblKpiSessoesValor.Size = new System.Drawing.Size(210, 40);
            this.lblKpiSessoesValor.TabIndex = 1;
            this.lblKpiSessoesValor.Text = "—";
            // 
            // pnlKpiFila
            // 
            this.pnlKpiFila.BackColor = System.Drawing.Color.White;
            this.pnlKpiFila.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiFila.Controls.Add(this.lblKpiFilaTitulo);
            this.pnlKpiFila.Controls.Add(this.lblKpiFilaValor);
            this.pnlKpiFila.Location = new System.Drawing.Point(765, 16);
            this.pnlKpiFila.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiFila.Name = "pnlKpiFila";
            this.pnlKpiFila.Size = new System.Drawing.Size(235, 86);
            this.pnlKpiFila.TabIndex = 3;
            // 
            // lblKpiFilaTitulo
            // 
            this.lblKpiFilaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiFilaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiFilaTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiFilaTitulo.Name = "lblKpiFilaTitulo";
            this.lblKpiFilaTitulo.Size = new System.Drawing.Size(208, 18);
            this.lblKpiFilaTitulo.TabIndex = 0;
            this.lblKpiFilaTitulo.Text = "FILA OFFLINE PENDENTE";
            // 
            // lblKpiFilaValor
            // 
            this.lblKpiFilaValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiFilaValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this.lblKpiFilaValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiFilaValor.Name = "lblKpiFilaValor";
            this.lblKpiFilaValor.Size = new System.Drawing.Size(210, 40);
            this.lblKpiFilaValor.TabIndex = 1;
            this.lblKpiFilaValor.Text = "0";
            // 
            // flpAtalhos
            // 
            this.flpAtalhos.Controls.Add(this.btnAbrirManutencao);
            this.flpAtalhos.Controls.Add(this.btnAbrirVisualizador);
            this.flpAtalhos.Controls.Add(this.btnAbrirPreferencias);
            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Location = new System.Drawing.Point(0, 194);
            this.flpAtalhos.Name = "flpAtalhos";
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Size = new System.Drawing.Size(1050, 66);
            this.flpAtalhos.TabIndex = 2;
            // 
            // btnAbrirManutencao
            // 
            this.btnAbrirManutencao.BackColor = System.Drawing.Color.White;
            this.btnAbrirManutencao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirManutencao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAbrirManutencao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirManutencao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirManutencao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAbrirManutencao.Location = new System.Drawing.Point(18, 6);
            this.btnAbrirManutencao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirManutencao.Name = "btnAbrirManutencao";
            this.btnAbrirManutencao.Size = new System.Drawing.Size(230, 44);
            this.btnAbrirManutencao.TabIndex = 0;
            this.btnAbrirManutencao.Text = "   Manutenção de Dados";
            this.btnAbrirManutencao.UseVisualStyleBackColor = false;
            this.btnAbrirManutencao.Click += new System.EventHandler(this.btnAbrirManutencao_Click);
            // 
            // btnAbrirVisualizador
            // 
            this.btnAbrirVisualizador.BackColor = System.Drawing.Color.White;
            this.btnAbrirVisualizador.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirVisualizador.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAbrirVisualizador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirVisualizador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirVisualizador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAbrirVisualizador.Location = new System.Drawing.Point(260, 6);
            this.btnAbrirVisualizador.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirVisualizador.Name = "btnAbrirVisualizador";
            this.btnAbrirVisualizador.Size = new System.Drawing.Size(230, 44);
            this.btnAbrirVisualizador.TabIndex = 1;
            this.btnAbrirVisualizador.Text = "   Visualizador Central";
            this.btnAbrirVisualizador.UseVisualStyleBackColor = false;
            this.btnAbrirVisualizador.Click += new System.EventHandler(this.btnAbrirVisualizador_Click);
            // 
            // btnAbrirPreferencias
            // 
            this.btnAbrirPreferencias.BackColor = System.Drawing.Color.White;
            this.btnAbrirPreferencias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirPreferencias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAbrirPreferencias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirPreferencias.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirPreferencias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAbrirPreferencias.Location = new System.Drawing.Point(502, 6);
            this.btnAbrirPreferencias.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirPreferencias.Name = "btnAbrirPreferencias";
            this.btnAbrirPreferencias.Size = new System.Drawing.Size(240, 44);
            this.btnAbrirPreferencias.TabIndex = 2;
            this.btnAbrirPreferencias.Text = "   Preferências do Usuário";
            this.btnAbrirPreferencias.UseVisualStyleBackColor = false;
            this.btnAbrirPreferencias.Click += new System.EventHandler(this.btnAbrirPreferencias_Click);
            // 
            // grpAuditoria
            // 
            this.grpAuditoria.Controls.Add(this.dgvAuditoria);
            this.grpAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAuditoria.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpAuditoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.grpAuditoria.Location = new System.Drawing.Point(0, 260);
            this.grpAuditoria.Name = "grpAuditoria";
            this.grpAuditoria.Padding = new System.Windows.Forms.Padding(12);
            this.grpAuditoria.Size = new System.Drawing.Size(1050, 390);
            this.grpAuditoria.TabIndex = 3;
            this.grpAuditoria.TabStop = false;
            this.grpAuditoria.Text = "Registo Recente de Auditoria do Sistema";
            // 
            // dgvAuditoria
            // 
            this.dgvAuditoria.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAuditoria.Location = new System.Drawing.Point(12, 30);
            this.dgvAuditoria.Name = "dgvAuditoria";
            this.dgvAuditoria.Size = new System.Drawing.Size(1026, 348);
            this.dgvAuditoria.TabIndex = 0;
            // 
            // FormPaginaPrincipalGerenciador
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpAuditoria);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormPaginaPrincipalGerenciador";
            this.Text = "SIBINAC — Gerenciador | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalGerenciador_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiUtilizadores.ResumeLayout(false);
            this.pnlKpiBoletins.ResumeLayout(false);
            this.pnlKpiSessoes.ResumeLayout(false);
            this.pnlKpiFila.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpAuditoria.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAuditoria)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
