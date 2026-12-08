namespace SibinacDesktop.Forms.Main
{
    partial class DesktopAutForm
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DesktopAutForm));
            this.tblCentro = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCartao = new System.Windows.Forms.Panel();
            this.lblAvisoAuditoria = new System.Windows.Forms.Label();
            this.lblErro = new System.Windows.Forms.Label();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnAutenticar = new System.Windows.Forms.Button();
            this.pnlCampoPassword = new System.Windows.Forms.Panel();
            this.btnAlternarSenha = new System.Windows.Forms.Button();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblPasswordCaption = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.lblUsernameCaption = new System.Windows.Forms.Label();
            this.pnlSessaoInfo = new System.Windows.Forms.Panel();
            this.lblUtilizador = new System.Windows.Forms.Label();
            this.lblUtilizadorCaption = new System.Windows.Forms.Label();
            this.pnlFaixaModulo = new System.Windows.Forms.Panel();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.lblModulo = new System.Windows.Forms.Label();
            this.lblSubTitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlTopoBanner = new System.Windows.Forms.Panel();
            this.lblTopoModo = new System.Windows.Forms.Label();
            this.lblTopoSistema = new System.Windows.Forms.Label();
            this.tblCentro.SuspendLayout();
            this.pnlCartao.SuspendLayout();
            this.pnlCampoPassword.SuspendLayout();
            this.pnlSessaoInfo.SuspendLayout();
            this.pnlFaixaModulo.SuspendLayout();
            this.pnlTopoBanner.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblCentro
            // 
            this.tblCentro.BackColor = System.Drawing.Color.Transparent;
            this.tblCentro.ColumnCount = 1;
            this.tblCentro.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCentro.Controls.Add(this.pnlCartao, 0, 0);
            this.tblCentro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblCentro.Location = new System.Drawing.Point(0, 44);
            this.tblCentro.Name = "tblCentro";
            this.tblCentro.RowCount = 1;
            this.tblCentro.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblCentro.Size = new System.Drawing.Size(1187, 619);
            this.tblCentro.TabIndex = 0;
            // 
            // pnlCartao
            // 
            this.pnlCartao.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pnlCartao.BackColor = System.Drawing.Color.White;
            this.pnlCartao.Controls.Add(this.lblAvisoAuditoria);
            this.pnlCartao.Controls.Add(this.lblErro);
            this.pnlCartao.Controls.Add(this.btnCancelar);
            this.pnlCartao.Controls.Add(this.btnAutenticar);
            this.pnlCartao.Controls.Add(this.pnlCampoPassword);
            this.pnlCartao.Controls.Add(this.lblPasswordCaption);
            this.pnlCartao.Controls.Add(this.txtUsername);
            this.pnlCartao.Controls.Add(this.lblUsernameCaption);
            this.pnlCartao.Controls.Add(this.pnlSessaoInfo);
            this.pnlCartao.Controls.Add(this.pnlFaixaModulo);
            this.pnlCartao.Controls.Add(this.lblSubTitulo);
            this.pnlCartao.Controls.Add(this.lblTitulo);
            this.pnlCartao.Location = new System.Drawing.Point(353, 59);
            this.pnlCartao.Name = "pnlCartao";
            this.pnlCartao.Padding = new System.Windows.Forms.Padding(2);
            this.pnlCartao.Size = new System.Drawing.Size(480, 500);
            this.pnlCartao.TabIndex = 0;
            // 
            // lblAvisoAuditoria
            // 
            this.lblAvisoAuditoria.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.lblAvisoAuditoria.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblAvisoAuditoria.Location = new System.Drawing.Point(32, 392);
            this.lblAvisoAuditoria.Name = "lblAvisoAuditoria";
            this.lblAvisoAuditoria.Size = new System.Drawing.Size(416, 78);
            this.lblAvisoAuditoria.TabIndex = 0;
            this.lblAvisoAuditoria.Text = resources.GetString("lblAvisoAuditoria.Text");
            // 
            // lblErro
            // 
            this.lblErro.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F);
            this.lblErro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.lblErro.Location = new System.Drawing.Point(32, 362);
            this.lblErro.Name = "lblErro";
            this.lblErro.Size = new System.Drawing.Size(416, 22);
            this.lblErro.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(244)))));
            this.btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnCancelar.Location = new System.Drawing.Point(298, 312);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(150, 42);
            this.btnCancelar.TabIndex = 3;
            this.btnCancelar.Text = "CANCELAR";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnAutenticar
            // 
            this.btnAutenticar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this.btnAutenticar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAutenticar.FlatAppearance.BorderSize = 0;
            this.btnAutenticar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAutenticar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAutenticar.ForeColor = System.Drawing.Color.White;
            this.btnAutenticar.Location = new System.Drawing.Point(32, 312);
            this.btnAutenticar.Name = "btnAutenticar";
            this.btnAutenticar.Size = new System.Drawing.Size(256, 42);
            this.btnAutenticar.TabIndex = 2;
            this.btnAutenticar.Text = "CONFIRMAR AUTENTICAÇÃO";
            this.btnAutenticar.UseVisualStyleBackColor = false;
            this.btnAutenticar.Click += new System.EventHandler(this.btnAutenticar_Click);
            // 
            // pnlCampoPassword
            // 
            this.pnlCampoPassword.BackColor = System.Drawing.Color.White;
            this.pnlCampoPassword.Controls.Add(this.btnAlternarSenha);
            this.pnlCampoPassword.Controls.Add(this.txtPassword);
            this.pnlCampoPassword.Location = new System.Drawing.Point(32, 253);
            this.pnlCampoPassword.Name = "pnlCampoPassword";
            this.pnlCampoPassword.Size = new System.Drawing.Size(416, 38);
            this.pnlCampoPassword.TabIndex = 1;
            // 
            // btnAlternarSenha
            // 
            this.btnAlternarSenha.BackColor = System.Drawing.Color.Transparent;
            this.btnAlternarSenha.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAlternarSenha.FlatAppearance.BorderSize = 0;
            this.btnAlternarSenha.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(240)))), ((int)(((byte)(250)))));
            this.btnAlternarSenha.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.btnAlternarSenha.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlternarSenha.Location = new System.Drawing.Point(378, 4);
            this.btnAlternarSenha.Name = "btnAlternarSenha";
            this.btnAlternarSenha.Size = new System.Drawing.Size(32, 30);
            this.btnAlternarSenha.TabIndex = 1;
            this.btnAlternarSenha.TabStop = false;
            this.btnAlternarSenha.UseVisualStyleBackColor = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.txtPassword.Location = new System.Drawing.Point(12, 9);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.Size = new System.Drawing.Size(362, 19);
            this.txtPassword.TabIndex = 0;
            // 
            // lblPasswordCaption
            // 
            this.lblPasswordCaption.AutoSize = true;
            this.lblPasswordCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblPasswordCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblPasswordCaption.Location = new System.Drawing.Point(32, 232);
            this.lblPasswordCaption.Name = "lblPasswordCaption";
            this.lblPasswordCaption.Size = new System.Drawing.Size(135, 15);
            this.lblPasswordCaption.TabIndex = 4;
            this.lblPasswordCaption.Text = "Confirmar palavra-passe";
            // 
            // txtUsername
            // 
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.Location = new System.Drawing.Point(32, 188);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(416, 18);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.Visible = false;
            // 
            // lblUsernameCaption
            // 
            this.lblUsernameCaption.AutoSize = true;
            this.lblUsernameCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblUsernameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblUsernameCaption.Location = new System.Drawing.Point(32, 168);
            this.lblUsernameCaption.Name = "lblUsernameCaption";
            this.lblUsernameCaption.Size = new System.Drawing.Size(58, 15);
            this.lblUsernameCaption.TabIndex = 5;
            this.lblUsernameCaption.Text = "Utilizador";
            this.lblUsernameCaption.Visible = false;
            // 
            // pnlSessaoInfo
            // 
            this.pnlSessaoInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlSessaoInfo.Controls.Add(this.lblUtilizador);
            this.pnlSessaoInfo.Controls.Add(this.lblUtilizadorCaption);
            this.pnlSessaoInfo.Location = new System.Drawing.Point(32, 174);
            this.pnlSessaoInfo.Name = "pnlSessaoInfo";
            this.pnlSessaoInfo.Size = new System.Drawing.Size(416, 44);
            this.pnlSessaoInfo.TabIndex = 11;
            // 
            // lblUtilizador
            // 
            this.lblUtilizador.AutoSize = true;
            this.lblUtilizador.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUtilizador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblUtilizador.Location = new System.Drawing.Point(154, 14);
            this.lblUtilizador.Name = "lblUtilizador";
            this.lblUtilizador.Size = new System.Drawing.Size(21, 17);
            this.lblUtilizador.TabIndex = 0;
            this.lblUtilizador.Text = "—";
            // 
            // lblUtilizadorCaption
            // 
            this.lblUtilizadorCaption.AutoSize = true;
            this.lblUtilizadorCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblUtilizadorCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblUtilizadorCaption.Location = new System.Drawing.Point(36, 14);
            this.lblUtilizadorCaption.Name = "lblUtilizadorCaption";
            this.lblUtilizadorCaption.Size = new System.Drawing.Size(90, 15);
            this.lblUtilizadorCaption.TabIndex = 1;
            this.lblUtilizadorCaption.Text = "Utilizador ativo:";
            // 
            // pnlFaixaModulo
            // 
            this.pnlFaixaModulo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlFaixaModulo.Controls.Add(this.lblDescricao);
            this.pnlFaixaModulo.Controls.Add(this.lblModulo);
            this.pnlFaixaModulo.Location = new System.Drawing.Point(32, 84);
            this.pnlFaixaModulo.Name = "pnlFaixaModulo";
            this.pnlFaixaModulo.Size = new System.Drawing.Size(416, 78);
            this.pnlFaixaModulo.TabIndex = 10;
            // 
            // lblDescricao
            // 
            this.lblDescricao.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblDescricao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDescricao.Location = new System.Drawing.Point(14, 34);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(388, 36);
            this.lblDescricao.TabIndex = 0;
            this.lblDescricao.Text = "Descrição do módulo";
            // 
            // lblModulo
            // 
            this.lblModulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblModulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(91)))), ((int)(((byte)(140)))));
            this.lblModulo.Location = new System.Drawing.Point(14, 10);
            this.lblModulo.Name = "lblModulo";
            this.lblModulo.Size = new System.Drawing.Size(388, 22);
            this.lblModulo.TabIndex = 1;
            this.lblModulo.Text = "Módulo";
            // 
            // lblSubTitulo
            // 
            this.lblSubTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblSubTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubTitulo.Location = new System.Drawing.Point(68, 56);
            this.lblSubTitulo.Name = "lblSubTitulo";
            this.lblSubTitulo.Size = new System.Drawing.Size(376, 16);
            this.lblSubTitulo.TabIndex = 12;
            this.lblSubTitulo.Text = "SEGUNDA AUTENTICAÇÃO — ACESSO AO MÓDULO";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.lblTitulo.Location = new System.Drawing.Point(68, 22);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(157, 32);
            this.lblTitulo.TabIndex = 13;
            this.lblTitulo.Text = "Autenticação";
            // 
            // pnlTopoBanner
            // 
            this.pnlTopoBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.pnlTopoBanner.Controls.Add(this.lblTopoModo);
            this.pnlTopoBanner.Controls.Add(this.lblTopoSistema);
            this.pnlTopoBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopoBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlTopoBanner.Name = "pnlTopoBanner";
            this.pnlTopoBanner.Size = new System.Drawing.Size(1187, 44);
            this.pnlTopoBanner.TabIndex = 1;
            // 
            // lblTopoModo
            // 
            this.lblTopoModo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTopoModo.AutoSize = true;
            this.lblTopoModo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblTopoModo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(230)))), ((int)(((byte)(248)))));
            this.lblTopoModo.Location = new System.Drawing.Point(942, 14);
            this.lblTopoModo.Name = "lblTopoModo";
            this.lblTopoModo.Size = new System.Drawing.Size(185, 15);
            this.lblTopoModo.TabIndex = 0;
            this.lblTopoModo.Text = "VERIFICAÇÃO LOCAL DE SESSÃO";
            // 
            // lblTopoSistema
            // 
            this.lblTopoSistema.AutoSize = true;
            this.lblTopoSistema.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblTopoSistema.ForeColor = System.Drawing.Color.White;
            this.lblTopoSistema.Location = new System.Drawing.Point(20, 11);
            this.lblTopoSistema.Name = "lblTopoSistema";
            this.lblTopoSistema.Size = new System.Drawing.Size(267, 21);
            this.lblTopoSistema.TabIndex = 1;
            this.lblTopoSistema.Text = "SIBINAC — CONTROLO DE ACESSO";
            // 
            // DesktopAutForm
            // 
            this.AcceptButton = this.btnAutenticar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1187, 663);
            this.Controls.Add(this.tblCentro);
            this.Controls.Add(this.pnlTopoBanner);
            this.DoubleBuffered = true;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "DesktopAutForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Autenticação";
            this.Load += new System.EventHandler(this.DesktopAutForm_Load);
            this.tblCentro.ResumeLayout(false);
            this.pnlCartao.ResumeLayout(false);
            this.pnlCartao.PerformLayout();
            this.pnlCampoPassword.ResumeLayout(false);
            this.pnlCampoPassword.PerformLayout();
            this.pnlSessaoInfo.ResumeLayout(false);
            this.pnlSessaoInfo.PerformLayout();
            this.pnlFaixaModulo.ResumeLayout(false);
            this.pnlTopoBanner.ResumeLayout(false);
            this.pnlTopoBanner.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblCentro;
        private System.Windows.Forms.Panel pnlCartao;
        private System.Windows.Forms.Panel pnlTopoBanner;
        private System.Windows.Forms.Label lblTopoSistema;
        private System.Windows.Forms.Label lblTopoModo;
        private System.Windows.Forms.Panel pnlFaixaModulo;
        private System.Windows.Forms.Panel pnlSessaoInfo;
        private System.Windows.Forms.Panel pnlCampoPassword;
        private System.Windows.Forms.Button btnAlternarSenha;
        private System.Windows.Forms.Label lblAvisoAuditoria;
        private System.Windows.Forms.Label lblSubTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblModulo;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Label lblUtilizadorCaption;
        private System.Windows.Forms.Label lblUtilizador;
        private System.Windows.Forms.Label lblUsernameCaption;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPasswordCaption;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnAutenticar;
        private System.Windows.Forms.Button btnCancelar;
        private System.Windows.Forms.Label lblErro;
    }
}