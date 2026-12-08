namespace SibinacDesktop.Forms.Modules
{
    partial class FormPaginaPrincipal
    {
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblSessao;
        private System.Windows.Forms.Panel pnlIndicadores;
        private System.Windows.Forms.FlowLayoutPanel flowIndicadores;
        private System.Windows.Forms.Panel pnlConteudo;
        private System.Windows.Forms.FlowLayoutPanel flowFuncionalidades;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblRodapeInfo;

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblSessao = new System.Windows.Forms.Label();
            this.pnlIndicadores = new System.Windows.Forms.Panel();
            this.flowIndicadores = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.flowFuncionalidades = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblRodapeInfo = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlIndicadores.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.pnlHeader.Controls.Add(this.lblIcone);
            this.pnlHeader.Controls.Add(this.lblTitulo);
            this.pnlHeader.Controls.Add(this.lblSubtitulo);
            this.pnlHeader.Controls.Add(this.lblSessao);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1180, 96);
            this.pnlHeader.TabIndex = 0;
            //
            // lblIcone
            //
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 26F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(160)))), ((int)(((byte)(23)))));
            this.lblIcone.Location = new System.Drawing.Point(24, 26);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(44, 44);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "\uE80F";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(86, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(220, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "DASHBOARD GERAL";
            //
            // lblSubtitulo
            //
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(212)))), ((int)(((byte)(255)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(88, 58);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(180, 15);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Visão global do sistema";
            //
            // lblSessao
            //
            this.lblSessao.AutoSize = true;
            this.lblSessao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSessao.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSessao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(212)))), ((int)(((byte)(255)))));
            this.lblSessao.Location = new System.Drawing.Point(880, 58);
            this.lblSessao.Name = "lblSessao";
            this.lblSessao.Size = new System.Drawing.Size(260, 15);
            this.lblSessao.TabIndex = 3;
            this.lblSessao.Text = "Sessão: — • Sem perfil";
            //
            // pnlIndicadores
            //
            this.pnlIndicadores.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlIndicadores.Controls.Add(this.flowIndicadores);
            this.pnlIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIndicadores.Location = new System.Drawing.Point(0, 96);
            this.pnlIndicadores.Name = "pnlIndicadores";
            this.pnlIndicadores.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.pnlIndicadores.Size = new System.Drawing.Size(1180, 96);
            this.pnlIndicadores.TabIndex = 1;
            //
            // flowIndicadores
            //
            this.flowIndicadores.AutoScroll = false;
            this.flowIndicadores.BackColor = System.Drawing.Color.Transparent;
            this.flowIndicadores.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowIndicadores.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowIndicadores.Location = new System.Drawing.Point(14, 8);
            this.flowIndicadores.Name = "flowIndicadores";
            this.flowIndicadores.Size = new System.Drawing.Size(1152, 80);
            this.flowIndicadores.TabIndex = 0;
            this.flowIndicadores.WrapContents = true;
            //
            // pnlConteudo
            //
            this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlConteudo.Controls.Add(this.flowFuncionalidades);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 192);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Padding = new System.Windows.Forms.Padding(18);
            this.pnlConteudo.Size = new System.Drawing.Size(1180, 494);
            this.pnlConteudo.TabIndex = 2;
            //
            // flowFuncionalidades
            //
            this.flowFuncionalidades.AutoScroll = true;
            this.flowFuncionalidades.BackColor = System.Drawing.Color.Transparent;
            this.flowFuncionalidades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowFuncionalidades.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowFuncionalidades.Location = new System.Drawing.Point(18, 18);
            this.flowFuncionalidades.Name = "flowFuncionalidades";
            this.flowFuncionalidades.Size = new System.Drawing.Size(1144, 458);
            this.flowFuncionalidades.TabIndex = 0;
            this.flowFuncionalidades.WrapContents = true;
            //
            // pnlRodape
            //
            this.pnlRodape.BackColor = System.Drawing.Color.White;
            this.pnlRodape.Controls.Add(this.lblRodapeInfo);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 686);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1180, 34);
            this.pnlRodape.TabIndex = 3;
            //
            // lblRodapeInfo
            //
            this.lblRodapeInfo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblRodapeInfo.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblRodapeInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblRodapeInfo.Name = "lblRodapeInfo";
            this.lblRodapeInfo.Size = new System.Drawing.Size(1180, 34);
            this.lblRodapeInfo.TabIndex = 0;
            this.lblRodapeInfo.Text = "© 2026 SERNIC • SIBINAC • República de Moçambique";
            this.lblRodapeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // FormPaginaPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1180, 720);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlIndicadores);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(720, 480);
            this.Name = "FormPaginaPrincipal";
            this.Text = "SIBINAC — Dashboard Geral";
            this.Load += new System.EventHandler(this.FormPaginaPrincipal_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlIndicadores.ResumeLayout(false);
            this.pnlConteudo.ResumeLayout(false);
            this.pnlRodape.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
