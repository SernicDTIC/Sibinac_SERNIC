namespace SibinacDesktop.Forms.Gerenciador.PreferenciasUsuario
{
    partial class FormPreferenciasUsuario
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpEstacao;
        private System.Windows.Forms.Label lblNomeEstacao;
        private System.Windows.Forms.TextBox txtNomeEstacao;
        private System.Windows.Forms.Label lblDpi;
        private System.Windows.Forms.ComboBox cboDpi;
        private System.Windows.Forms.Label lblSyncIntervalo;
        private System.Windows.Forms.NumericUpDown numSyncIntervalo;
        private System.Windows.Forms.CheckBox chkNotificacoes;
        private System.Windows.Forms.CheckBox chkConfirmarSaida;
        private System.Windows.Forms.CheckBox chkIniciarSyncAuto;
        private System.Windows.Forms.Panel pnlBotoes;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnRestaurar;
        private System.Windows.Forms.Label lblGuardado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpEstacao = new System.Windows.Forms.GroupBox();
            this.lblNomeEstacao = new System.Windows.Forms.Label();
            this.txtNomeEstacao = new System.Windows.Forms.TextBox();
            this.lblDpi = new System.Windows.Forms.Label();
            this.cboDpi = new System.Windows.Forms.ComboBox();
            this.lblSyncIntervalo = new System.Windows.Forms.Label();
            this.numSyncIntervalo = new System.Windows.Forms.NumericUpDown();
            this.chkNotificacoes = new System.Windows.Forms.CheckBox();
            this.chkConfirmarSaida = new System.Windows.Forms.CheckBox();
            this.chkIniciarSyncAuto = new System.Windows.Forms.CheckBox();
            this.pnlBotoes = new System.Windows.Forms.Panel();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnRestaurar = new System.Windows.Forms.Button();
            this.lblGuardado = new System.Windows.Forms.Label();
            this.pnlTopo.SuspendLayout();
            this.grpEstacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSyncIntervalo)).BeginInit();
            this.pnlBotoes.SuspendLayout();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE713";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Gerenciador — Preferências do Usuário";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Configurações locais da estação de trabalho e sincronização offline";

            this.grpEstacao.BackColor = System.Drawing.Color.White;
            this.grpEstacao.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpEstacao.ForeColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.grpEstacao.Location = new System.Drawing.Point(24, 98);
            this.grpEstacao.Size = new System.Drawing.Size(640, 320);
            this.grpEstacao.Text = "Parâmetros da Estação e Operação";
            this.grpEstacao.Controls.Add(this.lblNomeEstacao);
            this.grpEstacao.Controls.Add(this.txtNomeEstacao);
            this.grpEstacao.Controls.Add(this.lblDpi);
            this.grpEstacao.Controls.Add(this.cboDpi);
            this.grpEstacao.Controls.Add(this.lblSyncIntervalo);
            this.grpEstacao.Controls.Add(this.numSyncIntervalo);
            this.grpEstacao.Controls.Add(this.chkNotificacoes);
            this.grpEstacao.Controls.Add(this.chkConfirmarSaida);
            this.grpEstacao.Controls.Add(this.chkIniciarSyncAuto);

            this.lblNomeEstacao.AutoSize = true;
            this.lblNomeEstacao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblNomeEstacao.Location = new System.Drawing.Point(24, 42);
            this.lblNomeEstacao.Text = "Nome da estação de trabalho:";
            this.txtNomeEstacao.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtNomeEstacao.Location = new System.Drawing.Point(24, 66);
            this.txtNomeEstacao.Size = new System.Drawing.Size(360, 25);

            this.lblDpi.AutoSize = true;
            this.lblDpi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDpi.Location = new System.Drawing.Point(24, 108);
            this.lblDpi.Text = "Resolução padrão do scanner (DPI):";
            this.cboDpi.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboDpi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cboDpi.Items.AddRange(new object[] { "300", "500", "600", "1000" });
            this.cboDpi.Location = new System.Drawing.Point(24, 132);
            this.cboDpi.Size = new System.Drawing.Size(160, 24);

            this.lblSyncIntervalo.AutoSize = true;
            this.lblSyncIntervalo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSyncIntervalo.Location = new System.Drawing.Point(224, 108);
            this.lblSyncIntervalo.Text = "Intervalo de sincronização offline (segundos):";
            this.numSyncIntervalo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numSyncIntervalo.Location = new System.Drawing.Point(224, 132);
            this.numSyncIntervalo.Minimum = 10;
            this.numSyncIntervalo.Maximum = 600;
            this.numSyncIntervalo.Value = 30;
            this.numSyncIntervalo.Size = new System.Drawing.Size(120, 25);

            this.chkNotificacoes.AutoSize = true;
            this.chkNotificacoes.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkNotificacoes.Location = new System.Drawing.Point(24, 184);
            this.chkNotificacoes.Text = "Mostrar avisos de estado de rede e sincronização";

            this.chkConfirmarSaida.AutoSize = true;
            this.chkConfirmarSaida.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkConfirmarSaida.Location = new System.Drawing.Point(24, 218);
            this.chkConfirmarSaida.Text = "Solicitar confirmação ao encerrar módulos";

            this.chkIniciarSyncAuto.AutoSize = true;
            this.chkIniciarSyncAuto.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkIniciarSyncAuto.Location = new System.Drawing.Point(24, 252);
            this.chkIniciarSyncAuto.Text = "Iniciar sincronização automática ao autenticar";

            this.pnlBotoes.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotoes.Height = 62;
            this.pnlBotoes.BackColor = System.Drawing.Color.FromArgb(255, 248, 235);
            this.pnlBotoes.Controls.Add(this.btnGuardar);
            this.pnlBotoes.Controls.Add(this.btnRestaurar);
            this.pnlBotoes.Controls.Add(this.lblGuardado);

            this.btnGuardar.BackColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.btnGuardar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuardar.FlatAppearance.BorderSize = 0;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(24, 13);
            this.btnGuardar.Size = new System.Drawing.Size(175, 36);
            this.btnGuardar.Text = "Guardar Preferências";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);

            this.btnRestaurar.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnRestaurar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRestaurar.FlatAppearance.BorderSize = 0;
            this.btnRestaurar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestaurar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRestaurar.ForeColor = System.Drawing.Color.White;
            this.btnRestaurar.Location = new System.Drawing.Point(210, 13);
            this.btnRestaurar.Size = new System.Drawing.Size(175, 36);
            this.btnRestaurar.Text = "Restaurar Padrões";
            this.btnRestaurar.UseVisualStyleBackColor = false;
            this.btnRestaurar.Click += new System.EventHandler(this.btnRestaurar_Click);

            this.lblGuardado.AutoSize = true;
            this.lblGuardado.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblGuardado.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblGuardado.Location = new System.Drawing.Point(404, 22);
            this.lblGuardado.Text = "";

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpEstacao);
            this.Controls.Add(this.pnlBotoes);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPreferenciasUsuario";
            this.Text = "SIBINAC — Gerenciador | Preferências do Usuário";
            this.Load += new System.EventHandler(this.FormPreferenciasUsuario_Load);

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.grpEstacao.ResumeLayout(false);
            this.grpEstacao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSyncIntervalo)).EndInit();
            this.pnlBotoes.ResumeLayout(false);
            this.pnlBotoes.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
