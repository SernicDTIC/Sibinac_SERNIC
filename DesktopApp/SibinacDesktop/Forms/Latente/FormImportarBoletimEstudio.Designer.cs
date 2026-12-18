using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.Latente;

partial class FormImportarBoletimEstudio
{
	private System.ComponentModel.IContainer components = null;

	private Panel pnlHeader;
	private Panel pnlLinha;
	private Label lblTit;
	private Label lblSub;

	private Panel pnlFooter;
	private Button btnReset;
	private Button btnRestaurarOriginal;
	private Button _btnCrop;
	private Button btnCancelarCrop;
	private Button btnOk;
	private Button btnCancel;

	private Panel pnlSlots;
	private GroupBox grpSlot1;
	private PictureBox _picBoletim;
	private Button btnRotEsq1;
	private Button btnRotDir1;
	private Button btnAdd1;
	private Button btnDel1;
	private Button btnFlipH;
	private Button btnFlipV;

	private GroupBox grpSlot2;
	private PictureBox _picFoto;
	private Button btnRotEsq2;
	private Button btnRotDir2;
	private Button btnAdd2;
	private Button btnDel2;

	private Panel pnlFerramentas;
	private GroupBox grpAjustes;
	private Label lblBrilho;
	private Label _lblValBrilho;
	private TrackBar _trkBrilho;
	private Label lblContraste;
	private Label _lblValContraste;
	private TrackBar _trkContraste;
	private Label lblSaturacao;
	private Label _lblValSaturacao;
	private TrackBar _trkSaturacao;
	private Label lblDehaze;
	private Label _lblValDehaze;
	private TrackBar _trkDehaze;
	private Label lblNitidez;
	private Label _lblValNitidez;
	private TrackBar _trkNitidez;
	private Label lblGama;
	private Label _lblValGama;
	private TrackBar _trkGama;
	private Label lblCol;
	private ComboBox _cmbColorizacao;
	private CheckBox _chkEqualizarHist;
	private CheckBox _chkBinarizar;
	private CheckBox _chkInverter;
	private Button btnPresetForense;

	private Panel pnlCentroPrev;
	private GroupBox grpPrev;
	private PictureBox _picPreviewAtivo;

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			components?.Dispose();
			_toolTip?.Dispose();
			_origBoletim?.Dispose();
			_origFoto?.Dispose();
			_backupBoletim?.Dispose();
			_backupFoto?.Dispose();
			_procBoletim?.Dispose();
			_procFoto?.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormImportarBoletimEstudio));
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTit = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.pnlLinha = new System.Windows.Forms.Panel();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.btnReset = new System.Windows.Forms.Button();
            this.btnRestaurarOriginal = new System.Windows.Forms.Button();
            this._btnCrop = new System.Windows.Forms.Button();
            this.btnCancelarCrop = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.pnlSlots = new System.Windows.Forms.Panel();
            this.grpSlot1 = new System.Windows.Forms.GroupBox();
            this._picBoletim = new System.Windows.Forms.PictureBox();
            this.btnRotEsq1 = new System.Windows.Forms.Button();
            this.btnRotDir1 = new System.Windows.Forms.Button();
            this.btnAdd1 = new System.Windows.Forms.Button();
            this.btnDel1 = new System.Windows.Forms.Button();
            this.btnFlipH = new System.Windows.Forms.Button();
            this.btnFlipV = new System.Windows.Forms.Button();
            this.grpSlot2 = new System.Windows.Forms.GroupBox();
            this._picFoto = new System.Windows.Forms.PictureBox();
            this.btnRotEsq2 = new System.Windows.Forms.Button();
            this.btnRotDir2 = new System.Windows.Forms.Button();
            this.btnAdd2 = new System.Windows.Forms.Button();
            this.btnDel2 = new System.Windows.Forms.Button();
            this.pnlFerramentas = new System.Windows.Forms.Panel();
            this.grpAjustes = new System.Windows.Forms.GroupBox();
            this.lblBrilho = new System.Windows.Forms.Label();
            this._lblValBrilho = new System.Windows.Forms.Label();
            this._trkBrilho = new System.Windows.Forms.TrackBar();
            this.lblContraste = new System.Windows.Forms.Label();
            this._lblValContraste = new System.Windows.Forms.Label();
            this._trkContraste = new System.Windows.Forms.TrackBar();
            this.lblSaturacao = new System.Windows.Forms.Label();
            this._lblValSaturacao = new System.Windows.Forms.Label();
            this._trkSaturacao = new System.Windows.Forms.TrackBar();
            this.lblDehaze = new System.Windows.Forms.Label();
            this._lblValDehaze = new System.Windows.Forms.Label();
            this._trkDehaze = new System.Windows.Forms.TrackBar();
            this.lblNitidez = new System.Windows.Forms.Label();
            this._lblValNitidez = new System.Windows.Forms.Label();
            this._trkNitidez = new System.Windows.Forms.TrackBar();
            this.lblGama = new System.Windows.Forms.Label();
            this._lblValGama = new System.Windows.Forms.Label();
            this._trkGama = new System.Windows.Forms.TrackBar();
            this.lblCol = new System.Windows.Forms.Label();
            this._cmbColorizacao = new System.Windows.Forms.ComboBox();
            this._chkEqualizarHist = new System.Windows.Forms.CheckBox();
            this._chkBinarizar = new System.Windows.Forms.CheckBox();
            this._chkInverter = new System.Windows.Forms.CheckBox();
            this.btnPresetForense = new System.Windows.Forms.Button();
            this.pnlCentroPrev = new System.Windows.Forms.Panel();
            this.grpPrev = new System.Windows.Forms.GroupBox();
            this._picPreviewAtivo = new System.Windows.Forms.PictureBox();
            this.pnlHeader.SuspendLayout();
            this.pnlFooter.SuspendLayout();
            this.pnlSlots.SuspendLayout();
            this.grpSlot1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picBoletim)).BeginInit();
            this.grpSlot2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picFoto)).BeginInit();
            this.pnlFerramentas.SuspendLayout();
            this.grpAjustes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._trkBrilho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkContraste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkSaturacao)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkDehaze)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkNitidez)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkGama)).BeginInit();
            this.pnlCentroPrev.SuspendLayout();
            this.grpPrev.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewAtivo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(54)))), ((int)(((byte)(70)))));
            this.pnlHeader.Controls.Add(this.lblTit);
            this.pnlHeader.Controls.Add(this.lblSub);
            this.pnlHeader.Controls.Add(this.pnlLinha);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(14, 0, 14, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1060, 46);
            this.pnlHeader.TabIndex = 4;
            // 
            // lblTit
            // 
            this.lblTit.AutoSize = true;
            this.lblTit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTit.ForeColor = System.Drawing.Color.White;
            this.lblTit.Location = new System.Drawing.Point(14, 6);
            this.lblTit.Name = "lblTit";
            this.lblTit.Size = new System.Drawing.Size(434, 17);
            this.lblTit.TabIndex = 0;
            this.lblTit.Text = "Importar Imagem do Boletim & Estúdio de Aprimoramento Biométrico";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(208)))), ((int)(((byte)(118)))));
            this.lblSub.Location = new System.Drawing.Point(14, 25);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(459, 12);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Ajuste rotação, brilho, contraste, dehaze, nitidez e colorização antes de segment" +
    "ar as impressões digitais";
            // 
            // pnlLinha
            // 
            this.pnlLinha.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.pnlLinha.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlLinha.Location = new System.Drawing.Point(14, 43);
            this.pnlLinha.Name = "pnlLinha";
            this.pnlLinha.Size = new System.Drawing.Size(1032, 3);
            this.pnlLinha.TabIndex = 2;
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.White;
            this.pnlFooter.Controls.Add(this.btnReset);
            this.pnlFooter.Controls.Add(this.btnRestaurarOriginal);
            this.pnlFooter.Controls.Add(this._btnCrop);
            this.pnlFooter.Controls.Add(this.btnCancelarCrop);
            this.pnlFooter.Controls.Add(this.btnOk);
            this.pnlFooter.Controls.Add(this.btnCancel);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 598);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            this.pnlFooter.Size = new System.Drawing.Size(1060, 52);
            this.pnlFooter.TabIndex = 3;
            // 
            // btnReset
            // 
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.btnReset.Location = new System.Drawing.Point(14, 8);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(118, 36);
            this.btnReset.TabIndex = 0;
            this.btnReset.Text = "↺  Repor Ajustes";
            this.btnReset.Click += new System.EventHandler(this.BtnReset_Click);
            // 
            // btnRestaurarOriginal
            // 
            this.btnRestaurarOriginal.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.btnRestaurarOriginal.Location = new System.Drawing.Point(140, 8);
            this.btnRestaurarOriginal.Name = "btnRestaurarOriginal";
            this.btnRestaurarOriginal.Size = new System.Drawing.Size(140, 36);
            this.btnRestaurarOriginal.TabIndex = 1;
            this.btnRestaurarOriginal.Text = "↩  Restaurar Original";
            this.btnRestaurarOriginal.Click += new System.EventHandler(this.BtnRestaurarOriginal_Click);
            // 
            // _btnCrop
            // 
            this._btnCrop.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this._btnCrop.Location = new System.Drawing.Point(288, 8);
            this._btnCrop.Name = "_btnCrop";
            this._btnCrop.Size = new System.Drawing.Size(134, 36);
            this._btnCrop.TabIndex = 2;
            this._btnCrop.Text = "✂  Recortar";
            this._btnCrop.Click += new System.EventHandler(this.BtnCrop_Click);
            // 
            // btnCancelarCrop
            // 
            this.btnCancelarCrop.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this.btnCancelarCrop.Location = new System.Drawing.Point(430, 8);
            this.btnCancelarCrop.Name = "btnCancelarCrop";
            this.btnCancelarCrop.Size = new System.Drawing.Size(134, 36);
            this.btnCancelarCrop.TabIndex = 3;
            this.btnCancelarCrop.Text = "✕  Cancelar Recorte";
            this.btnCancelarCrop.Visible = false;
            this.btnCancelarCrop.Click += new System.EventHandler(this.BtnCancelarCrop_Click);
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnOk.Location = new System.Drawing.Point(680, 8);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(196, 36);
            this.btnOk.TabIndex = 4;
            this.btnOk.Text = "✔  OK — Usar imagem editada";
            this.btnOk.Click += new System.EventHandler(this.BtnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnCancel.Location = new System.Drawing.Point(886, 8);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(150, 36);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "✕  Cancelar";
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);
            // 
            // pnlSlots
            // 
            this.pnlSlots.Controls.Add(this.grpSlot1);
            this.pnlSlots.Controls.Add(this.grpSlot2);
            this.pnlSlots.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSlots.Location = new System.Drawing.Point(0, 46);
            this.pnlSlots.Name = "pnlSlots";
            this.pnlSlots.Padding = new System.Windows.Forms.Padding(10);
            this.pnlSlots.Size = new System.Drawing.Size(370, 552);
            this.pnlSlots.TabIndex = 2;
            // 
            // grpSlot1
            // 
            this.grpSlot1.BackColor = System.Drawing.Color.White;
            this.grpSlot1.Controls.Add(this._picBoletim);
            this.grpSlot1.Controls.Add(this.btnRotEsq1);
            this.grpSlot1.Controls.Add(this.btnRotDir1);
            this.grpSlot1.Controls.Add(this.btnAdd1);
            this.grpSlot1.Controls.Add(this.btnDel1);
            this.grpSlot1.Controls.Add(this.btnFlipH);
            this.grpSlot1.Controls.Add(this.btnFlipV);
            this.grpSlot1.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.grpSlot1.Location = new System.Drawing.Point(10, 10);
            this.grpSlot1.Name = "grpSlot1";
            this.grpSlot1.Size = new System.Drawing.Size(350, 260);
            this.grpSlot1.TabIndex = 0;
            this.grpSlot1.TabStop = false;
            this.grpSlot1.Text = "Formulário de Dados MZ - Frente";
            // 
            // _picBoletim
            // 
            this._picBoletim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._picBoletim.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picBoletim.Cursor = System.Windows.Forms.Cursors.Hand;
            this._picBoletim.Location = new System.Drawing.Point(10, 22);
            this._picBoletim.Name = "_picBoletim";
            this._picBoletim.Size = new System.Drawing.Size(210, 226);
            this._picBoletim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picBoletim.TabIndex = 0;
            this._picBoletim.TabStop = false;
            this._picBoletim.Click += new System.EventHandler(this.PicBoletim_Click);
            // 
            // btnRotEsq1
            // 
            this.btnRotEsq1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.btnRotEsq1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRotEsq1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRotEsq1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRotEsq1.Location = new System.Drawing.Point(228, 44);
            this.btnRotEsq1.Name = "btnRotEsq1";
            this.btnRotEsq1.Size = new System.Drawing.Size(36, 34);
            this.btnRotEsq1.TabIndex = 1;
            this.btnRotEsq1.Text = "↺";
            this.btnRotEsq1.UseVisualStyleBackColor = false;
            this.btnRotEsq1.Click += new System.EventHandler(this.BtnRotEsq1_Click);
            // 
            // btnRotDir1
            // 
            this.btnRotDir1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.btnRotDir1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRotDir1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRotDir1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRotDir1.Location = new System.Drawing.Point(228, 86);
            this.btnRotDir1.Name = "btnRotDir1";
            this.btnRotDir1.Size = new System.Drawing.Size(36, 34);
            this.btnRotDir1.TabIndex = 2;
            this.btnRotDir1.Text = "↻";
            this.btnRotDir1.UseVisualStyleBackColor = false;
            this.btnRotDir1.Click += new System.EventHandler(this.BtnRotDir1_Click);
            // 
            // btnAdd1
            // 
            this.btnAdd1.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.btnAdd1.Location = new System.Drawing.Point(272, 44);
            this.btnAdd1.Name = "btnAdd1";
            this.btnAdd1.Size = new System.Drawing.Size(68, 34);
            this.btnAdd1.TabIndex = 3;
            this.btnAdd1.Text = "＋ Add";
            this.btnAdd1.Click += new System.EventHandler(this.BtnAdd1_Click);
            // 
            // btnDel1
            // 
            this.btnDel1.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.btnDel1.Location = new System.Drawing.Point(272, 86);
            this.btnDel1.Name = "btnDel1";
            this.btnDel1.Size = new System.Drawing.Size(68, 34);
            this.btnDel1.TabIndex = 4;
            this.btnDel1.Text = "🗑 Rem.";
            this.btnDel1.Click += new System.EventHandler(this.BtnDel1_Click);
            // 
            // btnFlipH
            // 
            this.btnFlipH.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnFlipH.Location = new System.Drawing.Point(228, 134);
            this.btnFlipH.Name = "btnFlipH";
            this.btnFlipH.Size = new System.Drawing.Size(112, 28);
            this.btnFlipH.TabIndex = 5;
            this.btnFlipH.Text = "↔  Espelhar H";
            this.btnFlipH.Click += new System.EventHandler(this.BtnFlipH_Click);
            // 
            // btnFlipV
            // 
            this.btnFlipV.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.btnFlipV.Location = new System.Drawing.Point(228, 168);
            this.btnFlipV.Name = "btnFlipV";
            this.btnFlipV.Size = new System.Drawing.Size(112, 28);
            this.btnFlipV.TabIndex = 6;
            this.btnFlipV.Text = "↕  Espelhar V";
            this.btnFlipV.Click += new System.EventHandler(this.BtnFlipV_Click);
            // 
            // grpSlot2
            // 
            this.grpSlot2.BackColor = System.Drawing.Color.White;
            this.grpSlot2.Controls.Add(this._picFoto);
            this.grpSlot2.Controls.Add(this.btnRotEsq2);
            this.grpSlot2.Controls.Add(this.btnRotDir2);
            this.grpSlot2.Controls.Add(this.btnAdd2);
            this.grpSlot2.Controls.Add(this.btnDel2);
            this.grpSlot2.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.grpSlot2.Location = new System.Drawing.Point(10, 278);
            this.grpSlot2.Name = "grpSlot2";
            this.grpSlot2.Size = new System.Drawing.Size(350, 252);
            this.grpSlot2.TabIndex = 1;
            this.grpSlot2.TabStop = false;
            this.grpSlot2.Text = "Cartão de Foto - Frente";
            // 
            // _picFoto
            // 
            this._picFoto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._picFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picFoto.Cursor = System.Windows.Forms.Cursors.Hand;
            this._picFoto.Location = new System.Drawing.Point(10, 22);
            this._picFoto.Name = "_picFoto";
            this._picFoto.Size = new System.Drawing.Size(210, 218);
            this._picFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picFoto.TabIndex = 0;
            this._picFoto.TabStop = false;
            this._picFoto.Click += new System.EventHandler(this.PicFoto_Click);
            // 
            // btnRotEsq2
            // 
            this.btnRotEsq2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.btnRotEsq2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRotEsq2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRotEsq2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRotEsq2.Location = new System.Drawing.Point(228, 54);
            this.btnRotEsq2.Name = "btnRotEsq2";
            this.btnRotEsq2.Size = new System.Drawing.Size(36, 34);
            this.btnRotEsq2.TabIndex = 1;
            this.btnRotEsq2.Text = "↺";
            this.btnRotEsq2.UseVisualStyleBackColor = false;
            this.btnRotEsq2.Click += new System.EventHandler(this.BtnRotEsq2_Click);
            // 
            // btnRotDir2
            // 
            this.btnRotDir2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.btnRotDir2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRotDir2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRotDir2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRotDir2.Location = new System.Drawing.Point(228, 96);
            this.btnRotDir2.Name = "btnRotDir2";
            this.btnRotDir2.Size = new System.Drawing.Size(36, 34);
            this.btnRotDir2.TabIndex = 2;
            this.btnRotDir2.Text = "↻";
            this.btnRotDir2.UseVisualStyleBackColor = false;
            this.btnRotDir2.Click += new System.EventHandler(this.BtnRotDir2_Click);
            // 
            // btnAdd2
            // 
            this.btnAdd2.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.btnAdd2.Location = new System.Drawing.Point(272, 54);
            this.btnAdd2.Name = "btnAdd2";
            this.btnAdd2.Size = new System.Drawing.Size(68, 34);
            this.btnAdd2.TabIndex = 3;
            this.btnAdd2.Text = "＋ Add";
            this.btnAdd2.Click += new System.EventHandler(this.BtnAdd2_Click);
            // 
            // btnDel2
            // 
            this.btnDel2.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.btnDel2.Location = new System.Drawing.Point(272, 96);
            this.btnDel2.Name = "btnDel2";
            this.btnDel2.Size = new System.Drawing.Size(68, 34);
            this.btnDel2.TabIndex = 4;
            this.btnDel2.Text = "🗑 Rem.";
            this.btnDel2.Click += new System.EventHandler(this.BtnDel2_Click);
            // 
            // pnlFerramentas
            // 
            this.pnlFerramentas.Controls.Add(this.grpAjustes);
            this.pnlFerramentas.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlFerramentas.Location = new System.Drawing.Point(750, 46);
            this.pnlFerramentas.Name = "pnlFerramentas";
            this.pnlFerramentas.Padding = new System.Windows.Forms.Padding(8, 10, 10, 10);
            this.pnlFerramentas.Size = new System.Drawing.Size(310, 552);
            this.pnlFerramentas.TabIndex = 1;
            // 
            // grpAjustes
            // 
            this.grpAjustes.BackColor = System.Drawing.Color.White;
            this.grpAjustes.Controls.Add(this.lblBrilho);
            this.grpAjustes.Controls.Add(this._lblValBrilho);
            this.grpAjustes.Controls.Add(this._trkBrilho);
            this.grpAjustes.Controls.Add(this.lblContraste);
            this.grpAjustes.Controls.Add(this._lblValContraste);
            this.grpAjustes.Controls.Add(this._trkContraste);
            this.grpAjustes.Controls.Add(this.lblSaturacao);
            this.grpAjustes.Controls.Add(this._lblValSaturacao);
            this.grpAjustes.Controls.Add(this._trkSaturacao);
            this.grpAjustes.Controls.Add(this.lblDehaze);
            this.grpAjustes.Controls.Add(this._lblValDehaze);
            this.grpAjustes.Controls.Add(this._trkDehaze);
            this.grpAjustes.Controls.Add(this.lblNitidez);
            this.grpAjustes.Controls.Add(this._lblValNitidez);
            this.grpAjustes.Controls.Add(this._trkNitidez);
            this.grpAjustes.Controls.Add(this.lblGama);
            this.grpAjustes.Controls.Add(this._lblValGama);
            this.grpAjustes.Controls.Add(this._trkGama);
            this.grpAjustes.Controls.Add(this.lblCol);
            this.grpAjustes.Controls.Add(this._cmbColorizacao);
            this.grpAjustes.Controls.Add(this._chkEqualizarHist);
            this.grpAjustes.Controls.Add(this._chkBinarizar);
            this.grpAjustes.Controls.Add(this._chkInverter);
            this.grpAjustes.Controls.Add(this.btnPresetForense);
            this.grpAjustes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAjustes.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.grpAjustes.Location = new System.Drawing.Point(8, 10);
            this.grpAjustes.Name = "grpAjustes";
            this.grpAjustes.Size = new System.Drawing.Size(292, 532);
            this.grpAjustes.TabIndex = 0;
            this.grpAjustes.TabStop = false;
            this.grpAjustes.Text = "Aprimoramento & Edição Pericial";
            // 
            // lblBrilho
            // 
            this.lblBrilho.AutoSize = true;
            this.lblBrilho.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblBrilho.Location = new System.Drawing.Point(12, 26);
            this.lblBrilho.Name = "lblBrilho";
            this.lblBrilho.Size = new System.Drawing.Size(41, 13);
            this.lblBrilho.TabIndex = 0;
            this.lblBrilho.Text = "Brilho:";
            // 
            // _lblValBrilho
            // 
            this._lblValBrilho.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValBrilho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValBrilho.Location = new System.Drawing.Point(236, 26);
            this._lblValBrilho.Name = "_lblValBrilho";
            this._lblValBrilho.Size = new System.Drawing.Size(42, 15);
            this._lblValBrilho.TabIndex = 1;
            this._lblValBrilho.Text = "0";
            this._lblValBrilho.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkBrilho
            // 
            this._trkBrilho.AutoSize = false;
            this._trkBrilho.Location = new System.Drawing.Point(10, 42);
            this._trkBrilho.Maximum = 100;
            this._trkBrilho.Minimum = -100;
            this._trkBrilho.Name = "_trkBrilho";
            this._trkBrilho.Size = new System.Drawing.Size(270, 30);
            this._trkBrilho.TabIndex = 0;
            this._trkBrilho.TickFrequency = 20;
            this._trkBrilho.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblContraste
            // 
            this.lblContraste.AutoSize = true;
            this.lblContraste.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblContraste.Location = new System.Drawing.Point(12, 74);
            this.lblContraste.Name = "lblContraste";
            this.lblContraste.Size = new System.Drawing.Size(60, 13);
            this.lblContraste.TabIndex = 2;
            this.lblContraste.Text = "Contraste:";
            // 
            // _lblValContraste
            // 
            this._lblValContraste.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValContraste.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValContraste.Location = new System.Drawing.Point(236, 74);
            this._lblValContraste.Name = "_lblValContraste";
            this._lblValContraste.Size = new System.Drawing.Size(42, 15);
            this._lblValContraste.TabIndex = 3;
            this._lblValContraste.Text = "0";
            this._lblValContraste.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkContraste
            // 
            this._trkContraste.AutoSize = false;
            this._trkContraste.Location = new System.Drawing.Point(10, 90);
            this._trkContraste.Maximum = 100;
            this._trkContraste.Minimum = -100;
            this._trkContraste.Name = "_trkContraste";
            this._trkContraste.Size = new System.Drawing.Size(270, 30);
            this._trkContraste.TabIndex = 1;
            this._trkContraste.TickFrequency = 20;
            this._trkContraste.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblSaturacao
            // 
            this.lblSaturacao.AutoSize = true;
            this.lblSaturacao.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblSaturacao.Location = new System.Drawing.Point(12, 122);
            this.lblSaturacao.Name = "lblSaturacao";
            this.lblSaturacao.Size = new System.Drawing.Size(61, 13);
            this.lblSaturacao.TabIndex = 4;
            this.lblSaturacao.Text = "Saturação:";
            // 
            // _lblValSaturacao
            // 
            this._lblValSaturacao.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValSaturacao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValSaturacao.Location = new System.Drawing.Point(236, 122);
            this._lblValSaturacao.Name = "_lblValSaturacao";
            this._lblValSaturacao.Size = new System.Drawing.Size(42, 15);
            this._lblValSaturacao.TabIndex = 5;
            this._lblValSaturacao.Text = "0";
            this._lblValSaturacao.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkSaturacao
            // 
            this._trkSaturacao.AutoSize = false;
            this._trkSaturacao.Location = new System.Drawing.Point(10, 138);
            this._trkSaturacao.Maximum = 100;
            this._trkSaturacao.Minimum = -100;
            this._trkSaturacao.Name = "_trkSaturacao";
            this._trkSaturacao.Size = new System.Drawing.Size(270, 30);
            this._trkSaturacao.TabIndex = 2;
            this._trkSaturacao.TickFrequency = 20;
            this._trkSaturacao.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblDehaze
            // 
            this.lblDehaze.AutoSize = true;
            this.lblDehaze.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblDehaze.Location = new System.Drawing.Point(12, 170);
            this.lblDehaze.Name = "lblDehaze";
            this.lblDehaze.Size = new System.Drawing.Size(119, 13);
            this.lblDehaze.TabIndex = 6;
            this.lblDehaze.Text = "Dehaze (Desembaçar):";
            // 
            // _lblValDehaze
            // 
            this._lblValDehaze.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValDehaze.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValDehaze.Location = new System.Drawing.Point(236, 170);
            this._lblValDehaze.Name = "_lblValDehaze";
            this._lblValDehaze.Size = new System.Drawing.Size(42, 15);
            this._lblValDehaze.TabIndex = 7;
            this._lblValDehaze.Text = "0%";
            this._lblValDehaze.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkDehaze
            // 
            this._trkDehaze.AutoSize = false;
            this._trkDehaze.Location = new System.Drawing.Point(10, 186);
            this._trkDehaze.Maximum = 100;
            this._trkDehaze.Name = "_trkDehaze";
            this._trkDehaze.Size = new System.Drawing.Size(270, 30);
            this._trkDehaze.TabIndex = 3;
            this._trkDehaze.TickFrequency = 10;
            this._trkDehaze.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblNitidez
            // 
            this.lblNitidez.AutoSize = true;
            this.lblNitidez.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblNitidez.Location = new System.Drawing.Point(12, 218);
            this.lblNitidez.Name = "lblNitidez";
            this.lblNitidez.Size = new System.Drawing.Size(108, 13);
            this.lblNitidez.TabIndex = 8;
            this.lblNitidez.Text = "Sharpness (Nitidez):";
            // 
            // _lblValNitidez
            // 
            this._lblValNitidez.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValNitidez.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValNitidez.Location = new System.Drawing.Point(236, 218);
            this._lblValNitidez.Name = "_lblValNitidez";
            this._lblValNitidez.Size = new System.Drawing.Size(42, 15);
            this._lblValNitidez.TabIndex = 9;
            this._lblValNitidez.Text = "0%";
            this._lblValNitidez.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkNitidez
            // 
            this._trkNitidez.AutoSize = false;
            this._trkNitidez.Location = new System.Drawing.Point(10, 234);
            this._trkNitidez.Maximum = 100;
            this._trkNitidez.Name = "_trkNitidez";
            this._trkNitidez.Size = new System.Drawing.Size(270, 30);
            this._trkNitidez.TabIndex = 4;
            this._trkNitidez.TickFrequency = 10;
            this._trkNitidez.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblGama
            // 
            this.lblGama.AutoSize = true;
            this.lblGama.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblGama.Location = new System.Drawing.Point(12, 266);
            this.lblGama.Name = "lblGama";
            this.lblGama.Size = new System.Drawing.Size(100, 13);
            this.lblGama.TabIndex = 10;
            this.lblGama.Text = "Gama / Exposição:";
            // 
            // _lblValGama
            // 
            this._lblValGama.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblValGama.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this._lblValGama.Location = new System.Drawing.Point(236, 266);
            this._lblValGama.Name = "_lblValGama";
            this._lblValGama.Size = new System.Drawing.Size(42, 15);
            this._lblValGama.TabIndex = 11;
            this._lblValGama.Text = "1.00";
            this._lblValGama.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _trkGama
            // 
            this._trkGama.AutoSize = false;
            this._trkGama.Location = new System.Drawing.Point(10, 282);
            this._trkGama.Maximum = 220;
            this._trkGama.Minimum = 50;
            this._trkGama.Name = "_trkGama";
            this._trkGama.Size = new System.Drawing.Size(270, 30);
            this._trkGama.TabIndex = 5;
            this._trkGama.TickFrequency = 17;
            this._trkGama.Value = 100;
            this._trkGama.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblCol
            // 
            this.lblCol.AutoSize = true;
            this.lblCol.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.lblCol.Location = new System.Drawing.Point(12, 314);
            this.lblCol.Name = "lblCol";
            this.lblCol.Size = new System.Drawing.Size(157, 13);
            this.lblCol.TabIndex = 12;
            this.lblCol.Text = "Colorização / Filtro Espectral:";
            // 
            // _cmbColorizacao
            // 
            this._cmbColorizacao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbColorizacao.Font = new System.Drawing.Font("Segoe UI", 8F);
            this._cmbColorizacao.Items.AddRange(new object[] {
            "Original (Sem filtro)",
            "Escala de Cinza Forense (500 PPI)",
            "Realce de Cristas Papilares (Azul Cobalto)",
            "Sépia Documental",
            "Canal Verde (Remoção de Fundo)",
            "Canal Vermelho (Contraste de Tinta)"});
            this._cmbColorizacao.Location = new System.Drawing.Point(12, 332);
            this._cmbColorizacao.Name = "_cmbColorizacao";
            this._cmbColorizacao.Size = new System.Drawing.Size(266, 21);
            this._cmbColorizacao.TabIndex = 6;
            this._cmbColorizacao.SelectedIndexChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // _chkEqualizarHist
            // 
            this._chkEqualizarHist.AutoSize = true;
            this._chkEqualizarHist.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this._chkEqualizarHist.Location = new System.Drawing.Point(12, 364);
            this._chkEqualizarHist.Name = "_chkEqualizarHist";
            this._chkEqualizarHist.Size = new System.Drawing.Size(269, 17);
            this._chkEqualizarHist.TabIndex = 7;
            this._chkEqualizarHist.Text = "Aprimoramento Automático (Realce Adaptativo)";
            this._chkEqualizarHist.CheckedChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // _chkBinarizar
            // 
            this._chkBinarizar.AutoSize = true;
            this._chkBinarizar.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this._chkBinarizar.Location = new System.Drawing.Point(12, 388);
            this._chkBinarizar.Name = "_chkBinarizar";
            this._chkBinarizar.Size = new System.Drawing.Size(222, 17);
            this._chkBinarizar.TabIndex = 8;
            this._chkBinarizar.Text = "Binarização Limpa (Preto/Branco Otsu)";
            this._chkBinarizar.CheckedChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // _chkInverter
            // 
            this._chkInverter.AutoSize = true;
            this._chkInverter.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this._chkInverter.Location = new System.Drawing.Point(12, 412);
            this._chkInverter.Name = "_chkInverter";
            this._chkInverter.Size = new System.Drawing.Size(226, 17);
            this._chkInverter.TabIndex = 9;
            this._chkInverter.Text = "Inverter Polaridade (Negativo / Latente)";
            this._chkInverter.CheckedChanged += new System.EventHandler(this.Filtro_Changed);
            // 
            // btnPresetForense
            // 
            this.btnPresetForense.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this.btnPresetForense.Location = new System.Drawing.Point(12, 442);
            this.btnPresetForense.Name = "btnPresetForense";
            this.btnPresetForense.Size = new System.Drawing.Size(266, 30);
            this.btnPresetForense.TabIndex = 10;
            this.btnPresetForense.Text = "✦  Preset Pericial (Cristas Nítidas)";
            this.btnPresetForense.Click += new System.EventHandler(this.BtnPresetForense_Click);
            // 
            // pnlCentroPrev
            // 
            this.pnlCentroPrev.Controls.Add(this.grpPrev);
            this.pnlCentroPrev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCentroPrev.Location = new System.Drawing.Point(370, 46);
            this.pnlCentroPrev.Name = "pnlCentroPrev";
            this.pnlCentroPrev.Padding = new System.Windows.Forms.Padding(4, 10, 4, 10);
            this.pnlCentroPrev.Size = new System.Drawing.Size(380, 552);
            this.pnlCentroPrev.TabIndex = 0;
            // 
            // grpPrev
            // 
            this.grpPrev.BackColor = System.Drawing.Color.White;
            this.grpPrev.Controls.Add(this._picPreviewAtivo);
            this.grpPrev.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPrev.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Bold);
            this.grpPrev.Location = new System.Drawing.Point(4, 10);
            this.grpPrev.Name = "grpPrev";
            this.grpPrev.Size = new System.Drawing.Size(372, 532);
            this.grpPrev.TabIndex = 0;
            this.grpPrev.TabStop = false;
            this.grpPrev.Text = "Pré-visualização em Tempo Real (Alta Definição)";
            // 
            // _picPreviewAtivo
            // 
            this._picPreviewAtivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._picPreviewAtivo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._picPreviewAtivo.Location = new System.Drawing.Point(3, 18);
            this._picPreviewAtivo.Name = "_picPreviewAtivo";
            this._picPreviewAtivo.Size = new System.Drawing.Size(366, 511);
            this._picPreviewAtivo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picPreviewAtivo.TabIndex = 0;
            this._picPreviewAtivo.TabStop = false;
            this._picPreviewAtivo.Paint += new System.Windows.Forms.PaintEventHandler(this.PicPreviewAtivo_Paint);
            this._picPreviewAtivo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.PicPreviewAtivo_MouseDown);
            this._picPreviewAtivo.MouseMove += new System.Windows.Forms.MouseEventHandler(this.PicPreviewAtivo_MouseMove);
            this._picPreviewAtivo.MouseUp += new System.Windows.Forms.MouseEventHandler(this.PicPreviewAtivo_MouseUp);
            // 
            // FormImportarBoletimEstudio
            // 
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1060, 650);
            this.Controls.Add(this.pnlCentroPrev);
            this.Controls.Add(this.pnlFerramentas);
            this.Controls.Add(this.pnlSlots);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormImportarBoletimEstudio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SERNIC / SIBINAC — Importar e Aprimorar Imagem do Boletim";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FormImportarBoletimEstudio_KeyDown);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFooter.ResumeLayout(false);
            this.pnlSlots.ResumeLayout(false);
            this.grpSlot1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picBoletim)).EndInit();
            this.grpSlot2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picFoto)).EndInit();
            this.pnlFerramentas.ResumeLayout(false);
            this.grpAjustes.ResumeLayout(false);
            this.grpAjustes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._trkBrilho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkContraste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkSaturacao)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkDehaze)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkNitidez)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._trkGama)).EndInit();
            this.pnlCentroPrev.ResumeLayout(false);
            this.grpPrev.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewAtivo)).EndInit();
            this.ResumeLayout(false);

	}
}
