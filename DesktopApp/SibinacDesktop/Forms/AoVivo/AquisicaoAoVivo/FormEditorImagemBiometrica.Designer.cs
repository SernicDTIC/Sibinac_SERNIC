namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormEditorImagemBiometrica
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEditorImagemBiometrica));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblQualidade = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.pnlDireita = new System.Windows.Forms.Panel();
            this.lblBrilho = new System.Windows.Forms.Label();
            this.tbBrilho = new System.Windows.Forms.TrackBar();
            this.lblContraste = new System.Windows.Forms.Label();
            this.tbContraste = new System.Windows.Forms.TrackBar();
            this.lblSaturacao = new System.Windows.Forms.Label();
            this.tbSaturacao = new System.Windows.Forms.TrackBar();
            this.btnNitidez = new System.Windows.Forms.Button();
            this.btnMelhorarDigital = new System.Windows.Forms.Button();
            this.btnRemoverFundo = new System.Windows.Forms.Button();
            this.btnCropar = new System.Windows.Forms.Button();
            this.btnRodar = new System.Windows.Forms.Button();
            this.btnRepor = new System.Windows.Forms.Button();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblDica = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAplicar = new System.Windows.Forms.Button();
            this.picImagem = new System.Windows.Forms.PictureBox();
            this.pnlTopo.SuspendLayout();
            this.pnlDireita.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrilho)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContraste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturacao)).BeginInit();
            this.pnlRodape.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblQualidade);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(823, 43);
            this.pnlTopo.TabIndex = 3;
            // 
            // lblQualidade
            // 
            this.lblQualidade.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblQualidade.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblQualidade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQualidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblQualidade.Location = new System.Drawing.Point(682, 10);
            this.lblQualidade.Name = "lblQualidade";
            this.lblQualidade.Size = new System.Drawing.Size(127, 23);
            this.lblQualidade.TabIndex = 0;
            this.lblQualidade.Text = "Qualidade: --%";
            this.lblQualidade.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(12, 11);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(292, 20);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Editor e Melhoria de Imagem Biométrica";
            // 
            // pnlFilete
            // 
            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Location = new System.Drawing.Point(0, 40);
            this.pnlFilete.Name = "pnlFilete";
            this.pnlFilete.Size = new System.Drawing.Size(823, 3);
            this.pnlFilete.TabIndex = 2;
            // 
            // pnlDireita
            // 
            this.pnlDireita.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlDireita.Controls.Add(this.lblBrilho);
            this.pnlDireita.Controls.Add(this.tbBrilho);
            this.pnlDireita.Controls.Add(this.lblContraste);
            this.pnlDireita.Controls.Add(this.tbContraste);
            this.pnlDireita.Controls.Add(this.lblSaturacao);
            this.pnlDireita.Controls.Add(this.tbSaturacao);
            this.pnlDireita.Controls.Add(this.btnNitidez);
            this.pnlDireita.Controls.Add(this.btnMelhorarDigital);
            this.pnlDireita.Controls.Add(this.btnRemoverFundo);
            this.pnlDireita.Controls.Add(this.btnCropar);
            this.pnlDireita.Controls.Add(this.btnRodar);
            this.pnlDireita.Controls.Add(this.btnRepor);
            this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlDireita.Location = new System.Drawing.Point(609, 43);
            this.pnlDireita.Name = "pnlDireita";
            this.pnlDireita.Size = new System.Drawing.Size(214, 433);
            this.pnlDireita.TabIndex = 1;
            // 
            // lblBrilho
            // 
            this.lblBrilho.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblBrilho.Location = new System.Drawing.Point(12, 12);
            this.lblBrilho.Name = "lblBrilho";
            this.lblBrilho.Size = new System.Drawing.Size(189, 16);
            this.lblBrilho.TabIndex = 0;
            this.lblBrilho.Text = "Brilho: 0";
            // 
            // tbBrilho
            // 
            this.tbBrilho.Location = new System.Drawing.Point(10, 29);
            this.tbBrilho.Maximum = 80;
            this.tbBrilho.Minimum = -80;
            this.tbBrilho.Name = "tbBrilho";
            this.tbBrilho.Size = new System.Drawing.Size(192, 45);
            this.tbBrilho.TabIndex = 1;
            this.tbBrilho.TickStyle = System.Windows.Forms.TickStyle.None;
            this.tbBrilho.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblContraste
            // 
            this.lblContraste.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblContraste.Location = new System.Drawing.Point(12, 62);
            this.lblContraste.Name = "lblContraste";
            this.lblContraste.Size = new System.Drawing.Size(189, 16);
            this.lblContraste.TabIndex = 2;
            this.lblContraste.Text = "Contraste: 0";
            // 
            // tbContraste
            // 
            this.tbContraste.Location = new System.Drawing.Point(10, 80);
            this.tbContraste.Maximum = 100;
            this.tbContraste.Minimum = -50;
            this.tbContraste.Name = "tbContraste";
            this.tbContraste.Size = new System.Drawing.Size(192, 45);
            this.tbContraste.TabIndex = 3;
            this.tbContraste.TickStyle = System.Windows.Forms.TickStyle.None;
            this.tbContraste.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // lblSaturacao
            // 
            this.lblSaturacao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSaturacao.Location = new System.Drawing.Point(12, 113);
            this.lblSaturacao.Name = "lblSaturacao";
            this.lblSaturacao.Size = new System.Drawing.Size(189, 16);
            this.lblSaturacao.TabIndex = 4;
            this.lblSaturacao.Text = "Saturação: 0";
            // 
            // tbSaturacao
            // 
            this.tbSaturacao.Location = new System.Drawing.Point(10, 130);
            this.tbSaturacao.Maximum = 100;
            this.tbSaturacao.Minimum = -100;
            this.tbSaturacao.Name = "tbSaturacao";
            this.tbSaturacao.Size = new System.Drawing.Size(192, 45);
            this.tbSaturacao.TabIndex = 5;
            this.tbSaturacao.TickStyle = System.Windows.Forms.TickStyle.None;
            this.tbSaturacao.Scroll += new System.EventHandler(this.Slider_Scroll);
            // 
            // btnNitidez
            // 
            this.btnNitidez.BackColor = System.Drawing.Color.White;
            this.btnNitidez.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNitidez.Location = new System.Drawing.Point(14, 199);
            this.btnNitidez.Name = "btnNitidez";
            this.btnNitidez.Size = new System.Drawing.Size(187, 28);
            this.btnNitidez.TabIndex = 6;
            this.btnNitidez.Text = "Aplicar Nitidez (Sharpen)";
            this.btnNitidez.UseVisualStyleBackColor = false;
            this.btnNitidez.Click += new System.EventHandler(this.btnNitidez_Click);
            // 
            // btnMelhorarDigital
            // 
            this.btnMelhorarDigital.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnMelhorarDigital.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMelhorarDigital.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnMelhorarDigital.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnMelhorarDigital.Location = new System.Drawing.Point(14, 234);
            this.btnMelhorarDigital.Name = "btnMelhorarDigital";
            this.btnMelhorarDigital.Size = new System.Drawing.Size(187, 28);
            this.btnMelhorarDigital.TabIndex = 7;
            this.btnMelhorarDigital.Text = "Melhorar Impressão Digital";
            this.btnMelhorarDigital.UseVisualStyleBackColor = false;
            this.btnMelhorarDigital.Click += new System.EventHandler(this.btnMelhorarDigital_Click);
            // 
            // btnRemoverFundo
            // 
            this.btnRemoverFundo.BackColor = System.Drawing.Color.White;
            this.btnRemoverFundo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemoverFundo.Location = new System.Drawing.Point(14, 269);
            this.btnRemoverFundo.Name = "btnRemoverFundo";
            this.btnRemoverFundo.Size = new System.Drawing.Size(187, 28);
            this.btnRemoverFundo.TabIndex = 8;
            this.btnRemoverFundo.Text = "Remover / Limpar Fundo";
            this.btnRemoverFundo.UseVisualStyleBackColor = false;
            this.btnRemoverFundo.Click += new System.EventHandler(this.btnRemoverFundo_Click);
            // 
            // btnCropar
            // 
            this.btnCropar.BackColor = System.Drawing.Color.White;
            this.btnCropar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCropar.Location = new System.Drawing.Point(14, 303);
            this.btnCropar.Name = "btnCropar";
            this.btnCropar.Size = new System.Drawing.Size(187, 28);
            this.btnCropar.TabIndex = 9;
            this.btnCropar.Text = "Recortar Centro (Crop)";
            this.btnCropar.UseVisualStyleBackColor = false;
            this.btnCropar.Click += new System.EventHandler(this.btnCropar_Click);
            // 
            // btnRodar
            // 
            this.btnRodar.BackColor = System.Drawing.Color.White;
            this.btnRodar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRodar.Location = new System.Drawing.Point(14, 338);
            this.btnRodar.Name = "btnRodar";
            this.btnRodar.Size = new System.Drawing.Size(187, 28);
            this.btnRodar.TabIndex = 10;
            this.btnRodar.Text = "Rodar 90° Direita";
            this.btnRodar.UseVisualStyleBackColor = false;
            this.btnRodar.Click += new System.EventHandler(this.btnRodar_Click);
            // 
            // btnRepor
            // 
            this.btnRepor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.btnRepor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRepor.Location = new System.Drawing.Point(14, 376);
            this.btnRepor.Name = "btnRepor";
            this.btnRepor.Size = new System.Drawing.Size(187, 26);
            this.btnRepor.TabIndex = 11;
            this.btnRepor.Text = "Repor Original";
            this.btnRepor.UseVisualStyleBackColor = false;
            this.btnRepor.Click += new System.EventHandler(this.btnRepor_Click);
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.pnlRodape.Controls.Add(this.lblDica);
            this.pnlRodape.Controls.Add(this.btnCancelar);
            this.pnlRodape.Controls.Add(this.btnAplicar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 476);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(823, 42);
            this.pnlRodape.TabIndex = 2;
            // 
            // lblDica
            // 
            this.lblDica.AutoSize = true;
            this.lblDica.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDica.Location = new System.Drawing.Point(12, 14);
            this.lblDica.Name = "lblDica";
            this.lblDica.Size = new System.Drawing.Size(380, 15);
            this.lblDica.TabIndex = 0;
            this.lblDica.Text = "Arraste sobre a imagem para selecionar uma área e clique em Recortar.";
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Location = new System.Drawing.Point(645, 9);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(79, 24);
            this.btnCancelar.TabIndex = 1;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnAplicar
            // 
            this.btnAplicar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAplicar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnAplicar.FlatAppearance.BorderSize = 0;
            this.btnAplicar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicar.ForeColor = System.Drawing.Color.White;
            this.btnAplicar.Location = new System.Drawing.Point(730, 9);
            this.btnAplicar.Name = "btnAplicar";
            this.btnAplicar.Size = new System.Drawing.Size(81, 24);
            this.btnAplicar.TabIndex = 2;
            this.btnAplicar.Text = "Aplicar";
            this.btnAplicar.UseVisualStyleBackColor = false;
            this.btnAplicar.Click += new System.EventHandler(this.btnAplicar_Click);
            // 
            // picImagem
            // 
            this.picImagem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(22)))), ((int)(((byte)(18)))));
            this.picImagem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picImagem.Location = new System.Drawing.Point(0, 43);
            this.picImagem.Name = "picImagem";
            this.picImagem.Size = new System.Drawing.Size(609, 433);
            this.picImagem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picImagem.TabIndex = 0;
            this.picImagem.TabStop = false;
            this.picImagem.Paint += new System.Windows.Forms.PaintEventHandler(this.picImagem_Paint);
            this.picImagem.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseDown);
            this.picImagem.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseMove);
            this.picImagem.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picImagem_MouseUp);
            // 
            // FormEditorImagemBiometrica
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(823, 518);
            this.Controls.Add(this.picImagem);
            this.Controls.Add(this.pnlDireita);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormEditorImagemBiometrica";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Editor de Imagem Biométrica";
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlDireita.ResumeLayout(false);
            this.pnlDireita.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbBrilho)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbContraste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbSaturacao)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picImagem)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblQualidade;
        private System.Windows.Forms.Panel pnlDireita;
        private System.Windows.Forms.Label lblBrilho;
        private System.Windows.Forms.TrackBar tbBrilho;
        private System.Windows.Forms.Label lblContraste;
        private System.Windows.Forms.TrackBar tbContraste;
        private System.Windows.Forms.Label lblSaturacao;
        private System.Windows.Forms.TrackBar tbSaturacao;
        private System.Windows.Forms.Button btnNitidez;
        private System.Windows.Forms.Button btnMelhorarDigital;
        private System.Windows.Forms.Button btnRemoverFundo;
        private System.Windows.Forms.Button btnCropar;
        private System.Windows.Forms.Button btnRodar;
        private System.Windows.Forms.Button btnRepor;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblDica;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Button btnAplicar;
        private System.Windows.Forms.PictureBox picImagem;
    }
}
