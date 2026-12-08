namespace SibinacDesktop.Forms.Main
{
    partial class SplashScreenModulo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashScreenModulo));
            this.pnlBackground = new System.Windows.Forms.Panel();
            this.pnlBarraInferior = new System.Windows.Forms.Panel();
            this.pnlProgressoAzul = new System.Windows.Forms.Panel();
            this.lblPercentual = new System.Windows.Forms.Label();
            this.lblComponenteDetalhe = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblModuloInfo = new System.Windows.Forms.Label();
            this.lblMarcaSernic = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.pnlBackground.SuspendLayout();
            this.pnlBarraInferior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlBackground
            // 
            this.pnlBackground.BackColor = System.Drawing.Color.White;
            this.pnlBackground.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBackground.Controls.Add(this.pnlBarraInferior);
            this.pnlBackground.Controls.Add(this.lblComponenteDetalhe);
            this.pnlBackground.Controls.Add(this.lblStatus);
            this.pnlBackground.Controls.Add(this.lblModuloInfo);
            this.pnlBackground.Controls.Add(this.lblMarcaSernic);
            this.pnlBackground.Controls.Add(this.picLogo);
            this.pnlBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBackground.Location = new System.Drawing.Point(0, 0);
            this.pnlBackground.Name = "pnlBackground";
            this.pnlBackground.Size = new System.Drawing.Size(620, 340);
            this.pnlBackground.TabIndex = 0;
            // 
            // pnlBarraInferior
            // 
            this.pnlBarraInferior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.pnlBarraInferior.Controls.Add(this.pnlProgressoAzul);
            this.pnlBarraInferior.Controls.Add(this.lblPercentual);
            this.pnlBarraInferior.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBarraInferior.Location = new System.Drawing.Point(0, 286);
            this.pnlBarraInferior.Name = "pnlBarraInferior";
            this.pnlBarraInferior.Size = new System.Drawing.Size(618, 52);
            this.pnlBarraInferior.TabIndex = 5;
            // 
            // pnlProgressoAzul
            // 
            this.pnlProgressoAzul.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.pnlProgressoAzul.Location = new System.Drawing.Point(0, 24);
            this.pnlProgressoAzul.Name = "pnlProgressoAzul";
            this.pnlProgressoAzul.Size = new System.Drawing.Size(0, 28);
            this.pnlProgressoAzul.TabIndex = 1;
            // 
            // lblPercentual
            // 
            this.lblPercentual.BackColor = System.Drawing.Color.Transparent;
            this.lblPercentual.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPercentual.ForeColor = System.Drawing.Color.White;
            this.lblPercentual.Location = new System.Drawing.Point(0, 4);
            this.lblPercentual.Name = "lblPercentual";
            this.lblPercentual.Size = new System.Drawing.Size(618, 16);
            this.lblPercentual.TabIndex = 0;
            this.lblPercentual.Text = "0% completo";
            this.lblPercentual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblComponenteDetalhe
            // 
            this.lblComponenteDetalhe.Font = new System.Drawing.Font("Consolas", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblComponenteDetalhe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblComponenteDetalhe.Location = new System.Drawing.Point(115, 266);
            this.lblComponenteDetalhe.Name = "lblComponenteDetalhe";
            this.lblComponenteDetalhe.Size = new System.Drawing.Size(485, 15);
            this.lblComponenteDetalhe.TabIndex = 4;
            this.lblComponenteDetalhe.Text = "A inicializar bibliotecas e componentes...";
            this.lblComponenteDetalhe.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblStatus.Location = new System.Drawing.Point(16, 266);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(77, 15);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Executando...";
            // 
            // lblModuloInfo
            // 
            this.lblModuloInfo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblModuloInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblModuloInfo.Location = new System.Drawing.Point(236, 160);
            this.lblModuloInfo.Name = "lblModuloInfo";
            this.lblModuloInfo.Size = new System.Drawing.Size(370, 48);
            this.lblModuloInfo.TabIndex = 2;
            this.lblModuloInfo.Text = "SIBINAC — Carregamento de Módulo\r\nOperador: Aguardando sessão...";
            // 
            // lblMarcaSernic
            // 
            this.lblMarcaSernic.Font = new System.Drawing.Font("Segoe UI", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMarcaSernic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.lblMarcaSernic.Location = new System.Drawing.Point(220, 71);
            this.lblMarcaSernic.Name = "lblMarcaSernic";
            this.lblMarcaSernic.Size = new System.Drawing.Size(375, 72);
            this.lblMarcaSernic.TabIndex = 1;
            this.lblMarcaSernic.Text = "SERNIC";
            this.lblMarcaSernic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.picLogo.Image = ((System.Drawing.Image)(resources.GetObject("picLogo.Image")));
            this.picLogo.Location = new System.Drawing.Point(84, 76);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(128, 128);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            this.picLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.PicLogo_Paint);
            // 
            // SplashScreenModulo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(620, 340);
            this.Controls.Add(this.pnlBackground);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SplashScreenModulo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SERNIC — Carregamento de Módulo";
            this.Load += new System.EventHandler(this.SplashScreenModulo_Load);
            this.pnlBackground.ResumeLayout(false);
            this.pnlBackground.PerformLayout();
            this.pnlBarraInferior.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlBackground;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMarcaSernic;
        private System.Windows.Forms.Label lblModuloInfo;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblComponenteDetalhe;
        private System.Windows.Forms.Panel pnlBarraInferior;
        private System.Windows.Forms.Label lblPercentual;
        private System.Windows.Forms.Panel pnlProgressoAzul;
    }
}