namespace SIBINAC.Pericia
{
    partial class PeritoDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PeritoDashboardForm));
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.cmbFonteTopo = new System.Windows.Forms.ComboBox();
            this.btnPesquisaTopo = new System.Windows.Forms.Button();
            this.btnGestaoPessoas = new System.Windows.Forms.Button();
            this.lblUsuarioLogado = new System.Windows.Forms.Label();
            this.btnSairSessao = new System.Windows.Forms.Button();
            this.pnlFileteOuro = new System.Windows.Forms.Panel();
            this.pnlLeftFilter = new System.Windows.Forms.Panel();
            this.pnlCamposFiltro = new System.Windows.Forms.Panel();
            this.btnLimparFiltro = new System.Windows.Forms.Button();
            this.btnGuardarFiltro = new System.Windows.Forms.Button();
            this.cmbFiltroNota = new System.Windows.Forms.ComboBox();
            this.lblFiltroNota = new System.Windows.Forms.Label();
            this.txtFiltroEstado = new System.Windows.Forms.TextBox();
            this.lblFiltroEstado = new System.Windows.Forms.Label();
            this.txtFiltroUsuario = new System.Windows.Forms.TextBox();
            this.lblFiltroUsuario = new System.Windows.Forms.Label();
            this.txtFiltroPrioridade = new System.Windows.Forms.TextBox();
            this.lblFiltroPrioridade = new System.Windows.Forms.Label();
            this.txtFiltroData = new System.Windows.Forms.TextBox();
            this.lblFiltroData = new System.Windows.Forms.Label();
            this.txtFiltroTipo = new System.Windows.Forms.TextBox();
            this.lblFiltroTipo = new System.Windows.Forms.Label();
            this.txtFiltroDossier = new System.Windows.Forms.TextBox();
            this.lblFiltroDossier = new System.Windows.Forms.Label();
            this.txtFiltroId = new System.Windows.Forms.TextBox();
            this.lblFiltroId = new System.Windows.Forms.Label();
            this.lstFavoritos = new System.Windows.Forms.ListBox();
            this.pnlFavoritosCabecalho = new System.Windows.Forms.Panel();
            this.btnAtualizarFavoritos = new System.Windows.Forms.Button();
            this.lblFavoritos = new System.Windows.Forms.Label();
            this.pnlFiltroCabecalho = new System.Windows.Forms.Panel();
            this.lblFiltroTitulo = new System.Windows.Forms.Label();
            this.lstFontesDados = new System.Windows.Forms.ListBox();
            this.lblFontesTitulo = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvCasos = new System.Windows.Forms.DataGridView();
            this.menuCaso = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuAbrirAnalise = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuComparacao = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEditor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSeparador1 = new System.Windows.Forms.ToolStripSeparator();
            this.mnuDetalhes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuHistorico = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuParametros = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlMiddleBar = new System.Windows.Forms.Panel();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblTotalSelecionado = new System.Windows.Forms.Label();
            this.pnlTopGridHeader = new System.Windows.Forms.Panel();
            this.lblListaTrabalhoTitulo = new System.Windows.Forms.Label();
            this.btnCompararTopo = new System.Windows.Forms.Button();
            this.btnHistoricoTopo = new System.Windows.Forms.Button();
            this.btnDetalhesTopo = new System.Windows.Forms.Button();
            this.btnAbrirCasoSelecionado = new System.Windows.Forms.Button();
            this.pnlChartCanvas = new System.Windows.Forms.Panel();
            this.pnlChartHeader = new System.Windows.Forms.Panel();
            this.lblChartLegend = new System.Windows.Forms.Label();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.dicas = new System.Windows.Forms.ToolTip(this.components);
            this.pnlTopHeader.SuspendLayout();
            this.pnlLeftFilter.SuspendLayout();
            this.pnlCamposFiltro.SuspendLayout();
            this.pnlFavoritosCabecalho.SuspendLayout();
            this.pnlFiltroCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).BeginInit();
            this.menuCaso.SuspendLayout();
            this.pnlMiddleBar.SuspendLayout();
            this.pnlTopGridHeader.SuspendLayout();
            this.pnlChartHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopHeader.Controls.Add(this.cmbFonteTopo);
            this.pnlTopHeader.Controls.Add(this.btnPesquisaTopo);
            this.pnlTopHeader.Controls.Add(this.btnGestaoPessoas);
            this.pnlTopHeader.Controls.Add(this.lblUsuarioLogado);
            this.pnlTopHeader.Controls.Add(this.btnSairSessao);
            this.pnlTopHeader.Controls.Add(this.pnlFileteOuro);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Size = new System.Drawing.Size(1280, 50);
            this.pnlTopHeader.TabIndex = 0;
            // 
            // cmbFonteTopo
            // 
            this.cmbFonteTopo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFonteTopo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbFonteTopo.Items.AddRange(new object[] {
            "Pessoa",
            "Latente",
            "Identificação",
            "Prüm Entrada",
            "Prüm Saída",
            "Eurodac"});
            this.cmbFonteTopo.Location = new System.Drawing.Point(12, 11);
            this.cmbFonteTopo.Name = "cmbFonteTopo";
            this.cmbFonteTopo.Size = new System.Drawing.Size(218, 25);
            this.cmbFonteTopo.TabIndex = 1;
            this.cmbFonteTopo.SelectedIndexChanged += new System.EventHandler(this.cmbFonteTopo_SelectedIndexChanged);
            // 
            // btnPesquisaTopo
            // 
            this.btnPesquisaTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnPesquisaTopo.FlatAppearance.BorderSize = 0;
            this.btnPesquisaTopo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisaTopo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPesquisaTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPesquisaTopo.Location = new System.Drawing.Point(236, 10);
            this.btnPesquisaTopo.Name = "btnPesquisaTopo";
            this.btnPesquisaTopo.Size = new System.Drawing.Size(34, 27);
            this.btnPesquisaTopo.TabIndex = 2;
            this.btnPesquisaTopo.Text = "⌕";
            this.dicas.SetToolTip(this.btnPesquisaTopo, "Pesquisar / Atualizar lista");
            this.btnPesquisaTopo.UseVisualStyleBackColor = false;
            this.btnPesquisaTopo.Click += new System.EventHandler(this.btnAplicarFiltro_Click);
            // 
            // btnGestaoPessoas
            // 
            this.btnGestaoPessoas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.btnGestaoPessoas.FlatAppearance.BorderSize = 0;
            this.btnGestaoPessoas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGestaoPessoas.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGestaoPessoas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnGestaoPessoas.Location = new System.Drawing.Point(280, 10);
            this.btnGestaoPessoas.Name = "btnGestaoPessoas";
            this.btnGestaoPessoas.Size = new System.Drawing.Size(148, 27);
            this.btnGestaoPessoas.TabIndex = 3;
            this.btnGestaoPessoas.Text = "Gestão de Pessoas";
            this.btnGestaoPessoas.UseVisualStyleBackColor = false;
            this.btnGestaoPessoas.Click += new System.EventHandler(this.btnGestaoPessoas_Click);
            // 
            // lblUsuarioLogado
            // 
            this.lblUsuarioLogado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUsuarioLogado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuarioLogado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(232)))), ((int)(((byte)(218)))));
            this.lblUsuarioLogado.Location = new System.Drawing.Point(820, 14);
            this.lblUsuarioLogado.Name = "lblUsuarioLogado";
            this.lblUsuarioLogado.Size = new System.Drawing.Size(356, 20);
            this.lblUsuarioLogado.TabIndex = 4;
            this.lblUsuarioLogado.Text = "Perito | SERNIC-DPM";
            this.lblUsuarioLogado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnSairSessao
            // 
            this.btnSairSessao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSairSessao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnSairSessao.FlatAppearance.BorderSize = 0;
            this.btnSairSessao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSairSessao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSairSessao.ForeColor = System.Drawing.Color.White;
            this.btnSairSessao.Location = new System.Drawing.Point(1184, 10);
            this.btnSairSessao.Name = "btnSairSessao";
            this.btnSairSessao.Size = new System.Drawing.Size(84, 27);
            this.btnSairSessao.TabIndex = 5;
            this.btnSairSessao.Text = "Terminar";
            this.btnSairSessao.UseVisualStyleBackColor = false;
            this.btnSairSessao.Click += new System.EventHandler(this.btnSairSessao_Click);
            // 
            // pnlFileteOuro
            // 
            this.pnlFileteOuro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.pnlFileteOuro.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFileteOuro.Location = new System.Drawing.Point(0, 47);
            this.pnlFileteOuro.Name = "pnlFileteOuro";
            this.pnlFileteOuro.Size = new System.Drawing.Size(1280, 3);
            this.pnlFileteOuro.TabIndex = 0;
            // 
            // pnlLeftFilter
            // 
            this.pnlLeftFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlLeftFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftFilter.Controls.Add(this.pnlCamposFiltro);
            this.pnlLeftFilter.Controls.Add(this.lstFavoritos);
            this.pnlLeftFilter.Controls.Add(this.pnlFavoritosCabecalho);
            this.pnlLeftFilter.Controls.Add(this.pnlFiltroCabecalho);
            this.pnlLeftFilter.Controls.Add(this.lstFontesDados);
            this.pnlLeftFilter.Controls.Add(this.lblFontesTitulo);
            this.pnlLeftFilter.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftFilter.Location = new System.Drawing.Point(0, 50);
            this.pnlLeftFilter.Name = "pnlLeftFilter";
            this.pnlLeftFilter.Size = new System.Drawing.Size(248, 670);
            this.pnlLeftFilter.TabIndex = 1;
            // 
            // pnlCamposFiltro
            // 
            this.pnlCamposFiltro.AutoScroll = true;
            this.pnlCamposFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlCamposFiltro.Controls.Add(this.btnLimparFiltro);
            this.pnlCamposFiltro.Controls.Add(this.btnGuardarFiltro);
            this.pnlCamposFiltro.Controls.Add(this.cmbFiltroNota);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroNota);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroEstado);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroEstado);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroUsuario);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroUsuario);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroPrioridade);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroPrioridade);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroData);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroData);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroTipo);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroTipo);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroDossier);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroDossier);
            this.pnlCamposFiltro.Controls.Add(this.txtFiltroId);
            this.pnlCamposFiltro.Controls.Add(this.lblFiltroId);
            this.pnlCamposFiltro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCamposFiltro.Location = new System.Drawing.Point(0, 302);
            this.pnlCamposFiltro.Name = "pnlCamposFiltro";
            this.pnlCamposFiltro.Size = new System.Drawing.Size(246, 366);
            this.pnlCamposFiltro.TabIndex = 5;
            // 
            // btnLimparFiltro
            // 
            this.btnLimparFiltro.BackColor = System.Drawing.Color.White;
            this.btnLimparFiltro.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLimparFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimparFiltro.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnLimparFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnLimparFiltro.Location = new System.Drawing.Point(166, 228);
            this.btnLimparFiltro.Name = "btnLimparFiltro";
            this.btnLimparFiltro.Size = new System.Drawing.Size(70, 28);
            this.btnLimparFiltro.TabIndex = 11;
            this.btnLimparFiltro.Text = "Limpar";
            this.btnLimparFiltro.UseVisualStyleBackColor = false;
            this.btnLimparFiltro.Click += new System.EventHandler(this.btnLimparFiltro_Click);
            // 
            // btnGuardarFiltro
            // 
            this.btnGuardarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnGuardarFiltro.FlatAppearance.BorderSize = 0;
            this.btnGuardarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarFiltro.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardarFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnGuardarFiltro.Location = new System.Drawing.Point(88, 228);
            this.btnGuardarFiltro.Name = "btnGuardarFiltro";
            this.btnGuardarFiltro.Size = new System.Drawing.Size(70, 28);
            this.btnGuardarFiltro.TabIndex = 10;
            this.btnGuardarFiltro.Text = "Guardar";
            this.btnGuardarFiltro.UseVisualStyleBackColor = false;
            this.btnGuardarFiltro.Click += new System.EventHandler(this.btnGuardarFiltro_Click);
            // 
            // cmbFiltroNota
            // 
            this.cmbFiltroNota.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroNota.Items.AddRange(new object[] {
            "",
            "Scanner",
            "NIST",
            "Imagem"});
            this.cmbFiltroNota.Location = new System.Drawing.Point(88, 192);
            this.cmbFiltroNota.Name = "cmbFiltroNota";
            this.cmbFiltroNota.Size = new System.Drawing.Size(148, 23);
            this.cmbFiltroNota.TabIndex = 12;
            this.cmbFiltroNota.SelectedIndexChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroNota
            // 
            this.lblFiltroNota.Location = new System.Drawing.Point(4, 194);
            this.lblFiltroNota.Name = "lblFiltroNota";
            this.lblFiltroNota.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroNota.TabIndex = 13;
            this.lblFiltroNota.Text = "Nota";
            this.lblFiltroNota.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroEstado
            // 
            this.txtFiltroEstado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroEstado.Location = new System.Drawing.Point(88, 166);
            this.txtFiltroEstado.Name = "txtFiltroEstado";
            this.txtFiltroEstado.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroEstado.TabIndex = 14;
            this.txtFiltroEstado.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroEstado
            // 
            this.lblFiltroEstado.Location = new System.Drawing.Point(4, 168);
            this.lblFiltroEstado.Name = "lblFiltroEstado";
            this.lblFiltroEstado.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroEstado.TabIndex = 15;
            this.lblFiltroEstado.Text = "Estado";
            this.lblFiltroEstado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroUsuario
            // 
            this.txtFiltroUsuario.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroUsuario.Location = new System.Drawing.Point(88, 140);
            this.txtFiltroUsuario.Name = "txtFiltroUsuario";
            this.txtFiltroUsuario.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroUsuario.TabIndex = 16;
            this.txtFiltroUsuario.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroUsuario
            // 
            this.lblFiltroUsuario.Location = new System.Drawing.Point(4, 142);
            this.lblFiltroUsuario.Name = "lblFiltroUsuario";
            this.lblFiltroUsuario.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroUsuario.TabIndex = 17;
            this.lblFiltroUsuario.Text = "Utilizador";
            this.lblFiltroUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroPrioridade
            // 
            this.txtFiltroPrioridade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroPrioridade.Location = new System.Drawing.Point(88, 114);
            this.txtFiltroPrioridade.Name = "txtFiltroPrioridade";
            this.txtFiltroPrioridade.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroPrioridade.TabIndex = 18;
            this.txtFiltroPrioridade.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroPrioridade
            // 
            this.lblFiltroPrioridade.Location = new System.Drawing.Point(4, 116);
            this.lblFiltroPrioridade.Name = "lblFiltroPrioridade";
            this.lblFiltroPrioridade.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroPrioridade.TabIndex = 19;
            this.lblFiltroPrioridade.Text = "Prioridade";
            this.lblFiltroPrioridade.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroData
            // 
            this.txtFiltroData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroData.Location = new System.Drawing.Point(88, 88);
            this.txtFiltroData.Name = "txtFiltroData";
            this.txtFiltroData.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroData.TabIndex = 20;
            this.txtFiltroData.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroData
            // 
            this.lblFiltroData.Location = new System.Drawing.Point(4, 90);
            this.lblFiltroData.Name = "lblFiltroData";
            this.lblFiltroData.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroData.TabIndex = 21;
            this.lblFiltroData.Text = "Data";
            this.lblFiltroData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroTipo
            // 
            this.txtFiltroTipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroTipo.Location = new System.Drawing.Point(88, 62);
            this.txtFiltroTipo.Name = "txtFiltroTipo";
            this.txtFiltroTipo.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroTipo.TabIndex = 22;
            this.txtFiltroTipo.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroTipo
            // 
            this.lblFiltroTipo.Location = new System.Drawing.Point(4, 64);
            this.lblFiltroTipo.Name = "lblFiltroTipo";
            this.lblFiltroTipo.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroTipo.TabIndex = 23;
            this.lblFiltroTipo.Text = "Tipo Reg.";
            this.lblFiltroTipo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroDossier
            // 
            this.txtFiltroDossier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroDossier.Location = new System.Drawing.Point(88, 36);
            this.txtFiltroDossier.Name = "txtFiltroDossier";
            this.txtFiltroDossier.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroDossier.TabIndex = 24;
            this.txtFiltroDossier.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroDossier
            // 
            this.lblFiltroDossier.Location = new System.Drawing.Point(4, 38);
            this.lblFiltroDossier.Name = "lblFiltroDossier";
            this.lblFiltroDossier.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroDossier.TabIndex = 25;
            this.lblFiltroDossier.Text = "ID Dossiê";
            this.lblFiltroDossier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFiltroId
            // 
            this.txtFiltroId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFiltroId.Location = new System.Drawing.Point(88, 10);
            this.txtFiltroId.Name = "txtFiltroId";
            this.txtFiltroId.Size = new System.Drawing.Size(148, 23);
            this.txtFiltroId.TabIndex = 26;
            this.txtFiltroId.TextChanged += new System.EventHandler(this.CampoFiltro_TextChanged);
            // 
            // lblFiltroId
            // 
            this.lblFiltroId.Location = new System.Drawing.Point(4, 12);
            this.lblFiltroId.Name = "lblFiltroId";
            this.lblFiltroId.Size = new System.Drawing.Size(80, 20);
            this.lblFiltroId.TabIndex = 27;
            this.lblFiltroId.Text = "ID";
            this.lblFiltroId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lstFavoritos
            // 
            this.lstFavoritos.BackColor = System.Drawing.Color.White;
            this.lstFavoritos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstFavoritos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstFavoritos.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lstFavoritos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lstFavoritos.Location = new System.Drawing.Point(0, 196);
            this.lstFavoritos.Name = "lstFavoritos";
            this.lstFavoritos.Size = new System.Drawing.Size(246, 106);
            this.lstFavoritos.TabIndex = 4;
            this.lstFavoritos.DoubleClick += new System.EventHandler(this.lstFavoritos_DoubleClick);
            // 
            // pnlFavoritosCabecalho
            // 
            this.pnlFavoritosCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(222)))), ((int)(((byte)(204)))));
            this.pnlFavoritosCabecalho.Controls.Add(this.btnAtualizarFavoritos);
            this.pnlFavoritosCabecalho.Controls.Add(this.lblFavoritos);
            this.pnlFavoritosCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFavoritosCabecalho.Location = new System.Drawing.Point(0, 172);
            this.pnlFavoritosCabecalho.Name = "pnlFavoritosCabecalho";
            this.pnlFavoritosCabecalho.Size = new System.Drawing.Size(246, 24);
            this.pnlFavoritosCabecalho.TabIndex = 3;
            // 
            // btnAtualizarFavoritos
            // 
            this.btnAtualizarFavoritos.BackColor = System.Drawing.Color.Transparent;
            this.btnAtualizarFavoritos.FlatAppearance.BorderSize = 0;
            this.btnAtualizarFavoritos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizarFavoritos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizarFavoritos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAtualizarFavoritos.Location = new System.Drawing.Point(68, 1);
            this.btnAtualizarFavoritos.Name = "btnAtualizarFavoritos";
            this.btnAtualizarFavoritos.Size = new System.Drawing.Size(24, 22);
            this.btnAtualizarFavoritos.TabIndex = 1;
            this.btnAtualizarFavoritos.Text = "↻";
            this.dicas.SetToolTip(this.btnAtualizarFavoritos, "Recarregar filtros favoritos do SQLite");
            this.btnAtualizarFavoritos.UseVisualStyleBackColor = false;
            this.btnAtualizarFavoritos.Click += new System.EventHandler(this.btnAtualizarFavoritos_Click);
            // 
            // lblFavoritos
            // 
            this.lblFavoritos.AutoSize = true;
            this.lblFavoritos.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblFavoritos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblFavoritos.Location = new System.Drawing.Point(8, 5);
            this.lblFavoritos.Name = "lblFavoritos";
            this.lblFavoritos.Size = new System.Drawing.Size(58, 15);
            this.lblFavoritos.TabIndex = 0;
            this.lblFavoritos.Text = "Favoritos";
            // 
            // pnlFiltroCabecalho
            // 
            this.pnlFiltroCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlFiltroCabecalho.Controls.Add(this.lblFiltroTitulo);
            this.pnlFiltroCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltroCabecalho.Location = new System.Drawing.Point(0, 146);
            this.pnlFiltroCabecalho.Name = "pnlFiltroCabecalho";
            this.pnlFiltroCabecalho.Size = new System.Drawing.Size(246, 26);
            this.pnlFiltroCabecalho.TabIndex = 2;
            // 
            // lblFiltroTitulo
            // 
            this.lblFiltroTitulo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFiltroTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFiltroTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblFiltroTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblFiltroTitulo.Name = "lblFiltroTitulo";
            this.lblFiltroTitulo.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblFiltroTitulo.Size = new System.Drawing.Size(246, 26);
            this.lblFiltroTitulo.TabIndex = 0;
            this.lblFiltroTitulo.Text = "Filtro";
            this.lblFiltroTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstFontesDados
            // 
            this.lstFontesDados.BackColor = System.Drawing.Color.White;
            this.lstFontesDados.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstFontesDados.Dock = System.Windows.Forms.DockStyle.Top;
            this.lstFontesDados.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.lstFontesDados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lstFontesDados.ItemHeight = 15;
            this.lstFontesDados.Items.AddRange(new object[] {
            "Pessoa",
            "Latente",
            "Identificação",
            "Prüm Entrada",
            "Prüm Saída",
            "Eurodac"});
            this.lstFontesDados.Location = new System.Drawing.Point(0, 26);
            this.lstFontesDados.Name = "lstFontesDados";
            this.lstFontesDados.Size = new System.Drawing.Size(246, 120);
            this.lstFontesDados.TabIndex = 1;
            this.lstFontesDados.SelectedIndexChanged += new System.EventHandler(this.lstFontesDados_SelectedIndexChanged);
            // 
            // lblFontesTitulo
            // 
            this.lblFontesTitulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblFontesTitulo.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblFontesTitulo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblFontesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblFontesTitulo.Location = new System.Drawing.Point(0, 0);
            this.lblFontesTitulo.Name = "lblFontesTitulo";
            this.lblFontesTitulo.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblFontesTitulo.Size = new System.Drawing.Size(246, 26);
            this.lblFontesTitulo.TabIndex = 0;
            this.lblFontesTitulo.Text = "Fontes de Dados";
            this.lblFontesTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(248, 50);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.dgvCasos);
            this.splitMain.Panel1.Controls.Add(this.pnlMiddleBar);
            this.splitMain.Panel1.Controls.Add(this.pnlTopGridHeader);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.pnlChartCanvas);
            this.splitMain.Panel2.Controls.Add(this.pnlChartHeader);
            this.splitMain.Size = new System.Drawing.Size(1032, 670);
            this.splitMain.SplitterDistance = 376;
            this.splitMain.SplitterWidth = 5;
            this.splitMain.TabIndex = 2;
            // 
            // dgvCasos
            // 
            this.dgvCasos.AllowUserToAddRows = false;
            this.dgvCasos.AllowUserToDeleteRows = false;
            this.dgvCasos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(246)))), ((int)(((byte)(233)))));
            this.dgvCasos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCasos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCasos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCasos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCasos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.dgvCasos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCasos.ColumnHeadersHeight = 32;
            this.dgvCasos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvCasos.ContextMenuStrip = this.menuCaso;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(175)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCasos.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCasos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCasos.EnableHeadersVisualStyles = false;
            this.dgvCasos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.dgvCasos.Location = new System.Drawing.Point(0, 36);
            this.dgvCasos.MultiSelect = false;
            this.dgvCasos.Name = "dgvCasos";
            this.dgvCasos.ReadOnly = true;
            this.dgvCasos.RowHeadersVisible = false;
            this.dgvCasos.RowTemplate.Height = 28;
            this.dgvCasos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCasos.Size = new System.Drawing.Size(1032, 304);
            this.dgvCasos.TabIndex = 1;
            this.dgvCasos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCasos_CellDoubleClick);
            // 
            // menuCaso
            // 
            this.menuCaso.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuAbrirAnalise,
            this.mnuComparacao,
            this.mnuEditor,
            this.mnuSeparador1,
            this.mnuDetalhes,
            this.mnuHistorico,
            this.mnuParametros});
            this.menuCaso.Name = "menuCaso";
            this.menuCaso.Size = new System.Drawing.Size(215, 142);
            // 
            // mnuAbrirAnalise
            // 
            this.mnuAbrirAnalise.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.mnuAbrirAnalise.Name = "mnuAbrirAnalise";
            this.mnuAbrirAnalise.Size = new System.Drawing.Size(214, 22);
            this.mnuAbrirAnalise.Text = "Abrir Análise Pericial (QC)";
            this.mnuAbrirAnalise.Click += new System.EventHandler(this.btnAbrirCasoSelecionado_Click);
            // 
            // mnuComparacao
            // 
            this.mnuComparacao.Name = "mnuComparacao";
            this.mnuComparacao.Size = new System.Drawing.Size(214, 22);
            this.mnuComparacao.Text = "Comparação Biométrica";
            this.mnuComparacao.Click += new System.EventHandler(this.btnCompararTopo_Click);
            // 
            // mnuEditor
            // 
            this.mnuEditor.Name = "mnuEditor";
            this.mnuEditor.Size = new System.Drawing.Size(214, 22);
            this.mnuEditor.Text = "Editor de Impressão";
            this.mnuEditor.Click += new System.EventHandler(this.mnuEditor_Click);
            // 
            // mnuSeparador1
            // 
            this.mnuSeparador1.Name = "mnuSeparador1";
            this.mnuSeparador1.Size = new System.Drawing.Size(211, 6);
            // 
            // mnuDetalhes
            // 
            this.mnuDetalhes.Name = "mnuDetalhes";
            this.mnuDetalhes.Size = new System.Drawing.Size(214, 22);
            this.mnuDetalhes.Text = "Detalhes da Transação";
            this.mnuDetalhes.Click += new System.EventHandler(this.btnDetalhesTopo_Click);
            // 
            // mnuHistorico
            // 
            this.mnuHistorico.Name = "mnuHistorico";
            this.mnuHistorico.Size = new System.Drawing.Size(214, 22);
            this.mnuHistorico.Text = "Histórico da Transação";
            this.mnuHistorico.Click += new System.EventHandler(this.btnHistoricoTopo_Click);
            // 
            // mnuParametros
            // 
            this.mnuParametros.Name = "mnuParametros";
            this.mnuParametros.Size = new System.Drawing.Size(214, 22);
            this.mnuParametros.Text = "Parâmetros de Pesquisa";
            this.mnuParametros.Click += new System.EventHandler(this.mnuParametros_Click);
            // 
            // pnlMiddleBar
            // 
            this.pnlMiddleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(222)))), ((int)(((byte)(204)))));
            this.pnlMiddleBar.Controls.Add(this.btnActualizar);
            this.pnlMiddleBar.Controls.Add(this.lblTotalSelecionado);
            this.pnlMiddleBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMiddleBar.Location = new System.Drawing.Point(0, 340);
            this.pnlMiddleBar.Name = "pnlMiddleBar";
            this.pnlMiddleBar.Size = new System.Drawing.Size(1032, 36);
            this.pnlMiddleBar.TabIndex = 2;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.BackColor = System.Drawing.Color.White;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnActualizar.Location = new System.Drawing.Point(926, 5);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(94, 26);
            this.btnActualizar.TabIndex = 1;
            this.btnActualizar.Text = "Atualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblTotalSelecionado
            // 
            this.lblTotalSelecionado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTotalSelecionado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalSelecionado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblTotalSelecionado.Location = new System.Drawing.Point(0, 0);
            this.lblTotalSelecionado.Name = "lblTotalSelecionado";
            this.lblTotalSelecionado.Size = new System.Drawing.Size(1032, 36);
            this.lblTotalSelecionado.TabIndex = 0;
            this.lblTotalSelecionado.Text = "0";
            this.lblTotalSelecionado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlTopGridHeader
            // 
            this.pnlTopGridHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.pnlTopGridHeader.Controls.Add(this.lblListaTrabalhoTitulo);
            this.pnlTopGridHeader.Controls.Add(this.btnCompararTopo);
            this.pnlTopGridHeader.Controls.Add(this.btnHistoricoTopo);
            this.pnlTopGridHeader.Controls.Add(this.btnDetalhesTopo);
            this.pnlTopGridHeader.Controls.Add(this.btnAbrirCasoSelecionado);
            this.pnlTopGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopGridHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopGridHeader.Name = "pnlTopGridHeader";
            this.pnlTopGridHeader.Size = new System.Drawing.Size(1032, 36);
            this.pnlTopGridHeader.TabIndex = 0;
            // 
            // lblListaTrabalhoTitulo
            // 
            this.lblListaTrabalhoTitulo.AutoSize = true;
            this.lblListaTrabalhoTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblListaTrabalhoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblListaTrabalhoTitulo.Location = new System.Drawing.Point(12, 9);
            this.lblListaTrabalhoTitulo.Name = "lblListaTrabalhoTitulo";
            this.lblListaTrabalhoTitulo.Size = new System.Drawing.Size(114, 17);
            this.lblListaTrabalhoTitulo.TabIndex = 0;
            this.lblListaTrabalhoTitulo.Text = "Lista de Trabalho";
            // 
            // btnCompararTopo
            // 
            this.btnCompararTopo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompararTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCompararTopo.FlatAppearance.BorderSize = 0;
            this.btnCompararTopo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompararTopo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnCompararTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnCompararTopo.Location = new System.Drawing.Point(784, 5);
            this.btnCompararTopo.Name = "btnCompararTopo";
            this.btnCompararTopo.Size = new System.Drawing.Size(96, 26);
            this.btnCompararTopo.TabIndex = 3;
            this.btnCompararTopo.Text = "Comparar";
            this.btnCompararTopo.UseVisualStyleBackColor = false;
            this.btnCompararTopo.Click += new System.EventHandler(this.btnCompararTopo_Click);
            // 
            // btnHistoricoTopo
            // 
            this.btnHistoricoTopo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHistoricoTopo.BackColor = System.Drawing.Color.White;
            this.btnHistoricoTopo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnHistoricoTopo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistoricoTopo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnHistoricoTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnHistoricoTopo.Location = new System.Drawing.Point(694, 5);
            this.btnHistoricoTopo.Name = "btnHistoricoTopo";
            this.btnHistoricoTopo.Size = new System.Drawing.Size(84, 26);
            this.btnHistoricoTopo.TabIndex = 2;
            this.btnHistoricoTopo.Text = "Histórico";
            this.btnHistoricoTopo.UseVisualStyleBackColor = false;
            this.btnHistoricoTopo.Click += new System.EventHandler(this.btnHistoricoTopo_Click);
            // 
            // btnDetalhesTopo
            // 
            this.btnDetalhesTopo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDetalhesTopo.BackColor = System.Drawing.Color.White;
            this.btnDetalhesTopo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnDetalhesTopo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetalhesTopo.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnDetalhesTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnDetalhesTopo.Location = new System.Drawing.Point(604, 5);
            this.btnDetalhesTopo.Name = "btnDetalhesTopo";
            this.btnDetalhesTopo.Size = new System.Drawing.Size(84, 26);
            this.btnDetalhesTopo.TabIndex = 1;
            this.btnDetalhesTopo.Text = "Detalhes";
            this.btnDetalhesTopo.UseVisualStyleBackColor = false;
            this.btnDetalhesTopo.Click += new System.EventHandler(this.btnDetalhesTopo_Click);
            // 
            // btnAbrirCasoSelecionado
            // 
            this.btnAbrirCasoSelecionado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAbrirCasoSelecionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnAbrirCasoSelecionado.FlatAppearance.BorderSize = 0;
            this.btnAbrirCasoSelecionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirCasoSelecionado.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnAbrirCasoSelecionado.ForeColor = System.Drawing.Color.White;
            this.btnAbrirCasoSelecionado.Location = new System.Drawing.Point(886, 5);
            this.btnAbrirCasoSelecionado.Name = "btnAbrirCasoSelecionado";
            this.btnAbrirCasoSelecionado.Size = new System.Drawing.Size(134, 26);
            this.btnAbrirCasoSelecionado.TabIndex = 4;
            this.btnAbrirCasoSelecionado.Text = "Analisar (QC)";
            this.btnAbrirCasoSelecionado.UseVisualStyleBackColor = false;
            this.btnAbrirCasoSelecionado.Click += new System.EventHandler(this.btnAbrirCasoSelecionado_Click);
            // 
            // pnlChartCanvas
            // 
            this.pnlChartCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCanvas.Location = new System.Drawing.Point(0, 28);
            this.pnlChartCanvas.Name = "pnlChartCanvas";
            this.pnlChartCanvas.Size = new System.Drawing.Size(1032, 261);
            this.pnlChartCanvas.TabIndex = 1;
            this.pnlChartCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartCanvas_Paint);
            this.pnlChartCanvas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlChartCanvas_MouseClick);
            this.pnlChartCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlChartCanvas_MouseMove);
            // 
            // pnlChartHeader
            // 
            this.pnlChartHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlChartHeader.Controls.Add(this.lblChartLegend);
            this.pnlChartHeader.Controls.Add(this.lblChartTitle);
            this.pnlChartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChartHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlChartHeader.Name = "pnlChartHeader";
            this.pnlChartHeader.Size = new System.Drawing.Size(1032, 28);
            this.pnlChartHeader.TabIndex = 0;
            // 
            // lblChartLegend
            // 
            this.lblChartLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChartLegend.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblChartLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(220)))), ((int)(((byte)(204)))));
            this.lblChartLegend.Location = new System.Drawing.Point(590, 6);
            this.lblChartLegend.Name = "lblChartLegend";
            this.lblChartLegend.Size = new System.Drawing.Size(430, 16);
            this.lblChartLegend.TabIndex = 1;
            this.lblChartLegend.Text = "Clique numa barra para filtrar a Lista de Trabalho por fila";
            this.lblChartLegend.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblChartTitle.Location = new System.Drawing.Point(10, 6);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(30, 15);
            this.lblChartTitle.TabIndex = 0;
            this.lblChartTitle.Text = "Filas";
            // 
            // PeritoDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlLeftFilter);
            this.Controls.Add(this.pnlTopHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(960, 600);
            this.Name = "PeritoDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIBINAC | SERNIC — Revisor Pericial";
            this.Load += new System.EventHandler(this.PeritoDashboardForm_Load);
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlLeftFilter.ResumeLayout(false);
            this.pnlCamposFiltro.ResumeLayout(false);
            this.pnlCamposFiltro.PerformLayout();
            this.pnlFavoritosCabecalho.ResumeLayout(false);
            this.pnlFavoritosCabecalho.PerformLayout();
            this.pnlFiltroCabecalho.ResumeLayout(false);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).EndInit();
            this.menuCaso.ResumeLayout(false);
            this.pnlMiddleBar.ResumeLayout(false);
            this.pnlTopGridHeader.ResumeLayout(false);
            this.pnlTopGridHeader.PerformLayout();
            this.pnlChartHeader.ResumeLayout(false);
            this.pnlChartHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Panel pnlFileteOuro;
        private System.Windows.Forms.ComboBox cmbFonteTopo;
        private System.Windows.Forms.Button btnPesquisaTopo;
        private System.Windows.Forms.Button btnGestaoPessoas;
        private System.Windows.Forms.Label lblUsuarioLogado;
        private System.Windows.Forms.Button btnSairSessao;
        private System.Windows.Forms.Panel pnlLeftFilter;
        private System.Windows.Forms.Label lblFontesTitulo;
        private System.Windows.Forms.ListBox lstFontesDados;
        private System.Windows.Forms.Panel pnlFiltroCabecalho;
        private System.Windows.Forms.Label lblFiltroTitulo;
        private System.Windows.Forms.Panel pnlFavoritosCabecalho;
        private System.Windows.Forms.Label lblFavoritos;
        private System.Windows.Forms.Button btnAtualizarFavoritos;
        private System.Windows.Forms.ListBox lstFavoritos;
        private System.Windows.Forms.Panel pnlCamposFiltro;
        private System.Windows.Forms.Label lblFiltroId;
        private System.Windows.Forms.TextBox txtFiltroId;
        private System.Windows.Forms.Label lblFiltroDossier;
        private System.Windows.Forms.TextBox txtFiltroDossier;
        private System.Windows.Forms.Label lblFiltroTipo;
        private System.Windows.Forms.TextBox txtFiltroTipo;
        private System.Windows.Forms.Label lblFiltroData;
        private System.Windows.Forms.TextBox txtFiltroData;
        private System.Windows.Forms.Label lblFiltroPrioridade;
        private System.Windows.Forms.TextBox txtFiltroPrioridade;
        private System.Windows.Forms.Label lblFiltroUsuario;
        private System.Windows.Forms.TextBox txtFiltroUsuario;
        private System.Windows.Forms.Label lblFiltroEstado;
        private System.Windows.Forms.TextBox txtFiltroEstado;
        private System.Windows.Forms.Label lblFiltroNota;
        private System.Windows.Forms.ComboBox cmbFiltroNota;
        private System.Windows.Forms.Button btnGuardarFiltro;
        private System.Windows.Forms.Button btnLimparFiltro;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel pnlTopGridHeader;
        private System.Windows.Forms.Label lblListaTrabalhoTitulo;
        private System.Windows.Forms.Button btnDetalhesTopo;
        private System.Windows.Forms.Button btnHistoricoTopo;
        private System.Windows.Forms.Button btnCompararTopo;
        private System.Windows.Forms.Button btnAbrirCasoSelecionado;
        private System.Windows.Forms.DataGridView dgvCasos;
        private System.Windows.Forms.Panel pnlMiddleBar;
        private System.Windows.Forms.Label lblTotalSelecionado;
        private System.Windows.Forms.Button btnActualizar;
        private System.Windows.Forms.Panel pnlChartHeader;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartLegend;
        private System.Windows.Forms.Panel pnlChartCanvas;
        private System.Windows.Forms.ContextMenuStrip menuCaso;
        private System.Windows.Forms.ToolStripMenuItem mnuAbrirAnalise;
        private System.Windows.Forms.ToolStripMenuItem mnuComparacao;
        private System.Windows.Forms.ToolStripMenuItem mnuEditor;
        private System.Windows.Forms.ToolStripSeparator mnuSeparador1;
        private System.Windows.Forms.ToolStripMenuItem mnuDetalhes;
        private System.Windows.Forms.ToolStripMenuItem mnuHistorico;
        private System.Windows.Forms.ToolStripMenuItem mnuParametros;
        private System.Windows.Forms.ToolTip dicas;
    }
}
