namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormSucessoAquisicao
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSucessoAquisicao));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblMensagem = new System.Windows.Forms.Label();
            this.lblResumo = new System.Windows.Forms.Label();
            this.btnNovaAquisicao = new System.Windows.Forms.Button();
            this.btnImprimirBoletim = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(560, 52);
            this.pnlTopo.TabIndex = 5;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 13);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(273, 21);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Aquisição Submetida com Sucesso";
            // 
            // pnlFilete
            // 
            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Location = new System.Drawing.Point(0, 48);
            this.pnlFilete.Name = "pnlFilete";
            this.pnlFilete.Size = new System.Drawing.Size(560, 4);
            this.pnlFilete.TabIndex = 1;
            // 
            // lblIcone
            // 
            this.lblIcone.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblIcone.Location = new System.Drawing.Point(20, 68);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(520, 60);
            this.lblIcone.TabIndex = 4;
            this.lblIcone.Text = "✓";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMensagem
            // 
            this.lblMensagem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblMensagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblMensagem.Location = new System.Drawing.Point(28, 132);
            this.lblMensagem.Name = "lblMensagem";
            this.lblMensagem.Size = new System.Drawing.Size(504, 28);
            this.lblMensagem.TabIndex = 3;
            this.lblMensagem.Text = "Registo biométrico concluído.";
            this.lblMensagem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblResumo
            // 
            this.lblResumo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblResumo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(62)))), ((int)(((byte)(54)))));
            this.lblResumo.Location = new System.Drawing.Point(34, 168);
            this.lblResumo.Name = "lblResumo";
            this.lblResumo.Size = new System.Drawing.Size(492, 92);
            this.lblResumo.TabIndex = 2;
            this.lblResumo.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnNovaAquisicao
            // 
            this.btnNovaAquisicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnNovaAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaAquisicao.FlatAppearance.BorderSize = 0;
            this.btnNovaAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaAquisicao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNovaAquisicao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnNovaAquisicao.Location = new System.Drawing.Point(44, 317);
            this.btnNovaAquisicao.Name = "btnNovaAquisicao";
            this.btnNovaAquisicao.Size = new System.Drawing.Size(224, 40);
            this.btnNovaAquisicao.TabIndex = 1;
            this.btnNovaAquisicao.Text = "Fazer Nova Aquisição";
            this.btnNovaAquisicao.UseVisualStyleBackColor = false;
            this.btnNovaAquisicao.Click += new System.EventHandler(this.btnNovaAquisicao_Click);
            // 
            // btnImprimirBoletim
            // 
            this.btnImprimirBoletim.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnImprimirBoletim.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnImprimirBoletim.FlatAppearance.BorderSize = 0;
            this.btnImprimirBoletim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimirBoletim.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnImprimirBoletim.ForeColor = System.Drawing.Color.White;
            this.btnImprimirBoletim.Location = new System.Drawing.Point(290, 317);
            this.btnImprimirBoletim.Name = "btnImprimirBoletim";
            this.btnImprimirBoletim.Size = new System.Drawing.Size(226, 40);
            this.btnImprimirBoletim.TabIndex = 0;
            this.btnImprimirBoletim.Text = "Imprimir Boletim Policial";
            this.btnImprimirBoletim.UseVisualStyleBackColor = false;
            this.btnImprimirBoletim.Click += new System.EventHandler(this.btnImprimirBoletim_Click);
            // 
            // FormSucessoAquisicao
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(560, 367);
            this.Controls.Add(this.btnImprimirBoletim);
            this.Controls.Add(this.btnNovaAquisicao);
            this.Controls.Add(this.lblResumo);
            this.Controls.Add(this.lblMensagem);
            this.Controls.Add(this.lblIcone);
            this.Controls.Add(this.pnlTopo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSucessoAquisicao";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Aquisição Concluída";
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblMensagem;
        private System.Windows.Forms.Label lblResumo;
        private System.Windows.Forms.Button btnNovaAquisicao;
        private System.Windows.Forms.Button btnImprimirBoletim;
    }
}
