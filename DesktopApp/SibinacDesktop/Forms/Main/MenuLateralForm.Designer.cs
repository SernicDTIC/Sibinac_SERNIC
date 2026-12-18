namespace SibinacDesktop.Forms.Main
{
    partial class MenuLateralForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuLateralForm));
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.menuFlowlayout = new System.Windows.Forms.FlowLayoutPanel();
            this.btnOptPaginaPrincipal = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnOptManutencaoDados = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnOptVisualizadorCentral = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnOptPreferenciasUsuario = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnSair = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.lblBadgeSync = new System.Windows.Forms.Label();
            this.lblEstadoSessao = new System.Windows.Forms.Label();
            this.lblUtilizador = new System.Windows.Forms.Label();
            this.pnlCategorias = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCatGerenciador = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnCatLatente = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnCatPessoa = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.btnCatAoVivo = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
            this.pnlSidebar.SuspendLayout();
            this.menuFlowlayout.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.pnlCategorias.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.pnlSidebar.Controls.Add(this.menuFlowlayout);
            this.pnlSidebar.Controls.Add(this.pnlRodape);
            this.pnlSidebar.Controls.Add(this.pnlCategorias);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(154, 812);
            this.pnlSidebar.TabIndex = 0;
            // 
            // menuFlowlayout
            // 
            this.menuFlowlayout.AutoScroll = true;
            this.menuFlowlayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.menuFlowlayout.Controls.Add(this.btnOptPaginaPrincipal);
            this.menuFlowlayout.Controls.Add(this.btnOptManutencaoDados);
            this.menuFlowlayout.Controls.Add(this.btnOptVisualizadorCentral);
            this.menuFlowlayout.Controls.Add(this.btnOptPreferenciasUsuario);
            this.menuFlowlayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.menuFlowlayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.menuFlowlayout.Location = new System.Drawing.Point(0, 118);
            this.menuFlowlayout.Name = "menuFlowlayout";
            this.menuFlowlayout.Padding = new System.Windows.Forms.Padding(6);
            this.menuFlowlayout.Size = new System.Drawing.Size(154, 624);
            this.menuFlowlayout.TabIndex = 1;
            this.menuFlowlayout.WrapContents = false;
            // 
            // btnOptPaginaPrincipal
            // 
            this.btnOptPaginaPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnOptPaginaPrincipal.BadgeAtivo = false;
            this.btnOptPaginaPrincipal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOptPaginaPrincipal.FlatAppearance.BorderSize = 0;
            this.btnOptPaginaPrincipal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnOptPaginaPrincipal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOptPaginaPrincipal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnOptPaginaPrincipal.ForeColor = System.Drawing.Color.White;
            this.btnOptPaginaPrincipal.Icone = "";
            this.btnOptPaginaPrincipal.Location = new System.Drawing.Point(6, 10);
            this.btnOptPaginaPrincipal.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnOptPaginaPrincipal.Name = "btnOptPaginaPrincipal";
            this.btnOptPaginaPrincipal.Size = new System.Drawing.Size(114, 92);
            this.btnOptPaginaPrincipal.TabIndex = 0;
            this.btnOptPaginaPrincipal.Text = "Página\r\nPrincipal";
            this.btnOptPaginaPrincipal.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOptPaginaPrincipal.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
            this.btnOptPaginaPrincipal.UseVisualStyleBackColor = false;
            this.btnOptPaginaPrincipal.Click += new System.EventHandler(this.BtnOpcao_Click);
            // 
            // btnOptManutencaoDados
            // 
            this.btnOptManutencaoDados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnOptManutencaoDados.BadgeAtivo = false;
            this.btnOptManutencaoDados.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOptManutencaoDados.FlatAppearance.BorderSize = 0;
            this.btnOptManutencaoDados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnOptManutencaoDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOptManutencaoDados.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnOptManutencaoDados.ForeColor = System.Drawing.Color.White;
            this.btnOptManutencaoDados.Icone = "";
            this.btnOptManutencaoDados.Location = new System.Drawing.Point(6, 110);
            this.btnOptManutencaoDados.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnOptManutencaoDados.Name = "btnOptManutencaoDados";
            this.btnOptManutencaoDados.Size = new System.Drawing.Size(114, 92);
            this.btnOptManutencaoDados.TabIndex = 1;
            this.btnOptManutencaoDados.Text = "Manutenção\r\nde Dados";
            this.btnOptManutencaoDados.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOptManutencaoDados.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
            this.btnOptManutencaoDados.UseVisualStyleBackColor = false;
            this.btnOptManutencaoDados.Click += new System.EventHandler(this.BtnOpcao_Click);
            // 
            // btnOptVisualizadorCentral
            // 
            this.btnOptVisualizadorCentral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnOptVisualizadorCentral.BadgeAtivo = false;
            this.btnOptVisualizadorCentral.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOptVisualizadorCentral.FlatAppearance.BorderSize = 0;
            this.btnOptVisualizadorCentral.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnOptVisualizadorCentral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOptVisualizadorCentral.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnOptVisualizadorCentral.ForeColor = System.Drawing.Color.White;
            this.btnOptVisualizadorCentral.Icone = "";
            this.btnOptVisualizadorCentral.Location = new System.Drawing.Point(6, 210);
            this.btnOptVisualizadorCentral.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnOptVisualizadorCentral.Name = "btnOptVisualizadorCentral";
            this.btnOptVisualizadorCentral.Size = new System.Drawing.Size(114, 92);
            this.btnOptVisualizadorCentral.TabIndex = 2;
            this.btnOptVisualizadorCentral.Text = "Visualizador\r\nCentral";
            this.btnOptVisualizadorCentral.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOptVisualizadorCentral.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
            this.btnOptVisualizadorCentral.UseVisualStyleBackColor = false;
            this.btnOptVisualizadorCentral.Click += new System.EventHandler(this.BtnOpcao_Click);
            // 
            // btnOptPreferenciasUsuario
            // 
            this.btnOptPreferenciasUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.btnOptPreferenciasUsuario.BadgeAtivo = false;
            this.btnOptPreferenciasUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnOptPreferenciasUsuario.FlatAppearance.BorderSize = 0;
            this.btnOptPreferenciasUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnOptPreferenciasUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOptPreferenciasUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnOptPreferenciasUsuario.ForeColor = System.Drawing.Color.White;
            this.btnOptPreferenciasUsuario.Icone = "";
            this.btnOptPreferenciasUsuario.Location = new System.Drawing.Point(6, 310);
            this.btnOptPreferenciasUsuario.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.btnOptPreferenciasUsuario.Name = "btnOptPreferenciasUsuario";
            this.btnOptPreferenciasUsuario.Size = new System.Drawing.Size(114, 92);
            this.btnOptPreferenciasUsuario.TabIndex = 3;
            this.btnOptPreferenciasUsuario.Text = "Preferências\r\ndo Usuário";
            this.btnOptPreferenciasUsuario.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btnOptPreferenciasUsuario.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
            this.btnOptPreferenciasUsuario.UseVisualStyleBackColor = false;
            this.btnOptPreferenciasUsuario.Click += new System.EventHandler(this.BtnOpcao_Click);
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(24)))), ((int)(((byte)(42)))));
            this.pnlRodape.Controls.Add(this.btnSair);
            this.pnlRodape.Controls.Add(this.lblBadgeSync);
            this.pnlRodape.Controls.Add(this.lblEstadoSessao);
            this.pnlRodape.Controls.Add(this.lblUtilizador);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 714);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.pnlRodape.Size = new System.Drawing.Size(154, 98);
            this.pnlRodape.TabIndex = 2;
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.btnSair.BadgeAtivo = false;
            this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSair.FlatAppearance.BorderSize = 0;
            this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSair.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnSair.ForeColor = System.Drawing.Color.White;
            this.btnSair.Icone = "";
            this.btnSair.Location = new System.Drawing.Point(6, 63);
            this.btnSair.Name = "btnSair";
            this.btnSair.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.btnSair.Size = new System.Drawing.Size(120, 26);
            this.btnSair.TabIndex = 3;
            this.btnSair.Text = "Sair";
            this.btnSair.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Sair;
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // lblBadgeSync
            // 
            this.lblBadgeSync.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.lblBadgeSync.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblBadgeSync.Font = new System.Drawing.Font("Segoe UI Semibold", 7.25F, System.Drawing.FontStyle.Bold);
            this.lblBadgeSync.ForeColor = System.Drawing.Color.White;
            this.lblBadgeSync.Location = new System.Drawing.Point(6, 37);
            this.lblBadgeSync.Name = "lblBadgeSync";
            this.lblBadgeSync.Size = new System.Drawing.Size(120, 20);
            this.lblBadgeSync.TabIndex = 2;
            this.lblBadgeSync.Text = "● Online";
            this.lblBadgeSync.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblEstadoSessao
            // 
            this.lblEstadoSessao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblEstadoSessao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(229)))), ((int)(((byte)(235)))));
            this.lblEstadoSessao.Location = new System.Drawing.Point(6, 19);
            this.lblEstadoSessao.Name = "lblEstadoSessao";
            this.lblEstadoSessao.Size = new System.Drawing.Size(120, 14);
            this.lblEstadoSessao.TabIndex = 1;
            this.lblEstadoSessao.Text = "Sem sessão web";
            this.lblEstadoSessao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblUtilizador
            // 
            this.lblUtilizador.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblUtilizador.ForeColor = System.Drawing.Color.White;
            this.lblUtilizador.Location = new System.Drawing.Point(6, 4);
            this.lblUtilizador.Name = "lblUtilizador";
            this.lblUtilizador.Size = new System.Drawing.Size(120, 15);
            this.lblUtilizador.TabIndex = 0;
            this.lblUtilizador.Text = "Visitante";
            this.lblUtilizador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlCategorias
            // 
            this.pnlCategorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
            this.pnlCategorias.Controls.Add(this.btnCatGerenciador);
            this.pnlCategorias.Controls.Add(this.btnCatLatente);
            this.pnlCategorias.Controls.Add(this.btnCatPessoa);
            this.pnlCategorias.Controls.Add(this.btnCatAoVivo);
            this.pnlCategorias.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCategorias.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnlCategorias.Location = new System.Drawing.Point(0, 0);
            this.pnlCategorias.Name = "pnlCategorias";
            this.pnlCategorias.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.pnlCategorias.Size = new System.Drawing.Size(154, 118);
            this.pnlCategorias.TabIndex = 0;
            this.pnlCategorias.WrapContents = false;
            // 
            // btnCatGerenciador
            // 
            this.btnCatGerenciador.BackColor = System.Drawing.Color.White;
            this.btnCatGerenciador.BadgeAtivo = false;
            this.btnCatGerenciador.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatGerenciador.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCatGerenciador.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.btnCatGerenciador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatGerenciador.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCatGerenciador.ForeColor = System.Drawing.Color.Black;
            this.btnCatGerenciador.Icone = "";
            this.btnCatGerenciador.Location = new System.Drawing.Point(4, 4);
            this.btnCatGerenciador.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnCatGerenciador.Name = "btnCatGerenciador";
            this.btnCatGerenciador.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCatGerenciador.Size = new System.Drawing.Size(124, 26);
            this.btnCatGerenciador.TabIndex = 0;
            this.btnCatGerenciador.Tag = "Gerenciador";
            this.btnCatGerenciador.Text = "Gerenciador";
            this.btnCatGerenciador.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
            this.btnCatGerenciador.UseVisualStyleBackColor = false;
            this.btnCatGerenciador.Click += new System.EventHandler(this.BtnCategoria_Click);
            // 
            // btnCatLatente
            // 
            this.btnCatLatente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
            this.btnCatLatente.BadgeAtivo = false;
            this.btnCatLatente.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatLatente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCatLatente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.btnCatLatente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatLatente.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCatLatente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatLatente.Icone = "";
            this.btnCatLatente.Location = new System.Drawing.Point(4, 32);
            this.btnCatLatente.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnCatLatente.Name = "btnCatLatente";
            this.btnCatLatente.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCatLatente.Size = new System.Drawing.Size(124, 26);
            this.btnCatLatente.TabIndex = 1;
            this.btnCatLatente.Tag = "Latente";
            this.btnCatLatente.Text = "Latente";
            this.btnCatLatente.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
            this.btnCatLatente.UseVisualStyleBackColor = false;
            this.btnCatLatente.Click += new System.EventHandler(this.BtnCategoria_Click);
            // 
            // btnCatPessoa
            // 
            this.btnCatPessoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
            this.btnCatPessoa.BadgeAtivo = false;
            this.btnCatPessoa.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatPessoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCatPessoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.btnCatPessoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatPessoa.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCatPessoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatPessoa.Icone = "";
            this.btnCatPessoa.Location = new System.Drawing.Point(4, 60);
            this.btnCatPessoa.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnCatPessoa.Name = "btnCatPessoa";
            this.btnCatPessoa.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCatPessoa.Size = new System.Drawing.Size(124, 26);
            this.btnCatPessoa.TabIndex = 2;
            this.btnCatPessoa.Tag = "Pessoa";
            this.btnCatPessoa.Text = "Pessoa";
            this.btnCatPessoa.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
            this.btnCatPessoa.UseVisualStyleBackColor = false;
            this.btnCatPessoa.Click += new System.EventHandler(this.BtnCategoria_Click);
            //
            // btnCatAoVivo
            //
            this.btnCatAoVivo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
            this.btnCatAoVivo.BadgeAtivo = false;
            this.btnCatAoVivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatAoVivo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCatAoVivo.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
            this.btnCatAoVivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatAoVivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnCatAoVivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnCatAoVivo.Icone = "";
            this.btnCatAoVivo.Location = new System.Drawing.Point(4, 88);
            this.btnCatAoVivo.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
            this.btnCatAoVivo.Name = "btnCatAoVivo";
            this.btnCatAoVivo.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnCatAoVivo.Size = new System.Drawing.Size(124, 26);
            this.btnCatAoVivo.TabIndex = 3;
            this.btnCatAoVivo.Tag = "Ao Vivo";
            this.btnCatAoVivo.Text = "Ao Vivo";
            this.btnCatAoVivo.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
            this.btnCatAoVivo.UseVisualStyleBackColor = false;
            this.btnCatAoVivo.Click += new System.EventHandler(this.BtnCategoria_Click);
            // 
            // MenuLateralForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
            this.ClientSize = new System.Drawing.Size(154, 812);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(170, 2000);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(170, 400);
            this.Name = "MenuLateralForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SIBINAC";
            this.Load += new System.EventHandler(this.MenuLateralForm_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.menuFlowlayout.ResumeLayout(false);
            this.pnlRodape.ResumeLayout(false);
            this.pnlCategorias.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

    }
}