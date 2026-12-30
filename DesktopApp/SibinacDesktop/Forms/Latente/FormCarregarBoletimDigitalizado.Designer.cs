namespace SibinacDesktop.Forms.Latente
{
    partial class FormCarregarBoletimDigitalizado
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel _pnlTopo;
        private System.Windows.Forms.Panel _pnlFaixa;
        private System.Windows.Forms.Label _lblTit;
        private System.Windows.Forms.Label _lblSub;

        private System.Windows.Forms.Panel _pnlFiltros;
        private System.Windows.Forms.Label _lblBusca;
        private System.Windows.Forms.TextBox _txtPesquisa;
        private System.Windows.Forms.Label _lblEst;
        private System.Windows.Forms.ComboBox _cmbStatus;
        private System.Windows.Forms.Button _btnAtualizar;
        private System.Windows.Forms.Label _lblContador;

        private System.Windows.Forms.Panel _pnlRodape;
        private System.Windows.Forms.Button _btnEliminar;
        private System.Windows.Forms.Button _btnCancelar;
        private System.Windows.Forms.Button _btnCarregar;

        private System.Windows.Forms.Panel _pnlBody;
        private System.Windows.Forms.Panel _pnlPreview;
        private System.Windows.Forms.Label _lblPrevTit;
        private System.Windows.Forms.TableLayoutPanel _tblThumbs;
        private System.Windows.Forms.Label _lblFr;
        private System.Windows.Forms.Label _lblVs;
        private System.Windows.Forms.PictureBox _picPreviewFrente;
        private System.Windows.Forms.PictureBox _picPreviewVerso;
        private System.Windows.Forms.Label _lblDetTit;
        private System.Windows.Forms.Label _lblDetalheResumo;

        private System.Windows.Forms.Panel _pnlTabelaWrap;
        private System.Windows.Forms.DataGridView _grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNumero;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNome;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBI;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTipo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPaginas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPpi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colData;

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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCarregarBoletimDigitalizado));
            this._pnlTopo = new System.Windows.Forms.Panel();
            this._lblTit = new System.Windows.Forms.Label();
            this._lblSub = new System.Windows.Forms.Label();
            this._pnlFaixa = new System.Windows.Forms.Panel();
            this._pnlFiltros = new System.Windows.Forms.Panel();
            this._lblBusca = new System.Windows.Forms.Label();
            this._txtPesquisa = new System.Windows.Forms.TextBox();
            this._lblEst = new System.Windows.Forms.Label();
            this._cmbStatus = new System.Windows.Forms.ComboBox();
            this._btnAtualizar = new System.Windows.Forms.Button();
            this._lblContador = new System.Windows.Forms.Label();
            this._pnlRodape = new System.Windows.Forms.Panel();
            this._btnEliminar = new System.Windows.Forms.Button();
            this._btnCancelar = new System.Windows.Forms.Button();
            this._btnCarregar = new System.Windows.Forms.Button();
            this._pnlBody = new System.Windows.Forms.Panel();
            this._pnlTabelaWrap = new System.Windows.Forms.Panel();
            this._grid = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNumero = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBI = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTipo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPaginas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPpi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this._pnlPreview = new System.Windows.Forms.Panel();
            this._lblDetalheResumo = new System.Windows.Forms.Label();
            this._lblDetTit = new System.Windows.Forms.Label();
            this._tblThumbs = new System.Windows.Forms.TableLayoutPanel();
            this._lblFr = new System.Windows.Forms.Label();
            this._lblVs = new System.Windows.Forms.Label();
            this._picPreviewFrente = new System.Windows.Forms.PictureBox();
            this._picPreviewVerso = new System.Windows.Forms.PictureBox();
            this._lblPrevTit = new System.Windows.Forms.Label();
            this._pnlTopo.SuspendLayout();
            this._pnlFiltros.SuspendLayout();
            this._pnlRodape.SuspendLayout();
            this._pnlBody.SuspendLayout();
            this._pnlTabelaWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._grid)).BeginInit();
            this._pnlPreview.SuspendLayout();
            this._tblThumbs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewFrente)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewVerso)).BeginInit();
            this.SuspendLayout();
            // 
            // _pnlTopo
            // 
            this._pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._pnlTopo.Controls.Add(this._lblTit);
            this._pnlTopo.Controls.Add(this._lblSub);
            this._pnlTopo.Controls.Add(this._pnlFaixa);
            this._pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlTopo.Location = new System.Drawing.Point(0, 0);
            this._pnlTopo.Name = "_pnlTopo";
            this._pnlTopo.Size = new System.Drawing.Size(1213, 64);
            this._pnlTopo.TabIndex = 0;
            // 
            // _lblTit
            // 
            this._lblTit.AutoSize = true;
            this._lblTit.Font = new System.Drawing.Font("Segoe UI Semibold", 13.5F, System.Drawing.FontStyle.Bold);
            this._lblTit.ForeColor = System.Drawing.Color.White;
            this._lblTit.Location = new System.Drawing.Point(20, 10);
            this._lblTit.Name = "_lblTit";
            this._lblTit.Size = new System.Drawing.Size(466, 25);
            this._lblTit.TabIndex = 0;
            this._lblTit.Text = "BOLETINS DIGITALIZADOS  •  SELEÇÃO PARA CAPTURA";
            // 
            // _lblSub
            // 
            this._lblSub.AutoSize = true;
            this._lblSub.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this._lblSub.Location = new System.Drawing.Point(21, 36);
            this._lblSub.Name = "_lblSub";
            this._lblSub.Size = new System.Drawing.Size(571, 15);
            this._lblSub.TabIndex = 1;
            this._lblSub.Text = "Selecione um boletim digitalizado para carregar Frente, Verso e Dados Demográfico" +
    "s na Captura de Boletim";
            // 
            // _pnlFaixa
            // 
            this._pnlFaixa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._pnlFaixa.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlFaixa.Location = new System.Drawing.Point(0, 60);
            this._pnlFaixa.Name = "_pnlFaixa";
            this._pnlFaixa.Size = new System.Drawing.Size(1213, 4);
            this._pnlFaixa.TabIndex = 2;
            // 
            // _pnlFiltros
            // 
            this._pnlFiltros.BackColor = System.Drawing.Color.White;
            this._pnlFiltros.Controls.Add(this._lblBusca);
            this._pnlFiltros.Controls.Add(this._txtPesquisa);
            this._pnlFiltros.Controls.Add(this._lblEst);
            this._pnlFiltros.Controls.Add(this._cmbStatus);
            this._pnlFiltros.Controls.Add(this._btnAtualizar);
            this._pnlFiltros.Controls.Add(this._lblContador);
            this._pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this._pnlFiltros.Location = new System.Drawing.Point(0, 64);
            this._pnlFiltros.Name = "_pnlFiltros";
            this._pnlFiltros.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this._pnlFiltros.Size = new System.Drawing.Size(1213, 56);
            this._pnlFiltros.TabIndex = 1;
            // 
            // _lblBusca
            // 
            this._lblBusca.AutoSize = true;
            this._lblBusca.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblBusca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblBusca.Location = new System.Drawing.Point(16, 19);
            this._lblBusca.Name = "_lblBusca";
            this._lblBusca.Size = new System.Drawing.Size(62, 15);
            this._lblBusca.TabIndex = 0;
            this._lblBusca.Text = "Pesquisar:";
            // 
            // _txtPesquisa
            // 
            this._txtPesquisa.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this._txtPesquisa.Location = new System.Drawing.Point(88, 15);
            this._txtPesquisa.Name = "_txtPesquisa";
            this._txtPesquisa.Size = new System.Drawing.Size(340, 24);
            this._txtPesquisa.TabIndex = 1;
            // 
            // _lblEst
            // 
            this._lblEst.AutoSize = true;
            this._lblEst.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._lblEst.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblEst.Location = new System.Drawing.Point(448, 19);
            this._lblEst.Name = "_lblEst";
            this._lblEst.Size = new System.Drawing.Size(46, 15);
            this._lblEst.TabIndex = 2;
            this._lblEst.Text = "Estado:";
            // 
            // _cmbStatus
            // 
            this._cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._cmbStatus.Items.AddRange(new object[] {
            "Todos",
            "Digitalizado",
            "Capturado"});
            this._cmbStatus.Location = new System.Drawing.Point(502, 15);
            this._cmbStatus.Name = "_cmbStatus";
            this._cmbStatus.Size = new System.Drawing.Size(150, 23);
            this._cmbStatus.TabIndex = 3;
            // 
            // _btnAtualizar
            // 
            this._btnAtualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this._btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAtualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAtualizar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this._btnAtualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._btnAtualizar.Location = new System.Drawing.Point(666, 13);
            this._btnAtualizar.Name = "_btnAtualizar";
            this._btnAtualizar.Size = new System.Drawing.Size(110, 30);
            this._btnAtualizar.TabIndex = 4;
            this._btnAtualizar.Text = "↻  Atualizar";
            this._btnAtualizar.UseVisualStyleBackColor = false;
            // 
            // _lblContador
            // 
            this._lblContador.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._lblContador.Font = new System.Drawing.Font("Segoe UI Semibold", 8.8F, System.Drawing.FontStyle.Bold);
            this._lblContador.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblContador.Location = new System.Drawing.Point(893, 17);
            this._lblContador.Name = "_lblContador";
            this._lblContador.Size = new System.Drawing.Size(300, 22);
            this._lblContador.TabIndex = 5;
            this._lblContador.Text = "0 boletins encontrados";
            this._lblContador.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // _pnlRodape
            // 
            this._pnlRodape.BackColor = System.Drawing.Color.White;
            this._pnlRodape.Controls.Add(this._btnEliminar);
            this._pnlRodape.Controls.Add(this._btnCancelar);
            this._pnlRodape.Controls.Add(this._btnCarregar);
            this._pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._pnlRodape.Location = new System.Drawing.Point(0, 687);
            this._pnlRodape.Name = "_pnlRodape";
            this._pnlRodape.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this._pnlRodape.Size = new System.Drawing.Size(1213, 58);
            this._pnlRodape.TabIndex = 2;
            // 
            // _btnEliminar
            // 
            this._btnEliminar.BackColor = System.Drawing.Color.White;
            this._btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnEliminar.Enabled = false;
            this._btnEliminar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(180)))), ((int)(((byte)(180)))));
            this._btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnEliminar.Font = new System.Drawing.Font("Segoe UI", 8.8F, System.Drawing.FontStyle.Bold);
            this._btnEliminar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this._btnEliminar.Location = new System.Drawing.Point(16, 10);
            this._btnEliminar.Name = "_btnEliminar";
            this._btnEliminar.Size = new System.Drawing.Size(180, 38);
            this._btnEliminar.TabIndex = 0;
            this._btnEliminar.Text = "🗑  Eliminar Selecionado";
            this._btnEliminar.UseVisualStyleBackColor = false;
            // 
            // _btnCancelar
            // 
            this._btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCancelar.BackColor = System.Drawing.Color.White;
            this._btnCancelar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this._btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCancelar.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnCancelar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._btnCancelar.Location = new System.Drawing.Point(847, 10);
            this._btnCancelar.Name = "_btnCancelar";
            this._btnCancelar.Size = new System.Drawing.Size(125, 38);
            this._btnCancelar.TabIndex = 1;
            this._btnCancelar.Text = "✕  Cancelar";
            this._btnCancelar.UseVisualStyleBackColor = false;
            // 
            // _btnCarregar
            // 
            this._btnCarregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCarregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this._btnCarregar.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCarregar.Enabled = false;
            this._btnCarregar.FlatAppearance.BorderSize = 0;
            this._btnCarregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCarregar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._btnCarregar.ForeColor = System.Drawing.Color.White;
            this._btnCarregar.Location = new System.Drawing.Point(982, 10);
            this._btnCarregar.Name = "_btnCarregar";
            this._btnCarregar.Size = new System.Drawing.Size(215, 38);
            this._btnCarregar.TabIndex = 2;
            this._btnCarregar.Text = "✔  Carregar para Captura";
            this._btnCarregar.UseVisualStyleBackColor = false;
            // 
            // _pnlBody
            // 
            this._pnlBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this._pnlBody.Controls.Add(this._pnlTabelaWrap);
            this._pnlBody.Controls.Add(this._pnlPreview);
            this._pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlBody.Location = new System.Drawing.Point(0, 120);
            this._pnlBody.Name = "_pnlBody";
            this._pnlBody.Padding = new System.Windows.Forms.Padding(12);
            this._pnlBody.Size = new System.Drawing.Size(1213, 567);
            this._pnlBody.TabIndex = 3;
            // 
            // _pnlTabelaWrap
            // 
            this._pnlTabelaWrap.BackColor = System.Drawing.Color.Transparent;
            this._pnlTabelaWrap.Controls.Add(this._grid);
            this._pnlTabelaWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this._pnlTabelaWrap.Location = new System.Drawing.Point(12, 12);
            this._pnlTabelaWrap.Name = "_pnlTabelaWrap";
            this._pnlTabelaWrap.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this._pnlTabelaWrap.Size = new System.Drawing.Size(819, 543);
            this._pnlTabelaWrap.TabIndex = 1;
            // 
            // _grid
            // 
            this._grid.AllowUserToAddRows = false;
            this._grid.AllowUserToDeleteRows = false;
            this._grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this._grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this._grid.BackgroundColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            this._grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this._grid.ColumnHeadersHeight = 34;
            this._grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colNumero,
            this.colNome,
            this.colBI,
            this.colTipo,
            this.colPaginas,
            this.colPpi,
            this.colStatus,
            this.colData});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(239)))), ((int)(((byte)(249)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this._grid.DefaultCellStyle = dataGridViewCellStyle3;
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.EnableHeadersVisualStyles = false;
            this._grid.Font = new System.Drawing.Font("Segoe UI", 8.6F);
            this._grid.Location = new System.Drawing.Point(0, 0);
            this._grid.MultiSelect = false;
            this._grid.Name = "_grid";
            this._grid.ReadOnly = true;
            this._grid.RowHeadersVisible = false;
            this._grid.RowTemplate.Height = 30;
            this._grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this._grid.Size = new System.Drawing.Size(809, 543);
            this._grid.TabIndex = 0;
            // 
            // colId
            // 
            this.colId.FillWeight = 32F;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colNumero
            // 
            this.colNumero.FillWeight = 95F;
            this.colNumero.HeaderText = "Nº Registo";
            this.colNumero.Name = "colNumero";
            this.colNumero.ReadOnly = true;
            // 
            // colNome
            // 
            this.colNome.FillWeight = 135F;
            this.colNome.HeaderText = "Nome Completo";
            this.colNome.Name = "colNome";
            this.colNome.ReadOnly = true;
            // 
            // colBI
            // 
            this.colBI.FillWeight = 75F;
            this.colBI.HeaderText = "Nº BI";
            this.colBI.Name = "colBI";
            this.colBI.ReadOnly = true;
            // 
            // colTipo
            // 
            this.colTipo.FillWeight = 72F;
            this.colTipo.HeaderText = "Boletim";
            this.colTipo.Name = "colTipo";
            this.colTipo.ReadOnly = true;
            // 
            // colPaginas
            // 
            this.colPaginas.FillWeight = 68F;
            this.colPaginas.HeaderText = "Páginas";
            this.colPaginas.Name = "colPaginas";
            this.colPaginas.ReadOnly = true;
            // 
            // colPpi
            // 
            this.colPpi.FillWeight = 36F;
            this.colPpi.HeaderText = "PPI";
            this.colPpi.Name = "colPpi";
            this.colPpi.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.FillWeight = 65F;
            this.colStatus.HeaderText = "Estado";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // colData
            // 
            this.colData.FillWeight = 78F;
            this.colData.HeaderText = "Data";
            this.colData.Name = "colData";
            this.colData.ReadOnly = true;
            // 
            // _pnlPreview
            // 
            this._pnlPreview.BackColor = System.Drawing.Color.White;
            this._pnlPreview.Controls.Add(this._lblDetalheResumo);
            this._pnlPreview.Controls.Add(this._lblDetTit);
            this._pnlPreview.Controls.Add(this._tblThumbs);
            this._pnlPreview.Controls.Add(this._lblPrevTit);
            this._pnlPreview.Dock = System.Windows.Forms.DockStyle.Right;
            this._pnlPreview.Location = new System.Drawing.Point(831, 12);
            this._pnlPreview.Name = "_pnlPreview";
            this._pnlPreview.Padding = new System.Windows.Forms.Padding(12);
            this._pnlPreview.Size = new System.Drawing.Size(410, 543);
            this._pnlPreview.TabIndex = 0;
            // 
            // _lblDetalheResumo
            // 
            this._lblDetalheResumo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this._lblDetalheResumo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblDetalheResumo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this._lblDetalheResumo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this._lblDetalheResumo.Location = new System.Drawing.Point(12, 314);
            this._lblDetalheResumo.Name = "_lblDetalheResumo";
            this._lblDetalheResumo.Padding = new System.Windows.Forms.Padding(10);
            this._lblDetalheResumo.Size = new System.Drawing.Size(346, 217);
            this._lblDetalheResumo.TabIndex = 3;
            this._lblDetalheResumo.Text = "Selecione um boletim na lista para visualizar os detalhes e as imagens frente e v" +
    "erso.";
            // 
            // _lblDetTit
            // 
            this._lblDetTit.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblDetTit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.2F, System.Drawing.FontStyle.Bold);
            this._lblDetTit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblDetTit.Location = new System.Drawing.Point(12, 288);
            this._lblDetTit.Name = "_lblDetTit";
            this._lblDetTit.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this._lblDetTit.Size = new System.Drawing.Size(346, 26);
            this._lblDetTit.TabIndex = 2;
            this._lblDetTit.Text = "Dados Demográficos do Registo";
            // 
            // _tblThumbs
            // 
            this._tblThumbs.ColumnCount = 2;
            this._tblThumbs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tblThumbs.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this._tblThumbs.Controls.Add(this._lblFr, 0, 0);
            this._tblThumbs.Controls.Add(this._lblVs, 1, 0);
            this._tblThumbs.Controls.Add(this._picPreviewFrente, 0, 1);
            this._tblThumbs.Controls.Add(this._picPreviewVerso, 1, 1);
            this._tblThumbs.Dock = System.Windows.Forms.DockStyle.Top;
            this._tblThumbs.Location = new System.Drawing.Point(12, 38);
            this._tblThumbs.Name = "_tblThumbs";
            this._tblThumbs.RowCount = 2;
            this._tblThumbs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this._tblThumbs.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._tblThumbs.Size = new System.Drawing.Size(346, 250);
            this._tblThumbs.TabIndex = 1;
            // 
            // _lblFr
            // 
            this._lblFr.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblFr.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblFr.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblFr.Location = new System.Drawing.Point(3, 0);
            this._lblFr.Name = "_lblFr";
            this._lblFr.Size = new System.Drawing.Size(167, 22);
            this._lblFr.TabIndex = 0;
            this._lblFr.Text = "FRENTE";
            this._lblFr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _lblVs
            // 
            this._lblVs.Dock = System.Windows.Forms.DockStyle.Fill;
            this._lblVs.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold);
            this._lblVs.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this._lblVs.Location = new System.Drawing.Point(176, 0);
            this._lblVs.Name = "_lblVs";
            this._lblVs.Size = new System.Drawing.Size(167, 22);
            this._lblVs.TabIndex = 1;
            this._lblVs.Text = "VERSO";
            this._lblVs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // _picPreviewFrente
            // 
            this._picPreviewFrente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._picPreviewFrente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picPreviewFrente.Dock = System.Windows.Forms.DockStyle.Fill;
            this._picPreviewFrente.Location = new System.Drawing.Point(4, 26);
            this._picPreviewFrente.Margin = new System.Windows.Forms.Padding(4);
            this._picPreviewFrente.Name = "_picPreviewFrente";
            this._picPreviewFrente.Size = new System.Drawing.Size(165, 220);
            this._picPreviewFrente.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picPreviewFrente.TabIndex = 2;
            this._picPreviewFrente.TabStop = false;
            // 
            // _picPreviewVerso
            // 
            this._picPreviewVerso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this._picPreviewVerso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._picPreviewVerso.Dock = System.Windows.Forms.DockStyle.Fill;
            this._picPreviewVerso.Location = new System.Drawing.Point(177, 26);
            this._picPreviewVerso.Margin = new System.Windows.Forms.Padding(4);
            this._picPreviewVerso.Name = "_picPreviewVerso";
            this._picPreviewVerso.Size = new System.Drawing.Size(165, 220);
            this._picPreviewVerso.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this._picPreviewVerso.TabIndex = 3;
            this._picPreviewVerso.TabStop = false;
            // 
            // _lblPrevTit
            // 
            this._lblPrevTit.Dock = System.Windows.Forms.DockStyle.Top;
            this._lblPrevTit.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this._lblPrevTit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this._lblPrevTit.Location = new System.Drawing.Point(12, 12);
            this._lblPrevTit.Name = "_lblPrevTit";
            this._lblPrevTit.Size = new System.Drawing.Size(346, 26);
            this._lblPrevTit.TabIndex = 0;
            this._lblPrevTit.Text = "Pré-visualização (Frente & Verso)";
            // 
            // FormCarregarBoletimDigitalizado
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1360, 820);
            this.Controls.Add(this._pnlBody);
            this.Controls.Add(this._pnlRodape);
            this.Controls.Add(this._pnlFiltros);
            this.Controls.Add(this._pnlTopo);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1120, 720);
            this.Name = "FormCarregarBoletimDigitalizado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Carregar Boletins Digitalizados";
            this._pnlTopo.ResumeLayout(false);
            this._pnlTopo.PerformLayout();
            this._pnlFiltros.ResumeLayout(false);
            this._pnlFiltros.PerformLayout();
            this._pnlRodape.ResumeLayout(false);
            this._pnlBody.ResumeLayout(false);
            this._pnlTabelaWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._grid)).EndInit();
            this._pnlPreview.ResumeLayout(false);
            this._tblThumbs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewFrente)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._picPreviewVerso)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
    }
}
