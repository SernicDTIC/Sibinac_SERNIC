namespace SIBINAC.Pericia
{
    partial class GestaoPessoasForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GestaoPessoasForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblBadge = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFileteVermelho = new System.Windows.Forms.Panel();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.pnlInfoBanner = new System.Windows.Forms.Panel();
            this.lblInfoIcone = new System.Windows.Forms.Label();
            this.lblInfoTexto = new System.Windows.Forms.Label();
            this.pnlLateralPesquisa = new System.Windows.Forms.Panel();
            this.lblLimite = new System.Windows.Forms.Label();
            this.nudLimite = new System.Windows.Forms.NumericUpDown();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.btnLimparPesquisa = new System.Windows.Forms.Button();
            this.lblPin = new System.Windows.Forms.Label();
            this.txtPin = new System.Windows.Forms.TextBox();
            this.lblIncidente = new System.Windows.Forms.Label();
            this.txtIncidente = new System.Windows.Forms.TextBox();
            this.lblTipoRegisto = new System.Windows.Forms.Label();
            this.cmbTipoRegisto = new System.Windows.Forms.ComboBox();
            this.lblApelido = new System.Windows.Forms.Label();
            this.txtApelido = new System.Windows.Forms.TextBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblSexo = new System.Windows.Forms.Label();
            this.cmbSexo = new System.Windows.Forms.ComboBox();
            this.lblApos = new System.Windows.Forms.Label();
            this.txtApos = new System.Windows.Forms.TextBox();
            this.lblAntes = new System.Windows.Forms.Label();
            this.txtAntes = new System.Windows.Forms.TextBox();
            this.dgvPessoas = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colApelido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSexo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataImpressoes = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataNascimento = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDataRegisto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOperador = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnAlterarAgencia = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlInfoBanner.SuspendLayout();
            this.pnlLateralPesquisa.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLimite)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPessoas)).BeginInit();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblBadge);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFileteVermelho);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(960, 56);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblBadge
            // 
            this.lblBadge.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblBadge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblBadge.Location = new System.Drawing.Point(810, 15);
            this.lblBadge.Name = "lblBadge";
            this.lblBadge.Size = new System.Drawing.Size(134, 24);
            this.lblBadge.TabIndex = 3;
            this.lblBadge.Text = "SQLite • Pessoas";
            this.lblBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(218)))), ((int)(((byte)(204)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(306, 13);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "SERNIC • SIBINAC — Consulta e Administração de Registos";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(148, 21);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Gestão de Pessoas";
            // 
            // pnlFileteVermelho
            // 
            this.pnlFileteVermelho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.pnlFileteVermelho.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFileteVermelho.Location = new System.Drawing.Point(0, 53);
            this.pnlFileteVermelho.Name = "pnlFileteVermelho";
            this.pnlFileteVermelho.Size = new System.Drawing.Size(960, 3);
            this.pnlFileteVermelho.TabIndex = 0;
            // 
            // pnlFiltros
            // 
            this.pnlFiltros.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlFiltros.Controls.Add(this.pnlInfoBanner);
            this.pnlFiltros.Controls.Add(this.pnlLateralPesquisa);
            this.pnlFiltros.Controls.Add(this.lblPin);
            this.pnlFiltros.Controls.Add(this.txtPin);
            this.pnlFiltros.Controls.Add(this.lblIncidente);
            this.pnlFiltros.Controls.Add(this.txtIncidente);
            this.pnlFiltros.Controls.Add(this.lblTipoRegisto);
            this.pnlFiltros.Controls.Add(this.cmbTipoRegisto);
            this.pnlFiltros.Controls.Add(this.lblApelido);
            this.pnlFiltros.Controls.Add(this.txtApelido);
            this.pnlFiltros.Controls.Add(this.lblNome);
            this.pnlFiltros.Controls.Add(this.txtNome);
            this.pnlFiltros.Controls.Add(this.lblSexo);
            this.pnlFiltros.Controls.Add(this.cmbSexo);
            this.pnlFiltros.Controls.Add(this.lblApos);
            this.pnlFiltros.Controls.Add(this.txtApos);
            this.pnlFiltros.Controls.Add(this.lblAntes);
            this.pnlFiltros.Controls.Add(this.txtAntes);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 56);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(960, 258);
            this.pnlFiltros.TabIndex = 1;
            // 
            // pnlInfoBanner
            // 
            this.pnlInfoBanner.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlInfoBanner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlInfoBanner.Controls.Add(this.lblInfoIcone);
            this.pnlInfoBanner.Controls.Add(this.lblInfoTexto);
            this.pnlInfoBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInfoBanner.Location = new System.Drawing.Point(0, 0);
            this.pnlInfoBanner.Name = "pnlInfoBanner";
            this.pnlInfoBanner.Size = new System.Drawing.Size(820, 34);
            this.pnlInfoBanner.TabIndex = 0;
            // 
            // lblInfoIcone
            // 
            this.lblInfoIcone.Font = new System.Drawing.Font("Georgia", 13F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblInfoIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblInfoIcone.Location = new System.Drawing.Point(10, 4);
            this.lblInfoIcone.Name = "lblInfoIcone";
            this.lblInfoIcone.Size = new System.Drawing.Size(26, 24);
            this.lblInfoIcone.TabIndex = 0;
            this.lblInfoIcone.Text = "i";
            this.lblInfoIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblInfoTexto
            // 
            this.lblInfoTexto.AutoSize = true;
            this.lblInfoTexto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInfoTexto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblInfoTexto.Location = new System.Drawing.Point(42, 8);
            this.lblInfoTexto.Name = "lblInfoTexto";
            this.lblInfoTexto.Size = new System.Drawing.Size(190, 15);
            this.lblInfoTexto.TabIndex = 1;
            this.lblInfoTexto.Text = "Introduza os dados demográficos";
            // 
            // pnlLateralPesquisa
            // 
            this.pnlLateralPesquisa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlLateralPesquisa.Controls.Add(this.lblLimite);
            this.pnlLateralPesquisa.Controls.Add(this.nudLimite);
            this.pnlLateralPesquisa.Controls.Add(this.btnPesquisar);
            this.pnlLateralPesquisa.Controls.Add(this.btnLimparPesquisa);
            this.pnlLateralPesquisa.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlLateralPesquisa.Location = new System.Drawing.Point(820, 0);
            this.pnlLateralPesquisa.Name = "pnlLateralPesquisa";
            this.pnlLateralPesquisa.Size = new System.Drawing.Size(140, 258);
            this.pnlLateralPesquisa.TabIndex = 1;
            // 
            // lblLimite
            // 
            this.lblLimite.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLimite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblLimite.Location = new System.Drawing.Point(14, 16);
            this.lblLimite.Name = "lblLimite";
            this.lblLimite.Size = new System.Drawing.Size(112, 18);
            this.lblLimite.TabIndex = 0;
            this.lblLimite.Text = "Limite de registos";
            this.lblLimite.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // nudLimite
            // 
            this.nudLimite.Location = new System.Drawing.Point(14, 38);
            this.nudLimite.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.nudLimite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudLimite.Name = "nudLimite";
            this.nudLimite.Size = new System.Drawing.Size(112, 23);
            this.nudLimite.TabIndex = 1;
            this.nudLimite.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPesquisar.ForeColor = System.Drawing.Color.White;
            this.btnPesquisar.Location = new System.Drawing.Point(14, 88);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(112, 32);
            this.btnPesquisar.TabIndex = 2;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            this.btnPesquisar.Click += new System.EventHandler(this.btnPesquisar_Click);
            // 
            // btnLimparPesquisa
            // 
            this.btnLimparPesquisa.BackColor = System.Drawing.Color.White;
            this.btnLimparPesquisa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLimparPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimparPesquisa.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLimparPesquisa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnLimparPesquisa.Location = new System.Drawing.Point(14, 128);
            this.btnLimparPesquisa.Name = "btnLimparPesquisa";
            this.btnLimparPesquisa.Size = new System.Drawing.Size(112, 30);
            this.btnLimparPesquisa.TabIndex = 3;
            this.btnLimparPesquisa.Text = "Limpar";
            this.btnLimparPesquisa.UseVisualStyleBackColor = false;
            this.btnLimparPesquisa.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // lblPin
            // 
            this.lblPin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPin.Location = new System.Drawing.Point(12, 42);
            this.lblPin.Name = "lblPin";
            this.lblPin.Size = new System.Drawing.Size(168, 22);
            this.lblPin.TabIndex = 2;
            this.lblPin.Text = "PIN da Pessoa";
            this.lblPin.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtPin
            // 
            this.txtPin.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPin.Location = new System.Drawing.Point(188, 42);
            this.txtPin.Name = "txtPin";
            this.txtPin.Size = new System.Drawing.Size(616, 23);
            this.txtPin.TabIndex = 3;
            // 
            // lblIncidente
            // 
            this.lblIncidente.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblIncidente.Location = new System.Drawing.Point(12, 69);
            this.lblIncidente.Name = "lblIncidente";
            this.lblIncidente.Size = new System.Drawing.Size(168, 22);
            this.lblIncidente.TabIndex = 4;
            this.lblIncidente.Text = "ID do Incidente";
            this.lblIncidente.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtIncidente
            // 
            this.txtIncidente.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtIncidente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIncidente.Location = new System.Drawing.Point(188, 69);
            this.txtIncidente.Name = "txtIncidente";
            this.txtIncidente.Size = new System.Drawing.Size(616, 23);
            this.txtIncidente.TabIndex = 5;
            // 
            // lblTipoRegisto
            // 
            this.lblTipoRegisto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTipoRegisto.Location = new System.Drawing.Point(12, 96);
            this.lblTipoRegisto.Name = "lblTipoRegisto";
            this.lblTipoRegisto.Size = new System.Drawing.Size(168, 22);
            this.lblTipoRegisto.TabIndex = 6;
            this.lblTipoRegisto.Text = "Tipo de Registo";
            this.lblTipoRegisto.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbTipoRegisto
            // 
            this.cmbTipoRegisto.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTipoRegisto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoRegisto.Items.AddRange(new object[] {
            "",
            "Criminal",
            "Civil",
            "Desconhecido",
            "Suspeito"});
            this.cmbTipoRegisto.Location = new System.Drawing.Point(188, 96);
            this.cmbTipoRegisto.Name = "cmbTipoRegisto";
            this.cmbTipoRegisto.Size = new System.Drawing.Size(616, 23);
            this.cmbTipoRegisto.TabIndex = 7;
            // 
            // lblApelido
            // 
            this.lblApelido.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApelido.Location = new System.Drawing.Point(12, 123);
            this.lblApelido.Name = "lblApelido";
            this.lblApelido.Size = new System.Drawing.Size(168, 22);
            this.lblApelido.TabIndex = 8;
            this.lblApelido.Text = "Apelido";
            this.lblApelido.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtApelido
            // 
            this.txtApelido.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtApelido.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApelido.Location = new System.Drawing.Point(188, 123);
            this.txtApelido.Name = "txtApelido";
            this.txtApelido.Size = new System.Drawing.Size(616, 23);
            this.txtApelido.TabIndex = 9;
            // 
            // lblNome
            // 
            this.lblNome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNome.Location = new System.Drawing.Point(12, 150);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(168, 22);
            this.lblNome.TabIndex = 10;
            this.lblNome.Text = "Nome Próprio";
            this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtNome
            // 
            this.txtNome.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtNome.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNome.Location = new System.Drawing.Point(188, 150);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(616, 23);
            this.txtNome.TabIndex = 11;
            // 
            // lblSexo
            // 
            this.lblSexo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSexo.Location = new System.Drawing.Point(12, 177);
            this.lblSexo.Name = "lblSexo";
            this.lblSexo.Size = new System.Drawing.Size(168, 22);
            this.lblSexo.TabIndex = 12;
            this.lblSexo.Text = "Sexo";
            this.lblSexo.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbSexo
            // 
            this.cmbSexo.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSexo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSexo.Items.AddRange(new object[] {
            "",
            "Masculino",
            "Feminino"});
            this.cmbSexo.Location = new System.Drawing.Point(188, 177);
            this.cmbSexo.Name = "cmbSexo";
            this.cmbSexo.Size = new System.Drawing.Size(616, 23);
            this.cmbSexo.TabIndex = 13;
            // 
            // lblApos
            // 
            this.lblApos.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblApos.Location = new System.Drawing.Point(12, 204);
            this.lblApos.Name = "lblApos";
            this.lblApos.Size = new System.Drawing.Size(168, 22);
            this.lblApos.TabIndex = 14;
            this.lblApos.Text = "Impressões Após (DD/MM/AAAA)";
            this.lblApos.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtApos
            // 
            this.txtApos.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtApos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtApos.ForeColor = System.Drawing.Color.Gray;
            this.txtApos.Location = new System.Drawing.Point(188, 204);
            this.txtApos.Name = "txtApos";
            this.txtApos.Size = new System.Drawing.Size(616, 23);
            this.txtApos.TabIndex = 15;
            this.txtApos.Text = "DD/MM/AAAA";
            // 
            // lblAntes
            // 
            this.lblAntes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAntes.Location = new System.Drawing.Point(12, 230);
            this.lblAntes.Name = "lblAntes";
            this.lblAntes.Size = new System.Drawing.Size(168, 22);
            this.lblAntes.TabIndex = 16;
            this.lblAntes.Text = "Impressões Antes (DD/MM/AAAA)";
            this.lblAntes.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtAntes
            // 
            this.txtAntes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtAntes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAntes.ForeColor = System.Drawing.Color.Gray;
            this.txtAntes.Location = new System.Drawing.Point(188, 230);
            this.txtAntes.Name = "txtAntes";
            this.txtAntes.Size = new System.Drawing.Size(616, 23);
            this.txtAntes.TabIndex = 17;
            this.txtAntes.Text = "DD/MM/AAAA";
            // 
            // dgvPessoas
            // 
            this.dgvPessoas.AllowUserToAddRows = false;
            this.dgvPessoas.AllowUserToDeleteRows = false;
            this.dgvPessoas.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(246)))), ((int)(((byte)(233)))));
            this.dgvPessoas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPessoas.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPessoas.BackgroundColor = System.Drawing.Color.White;
            this.dgvPessoas.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4);
            this.dgvPessoas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPessoas.ColumnHeadersHeight = 30;
            this.dgvPessoas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPessoas.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colApelido,
            this.colNome,
            this.colTipo,
            this.colSexo,
            this.colDataImpressoes,
            this.colDataNascimento,
            this.colDataRegisto,
            this.colOperador});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(175)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPessoas.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPessoas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvPessoas.EnableHeadersVisualStyles = false;
            this.dgvPessoas.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(220)))), ((int)(((byte)(205)))));
            this.dgvPessoas.Location = new System.Drawing.Point(0, 314);
            this.dgvPessoas.MultiSelect = false;
            this.dgvPessoas.Name = "dgvPessoas";
            this.dgvPessoas.ReadOnly = true;
            this.dgvPessoas.RowHeadersVisible = false;
            this.dgvPessoas.RowTemplate.Height = 26;
            this.dgvPessoas.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPessoas.Size = new System.Drawing.Size(960, 238);
            this.dgvPessoas.TabIndex = 2;
            this.dgvPessoas.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPessoas_CellDoubleClick);
            // 
            // colId
            // 
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colApelido
            // 
            this.colApelido.HeaderText = "Apelido";
            this.colApelido.Name = "colApelido";
            this.colApelido.ReadOnly = true;
            // 
            // colNome
            // 
            this.colNome.HeaderText = "Nome";
            this.colNome.Name = "colNome";
            this.colNome.ReadOnly = true;
            // 
            // colTipo
            // 
            this.colTipo.HeaderText = "Tipo de Registo";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            // 
            // colSexo
            // 
            this.colSexo.HeaderText = "Sexo";
            this.colSexo.Name = "colSexo";
            this.colSexo.ReadOnly = true;
            // 
            // colDataImpressoes
            // 
            this.colDataImpressoes.HeaderText = "Data Impressões";
            this.colDataImpressoes.Name = "colDataImpressoes";
            this.colDataImpressoes.ReadOnly = true;
            // 
            // colDataNascimento
            // 
            this.colDataNascimento.HeaderText = "Data Nasc.";
            this.colDataNascimento.Name = "colDataNascimento";
            this.colDataNascimento.ReadOnly = true;
            // 
            // colDataRegisto
            // 
            this.colDataRegisto.HeaderText = "Data Registo";
            this.colDataRegisto.Name = "colDataRegisto";
            this.colDataRegisto.ReadOnly = true;
            // 
            // colOperador
            // 
            this.colOperador.HeaderText = "Utilizador";
            this.colOperador.Name = "colOperador";
            this.colOperador.ReadOnly = true;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(239)))), ((int)(((byte)(224)))));
            this.pnlRodape.Controls.Add(this.lblEstado);
            this.pnlRodape.Controls.Add(this.btnAlterarAgencia);
            this.pnlRodape.Controls.Add(this.btnEliminar);
            this.pnlRodape.Controls.Add(this.btnLimpar);
            this.pnlRodape.Controls.Add(this.btnFechar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 552);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(960, 48);
            this.pnlRodape.TabIndex = 3;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblEstado.Location = new System.Drawing.Point(16, 16);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(61, 15);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "0 registos";
            // 
            // btnAlterarAgencia
            // 
            this.btnAlterarAgencia.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAlterarAgencia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAlterarAgencia.FlatAppearance.BorderSize = 0;
            this.btnAlterarAgencia.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAlterarAgencia.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnAlterarAgencia.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.btnAlterarAgencia.Location = new System.Drawing.Point(568, 10);
            this.btnAlterarAgencia.Name = "btnAlterarAgencia";
            this.btnAlterarAgencia.Size = new System.Drawing.Size(118, 28);
            this.btnAlterarAgencia.TabIndex = 1;
            this.btnAlterarAgencia.Text = "Alterar Agência";
            this.btnAlterarAgencia.UseVisualStyleBackColor = false;
            this.btnAlterarAgencia.Click += new System.EventHandler(this.btnAlterarAgencia_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(694, 10);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(82, 28);
            this.btnEliminar.TabIndex = 2;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpar
            // 
            this.btnLimpar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLimpar.BackColor = System.Drawing.Color.White;
            this.btnLimpar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLimpar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpar.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            this.btnLimpar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnLimpar.Location = new System.Drawing.Point(784, 10);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(76, 28);
            this.btnLimpar.TabIndex = 3;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = false;
            this.btnLimpar.Click += new System.EventHandler(this.btnLimpar_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnFechar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Bold);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(868, 10);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(76, 28);
            this.btnFechar.TabIndex = 4;
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // GestaoPessoasForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.CancelButton = this.btnFechar;
            this.ClientSize = new System.Drawing.Size(960, 600);
            this.Controls.Add(this.dgvPessoas);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(780, 500);
            this.Name = "GestaoPessoasForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Gestão de Pessoas";
            this.Load += new System.EventHandler(this.GestaoPessoasForm_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlInfoBanner.ResumeLayout(false);
            this.pnlInfoBanner.PerformLayout();
            this.pnlLateralPesquisa.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudLimite)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPessoas)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFileteVermelho;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Label lblBadge;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Panel pnlInfoBanner;
        private System.Windows.Forms.Label lblInfoIcone;
        private System.Windows.Forms.Label lblInfoTexto;
        private System.Windows.Forms.Panel pnlLateralPesquisa;
        private System.Windows.Forms.Label lblLimite;
        private System.Windows.Forms.NumericUpDown nudLimite;
        private System.Windows.Forms.Button btnPesquisar;
        private System.Windows.Forms.Button btnLimparPesquisa;
        private System.Windows.Forms.Label lblPin;
        private System.Windows.Forms.TextBox txtPin;
        private System.Windows.Forms.Label lblIncidente;
        private System.Windows.Forms.TextBox txtIncidente;
        private System.Windows.Forms.Label lblTipoRegisto;
        private System.Windows.Forms.ComboBox cmbTipoRegisto;
        private System.Windows.Forms.Label lblApelido;
        private System.Windows.Forms.TextBox txtApelido;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblSexo;
        private System.Windows.Forms.ComboBox cmbSexo;
        private System.Windows.Forms.Label lblApos;
        private System.Windows.Forms.TextBox txtApos;
        private System.Windows.Forms.Label lblAntes;
        private System.Windows.Forms.TextBox txtAntes;
        private System.Windows.Forms.DataGridView dgvPessoas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colApelido;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSexo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataImpressoes;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataNascimento;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDataRegisto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOperador;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnAlterarAgencia;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnFechar;
    }
}
