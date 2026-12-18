namespace SIBINAC.Pericia
{
    partial class DetalhesTransacaoForm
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

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetalhesTransacaoForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblBadgeDb = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTituloDetalhes = new System.Windows.Forms.Label();
            this.pnlFileteOuro = new System.Windows.Forms.Panel();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.lblResultados = new System.Windows.Forms.Label();
            this.btnAnterior = new System.Windows.Forms.Button();
            this.btnProximo = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlIdentificacao = new System.Windows.Forms.Panel();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblWfoId = new System.Windows.Forms.Label();
            this.txtWfoId = new System.Windows.Forms.TextBox();
            this.lblStateId = new System.Windows.Forms.Label();
            this.txtStateId = new System.Windows.Forms.TextBox();
            this.lblWorkflowId = new System.Windows.Forms.Label();
            this.txtWorkflowId = new System.Windows.Forms.TextBox();
            this.lblPersonId = new System.Windows.Forms.Label();
            this.txtPersonId = new System.Windows.Forms.TextBox();
            this.lblIncidentId = new System.Windows.Forms.Label();
            this.txtIncidentId = new System.Windows.Forms.TextBox();
            this.lblDigitalJusticeId = new System.Windows.Forms.Label();
            this.txtDigitalJusticeId = new System.Windows.Forms.TextBox();
            this.tabDetalhes = new System.Windows.Forms.TabControl();
            this.tabTransactionDetails = new System.Windows.Forms.TabPage();
            this.dgvDetalhesTransacao = new System.Windows.Forms.DataGridView();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.menuContextoTabela = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.mnuCopiarValor = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCopiarLinha = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuCopiarTudo = new System.Windows.Forms.ToolStripMenuItem();
            this.tabWorkflowHistory = new System.Windows.Forms.TabPage();
            this.dgvWorkflowHistory = new System.Windows.Forms.DataGridView();
            this.colOrigem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestino = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOperador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colServidor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTempos = new System.Windows.Forms.Panel();
            this.lblTempoTotal = new System.Windows.Forms.Label();
            this.txtTotalElapsed = new System.Windows.Forms.TextBox();
            this.lblTempoAtivo = new System.Windows.Forms.Label();
            this.txtActiveTime = new System.Windows.Forms.TextBox();
            this.lblTempoInativo = new System.Windows.Forms.Label();
            this.txtIdleTime = new System.Windows.Forms.TextBox();
            this.lblTempoEstadoAtual = new System.Windows.Forms.Label();
            this.txtElapsedCurrentState = new System.Windows.Forms.TextBox();
            this.dicasFerramenta = new System.Windows.Forms.ToolTip(this.components);
            this.pnlTopo.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.pnlIdentificacao.SuspendLayout();
            this.tabDetalhes.SuspendLayout();
            this.tabTransactionDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalhesTransacao)).BeginInit();
            this.menuContextoTabela.SuspendLayout();
            this.tabWorkflowHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkflowHistory)).BeginInit();
            this.pnlTempos.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblBadgeDb);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblTituloDetalhes);
            this.pnlTopo.Controls.Add(this.pnlFileteOuro);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(860, 56);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblBadgeDb
            // 
            this.lblBadgeDb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadgeDb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.lblBadgeDb.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadgeDb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblBadgeDb.Location = new System.Drawing.Point(710, 15);
            this.lblBadgeDb.Name = "lblBadgeDb";
            this.lblBadgeDb.Size = new System.Drawing.Size(134, 24);
            this.lblBadgeDb.TabIndex = 3;
            this.lblBadgeDb.Text = "SQLite • Verificado";
            this.lblBadgeDb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(218)))), ((int)(((byte)(200)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(262, 13);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "SERNIC • SIBINAC — Metadados e Rastreabilidade";
            // 
            // lblTituloDetalhes
            // 
            this.lblTituloDetalhes.AutoSize = true;
            this.lblTituloDetalhes.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTituloDetalhes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTituloDetalhes.Location = new System.Drawing.Point(16, 9);
            this.lblTituloDetalhes.Name = "lblTituloDetalhes";
            this.lblTituloDetalhes.Size = new System.Drawing.Size(180, 21);
            this.lblTituloDetalhes.TabIndex = 1;
            this.lblTituloDetalhes.Text = "Detalhes da Transação";
            // 
            // pnlFileteOuro
            // 
            this.pnlFileteOuro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.pnlFileteOuro.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFileteOuro.Location = new System.Drawing.Point(0, 53);
            this.pnlFileteOuro.Name = "pnlFileteOuro";
            this.pnlFileteOuro.Size = new System.Drawing.Size(860, 3);
            this.pnlFileteOuro.TabIndex = 0;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlRodape.Controls.Add(this.txtPesquisa);
            this.pnlRodape.Controls.Add(this.lblResultados);
            this.pnlRodape.Controls.Add(this.btnAnterior);
            this.pnlRodape.Controls.Add(this.btnProximo);
            this.pnlRodape.Controls.Add(this.btnCopiar);
            this.pnlRodape.Controls.Add(this.btnOk);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 492);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(860, 48);
            this.pnlRodape.TabIndex = 3;
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPesquisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPesquisa.Font = new System.Drawing.Font("Segoe UI", 9.25F);
            this.txtPesquisa.ForeColor = System.Drawing.Color.Gray;
            this.txtPesquisa.Location = new System.Drawing.Point(16, 12);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new System.Drawing.Size(514, 24);
            this.txtPesquisa.TabIndex = 0;
            this.txtPesquisa.Text = "Introduzir texto de pesquisa...";
            this.txtPesquisa.TextChanged += new System.EventHandler(this.txtPesquisa_TextChanged);
            this.txtPesquisa.Enter += new System.EventHandler(this.txtPesquisa_Enter);
            this.txtPesquisa.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPesquisa_KeyDown);
            this.txtPesquisa.Leave += new System.EventHandler(this.txtPesquisa_Leave);
            // 
            // lblResultados
            // 
            this.lblResultados.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResultados.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblResultados.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblResultados.Location = new System.Drawing.Point(536, 12);
            this.lblResultados.Name = "lblResultados";
            this.lblResultados.Size = new System.Drawing.Size(66, 24);
            this.lblResultados.TabIndex = 1;
            this.lblResultados.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnAnterior
            // 
            this.btnAnterior.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAnterior.BackColor = System.Drawing.Color.White;
            this.btnAnterior.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnterior.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAnterior.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAnterior.Location = new System.Drawing.Point(608, 10);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Size = new System.Drawing.Size(34, 28);
            this.btnAnterior.TabIndex = 2;
            this.btnAnterior.Text = "▲";
            this.dicasFerramenta.SetToolTip(this.btnAnterior, "Correspondência anterior (Shift+Enter)");
            this.btnAnterior.UseVisualStyleBackColor = false;
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // btnProximo
            // 
            this.btnProximo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnProximo.BackColor = System.Drawing.Color.White;
            this.btnProximo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnProximo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProximo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnProximo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnProximo.Location = new System.Drawing.Point(646, 10);
            this.btnProximo.Name = "btnProximo";
            this.btnProximo.Size = new System.Drawing.Size(34, 28);
            this.btnProximo.TabIndex = 3;
            this.btnProximo.Text = "▼";
            this.dicasFerramenta.SetToolTip(this.btnProximo, "Próxima correspondência (Enter / F3)");
            this.btnProximo.UseVisualStyleBackColor = false;
            this.btnProximo.Click += new System.EventHandler(this.btnProximo_Click);
            // 
            // btnCopiar
            // 
            this.btnCopiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCopiar.FlatAppearance.BorderSize = 0;
            this.btnCopiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnCopiar.Location = new System.Drawing.Point(688, 10);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(74, 28);
            this.btnCopiar.TabIndex = 4;
            this.btnCopiar.Text = "Copiar";
            this.dicasFerramenta.SetToolTip(this.btnCopiar, "Copiar valor selecionado ou todos os detalhes");
            this.btnCopiar.UseVisualStyleBackColor = false;
            this.btnCopiar.Click += new System.EventHandler(this.btnCopiar_Click);
            // 
            // btnOk
            // 
            this.btnOk.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOk.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.FlatAppearance.BorderSize = 0;
            this.btnOk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOk.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnOk.ForeColor = System.Drawing.Color.White;
            this.btnOk.Location = new System.Drawing.Point(770, 10);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(74, 28);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // pnlIdentificacao
            // 
            this.pnlIdentificacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlIdentificacao.Controls.Add(this.lblId);
            this.pnlIdentificacao.Controls.Add(this.txtId);
            this.pnlIdentificacao.Controls.Add(this.lblWfoId);
            this.pnlIdentificacao.Controls.Add(this.txtWfoId);
            this.pnlIdentificacao.Controls.Add(this.lblStateId);
            this.pnlIdentificacao.Controls.Add(this.txtStateId);
            this.pnlIdentificacao.Controls.Add(this.lblWorkflowId);
            this.pnlIdentificacao.Controls.Add(this.txtWorkflowId);
            this.pnlIdentificacao.Controls.Add(this.lblPersonId);
            this.pnlIdentificacao.Controls.Add(this.txtPersonId);
            this.pnlIdentificacao.Controls.Add(this.lblIncidentId);
            this.pnlIdentificacao.Controls.Add(this.txtIncidentId);
            this.pnlIdentificacao.Controls.Add(this.lblDigitalJusticeId);
            this.pnlIdentificacao.Controls.Add(this.txtDigitalJusticeId);
            this.pnlIdentificacao.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIdentificacao.Location = new System.Drawing.Point(0, 56);
            this.pnlIdentificacao.Name = "pnlIdentificacao";
            this.pnlIdentificacao.Padding = new System.Windows.Forms.Padding(12, 10, 16, 6);
            this.pnlIdentificacao.Size = new System.Drawing.Size(860, 198);
            this.pnlIdentificacao.TabIndex = 1;
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblId.Location = new System.Drawing.Point(16, 12);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(140, 22);
            this.lblId.TabIndex = 0;
            this.lblId.Text = "ID";
            this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtId
            // 
            this.txtId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtId.BackColor = System.Drawing.Color.White;
            this.txtId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtId.Location = new System.Drawing.Point(164, 12);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(680, 23);
            this.txtId.TabIndex = 1;
            this.txtId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblWfoId
            // 
            this.lblWfoId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWfoId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblWfoId.Location = new System.Drawing.Point(16, 38);
            this.lblWfoId.Name = "lblWfoId";
            this.lblWfoId.Size = new System.Drawing.Size(140, 22);
            this.lblWfoId.TabIndex = 2;
            this.lblWfoId.Text = "ID WFO";
            this.lblWfoId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtWfoId
            // 
            this.txtWfoId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWfoId.BackColor = System.Drawing.Color.White;
            this.txtWfoId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWfoId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWfoId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtWfoId.Location = new System.Drawing.Point(164, 38);
            this.txtWfoId.Name = "txtWfoId";
            this.txtWfoId.ReadOnly = true;
            this.txtWfoId.Size = new System.Drawing.Size(680, 23);
            this.txtWfoId.TabIndex = 3;
            this.txtWfoId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblStateId
            // 
            this.lblStateId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStateId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblStateId.Location = new System.Drawing.Point(16, 64);
            this.lblStateId.Name = "lblStateId";
            this.lblStateId.Size = new System.Drawing.Size(140, 22);
            this.lblStateId.TabIndex = 4;
            this.lblStateId.Text = "ID Estado";
            this.lblStateId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtStateId
            // 
            this.txtStateId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStateId.BackColor = System.Drawing.Color.White;
            this.txtStateId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStateId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtStateId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtStateId.Location = new System.Drawing.Point(164, 64);
            this.txtStateId.Name = "txtStateId";
            this.txtStateId.ReadOnly = true;
            this.txtStateId.Size = new System.Drawing.Size(680, 23);
            this.txtStateId.TabIndex = 5;
            this.txtStateId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblWorkflowId
            // 
            this.lblWorkflowId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblWorkflowId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblWorkflowId.Location = new System.Drawing.Point(16, 90);
            this.lblWorkflowId.Name = "lblWorkflowId";
            this.lblWorkflowId.Size = new System.Drawing.Size(140, 22);
            this.lblWorkflowId.TabIndex = 6;
            this.lblWorkflowId.Text = "ID Fluxo";
            this.lblWorkflowId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtWorkflowId
            // 
            this.txtWorkflowId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtWorkflowId.BackColor = System.Drawing.Color.White;
            this.txtWorkflowId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWorkflowId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtWorkflowId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtWorkflowId.Location = new System.Drawing.Point(164, 90);
            this.txtWorkflowId.Name = "txtWorkflowId";
            this.txtWorkflowId.ReadOnly = true;
            this.txtWorkflowId.Size = new System.Drawing.Size(680, 23);
            this.txtWorkflowId.TabIndex = 7;
            this.txtWorkflowId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblPersonId
            // 
            this.lblPersonId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPersonId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblPersonId.Location = new System.Drawing.Point(16, 116);
            this.lblPersonId.Name = "lblPersonId";
            this.lblPersonId.Size = new System.Drawing.Size(140, 22);
            this.lblPersonId.TabIndex = 8;
            this.lblPersonId.Text = "ID Pessoa";
            this.lblPersonId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPersonId
            // 
            this.txtPersonId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPersonId.BackColor = System.Drawing.Color.White;
            this.txtPersonId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPersonId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPersonId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtPersonId.Location = new System.Drawing.Point(164, 116);
            this.txtPersonId.Name = "txtPersonId";
            this.txtPersonId.ReadOnly = true;
            this.txtPersonId.Size = new System.Drawing.Size(680, 23);
            this.txtPersonId.TabIndex = 9;
            this.txtPersonId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblIncidentId
            // 
            this.lblIncidentId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIncidentId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblIncidentId.Location = new System.Drawing.Point(16, 142);
            this.lblIncidentId.Name = "lblIncidentId";
            this.lblIncidentId.Size = new System.Drawing.Size(140, 22);
            this.lblIncidentId.TabIndex = 10;
            this.lblIncidentId.Text = "ID Incidente";
            this.lblIncidentId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIncidentId
            // 
            this.txtIncidentId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIncidentId.BackColor = System.Drawing.Color.White;
            this.txtIncidentId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIncidentId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtIncidentId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtIncidentId.Location = new System.Drawing.Point(164, 142);
            this.txtIncidentId.Name = "txtIncidentId";
            this.txtIncidentId.ReadOnly = true;
            this.txtIncidentId.Size = new System.Drawing.Size(680, 23);
            this.txtIncidentId.TabIndex = 11;
            this.txtIncidentId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // lblDigitalJusticeId
            // 
            this.lblDigitalJusticeId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDigitalJusticeId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblDigitalJusticeId.Location = new System.Drawing.Point(16, 168);
            this.lblDigitalJusticeId.Name = "lblDigitalJusticeId";
            this.lblDigitalJusticeId.Size = new System.Drawing.Size(140, 22);
            this.lblDigitalJusticeId.TabIndex = 12;
            this.lblDigitalJusticeId.Text = "ID Justiça Digital";
            this.lblDigitalJusticeId.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtDigitalJusticeId
            // 
            this.txtDigitalJusticeId.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDigitalJusticeId.BackColor = System.Drawing.Color.White;
            this.txtDigitalJusticeId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDigitalJusticeId.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtDigitalJusticeId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.txtDigitalJusticeId.Location = new System.Drawing.Point(164, 168);
            this.txtDigitalJusticeId.Name = "txtDigitalJusticeId";
            this.txtDigitalJusticeId.ReadOnly = true;
            this.txtDigitalJusticeId.Size = new System.Drawing.Size(680, 22);
            this.txtDigitalJusticeId.TabIndex = 13;
            this.txtDigitalJusticeId.DoubleClick += new System.EventHandler(this.CampoIdentificacao_DoubleClick);
            // 
            // tabDetalhes
            // 
            this.tabDetalhes.Controls.Add(this.tabTransactionDetails);
            this.tabDetalhes.Controls.Add(this.tabWorkflowHistory);
            this.tabDetalhes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabDetalhes.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabDetalhes.Location = new System.Drawing.Point(0, 254);
            this.tabDetalhes.Name = "tabDetalhes";
            this.tabDetalhes.Padding = new System.Drawing.Point(12, 4);
            this.tabDetalhes.SelectedIndex = 0;
            this.tabDetalhes.Size = new System.Drawing.Size(860, 238);
            this.tabDetalhes.TabIndex = 2;
            // 
            // tabTransactionDetails
            // 
            this.tabTransactionDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.tabTransactionDetails.Controls.Add(this.dgvDetalhesTransacao);
            this.tabTransactionDetails.Location = new System.Drawing.Point(4, 26);
            this.tabTransactionDetails.Name = "tabTransactionDetails";
            this.tabTransactionDetails.Padding = new System.Windows.Forms.Padding(12, 6, 12, 4);
            this.tabTransactionDetails.Size = new System.Drawing.Size(852, 208);
            this.tabTransactionDetails.TabIndex = 0;
            this.tabTransactionDetails.Text = "Propriedades da Transação";
            // 
            // dgvDetalhesTransacao
            // 
            this.dgvDetalhesTransacao.AllowUserToAddRows = false;
            this.dgvDetalhesTransacao.AllowUserToDeleteRows = false;
            this.dgvDetalhesTransacao.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(246)))), ((int)(((byte)(233)))));
            this.dgvDetalhesTransacao.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDetalhesTransacao.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDetalhesTransacao.BackgroundColor = System.Drawing.Color.White;
            this.dgvDetalhesTransacao.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.dgvDetalhesTransacao.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDetalhesTransacao.ColumnHeadersHeight = 30;
            this.dgvDetalhesTransacao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDetalhesTransacao.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNome,
            this.colValor});
            this.dgvDetalhesTransacao.ContextMenuStrip = this.menuContextoTabela;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvDetalhesTransacao.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDetalhesTransacao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDetalhesTransacao.EnableHeadersVisualStyles = false;
            this.dgvDetalhesTransacao.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.dgvDetalhesTransacao.Location = new System.Drawing.Point(12, 6);
            this.dgvDetalhesTransacao.MultiSelect = false;
            this.dgvDetalhesTransacao.Name = "dgvDetalhesTransacao";
            this.dgvDetalhesTransacao.ReadOnly = true;
            this.dgvDetalhesTransacao.RowHeadersVisible = false;
            this.dgvDetalhesTransacao.RowTemplate.Height = 25;
            this.dgvDetalhesTransacao.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDetalhesTransacao.Size = new System.Drawing.Size(828, 198);
            this.dgvDetalhesTransacao.TabIndex = 0;
            this.dgvDetalhesTransacao.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDetalhesTransacao_CellDoubleClick);
            // 
            // colNome
            // 
            this.colNome.FillWeight = 32F;
            this.colNome.HeaderText = "Nome";
            this.colNome.Name = "colNome";
            this.colNome.ReadOnly = true;
            // 
            // colValor
            // 
            this.colValor.FillWeight = 68F;
            this.colValor.HeaderText = "Valor";
            this.colValor.Name = "colValor";
            this.colValor.ReadOnly = true;
            // 
            // menuContextoTabela
            // 
            this.menuContextoTabela.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuCopiarValor,
            this.mnuCopiarLinha,
            this.mnuCopiarTudo});
            this.menuContextoTabela.Name = "menuContextoTabela";
            this.menuContextoTabela.Size = new System.Drawing.Size(205, 70);
            // 
            // mnuCopiarValor
            // 
            this.mnuCopiarValor.Name = "mnuCopiarValor";
            this.mnuCopiarValor.Size = new System.Drawing.Size(204, 22);
            this.mnuCopiarValor.Text = "Copiar valor";
            this.mnuCopiarValor.Click += new System.EventHandler(this.mnuCopiarValor_Click);
            // 
            // mnuCopiarLinha
            // 
            this.mnuCopiarLinha.Name = "mnuCopiarLinha";
            this.mnuCopiarLinha.Size = new System.Drawing.Size(204, 22);
            this.mnuCopiarLinha.Text = "Copiar nome e valor";
            this.mnuCopiarLinha.Click += new System.EventHandler(this.mnuCopiarLinha_Click);
            // 
            // mnuCopiarTudo
            // 
            this.mnuCopiarTudo.Name = "mnuCopiarTudo";
            this.mnuCopiarTudo.Size = new System.Drawing.Size(204, 22);
            this.mnuCopiarTudo.Text = "Copiar todos os detalhes";
            this.mnuCopiarTudo.Click += new System.EventHandler(this.mnuCopiarTudo_Click);
            // 
            // tabWorkflowHistory
            // 
            this.tabWorkflowHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.tabWorkflowHistory.Controls.Add(this.dgvWorkflowHistory);
            this.tabWorkflowHistory.Controls.Add(this.pnlTempos);
            this.tabWorkflowHistory.Location = new System.Drawing.Point(4, 26);
            this.tabWorkflowHistory.Name = "tabWorkflowHistory";
            this.tabWorkflowHistory.Padding = new System.Windows.Forms.Padding(12, 6, 12, 4);
            this.tabWorkflowHistory.Size = new System.Drawing.Size(852, 208);
            this.tabWorkflowHistory.TabIndex = 1;
            this.tabWorkflowHistory.Text = "Histórico de Fluxo";
            // 
            // dgvWorkflowHistory
            // 
            this.dgvWorkflowHistory.AllowUserToAddRows = false;
            this.dgvWorkflowHistory.AllowUserToDeleteRows = false;
            this.dgvWorkflowHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(246)))), ((int)(((byte)(233)))));
            this.dgvWorkflowHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvWorkflowHistory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvWorkflowHistory.BackgroundColor = System.Drawing.Color.White;
            this.dgvWorkflowHistory.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.dgvWorkflowHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvWorkflowHistory.ColumnHeadersHeight = 30;
            this.dgvWorkflowHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvWorkflowHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrigem,
            this.colDestino,
            this.colEvento,
            this.colOperador,
            this.colServidor,
            this.colData});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(185)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWorkflowHistory.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvWorkflowHistory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvWorkflowHistory.EnableHeadersVisualStyles = false;
            this.dgvWorkflowHistory.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.dgvWorkflowHistory.Location = new System.Drawing.Point(12, 6);
            this.dgvWorkflowHistory.MultiSelect = false;
            this.dgvWorkflowHistory.Name = "dgvWorkflowHistory";
            this.dgvWorkflowHistory.ReadOnly = true;
            this.dgvWorkflowHistory.RowHeadersVisible = false;
            this.dgvWorkflowHistory.RowTemplate.Height = 24;
            this.dgvWorkflowHistory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWorkflowHistory.Size = new System.Drawing.Size(828, 132);
            this.dgvWorkflowHistory.TabIndex = 0;
            // 
            // colOrigem
            // 
            this.colOrigem.HeaderText = "Origem";
            this.colOrigem.Name = "colOrigem";
            this.colOrigem.ReadOnly = true;
            // 
            // colDestino
            // 
            this.colDestino.HeaderText = "Destino";
            this.colDestino.Name = "colDestino";
            this.colDestino.ReadOnly = true;
            // 
            // colEvento
            // 
            this.colEvento.HeaderText = "Evento";
            this.colEvento.Name = "colEvento";
            this.colEvento.ReadOnly = true;
            // 
            // colOperador
            // 
            this.colOperador.HeaderText = "Operador";
            this.colOperador.Name = "colOperador";
            this.colOperador.ReadOnly = true;
            // 
            // colServidor
            // 
            this.colServidor.HeaderText = "Servidor";
            this.colServidor.Name = "colServidor";
            this.colServidor.ReadOnly = true;
            // 
            // colData
            // 
            this.colData.HeaderText = "Data";
            this.colData.Name = "colData";
            this.colData.ReadOnly = true;
            // 
            // pnlTempos
            // 
            this.pnlTempos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlTempos.Controls.Add(this.lblTempoTotal);
            this.pnlTempos.Controls.Add(this.txtTotalElapsed);
            this.pnlTempos.Controls.Add(this.lblTempoAtivo);
            this.pnlTempos.Controls.Add(this.txtActiveTime);
            this.pnlTempos.Controls.Add(this.lblTempoInativo);
            this.pnlTempos.Controls.Add(this.txtIdleTime);
            this.pnlTempos.Controls.Add(this.lblTempoEstadoAtual);
            this.pnlTempos.Controls.Add(this.txtElapsedCurrentState);
            this.pnlTempos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTempos.Location = new System.Drawing.Point(12, 138);
            this.pnlTempos.Name = "pnlTempos";
            this.pnlTempos.Size = new System.Drawing.Size(828, 66);
            this.pnlTempos.TabIndex = 1;
            // 
            // lblTempoTotal
            // 
            this.lblTempoTotal.AutoSize = true;
            this.lblTempoTotal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTempoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoTotal.Location = new System.Drawing.Point(12, 12);
            this.lblTempoTotal.Name = "lblTempoTotal";
            this.lblTempoTotal.Size = new System.Drawing.Size(74, 15);
            this.lblTempoTotal.TabIndex = 0;
            this.lblTempoTotal.Text = "Tempo total";
            // 
            // txtTotalElapsed
            // 
            this.txtTotalElapsed.BackColor = System.Drawing.Color.White;
            this.txtTotalElapsed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTotalElapsed.Location = new System.Drawing.Point(116, 9);
            this.txtTotalElapsed.Name = "txtTotalElapsed";
            this.txtTotalElapsed.ReadOnly = true;
            this.txtTotalElapsed.Size = new System.Drawing.Size(170, 23);
            this.txtTotalElapsed.TabIndex = 1;
            // 
            // lblTempoAtivo
            // 
            this.lblTempoAtivo.AutoSize = true;
            this.lblTempoAtivo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTempoAtivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoAtivo.Location = new System.Drawing.Point(12, 38);
            this.lblTempoAtivo.Name = "lblTempoAtivo";
            this.lblTempoAtivo.Size = new System.Drawing.Size(76, 15);
            this.lblTempoAtivo.TabIndex = 2;
            this.lblTempoAtivo.Text = "Tempo ativo";
            // 
            // txtActiveTime
            // 
            this.txtActiveTime.BackColor = System.Drawing.Color.White;
            this.txtActiveTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtActiveTime.Location = new System.Drawing.Point(116, 35);
            this.txtActiveTime.Name = "txtActiveTime";
            this.txtActiveTime.ReadOnly = true;
            this.txtActiveTime.Size = new System.Drawing.Size(170, 23);
            this.txtActiveTime.TabIndex = 3;
            // 
            // lblTempoInativo
            // 
            this.lblTempoInativo.AutoSize = true;
            this.lblTempoInativo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTempoInativo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoInativo.Location = new System.Drawing.Point(322, 12);
            this.lblTempoInativo.Name = "lblTempoInativo";
            this.lblTempoInativo.Size = new System.Drawing.Size(86, 15);
            this.lblTempoInativo.TabIndex = 4;
            this.lblTempoInativo.Text = "Tempo inativo";
            // 
            // txtIdleTime
            // 
            this.txtIdleTime.BackColor = System.Drawing.Color.White;
            this.txtIdleTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdleTime.Location = new System.Drawing.Point(470, 9);
            this.txtIdleTime.Name = "txtIdleTime";
            this.txtIdleTime.ReadOnly = true;
            this.txtIdleTime.Size = new System.Drawing.Size(170, 23);
            this.txtIdleTime.TabIndex = 5;
            // 
            // lblTempoEstadoAtual
            // 
            this.lblTempoEstadoAtual.AutoSize = true;
            this.lblTempoEstadoAtual.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTempoEstadoAtual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoEstadoAtual.Location = new System.Drawing.Point(322, 38);
            this.lblTempoEstadoAtual.Name = "lblTempoEstadoAtual";
            this.lblTempoEstadoAtual.Size = new System.Drawing.Size(132, 15);
            this.lblTempoEstadoAtual.TabIndex = 6;
            this.lblTempoEstadoAtual.Text = "Tempo no estado atual";
            // 
            // txtElapsedCurrentState
            // 
            this.txtElapsedCurrentState.BackColor = System.Drawing.Color.White;
            this.txtElapsedCurrentState.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtElapsedCurrentState.Location = new System.Drawing.Point(470, 35);
            this.txtElapsedCurrentState.Name = "txtElapsedCurrentState";
            this.txtElapsedCurrentState.ReadOnly = true;
            this.txtElapsedCurrentState.Size = new System.Drawing.Size(170, 23);
            this.txtElapsedCurrentState.TabIndex = 7;
            // 
            // DetalhesTransacaoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.CancelButton = this.btnOk;
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.tabDetalhes);
            this.Controls.Add(this.pnlIdentificacao);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(700, 460);
            this.Name = "DetalhesTransacaoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Detalhes da Transação";
            this.Load += new System.EventHandler(this.DetalhesTransacaoForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DetalhesTransacaoForm_KeyDown);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.pnlIdentificacao.ResumeLayout(false);
            this.pnlIdentificacao.PerformLayout();
            this.tabDetalhes.ResumeLayout(false);
            this.tabTransactionDetails.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDetalhesTransacao)).EndInit();
            this.menuContextoTabela.ResumeLayout(false);
            this.tabWorkflowHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWorkflowHistory)).EndInit();
            this.pnlTempos.ResumeLayout(false);
            this.pnlTempos.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFileteOuro;
        private System.Windows.Forms.Label lblTituloDetalhes;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblBadgeDb;
        private System.Windows.Forms.Panel pnlIdentificacao;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblWfoId;
        private System.Windows.Forms.TextBox txtWfoId;
        private System.Windows.Forms.Label lblStateId;
        private System.Windows.Forms.TextBox txtStateId;
        private System.Windows.Forms.Label lblWorkflowId;
        private System.Windows.Forms.TextBox txtWorkflowId;
        private System.Windows.Forms.Label lblPersonId;
        private System.Windows.Forms.TextBox txtPersonId;
        private System.Windows.Forms.Label lblIncidentId;
        private System.Windows.Forms.TextBox txtIncidentId;
        private System.Windows.Forms.Label lblDigitalJusticeId;
        private System.Windows.Forms.TextBox txtDigitalJusticeId;
        private System.Windows.Forms.TabControl tabDetalhes;
        private System.Windows.Forms.TabPage tabTransactionDetails;
        private System.Windows.Forms.DataGridView dgvDetalhesTransacao;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValor;
        private System.Windows.Forms.TabPage tabWorkflowHistory;
        private System.Windows.Forms.DataGridView dgvWorkflowHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrigem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestino;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOperador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colServidor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;
        private System.Windows.Forms.Panel pnlTempos;
        private System.Windows.Forms.Label lblTempoTotal;
        private System.Windows.Forms.TextBox txtTotalElapsed;
        private System.Windows.Forms.Label lblTempoAtivo;
        private System.Windows.Forms.TextBox txtActiveTime;
        private System.Windows.Forms.Label lblTempoInativo;
        private System.Windows.Forms.TextBox txtIdleTime;
        private System.Windows.Forms.Label lblTempoEstadoAtual;
        private System.Windows.Forms.TextBox txtElapsedCurrentState;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.TextBox txtPesquisa;
        private System.Windows.Forms.Label lblResultados;
        private System.Windows.Forms.Button btnAnterior;
        private System.Windows.Forms.Button btnProximo;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Button btnOk;
        private System.Windows.Forms.ContextMenuStrip menuContextoTabela;
        private System.Windows.Forms.ToolStripMenuItem mnuCopiarValor;
        private System.Windows.Forms.ToolStripMenuItem mnuCopiarLinha;
        private System.Windows.Forms.ToolStripMenuItem mnuCopiarTudo;
        private System.Windows.Forms.ToolTip dicasFerramenta;
    }
}
