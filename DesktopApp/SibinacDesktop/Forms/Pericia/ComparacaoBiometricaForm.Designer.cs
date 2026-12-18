namespace SIBINAC.Pericia
{
    partial class ComparacaoBiometricaForm
    {
        private System.ComponentModel.IContainer components = null;

        // Top Toolbar
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlTopoAccent;
        private System.Windows.Forms.TextBox txtIdSonda;
        private System.Windows.Forms.Button btnDetalhesCaso;
        private System.Windows.Forms.Button btnAlternarVista;
        private System.Windows.Forms.Label lblAmbos;
        private System.Windows.Forms.ComboBox cmbDedoComparado;
        private System.Windows.Forms.Button btnAlternarPar;
        private System.Windows.Forms.Button btnGrafico;
        private System.Windows.Forms.Label lblPeritoWork;

        // Sub-header (Compare + View Modes)
        private System.Windows.Forms.Panel pnlSubTopo;
        private System.Windows.Forms.Label lblAbaComparar;
        private System.Windows.Forms.Button btnModoUmaImpressao;
        private System.Windows.Forms.Button btnModoUmCandidato;
        private System.Windows.Forms.Button btnModoTresCandidatos;
        private System.Windows.Forms.Button btnModoMao;

        // Left Vertical Toolbar
        private System.Windows.Forms.Panel pnlFerramentasLateral;
        private System.Windows.Forms.Button btnToolGrade;
        private System.Windows.Forms.Button btnToolInfo;
        private System.Windows.Forms.Button btnToolZoomMais;
        private System.Windows.Forms.Button btnToolZoomMenos;
        private System.Windows.Forms.Button btnToolMinucias;
        private System.Windows.Forms.Button btnToolContraste;
        private System.Windows.Forms.Button btnToolRodar;
        private System.Windows.Forms.Button btnToolDelimitadores;
        private System.Windows.Forms.Button btnToolAjustar;
        private System.Windows.Forms.Button btnToolEspelhar;
        private System.Windows.Forms.Button btnToolSincronizar;
        private System.Windows.Forms.Button btnToolMira;

        // Main Split
        private System.Windows.Forms.SplitContainer splitPrincipal;

        // Left Comparison Area
        private System.Windows.Forms.Panel pnlEsquerda;
        private System.Windows.Forms.TableLayoutPanel tblComparacao;
        private System.Windows.Forms.Panel pnlColunaSonda;
        private System.Windows.Forms.TableLayoutPanel tblSonda;
        private System.Windows.Forms.Panel pnlSondaSup;
        private System.Windows.Forms.PictureBox picSondaSup;
        private System.Windows.Forms.Panel pnlBarSondaSup;
        private System.Windows.Forms.Label lblCodSondaSup;
        private System.Windows.Forms.Label lblPadraoSondaSup;
        private System.Windows.Forms.Label lblNomeSondaSup;
        private System.Windows.Forms.Panel pnlSondaInf;
        private System.Windows.Forms.PictureBox picSondaInf;
        private System.Windows.Forms.Panel pnlBarSondaInf;
        private System.Windows.Forms.Label lblCodSondaInf;
        private System.Windows.Forms.Label lblPadraoSondaInf;
        private System.Windows.Forms.Label lblNomeSondaInf;
        private System.Windows.Forms.Panel pnlStatusSonda;
        private System.Windows.Forms.Label lblStatusSondaId;
        private System.Windows.Forms.Label lblStatusSondaQtd;

        private System.Windows.Forms.Panel pnlColunaCand;
        private System.Windows.Forms.TableLayoutPanel tblCand;
        private System.Windows.Forms.Panel pnlCandSup;
        private System.Windows.Forms.PictureBox picCandSup;
        private System.Windows.Forms.Panel pnlBarCandSup;
        private System.Windows.Forms.Label lblCodCandSup;
        private System.Windows.Forms.Label lblPadraoCandSup;
        private System.Windows.Forms.Label lblNomeCandSup;
        private System.Windows.Forms.Panel pnlCandInf;
        private System.Windows.Forms.PictureBox picCandInf;
        private System.Windows.Forms.Panel pnlBarCandInf;
        private System.Windows.Forms.Label lblCodCandInf;
        private System.Windows.Forms.Label lblPadraoCandInf;
        private System.Windows.Forms.Label lblNomeCandInf;
        private System.Windows.Forms.Panel pnlStatusCand;
        private System.Windows.Forms.Label lblStatusCandId;
        private System.Windows.Forms.Label lblStatusCandScore;

        // Right Panel (Respondents + Decision)
        private System.Windows.Forms.Panel pnlDireita;
        private System.Windows.Forms.Label lblCandidatosHeader;
        private System.Windows.Forms.DataGridView dgvCandidatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRevisto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDedo;
        private System.Windows.Forms.Panel pnlDecisaoContainer;
        private System.Windows.Forms.Label lblDecisaoHeader;
        private System.Windows.Forms.Label lblInfoCandidato;
        private System.Windows.Forms.Button btnIdent;
        private System.Windows.Forms.Button btnNonident;
        private System.Windows.Forms.Button btnNoDecision;

        // Bottom Footer
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Button btnZoomFit;
        private System.Windows.Forms.Label lblZoomValor;
        private System.Windows.Forms.TrackBar trkZoom;
        private System.Windows.Forms.Label lblZoomMax;
        private System.Windows.Forms.CheckBox chkProximo;
        private System.Windows.Forms.Button btnPausa;
        private System.Windows.Forms.Button btnGuardarComparacao;
        private System.Windows.Forms.Button btnFechar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ComparacaoBiometricaForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.txtIdSonda = new System.Windows.Forms.TextBox();
            this.btnDetalhesCaso = new System.Windows.Forms.Button();
            this.btnAlternarVista = new System.Windows.Forms.Button();
            this.lblAmbos = new System.Windows.Forms.Label();
            this.cmbDedoComparado = new System.Windows.Forms.ComboBox();
            this.btnAlternarPar = new System.Windows.Forms.Button();
            this.btnGrafico = new System.Windows.Forms.Button();
            this.lblPeritoWork = new System.Windows.Forms.Label();
            this.pnlTopoAccent = new System.Windows.Forms.Panel();
            this.pnlSubTopo = new System.Windows.Forms.Panel();
            this.lblAbaComparar = new System.Windows.Forms.Label();
            this.btnModoUmaImpressao = new System.Windows.Forms.Button();
            this.btnModoUmCandidato = new System.Windows.Forms.Button();
            this.btnModoTresCandidatos = new System.Windows.Forms.Button();
            this.btnModoMao = new System.Windows.Forms.Button();
            this.pnlFerramentasLateral = new System.Windows.Forms.Panel();
            this.btnToolGrade = new System.Windows.Forms.Button();
            this.btnToolInfo = new System.Windows.Forms.Button();
            this.btnToolZoomMais = new System.Windows.Forms.Button();
            this.btnToolZoomMenos = new System.Windows.Forms.Button();
            this.btnToolMinucias = new System.Windows.Forms.Button();
            this.btnToolContraste = new System.Windows.Forms.Button();
            this.btnToolRodar = new System.Windows.Forms.Button();
            this.btnToolDelimitadores = new System.Windows.Forms.Button();
            this.btnToolAjustar = new System.Windows.Forms.Button();
            this.btnToolEspelhar = new System.Windows.Forms.Button();
            this.btnToolSincronizar = new System.Windows.Forms.Button();
            this.btnToolMira = new System.Windows.Forms.Button();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.pnlEsquerda = new System.Windows.Forms.Panel();
            this.tblComparacao = new System.Windows.Forms.TableLayoutPanel();
            this.pnlColunaSonda = new System.Windows.Forms.Panel();
            this.tblSonda = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSondaSup = new System.Windows.Forms.Panel();
            this.picSondaSup = new System.Windows.Forms.PictureBox();
            this.pnlBarSondaSup = new System.Windows.Forms.Panel();
            this.lblCodSondaSup = new System.Windows.Forms.Label();
            this.lblPadraoSondaSup = new System.Windows.Forms.Label();
            this.lblNomeSondaSup = new System.Windows.Forms.Label();
            this.pnlSondaInf = new System.Windows.Forms.Panel();
            this.picSondaInf = new System.Windows.Forms.PictureBox();
            this.pnlBarSondaInf = new System.Windows.Forms.Panel();
            this.lblCodSondaInf = new System.Windows.Forms.Label();
            this.lblPadraoSondaInf = new System.Windows.Forms.Label();
            this.lblNomeSondaInf = new System.Windows.Forms.Label();
            this.pnlStatusSonda = new System.Windows.Forms.Panel();
            this.lblStatusSondaId = new System.Windows.Forms.Label();
            this.lblStatusSondaQtd = new System.Windows.Forms.Label();
            this.pnlColunaCand = new System.Windows.Forms.Panel();
            this.tblCand = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCandSup = new System.Windows.Forms.Panel();
            this.picCandSup = new System.Windows.Forms.PictureBox();
            this.pnlBarCandSup = new System.Windows.Forms.Panel();
            this.lblCodCandSup = new System.Windows.Forms.Label();
            this.lblPadraoCandSup = new System.Windows.Forms.Label();
            this.lblNomeCandSup = new System.Windows.Forms.Label();
            this.pnlCandInf = new System.Windows.Forms.Panel();
            this.picCandInf = new System.Windows.Forms.PictureBox();
            this.pnlBarCandInf = new System.Windows.Forms.Panel();
            this.lblCodCandInf = new System.Windows.Forms.Label();
            this.lblPadraoCandInf = new System.Windows.Forms.Label();
            this.lblNomeCandInf = new System.Windows.Forms.Label();
            this.pnlStatusCand = new System.Windows.Forms.Panel();
            this.lblStatusCandId = new System.Windows.Forms.Label();
            this.lblStatusCandScore = new System.Windows.Forms.Label();
            this.pnlDireita = new System.Windows.Forms.Panel();
            this.dgvCandidatos = new System.Windows.Forms.DataGridView();
            this.colPos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstado = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRevisto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDedo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlDecisaoContainer = new System.Windows.Forms.Panel();
            this.btnIdent = new System.Windows.Forms.Button();
            this.btnNonident = new System.Windows.Forms.Button();
            this.btnNoDecision = new System.Windows.Forms.Button();
            this.lblInfoCandidato = new System.Windows.Forms.Label();
            this.lblDecisaoHeader = new System.Windows.Forms.Label();
            this.lblCandidatosHeader = new System.Windows.Forms.Label();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnZoomFit = new System.Windows.Forms.Button();
            this.lblZoomValor = new System.Windows.Forms.Label();
            this.trkZoom = new System.Windows.Forms.TrackBar();
            this.lblZoomMax = new System.Windows.Forms.Label();
            this.chkProximo = new System.Windows.Forms.CheckBox();
            this.btnPausa = new System.Windows.Forms.Button();
            this.btnGuardarComparacao = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.pnlSubTopo.SuspendLayout();
            this.pnlFerramentasLateral.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            this.pnlEsquerda.SuspendLayout();
            this.tblComparacao.SuspendLayout();
            this.pnlColunaSonda.SuspendLayout();
            this.tblSonda.SuspendLayout();
            this.pnlSondaSup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSondaSup)).BeginInit();
            this.pnlBarSondaSup.SuspendLayout();
            this.pnlSondaInf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSondaInf)).BeginInit();
            this.pnlBarSondaInf.SuspendLayout();
            this.pnlStatusSonda.SuspendLayout();
            this.pnlColunaCand.SuspendLayout();
            this.tblCand.SuspendLayout();
            this.pnlCandSup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCandSup)).BeginInit();
            this.pnlBarCandSup.SuspendLayout();
            this.pnlCandInf.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCandInf)).BeginInit();
            this.pnlBarCandInf.SuspendLayout();
            this.pnlStatusCand.SuspendLayout();
            this.pnlDireita.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidatos)).BeginInit();
            this.pnlDecisaoContainer.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.txtIdSonda);
            this.pnlTopo.Controls.Add(this.btnDetalhesCaso);
            this.pnlTopo.Controls.Add(this.btnAlternarVista);
            this.pnlTopo.Controls.Add(this.lblAmbos);
            this.pnlTopo.Controls.Add(this.cmbDedoComparado);
            this.pnlTopo.Controls.Add(this.btnAlternarPar);
            this.pnlTopo.Controls.Add(this.btnGrafico);
            this.pnlTopo.Controls.Add(this.lblPeritoWork);
            this.pnlTopo.Controls.Add(this.pnlTopoAccent);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1000, 42);
            this.pnlTopo.TabIndex = 0;
            // 
            // txtIdSonda
            // 
            this.txtIdSonda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.txtIdSonda.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.txtIdSonda.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.txtIdSonda.Location = new System.Drawing.Point(10, 8);
            this.txtIdSonda.Name = "txtIdSonda";
            this.txtIdSonda.ReadOnly = true;
            this.txtIdSonda.Size = new System.Drawing.Size(166, 23);
            this.txtIdSonda.TabIndex = 0;
            this.txtIdSonda.Text = "000000000010";
            // 
            // btnDetalhesCaso
            // 
            this.btnDetalhesCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnDetalhesCaso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetalhesCaso.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnDetalhesCaso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetalhesCaso.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDetalhesCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnDetalhesCaso.Location = new System.Drawing.Point(186, 7);
            this.btnDetalhesCaso.Name = "btnDetalhesCaso";
            this.btnDetalhesCaso.Size = new System.Drawing.Size(28, 25);
            this.btnDetalhesCaso.TabIndex = 1;
            this.btnDetalhesCaso.Text = "📋";
            this.btnDetalhesCaso.UseVisualStyleBackColor = false;
            this.btnDetalhesCaso.Click += new System.EventHandler(this.btnToolInfo_Click);
            // 
            // btnAlternarVista
            // 
            this.btnAlternarVista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnAlternarVista.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlternarVista.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnAlternarVista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlternarVista.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAlternarVista.ForeColor = System.Drawing.Color.White;
            this.btnAlternarVista.Location = new System.Drawing.Point(218, 7);
            this.btnAlternarVista.Name = "btnAlternarVista";
            this.btnAlternarVista.Size = new System.Drawing.Size(28, 25);
            this.btnAlternarVista.TabIndex = 2;
            this.btnAlternarVista.Text = "▤";
            this.btnAlternarVista.UseVisualStyleBackColor = false;
            this.btnAlternarVista.Click += new System.EventHandler(this.btnAlternarVista_Click);
            // 
            // lblAmbos
            // 
            this.lblAmbos.AutoSize = true;
            this.lblAmbos.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lblAmbos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblAmbos.Location = new System.Drawing.Point(262, 12);
            this.lblAmbos.Name = "lblAmbos";
            this.lblAmbos.Size = new System.Drawing.Size(44, 13);
            this.lblAmbos.TabIndex = 3;
            this.lblAmbos.Text = "Ambos";
            // 
            // cmbDedoComparado
            // 
            this.cmbDedoComparado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDedoComparado.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cmbDedoComparado.Items.AddRange(new object[] {
            "Polegares (f1 / f6)",
            "Indicadores (f2 / f7)",
            "Médios (f3 / f8)",
            "Anelares (f4 / f9)",
            "Mínimos (f5 / f10)"});
            this.cmbDedoComparado.Location = new System.Drawing.Point(308, 8);
            this.cmbDedoComparado.Name = "cmbDedoComparado";
            this.cmbDedoComparado.Size = new System.Drawing.Size(170, 21);
            this.cmbDedoComparado.TabIndex = 1;
            this.cmbDedoComparado.SelectedIndexChanged += new System.EventHandler(this.cmbDedoComparado_SelectedIndexChanged);
            // 
            // btnAlternarPar
            // 
            this.btnAlternarPar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnAlternarPar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlternarPar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnAlternarPar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlternarPar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAlternarPar.ForeColor = System.Drawing.Color.White;
            this.btnAlternarPar.Location = new System.Drawing.Point(484, 7);
            this.btnAlternarPar.Name = "btnAlternarPar";
            this.btnAlternarPar.Size = new System.Drawing.Size(28, 25);
            this.btnAlternarPar.TabIndex = 4;
            this.btnAlternarPar.Text = "⇅";
            this.btnAlternarPar.UseVisualStyleBackColor = false;
            this.btnAlternarPar.Click += new System.EventHandler(this.btnAlternarPar_Click);
            // 
            // btnGrafico
            // 
            this.btnGrafico.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnGrafico.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGrafico.FlatAppearance.BorderSize = 0;
            this.btnGrafico.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGrafico.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnGrafico.ForeColor = System.Drawing.Color.White;
            this.btnGrafico.Location = new System.Drawing.Point(520, 7);
            this.btnGrafico.Name = "btnGrafico";
            this.btnGrafico.Size = new System.Drawing.Size(74, 25);
            this.btnGrafico.TabIndex = 5;
            this.btnGrafico.Text = "Gráfico";
            this.btnGrafico.UseVisualStyleBackColor = false;
            this.btnGrafico.Click += new System.EventHandler(this.btnGrafico_Click);
            // 
            // lblPeritoWork
            // 
            this.lblPeritoWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPeritoWork.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPeritoWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblPeritoWork.Location = new System.Drawing.Point(778, 11);
            this.lblPeritoWork.Name = "lblPeritoWork";
            this.lblPeritoWork.Size = new System.Drawing.Size(210, 18);
            this.lblPeritoWork.TabIndex = 6;
            this.lblPeritoWork.Text = "👤 perito | sernic-est01";
            this.lblPeritoWork.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlTopoAccent
            // 
            this.pnlTopoAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.pnlTopoAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopoAccent.Location = new System.Drawing.Point(0, 39);
            this.pnlTopoAccent.Name = "pnlTopoAccent";
            this.pnlTopoAccent.Size = new System.Drawing.Size(1000, 3);
            this.pnlTopoAccent.TabIndex = 7;
            // 
            // pnlSubTopo
            // 
            this.pnlSubTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(236)))), ((int)(((byte)(218)))));
            this.pnlSubTopo.Controls.Add(this.lblAbaComparar);
            this.pnlSubTopo.Controls.Add(this.btnModoUmaImpressao);
            this.pnlSubTopo.Controls.Add(this.btnModoUmCandidato);
            this.pnlSubTopo.Controls.Add(this.btnModoTresCandidatos);
            this.pnlSubTopo.Controls.Add(this.btnModoMao);
            this.pnlSubTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubTopo.Location = new System.Drawing.Point(0, 42);
            this.pnlSubTopo.Name = "pnlSubTopo";
            this.pnlSubTopo.Size = new System.Drawing.Size(1000, 26);
            this.pnlSubTopo.TabIndex = 3;
            // 
            // lblAbaComparar
            // 
            this.lblAbaComparar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblAbaComparar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAbaComparar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblAbaComparar.Location = new System.Drawing.Point(38, 2);
            this.lblAbaComparar.Name = "lblAbaComparar";
            this.lblAbaComparar.Size = new System.Drawing.Size(86, 22);
            this.lblAbaComparar.TabIndex = 0;
            this.lblAbaComparar.Text = "Comparar";
            this.lblAbaComparar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnModoUmaImpressao
            // 
            this.btnModoUmaImpressao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModoUmaImpressao.BackColor = System.Drawing.Color.White;
            this.btnModoUmaImpressao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModoUmaImpressao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(126)))), ((int)(((byte)(106)))));
            this.btnModoUmaImpressao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModoUmaImpressao.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnModoUmaImpressao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnModoUmaImpressao.Location = new System.Drawing.Point(344, 2);
            this.btnModoUmaImpressao.Name = "btnModoUmaImpressao";
            this.btnModoUmaImpressao.Size = new System.Drawing.Size(96, 22);
            this.btnModoUmaImpressao.TabIndex = 1;
            this.btnModoUmaImpressao.Text = "Uma Impressão";
            this.btnModoUmaImpressao.UseVisualStyleBackColor = false;
            this.btnModoUmaImpressao.Click += new System.EventHandler(this.btnModoUmaImpressao_Click);
            // 
            // btnModoUmCandidato
            // 
            this.btnModoUmCandidato.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModoUmCandidato.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnModoUmCandidato.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModoUmCandidato.FlatAppearance.BorderSize = 0;
            this.btnModoUmCandidato.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModoUmCandidato.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnModoUmCandidato.ForeColor = System.Drawing.Color.White;
            this.btnModoUmCandidato.Location = new System.Drawing.Point(442, 2);
            this.btnModoUmCandidato.Name = "btnModoUmCandidato";
            this.btnModoUmCandidato.Size = new System.Drawing.Size(92, 22);
            this.btnModoUmCandidato.TabIndex = 2;
            this.btnModoUmCandidato.Text = "Um Candidato";
            this.btnModoUmCandidato.UseVisualStyleBackColor = false;
            this.btnModoUmCandidato.Click += new System.EventHandler(this.btnModoUmCandidato_Click);
            // 
            // btnModoTresCandidatos
            // 
            this.btnModoTresCandidatos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModoTresCandidatos.BackColor = System.Drawing.Color.White;
            this.btnModoTresCandidatos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModoTresCandidatos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(126)))), ((int)(((byte)(106)))));
            this.btnModoTresCandidatos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModoTresCandidatos.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnModoTresCandidatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnModoTresCandidatos.Location = new System.Drawing.Point(536, 2);
            this.btnModoTresCandidatos.Name = "btnModoTresCandidatos";
            this.btnModoTresCandidatos.Size = new System.Drawing.Size(100, 22);
            this.btnModoTresCandidatos.TabIndex = 3;
            this.btnModoTresCandidatos.Text = "Três Candidatos";
            this.btnModoTresCandidatos.UseVisualStyleBackColor = false;
            this.btnModoTresCandidatos.Click += new System.EventHandler(this.btnModoTresCandidatos_Click);
            // 
            // btnModoMao
            // 
            this.btnModoMao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnModoMao.BackColor = System.Drawing.Color.White;
            this.btnModoMao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModoMao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(152)))), ((int)(((byte)(126)))), ((int)(((byte)(106)))));
            this.btnModoMao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModoMao.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.btnModoMao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnModoMao.Location = new System.Drawing.Point(638, 2);
            this.btnModoMao.Name = "btnModoMao";
            this.btnModoMao.Size = new System.Drawing.Size(56, 22);
            this.btnModoMao.TabIndex = 4;
            this.btnModoMao.Text = "Mão";
            this.btnModoMao.UseVisualStyleBackColor = false;
            this.btnModoMao.Click += new System.EventHandler(this.btnModoMao_Click);
            // 
            // pnlFerramentasLateral
            // 
            this.pnlFerramentasLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlFerramentasLateral.Controls.Add(this.btnToolGrade);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolInfo);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolZoomMais);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolZoomMenos);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolMinucias);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolContraste);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolRodar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolDelimitadores);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolAjustar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolEspelhar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolSincronizar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolMira);
            this.pnlFerramentasLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFerramentasLateral.Location = new System.Drawing.Point(0, 68);
            this.pnlFerramentasLateral.Name = "pnlFerramentasLateral";
            this.pnlFerramentasLateral.Size = new System.Drawing.Size(38, 480);
            this.pnlFerramentasLateral.TabIndex = 2;
            // 
            // btnToolGrade
            // 
            this.btnToolGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolGrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolGrade.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolGrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolGrade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolGrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolGrade.Location = new System.Drawing.Point(4, 6);
            this.btnToolGrade.Name = "btnToolGrade";
            this.btnToolGrade.Size = new System.Drawing.Size(30, 28);
            this.btnToolGrade.TabIndex = 0;
            this.btnToolGrade.Text = "⊞";
            this.btnToolGrade.UseVisualStyleBackColor = false;
            this.btnToolGrade.Click += new System.EventHandler(this.btnToolGrade_Click);
            // 
            // btnToolInfo
            // 
            this.btnToolInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolInfo.Location = new System.Drawing.Point(4, 38);
            this.btnToolInfo.Name = "btnToolInfo";
            this.btnToolInfo.Size = new System.Drawing.Size(30, 28);
            this.btnToolInfo.TabIndex = 1;
            this.btnToolInfo.Text = "ⓘ";
            this.btnToolInfo.UseVisualStyleBackColor = false;
            this.btnToolInfo.Click += new System.EventHandler(this.btnToolInfo_Click);
            // 
            // btnToolZoomMais
            // 
            this.btnToolZoomMais.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolZoomMais.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolZoomMais.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolZoomMais.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolZoomMais.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolZoomMais.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolZoomMais.Location = new System.Drawing.Point(4, 70);
            this.btnToolZoomMais.Name = "btnToolZoomMais";
            this.btnToolZoomMais.Size = new System.Drawing.Size(30, 28);
            this.btnToolZoomMais.TabIndex = 2;
            this.btnToolZoomMais.Text = "＋";
            this.btnToolZoomMais.UseVisualStyleBackColor = false;
            this.btnToolZoomMais.Click += new System.EventHandler(this.btnToolZoomMais_Click);
            // 
            // btnToolZoomMenos
            // 
            this.btnToolZoomMenos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolZoomMenos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolZoomMenos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolZoomMenos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolZoomMenos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolZoomMenos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolZoomMenos.Location = new System.Drawing.Point(4, 102);
            this.btnToolZoomMenos.Name = "btnToolZoomMenos";
            this.btnToolZoomMenos.Size = new System.Drawing.Size(30, 28);
            this.btnToolZoomMenos.TabIndex = 3;
            this.btnToolZoomMenos.Text = "－";
            this.btnToolZoomMenos.UseVisualStyleBackColor = false;
            this.btnToolZoomMenos.Click += new System.EventHandler(this.btnToolZoomMenos_Click);
            // 
            // btnToolMinucias
            // 
            this.btnToolMinucias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolMinucias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolMinucias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolMinucias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolMinucias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolMinucias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolMinucias.Location = new System.Drawing.Point(4, 134);
            this.btnToolMinucias.Name = "btnToolMinucias";
            this.btnToolMinucias.Size = new System.Drawing.Size(30, 28);
            this.btnToolMinucias.TabIndex = 4;
            this.btnToolMinucias.Text = "⌖";
            this.btnToolMinucias.UseVisualStyleBackColor = false;
            this.btnToolMinucias.Click += new System.EventHandler(this.btnToolMinucias_Click);
            // 
            // btnToolContraste
            // 
            this.btnToolContraste.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolContraste.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolContraste.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolContraste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolContraste.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolContraste.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolContraste.Location = new System.Drawing.Point(4, 166);
            this.btnToolContraste.Name = "btnToolContraste";
            this.btnToolContraste.Size = new System.Drawing.Size(30, 28);
            this.btnToolContraste.TabIndex = 5;
            this.btnToolContraste.Text = "◐";
            this.btnToolContraste.UseVisualStyleBackColor = false;
            this.btnToolContraste.Click += new System.EventHandler(this.btnToolContraste_Click);
            // 
            // btnToolRodar
            // 
            this.btnToolRodar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolRodar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolRodar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolRodar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolRodar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolRodar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolRodar.Location = new System.Drawing.Point(4, 198);
            this.btnToolRodar.Name = "btnToolRodar";
            this.btnToolRodar.Size = new System.Drawing.Size(30, 28);
            this.btnToolRodar.TabIndex = 6;
            this.btnToolRodar.Text = "↻";
            this.btnToolRodar.UseVisualStyleBackColor = false;
            this.btnToolRodar.Click += new System.EventHandler(this.btnToolRodar_Click);
            // 
            // btnToolDelimitadores
            // 
            this.btnToolDelimitadores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolDelimitadores.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolDelimitadores.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolDelimitadores.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolDelimitadores.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolDelimitadores.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolDelimitadores.Location = new System.Drawing.Point(4, 230);
            this.btnToolDelimitadores.Name = "btnToolDelimitadores";
            this.btnToolDelimitadores.Size = new System.Drawing.Size(30, 28);
            this.btnToolDelimitadores.TabIndex = 7;
            this.btnToolDelimitadores.Text = "▭";
            this.btnToolDelimitadores.UseVisualStyleBackColor = false;
            this.btnToolDelimitadores.Click += new System.EventHandler(this.btnToolDelimitadores_Click);
            // 
            // btnToolAjustar
            // 
            this.btnToolAjustar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolAjustar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolAjustar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolAjustar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolAjustar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolAjustar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolAjustar.Location = new System.Drawing.Point(4, 262);
            this.btnToolAjustar.Name = "btnToolAjustar";
            this.btnToolAjustar.Size = new System.Drawing.Size(30, 28);
            this.btnToolAjustar.TabIndex = 8;
            this.btnToolAjustar.Text = "Γ";
            this.btnToolAjustar.UseVisualStyleBackColor = false;
            this.btnToolAjustar.Click += new System.EventHandler(this.btnToolAjustar_Click);
            // 
            // btnToolEspelhar
            // 
            this.btnToolEspelhar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolEspelhar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolEspelhar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolEspelhar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolEspelhar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolEspelhar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolEspelhar.Location = new System.Drawing.Point(4, 294);
            this.btnToolEspelhar.Name = "btnToolEspelhar";
            this.btnToolEspelhar.Size = new System.Drawing.Size(30, 28);
            this.btnToolEspelhar.TabIndex = 9;
            this.btnToolEspelhar.Text = "⇄";
            this.btnToolEspelhar.UseVisualStyleBackColor = false;
            this.btnToolEspelhar.Click += new System.EventHandler(this.btnToolEspelhar_Click);
            // 
            // btnToolSincronizar
            // 
            this.btnToolSincronizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnToolSincronizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolSincronizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnToolSincronizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolSincronizar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnToolSincronizar.ForeColor = System.Drawing.Color.White;
            this.btnToolSincronizar.Location = new System.Drawing.Point(4, 326);
            this.btnToolSincronizar.Name = "btnToolSincronizar";
            this.btnToolSincronizar.Size = new System.Drawing.Size(30, 28);
            this.btnToolSincronizar.TabIndex = 10;
            this.btnToolSincronizar.Text = "🔗";
            this.btnToolSincronizar.UseVisualStyleBackColor = false;
            this.btnToolSincronizar.Click += new System.EventHandler(this.btnToolSincronizar_Click);
            // 
            // btnToolMira
            // 
            this.btnToolMira.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolMira.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolMira.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolMira.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolMira.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnToolMira.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolMira.Location = new System.Drawing.Point(4, 358);
            this.btnToolMira.Name = "btnToolMira";
            this.btnToolMira.Size = new System.Drawing.Size(30, 28);
            this.btnToolMira.TabIndex = 11;
            this.btnToolMira.Text = "✛";
            this.btnToolMira.UseVisualStyleBackColor = false;
            this.btnToolMira.Click += new System.EventHandler(this.btnToolMira_Click);
            // 
            // splitPrincipal
            // 
            this.splitPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPrincipal.Location = new System.Drawing.Point(38, 68);
            this.splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            this.splitPrincipal.Panel1.Controls.Add(this.pnlEsquerda);
            // 
            // splitPrincipal.Panel2
            // 
            this.splitPrincipal.Panel2.Controls.Add(this.pnlDireita);
            this.splitPrincipal.Size = new System.Drawing.Size(962, 480);
            this.splitPrincipal.SplitterDistance = 664;
            this.splitPrincipal.TabIndex = 1;
            // 
            // pnlEsquerda
            // 
            this.pnlEsquerda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(226)))), ((int)(((byte)(210)))));
            this.pnlEsquerda.Controls.Add(this.tblComparacao);
            this.pnlEsquerda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEsquerda.Location = new System.Drawing.Point(0, 0);
            this.pnlEsquerda.Name = "pnlEsquerda";
            this.pnlEsquerda.Padding = new System.Windows.Forms.Padding(3);
            this.pnlEsquerda.Size = new System.Drawing.Size(664, 480);
            this.pnlEsquerda.TabIndex = 0;
            // 
            // tblComparacao
            // 
            this.tblComparacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.tblComparacao.ColumnCount = 2;
            this.tblComparacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblComparacao.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblComparacao.Controls.Add(this.pnlColunaSonda, 0, 0);
            this.tblComparacao.Controls.Add(this.pnlColunaCand, 1, 0);
            this.tblComparacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblComparacao.Location = new System.Drawing.Point(3, 3);
            this.tblComparacao.Name = "tblComparacao";
            this.tblComparacao.RowCount = 1;
            this.tblComparacao.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblComparacao.Size = new System.Drawing.Size(658, 474);
            this.tblComparacao.TabIndex = 0;
            // 
            // pnlColunaSonda
            // 
            this.pnlColunaSonda.BackColor = System.Drawing.Color.White;
            this.pnlColunaSonda.Controls.Add(this.tblSonda);
            this.pnlColunaSonda.Controls.Add(this.pnlStatusSonda);
            this.pnlColunaSonda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlColunaSonda.Location = new System.Drawing.Point(1, 1);
            this.pnlColunaSonda.Margin = new System.Windows.Forms.Padding(1);
            this.pnlColunaSonda.Name = "pnlColunaSonda";
            this.pnlColunaSonda.Size = new System.Drawing.Size(327, 472);
            this.pnlColunaSonda.TabIndex = 0;
            // 
            // tblSonda
            // 
            this.tblSonda.ColumnCount = 1;
            this.tblSonda.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblSonda.Controls.Add(this.pnlSondaSup, 0, 0);
            this.tblSonda.Controls.Add(this.pnlSondaInf, 0, 1);
            this.tblSonda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblSonda.Location = new System.Drawing.Point(0, 0);
            this.tblSonda.Name = "tblSonda";
            this.tblSonda.RowCount = 2;
            this.tblSonda.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSonda.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblSonda.Size = new System.Drawing.Size(327, 450);
            this.tblSonda.TabIndex = 0;
            // 
            // pnlSondaSup
            // 
            this.pnlSondaSup.BackColor = System.Drawing.Color.White;
            this.pnlSondaSup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSondaSup.Controls.Add(this.picSondaSup);
            this.pnlSondaSup.Controls.Add(this.pnlBarSondaSup);
            this.pnlSondaSup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSondaSup.Location = new System.Drawing.Point(1, 1);
            this.pnlSondaSup.Margin = new System.Windows.Forms.Padding(1);
            this.pnlSondaSup.Name = "pnlSondaSup";
            this.pnlSondaSup.Size = new System.Drawing.Size(325, 223);
            this.pnlSondaSup.TabIndex = 0;
            // 
            // picSondaSup
            // 
            this.picSondaSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.picSondaSup.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picSondaSup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picSondaSup.Location = new System.Drawing.Point(0, 0);
            this.picSondaSup.Name = "picSondaSup";
            this.picSondaSup.Size = new System.Drawing.Size(323, 199);
            this.picSondaSup.TabIndex = 0;
            this.picSondaSup.TabStop = false;
            this.picSondaSup.Tag = "SONDA_SUP";
            this.picSondaSup.Paint += new System.Windows.Forms.PaintEventHandler(this.picImpressao_Paint);
            // 
            // pnlBarSondaSup
            // 
            this.pnlBarSondaSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(226)))), ((int)(((byte)(210)))));
            this.pnlBarSondaSup.Controls.Add(this.lblCodSondaSup);
            this.pnlBarSondaSup.Controls.Add(this.lblPadraoSondaSup);
            this.pnlBarSondaSup.Controls.Add(this.lblNomeSondaSup);
            this.pnlBarSondaSup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBarSondaSup.Location = new System.Drawing.Point(0, 199);
            this.pnlBarSondaSup.Name = "pnlBarSondaSup";
            this.pnlBarSondaSup.Size = new System.Drawing.Size(323, 22);
            this.pnlBarSondaSup.TabIndex = 1;
            // 
            // lblCodSondaSup
            // 
            this.lblCodSondaSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCodSondaSup.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblCodSondaSup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblCodSondaSup.Location = new System.Drawing.Point(2, 2);
            this.lblCodSondaSup.Name = "lblCodSondaSup";
            this.lblCodSondaSup.Size = new System.Drawing.Size(26, 18);
            this.lblCodSondaSup.TabIndex = 0;
            this.lblCodSondaSup.Text = "f1";
            this.lblCodSondaSup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPadraoSondaSup
            // 
            this.lblPadraoSondaSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblPadraoSondaSup.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPadraoSondaSup.ForeColor = System.Drawing.Color.White;
            this.lblPadraoSondaSup.Location = new System.Drawing.Point(30, 2);
            this.lblPadraoSondaSup.Name = "lblPadraoSondaSup";
            this.lblPadraoSondaSup.Size = new System.Drawing.Size(26, 18);
            this.lblPadraoSondaSup.TabIndex = 1;
            this.lblPadraoSondaSup.Text = "W";
            this.lblPadraoSondaSup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNomeSondaSup
            // 
            this.lblNomeSondaSup.AutoSize = true;
            this.lblNomeSondaSup.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNomeSondaSup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNomeSondaSup.Location = new System.Drawing.Point(64, 4);
            this.lblNomeSondaSup.Name = "lblNomeSondaSup";
            this.lblNomeSondaSup.Size = new System.Drawing.Size(97, 13);
            this.lblNomeSondaSup.TabIndex = 2;
            this.lblNomeSondaSup.Text = "1. Polegar Direito";
            // 
            // pnlSondaInf
            // 
            this.pnlSondaInf.BackColor = System.Drawing.Color.White;
            this.pnlSondaInf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSondaInf.Controls.Add(this.picSondaInf);
            this.pnlSondaInf.Controls.Add(this.pnlBarSondaInf);
            this.pnlSondaInf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSondaInf.Location = new System.Drawing.Point(1, 226);
            this.pnlSondaInf.Margin = new System.Windows.Forms.Padding(1);
            this.pnlSondaInf.Name = "pnlSondaInf";
            this.pnlSondaInf.Size = new System.Drawing.Size(325, 223);
            this.pnlSondaInf.TabIndex = 1;
            // 
            // picSondaInf
            // 
            this.picSondaInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.picSondaInf.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picSondaInf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picSondaInf.Location = new System.Drawing.Point(0, 0);
            this.picSondaInf.Name = "picSondaInf";
            this.picSondaInf.Size = new System.Drawing.Size(323, 199);
            this.picSondaInf.TabIndex = 0;
            this.picSondaInf.TabStop = false;
            this.picSondaInf.Tag = "SONDA_INF";
            this.picSondaInf.Paint += new System.Windows.Forms.PaintEventHandler(this.picImpressao_Paint);
            // 
            // pnlBarSondaInf
            // 
            this.pnlBarSondaInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(226)))), ((int)(((byte)(210)))));
            this.pnlBarSondaInf.Controls.Add(this.lblCodSondaInf);
            this.pnlBarSondaInf.Controls.Add(this.lblPadraoSondaInf);
            this.pnlBarSondaInf.Controls.Add(this.lblNomeSondaInf);
            this.pnlBarSondaInf.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBarSondaInf.Location = new System.Drawing.Point(0, 199);
            this.pnlBarSondaInf.Name = "pnlBarSondaInf";
            this.pnlBarSondaInf.Size = new System.Drawing.Size(323, 22);
            this.pnlBarSondaInf.TabIndex = 1;
            // 
            // lblCodSondaInf
            // 
            this.lblCodSondaInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCodSondaInf.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblCodSondaInf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblCodSondaInf.Location = new System.Drawing.Point(2, 2);
            this.lblCodSondaInf.Name = "lblCodSondaInf";
            this.lblCodSondaInf.Size = new System.Drawing.Size(26, 18);
            this.lblCodSondaInf.TabIndex = 0;
            this.lblCodSondaInf.Text = "f6";
            this.lblCodSondaInf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPadraoSondaInf
            // 
            this.lblPadraoSondaInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblPadraoSondaInf.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPadraoSondaInf.ForeColor = System.Drawing.Color.White;
            this.lblPadraoSondaInf.Location = new System.Drawing.Point(30, 2);
            this.lblPadraoSondaInf.Name = "lblPadraoSondaInf";
            this.lblPadraoSondaInf.Size = new System.Drawing.Size(26, 18);
            this.lblPadraoSondaInf.TabIndex = 1;
            this.lblPadraoSondaInf.Text = "W";
            this.lblPadraoSondaInf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNomeSondaInf
            // 
            this.lblNomeSondaInf.AutoSize = true;
            this.lblNomeSondaInf.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNomeSondaInf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNomeSondaInf.Location = new System.Drawing.Point(64, 4);
            this.lblNomeSondaInf.Name = "lblNomeSondaInf";
            this.lblNomeSondaInf.Size = new System.Drawing.Size(111, 13);
            this.lblNomeSondaInf.TabIndex = 2;
            this.lblNomeSondaInf.Text = "6. Polegar Esquerdo";
            // 
            // pnlStatusSonda
            // 
            this.pnlStatusSonda.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlStatusSonda.Controls.Add(this.lblStatusSondaId);
            this.pnlStatusSonda.Controls.Add(this.lblStatusSondaQtd);
            this.pnlStatusSonda.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusSonda.Location = new System.Drawing.Point(0, 450);
            this.pnlStatusSonda.Name = "pnlStatusSonda";
            this.pnlStatusSonda.Size = new System.Drawing.Size(327, 22);
            this.pnlStatusSonda.TabIndex = 1;
            // 
            // lblStatusSondaId
            // 
            this.lblStatusSondaId.AutoSize = true;
            this.lblStatusSondaId.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblStatusSondaId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.lblStatusSondaId.Location = new System.Drawing.Point(6, 4);
            this.lblStatusSondaId.Name = "lblStatusSondaId";
            this.lblStatusSondaId.Size = new System.Drawing.Size(118, 13);
            this.lblStatusSondaId.TabIndex = 0;
            this.lblStatusSondaId.Text = "Sonda: 000000000010";
            // 
            // lblStatusSondaQtd
            // 
            this.lblStatusSondaQtd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusSondaQtd.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblStatusSondaQtd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblStatusSondaQtd.Location = new System.Drawing.Point(254, 4);
            this.lblStatusSondaQtd.Name = "lblStatusSondaQtd";
            this.lblStatusSondaQtd.Size = new System.Drawing.Size(66, 15);
            this.lblStatusSondaQtd.TabIndex = 1;
            this.lblStatusSondaQtd.Text = "0";
            this.lblStatusSondaQtd.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlColunaCand
            // 
            this.pnlColunaCand.BackColor = System.Drawing.Color.White;
            this.pnlColunaCand.Controls.Add(this.tblCand);
            this.pnlColunaCand.Controls.Add(this.pnlStatusCand);
            this.pnlColunaCand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlColunaCand.Location = new System.Drawing.Point(330, 1);
            this.pnlColunaCand.Margin = new System.Windows.Forms.Padding(1);
            this.pnlColunaCand.Name = "pnlColunaCand";
            this.pnlColunaCand.Size = new System.Drawing.Size(327, 472);
            this.pnlColunaCand.TabIndex = 1;
            // 
            // tblCand
            // 
            this.tblCand.ColumnCount = 1;
            this.tblCand.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCand.Controls.Add(this.pnlCandSup, 0, 0);
            this.tblCand.Controls.Add(this.pnlCandInf, 0, 1);
            this.tblCand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCand.Location = new System.Drawing.Point(0, 0);
            this.tblCand.Name = "tblCand";
            this.tblCand.RowCount = 2;
            this.tblCand.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCand.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tblCand.Size = new System.Drawing.Size(327, 450);
            this.tblCand.TabIndex = 0;
            // 
            // pnlCandSup
            // 
            this.pnlCandSup.BackColor = System.Drawing.Color.White;
            this.pnlCandSup.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCandSup.Controls.Add(this.picCandSup);
            this.pnlCandSup.Controls.Add(this.pnlBarCandSup);
            this.pnlCandSup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCandSup.Location = new System.Drawing.Point(1, 1);
            this.pnlCandSup.Margin = new System.Windows.Forms.Padding(1);
            this.pnlCandSup.Name = "pnlCandSup";
            this.pnlCandSup.Size = new System.Drawing.Size(325, 223);
            this.pnlCandSup.TabIndex = 0;
            // 
            // picCandSup
            // 
            this.picCandSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.picCandSup.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picCandSup.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCandSup.Location = new System.Drawing.Point(0, 0);
            this.picCandSup.Name = "picCandSup";
            this.picCandSup.Size = new System.Drawing.Size(323, 199);
            this.picCandSup.TabIndex = 0;
            this.picCandSup.TabStop = false;
            this.picCandSup.Tag = "CAND_SUP";
            this.picCandSup.Paint += new System.Windows.Forms.PaintEventHandler(this.picImpressao_Paint);
            // 
            // pnlBarCandSup
            // 
            this.pnlBarCandSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(226)))), ((int)(((byte)(210)))));
            this.pnlBarCandSup.Controls.Add(this.lblCodCandSup);
            this.pnlBarCandSup.Controls.Add(this.lblPadraoCandSup);
            this.pnlBarCandSup.Controls.Add(this.lblNomeCandSup);
            this.pnlBarCandSup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBarCandSup.Location = new System.Drawing.Point(0, 199);
            this.pnlBarCandSup.Name = "pnlBarCandSup";
            this.pnlBarCandSup.Size = new System.Drawing.Size(323, 22);
            this.pnlBarCandSup.TabIndex = 1;
            // 
            // lblCodCandSup
            // 
            this.lblCodCandSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCodCandSup.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblCodCandSup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblCodCandSup.Location = new System.Drawing.Point(2, 2);
            this.lblCodCandSup.Name = "lblCodCandSup";
            this.lblCodCandSup.Size = new System.Drawing.Size(26, 18);
            this.lblCodCandSup.TabIndex = 0;
            this.lblCodCandSup.Text = "f1";
            this.lblCodCandSup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPadraoCandSup
            // 
            this.lblPadraoCandSup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblPadraoCandSup.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPadraoCandSup.ForeColor = System.Drawing.Color.White;
            this.lblPadraoCandSup.Location = new System.Drawing.Point(30, 2);
            this.lblPadraoCandSup.Name = "lblPadraoCandSup";
            this.lblPadraoCandSup.Size = new System.Drawing.Size(26, 18);
            this.lblPadraoCandSup.TabIndex = 1;
            this.lblPadraoCandSup.Text = "W";
            this.lblPadraoCandSup.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNomeCandSup
            // 
            this.lblNomeCandSup.AutoSize = true;
            this.lblNomeCandSup.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNomeCandSup.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNomeCandSup.Location = new System.Drawing.Point(64, 4);
            this.lblNomeCandSup.Name = "lblNomeCandSup";
            this.lblNomeCandSup.Size = new System.Drawing.Size(97, 13);
            this.lblNomeCandSup.TabIndex = 2;
            this.lblNomeCandSup.Text = "1. Polegar Direito";
            // 
            // pnlCandInf
            // 
            this.pnlCandInf.BackColor = System.Drawing.Color.White;
            this.pnlCandInf.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCandInf.Controls.Add(this.picCandInf);
            this.pnlCandInf.Controls.Add(this.pnlBarCandInf);
            this.pnlCandInf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCandInf.Location = new System.Drawing.Point(1, 226);
            this.pnlCandInf.Margin = new System.Windows.Forms.Padding(1);
            this.pnlCandInf.Name = "pnlCandInf";
            this.pnlCandInf.Size = new System.Drawing.Size(325, 223);
            this.pnlCandInf.TabIndex = 1;
            // 
            // picCandInf
            // 
            this.picCandInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.picCandInf.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picCandInf.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCandInf.Location = new System.Drawing.Point(0, 0);
            this.picCandInf.Name = "picCandInf";
            this.picCandInf.Size = new System.Drawing.Size(323, 199);
            this.picCandInf.TabIndex = 0;
            this.picCandInf.TabStop = false;
            this.picCandInf.Tag = "CAND_INF";
            this.picCandInf.Paint += new System.Windows.Forms.PaintEventHandler(this.picImpressao_Paint);
            // 
            // pnlBarCandInf
            // 
            this.pnlBarCandInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(226)))), ((int)(((byte)(210)))));
            this.pnlBarCandInf.Controls.Add(this.lblCodCandInf);
            this.pnlBarCandInf.Controls.Add(this.lblPadraoCandInf);
            this.pnlBarCandInf.Controls.Add(this.lblNomeCandInf);
            this.pnlBarCandInf.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBarCandInf.Location = new System.Drawing.Point(0, 199);
            this.pnlBarCandInf.Name = "pnlBarCandInf";
            this.pnlBarCandInf.Size = new System.Drawing.Size(323, 22);
            this.pnlBarCandInf.TabIndex = 1;
            // 
            // lblCodCandInf
            // 
            this.lblCodCandInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCodCandInf.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblCodCandInf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblCodCandInf.Location = new System.Drawing.Point(2, 2);
            this.lblCodCandInf.Name = "lblCodCandInf";
            this.lblCodCandInf.Size = new System.Drawing.Size(26, 18);
            this.lblCodCandInf.TabIndex = 0;
            this.lblCodCandInf.Text = "f6";
            this.lblCodCandInf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPadraoCandInf
            // 
            this.lblPadraoCandInf.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblPadraoCandInf.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPadraoCandInf.ForeColor = System.Drawing.Color.White;
            this.lblPadraoCandInf.Location = new System.Drawing.Point(30, 2);
            this.lblPadraoCandInf.Name = "lblPadraoCandInf";
            this.lblPadraoCandInf.Size = new System.Drawing.Size(26, 18);
            this.lblPadraoCandInf.TabIndex = 1;
            this.lblPadraoCandInf.Text = "W";
            this.lblPadraoCandInf.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblNomeCandInf
            // 
            this.lblNomeCandInf.AutoSize = true;
            this.lblNomeCandInf.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNomeCandInf.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblNomeCandInf.Location = new System.Drawing.Point(64, 4);
            this.lblNomeCandInf.Name = "lblNomeCandInf";
            this.lblNomeCandInf.Size = new System.Drawing.Size(111, 13);
            this.lblNomeCandInf.TabIndex = 2;
            this.lblNomeCandInf.Text = "6. Polegar Esquerdo";
            // 
            // pnlStatusCand
            // 
            this.pnlStatusCand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlStatusCand.Controls.Add(this.lblStatusCandId);
            this.pnlStatusCand.Controls.Add(this.lblStatusCandScore);
            this.pnlStatusCand.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusCand.Location = new System.Drawing.Point(0, 450);
            this.pnlStatusCand.Name = "pnlStatusCand";
            this.pnlStatusCand.Size = new System.Drawing.Size(327, 22);
            this.pnlStatusCand.TabIndex = 1;
            // 
            // lblStatusCandId
            // 
            this.lblStatusCandId.AutoSize = true;
            this.lblStatusCandId.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblStatusCandId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.lblStatusCandId.Location = new System.Drawing.Point(6, 4);
            this.lblStatusCandId.Name = "lblStatusCandId";
            this.lblStatusCandId.Size = new System.Drawing.Size(97, 13);
            this.lblStatusCandId.TabIndex = 0;
            this.lblStatusCandId.Text = "1) Sem candidato";
            // 
            // lblStatusCandScore
            // 
            this.lblStatusCandScore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusCandScore.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblStatusCandScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblStatusCandScore.Location = new System.Drawing.Point(214, 4);
            this.lblStatusCandScore.Name = "lblStatusCandScore";
            this.lblStatusCandScore.Size = new System.Drawing.Size(106, 15);
            this.lblStatusCandScore.TabIndex = 1;
            this.lblStatusCandScore.Text = "Score: 0";
            this.lblStatusCandScore.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlDireita
            // 
            this.pnlDireita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlDireita.Controls.Add(this.dgvCandidatos);
            this.pnlDireita.Controls.Add(this.pnlDecisaoContainer);
            this.pnlDireita.Controls.Add(this.lblCandidatosHeader);
            this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDireita.Location = new System.Drawing.Point(0, 0);
            this.pnlDireita.Name = "pnlDireita";
            this.pnlDireita.Padding = new System.Windows.Forms.Padding(4);
            this.pnlDireita.Size = new System.Drawing.Size(294, 480);
            this.pnlDireita.TabIndex = 0;
            // 
            // dgvCandidatos
            // 
            this.dgvCandidatos.AllowUserToAddRows = false;
            this.dgvCandidatos.AllowUserToDeleteRows = false;
            this.dgvCandidatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCandidatos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCandidatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPos,
            this.colId,
            this.colEstado,
            this.colScore,
            this.colRevisto,
            this.colDedo});
            this.dgvCandidatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCandidatos.EnableHeadersVisualStyles = false;
            this.dgvCandidatos.Location = new System.Drawing.Point(4, 28);
            this.dgvCandidatos.MultiSelect = false;
            this.dgvCandidatos.Name = "dgvCandidatos";
            this.dgvCandidatos.ReadOnly = true;
            this.dgvCandidatos.RowHeadersVisible = false;
            this.dgvCandidatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCandidatos.Size = new System.Drawing.Size(286, 294);
            this.dgvCandidatos.TabIndex = 0;
            this.dgvCandidatos.SelectionChanged += new System.EventHandler(this.dgvCandidatos_SelectionChanged);
            // 
            // colPos
            // 
            this.colPos.FillWeight = 12F;
            this.colPos.HeaderText = "Pos";
            this.colPos.Name = "colPos";
            this.colPos.ReadOnly = true;
            // 
            // colId
            // 
            this.colId.FillWeight = 30F;
            this.colId.HeaderText = "Id";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colEstado
            // 
            this.colEstado.FillWeight = 22F;
            this.colEstado.HeaderText = "Estado";
            this.colEstado.Name = "colEstado";
            this.colEstado.ReadOnly = true;
            // 
            // colScore
            // 
            this.colScore.FillWeight = 16F;
            this.colScore.HeaderText = "Score";
            this.colScore.Name = "colScore";
            this.colScore.ReadOnly = true;
            // 
            // colRevisto
            // 
            this.colRevisto.FillWeight = 10F;
            this.colRevisto.HeaderText = "Visto";
            this.colRevisto.Name = "colRevisto";
            this.colRevisto.ReadOnly = true;
            // 
            // colDedo
            // 
            this.colDedo.FillWeight = 10F;
            this.colDedo.HeaderText = "Ded.";
            this.colDedo.Name = "colDedo";
            this.colDedo.ReadOnly = true;
            // 
            // pnlDecisaoContainer
            // 
            this.pnlDecisaoContainer.BackColor = System.Drawing.Color.White;
            this.pnlDecisaoContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDecisaoContainer.Controls.Add(this.btnIdent);
            this.pnlDecisaoContainer.Controls.Add(this.btnNonident);
            this.pnlDecisaoContainer.Controls.Add(this.btnNoDecision);
            this.pnlDecisaoContainer.Controls.Add(this.lblInfoCandidato);
            this.pnlDecisaoContainer.Controls.Add(this.lblDecisaoHeader);
            this.pnlDecisaoContainer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlDecisaoContainer.Location = new System.Drawing.Point(4, 322);
            this.pnlDecisaoContainer.Name = "pnlDecisaoContainer";
            this.pnlDecisaoContainer.Size = new System.Drawing.Size(286, 154);
            this.pnlDecisaoContainer.TabIndex = 1;
            // 
            // btnIdent
            // 
            this.btnIdent.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnIdent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnIdent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIdent.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnIdent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIdent.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.btnIdent.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.btnIdent.Location = new System.Drawing.Point(22, 50);
            this.btnIdent.Name = "btnIdent";
            this.btnIdent.Size = new System.Drawing.Size(240, 29);
            this.btnIdent.TabIndex = 0;
            this.btnIdent.Text = "✓  Identificado";
            this.btnIdent.UseVisualStyleBackColor = false;
            this.btnIdent.Click += new System.EventHandler(this.btnIdent_Click);
            // 
            // btnNonident
            // 
            this.btnNonident.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNonident.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.btnNonident.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNonident.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.btnNonident.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNonident.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.btnNonident.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.btnNonident.Location = new System.Drawing.Point(22, 84);
            this.btnNonident.Name = "btnNonident";
            this.btnNonident.Size = new System.Drawing.Size(240, 29);
            this.btnNonident.TabIndex = 1;
            this.btnNonident.Text = "✕  Não Identificado";
            this.btnNonident.UseVisualStyleBackColor = false;
            this.btnNonident.Click += new System.EventHandler(this.btnNonident_Click);
            // 
            // btnNoDecision
            // 
            this.btnNoDecision.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNoDecision.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnNoDecision.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNoDecision.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(130)))), ((int)(((byte)(0)))));
            this.btnNoDecision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNoDecision.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.btnNoDecision.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnNoDecision.Location = new System.Drawing.Point(22, 118);
            this.btnNoDecision.Name = "btnNoDecision";
            this.btnNoDecision.Size = new System.Drawing.Size(240, 29);
            this.btnNoDecision.TabIndex = 2;
            this.btnNoDecision.Text = "Sem Decisão";
            this.btnNoDecision.UseVisualStyleBackColor = false;
            this.btnNoDecision.Click += new System.EventHandler(this.btnNoDecision_Click);
            // 
            // lblInfoCandidato
            // 
            this.lblInfoCandidato.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblInfoCandidato.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblInfoCandidato.Location = new System.Drawing.Point(8, 28);
            this.lblInfoCandidato.Name = "lblInfoCandidato";
            this.lblInfoCandidato.Size = new System.Drawing.Size(268, 18);
            this.lblInfoCandidato.TabIndex = 3;
            this.lblInfoCandidato.Text = "Selecione um candidato";
            this.lblInfoCandidato.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDecisaoHeader
            // 
            this.lblDecisaoHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblDecisaoHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDecisaoHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDecisaoHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblDecisaoHeader.Location = new System.Drawing.Point(0, 0);
            this.lblDecisaoHeader.Name = "lblDecisaoHeader";
            this.lblDecisaoHeader.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblDecisaoHeader.Size = new System.Drawing.Size(284, 24);
            this.lblDecisaoHeader.TabIndex = 4;
            this.lblDecisaoHeader.Text = "Decisão";
            this.lblDecisaoHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCandidatosHeader
            // 
            this.lblCandidatosHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblCandidatosHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCandidatosHeader.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCandidatosHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblCandidatosHeader.Location = new System.Drawing.Point(4, 4);
            this.lblCandidatosHeader.Name = "lblCandidatosHeader";
            this.lblCandidatosHeader.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblCandidatosHeader.Size = new System.Drawing.Size(286, 24);
            this.lblCandidatosHeader.TabIndex = 2;
            this.lblCandidatosHeader.Text = "Candidatos (Respondentes)";
            this.lblCandidatosHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlRodape.Controls.Add(this.btnZoomFit);
            this.pnlRodape.Controls.Add(this.lblZoomValor);
            this.pnlRodape.Controls.Add(this.trkZoom);
            this.pnlRodape.Controls.Add(this.lblZoomMax);
            this.pnlRodape.Controls.Add(this.chkProximo);
            this.pnlRodape.Controls.Add(this.btnPausa);
            this.pnlRodape.Controls.Add(this.btnGuardarComparacao);
            this.pnlRodape.Controls.Add(this.btnFechar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 548);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1000, 42);
            this.pnlRodape.TabIndex = 2;
            // 
            // btnZoomFit
            // 
            this.btnZoomFit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnZoomFit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnZoomFit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnZoomFit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnZoomFit.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnZoomFit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnZoomFit.Location = new System.Drawing.Point(8, 8);
            this.btnZoomFit.Name = "btnZoomFit";
            this.btnZoomFit.Size = new System.Drawing.Size(28, 25);
            this.btnZoomFit.TabIndex = 0;
            this.btnZoomFit.Text = "⊡";
            this.btnZoomFit.UseVisualStyleBackColor = false;
            this.btnZoomFit.Click += new System.EventHandler(this.btnToolAjustar_Click);
            // 
            // lblZoomValor
            // 
            this.lblZoomValor.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblZoomValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.lblZoomValor.Location = new System.Drawing.Point(42, 12);
            this.lblZoomValor.Name = "lblZoomValor";
            this.lblZoomValor.Size = new System.Drawing.Size(44, 18);
            this.lblZoomValor.TabIndex = 1;
            this.lblZoomValor.Text = "100%";
            // 
            // trkZoom
            // 
            this.trkZoom.AutoSize = false;
            this.trkZoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.trkZoom.Location = new System.Drawing.Point(88, 10);
            this.trkZoom.Maximum = 400;
            this.trkZoom.Minimum = 25;
            this.trkZoom.Name = "trkZoom";
            this.trkZoom.Size = new System.Drawing.Size(160, 22);
            this.trkZoom.TabIndex = 2;
            this.trkZoom.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trkZoom.Value = 100;
            this.trkZoom.Scroll += new System.EventHandler(this.trkZoom_Scroll);
            // 
            // lblZoomMax
            // 
            this.lblZoomMax.AutoSize = true;
            this.lblZoomMax.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblZoomMax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblZoomMax.Location = new System.Drawing.Point(252, 13);
            this.lblZoomMax.Name = "lblZoomMax";
            this.lblZoomMax.Size = new System.Drawing.Size(35, 13);
            this.lblZoomMax.TabIndex = 3;
            this.lblZoomMax.Text = "400%";
            // 
            // chkProximo
            // 
            this.chkProximo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkProximo.AutoSize = true;
            this.chkProximo.Checked = true;
            this.chkProximo.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkProximo.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.chkProximo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.chkProximo.Location = new System.Drawing.Point(627, 12);
            this.chkProximo.Name = "chkProximo";
            this.chkProximo.Size = new System.Drawing.Size(70, 17);
            this.chkProximo.TabIndex = 4;
            this.chkProximo.Text = "Próximo";
            // 
            // btnPausa
            // 
            this.btnPausa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPausa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnPausa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPausa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnPausa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausa.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnPausa.ForeColor = System.Drawing.Color.White;
            this.btnPausa.Location = new System.Drawing.Point(710, 7);
            this.btnPausa.Name = "btnPausa";
            this.btnPausa.Size = new System.Drawing.Size(80, 28);
            this.btnPausa.TabIndex = 5;
            this.btnPausa.Text = "Pausa";
            this.btnPausa.UseVisualStyleBackColor = false;
            this.btnPausa.Click += new System.EventHandler(this.btnPausa_Click);
            // 
            // btnGuardarComparacao
            // 
            this.btnGuardarComparacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarComparacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnGuardarComparacao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarComparacao.FlatAppearance.BorderSize = 0;
            this.btnGuardarComparacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarComparacao.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnGuardarComparacao.ForeColor = System.Drawing.Color.White;
            this.btnGuardarComparacao.Location = new System.Drawing.Point(798, 7);
            this.btnGuardarComparacao.Name = "btnGuardarComparacao";
            this.btnGuardarComparacao.Size = new System.Drawing.Size(96, 28);
            this.btnGuardarComparacao.TabIndex = 6;
            this.btnGuardarComparacao.Text = "Guardar";
            this.btnGuardarComparacao.UseVisualStyleBackColor = false;
            this.btnGuardarComparacao.Click += new System.EventHandler(this.btnGuardarComparacao_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(62)))), ((int)(((byte)(48)))));
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(902, 7);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(88, 28);
            this.btnFechar.TabIndex = 7;
            this.btnFechar.Text = "Cancelar";
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // ComparacaoBiometricaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1000, 590);
            this.Controls.Add(this.splitPrincipal);
            this.Controls.Add(this.pnlFerramentasLateral);
            this.Controls.Add(this.pnlSubTopo);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(820, 520);
            this.Name = "ComparacaoBiometricaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Comparação Biométrica (1:1 / 1:N)";
            this.Load += new System.EventHandler(this.ComparacaoBiometricaForm_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlSubTopo.ResumeLayout(false);
            this.pnlFerramentasLateral.ResumeLayout(false);
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            this.pnlEsquerda.ResumeLayout(false);
            this.tblComparacao.ResumeLayout(false);
            this.pnlColunaSonda.ResumeLayout(false);
            this.tblSonda.ResumeLayout(false);
            this.pnlSondaSup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSondaSup)).EndInit();
            this.pnlBarSondaSup.ResumeLayout(false);
            this.pnlBarSondaSup.PerformLayout();
            this.pnlSondaInf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSondaInf)).EndInit();
            this.pnlBarSondaInf.ResumeLayout(false);
            this.pnlBarSondaInf.PerformLayout();
            this.pnlStatusSonda.ResumeLayout(false);
            this.pnlStatusSonda.PerformLayout();
            this.pnlColunaCand.ResumeLayout(false);
            this.tblCand.ResumeLayout(false);
            this.pnlCandSup.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCandSup)).EndInit();
            this.pnlBarCandSup.ResumeLayout(false);
            this.pnlBarCandSup.PerformLayout();
            this.pnlCandInf.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCandInf)).EndInit();
            this.pnlBarCandInf.ResumeLayout(false);
            this.pnlBarCandInf.PerformLayout();
            this.pnlStatusCand.ResumeLayout(false);
            this.pnlStatusCand.PerformLayout();
            this.pnlDireita.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidatos)).EndInit();
            this.pnlDecisaoContainer.ResumeLayout(false);
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkZoom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
