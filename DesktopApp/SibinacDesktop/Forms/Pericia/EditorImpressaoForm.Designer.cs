namespace SIBINAC.Pericia
{
    partial class EditorImpressaoForm
    {
        private System.ComponentModel.IContainer components = null;

        // Top Bar
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlTopoAccent;
        private System.Windows.Forms.TextBox txtIdCaso;
        private System.Windows.Forms.Label lblPeritoWork;

        // Sub-header
        private System.Windows.Forms.Panel pnlSubTopo;
        private System.Windows.Forms.Label lblAbaEditar;

        // Left Vertical Toolbar
        private System.Windows.Forms.Panel pnlFerramentasLateral;
        private System.Windows.Forms.Button btnToolGrade;
        private System.Windows.Forms.Button btnToolInfo;
        private System.Windows.Forms.Button btnToolZoomMais;
        private System.Windows.Forms.Button btnToolZoomMenos;
        private System.Windows.Forms.Button btnToolMinucias;
        private System.Windows.Forms.Button btnToolCaixa;
        private System.Windows.Forms.Button btnToolCristas;
        private System.Windows.Forms.Button btnToolAjustar;
        private System.Windows.Forms.Button btnToolRodar;
        private System.Windows.Forms.Button btnToolEspelhar;
        private System.Windows.Forms.Button btnToolQualidade;
        private System.Windows.Forms.Button btnToolMira;

        // Center Canvas Area
        private System.Windows.Forms.Panel pnlCentro;
        private System.Windows.Forms.PictureBox picImagem;
        private System.Windows.Forms.Panel pnlStatusImpressao;
        private System.Windows.Forms.Label lblStatusCodigo;
        private System.Windows.Forms.Label lblStatusPadrao;
        private System.Windows.Forms.Label lblStatusQualidade;
        private System.Windows.Forms.Label lblStatusMinucias;
        private System.Windows.Forms.Label lblStatusEstado;

        // Floating Palette on Canvas
        private System.Windows.Forms.Panel pnlPaletaFlutuante;
        private System.Windows.Forms.Panel pnlPaletaHeader;
        private System.Windows.Forms.Label lblPaletaIcone;
        private System.Windows.Forms.Button btnPaletaToggle;
        private System.Windows.Forms.Panel pnlPaletaCorpo;
        private System.Windows.Forms.Label lblPalBase;
        private System.Windows.Forms.Button btnPalSelect;
        private System.Windows.Forms.Button btnPalPan;
        private System.Windows.Forms.Button btnPalAddMinucia;
        private System.Windows.Forms.Button btnPalDelMinucia;
        private System.Windows.Forms.Button btnPalDelimitar;
        private System.Windows.Forms.Button btnPalRodarEsq;
        private System.Windows.Forms.Label lblPalRealce;
        private System.Windows.Forms.Button btnPalContraste;
        private System.Windows.Forms.Button btnPalBrilho;
        private System.Windows.Forms.Button btnPalAuto;
        private System.Windows.Forms.Button btnPalInverter;
        private System.Windows.Forms.Label lblPalHist;
        private System.Windows.Forms.Button btnPalDesfazer;
        private System.Windows.Forms.Button btnPalLimparRegiao;
        private System.Windows.Forms.Button btnPalRepor;
        private System.Windows.Forms.Button btnPalVerHist;

        // Right Panel
        private System.Windows.Forms.Panel pnlDireita;
        private System.Windows.Forms.Panel pnlMaosTopo;
        private System.Windows.Forms.PictureBox picMaos;
        private System.Windows.Forms.Button btnRoladas;
        private System.Windows.Forms.Button btnPlanas;
        private System.Windows.Forms.CheckBox chkAutoSalvar;
        private System.Windows.Forms.Label lblExencao;
        private System.Windows.Forms.ComboBox cmbExencao;
        private System.Windows.Forms.Label lblPreferencia;
        private System.Windows.Forms.ComboBox cmbPreferencia;
        private System.Windows.Forms.Label lblLimiar;
        private System.Windows.Forms.ComboBox cmbLimiar;
        private System.Windows.Forms.Button btnRecalcularLimiar;
        private System.Windows.Forms.Button btnProcessar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Label lblResumoFerramenta;
        private System.Windows.Forms.Button btnGuardarContinuar;
        private System.Windows.Forms.Button btnCancelarContinuar;
        private System.Windows.Forms.Button btnCancelar;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditorImpressaoForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.pnlTopoAccent = new System.Windows.Forms.Panel();
            this.txtIdCaso = new System.Windows.Forms.TextBox();
            this.lblPeritoWork = new System.Windows.Forms.Label();
            this.pnlSubTopo = new System.Windows.Forms.Panel();
            this.lblAbaEditar = new System.Windows.Forms.Label();
            this.pnlFerramentasLateral = new System.Windows.Forms.Panel();
            this.btnToolGrade = new System.Windows.Forms.Button();
            this.btnToolInfo = new System.Windows.Forms.Button();
            this.btnToolZoomMais = new System.Windows.Forms.Button();
            this.btnToolZoomMenos = new System.Windows.Forms.Button();
            this.btnToolMinucias = new System.Windows.Forms.Button();
            this.btnToolCaixa = new System.Windows.Forms.Button();
            this.btnToolCristas = new System.Windows.Forms.Button();
            this.btnToolAjustar = new System.Windows.Forms.Button();
            this.btnToolRodar = new System.Windows.Forms.Button();
            this.btnToolEspelhar = new System.Windows.Forms.Button();
            this.btnToolQualidade = new System.Windows.Forms.Button();
            this.btnToolMira = new System.Windows.Forms.Button();
            this.pnlCentro = new System.Windows.Forms.Panel();
            this.pnlPaletaFlutuante = new System.Windows.Forms.Panel();
            this.pnlPaletaHeader = new System.Windows.Forms.Panel();
            this.lblPaletaIcone = new System.Windows.Forms.Label();
            this.btnPaletaToggle = new System.Windows.Forms.Button();
            this.pnlPaletaCorpo = new System.Windows.Forms.Panel();
            this.lblPalBase = new System.Windows.Forms.Label();
            this.btnPalSelect = new System.Windows.Forms.Button();
            this.btnPalPan = new System.Windows.Forms.Button();
            this.btnPalAddMinucia = new System.Windows.Forms.Button();
            this.btnPalDelMinucia = new System.Windows.Forms.Button();
            this.btnPalDelimitar = new System.Windows.Forms.Button();
            this.btnPalRodarEsq = new System.Windows.Forms.Button();
            this.lblPalRealce = new System.Windows.Forms.Label();
            this.btnPalContraste = new System.Windows.Forms.Button();
            this.btnPalBrilho = new System.Windows.Forms.Button();
            this.btnPalAuto = new System.Windows.Forms.Button();
            this.btnPalInverter = new System.Windows.Forms.Button();
            this.lblPalHist = new System.Windows.Forms.Label();
            this.btnPalDesfazer = new System.Windows.Forms.Button();
            this.btnPalLimparRegiao = new System.Windows.Forms.Button();
            this.btnPalRepor = new System.Windows.Forms.Button();
            this.btnPalVerHist = new System.Windows.Forms.Button();
            this.picImagem = new System.Windows.Forms.PictureBox();
            this.pnlStatusImpressao = new System.Windows.Forms.Panel();
            this.lblStatusCodigo = new System.Windows.Forms.Label();
            this.lblStatusPadrao = new System.Windows.Forms.Label();
            this.lblStatusQualidade = new System.Windows.Forms.Label();
            this.lblStatusMinucias = new System.Windows.Forms.Label();
            this.lblStatusEstado = new System.Windows.Forms.Label();
            this.pnlDireita = new System.Windows.Forms.Panel();
            this.pnlMaosTopo = new System.Windows.Forms.Panel();
            this.picMaos = new System.Windows.Forms.PictureBox();
            this.btnRoladas = new System.Windows.Forms.Button();
            this.btnPlanas = new System.Windows.Forms.Button();
            this.chkAutoSalvar = new System.Windows.Forms.CheckBox();
            this.lblExencao = new System.Windows.Forms.Label();
            this.cmbExencao = new System.Windows.Forms.ComboBox();
            this.lblPreferencia = new System.Windows.Forms.Label();
            this.cmbPreferencia = new System.Windows.Forms.ComboBox();
            this.lblLimiar = new System.Windows.Forms.Label();
            this.cmbLimiar = new System.Windows.Forms.ComboBox();
            this.btnRecalcularLimiar = new System.Windows.Forms.Button();
            this.btnProcessar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.lblResumoFerramenta = new System.Windows.Forms.Label();
            this.btnGuardarContinuar = new System.Windows.Forms.Button();
            this.btnCancelarContinuar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();

            this.pnlTopo.SuspendLayout();
            this.pnlSubTopo.SuspendLayout();
            this.pnlFerramentasLateral.SuspendLayout();
            this.pnlCentro.SuspendLayout();
            this.pnlPaletaFlutuante.SuspendLayout();
            this.pnlPaletaHeader.SuspendLayout();
            this.pnlPaletaCorpo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).BeginInit();
            this.pnlStatusImpressao.SuspendLayout();
            this.pnlDireita.SuspendLayout();
            this.pnlMaosTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMaos)).BeginInit();
            this.SuspendLayout();

            // pnlTopo
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.txtIdCaso);
            this.pnlTopo.Controls.Add(this.lblPeritoWork);
            this.pnlTopo.Controls.Add(this.pnlTopoAccent);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1000, 40);
            this.pnlTopo.TabIndex = 0;

            // pnlTopoAccent
            this.pnlTopoAccent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.pnlTopoAccent.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTopoAccent.Location = new System.Drawing.Point(0, 37);
            this.pnlTopoAccent.Name = "pnlTopoAccent";
            this.pnlTopoAccent.Size = new System.Drawing.Size(1000, 3);

            // txtIdCaso
            this.txtIdCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.txtIdCaso.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this.txtIdCaso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.txtIdCaso.Location = new System.Drawing.Point(10, 7);
            this.txtIdCaso.Name = "txtIdCaso";
            this.txtIdCaso.ReadOnly = true;
            this.txtIdCaso.Size = new System.Drawing.Size(196, 23);
            this.txtIdCaso.Text = "000000000001";

            // lblPeritoWork
            this.lblPeritoWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPeritoWork.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblPeritoWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblPeritoWork.Location = new System.Drawing.Point(710, 10);
            this.lblPeritoWork.Name = "lblPeritoWork";
            this.lblPeritoWork.Size = new System.Drawing.Size(276, 18);
            this.lblPeritoWork.Text = "👤 perito | sernic-est01";
            this.lblPeritoWork.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // pnlSubTopo
            this.pnlSubTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(236)))), ((int)(((byte)(218)))));
            this.pnlSubTopo.Controls.Add(this.lblAbaEditar);
            this.pnlSubTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSubTopo.Location = new System.Drawing.Point(0, 40);
            this.pnlSubTopo.Name = "pnlSubTopo";
            this.pnlSubTopo.Size = new System.Drawing.Size(1000, 26);

            // lblAbaEditar
            this.lblAbaEditar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblAbaEditar.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAbaEditar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblAbaEditar.Location = new System.Drawing.Point(38, 2);
            this.lblAbaEditar.Name = "lblAbaEditar";
            this.lblAbaEditar.Size = new System.Drawing.Size(76, 22);
            this.lblAbaEditar.Text = "Editar";
            this.lblAbaEditar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // pnlFerramentasLateral
            this.pnlFerramentasLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlFerramentasLateral.Controls.Add(this.btnToolGrade);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolInfo);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolZoomMais);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolZoomMenos);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolMinucias);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolCaixa);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolCristas);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolAjustar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolRodar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolEspelhar);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolQualidade);
            this.pnlFerramentasLateral.Controls.Add(this.btnToolMira);
            this.pnlFerramentasLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlFerramentasLateral.Location = new System.Drawing.Point(0, 66);
            this.pnlFerramentasLateral.Name = "pnlFerramentasLateral";
            this.pnlFerramentasLateral.Size = new System.Drawing.Size(38, 544);

            this.btnToolGrade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolGrade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolGrade.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolGrade.FlatAppearance.BorderSize = 1;
            this.btnToolGrade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolGrade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolGrade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolGrade.Location = new System.Drawing.Point(4, 6);
            this.btnToolGrade.Name = "btnToolGrade";
            this.btnToolGrade.Size = new System.Drawing.Size(30, 28);
            this.btnToolGrade.Text = "⊞";
            this.btnToolGrade.Click += new System.EventHandler(this.btnToolGrade_Click);

            this.btnToolInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolInfo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolInfo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolInfo.FlatAppearance.BorderSize = 1;
            this.btnToolInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolInfo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolInfo.Location = new System.Drawing.Point(4, 38);
            this.btnToolInfo.Name = "btnToolInfo";
            this.btnToolInfo.Size = new System.Drawing.Size(30, 28);
            this.btnToolInfo.Text = "ⓘ";
            this.btnToolInfo.Click += new System.EventHandler(this.btnToolInfo_Click);

            this.btnToolZoomMais.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolZoomMais.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolZoomMais.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolZoomMais.FlatAppearance.BorderSize = 1;
            this.btnToolZoomMais.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolZoomMais.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolZoomMais.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolZoomMais.Location = new System.Drawing.Point(4, 70);
            this.btnToolZoomMais.Name = "btnToolZoomMais";
            this.btnToolZoomMais.Size = new System.Drawing.Size(30, 28);
            this.btnToolZoomMais.Text = "＋";
            this.btnToolZoomMais.Click += new System.EventHandler(this.btnToolZoomMais_Click);

            this.btnToolZoomMenos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolZoomMenos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolZoomMenos.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolZoomMenos.FlatAppearance.BorderSize = 1;
            this.btnToolZoomMenos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolZoomMenos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolZoomMenos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolZoomMenos.Location = new System.Drawing.Point(4, 102);
            this.btnToolZoomMenos.Name = "btnToolZoomMenos";
            this.btnToolZoomMenos.Size = new System.Drawing.Size(30, 28);
            this.btnToolZoomMenos.Text = "－";
            this.btnToolZoomMenos.Click += new System.EventHandler(this.btnToolZoomMenos_Click);

            this.btnToolMinucias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnToolMinucias.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolMinucias.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnToolMinucias.FlatAppearance.BorderSize = 1;
            this.btnToolMinucias.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolMinucias.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolMinucias.ForeColor = System.Drawing.Color.White;
            this.btnToolMinucias.Location = new System.Drawing.Point(4, 134);
            this.btnToolMinucias.Name = "btnToolMinucias";
            this.btnToolMinucias.Size = new System.Drawing.Size(30, 28);
            this.btnToolMinucias.Text = "⌖";
            this.btnToolMinucias.Click += new System.EventHandler(this.btnToolMinucias_Click);

            this.btnToolCaixa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnToolCaixa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolCaixa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnToolCaixa.FlatAppearance.BorderSize = 1;
            this.btnToolCaixa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolCaixa.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolCaixa.ForeColor = System.Drawing.Color.White;
            this.btnToolCaixa.Location = new System.Drawing.Point(4, 166);
            this.btnToolCaixa.Name = "btnToolCaixa";
            this.btnToolCaixa.Size = new System.Drawing.Size(30, 28);
            this.btnToolCaixa.Text = "▭";
            this.btnToolCaixa.Click += new System.EventHandler(this.btnToolCaixa_Click);

            this.btnToolCristas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolCristas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolCristas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolCristas.FlatAppearance.BorderSize = 1;
            this.btnToolCristas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolCristas.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnToolCristas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolCristas.Location = new System.Drawing.Point(4, 198);
            this.btnToolCristas.Name = "btnToolCristas";
            this.btnToolCristas.Size = new System.Drawing.Size(30, 28);
            this.btnToolCristas.Text = "≋";
            this.btnToolCristas.Click += new System.EventHandler(this.btnToolCristas_Click);

            this.btnToolAjustar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolAjustar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolAjustar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolAjustar.FlatAppearance.BorderSize = 1;
            this.btnToolAjustar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolAjustar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolAjustar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolAjustar.Location = new System.Drawing.Point(4, 230);
            this.btnToolAjustar.Name = "btnToolAjustar";
            this.btnToolAjustar.Size = new System.Drawing.Size(30, 28);
            this.btnToolAjustar.Text = "Γ";
            this.btnToolAjustar.Click += new System.EventHandler(this.btnToolAjustar_Click);

            this.btnToolRodar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolRodar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolRodar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolRodar.FlatAppearance.BorderSize = 1;
            this.btnToolRodar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolRodar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolRodar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolRodar.Location = new System.Drawing.Point(4, 262);
            this.btnToolRodar.Name = "btnToolRodar";
            this.btnToolRodar.Size = new System.Drawing.Size(30, 28);
            this.btnToolRodar.Text = "↻";
            this.btnToolRodar.Click += new System.EventHandler(this.btnToolRodar_Click);

            this.btnToolEspelhar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolEspelhar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolEspelhar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolEspelhar.FlatAppearance.BorderSize = 1;
            this.btnToolEspelhar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolEspelhar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolEspelhar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolEspelhar.Location = new System.Drawing.Point(4, 294);
            this.btnToolEspelhar.Name = "btnToolEspelhar";
            this.btnToolEspelhar.Size = new System.Drawing.Size(30, 28);
            this.btnToolEspelhar.Text = "⇄";
            this.btnToolEspelhar.Click += new System.EventHandler(this.btnToolEspelhar_Click);

            this.btnToolQualidade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolQualidade.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolQualidade.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolQualidade.FlatAppearance.BorderSize = 1;
            this.btnToolQualidade.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolQualidade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnToolQualidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolQualidade.Location = new System.Drawing.Point(4, 326);
            this.btnToolQualidade.Name = "btnToolQualidade";
            this.btnToolQualidade.Size = new System.Drawing.Size(30, 28);
            this.btnToolQualidade.Text = "◐";
            this.btnToolQualidade.Click += new System.EventHandler(this.btnToolQualidade_Click);

            this.btnToolMira.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnToolMira.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnToolMira.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.btnToolMira.FlatAppearance.BorderSize = 1;
            this.btnToolMira.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnToolMira.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnToolMira.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.btnToolMira.Location = new System.Drawing.Point(4, 358);
            this.btnToolMira.Name = "btnToolMira";
            this.btnToolMira.Size = new System.Drawing.Size(30, 28);
            this.btnToolMira.Text = "✛";
            this.btnToolMira.Click += new System.EventHandler(this.btnToolMira_Click);

            // pnlCentro
            this.pnlCentro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(232)))), ((int)(((byte)(238)))));
            this.pnlCentro.Controls.Add(this.pnlPaletaFlutuante);
            this.pnlCentro.Controls.Add(this.picImagem);
            this.pnlCentro.Controls.Add(this.pnlStatusImpressao);
            this.pnlCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCentro.Location = new System.Drawing.Point(38, 66);
            this.pnlCentro.Name = "pnlCentro";
            this.pnlCentro.Size = new System.Drawing.Size(730, 544);

            // pnlPaletaFlutuante (Docked visually at top-right of canvas like IDEMIA QC)
            this.pnlPaletaFlutuante.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPaletaFlutuante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(230)))));
            this.pnlPaletaFlutuante.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlPaletaFlutuante.Controls.Add(this.pnlPaletaCorpo);
            this.pnlPaletaFlutuante.Controls.Add(this.pnlPaletaHeader);
            this.pnlPaletaFlutuante.Location = new System.Drawing.Point(598, 8);
            this.pnlPaletaFlutuante.Name = "pnlPaletaFlutuante";
            this.pnlPaletaFlutuante.Size = new System.Drawing.Size(124, 272);
            this.pnlPaletaFlutuante.TabIndex = 2;

            // pnlPaletaHeader
            this.pnlPaletaHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlPaletaHeader.Controls.Add(this.lblPaletaIcone);
            this.pnlPaletaHeader.Controls.Add(this.btnPaletaToggle);
            this.pnlPaletaHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlPaletaHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlPaletaHeader.Name = "pnlPaletaHeader";
            this.pnlPaletaHeader.Size = new System.Drawing.Size(122, 22);

            this.lblPaletaIcone.AutoSize = true;
            this.lblPaletaIcone.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblPaletaIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblPaletaIcone.Location = new System.Drawing.Point(6, 4);
            this.lblPaletaIcone.Name = "lblPaletaIcone";
            this.lblPaletaIcone.Text = "◎ Ferramentas";

            this.btnPaletaToggle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnPaletaToggle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPaletaToggle.FlatAppearance.BorderSize = 0;
            this.btnPaletaToggle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaletaToggle.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Bold);
            this.btnPaletaToggle.ForeColor = System.Drawing.Color.White;
            this.btnPaletaToggle.Location = new System.Drawing.Point(98, 2);
            this.btnPaletaToggle.Name = "btnPaletaToggle";
            this.btnPaletaToggle.Size = new System.Drawing.Size(21, 18);
            this.btnPaletaToggle.Text = "»";
            this.btnPaletaToggle.Click += new System.EventHandler(this.btnPaletaToggle_Click);

            // pnlPaletaCorpo
            this.pnlPaletaCorpo.Controls.Add(this.lblPalBase);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalSelect);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalPan);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalAddMinucia);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalDelMinucia);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalDelimitar);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalRodarEsq);
            this.pnlPaletaCorpo.Controls.Add(this.lblPalRealce);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalContraste);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalBrilho);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalAuto);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalInverter);
            this.pnlPaletaCorpo.Controls.Add(this.lblPalHist);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalDesfazer);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalLimparRegiao);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalRepor);
            this.pnlPaletaCorpo.Controls.Add(this.btnPalVerHist);
            this.pnlPaletaCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPaletaCorpo.Location = new System.Drawing.Point(0, 22);
            this.pnlPaletaCorpo.Name = "pnlPaletaCorpo";
            this.pnlPaletaCorpo.Size = new System.Drawing.Size(122, 248);

            // Base section
            this.lblPalBase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(200)))));
            this.lblPalBase.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPalBase.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblPalBase.Location = new System.Drawing.Point(0, 0);
            this.lblPalBase.Name = "lblPalBase";
            this.lblPalBase.Size = new System.Drawing.Size(122, 18);
            this.lblPalBase.Text = "  Base";
            this.lblPalBase.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnPalSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnPalSelect.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalSelect.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalSelect.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalSelect.ForeColor = System.Drawing.Color.White;
            this.btnPalSelect.Location = new System.Drawing.Point(6, 22);
            this.btnPalSelect.Name = "btnPalSelect";
            this.btnPalSelect.Size = new System.Drawing.Size(26, 26);
            this.btnPalSelect.Text = "↖";
            this.btnPalSelect.Click += new System.EventHandler(this.btnPalSelect_Click);

            this.btnPalPan.BackColor = System.Drawing.Color.White;
            this.btnPalPan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalPan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalPan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalPan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalPan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalPan.Location = new System.Drawing.Point(34, 22);
            this.btnPalPan.Name = "btnPalPan";
            this.btnPalPan.Size = new System.Drawing.Size(26, 26);
            this.btnPalPan.Text = "✥";
            this.btnPalPan.Click += new System.EventHandler(this.btnPalPan_Click);

            this.btnPalAddMinucia.BackColor = System.Drawing.Color.White;
            this.btnPalAddMinucia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalAddMinucia.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalAddMinucia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalAddMinucia.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnPalAddMinucia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalAddMinucia.Location = new System.Drawing.Point(62, 22);
            this.btnPalAddMinucia.Name = "btnPalAddMinucia";
            this.btnPalAddMinucia.Size = new System.Drawing.Size(26, 26);
            this.btnPalAddMinucia.Text = "●+";
            this.btnPalAddMinucia.Click += new System.EventHandler(this.btnPalAddMinucia_Click);

            this.btnPalDelMinucia.BackColor = System.Drawing.Color.White;
            this.btnPalDelMinucia.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalDelMinucia.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalDelMinucia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalDelMinucia.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnPalDelMinucia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalDelMinucia.Location = new System.Drawing.Point(90, 22);
            this.btnPalDelMinucia.Name = "btnPalDelMinucia";
            this.btnPalDelMinucia.Size = new System.Drawing.Size(26, 26);
            this.btnPalDelMinucia.Text = "●−";
            this.btnPalDelMinucia.Click += new System.EventHandler(this.btnPalDelMinucia_Click);

            this.btnPalDelimitar.BackColor = System.Drawing.Color.White;
            this.btnPalDelimitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalDelimitar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalDelimitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalDelimitar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalDelimitar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalDelimitar.Location = new System.Drawing.Point(6, 52);
            this.btnPalDelimitar.Name = "btnPalDelimitar";
            this.btnPalDelimitar.Size = new System.Drawing.Size(26, 26);
            this.btnPalDelimitar.Text = "▭";
            this.btnPalDelimitar.Click += new System.EventHandler(this.btnPalDelimitar_Click);

            this.btnPalRodarEsq.BackColor = System.Drawing.Color.White;
            this.btnPalRodarEsq.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalRodarEsq.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalRodarEsq.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalRodarEsq.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalRodarEsq.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalRodarEsq.Location = new System.Drawing.Point(34, 52);
            this.btnPalRodarEsq.Name = "btnPalRodarEsq";
            this.btnPalRodarEsq.Size = new System.Drawing.Size(26, 26);
            this.btnPalRodarEsq.Text = "↶";
            this.btnPalRodarEsq.Click += new System.EventHandler(this.btnPalRodarEsq_Click);

            // Realce de Imagem section
            this.lblPalRealce.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(200)))));
            this.lblPalRealce.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPalRealce.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblPalRealce.Location = new System.Drawing.Point(0, 84);
            this.lblPalRealce.Name = "lblPalRealce";
            this.lblPalRealce.Size = new System.Drawing.Size(122, 18);
            this.lblPalRealce.Text = "  Realce de Imagem";
            this.lblPalRealce.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnPalContraste.BackColor = System.Drawing.Color.White;
            this.btnPalContraste.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalContraste.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalContraste.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalContraste.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalContraste.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalContraste.Location = new System.Drawing.Point(6, 106);
            this.btnPalContraste.Name = "btnPalContraste";
            this.btnPalContraste.Size = new System.Drawing.Size(26, 26);
            this.btnPalContraste.Text = "◐";
            this.btnPalContraste.Click += new System.EventHandler(this.btnPalContraste_Click);

            this.btnPalBrilho.BackColor = System.Drawing.Color.White;
            this.btnPalBrilho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalBrilho.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalBrilho.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalBrilho.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalBrilho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalBrilho.Location = new System.Drawing.Point(34, 106);
            this.btnPalBrilho.Name = "btnPalBrilho";
            this.btnPalBrilho.Size = new System.Drawing.Size(26, 26);
            this.btnPalBrilho.Text = "☀";
            this.btnPalBrilho.Click += new System.EventHandler(this.btnPalBrilho_Click);

            this.btnPalAuto.BackColor = System.Drawing.Color.White;
            this.btnPalAuto.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalAuto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalAuto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalAuto.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalAuto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnPalAuto.Location = new System.Drawing.Point(62, 106);
            this.btnPalAuto.Name = "btnPalAuto";
            this.btnPalAuto.Size = new System.Drawing.Size(26, 26);
            this.btnPalAuto.Text = "✦";
            this.btnPalAuto.Click += new System.EventHandler(this.btnPalAuto_Click);

            this.btnPalInverter.BackColor = System.Drawing.Color.White;
            this.btnPalInverter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalInverter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalInverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalInverter.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalInverter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalInverter.Location = new System.Drawing.Point(90, 106);
            this.btnPalInverter.Name = "btnPalInverter";
            this.btnPalInverter.Size = new System.Drawing.Size(26, 26);
            this.btnPalInverter.Text = "⇄";
            this.btnPalInverter.Click += new System.EventHandler(this.btnToolEspelhar_Click);

            // Histórico section
            this.lblPalHist.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(220)))), ((int)(((byte)(200)))));
            this.lblPalHist.Font = new System.Drawing.Font("Segoe UI", 7.2F, System.Drawing.FontStyle.Bold);
            this.lblPalHist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblPalHist.Location = new System.Drawing.Point(0, 138);
            this.lblPalHist.Name = "lblPalHist";
            this.lblPalHist.Size = new System.Drawing.Size(122, 18);
            this.lblPalHist.Text = "  Histórico";
            this.lblPalHist.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            this.btnPalDesfazer.BackColor = System.Drawing.Color.White;
            this.btnPalDesfazer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalDesfazer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalDesfazer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalDesfazer.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalDesfazer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalDesfazer.Location = new System.Drawing.Point(6, 160);
            this.btnPalDesfazer.Name = "btnPalDesfazer";
            this.btnPalDesfazer.Size = new System.Drawing.Size(26, 26);
            this.btnPalDesfazer.Text = "↺";
            this.btnPalDesfazer.Click += new System.EventHandler(this.btnPalDesfazer_Click);

            this.btnPalLimparRegiao.BackColor = System.Drawing.Color.White;
            this.btnPalLimparRegiao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalLimparRegiao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalLimparRegiao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalLimparRegiao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalLimparRegiao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalLimparRegiao.Location = new System.Drawing.Point(34, 160);
            this.btnPalLimparRegiao.Name = "btnPalLimparRegiao";
            this.btnPalLimparRegiao.Size = new System.Drawing.Size(26, 26);
            this.btnPalLimparRegiao.Text = "⌫";
            this.btnPalLimparRegiao.Click += new System.EventHandler(this.btnPalLimparRegiao_Click);

            this.btnPalRepor.BackColor = System.Drawing.Color.White;
            this.btnPalRepor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalRepor.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalRepor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalRepor.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalRepor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.btnPalRepor.Location = new System.Drawing.Point(62, 160);
            this.btnPalRepor.Name = "btnPalRepor";
            this.btnPalRepor.Size = new System.Drawing.Size(26, 26);
            this.btnPalRepor.Text = "⟲";
            this.btnPalRepor.Click += new System.EventHandler(this.btnPalRepor_Click);

            this.btnPalVerHist.BackColor = System.Drawing.Color.White;
            this.btnPalVerHist.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPalVerHist.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPalVerHist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPalVerHist.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPalVerHist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPalVerHist.Location = new System.Drawing.Point(90, 160);
            this.btnPalVerHist.Name = "btnPalVerHist";
            this.btnPalVerHist.Size = new System.Drawing.Size(26, 26);
            this.btnPalVerHist.Text = "▤";
            this.btnPalVerHist.Click += new System.EventHandler(this.btnPalVerHist_Click);

            // picImagem
            this.picImagem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(218)))), ((int)(((byte)(226)))));
            this.picImagem.Cursor = System.Windows.Forms.Cursors.Cross;
            this.picImagem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picImagem.Location = new System.Drawing.Point(0, 0);
            this.picImagem.Name = "picImagem";
            this.picImagem.Size = new System.Drawing.Size(730, 520);
            this.picImagem.TabIndex = 0;
            this.picImagem.TabStop = false;
            this.picImagem.Paint += new System.Windows.Forms.PaintEventHandler(this.picImagem_Paint);
            this.picImagem.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseDown);
            this.picImagem.MouseEnter += new System.EventHandler(this.picImagem_MouseEnter);
            this.picImagem.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseMove);
            this.picImagem.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseUp);

            // pnlStatusImpressao (f2 | W | Q: 198 | M: 123 | OK)
            this.pnlStatusImpressao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlStatusImpressao.Controls.Add(this.lblStatusCodigo);
            this.pnlStatusImpressao.Controls.Add(this.lblStatusPadrao);
            this.pnlStatusImpressao.Controls.Add(this.lblStatusQualidade);
            this.pnlStatusImpressao.Controls.Add(this.lblStatusMinucias);
            this.pnlStatusImpressao.Controls.Add(this.lblStatusEstado);
            this.pnlStatusImpressao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlStatusImpressao.Location = new System.Drawing.Point(0, 520);
            this.pnlStatusImpressao.Name = "pnlStatusImpressao";
            this.pnlStatusImpressao.Size = new System.Drawing.Size(730, 24);

            this.lblStatusCodigo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.lblStatusCodigo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatusCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblStatusCodigo.Location = new System.Drawing.Point(3, 3);
            this.lblStatusCodigo.Name = "lblStatusCodigo";
            this.lblStatusCodigo.Size = new System.Drawing.Size(34, 18);
            this.lblStatusCodigo.Text = "f2";
            this.lblStatusCodigo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblStatusPadrao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblStatusPadrao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblStatusPadrao.ForeColor = System.Drawing.Color.White;
            this.lblStatusPadrao.Location = new System.Drawing.Point(41, 3);
            this.lblStatusPadrao.Name = "lblStatusPadrao";
            this.lblStatusPadrao.Size = new System.Drawing.Size(34, 18);
            this.lblStatusPadrao.Text = "W";
            this.lblStatusPadrao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblStatusQualidade.AutoSize = true;
            this.lblStatusQualidade.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lblStatusQualidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.lblStatusQualidade.Location = new System.Drawing.Point(108, 4);
            this.lblStatusQualidade.Name = "lblStatusQualidade";
            this.lblStatusQualidade.Text = "Q: 0";

            this.lblStatusMinucias.AutoSize = true;
            this.lblStatusMinucias.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lblStatusMinucias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.lblStatusMinucias.Location = new System.Drawing.Point(214, 4);
            this.lblStatusMinucias.Name = "lblStatusMinucias";
            this.lblStatusMinucias.Text = "M: 0";

            this.lblStatusEstado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatusEstado.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblStatusEstado.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.lblStatusEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(110)))), ((int)(((byte)(231)))), ((int)(((byte)(183)))));
            this.lblStatusEstado.Location = new System.Drawing.Point(618, 4);
            this.lblStatusEstado.Name = "lblStatusEstado";
            this.lblStatusEstado.Size = new System.Drawing.Size(104, 16);
            this.lblStatusEstado.Text = "OK";
            this.lblStatusEstado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblStatusEstado.Click += new System.EventHandler(this.lblStatusEstado_Click);

            // pnlDireita
            this.pnlDireita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlDireita.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlDireita.Controls.Add(this.pnlMaosTopo);
            this.pnlDireita.Controls.Add(this.chkAutoSalvar);
            this.pnlDireita.Controls.Add(this.lblExencao);
            this.pnlDireita.Controls.Add(this.cmbExencao);
            this.pnlDireita.Controls.Add(this.lblPreferencia);
            this.pnlDireita.Controls.Add(this.cmbPreferencia);
            this.pnlDireita.Controls.Add(this.lblLimiar);
            this.pnlDireita.Controls.Add(this.cmbLimiar);
            this.pnlDireita.Controls.Add(this.btnRecalcularLimiar);
            this.pnlDireita.Controls.Add(this.btnProcessar);
            this.pnlDireita.Controls.Add(this.btnExportar);
            this.pnlDireita.Controls.Add(this.lblResumoFerramenta);
            this.pnlDireita.Controls.Add(this.btnGuardarContinuar);
            this.pnlDireita.Controls.Add(this.btnCancelarContinuar);
            this.pnlDireita.Controls.Add(this.btnCancelar);
            this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDireita.Location = new System.Drawing.Point(768, 66);
            this.pnlDireita.Name = "pnlDireita";
            this.pnlDireita.Size = new System.Drawing.Size(232, 544);

            // pnlMaosTopo (Hands diagram + Roladas / Planas)
            this.pnlMaosTopo.BackColor = System.Drawing.Color.White;
            this.pnlMaosTopo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlMaosTopo.Controls.Add(this.picMaos);
            this.pnlMaosTopo.Controls.Add(this.btnRoladas);
            this.pnlMaosTopo.Controls.Add(this.btnPlanas);
            this.pnlMaosTopo.Location = new System.Drawing.Point(8, 8);
            this.pnlMaosTopo.Name = "pnlMaosTopo";
            this.pnlMaosTopo.Size = new System.Drawing.Size(214, 92);

            this.picMaos.BackColor = System.Drawing.Color.White;
            this.picMaos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.picMaos.Location = new System.Drawing.Point(2, 2);
            this.picMaos.Name = "picMaos";
            this.picMaos.Size = new System.Drawing.Size(142, 86);
            this.picMaos.Paint += new System.Windows.Forms.PaintEventHandler(this.picMaos_Paint);
            this.picMaos.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picMaos_MouseDown);

            this.btnRoladas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnRoladas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRoladas.FlatAppearance.BorderSize = 0;
            this.btnRoladas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRoladas.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRoladas.ForeColor = System.Drawing.Color.White;
            this.btnRoladas.Location = new System.Drawing.Point(148, 8);
            this.btnRoladas.Name = "btnRoladas";
            this.btnRoladas.Size = new System.Drawing.Size(60, 34);
            this.btnRoladas.Text = "Roladas";
            this.btnRoladas.Click += new System.EventHandler(this.btnRoladas_Click);

            this.btnPlanas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(230)))), ((int)(((byte)(216)))));
            this.btnPlanas.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlanas.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(156)))), ((int)(((byte)(130)))));
            this.btnPlanas.FlatAppearance.BorderSize = 1;
            this.btnPlanas.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlanas.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnPlanas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPlanas.Location = new System.Drawing.Point(148, 48);
            this.btnPlanas.Name = "btnPlanas";
            this.btnPlanas.Size = new System.Drawing.Size(60, 34);
            this.btnPlanas.Text = "Planas";
            this.btnPlanas.Click += new System.EventHandler(this.btnPlanas_Click);

            // chkAutoSalvar
            this.chkAutoSalvar.AutoSize = true;
            this.chkAutoSalvar.Checked = true;
            this.chkAutoSalvar.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoSalvar.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.chkAutoSalvar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.chkAutoSalvar.Location = new System.Drawing.Point(10, 108);
            this.chkAutoSalvar.Name = "chkAutoSalvar";
            this.chkAutoSalvar.Text = "Guardar automaticamente ao avançar";

            // lblExencao & cmbExencao
            this.lblExencao.AutoSize = true;
            this.lblExencao.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblExencao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.lblExencao.Location = new System.Drawing.Point(10, 134);
            this.lblExencao.Name = "lblExencao";
            this.lblExencao.Text = "Exceção";

            this.cmbExencao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbExencao.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.cmbExencao.Items.AddRange(new object[] {
            "Nenhuma",
            "Amputado",
            "Cicatriz / Ferimento",
            "Ligadura",
            "Ilegível",
            "Faltante"});
            this.cmbExencao.Location = new System.Drawing.Point(10, 152);
            this.cmbExencao.Name = "cmbExencao";
            this.cmbExencao.Size = new System.Drawing.Size(210, 21);
            this.cmbExencao.SelectedIndexChanged += new System.EventHandler(this.cmbExencao_SelectedIndexChanged);

            // lblPreferencia & cmbPreferencia
            this.lblPreferencia.AutoSize = true;
            this.lblPreferencia.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblPreferencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.lblPreferencia.Location = new System.Drawing.Point(10, 184);
            this.lblPreferencia.Name = "lblPreferencia";
            this.lblPreferencia.Text = "Preferência de Composição";

            this.cmbPreferencia.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPreferencia.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.cmbPreferencia.Items.AddRange(new object[] {
            "Automático",
            "Priorizar Rolada",
            "Priorizar Plana",
            "Combinada"});
            this.cmbPreferencia.Location = new System.Drawing.Point(10, 202);
            this.cmbPreferencia.Name = "cmbPreferencia";
            this.cmbPreferencia.Size = new System.Drawing.Size(210, 21);
            this.cmbPreferencia.SelectedIndexChanged += new System.EventHandler(this.cmbPreferencia_SelectedIndexChanged);

            // lblLimiar & cmbLimiar
            this.lblLimiar.AutoSize = true;
            this.lblLimiar.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblLimiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.lblLimiar.Location = new System.Drawing.Point(10, 234);
            this.lblLimiar.Name = "lblLimiar";
            this.lblLimiar.Text = "Limiar de Minúcias";

            this.cmbLimiar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLimiar.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.cmbLimiar.Items.AddRange(new object[] {
            "0",
            "10",
            "20",
            "30",
            "40",
            "50",
            "60",
            "80",
            "100"});
            this.cmbLimiar.Location = new System.Drawing.Point(10, 252);
            this.cmbLimiar.Name = "cmbLimiar";
            this.cmbLimiar.Size = new System.Drawing.Size(176, 21);
            this.cmbLimiar.SelectedIndexChanged += new System.EventHandler(this.cmbLimiar_SelectedIndexChanged);

            this.btnRecalcularLimiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.btnRecalcularLimiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRecalcularLimiar.FlatAppearance.BorderSize = 0;
            this.btnRecalcularLimiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecalcularLimiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRecalcularLimiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnRecalcularLimiar.Location = new System.Drawing.Point(192, 251);
            this.btnRecalcularLimiar.Name = "btnRecalcularLimiar";
            this.btnRecalcularLimiar.Size = new System.Drawing.Size(28, 23);
            this.btnRecalcularLimiar.Text = "↻";
            this.btnRecalcularLimiar.Click += new System.EventHandler(this.btnProcessar_Click);

            // btnProcessar
            this.btnProcessar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnProcessar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcessar.FlatAppearance.BorderSize = 0;
            this.btnProcessar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcessar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnProcessar.ForeColor = System.Drawing.Color.White;
            this.btnProcessar.Location = new System.Drawing.Point(10, 290);
            this.btnProcessar.Name = "btnProcessar";
            this.btnProcessar.Size = new System.Drawing.Size(210, 29);
            this.btnProcessar.Text = "Processar Impressão";
            this.btnProcessar.Click += new System.EventHandler(this.btnProcessar_Click);

            // btnExportar
            this.btnExportar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnExportar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportar.FlatAppearance.BorderSize = 0;
            this.btnExportar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnExportar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnExportar.Location = new System.Drawing.Point(10, 326);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(210, 29);
            this.btnExportar.Text = "Exportar Imagem";
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);

            // lblResumoFerramenta
            this.lblResumoFerramenta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(236)))), ((int)(((byte)(218)))));
            this.lblResumoFerramenta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblResumoFerramenta.Font = new System.Drawing.Font("Segoe UI", 7.6F);
            this.lblResumoFerramenta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(42)))), ((int)(((byte)(32)))));
            this.lblResumoFerramenta.Location = new System.Drawing.Point(10, 366);
            this.lblResumoFerramenta.Name = "lblResumoFerramenta";
            this.lblResumoFerramenta.Padding = new System.Windows.Forms.Padding(4);
            this.lblResumoFerramenta.Size = new System.Drawing.Size(210, 56);
            this.lblResumoFerramenta.Text = "Ferramenta: Selecionar\r\nZoom: 100%  |  Brilho: 0  |  Contraste: 0";

            // Bottom action buttons anchored to Bottom
            this.btnGuardarContinuar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnGuardarContinuar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnGuardarContinuar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardarContinuar.FlatAppearance.BorderSize = 0;
            this.btnGuardarContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarContinuar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardarContinuar.ForeColor = System.Drawing.Color.White;
            this.btnGuardarContinuar.Location = new System.Drawing.Point(10, 434);
            this.btnGuardarContinuar.Name = "btnGuardarContinuar";
            this.btnGuardarContinuar.Size = new System.Drawing.Size(210, 30);
            this.btnGuardarContinuar.Text = "Guardar e Continuar";
            this.btnGuardarContinuar.Click += new System.EventHandler(this.btnGuardarContinuar_Click);

            this.btnCancelarContinuar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelarContinuar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnCancelarContinuar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelarContinuar.FlatAppearance.BorderSize = 0;
            this.btnCancelarContinuar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelarContinuar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelarContinuar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCancelarContinuar.Location = new System.Drawing.Point(10, 470);
            this.btnCancelarContinuar.Name = "btnCancelarContinuar";
            this.btnCancelarContinuar.Size = new System.Drawing.Size(210, 30);
            this.btnCancelarContinuar.Text = "Cancelar e Continuar";
            this.btnCancelarContinuar.Click += new System.EventHandler(this.btnCancelarContinuar_Click);

            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(62)))), ((int)(((byte)(48)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.White;
            this.btnCancelar.Location = new System.Drawing.Point(10, 506);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(210, 30);
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);

            // EditorImpressaoForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1000, 610);
            this.Controls.Add(this.pnlCentro);
            this.Controls.Add(this.pnlDireita);
            this.Controls.Add(this.pnlFerramentasLateral);
            this.Controls.Add(this.pnlSubTopo);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(840, 540);
            this.Name = "EditorImpressaoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Editor de Impressão Digital (CQ)";
            this.WindowState = System.Windows.Forms.FormWindowState.Normal;
            this.Load += new System.EventHandler(this.EditorImpressaoForm_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlSubTopo.ResumeLayout(false);
            this.pnlFerramentasLateral.ResumeLayout(false);
            this.pnlCentro.ResumeLayout(false);
            this.pnlPaletaFlutuante.ResumeLayout(false);
            this.pnlPaletaHeader.ResumeLayout(false);
            this.pnlPaletaHeader.PerformLayout();
            this.pnlPaletaCorpo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).EndInit();
            this.pnlStatusImpressao.ResumeLayout(false);
            this.pnlStatusImpressao.PerformLayout();
            this.pnlDireita.ResumeLayout(false);
            this.pnlDireita.PerformLayout();
            this.pnlMaosTopo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMaos)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
