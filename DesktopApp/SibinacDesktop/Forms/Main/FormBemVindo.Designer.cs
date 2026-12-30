namespace SibinacDesktop.Forms.Main
{
    partial class FormBemVindo
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _pnlTopo;
        private System.Windows.Forms.Panel _pnlFaixa;
        private System.Windows.Forms.Label _lblCabTitulo;
        private System.Windows.Forms.Label _lblCabSub;

        private System.Windows.Forms.Panel _pnlRodape;
        private System.Windows.Forms.Label _lblRodapeEsq;
        private System.Windows.Forms.Label _lblRodapeDir;

        private System.Windows.Forms.Panel _pnlCorpo;
        private System.Windows.Forms.Panel _pnlHero;
        private System.Windows.Forms.PictureBox _picLogo;
        private System.Windows.Forms.Label _lblSaudacao;
        private System.Windows.Forms.Label _lblSistema;
        private System.Windows.Forms.Label _lblNomeCompletoSistema;
        private System.Windows.Forms.Panel _pnlUserBadge;
        private System.Windows.Forms.Label _lblUsuario;
        private System.Windows.Forms.Label _lblPerfilBadge;

        private System.Windows.Forms.Label _lblInstrucoesTit;
        private System.Windows.Forms.Label _lblInstrucoesSub;

        private System.Windows.Forms.Panel _pnlPasso1;
        private System.Windows.Forms.Label _lblPasso1Tit;
        private System.Windows.Forms.Label _lblPasso1Desc;

        private System.Windows.Forms.Panel _pnlPasso2;
        private System.Windows.Forms.Label _lblPasso2Tit;
        private System.Windows.Forms.Label _lblPasso2Desc;

        private System.Windows.Forms.Panel _pnlPasso3;
        private System.Windows.Forms.Label _lblPasso3Tit;
        private System.Windows.Forms.Label _lblPasso3Desc;

        private System.Windows.Forms.Panel _pnlPasso4;
        private System.Windows.Forms.Label _lblPasso4Tit;
        private System.Windows.Forms.Label _lblPasso4Desc;

        private System.Windows.Forms.Label _lblDica;
        private System.Windows.Forms.Button _btnComecar;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _logo?.Dispose();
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBemVindo));
            this._pnlTopo = new System.Windows.Forms.Panel();
            this._lblCabTitulo = new System.Windows.Forms.Label();
            this._lblCabSub = new System.Windows.Forms.Label();
            this._pnlFaixa = new System.Windows.Forms.Panel();
            this._pnlRodape = new System.Windows.Forms.Panel();
            this._lblRodapeEsq = new System.Windows.Forms.Label();
            this._lblRodapeDir = new System.Windows.Forms.Label();
            this._pnlCorpo = new System.Windows.Forms.Panel();
            this._btnComecar = new System.Windows.Forms.Button();
            this._lblDica = new System.Windows.Forms.Label();
            this._pnlPasso4 = new System.Windows.Forms.Panel();
            this._lblPasso4Desc = new System.Windows.Forms.Label();
            this._lblPasso4Tit = new System.Windows.Forms.Label();
            this._pnlPasso3 = new System.Windows.Forms.Panel();
            this._lblPasso3Desc = new System.Windows.Forms.Label();
            this._lblPasso3Tit = new System.Windows.Forms.Label();
            this._pnlPasso2 = new System.Windows.Forms.Panel();
            this._lblPasso2Desc = new System.Windows.Forms.Label();
            this._lblPasso2Tit = new System.Windows.Forms.Label();
            this._pnlPasso1 = new System.Windows.Forms.Panel();
            this._lblPasso1Desc = new System.Windows.Forms.Label();
            this._lblPasso1Tit = new System.Windows.Forms.Label();
            this._lblInstrucoesSub = new System.Windows.Forms.Label();
            this._lblInstrucoesTit = new System.Windows.Forms.Label();
            this._pnlHero = new System.Windows.Forms.Panel();
            this._pnlUserBadge = new System.Windows.Forms.Panel();
            this._lblPerfilBadge = new System.Windows.Forms.Label();
            this._lblUsuario = new System.Windows.Forms.Label();
            this._lblNomeCompletoSistema = new System.Windows.Forms.Label();
            this._lblSistema = new System.Windows.Forms.Label();
            this._lblSaudacao = new System.Windows.Forms.Label();
            this._picLogo = new System.Windows.Forms.PictureBox();
            this._pnlTopo.SuspendLayout();
            this._pnlRodape.SuspendLayout();
            this._pnlCorpo.SuspendLayout();
            this._pnlPasso4.SuspendLayout();
            this._pnlPasso3.SuspendLayout();
            this._pnlPasso2.SuspendLayout();
            this._pnlPasso1.SuspendLayout();
            this._pnlHero.SuspendLayout();
            this._pnlUserBadge.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // _pnlTopo
            // 
            this._pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._pnlTopo.Controls.Add(this._lblCabTitulo);
            this._pnlTopo.Controls.Add(this._lblCabSub);
            this._pnlTopo.Controls.Add(this._pnlFaixa);
            this._pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlTopo.Location = new System.Drawing.Point(0, 0);
            this._pnlTopo.Name = "_pnlTopo";
            this._pnlTopo.Size = new System.Drawing.Size(881, 64);
            this._pnlTopo.TabIndex = 0;
            // 
            // _lblCabTitulo
            // 
            this._lblCabTitulo.AutoSize = true;
            this._lblCabTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 11.5F, System.Drawing.FontStyle.Bold);
            this._lblCabTitulo.ForeColor = System.Drawing.Color.White;
            this._lblCabTitulo.Location = new System.Drawing.Point(24, 12);
            this._lblCabTitulo.Name = "_lblCabTitulo";
            this._lblCabTitulo.Size = new System.Drawing.Size(149, 21);
            this._lblCabTitulo.TabIndex = 0;
            this._lblCabTitulo.Text = "SIBINAC  •  SERNIC";
            // 
            // _lblCabSub
            // 
            this._lblCabSub.AutoSize = true;
            this._lblCabSub.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this._lblCabSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this._lblCabSub.Location = new System.Drawing.Point(25, 34);
            this._lblCabSub.Name = "_lblCabSub";
            this._lblCabSub.Size = new System.Drawing.Size(228, 15);
            this._lblCabSub.TabIndex = 1;
            this._lblCabSub.Text = "Serviço Nacional de Investigação Criminal";
            // 
            // _pnlFaixa
            // 
            this._pnlFaixa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._pnlFaixa.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlFaixa.Location = new System.Drawing.Point(0, 60);
            this._pnlFaixa.Name = "_pnlFaixa";
            this._pnlFaixa.Size = new System.Drawing.Size(881, 4);
            this._pnlFaixa.TabIndex = 3;
            // 
            // _pnlRodape
            // 
            this._pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._pnlRodape.Controls.Add(this._lblRodapeEsq);
            this._pnlRodape.Controls.Add(this._lblRodapeDir);
            this._pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlRodape.Location = new System.Drawing.Point(0, 578);
            this._pnlRodape.Name = "_pnlRodape";
            this._pnlRodape.Size = new System.Drawing.Size(881, 34);
            this._pnlRodape.TabIndex = 1;
            // 
            // _lblRodapeEsq
            // 
            this._lblRodapeEsq.AutoSize = true;
            this._lblRodapeEsq.Font = new System.Drawing.Font("Segoe UI", 8.1F);
            this._lblRodapeEsq.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(200)))), ((int)(((byte)(188)))));
            this._lblRodapeEsq.Location = new System.Drawing.Point(22, 8);
            this._lblRodapeEsq.Name = "_lblRodapeEsq";
            this._lblRodapeEsq.Size = new System.Drawing.Size(454, 13);
            this._lblRodapeEsq.TabIndex = 0;
            this._lblRodapeEsq.Text = "© 2026 SIBINAC — SERNIC  •  Todos os direitos reservados  •  Ambiente Desktop Seg" +
    "uro";
            // 
            // _lblRodapeDir
            // 
            this._lblRodapeDir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblRodapeDir.Font = new System.Drawing.Font("Segoe UI", 8.1F);
            this._lblRodapeDir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this._lblRodapeDir.Location = new System.Drawing.Point(519, 6);
            this._lblRodapeDir.Name = "_lblRodapeDir";
            this._lblRodapeDir.Size = new System.Drawing.Size(340, 20);
            this._lblRodapeDir.TabIndex = 1;
            this._lblRodapeDir.Text = "Versão 1.0.0  |  Utilizador: —";
            this._lblRodapeDir.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _pnlCorpo
            // 
            this._pnlCorpo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this._pnlCorpo.Controls.Add(this._btnComecar);
            this._pnlCorpo.Controls.Add(this._lblDica);
            this._pnlCorpo.Controls.Add(this._pnlPasso4);
            this._pnlCorpo.Controls.Add(this._pnlPasso3);
            this._pnlCorpo.Controls.Add(this._pnlPasso2);
            this._pnlCorpo.Controls.Add(this._pnlPasso1);
            this._pnlCorpo.Controls.Add(this._lblInstrucoesSub);
            this._pnlCorpo.Controls.Add(this._lblInstrucoesTit);
            this._pnlCorpo.Controls.Add(this._pnlHero);
            this._pnlCorpo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlCorpo.Location = new System.Drawing.Point(0, 64);
            this._pnlCorpo.Name = "_pnlCorpo";
            this._pnlCorpo.Padding = new System.Windows.Forms.Padding(28, 22, 28, 16);
            this._pnlCorpo.Size = new System.Drawing.Size(881, 514);
            this._pnlCorpo.TabIndex = 2;
            // 
            // _btnComecar
            // 
            this._btnComecar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._btnComecar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnComecar.FlatAppearance.BorderSize = 0;
            this._btnComecar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnComecar.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this._btnComecar.ForeColor = System.Drawing.Color.White;
            this._btnComecar.Location = new System.Drawing.Point(622, 460);
            this._btnComecar.Name = "_btnComecar";
            this._btnComecar.Size = new System.Drawing.Size(230, 40);
            this._btnComecar.TabIndex = 8;
            this._btnComecar.Text = "Sobre o Sistema";
            this._btnComecar.UseVisualStyleBackColor = false;
            // 
            // _lblDica
            // 
            this._lblDica.AutoSize = true;
            this._lblDica.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this._lblDica.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblDica.Location = new System.Drawing.Point(30, 474);
            this._lblDica.Name = "_lblDica";
            this._lblDica.Size = new System.Drawing.Size(501, 15);
            this._lblDica.TabIndex = 7;
            this._lblDica.Text = "💡  Dica: o navegador do portal web foi minimizado automaticamente para a barra d" +
    "e tarefas.";
            // 
            // _pnlPasso4
            // 
            this._pnlPasso4.BackColor = System.Drawing.Color.White;
            this._pnlPasso4.Controls.Add(this._lblPasso4Desc);
            this._pnlPasso4.Controls.Add(this._lblPasso4Tit);
            this._pnlPasso4.Location = new System.Drawing.Point(448, 366);
            this._pnlPasso4.Name = "_pnlPasso4";
            this._pnlPasso4.Size = new System.Drawing.Size(404, 92);
            this._pnlPasso4.TabIndex = 6;
            // 
            // _lblPasso4Desc
            // 
            this._lblPasso4Desc.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this._lblPasso4Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblPasso4Desc.Location = new System.Drawing.Point(54, 36);
            this._lblPasso4Desc.Name = "_lblPasso4Desc";
            this._lblPasso4Desc.Size = new System.Drawing.Size(338, 46);
            this._lblPasso4Desc.TabIndex = 1;
            this._lblPasso4Desc.Text = "O indicador circular acompanha cada operação. Sem rede, o sistema guarda os dados" +
    " localmente em segurança.";
            // 
            // _lblPasso4Tit
            // 
            this._lblPasso4Tit.AutoEllipsis = true;
            this._lblPasso4Tit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblPasso4Tit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblPasso4Tit.Location = new System.Drawing.Point(54, 14);
            this._lblPasso4Tit.Name = "_lblPasso4Tit";
            this._lblPasso4Tit.Size = new System.Drawing.Size(338, 20);
            this._lblPasso4Tit.TabIndex = 0;
            this._lblPasso4Tit.Text = "Acompanhe e submeta";
            // 
            // _pnlPasso3
            // 
            this._pnlPasso3.BackColor = System.Drawing.Color.White;
            this._pnlPasso3.Controls.Add(this._lblPasso3Desc);
            this._pnlPasso3.Controls.Add(this._lblPasso3Tit);
            this._pnlPasso3.Location = new System.Drawing.Point(28, 366);
            this._pnlPasso3.Name = "_pnlPasso3";
            this._pnlPasso3.Size = new System.Drawing.Size(404, 92);
            this._pnlPasso3.TabIndex = 5;
            // 
            // _lblPasso3Desc
            // 
            this._lblPasso3Desc.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this._lblPasso3Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblPasso3Desc.Location = new System.Drawing.Point(54, 36);
            this._lblPasso3Desc.Name = "_lblPasso3Desc";
            this._lblPasso3Desc.Size = new System.Drawing.Size(338, 46);
            this._lblPasso3Desc.TabIndex = 1;
            this._lblPasso3Desc.Text = "Na lista de boletins digitalizados, confirme se estão «Pendentes» ou «✔ Capturado" +
    "s» para evitar duplicações.";
            // 
            // _lblPasso3Tit
            // 
            this._lblPasso3Tit.AutoEllipsis = true;
            this._lblPasso3Tit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblPasso3Tit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblPasso3Tit.Location = new System.Drawing.Point(54, 14);
            this._lblPasso3Tit.Name = "_lblPasso3Tit";
            this._lblPasso3Tit.Size = new System.Drawing.Size(338, 20);
            this._lblPasso3Tit.TabIndex = 0;
            this._lblPasso3Tit.Text = "Verifique o estado dos boletins";
            // 
            // _pnlPasso2
            // 
            this._pnlPasso2.BackColor = System.Drawing.Color.White;
            this._pnlPasso2.Controls.Add(this._lblPasso2Desc);
            this._pnlPasso2.Controls.Add(this._lblPasso2Tit);
            this._pnlPasso2.Location = new System.Drawing.Point(448, 260);
            this._pnlPasso2.Name = "_pnlPasso2";
            this._pnlPasso2.Size = new System.Drawing.Size(404, 92);
            this._pnlPasso2.TabIndex = 4;
            // 
            // _lblPasso2Desc
            // 
            this._lblPasso2Desc.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this._lblPasso2Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblPasso2Desc.Location = new System.Drawing.Point(54, 36);
            this._lblPasso2Desc.Name = "_lblPasso2Desc";
            this._lblPasso2Desc.Size = new System.Drawing.Size(338, 46);
            this._lblPasso2Desc.TabIndex = 1;
            this._lblPasso2Desc.Text = "Para aceder a módulos protegidos, poderá ser solicitada a confirmação da sua pala" +
    "vra-passe local.";
            // 
            // _lblPasso2Tit
            // 
            this._lblPasso2Tit.AutoEllipsis = true;
            this._lblPasso2Tit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblPasso2Tit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblPasso2Tit.Location = new System.Drawing.Point(54, 14);
            this._lblPasso2Tit.Name = "_lblPasso2Tit";
            this._lblPasso2Tit.Size = new System.Drawing.Size(338, 20);
            this._lblPasso2Tit.TabIndex = 0;
            this._lblPasso2Tit.Text = "Confirme a autenticação";
            // 
            // _pnlPasso1
            // 
            this._pnlPasso1.BackColor = System.Drawing.Color.White;
            this._pnlPasso1.Controls.Add(this._lblPasso1Desc);
            this._pnlPasso1.Controls.Add(this._lblPasso1Tit);
            this._pnlPasso1.Location = new System.Drawing.Point(28, 260);
            this._pnlPasso1.Name = "_pnlPasso1";
            this._pnlPasso1.Size = new System.Drawing.Size(404, 92);
            this._pnlPasso1.TabIndex = 3;
            // 
            // _lblPasso1Desc
            // 
            this._lblPasso1Desc.Font = new System.Drawing.Font("Segoe UI", 8.4F);
            this._lblPasso1Desc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblPasso1Desc.Location = new System.Drawing.Point(54, 36);
            this._lblPasso1Desc.Name = "_lblPasso1Desc";
            this._lblPasso1Desc.Size = new System.Drawing.Size(338, 46);
            this._lblPasso1Desc.TabIndex = 1;
            this._lblPasso1Desc.Text = "Use o menu lateral à esquerda para aceder à Digitalização, Captura de Boletim, Aq" +
    "uisição ao Vivo ou Perícia.";
            // 
            // _lblPasso1Tit
            // 
            this._lblPasso1Tit.AutoEllipsis = true;
            this._lblPasso1Tit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.6F, System.Drawing.FontStyle.Bold);
            this._lblPasso1Tit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblPasso1Tit.Location = new System.Drawing.Point(54, 14);
            this._lblPasso1Tit.Name = "_lblPasso1Tit";
            this._lblPasso1Tit.Size = new System.Drawing.Size(338, 20);
            this._lblPasso1Tit.TabIndex = 0;
            this._lblPasso1Tit.Text = "Selecione um módulo";
            // 
            // _lblInstrucoesSub
            // 
            this._lblInstrucoesSub.AutoSize = true;
            this._lblInstrucoesSub.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this._lblInstrucoesSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblInstrucoesSub.Location = new System.Drawing.Point(30, 232);
            this._lblInstrucoesSub.Name = "_lblInstrucoesSub";
            this._lblInstrucoesSub.Size = new System.Drawing.Size(447, 15);
            this._lblInstrucoesSub.TabIndex = 2;
            this._lblInstrucoesSub.Text = "Siga os passos abaixo para trabalhar de forma rápida e segura no ambiente desktop" +
    ".";
            // 
            // _lblInstrucoesTit
            // 
            this._lblInstrucoesTit.AutoSize = true;
            this._lblInstrucoesTit.Font = new System.Drawing.Font("Segoe UI Semibold", 11.2F, System.Drawing.FontStyle.Bold);
            this._lblInstrucoesTit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblInstrucoesTit.Location = new System.Drawing.Point(30, 210);
            this._lblInstrucoesTit.Name = "_lblInstrucoesTit";
            this._lblInstrucoesTit.Size = new System.Drawing.Size(241, 20);
            this._lblInstrucoesTit.TabIndex = 1;
            this._lblInstrucoesTit.Text = "Como começar a utilizar o sistema";
            // 
            // _pnlHero
            // 
            this._pnlHero.BackColor = System.Drawing.Color.White;
            this._pnlHero.Controls.Add(this._pnlUserBadge);
            this._pnlHero.Controls.Add(this._lblNomeCompletoSistema);
            this._pnlHero.Controls.Add(this._lblSistema);
            this._pnlHero.Controls.Add(this._lblSaudacao);
            this._pnlHero.Controls.Add(this._picLogo);
            this._pnlHero.Location = new System.Drawing.Point(28, 18);
            this._pnlHero.Name = "_pnlHero";
            this._pnlHero.Size = new System.Drawing.Size(824, 174);
            this._pnlHero.TabIndex = 0;
            // 
            // _pnlUserBadge
            // 
            this._pnlUserBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(243)))), ((int)(((byte)(224)))));
            this._pnlUserBadge.Controls.Add(this._lblPerfilBadge);
            this._pnlUserBadge.Controls.Add(this._lblUsuario);
            this._pnlUserBadge.Location = new System.Drawing.Point(176, 115);
            this._pnlUserBadge.Name = "_pnlUserBadge";
            this._pnlUserBadge.Size = new System.Drawing.Size(624, 38);
            this._pnlUserBadge.TabIndex = 4;
            // 
            // _lblPerfilBadge
            // 
            this._lblPerfilBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblPerfilBadge.AutoSize = true;
            this._lblPerfilBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._lblPerfilBadge.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblPerfilBadge.ForeColor = System.Drawing.Color.White;
            this._lblPerfilBadge.Location = new System.Drawing.Point(536, 7);
            this._lblPerfilBadge.Name = "_lblPerfilBadge";
            this._lblPerfilBadge.Padding = new System.Windows.Forms.Padding(10, 3, 10, 3);
            this._lblPerfilBadge.Size = new System.Drawing.Size(77, 21);
            this._lblPerfilBadge.TabIndex = 1;
            this._lblPerfilBadge.Text = "Operador";
            // 
            // _lblUsuario
            // 
            this._lblUsuario.AutoSize = true;
            this._lblUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this._lblUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblUsuario.Location = new System.Drawing.Point(12, 9);
            this._lblUsuario.Name = "_lblUsuario";
            this._lblUsuario.Size = new System.Drawing.Size(99, 19);
            this._lblUsuario.TabIndex = 0;
            this._lblUsuario.Text = "👤  Utilizador";
            // 
            // _lblNomeCompletoSistema
            // 
            this._lblNomeCompletoSistema.AutoSize = true;
            this._lblNomeCompletoSistema.Font = new System.Drawing.Font("Segoe UI", 10.2F);
            this._lblNomeCompletoSistema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblNomeCompletoSistema.Location = new System.Drawing.Point(176, 84);
            this._lblNomeCompletoSistema.Name = "_lblNomeCompletoSistema";
            this._lblNomeCompletoSistema.Size = new System.Drawing.Size(235, 19);
            this._lblNomeCompletoSistema.TabIndex = 3;
            this._lblNomeCompletoSistema.Text = "Sistema Biométrico Nacional Criminal";
            // 
            // _lblSistema
            // 
            this._lblSistema.AutoSize = true;
            this._lblSistema.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this._lblSistema.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(15)))), ((int)(((byte)(11)))));
            this._lblSistema.Location = new System.Drawing.Point(172, 40);
            this._lblSistema.Name = "_lblSistema";
            this._lblSistema.Size = new System.Drawing.Size(367, 45);
            this._lblSistema.TabIndex = 2;
            this._lblSistema.Text = "Bem-vindo ao SIBINAC";
            // 
            // _lblSaudacao
            // 
            this._lblSaudacao.AutoSize = true;
            this._lblSaudacao.Font = new System.Drawing.Font("Segoe UI Semibold", 8.2F, System.Drawing.FontStyle.Bold);
            this._lblSaudacao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this._lblSaudacao.Location = new System.Drawing.Point(176, 22);
            this._lblSaudacao.Name = "_lblSaudacao";
            this._lblSaudacao.Size = new System.Drawing.Size(204, 13);
            this._lblSaudacao.TabIndex = 1;
            this._lblSaudacao.Text = "BOM DIA  •  LOGIN WEB CONFIRMADO";
            // 
            // _picLogo
            // 
            this._picLogo.BackColor = System.Drawing.Color.Transparent;
            this._picLogo.Location = new System.Drawing.Point(24, 20);
            this._picLogo.Name = "_picLogo";
            this._picLogo.Size = new System.Drawing.Size(134, 134);
            this._picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picLogo.TabIndex = 0;
            this._picLogo.TabStop = false;
            // 
            // FormBemVindo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(881, 612);
            this.Controls.Add(this._pnlCorpo);
            this.Controls.Add(this._pnlTopo);
            this.Controls.Add(this._pnlRodape);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "FormBemVindo";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SIBINAC — Bem-vindo";
            this._pnlTopo.ResumeLayout(false);
            this._pnlTopo.PerformLayout();
            this._pnlRodape.ResumeLayout(false);
            this._pnlRodape.PerformLayout();
            this._pnlCorpo.ResumeLayout(false);
            this._pnlCorpo.PerformLayout();
            this._pnlPasso4.ResumeLayout(false);
            this._pnlPasso3.ResumeLayout(false);
            this._pnlPasso2.ResumeLayout(false);
            this._pnlPasso1.ResumeLayout(false);
            this._pnlHero.ResumeLayout(false);
            this._pnlHero.PerformLayout();
            this._pnlUserBadge.ResumeLayout(false);
            this._pnlUserBadge.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
