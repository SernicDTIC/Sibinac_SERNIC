using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class EditorImpressaoForm
    {
        private System.ComponentModel.IContainer components = null;
        private Panel pnlCabecalho;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private PictureBox picImagem;
        private Panel pnlFerramentas;
        private Label lblEstadoImagem;
        private Label lblFerramenta;
        private ComboBox cmbFerramenta;
        private Label lblOrientacao;
        private ComboBox cmbInversao;
        private Button btnRodarEsquerda;
        private Button btnRodarDireita;
        private Button btnEspelhar;
        private Button btnLimparRegiao;
        private Label lblBrilho;
        private TrackBar trkBrilho;
        private Label lblContraste;
        private TrackBar trkContraste;
        private NumericUpDown numLimiteMinucias;
        private Label lblLimiteMinucias;
        private Button btnConferir;
        private Button btnRestaurar;
        private Label lblRegiao;
        private Label lblResumo;
        private Label lblHistorico;
        private ListBox lstHistorico;
        private Panel pnlRodape;
        private Button btnCancelar;
        private Button btnExportar;
        private Button btnGuardar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditorImpressaoForm));
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.picImagem = new System.Windows.Forms.PictureBox();
            this.pnlFerramentas = new System.Windows.Forms.Panel();
            this.lstHistorico = new System.Windows.Forms.ListBox();
            this.lblHistorico = new System.Windows.Forms.Label();
            this.lblResumo = new System.Windows.Forms.Label();
            this.lblRegiao = new System.Windows.Forms.Label();
            this.btnRestaurar = new System.Windows.Forms.Button();
            this.btnConferir = new System.Windows.Forms.Button();
            this.lblLimiteMinucias = new System.Windows.Forms.Label();
            this.numLimiteMinucias = new System.Windows.Forms.NumericUpDown();
            this.trkContraste = new System.Windows.Forms.TrackBar();
            this.lblContraste = new System.Windows.Forms.Label();
            this.trkBrilho = new System.Windows.Forms.TrackBar();
            this.lblBrilho = new System.Windows.Forms.Label();
            this.btnLimparRegiao = new System.Windows.Forms.Button();
            this.btnEspelhar = new System.Windows.Forms.Button();
            this.btnRodarDireita = new System.Windows.Forms.Button();
            this.btnRodarEsquerda = new System.Windows.Forms.Button();
            this.cmbInversao = new System.Windows.Forms.ComboBox();
            this.lblOrientacao = new System.Windows.Forms.Label();
            this.cmbFerramenta = new System.Windows.Forms.ComboBox();
            this.lblFerramenta = new System.Windows.Forms.Label();
            this.lblEstadoImagem = new System.Windows.Forms.Label();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.pnlCabecalho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).BeginInit();
            this.pnlFerramentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimiteMinucias)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkContraste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkBrilho)).BeginInit();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.Controls.Add(this.lblSubtitulo);
            this.pnlCabecalho.Controls.Add(this.lblTitulo);
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Location = new System.Drawing.Point(0, 0);
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Padding = new System.Windows.Forms.Padding(18, 10, 18, 8);
            this.pnlCabecalho.Size = new System.Drawing.Size(1180, 66);
            this.pnlCabecalho.TabIndex = 3;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.Location = new System.Drawing.Point(20, 39);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(246, 15);
            this.lblSubtitulo.TabIndex = 0;
            this.lblSubtitulo.Text = "Ajustes visuais e anotações do registo pericial";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(18, 7);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(267, 28);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Editor de impressão digital";
            // 
            // picImagem
            // 
            this.picImagem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.picImagem.Location = new System.Drawing.Point(18, 86);
            this.picImagem.Name = "picImagem";
            this.picImagem.Size = new System.Drawing.Size(800, 570);
            this.picImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagem.TabIndex = 0;
            this.picImagem.TabStop = false;
            this.picImagem.Paint += new System.Windows.Forms.PaintEventHandler(this.picImagem_Paint);
            this.picImagem.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseDown);
            this.picImagem.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseMove);
            this.picImagem.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseUp);
            // 
            // pnlFerramentas
            // 
            this.pnlFerramentas.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFerramentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFerramentas.Controls.Add(this.lstHistorico);
            this.pnlFerramentas.Controls.Add(this.lblHistorico);
            this.pnlFerramentas.Controls.Add(this.lblResumo);
            this.pnlFerramentas.Controls.Add(this.lblRegiao);
            this.pnlFerramentas.Controls.Add(this.btnRestaurar);
            this.pnlFerramentas.Controls.Add(this.btnConferir);
            this.pnlFerramentas.Controls.Add(this.lblLimiteMinucias);
            this.pnlFerramentas.Controls.Add(this.numLimiteMinucias);
            this.pnlFerramentas.Controls.Add(this.trkContraste);
            this.pnlFerramentas.Controls.Add(this.lblContraste);
            this.pnlFerramentas.Controls.Add(this.trkBrilho);
            this.pnlFerramentas.Controls.Add(this.lblBrilho);
            this.pnlFerramentas.Controls.Add(this.btnLimparRegiao);
            this.pnlFerramentas.Controls.Add(this.btnEspelhar);
            this.pnlFerramentas.Controls.Add(this.btnRodarDireita);
            this.pnlFerramentas.Controls.Add(this.btnRodarEsquerda);
            this.pnlFerramentas.Controls.Add(this.cmbInversao);
            this.pnlFerramentas.Controls.Add(this.lblOrientacao);
            this.pnlFerramentas.Controls.Add(this.cmbFerramenta);
            this.pnlFerramentas.Controls.Add(this.lblFerramenta);
            this.pnlFerramentas.Controls.Add(this.lblEstadoImagem);
            this.pnlFerramentas.Location = new System.Drawing.Point(836, 82);
            this.pnlFerramentas.Name = "pnlFerramentas";
            this.pnlFerramentas.Size = new System.Drawing.Size(322, 574);
            this.pnlFerramentas.TabIndex = 1;
            // 
            // lstHistorico
            // 
            this.lstHistorico.Location = new System.Drawing.Point(14, 516);
            this.lstHistorico.Name = "lstHistorico";
            this.lstHistorico.Size = new System.Drawing.Size(290, 43);
            this.lstHistorico.TabIndex = 0;
            // 
            // lblHistorico
            // 
            this.lblHistorico.AutoSize = true;
            this.lblHistorico.Location = new System.Drawing.Point(14, 496);
            this.lblHistorico.Name = "lblHistorico";
            this.lblHistorico.Size = new System.Drawing.Size(112, 13);
            this.lblHistorico.TabIndex = 1;
            this.lblHistorico.Text = "Histórico desta edição";
            // 
            // lblResumo
            // 
            this.lblResumo.Location = new System.Drawing.Point(14, 458);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Size = new System.Drawing.Size(290, 36);
            this.lblResumo.TabIndex = 2;
            // 
            // lblRegiao
            // 
            this.lblRegiao.Location = new System.Drawing.Point(14, 437);
            this.lblRegiao.Name = "lblRegiao";
            this.lblRegiao.Size = new System.Drawing.Size(290, 20);
            this.lblRegiao.TabIndex = 3;
            // 
            // btnRestaurar
            // 
            this.btnRestaurar.Location = new System.Drawing.Point(164, 400);
            this.btnRestaurar.Name = "btnRestaurar";
            this.btnRestaurar.Size = new System.Drawing.Size(140, 30);
            this.btnRestaurar.TabIndex = 4;
            this.btnRestaurar.Text = "Repor alterações";
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);
            // 
            // btnConferir
            // 
            this.btnConferir.Location = new System.Drawing.Point(14, 400);
            this.btnConferir.Name = "btnConferir";
            this.btnConferir.Size = new System.Drawing.Size(140, 30);
            this.btnConferir.TabIndex = 5;
            this.btnConferir.Text = "Conferir marcações";
            this.btnConferir.Click += new System.EventHandler(this.btnConferir_Click);
            // 
            // lblLimiteMinucias
            // 
            this.lblLimiteMinucias.AutoSize = true;
            this.lblLimiteMinucias.Location = new System.Drawing.Point(14, 348);
            this.lblLimiteMinucias.Name = "lblLimiteMinucias";
            this.lblLimiteMinucias.Size = new System.Drawing.Size(179, 13);
            this.lblLimiteMinucias.TabIndex = 6;
            this.lblLimiteMinucias.Text = "Limite de referência (NFIQ registado)";
            // 
            // numLimiteMinucias
            // 
            this.numLimiteMinucias.Location = new System.Drawing.Point(14, 368);
            this.numLimiteMinucias.Maximum = new decimal(new int[] {
            250,
            0,
            0,
            0});
            this.numLimiteMinucias.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numLimiteMinucias.Name = "numLimiteMinucias";
            this.numLimiteMinucias.Size = new System.Drawing.Size(290, 20);
            this.numLimiteMinucias.TabIndex = 7;
            this.numLimiteMinucias.Value = new decimal(new int[] {
            35,
            0,
            0,
            0});
            // 
            // trkContraste
            // 
            this.trkContraste.Location = new System.Drawing.Point(10, 309);
            this.trkContraste.Maximum = 50;
            this.trkContraste.Minimum = -50;
            this.trkContraste.Name = "trkContraste";
            this.trkContraste.Size = new System.Drawing.Size(294, 45);
            this.trkContraste.TabIndex = 8;
            this.trkContraste.TickFrequency = 25;
            this.trkContraste.ValueChanged += new System.EventHandler(this.trkImagem_ValueChanged);
            // 
            // lblContraste
            // 
            this.lblContraste.AutoSize = true;
            this.lblContraste.Location = new System.Drawing.Point(14, 292);
            this.lblContraste.Name = "lblContraste";
            this.lblContraste.Size = new System.Drawing.Size(52, 13);
            this.lblContraste.TabIndex = 9;
            this.lblContraste.Text = "Contraste";
            // 
            // trkBrilho
            // 
            this.trkBrilho.Location = new System.Drawing.Point(10, 252);
            this.trkBrilho.Maximum = 100;
            this.trkBrilho.Minimum = -100;
            this.trkBrilho.Name = "trkBrilho";
            this.trkBrilho.Size = new System.Drawing.Size(294, 45);
            this.trkBrilho.TabIndex = 10;
            this.trkBrilho.TickFrequency = 25;
            this.trkBrilho.ValueChanged += new System.EventHandler(this.trkImagem_ValueChanged);
            // 
            // lblBrilho
            // 
            this.lblBrilho.AutoSize = true;
            this.lblBrilho.Location = new System.Drawing.Point(14, 235);
            this.lblBrilho.Name = "lblBrilho";
            this.lblBrilho.Size = new System.Drawing.Size(33, 13);
            this.lblBrilho.TabIndex = 11;
            this.lblBrilho.Text = "Brilho";
            // 
            // btnLimparRegiao
            // 
            this.btnLimparRegiao.Location = new System.Drawing.Point(14, 197);
            this.btnLimparRegiao.Name = "btnLimparRegiao";
            this.btnLimparRegiao.Size = new System.Drawing.Size(290, 28);
            this.btnLimparRegiao.TabIndex = 12;
            this.btnLimparRegiao.Text = "Limpar região de interesse";
            this.btnLimparRegiao.Click += new System.EventHandler(this.btnLimparRegiao_Click);
            // 
            // btnEspelhar
            // 
            this.btnEspelhar.Location = new System.Drawing.Point(214, 159);
            this.btnEspelhar.Name = "btnEspelhar";
            this.btnEspelhar.Size = new System.Drawing.Size(90, 30);
            this.btnEspelhar.TabIndex = 13;
            this.btnEspelhar.Text = "Espelhar";
            this.btnEspelhar.Click += new System.EventHandler(this.btnEspelhar_Click);
            // 
            // btnRodarDireita
            // 
            this.btnRodarDireita.Location = new System.Drawing.Point(114, 159);
            this.btnRodarDireita.Name = "btnRodarDireita";
            this.btnRodarDireita.Size = new System.Drawing.Size(90, 30);
            this.btnRodarDireita.TabIndex = 14;
            this.btnRodarDireita.Text = "Rodar +90°";
            this.btnRodarDireita.Click += new System.EventHandler(this.btnRodarDireita_Click);
            // 
            // btnRodarEsquerda
            // 
            this.btnRodarEsquerda.Location = new System.Drawing.Point(14, 159);
            this.btnRodarEsquerda.Name = "btnRodarEsquerda";
            this.btnRodarEsquerda.Size = new System.Drawing.Size(90, 30);
            this.btnRodarEsquerda.TabIndex = 15;
            this.btnRodarEsquerda.Text = "Rodar −90°";
            this.btnRodarEsquerda.Click += new System.EventHandler(this.btnRodarEsquerda_Click);
            // 
            // cmbInversao
            // 
            this.cmbInversao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInversao.Items.AddRange(new object[] {
            "Nenhum",
            "Horizontal",
            "Vertical",
            "Tons de cinzento"});
            this.cmbInversao.Location = new System.Drawing.Point(14, 125);
            this.cmbInversao.Name = "cmbInversao";
            this.cmbInversao.Size = new System.Drawing.Size(290, 21);
            this.cmbInversao.TabIndex = 16;
            this.cmbInversao.SelectedIndexChanged += new System.EventHandler(this.cmbInversao_SelectedIndexChanged);
            // 
            // lblOrientacao
            // 
            this.lblOrientacao.AutoSize = true;
            this.lblOrientacao.Location = new System.Drawing.Point(14, 105);
            this.lblOrientacao.Name = "lblOrientacao";
            this.lblOrientacao.Size = new System.Drawing.Size(128, 13);
            this.lblOrientacao.TabIndex = 17;
            this.lblOrientacao.Text = "Orientação / visualização";
            // 
            // cmbFerramenta
            // 
            this.cmbFerramenta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFerramenta.Items.AddRange(new object[] {
            "Visualizar",
            "Delimitar região",
            "Marcar minúcia"});
            this.cmbFerramenta.Location = new System.Drawing.Point(14, 72);
            this.cmbFerramenta.Name = "cmbFerramenta";
            this.cmbFerramenta.Size = new System.Drawing.Size(290, 21);
            this.cmbFerramenta.TabIndex = 18;
            // 
            // lblFerramenta
            // 
            this.lblFerramenta.AutoSize = true;
            this.lblFerramenta.Location = new System.Drawing.Point(14, 52);
            this.lblFerramenta.Name = "lblFerramenta";
            this.lblFerramenta.Size = new System.Drawing.Size(123, 13);
            this.lblFerramenta.TabIndex = 19;
            this.lblFerramenta.Text = "Ferramenta de anotação";
            // 
            // lblEstadoImagem
            // 
            this.lblEstadoImagem.Location = new System.Drawing.Point(14, 12);
            this.lblEstadoImagem.Name = "lblEstadoImagem";
            this.lblEstadoImagem.Size = new System.Drawing.Size(290, 34);
            this.lblEstadoImagem.TabIndex = 20;
            this.lblEstadoImagem.Text = "Imagem não carregada";
            // 
            // pnlRodape
            // 
            this.pnlRodape.Controls.Add(this.btnGuardar);
            this.pnlRodape.Controls.Add(this.btnExportar);
            this.pnlRodape.Controls.Add(this.btnCancelar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 664);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1180, 56);
            this.pnlRodape.TabIndex = 2;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardar.Location = new System.Drawing.Point(2038, 12);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(110, 32);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnExportar
            // 
            this.btnExportar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportar.Location = new System.Drawing.Point(1918, 12);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(110, 32);
            this.btnExportar.TabIndex = 1;
            this.btnExportar.Text = "Exportar PNG/JPEG";
            this.btnExportar.Click += new System.EventHandler(this.btnExportar_Click);
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.Location = new System.Drawing.Point(1798, 12);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(110, 32);
            this.btnCancelar.TabIndex = 2;
            this.btnCancelar.Text = "Cancelar";
            // 
            // EditorImpressaoForm
            // 
            this.AcceptButton = this.btnGuardar;
            this.CancelButton = this.btnCancelar;
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.picImagem);
            this.Controls.Add(this.pnlFerramentas);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlCabecalho);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(1000, 650);
            this.Name = "EditorImpressaoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Editor de impressão digital";
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlCabecalho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).EndInit();
            this.pnlFerramentas.ResumeLayout(false);
            this.pnlFerramentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimiteMinucias)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkContraste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trkBrilho)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.ResumeLayout(false);

        }
    }
}
