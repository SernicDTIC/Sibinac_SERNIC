namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormNovaAquisicao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormNovaAquisicao));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblEtapaBadge = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.pnlEtapas = new System.Windows.Forms.Panel();
            this.lstEtapas = new System.Windows.Forms.ListBox();
            this.pnlCaptura = new System.Windows.Forms.Panel();
            this.picPreview = new System.Windows.Forms.PictureBox();
            this.pnlMedidoresPosicao = new System.Windows.Forms.Panel();
            this.lblStatusPosicao = new System.Windows.Forms.Label();
            this.lblMetricaPosicao = new System.Windows.Forms.Label();
            this.pbPosicao = new System.Windows.Forms.ProgressBar();
            this.lblMetricaQualidadeCam = new System.Windows.Forms.Label();
            this.pbQualidadeCam = new System.Windows.Forms.ProgressBar();
            this.pnlAcoesCaptura = new System.Windows.Forms.Panel();
            this.btnCapturarScanner = new System.Windows.Forms.Button();
            this.btnCarregarImagem = new System.Windows.Forms.Button();
            this.btnEditarImagem = new System.Windows.Forms.Button();
            this.lblQualidade = new System.Windows.Forms.Label();
            this.pbQualidade = new System.Windows.Forms.ProgressBar();
            this._pnlDispositivos = new System.Windows.Forms.Panel();
            this.lblScanner = new System.Windows.Forms.Label();
            this._cmbDispositivoBiometrico = new System.Windows.Forms.ComboBox();
            this.lblCam = new System.Windows.Forms.Label();
            this._cmbCamera = new System.Windows.Forms.ComboBox();
            this._btnAtualizarDispositivos = new System.Windows.Forms.Button();
            this._btnPreVisualizarCamera = new System.Windows.Forms.Button();
            this._btnCapturarCamera = new System.Windows.Forms.Button();
            this._lblEstadoDispositivos = new System.Windows.Forms.Label();
            this.lblInstrucao = new System.Windows.Forms.Label();
            this.pnlDemograficos = new System.Windows.Forms.Panel();
            this.tblDemograficos = new System.Windows.Forms.TableLayoutPanel();
            this.lblCadastro = new System.Windows.Forms.Label();
            this.txtCadastro = new System.Windows.Forms.TextBox();
            this.lblRegisto = new System.Windows.Forms.Label();
            this.txtRegisto = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblBI = new System.Windows.Forms.Label();
            this.txtBI = new System.Windows.Forms.TextBox();
            this.lblPai = new System.Windows.Forms.Label();
            this.txtPai = new System.Windows.Forms.TextBox();
            this.lblMae = new System.Windows.Forms.Label();
            this.txtMae = new System.Windows.Forms.TextBox();
            this.lblNasc = new System.Windows.Forms.Label();
            this.txtNasc = new System.Windows.Forms.TextBox();
            this.lblNac = new System.Windows.Forms.Label();
            this.txtNac = new System.Windows.Forms.TextBox();
            this.lblNat = new System.Windows.Forms.Label();
            this.txtNat = new System.Windows.Forms.TextBox();
            this.lblProv = new System.Windows.Forms.Label();
            this.txtProv = new System.Windows.Forms.TextBox();
            this.lblDist = new System.Windows.Forms.Label();
            this.txtDist = new System.Windows.Forms.TextBox();
            this.lblPA = new System.Windows.Forms.Label();
            this.txtPA = new System.Windows.Forms.TextBox();
            this.lblLoc = new System.Windows.Forms.Label();
            this.txtLoc = new System.Windows.Forms.TextBox();
            this.lblRes = new System.Windows.Forms.Label();
            this.txtRes = new System.Windows.Forms.TextBox();
            this.lblSexo = new System.Windows.Forms.Label();
            this._cmbSexo = new System.Windows.Forms.ComboBox();
            this.lblEstadoCivil = new System.Windows.Forms.Label();
            this._cmbEstadoCivil = new System.Windows.Forms.ComboBox();
            this.lblLocalTrabalho = new System.Windows.Forms.Label();
            this.txtLocalTrabalho = new System.Windows.Forms.TextBox();
            this.lblDataIdent = new System.Windows.Forms.Label();
            this.txtDataIdent = new System.Windows.Forms.TextBox();
            this.lblEntidadeIdent = new System.Windows.Forms.Label();
            this.txtEntidadeIdent = new System.Windows.Forms.TextBox();
            this.lblEndTrabalho = new System.Windows.Forms.Label();
            this.txtEndTrabalho = new System.Windows.Forms.TextBox();
            this.lblMotivo = new System.Windows.Forms.Label();
            this.txtMotivo = new System.Windows.Forms.TextBox();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblAvisoBloqueio = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnProximo = new System.Windows.Forms.Button();
            this.btnSubmeter = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.pnlEtapas.SuspendLayout();
            this.pnlCaptura.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.pnlMedidoresPosicao.SuspendLayout();
            this.pnlAcoesCaptura.SuspendLayout();
            this._pnlDispositivos.SuspendLayout();
            this.pnlDemograficos.SuspendLayout();
            this.tblDemograficos.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblEtapaBadge);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1200, 54);
            this.pnlTopo.TabIndex = 4;
            // 
            // lblEtapaBadge
            // 
            this.lblEtapaBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblEtapaBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblEtapaBadge.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblEtapaBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblEtapaBadge.Location = new System.Drawing.Point(1000, 12);
            this.lblEtapaBadge.Name = "lblEtapaBadge";
            this.lblEtapaBadge.Size = new System.Drawing.Size(184, 28);
            this.lblEtapaBadge.TabIndex = 0;
            this.lblEtapaBadge.Text = "Etapa 1 / 13";
            this.lblEtapaBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 13);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(324, 21);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Nova Aquisição ao Vivo — SERNIC / DIRP";
            // 
            // pnlFilete
            // 
            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Location = new System.Drawing.Point(0, 51);
            this.pnlFilete.Name = "pnlFilete";
            this.pnlFilete.Size = new System.Drawing.Size(1200, 3);
            this.pnlFilete.TabIndex = 2;
            // 
            // pnlEtapas
            // 
            this.pnlEtapas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlEtapas.Controls.Add(this.lstEtapas);
            this.pnlEtapas.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlEtapas.Location = new System.Drawing.Point(0, 54);
            this.pnlEtapas.Name = "pnlEtapas";
            this.pnlEtapas.Padding = new System.Windows.Forms.Padding(8);
            this.pnlEtapas.Size = new System.Drawing.Size(270, 590);
            this.pnlEtapas.TabIndex = 2;
            // 
            // lstEtapas
            // 
            this.lstEtapas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.lstEtapas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstEtapas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstEtapas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstEtapas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstEtapas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstEtapas.IntegralHeight = false;
            this.lstEtapas.ItemHeight = 46;
            this.lstEtapas.Location = new System.Drawing.Point(8, 8);
            this.lstEtapas.Name = "lstEtapas";
            this.lstEtapas.Size = new System.Drawing.Size(254, 574);
            this.lstEtapas.TabIndex = 0;
            this.lstEtapas.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.lstEtapas_DrawItem);
            this.lstEtapas.SelectedIndexChanged += new System.EventHandler(this.lstEtapas_SelectedIndexChanged);
            // 
            // pnlCaptura
            // 
            this.pnlCaptura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlCaptura.Controls.Add(this.picPreview);
            this.pnlCaptura.Controls.Add(this.pnlMedidoresPosicao);
            this.pnlCaptura.Controls.Add(this.pnlAcoesCaptura);
            this.pnlCaptura.Controls.Add(this._pnlDispositivos);
            this.pnlCaptura.Controls.Add(this.lblInstrucao);
            this.pnlCaptura.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCaptura.Location = new System.Drawing.Point(270, 54);
            this.pnlCaptura.Name = "pnlCaptura";
            this.pnlCaptura.Padding = new System.Windows.Forms.Padding(12);
            this.pnlCaptura.Size = new System.Drawing.Size(930, 590);
            this.pnlCaptura.TabIndex = 1;
            // 
            // picPreview
            // 
            this.picPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(19)))), ((int)(((byte)(16)))));
            this.picPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picPreview.Location = new System.Drawing.Point(12, 118);
            this.picPreview.Name = "picPreview";
            this.picPreview.Size = new System.Drawing.Size(906, 332);
            this.picPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.TabIndex = 0;
            this.picPreview.TabStop = false;
            this.picPreview.Paint += new System.Windows.Forms.PaintEventHandler(this.picPreview_Paint);
            // 
            // pnlMedidoresPosicao
            // 
            this.pnlMedidoresPosicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlMedidoresPosicao.Controls.Add(this.lblStatusPosicao);
            this.pnlMedidoresPosicao.Controls.Add(this.lblMetricaPosicao);
            this.pnlMedidoresPosicao.Controls.Add(this.pbPosicao);
            this.pnlMedidoresPosicao.Controls.Add(this.lblMetricaQualidadeCam);
            this.pnlMedidoresPosicao.Controls.Add(this.pbQualidadeCam);
            this.pnlMedidoresPosicao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlMedidoresPosicao.Location = new System.Drawing.Point(12, 450);
            this.pnlMedidoresPosicao.Name = "pnlMedidoresPosicao";
            this.pnlMedidoresPosicao.Padding = new System.Windows.Forms.Padding(10, 6, 10, 6);
            this.pnlMedidoresPosicao.Size = new System.Drawing.Size(906, 66);
            this.pnlMedidoresPosicao.TabIndex = 5;
            // 
            // lblStatusPosicao
            // 
            this.lblStatusPosicao.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStatusPosicao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusPosicao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblStatusPosicao.Location = new System.Drawing.Point(10, 6);
            this.lblStatusPosicao.Name = "lblStatusPosicao";
            this.lblStatusPosicao.Size = new System.Drawing.Size(886, 22);
            this.lblStatusPosicao.TabIndex = 0;
            this.lblStatusPosicao.Text = "POSICIONAMENTO: Aguardando câmara ativa para enquadramento de meio corpo...";
            this.lblStatusPosicao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblMetricaPosicao
            // 
            this.lblMetricaPosicao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMetricaPosicao.ForeColor = System.Drawing.Color.White;
            this.lblMetricaPosicao.Location = new System.Drawing.Point(415, 32);
            this.lblMetricaPosicao.Name = "lblMetricaPosicao";
            this.lblMetricaPosicao.Size = new System.Drawing.Size(250, 14);
            this.lblMetricaPosicao.TabIndex = 3;
            this.lblMetricaPosicao.Text = "Posição / Meio Corpo: 0%";
            // 
            // pbPosicao
            // 
            this.pbPosicao.Location = new System.Drawing.Point(415, 47);
            this.pbPosicao.Name = "pbPosicao";
            this.pbPosicao.Size = new System.Drawing.Size(400, 13);
            this.pbPosicao.TabIndex = 4;
            // 
            // lblMetricaQualidadeCam
            // 
            this.lblMetricaQualidadeCam.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMetricaQualidadeCam.ForeColor = System.Drawing.Color.White;
            this.lblMetricaQualidadeCam.Location = new System.Drawing.Point(10, 32);
            this.lblMetricaQualidadeCam.Name = "lblMetricaQualidadeCam";
            this.lblMetricaQualidadeCam.Size = new System.Drawing.Size(210, 14);
            this.lblMetricaQualidadeCam.TabIndex = 1;
            this.lblMetricaQualidadeCam.Text = "Qualidade Ótica: 0%";
            // 
            // pbQualidadeCam
            // 
            this.pbQualidadeCam.Location = new System.Drawing.Point(10, 47);
            this.pbQualidadeCam.Name = "pbQualidadeCam";
            this.pbQualidadeCam.Size = new System.Drawing.Size(375, 13);
            this.pbQualidadeCam.TabIndex = 2;
            // 
            // pnlAcoesCaptura
            // 
            this.pnlAcoesCaptura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlAcoesCaptura.Controls.Add(this.btnCapturarScanner);
            this.pnlAcoesCaptura.Controls.Add(this.btnCarregarImagem);
            this.pnlAcoesCaptura.Controls.Add(this.btnEditarImagem);
            this.pnlAcoesCaptura.Controls.Add(this.lblQualidade);
            this.pnlAcoesCaptura.Controls.Add(this.pbQualidade);
            this.pnlAcoesCaptura.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAcoesCaptura.Location = new System.Drawing.Point(12, 516);
            this.pnlAcoesCaptura.Name = "pnlAcoesCaptura";
            this.pnlAcoesCaptura.Size = new System.Drawing.Size(906, 62);
            this.pnlAcoesCaptura.TabIndex = 1;
            // 
            // btnCapturarScanner
            // 
            this.btnCapturarScanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnCapturarScanner.FlatAppearance.BorderSize = 0;
            this.btnCapturarScanner.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCapturarScanner.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCapturarScanner.ForeColor = System.Drawing.Color.White;
            this.btnCapturarScanner.Location = new System.Drawing.Point(10, 13);
            this.btnCapturarScanner.Name = "btnCapturarScanner";
            this.btnCapturarScanner.Size = new System.Drawing.Size(176, 36);
            this.btnCapturarScanner.TabIndex = 0;
            this.btnCapturarScanner.Text = "Capturar (IDEMIA)";
            this.btnCapturarScanner.UseVisualStyleBackColor = false;
            this.btnCapturarScanner.Click += new System.EventHandler(this.btnCapturarScanner_Click);
            // 
            // btnCarregarImagem
            // 
            this.btnCarregarImagem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCarregarImagem.FlatAppearance.BorderSize = 0;
            this.btnCarregarImagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarregarImagem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCarregarImagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnCarregarImagem.Location = new System.Drawing.Point(194, 13);
            this.btnCarregarImagem.Name = "btnCarregarImagem";
            this.btnCarregarImagem.Size = new System.Drawing.Size(148, 36);
            this.btnCarregarImagem.TabIndex = 1;
            this.btnCarregarImagem.Text = "Carregar Ficheiro";
            this.btnCarregarImagem.UseVisualStyleBackColor = false;
            this.btnCarregarImagem.Click += new System.EventHandler(this.btnCarregarImagem_Click);
            // 
            // btnEditarImagem
            // 
            this.btnEditarImagem.BackColor = System.Drawing.Color.White;
            this.btnEditarImagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditarImagem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEditarImagem.Location = new System.Drawing.Point(350, 13);
            this.btnEditarImagem.Name = "btnEditarImagem";
            this.btnEditarImagem.Size = new System.Drawing.Size(152, 36);
            this.btnEditarImagem.TabIndex = 2;
            this.btnEditarImagem.Text = "Editar / Melhorar";
            this.btnEditarImagem.UseVisualStyleBackColor = false;
            this.btnEditarImagem.Click += new System.EventHandler(this.btnEditarImagem_Click);
            // 
            // lblQualidade
            // 
            this.lblQualidade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQualidade.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblQualidade.Location = new System.Drawing.Point(648, 9);
            this.lblQualidade.Name = "lblQualidade";
            this.lblQualidade.Size = new System.Drawing.Size(248, 18);
            this.lblQualidade.TabIndex = 3;
            this.lblQualidade.Text = "Qualidade: Aguardando captura";
            this.lblQualidade.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pbQualidade
            // 
            this.pbQualidade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pbQualidade.Location = new System.Drawing.Point(648, 30);
            this.pbQualidade.Name = "pbQualidade";
            this.pbQualidade.Size = new System.Drawing.Size(248, 18);
            this.pbQualidade.TabIndex = 4;
            // 
            // _pnlDispositivos
            // 
            this._pnlDispositivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this._pnlDispositivos.Controls.Add(this.lblScanner);
            this._pnlDispositivos.Controls.Add(this._cmbDispositivoBiometrico);
            this._pnlDispositivos.Controls.Add(this.lblCam);
            this._pnlDispositivos.Controls.Add(this._cmbCamera);
            this._pnlDispositivos.Controls.Add(this._btnAtualizarDispositivos);
            this._pnlDispositivos.Controls.Add(this._btnPreVisualizarCamera);
            this._pnlDispositivos.Controls.Add(this._btnCapturarCamera);
            this._pnlDispositivos.Controls.Add(this._lblEstadoDispositivos);
            this._pnlDispositivos.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlDispositivos.Location = new System.Drawing.Point(12, 50);
            this._pnlDispositivos.Name = "_pnlDispositivos";
            this._pnlDispositivos.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this._pnlDispositivos.Size = new System.Drawing.Size(906, 68);
            this._pnlDispositivos.TabIndex = 3;
            // 
            // lblScanner
            // 
            this.lblScanner.AutoSize = true;
            this.lblScanner.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblScanner.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblScanner.Location = new System.Drawing.Point(10, 10);
            this.lblScanner.Name = "lblScanner";
            this.lblScanner.Size = new System.Drawing.Size(99, 15);
            this.lblScanner.TabIndex = 0;
            this.lblScanner.Text = "Leitor / Scanner:";
            // 
            // _cmbDispositivoBiometrico
            // 
            this._cmbDispositivoBiometrico.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbDispositivoBiometrico.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._cmbDispositivoBiometrico.Location = new System.Drawing.Point(112, 6);
            this._cmbDispositivoBiometrico.Name = "_cmbDispositivoBiometrico";
            this._cmbDispositivoBiometrico.Size = new System.Drawing.Size(235, 21);
            this._cmbDispositivoBiometrico.TabIndex = 1;
            // 
            // lblCam
            // 
            this.lblCam.AutoSize = true;
            this.lblCam.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCam.Location = new System.Drawing.Point(355, 10);
            this.lblCam.Name = "lblCam";
            this.lblCam.Size = new System.Drawing.Size(51, 15);
            this.lblCam.TabIndex = 2;
            this.lblCam.Text = "Câmara:";
            // 
            // _cmbCamera
            // 
            this._cmbCamera.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCamera.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._cmbCamera.Location = new System.Drawing.Point(412, 6);
            this._cmbCamera.Name = "_cmbCamera";
            this._cmbCamera.Size = new System.Drawing.Size(230, 21);
            this._cmbCamera.TabIndex = 3;
            // 
            // _btnAtualizarDispositivos
            // 
            this._btnAtualizarDispositivos.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAtualizarDispositivos.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._btnAtualizarDispositivos.Location = new System.Drawing.Point(650, 5);
            this._btnAtualizarDispositivos.Name = "_btnAtualizarDispositivos";
            this._btnAtualizarDispositivos.Size = new System.Drawing.Size(74, 24);
            this._btnAtualizarDispositivos.TabIndex = 4;
            this._btnAtualizarDispositivos.Text = "Detetar";
            this._btnAtualizarDispositivos.UseVisualStyleBackColor = true;
            // 
            // _btnPreVisualizarCamera
            // 
            this._btnPreVisualizarCamera.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnPreVisualizarCamera.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._btnPreVisualizarCamera.Location = new System.Drawing.Point(730, 5);
            this._btnPreVisualizarCamera.Name = "_btnPreVisualizarCamera";
            this._btnPreVisualizarCamera.Size = new System.Drawing.Size(96, 24);
            this._btnPreVisualizarCamera.TabIndex = 5;
            this._btnPreVisualizarCamera.Text = "Ligar Câmara";
            this._btnPreVisualizarCamera.UseVisualStyleBackColor = true;
            // 
            // _btnCapturarCamera
            // 
            this._btnCapturarCamera.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCapturarCamera.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this._btnCapturarCamera.Location = new System.Drawing.Point(832, 5);
            this._btnCapturarCamera.Name = "_btnCapturarCamera";
            this._btnCapturarCamera.Size = new System.Drawing.Size(112, 24);
            this._btnCapturarCamera.TabIndex = 6;
            this._btnCapturarCamera.Text = "Foto Meio Corpo";
            this._btnCapturarCamera.UseVisualStyleBackColor = true;
            // 
            // _lblEstadoDispositivos
            // 
            this._lblEstadoDispositivos.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this._lblEstadoDispositivos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(65)))), ((int)(((byte)(81)))));
            this._lblEstadoDispositivos.Location = new System.Drawing.Point(10, 38);
            this._lblEstadoDispositivos.Name = "_lblEstadoDispositivos";
            this._lblEstadoDispositivos.Size = new System.Drawing.Size(886, 22);
            this._lblEstadoDispositivos.TabIndex = 7;
            this._lblEstadoDispositivos.Text = "A verificar dispositivos instalados...";
            // 
            // lblInstrucao
            // 
            this.lblInstrucao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.lblInstrucao.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInstrucao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblInstrucao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblInstrucao.Location = new System.Drawing.Point(12, 12);
            this.lblInstrucao.Name = "lblInstrucao";
            this.lblInstrucao.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.lblInstrucao.Size = new System.Drawing.Size(906, 38);
            this.lblInstrucao.TabIndex = 2;
            this.lblInstrucao.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlDemograficos
            // 
            this.pnlDemograficos.AutoScroll = true;
            this.pnlDemograficos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlDemograficos.Controls.Add(this.tblDemograficos);
            this.pnlDemograficos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDemograficos.Location = new System.Drawing.Point(270, 54);
            this.pnlDemograficos.Name = "pnlDemograficos";
            this.pnlDemograficos.Padding = new System.Windows.Forms.Padding(18, 12, 18, 12);
            this.pnlDemograficos.Size = new System.Drawing.Size(930, 590);
            this.pnlDemograficos.TabIndex = 0;
            this.pnlDemograficos.Visible = false;
            // 
            // tblDemograficos
            // 
            this.tblDemograficos.AutoSize = true;
            this.tblDemograficos.ColumnCount = 4;
            this.tblDemograficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tblDemograficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDemograficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 165F));
            this.tblDemograficos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblDemograficos.Controls.Add(this.lblCadastro, 0, 0);
            this.tblDemograficos.Controls.Add(this.txtCadastro, 1, 0);
            this.tblDemograficos.Controls.Add(this.lblRegisto, 2, 0);
            this.tblDemograficos.Controls.Add(this.txtRegisto, 3, 0);
            this.tblDemograficos.Controls.Add(this.lblNome, 0, 1);
            this.tblDemograficos.Controls.Add(this.txtNome, 1, 1);
            this.tblDemograficos.Controls.Add(this.lblBI, 2, 1);
            this.tblDemograficos.Controls.Add(this.txtBI, 3, 1);
            this.tblDemograficos.Controls.Add(this.lblPai, 0, 2);
            this.tblDemograficos.Controls.Add(this.txtPai, 1, 2);
            this.tblDemograficos.Controls.Add(this.lblMae, 2, 2);
            this.tblDemograficos.Controls.Add(this.txtMae, 3, 2);
            this.tblDemograficos.Controls.Add(this.lblNasc, 0, 3);
            this.tblDemograficos.Controls.Add(this.txtNasc, 1, 3);
            this.tblDemograficos.Controls.Add(this.lblNac, 2, 3);
            this.tblDemograficos.Controls.Add(this.txtNac, 3, 3);
            this.tblDemograficos.Controls.Add(this.lblNat, 0, 4);
            this.tblDemograficos.Controls.Add(this.txtNat, 1, 4);
            this.tblDemograficos.Controls.Add(this.lblProv, 2, 4);
            this.tblDemograficos.Controls.Add(this.txtProv, 3, 4);
            this.tblDemograficos.Controls.Add(this.lblDist, 0, 5);
            this.tblDemograficos.Controls.Add(this.txtDist, 1, 5);
            this.tblDemograficos.Controls.Add(this.lblPA, 2, 5);
            this.tblDemograficos.Controls.Add(this.txtPA, 3, 5);
            this.tblDemograficos.Controls.Add(this.lblLoc, 0, 6);
            this.tblDemograficos.Controls.Add(this.txtLoc, 1, 6);
            this.tblDemograficos.Controls.Add(this.lblRes, 2, 6);
            this.tblDemograficos.Controls.Add(this.txtRes, 3, 6);
            this.tblDemograficos.Controls.Add(this.lblSexo, 0, 7);
            this.tblDemograficos.Controls.Add(this._cmbSexo, 1, 7);
            this.tblDemograficos.Controls.Add(this.lblEstadoCivil, 2, 7);
            this.tblDemograficos.Controls.Add(this._cmbEstadoCivil, 3, 7);
            this.tblDemograficos.Controls.Add(this.lblLocalTrabalho, 0, 8);
            this.tblDemograficos.Controls.Add(this.txtLocalTrabalho, 1, 8);
            this.tblDemograficos.Controls.Add(this.lblDataIdent, 2, 8);
            this.tblDemograficos.Controls.Add(this.txtDataIdent, 3, 8);
            this.tblDemograficos.Controls.Add(this.lblEntidadeIdent, 0, 9);
            this.tblDemograficos.Controls.Add(this.txtEntidadeIdent, 1, 9);
            this.tblDemograficos.Controls.Add(this.lblEndTrabalho, 2, 9);
            this.tblDemograficos.Controls.Add(this.txtEndTrabalho, 3, 9);
            this.tblDemograficos.Controls.Add(this.lblMotivo, 0, 10);
            this.tblDemograficos.Controls.Add(this.txtMotivo, 1, 10);
            this.tblDemograficos.Dock = System.Windows.Forms.DockStyle.Top;
            this.tblDemograficos.Location = new System.Drawing.Point(18, 12);
            this.tblDemograficos.Name = "tblDemograficos";
            this.tblDemograficos.Padding = new System.Windows.Forms.Padding(4);
            this.tblDemograficos.RowCount = 11;
            this.tblDemograficos.Size = new System.Drawing.Size(894, 393);
            this.tblDemograficos.TabIndex = 0;
            // 
            // lblCadastro
            // 
            this.lblCadastro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblCadastro.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCadastro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCadastro.Location = new System.Drawing.Point(6, 10);
            this.lblCadastro.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblCadastro.Name = "lblCadastro";
            this.lblCadastro.Size = new System.Drawing.Size(157, 23);
            this.lblCadastro.TabIndex = 0;
            this.lblCadastro.Text = "Nº de Cadastro";
            this.lblCadastro.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtCadastro
            // 
            this.txtCadastro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCadastro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCadastro.Location = new System.Drawing.Point(173, 10);
            this.txtCadastro.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtCadastro.Name = "txtCadastro";
            this.txtCadastro.Size = new System.Drawing.Size(266, 20);
            this.txtCadastro.TabIndex = 1;
            // 
            // lblRegisto
            // 
            this.lblRegisto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRegisto.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRegisto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblRegisto.Location = new System.Drawing.Point(449, 10);
            this.lblRegisto.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblRegisto.Name = "lblRegisto";
            this.lblRegisto.Size = new System.Drawing.Size(157, 23);
            this.lblRegisto.TabIndex = 2;
            this.lblRegisto.Text = "Nº de Registo";
            this.lblRegisto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRegisto
            // 
            this.txtRegisto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRegisto.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRegisto.Location = new System.Drawing.Point(616, 10);
            this.txtRegisto.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtRegisto.Name = "txtRegisto";
            this.txtRegisto.Size = new System.Drawing.Size(266, 20);
            this.txtRegisto.TabIndex = 3;
            // 
            // lblNome
            // 
            this.lblNome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNome.Location = new System.Drawing.Point(6, 45);
            this.lblNome.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(157, 23);
            this.lblNome.TabIndex = 4;
            this.lblNome.Text = "Nome Completo *";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNome
            // 
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNome.Location = new System.Drawing.Point(173, 45);
            this.txtNome.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(266, 20);
            this.txtNome.TabIndex = 5;
            // 
            // lblBI
            // 
            this.lblBI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblBI.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBI.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblBI.Location = new System.Drawing.Point(449, 45);
            this.lblBI.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblBI.Name = "lblBI";
            this.lblBI.Size = new System.Drawing.Size(157, 23);
            this.lblBI.TabIndex = 6;
            this.lblBI.Text = "B.I. Nº *";
            this.lblBI.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtBI
            // 
            this.txtBI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBI.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtBI.Location = new System.Drawing.Point(616, 45);
            this.txtBI.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtBI.Name = "txtBI";
            this.txtBI.Size = new System.Drawing.Size(266, 20);
            this.txtBI.TabIndex = 7;
            // 
            // lblPai
            // 
            this.lblPai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPai.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblPai.Location = new System.Drawing.Point(6, 80);
            this.lblPai.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblPai.Name = "lblPai";
            this.lblPai.Size = new System.Drawing.Size(157, 23);
            this.lblPai.TabIndex = 8;
            this.lblPai.Text = "Filho de (Pai)";
            this.lblPai.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPai
            // 
            this.txtPai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPai.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPai.Location = new System.Drawing.Point(173, 80);
            this.txtPai.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtPai.Name = "txtPai";
            this.txtPai.Size = new System.Drawing.Size(266, 20);
            this.txtPai.TabIndex = 9;
            // 
            // lblMae
            // 
            this.lblMae.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMae.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMae.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblMae.Location = new System.Drawing.Point(449, 80);
            this.lblMae.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblMae.Name = "lblMae";
            this.lblMae.Size = new System.Drawing.Size(157, 23);
            this.lblMae.TabIndex = 10;
            this.lblMae.Text = "e de (Mãe)";
            this.lblMae.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMae
            // 
            this.txtMae.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMae.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMae.Location = new System.Drawing.Point(616, 80);
            this.txtMae.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtMae.Name = "txtMae";
            this.txtMae.Size = new System.Drawing.Size(266, 20);
            this.txtMae.TabIndex = 11;
            // 
            // lblNasc
            // 
            this.lblNasc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNasc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNasc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNasc.Location = new System.Drawing.Point(6, 115);
            this.lblNasc.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblNasc.Name = "lblNasc";
            this.lblNasc.Size = new System.Drawing.Size(157, 23);
            this.lblNasc.TabIndex = 12;
            this.lblNasc.Text = "Data de Nascimento";
            this.lblNasc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNasc
            // 
            this.txtNasc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNasc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNasc.Location = new System.Drawing.Point(173, 115);
            this.txtNasc.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtNasc.Name = "txtNasc";
            this.txtNasc.Size = new System.Drawing.Size(266, 20);
            this.txtNasc.TabIndex = 13;
            // 
            // lblNac
            // 
            this.lblNac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNac.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNac.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNac.Location = new System.Drawing.Point(449, 115);
            this.lblNac.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblNac.Name = "lblNac";
            this.lblNac.Size = new System.Drawing.Size(157, 23);
            this.lblNac.TabIndex = 14;
            this.lblNac.Text = "Nacionalidade";
            this.lblNac.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNac
            // 
            this.txtNac.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNac.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNac.Location = new System.Drawing.Point(616, 115);
            this.txtNac.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtNac.Name = "txtNac";
            this.txtNac.Size = new System.Drawing.Size(266, 20);
            this.txtNac.TabIndex = 15;
            this.txtNac.Text = "MOÇAMBICANA";
            // 
            // lblNat
            // 
            this.lblNat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblNat.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNat.Location = new System.Drawing.Point(6, 150);
            this.lblNat.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblNat.Name = "lblNat";
            this.lblNat.Size = new System.Drawing.Size(157, 23);
            this.lblNat.TabIndex = 16;
            this.lblNat.Text = "Natural de";
            this.lblNat.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNat
            // 
            this.txtNat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtNat.Location = new System.Drawing.Point(173, 150);
            this.txtNat.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtNat.Name = "txtNat";
            this.txtNat.Size = new System.Drawing.Size(266, 20);
            this.txtNat.TabIndex = 17;
            // 
            // lblProv
            // 
            this.lblProv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblProv.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblProv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblProv.Location = new System.Drawing.Point(449, 150);
            this.lblProv.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblProv.Name = "lblProv";
            this.lblProv.Size = new System.Drawing.Size(157, 23);
            this.lblProv.TabIndex = 18;
            this.lblProv.Text = "Província de";
            this.lblProv.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtProv
            // 
            this.txtProv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtProv.Location = new System.Drawing.Point(616, 150);
            this.txtProv.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtProv.Name = "txtProv";
            this.txtProv.Size = new System.Drawing.Size(266, 20);
            this.txtProv.TabIndex = 19;
            // 
            // lblDist
            // 
            this.lblDist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDist.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblDist.Location = new System.Drawing.Point(6, 185);
            this.lblDist.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblDist.Name = "lblDist";
            this.lblDist.Size = new System.Drawing.Size(157, 23);
            this.lblDist.TabIndex = 20;
            this.lblDist.Text = "Distrito";
            this.lblDist.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDist
            // 
            this.txtDist.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDist.Location = new System.Drawing.Point(173, 185);
            this.txtDist.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtDist.Name = "txtDist";
            this.txtDist.Size = new System.Drawing.Size(266, 20);
            this.txtDist.TabIndex = 21;
            // 
            // lblPA
            // 
            this.lblPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblPA.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPA.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblPA.Location = new System.Drawing.Point(449, 185);
            this.lblPA.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblPA.Name = "lblPA";
            this.lblPA.Size = new System.Drawing.Size(157, 23);
            this.lblPA.TabIndex = 22;
            this.lblPA.Text = "Posto Administrativo";
            this.lblPA.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPA
            // 
            this.txtPA.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtPA.Location = new System.Drawing.Point(616, 185);
            this.txtPA.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtPA.Name = "txtPA";
            this.txtPA.Size = new System.Drawing.Size(266, 20);
            this.txtPA.TabIndex = 23;
            // 
            // lblLoc
            // 
            this.lblLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLoc.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLoc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblLoc.Location = new System.Drawing.Point(6, 220);
            this.lblLoc.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblLoc.Name = "lblLoc";
            this.lblLoc.Size = new System.Drawing.Size(157, 23);
            this.lblLoc.TabIndex = 24;
            this.lblLoc.Text = "Localidade";
            this.lblLoc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLoc
            // 
            this.txtLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoc.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLoc.Location = new System.Drawing.Point(173, 220);
            this.txtLoc.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtLoc.Name = "txtLoc";
            this.txtLoc.Size = new System.Drawing.Size(266, 20);
            this.txtLoc.TabIndex = 25;
            // 
            // lblRes
            // 
            this.lblRes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRes.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblRes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblRes.Location = new System.Drawing.Point(449, 220);
            this.lblRes.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblRes.Name = "lblRes";
            this.lblRes.Size = new System.Drawing.Size(157, 23);
            this.lblRes.TabIndex = 26;
            this.lblRes.Text = "Residência";
            this.lblRes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtRes
            // 
            this.txtRes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRes.Location = new System.Drawing.Point(616, 220);
            this.txtRes.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtRes.Name = "txtRes";
            this.txtRes.Size = new System.Drawing.Size(266, 20);
            this.txtRes.TabIndex = 27;
            // 
            // lblSexo
            // 
            this.lblSexo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblSexo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSexo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblSexo.Location = new System.Drawing.Point(6, 255);
            this.lblSexo.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(157, 23);
            this.lblSexo.TabIndex = 28;
            this.lblSexo.Text = "Sexo";
            this.lblSexo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _cmbSexo
            // 
            this._cmbSexo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbSexo.Items.AddRange(new object[] {
            "Masculino",
            "Feminino"});
            this._cmbSexo.Location = new System.Drawing.Point(173, 255);
            this._cmbSexo.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this._cmbSexo.Name = "_cmbSexo";
            this._cmbSexo.Size = new System.Drawing.Size(266, 21);
            this._cmbSexo.TabIndex = 29;
            // 
            // lblEstadoCivil
            // 
            this.lblEstadoCivil.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEstadoCivil.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEstadoCivil.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblEstadoCivil.Location = new System.Drawing.Point(449, 255);
            this.lblEstadoCivil.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblEstadoCivil.Name = "lblEstadoCivil";
            this.lblEstadoCivil.Size = new System.Drawing.Size(157, 23);
            this.lblEstadoCivil.TabIndex = 30;
            this.lblEstadoCivil.Text = "Estado Civil";
            this.lblEstadoCivil.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _cmbEstadoCivil
            // 
            this._cmbEstadoCivil.Dock = System.Windows.Forms.DockStyle.Fill;
            this._cmbEstadoCivil.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbEstadoCivil.Items.AddRange(new object[] {
            "Solteiro(a)",
            "Casado(a)",
            "União de Facto",
            "Divorciado(a)",
            "Viúvo(a)"});
            this._cmbEstadoCivil.Location = new System.Drawing.Point(616, 255);
            this._cmbEstadoCivil.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this._cmbEstadoCivil.Name = "_cmbEstadoCivil";
            this._cmbEstadoCivil.Size = new System.Drawing.Size(266, 21);
            this._cmbEstadoCivil.TabIndex = 31;
            // 
            // lblLocalTrabalho
            // 
            this.lblLocalTrabalho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLocalTrabalho.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLocalTrabalho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblLocalTrabalho.Location = new System.Drawing.Point(6, 290);
            this.lblLocalTrabalho.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblLocalTrabalho.Name = "lblLocalTrabalho";
            this.lblLocalTrabalho.Size = new System.Drawing.Size(157, 23);
            this.lblLocalTrabalho.TabIndex = 32;
            this.lblLocalTrabalho.Text = "Local de Trabalho";
            this.lblLocalTrabalho.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLocalTrabalho
            // 
            this.txtLocalTrabalho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLocalTrabalho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtLocalTrabalho.Location = new System.Drawing.Point(173, 290);
            this.txtLocalTrabalho.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtLocalTrabalho.Name = "txtLocalTrabalho";
            this.txtLocalTrabalho.Size = new System.Drawing.Size(266, 20);
            this.txtLocalTrabalho.TabIndex = 33;
            // 
            // lblDataIdent
            // 
            this.lblDataIdent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDataIdent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDataIdent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblDataIdent.Location = new System.Drawing.Point(449, 290);
            this.lblDataIdent.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblDataIdent.Name = "lblDataIdent";
            this.lblDataIdent.Size = new System.Drawing.Size(157, 23);
            this.lblDataIdent.TabIndex = 34;
            this.lblDataIdent.Text = "Data de Identificação";
            this.lblDataIdent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDataIdent
            // 
            this.txtDataIdent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDataIdent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtDataIdent.Location = new System.Drawing.Point(616, 290);
            this.txtDataIdent.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtDataIdent.Name = "txtDataIdent";
            this.txtDataIdent.Size = new System.Drawing.Size(266, 20);
            this.txtDataIdent.TabIndex = 35;
            // 
            // lblEntidadeIdent
            // 
            this.lblEntidadeIdent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEntidadeIdent.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEntidadeIdent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblEntidadeIdent.Location = new System.Drawing.Point(6, 325);
            this.lblEntidadeIdent.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblEntidadeIdent.Name = "lblEntidadeIdent";
            this.lblEntidadeIdent.Size = new System.Drawing.Size(157, 23);
            this.lblEntidadeIdent.TabIndex = 36;
            this.lblEntidadeIdent.Text = "Entidade Identificadora";
            this.lblEntidadeIdent.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEntidadeIdent
            // 
            this.txtEntidadeIdent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEntidadeIdent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEntidadeIdent.Location = new System.Drawing.Point(173, 325);
            this.txtEntidadeIdent.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtEntidadeIdent.Name = "txtEntidadeIdent";
            this.txtEntidadeIdent.Size = new System.Drawing.Size(266, 20);
            this.txtEntidadeIdent.TabIndex = 37;
            // 
            // lblEndTrabalho
            // 
            this.lblEndTrabalho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEndTrabalho.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEndTrabalho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblEndTrabalho.Location = new System.Drawing.Point(449, 325);
            this.lblEndTrabalho.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblEndTrabalho.Name = "lblEndTrabalho";
            this.lblEndTrabalho.Size = new System.Drawing.Size(157, 23);
            this.lblEndTrabalho.TabIndex = 38;
            this.lblEndTrabalho.Text = "Endereço do Trabalho";
            this.lblEndTrabalho.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEndTrabalho
            // 
            this.txtEndTrabalho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEndTrabalho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEndTrabalho.Location = new System.Drawing.Point(616, 325);
            this.txtEndTrabalho.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtEndTrabalho.Name = "txtEndTrabalho";
            this.txtEndTrabalho.Size = new System.Drawing.Size(266, 20);
            this.txtEndTrabalho.TabIndex = 39;
            // 
            // lblMotivo
            // 
            this.lblMotivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMotivo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblMotivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblMotivo.Location = new System.Drawing.Point(6, 360);
            this.lblMotivo.Margin = new System.Windows.Forms.Padding(2, 6, 6, 6);
            this.lblMotivo.Name = "lblMotivo";
            this.lblMotivo.Size = new System.Drawing.Size(157, 23);
            this.lblMotivo.TabIndex = 40;
            this.lblMotivo.Text = "Motivo do Boletim";
            this.lblMotivo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtMotivo
            // 
            this.txtMotivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMotivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMotivo.Location = new System.Drawing.Point(173, 360);
            this.txtMotivo.Margin = new System.Windows.Forms.Padding(4, 6, 8, 6);
            this.txtMotivo.Name = "txtMotivo";
            this.txtMotivo.Size = new System.Drawing.Size(266, 20);
            this.txtMotivo.TabIndex = 41;
            this.txtMotivo.Text = "Identificação Pessoal";
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.pnlRodape.Controls.Add(this.lblAvisoBloqueio);
            this.pnlRodape.Controls.Add(this.btnAnterior);
            this.pnlRodape.Controls.Add(this.btnProximo);
            this.pnlRodape.Controls.Add(this.btnSubmeter);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 644);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1200, 56);
            this.pnlRodape.TabIndex = 3;
            // 
            // lblAvisoBloqueio
            // 
            this.lblAvisoBloqueio.AutoSize = true;
            this.lblAvisoBloqueio.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblAvisoBloqueio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.lblAvisoBloqueio.Location = new System.Drawing.Point(16, 19);
            this.lblAvisoBloqueio.Name = "lblAvisoBloqueio";
            this.lblAvisoBloqueio.Size = new System.Drawing.Size(316, 15);
            this.lblAvisoBloqueio.TabIndex = 0;
            this.lblAvisoBloqueio.Text = "Conclua a etapa atual com qualidade válida para avançar.";
            // 
            // btnAnterior
            // 
            this.btnAnterior.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnterior.BackColor = System.Drawing.Color.White;
            this.btnAnterior.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnterior.Location = new System.Drawing.Point(842, 12);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(102, 32);
            this.btnAnterior.TabIndex = 1;
            this.btnAnterior.Text = "◀ Anterior";
            this.btnAnterior.UseVisualStyleBackColor = false;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnProximo
            // 
            this.btnProximo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProximo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnProximo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProximo.FlatAppearance.BorderSize = 0;
            this.btnProximo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProximo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnProximo.ForeColor = System.Drawing.Color.White;
            this.btnProximo.Location = new System.Drawing.Point(952, 12);
            this.btnProximo.Name = "btnProximo";
            this.btnProximo.Size = new System.Drawing.Size(112, 32);
            this.btnProximo.TabIndex = 2;
            this.btnProximo.Text = "Seguinte ▶";
            this.btnProximo.UseVisualStyleBackColor = false;
            this.btnProximo.Click += new System.EventHandler(this.btnProximo_Click);
            // 
            // btnSubmeter
            // 
            this.btnSubmeter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmeter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnSubmeter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmeter.FlatAppearance.BorderSize = 0;
            this.btnSubmeter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmeter.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmeter.ForeColor = System.Drawing.Color.White;
            this.btnSubmeter.Location = new System.Drawing.Point(1072, 12);
            this.btnSubmeter.Name = "btnSubmeter";
            this.btnSubmeter.Size = new System.Drawing.Size(112, 32);
            this.btnSubmeter.TabIndex = 3;
            this.btnSubmeter.Text = "Submeter";
            this.btnSubmeter.UseVisualStyleBackColor = false;
            this.btnSubmeter.Click += new System.EventHandler(this.btnSubmeter_Click);
            // 
            // FormNovaAquisicao
            // 
            this.ClientSize = new System.Drawing.Size(1200, 700);
            this.Controls.Add(this.pnlDemograficos);
            this.Controls.Add(this.pnlCaptura);
            this.Controls.Add(this.pnlEtapas);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(960, 580);
            this.Name = "FormNovaAquisicao";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Nova Aquisição ao Vivo";
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlEtapas.ResumeLayout(false);
            this.pnlCaptura.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.pnlMedidoresPosicao.ResumeLayout(false);
            this.pnlAcoesCaptura.ResumeLayout(false);
            this._pnlDispositivos.ResumeLayout(false);
            this._pnlDispositivos.PerformLayout();
            this.pnlDemograficos.ResumeLayout(false);
            this.pnlDemograficos.PerformLayout();
            this.tblDemograficos.ResumeLayout(false);
            this.tblDemograficos.PerformLayout();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblEtapaBadge;
        private System.Windows.Forms.Panel pnlEtapas;
        private System.Windows.Forms.ListBox lstEtapas;
        private System.Windows.Forms.Panel pnlCaptura;
        private System.Windows.Forms.Panel _pnlDispositivos;
        private System.Windows.Forms.Label lblScanner;
        private System.Windows.Forms.ComboBox _cmbDispositivoBiometrico;
        private System.Windows.Forms.Label lblCam;
        private System.Windows.Forms.ComboBox _cmbCamera;
        private System.Windows.Forms.Button _btnAtualizarDispositivos;
        private System.Windows.Forms.Button _btnPreVisualizarCamera;
        private System.Windows.Forms.Button _btnCapturarCamera;
        private System.Windows.Forms.Label _lblEstadoDispositivos;
        private System.Windows.Forms.Label lblInstrucao;
        private System.Windows.Forms.PictureBox picPreview;
        private System.Windows.Forms.Panel pnlMedidoresPosicao;
        private System.Windows.Forms.Label lblStatusPosicao;
        private System.Windows.Forms.Label lblMetricaQualidadeCam;
        private System.Windows.Forms.ProgressBar pbQualidadeCam;
        private System.Windows.Forms.Label lblMetricaPosicao;
        private System.Windows.Forms.ProgressBar pbPosicao;
        private System.Windows.Forms.Panel pnlAcoesCaptura;
        private System.Windows.Forms.Button btnCapturarScanner;
        private System.Windows.Forms.Button btnCarregarImagem;
        private System.Windows.Forms.Button btnEditarImagem;
        private System.Windows.Forms.Label lblQualidade;
        private System.Windows.Forms.ProgressBar pbQualidade;
        private System.Windows.Forms.Panel pnlDemograficos;
        private System.Windows.Forms.TableLayoutPanel tblDemograficos;
        private System.Windows.Forms.Label lblCadastro;
        private System.Windows.Forms.TextBox txtCadastro;
        private System.Windows.Forms.Label lblRegisto;
        private System.Windows.Forms.TextBox txtRegisto;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblBI;
        private System.Windows.Forms.TextBox txtBI;
        private System.Windows.Forms.Label lblPai;
        private System.Windows.Forms.TextBox txtPai;
        private System.Windows.Forms.Label lblMae;
        private System.Windows.Forms.TextBox txtMae;
        private System.Windows.Forms.Label lblNasc;
        private System.Windows.Forms.TextBox txtNasc;
        private System.Windows.Forms.Label lblNac;
        private System.Windows.Forms.TextBox txtNac;
        private System.Windows.Forms.Label lblNat;
        private System.Windows.Forms.TextBox txtNat;
        private System.Windows.Forms.Label lblProv;
        private System.Windows.Forms.TextBox txtProv;
        private System.Windows.Forms.Label lblDist;
        private System.Windows.Forms.TextBox txtDist;
        private System.Windows.Forms.Label lblPA;
        private System.Windows.Forms.TextBox txtPA;
        private System.Windows.Forms.Label lblLoc;
        private System.Windows.Forms.TextBox txtLoc;
        private System.Windows.Forms.Label lblRes;
        private System.Windows.Forms.TextBox txtRes;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox _cmbSexo;
        private System.Windows.Forms.Label lblEstadoCivil;
        private System.Windows.Forms.ComboBox _cmbEstadoCivil;
        private System.Windows.Forms.Label lblLocalTrabalho;
        private System.Windows.Forms.TextBox txtLocalTrabalho;
        private System.Windows.Forms.Label lblDataIdent;
        private System.Windows.Forms.TextBox txtDataIdent;
        private System.Windows.Forms.Label lblEntidadeIdent;
        private System.Windows.Forms.TextBox txtEntidadeIdent;
        private System.Windows.Forms.Label lblEndTrabalho;
        private System.Windows.Forms.TextBox txtEndTrabalho;
        private System.Windows.Forms.Label lblMotivo;
        private System.Windows.Forms.TextBox txtMotivo;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblAvisoBloqueio;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnProximo;
        private System.Windows.Forms.Button btnSubmeter;
    }
}