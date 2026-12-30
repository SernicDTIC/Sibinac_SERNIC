namespace SibinacDesktop.Forms.Main
{
    partial class FormInfoSistema
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _pnlTopo;
        private System.Windows.Forms.Panel _pnlFaixa;
        private System.Windows.Forms.Label _lblTituloTopo;
        private System.Windows.Forms.Label _lblSubTopo;

        private System.Windows.Forms.Panel _pnlRodape;
        private System.Windows.Forms.Label _lblRodapeCopy;
        private System.Windows.Forms.Button _btnOk;

        private System.Windows.Forms.Panel _pnlCorpo;
        private System.Windows.Forms.Panel _pnlResumo;
        private System.Windows.Forms.PictureBox _picLogo;
        private System.Windows.Forms.Label _lblNomeSistema;
        private System.Windows.Forms.Label _lblNomeExtenso;
        private System.Windows.Forms.Label _lblDescricaoSistema;
        private System.Windows.Forms.Label _lblVersaoBadge;

        private System.Windows.Forms.Label _lblDevTitulo;
        private System.Windows.Forms.Label _lblDevSub;

        private System.Windows.Forms.Panel _pnlDev1;
        private System.Windows.Forms.PictureBox _picDev1;
        private System.Windows.Forms.Label _lblDev1Nome;
        private System.Windows.Forms.Label _lblDev1Funcao;

        private System.Windows.Forms.Panel _pnlDev2;
        private System.Windows.Forms.PictureBox _picDev2;
        private System.Windows.Forms.Label _lblDev2Nome;
        private System.Windows.Forms.Label _lblDev2Funcao;

        private System.Windows.Forms.Panel _pnlDev3;
        private System.Windows.Forms.PictureBox _picDev3;
        private System.Windows.Forms.Label _lblDev3Nome;
        private System.Windows.Forms.Label _lblDev3Funcao;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logo?.Dispose();
                _imgDev1?.Dispose();
                _imgDev2?.Dispose();
                _imgDev3?.Dispose();
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormInfoSistema));
            this._pnlTopo = new System.Windows.Forms.Panel();
            this._lblTituloTopo = new System.Windows.Forms.Label();
            this._lblSubTopo = new System.Windows.Forms.Label();
            this._pnlFaixa = new System.Windows.Forms.Panel();
            this._pnlRodape = new System.Windows.Forms.Panel();
            this._btnOk = new System.Windows.Forms.Button();
            this._lblRodapeCopy = new System.Windows.Forms.Label();
            this._pnlCorpo = new System.Windows.Forms.Panel();
            this._pnlDev3 = new System.Windows.Forms.Panel();
            this._lblDev3Funcao = new System.Windows.Forms.Label();
            this._lblDev3Nome = new System.Windows.Forms.Label();
            this._picDev3 = new System.Windows.Forms.PictureBox();
            this._pnlDev2 = new System.Windows.Forms.Panel();
            this._lblDev2Funcao = new System.Windows.Forms.Label();
            this._lblDev2Nome = new System.Windows.Forms.Label();
            this._picDev2 = new System.Windows.Forms.PictureBox();
            this._pnlDev1 = new System.Windows.Forms.Panel();
            this._lblDev1Funcao = new System.Windows.Forms.Label();
            this._lblDev1Nome = new System.Windows.Forms.Label();
            this._picDev1 = new System.Windows.Forms.PictureBox();
            this._lblDevSub = new System.Windows.Forms.Label();
            this._lblDevTitulo = new System.Windows.Forms.Label();
            this._pnlResumo = new System.Windows.Forms.Panel();
            this._lblVersaoBadge = new System.Windows.Forms.Label();
            this._lblDescricaoSistema = new System.Windows.Forms.Label();
            this._lblNomeExtenso = new System.Windows.Forms.Label();
            this._lblNomeSistema = new System.Windows.Forms.Label();
            this._picLogo = new System.Windows.Forms.PictureBox();
            this._pnlTopo.SuspendLayout();
            this._pnlRodape.SuspendLayout();
            this._pnlCorpo.SuspendLayout();
            this._pnlDev3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picDev3)).BeginInit();
            this._pnlDev2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picDev2)).BeginInit();
            this._pnlDev1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picDev1)).BeginInit();
            this._pnlResumo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // _pnlTopo
            // 
            this._pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._pnlTopo.Controls.Add(this._lblTituloTopo);
            this._pnlTopo.Controls.Add(this._lblSubTopo);
            this._pnlTopo.Controls.Add(this._pnlFaixa);
            this._pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlTopo.Location = new System.Drawing.Point(0, 0);
            this._pnlTopo.Name = "_pnlTopo";
            this._pnlTopo.Size = new System.Drawing.Size(800, 68);
            this._pnlTopo.TabIndex = 0;
            // 
            // _lblTituloTopo
            // 
            this._lblTituloTopo.AutoSize = true;
            this._lblTituloTopo.Font = new System.Drawing.Font("Segoe UI Semibold", 13.5F, System.Drawing.FontStyle.Bold);
            this._lblTituloTopo.ForeColor = System.Drawing.Color.White;
            this._lblTituloTopo.Location = new System.Drawing.Point(24, 12);
            this._lblTituloTopo.Name = "_lblTituloTopo";
            this._lblTituloTopo.Size = new System.Drawing.Size(164, 25);
            this._lblTituloTopo.TabIndex = 0;
            this._lblTituloTopo.Text = "SOBRE O SISTEMA";
            // 
            // _lblSubTopo
            // 
            this._lblSubTopo.AutoSize = true;
            this._lblSubTopo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSubTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this._lblSubTopo.Location = new System.Drawing.Point(25, 39);
            this._lblSubTopo.Name = "_lblSubTopo";
            this._lblSubTopo.Size = new System.Drawing.Size(339, 15);
            this._lblSubTopo.TabIndex = 1;
            this._lblSubTopo.Text = "SIBINAC  •  Serviço Nacional de Investigação Criminal (SERNIC)";
            // 
            // _pnlFaixa
            // 
            this._pnlFaixa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._pnlFaixa.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlFaixa.Location = new System.Drawing.Point(0, 64);
            this._pnlFaixa.Name = "_pnlFaixa";
            this._pnlFaixa.Size = new System.Drawing.Size(800, 4);
            this._pnlFaixa.TabIndex = 3;
            // 
            // _pnlRodape
            // 
            this._pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._pnlRodape.Controls.Add(this._btnOk);
            this._pnlRodape.Controls.Add(this._lblRodapeCopy);
            this._pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlRodape.Location = new System.Drawing.Point(0, 524);
            this._pnlRodape.Name = "_pnlRodape";
            this._pnlRodape.Size = new System.Drawing.Size(800, 56);
            this._pnlRodape.TabIndex = 1;
            // 
            // _btnOk
            // 
            this._btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._btnOk.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnOk.FlatAppearance.BorderSize = 0;
            this._btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnOk.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnOk.ForeColor = System.Drawing.Color.White;
            this._btnOk.Location = new System.Drawing.Point(652, 11);
            this._btnOk.Name = "_btnOk";
            this._btnOk.Size = new System.Drawing.Size(124, 34);
            this._btnOk.TabIndex = 1;
            this._btnOk.Text = "Fechar";
            this._btnOk.UseVisualStyleBackColor = false;
            // 
            // _lblRodapeCopy
            // 
            this._lblRodapeCopy.AutoSize = true;
            this._lblRodapeCopy.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this._lblRodapeCopy.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(200)))), ((int)(((byte)(188)))));
            this._lblRodapeCopy.Location = new System.Drawing.Point(24, 20);
            this._lblRodapeCopy.Name = "_lblRodapeCopy";
            this._lblRodapeCopy.Size = new System.Drawing.Size(308, 15);
            this._lblRodapeCopy.TabIndex = 0;
            this._lblRodapeCopy.Text = "© 2026 SIBINAC — SERNIC  •  República de Moçambique";
            // 
            // _pnlCorpo
            // 
            this._pnlCorpo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this._pnlCorpo.Controls.Add(this._pnlDev3);
            this._pnlCorpo.Controls.Add(this._pnlDev2);
            this._pnlCorpo.Controls.Add(this._pnlDev1);
            this._pnlCorpo.Controls.Add(this._lblDevSub);
            this._pnlCorpo.Controls.Add(this._lblDevTitulo);
            this._pnlCorpo.Controls.Add(this._pnlResumo);
            this._pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlCorpo.Location = new System.Drawing.Point(0, 68);
            this._pnlCorpo.Name = "_pnlCorpo";
            this._pnlCorpo.Size = new System.Drawing.Size(800, 456);
            this._pnlCorpo.TabIndex = 2;
            // 
            // _pnlDev3
            // 
            this._pnlDev3.BackColor = System.Drawing.Color.White;
            this._pnlDev3.Controls.Add(this._lblDev3Funcao);
            this._pnlDev3.Controls.Add(this._lblDev3Nome);
            this._pnlDev3.Controls.Add(this._picDev3);
            this._pnlDev3.Location = new System.Drawing.Point(538, 248);
            this._pnlDev3.Name = "_pnlDev3";
            this._pnlDev3.Size = new System.Drawing.Size(238, 190);
            this._pnlDev3.TabIndex = 5;
            // 
            // _lblDev3Funcao
            // 
            this._lblDev3Funcao.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this._lblDev3Funcao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(132)))), ((int)(((byte)(199)))));
            this._lblDev3Funcao.Location = new System.Drawing.Point(10, 160);
            this._lblDev3Funcao.Name = "_lblDev3Funcao";
            this._lblDev3Funcao.Size = new System.Drawing.Size(218, 18);
            this._lblDev3Funcao.TabIndex = 2;
            this._lblDev3Funcao.Text = "Desenvolvedor";
            this._lblDev3Funcao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblDev3Nome
            // 
            this._lblDev3Nome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblDev3Nome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblDev3Nome.Location = new System.Drawing.Point(10, 138);
            this._lblDev3Nome.Name = "_lblDev3Nome";
            this._lblDev3Nome.Size = new System.Drawing.Size(218, 22);
            this._lblDev3Nome.TabIndex = 1;
            this._lblDev3Nome.Text = "Soares Lino Xavier Soares";
            this._lblDev3Nome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _picDev3
            // 
            this._picDev3.BackColor = System.Drawing.Color.Transparent;
            this._picDev3.Location = new System.Drawing.Point(61, 16);
            this._picDev3.Name = "_picDev3";
            this._picDev3.Size = new System.Drawing.Size(116, 116);
            this._picDev3.TabIndex = 0;
            this._picDev3.TabStop = false;
            // 
            // _pnlDev2
            // 
            this._pnlDev2.BackColor = System.Drawing.Color.White;
            this._pnlDev2.Controls.Add(this._lblDev2Funcao);
            this._pnlDev2.Controls.Add(this._lblDev2Nome);
            this._pnlDev2.Controls.Add(this._picDev2);
            this._pnlDev2.Location = new System.Drawing.Point(281, 248);
            this._pnlDev2.Name = "_pnlDev2";
            this._pnlDev2.Size = new System.Drawing.Size(238, 190);
            this._pnlDev2.TabIndex = 4;
            // 
            // _lblDev2Funcao
            // 
            this._lblDev2Funcao.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this._lblDev2Funcao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(217)))), ((int)(((byte)(119)))), ((int)(((byte)(6)))));
            this._lblDev2Funcao.Location = new System.Drawing.Point(10, 160);
            this._lblDev2Funcao.Name = "_lblDev2Funcao";
            this._lblDev2Funcao.Size = new System.Drawing.Size(218, 18);
            this._lblDev2Funcao.TabIndex = 2;
            this._lblDev2Funcao.Text = "Desenvolvedor";
            this._lblDev2Funcao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblDev2Nome
            // 
            this._lblDev2Nome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblDev2Nome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblDev2Nome.Location = new System.Drawing.Point(10, 138);
            this._lblDev2Nome.Name = "_lblDev2Nome";
            this._lblDev2Nome.Size = new System.Drawing.Size(218, 22);
            this._lblDev2Nome.TabIndex = 1;
            this._lblDev2Nome.Text = "Vicente De Paulo Chauque";
            this._lblDev2Nome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _picDev2
            // 
            this._picDev2.BackColor = System.Drawing.Color.Transparent;
            this._picDev2.Location = new System.Drawing.Point(61, 16);
            this._picDev2.Name = "_picDev2";
            this._picDev2.Size = new System.Drawing.Size(116, 116);
            this._picDev2.TabIndex = 0;
            this._picDev2.TabStop = false;
            // 
            // _pnlDev1
            // 
            this._pnlDev1.BackColor = System.Drawing.Color.White;
            this._pnlDev1.Controls.Add(this._lblDev1Funcao);
            this._pnlDev1.Controls.Add(this._lblDev1Nome);
            this._pnlDev1.Controls.Add(this._picDev1);
            this._pnlDev1.Location = new System.Drawing.Point(24, 248);
            this._pnlDev1.Name = "_pnlDev1";
            this._pnlDev1.Size = new System.Drawing.Size(238, 190);
            this._pnlDev1.TabIndex = 3;
            // 
            // _lblDev1Funcao
            // 
            this._lblDev1Funcao.Font = new System.Drawing.Font("Segoe UI", 8.2F);
            this._lblDev1Funcao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this._lblDev1Funcao.Location = new System.Drawing.Point(10, 160);
            this._lblDev1Funcao.Name = "_lblDev1Funcao";
            this._lblDev1Funcao.Size = new System.Drawing.Size(218, 18);
            this._lblDev1Funcao.TabIndex = 2;
            this._lblDev1Funcao.Text = "Desenvolvedor";
            this._lblDev1Funcao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblDev1Nome
            // 
            this._lblDev1Nome.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblDev1Nome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblDev1Nome.Location = new System.Drawing.Point(10, 138);
            this._lblDev1Nome.Name = "_lblDev1Nome";
            this._lblDev1Nome.Size = new System.Drawing.Size(218, 22);
            this._lblDev1Nome.TabIndex = 1;
            this._lblDev1Nome.Text = "Lisboa Paulo Cossa";
            this._lblDev1Nome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _picDev1
            // 
            this._picDev1.BackColor = System.Drawing.Color.Transparent;
            this._picDev1.Location = new System.Drawing.Point(61, 16);
            this._picDev1.Name = "_picDev1";
            this._picDev1.Size = new System.Drawing.Size(116, 116);
            this._picDev1.TabIndex = 0;
            this._picDev1.TabStop = false;
            // 
            // _lblDevSub
            // 
            this._lblDevSub.AutoSize = true;
            this._lblDevSub.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this._lblDevSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblDevSub.Location = new System.Drawing.Point(25, 220);
            this._lblDevSub.Name = "_lblDevSub";
            this._lblDevSub.Size = new System.Drawing.Size(382, 15);
            this._lblDevSub.TabIndex = 2;
            this._lblDevSub.Text = "Responsáveis pela conceção, arquitetura e implementação do SIBINAC.";
            // 
            // _lblDevTitulo
            // 
            this._lblDevTitulo.AutoSize = true;
            this._lblDevTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblDevTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblDevTitulo.Location = new System.Drawing.Point(24, 198);
            this._lblDevTitulo.Name = "_lblDevTitulo";
            this._lblDevTitulo.Size = new System.Drawing.Size(213, 21);
            this._lblDevTitulo.TabIndex = 1;
            this._lblDevTitulo.Text = "Equipa de Desenvolvimento";
            // 
            // _pnlResumo
            // 
            this._pnlResumo.BackColor = System.Drawing.Color.White;
            this._pnlResumo.Controls.Add(this._lblVersaoBadge);
            this._pnlResumo.Controls.Add(this._lblDescricaoSistema);
            this._pnlResumo.Controls.Add(this._lblNomeExtenso);
            this._pnlResumo.Controls.Add(this._lblNomeSistema);
            this._pnlResumo.Controls.Add(this._picLogo);
            this._pnlResumo.Location = new System.Drawing.Point(24, 18);
            this._pnlResumo.Name = "_pnlResumo";
            this._pnlResumo.Size = new System.Drawing.Size(752, 162);
            this._pnlResumo.TabIndex = 0;
            // 
            // _lblVersaoBadge
            // 
            this._lblVersaoBadge.AutoSize = true;
            this._lblVersaoBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this._lblVersaoBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblVersaoBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this._lblVersaoBadge.Location = new System.Drawing.Point(626, 26);
            this._lblVersaoBadge.Name = "_lblVersaoBadge";
            this._lblVersaoBadge.Padding = new System.Windows.Forms.Padding(10, 4, 10, 4);
            this._lblVersaoBadge.Size = new System.Drawing.Size(90, 23);
            this._lblVersaoBadge.TabIndex = 4;
            this._lblVersaoBadge.Text = "Versão 1.0.0";
            // 
            // _lblDescricaoSistema
            // 
            this._lblDescricaoSistema.Font = new System.Drawing.Font("Segoe UI", 9.1F);
            this._lblDescricaoSistema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(62)))), ((int)(((byte)(48)))));
            this._lblDescricaoSistema.Location = new System.Drawing.Point(165, 80);
            this._lblDescricaoSistema.Name = "_lblDescricaoSistema";
            this._lblDescricaoSistema.Size = new System.Drawing.Size(560, 68);
            this._lblDescricaoSistema.TabIndex = 3;
            this._lblDescricaoSistema.Text = resources.GetString("_lblDescricaoSistema.Text");
            // 
            // _lblNomeExtenso
            // 
            this._lblNomeExtenso.AutoSize = true;
            this._lblNomeExtenso.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblNomeExtenso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this._lblNomeExtenso.Location = new System.Drawing.Point(165, 56);
            this._lblNomeExtenso.Name = "_lblNomeExtenso";
            this._lblNomeExtenso.Size = new System.Drawing.Size(233, 17);
            this._lblNomeExtenso.TabIndex = 2;
            this._lblNomeExtenso.Text = "Sistema Biométrico Nacional Criminal";
            // 
            // _lblNomeSistema
            // 
            this._lblNomeSistema.AutoSize = true;
            this._lblNomeSistema.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this._lblNomeSistema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblNomeSistema.Location = new System.Drawing.Point(162, 18);
            this._lblNomeSistema.Name = "_lblNomeSistema";
            this._lblNomeSistema.Size = new System.Drawing.Size(128, 38);
            this._lblNomeSistema.TabIndex = 1;
            this._lblNomeSistema.Text = "SIBINAC";
            // 
            // _picLogo
            // 
            this._picLogo.BackColor = System.Drawing.Color.Transparent;
            this._picLogo.Location = new System.Drawing.Point(24, 21);
            this._picLogo.Name = "_picLogo";
            this._picLogo.Size = new System.Drawing.Size(120, 120);
            this._picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picLogo.TabIndex = 0;
            this._picLogo.TabStop = false;
            // 
            // FormInfoSistema
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(800, 580);
            this.Controls.Add(this._pnlCorpo);
            this.Controls.Add(this._pnlTopo);
            this.Controls.Add(this._pnlRodape);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormInfoSistema";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Sobre o Sistema";
            this._pnlTopo.ResumeLayout(false);
            this._pnlTopo.PerformLayout();
            this._pnlRodape.ResumeLayout(false);
            this._pnlRodape.PerformLayout();
            this._pnlCorpo.ResumeLayout(false);
            this._pnlCorpo.PerformLayout();
            this._pnlDev3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picDev3)).EndInit();
            this._pnlDev2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picDev2)).EndInit();
            this._pnlDev1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picDev1)).EndInit();
            this._pnlResumo.ResumeLayout(false);
            this._pnlResumo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
