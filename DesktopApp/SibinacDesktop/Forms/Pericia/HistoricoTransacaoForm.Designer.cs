namespace SIBINAC.Pericia
{
    partial class HistoricoTransacaoForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HistoricoTransacaoForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblBadge = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFileteCiano = new System.Windows.Forms.Panel();
            this.pnlIdentificacao = new System.Windows.Forms.Panel();
            this.lblId = new System.Windows.Forms.Label();
            this.txtId = new System.Windows.Forms.TextBox();
            this.lblEstadoAtual = new System.Windows.Forms.Label();
            this.txtEstadoAtual = new System.Windows.Forms.TextBox();
            this.dgvHistorico = new System.Windows.Forms.DataGridView();
            this.colOrigem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDestino = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEvento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOperador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colServidor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlTempos = new System.Windows.Forms.Panel();
            this.lblTempoTotal = new System.Windows.Forms.Label();
            this.txtTempoTotal = new System.Windows.Forms.TextBox();
            this.lblAtivo = new System.Windows.Forms.Label();
            this.txtAtivo = new System.Windows.Forms.TextBox();
            this.lblInativo = new System.Windows.Forms.Label();
            this.txtInativo = new System.Windows.Forms.TextBox();
            this.lblTempoEstadoAtual = new System.Windows.Forms.Label();
            this.txtTempoEstadoAtual = new System.Windows.Forms.TextBox();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblContador = new System.Windows.Forms.Label();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.btnCopiar = new System.Windows.Forms.Button();
            this.btnOk = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.pnlIdentificacao.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).BeginInit();
            this.pnlTempos.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblBadge);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFileteCiano);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(860, 56);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblBadge
            // 
            this.lblBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblBadge.Location = new System.Drawing.Point(710, 15);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(134, 24);
            this.lblBadge.TabIndex = 3;
            this.lblBadge.Text = "SQLite • Auditoria";
            this.lblBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(214)))), ((int)(((byte)(200)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(324, 13);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "SERNIC • SIBINAC — Rastreio de Fluxo de Trabalho (Workflow)";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(182, 21);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Histórico da Transação";
            // 
            // pnlFileteCiano
            // 
            this.pnlFileteCiano.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.pnlFileteCiano.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFileteCiano.Location = new System.Drawing.Point(0, 53);
            this.pnlFileteCiano.Name = "pnlFileteCiano";
            this.pnlFileteCiano.Size = new System.Drawing.Size(860, 3);
            this.pnlFileteCiano.TabIndex = 0;
            // 
            // pnlIdentificacao
            // 
            this.pnlIdentificacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlIdentificacao.Controls.Add(this.lblId);
            this.pnlIdentificacao.Controls.Add(this.txtId);
            this.pnlIdentificacao.Controls.Add(this.lblEstadoAtual);
            this.pnlIdentificacao.Controls.Add(this.txtEstadoAtual);
            this.pnlIdentificacao.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlIdentificacao.Location = new System.Drawing.Point(0, 56);
            this.pnlIdentificacao.Name = "pnlIdentificacao";
            this.pnlIdentificacao.Size = new System.Drawing.Size(860, 68);
            this.pnlIdentificacao.TabIndex = 1;
            // 
            // lblId
            // 
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblId.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblId.Location = new System.Drawing.Point(16, 12);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(145, 22);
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
            this.txtId.Location = new System.Drawing.Point(169, 12);
            this.txtId.Name = "txtId";
            this.txtId.ReadOnly = true;
            this.txtId.Size = new System.Drawing.Size(675, 23);
            this.txtId.TabIndex = 1;
            // 
            // lblEstadoAtual
            // 
            this.lblEstadoAtual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEstadoAtual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblEstadoAtual.Location = new System.Drawing.Point(16, 39);
            this.lblEstadoAtual.Name = "lblEstadoAtual";
            this.lblEstadoAtual.Size = new System.Drawing.Size(145, 22);
            this.lblEstadoAtual.TabIndex = 2;
            this.lblEstadoAtual.Text = "Estado Atual";
            this.lblEstadoAtual.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtEstadoAtual
            // 
            this.txtEstadoAtual.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEstadoAtual.BackColor = System.Drawing.Color.White;
            this.txtEstadoAtual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEstadoAtual.Location = new System.Drawing.Point(169, 39);
            this.txtEstadoAtual.Name = "txtEstadoAtual";
            this.txtEstadoAtual.ReadOnly = true;
            this.txtEstadoAtual.Size = new System.Drawing.Size(675, 23);
            this.txtEstadoAtual.TabIndex = 3;
            // 
            // dgvHistorico
            // 
            this.dgvHistorico.AllowUserToAddRows = false;
            this.dgvHistorico.AllowUserToDeleteRows = false;
            this.dgvHistorico.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(246)))), ((int)(((byte)(233)))));
            this.dgvHistorico.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHistorico.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorico.BackgroundColor = System.Drawing.Color.White;
            this.dgvHistorico.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.dgvHistorico.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHistorico.ColumnHeadersHeight = 30;
            this.dgvHistorico.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvHistorico.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colOrigem,
            this.colDestino,
            this.colEvento,
            this.colOperador,
            this.colServidor,
            this.colData});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(242)))), ((int)(((byte)(252)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHistorico.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvHistorico.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistorico.EnableHeadersVisualStyles = false;
            this.dgvHistorico.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.dgvHistorico.Location = new System.Drawing.Point(0, 124);
            this.dgvHistorico.MultiSelect = false;
            this.dgvHistorico.Name = "dgvHistorico";
            this.dgvHistorico.ReadOnly = true;
            this.dgvHistorico.RowHeadersVisible = false;
            this.dgvHistorico.RowTemplate.Height = 25;
            this.dgvHistorico.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorico.Size = new System.Drawing.Size(860, 252);
            this.dgvHistorico.TabIndex = 2;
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
            this.pnlTempos.Controls.Add(this.txtTempoTotal);
            this.pnlTempos.Controls.Add(this.lblAtivo);
            this.pnlTempos.Controls.Add(this.txtAtivo);
            this.pnlTempos.Controls.Add(this.lblInativo);
            this.pnlTempos.Controls.Add(this.txtInativo);
            this.pnlTempos.Controls.Add(this.lblTempoEstadoAtual);
            this.pnlTempos.Controls.Add(this.txtTempoEstadoAtual);
            this.pnlTempos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTempos.Location = new System.Drawing.Point(0, 376);
            this.pnlTempos.Name = "pnlTempos";
            this.pnlTempos.Size = new System.Drawing.Size(860, 118);
            this.pnlTempos.TabIndex = 3;
            // 
            // lblTempoTotal
            // 
            this.lblTempoTotal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTempoTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoTotal.Location = new System.Drawing.Point(16, 10);
            this.lblTempoTotal.Name = "lblTempoTotal";
            this.lblTempoTotal.Size = new System.Drawing.Size(145, 22);
            this.lblTempoTotal.TabIndex = 0;
            this.lblTempoTotal.Text = "Tempo Total";
            this.lblTempoTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTempoTotal
            // 
            this.txtTempoTotal.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTempoTotal.BackColor = System.Drawing.Color.White;
            this.txtTempoTotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTempoTotal.Location = new System.Drawing.Point(169, 10);
            this.txtTempoTotal.Name = "txtTempoTotal";
            this.txtTempoTotal.ReadOnly = true;
            this.txtTempoTotal.Size = new System.Drawing.Size(675, 23);
            this.txtTempoTotal.TabIndex = 1;
            // 
            // lblAtivo
            // 
            this.lblAtivo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAtivo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblAtivo.Location = new System.Drawing.Point(16, 36);
            this.lblAtivo.Name = "lblAtivo";
            this.lblAtivo.Size = new System.Drawing.Size(145, 22);
            this.lblAtivo.TabIndex = 2;
            this.lblAtivo.Text = "Ativo";
            this.lblAtivo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAtivo
            // 
            this.txtAtivo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAtivo.BackColor = System.Drawing.Color.White;
            this.txtAtivo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAtivo.Location = new System.Drawing.Point(169, 36);
            this.txtAtivo.Name = "txtAtivo";
            this.txtAtivo.ReadOnly = true;
            this.txtAtivo.Size = new System.Drawing.Size(675, 23);
            this.txtAtivo.TabIndex = 3;
            // 
            // lblInativo
            // 
            this.lblInativo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInativo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblInativo.Location = new System.Drawing.Point(16, 62);
            this.lblInativo.Name = "lblInativo";
            this.lblInativo.Size = new System.Drawing.Size(145, 22);
            this.lblInativo.TabIndex = 4;
            this.lblInativo.Text = "Inativo";
            this.lblInativo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInativo
            // 
            this.txtInativo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInativo.BackColor = System.Drawing.Color.White;
            this.txtInativo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtInativo.Location = new System.Drawing.Point(169, 62);
            this.txtInativo.Name = "txtInativo";
            this.txtInativo.ReadOnly = true;
            this.txtInativo.Size = new System.Drawing.Size(675, 23);
            this.txtInativo.TabIndex = 5;
            // 
            // lblTempoEstadoAtual
            // 
            this.lblTempoEstadoAtual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTempoEstadoAtual.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTempoEstadoAtual.Location = new System.Drawing.Point(16, 88);
            this.lblTempoEstadoAtual.Name = "lblTempoEstadoAtual";
            this.lblTempoEstadoAtual.Size = new System.Drawing.Size(145, 22);
            this.lblTempoEstadoAtual.TabIndex = 6;
            this.lblTempoEstadoAtual.Text = "Tempo no Estado Atual";
            this.lblTempoEstadoAtual.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTempoEstadoAtual
            // 
            this.txtTempoEstadoAtual.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtTempoEstadoAtual.BackColor = System.Drawing.Color.White;
            this.txtTempoEstadoAtual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTempoEstadoAtual.Location = new System.Drawing.Point(169, 88);
            this.txtTempoEstadoAtual.Name = "txtTempoEstadoAtual";
            this.txtTempoEstadoAtual.ReadOnly = true;
            this.txtTempoEstadoAtual.Size = new System.Drawing.Size(675, 23);
            this.txtTempoEstadoAtual.TabIndex = 7;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.pnlRodape.Controls.Add(this.lblContador);
            this.pnlRodape.Controls.Add(this.btnAtualizar);
            this.pnlRodape.Controls.Add(this.btnCopiar);
            this.pnlRodape.Controls.Add(this.btnOk);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 494);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(860, 46);
            this.pnlRodape.TabIndex = 4;
            // 
            // lblContador
            // 
            this.lblContador.AutoSize = true;
            this.lblContador.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblContador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblContador.Location = new System.Drawing.Point(16, 15);
            this.lblContador.Name = "lblContador";
            this.lblContador.Size = new System.Drawing.Size(62, 15);
            this.lblContador.TabIndex = 0;
            this.lblContador.Text = "0 eventos";
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtualizar.BackColor = System.Drawing.Color.White;
            this.btnAtualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAtualizar.Location = new System.Drawing.Point(582, 9);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(88, 28);
            this.btnAtualizar.TabIndex = 1;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // btnCopiar
            // 
            this.btnCopiar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnCopiar.FlatAppearance.BorderSize = 0;
            this.btnCopiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCopiar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnCopiar.Location = new System.Drawing.Point(678, 9);
            this.btnCopiar.Name = "btnCopiar";
            this.btnCopiar.Size = new System.Drawing.Size(80, 28);
            this.btnCopiar.TabIndex = 2;
            this.btnCopiar.Text = "Copiar";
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
            this.btnOk.Location = new System.Drawing.Point(766, 9);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(78, 28);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = false;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // HistoricoTransacaoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.CancelButton = this.btnOk;
            this.ClientSize = new System.Drawing.Size(860, 540);
            this.Controls.Add(this.dgvHistorico);
            this.Controls.Add(this.pnlTempos);
            this.Controls.Add(this.pnlIdentificacao);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(680, 440);
            this.Name = "HistoricoTransacaoForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Histórico da Transação";
            this.Load += new System.EventHandler(this.HistoricoTransacaoForm_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlIdentificacao.ResumeLayout(false);
            this.pnlIdentificacao.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorico)).EndInit();
            this.pnlTempos.ResumeLayout(false);
            this.pnlTempos.PerformLayout();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFileteCiano;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.Panel pnlIdentificacao;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblEstadoAtual;
        private System.Windows.Forms.TextBox txtEstadoAtual;
        private System.Windows.Forms.DataGridView dgvHistorico;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrigem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDestino;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEvento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOperador;
        private System.Windows.Forms.DataGridViewTextBoxColumn colServidor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;
        private System.Windows.Forms.Panel pnlTempos;
        private System.Windows.Forms.Label lblTempoTotal;
        private System.Windows.Forms.TextBox txtTempoTotal;
        private System.Windows.Forms.Label lblAtivo;
        private System.Windows.Forms.TextBox txtAtivo;
        private System.Windows.Forms.Label lblInativo;
        private System.Windows.Forms.TextBox txtInativo;
        private System.Windows.Forms.Label lblTempoEstadoAtual;
        private System.Windows.Forms.TextBox txtTempoEstadoAtual;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblContador;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.Button btnCopiar;
        private System.Windows.Forms.Button btnOk;
    }
}
