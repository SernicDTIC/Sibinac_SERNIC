using System;
using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class PeritoDashboardForm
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
            this.pnlTopHeader = new System.Windows.Forms.Panel();
            this.btnSairSessao = new System.Windows.Forms.Button();
            this.lblUsuarioLogado = new System.Windows.Forms.Label();
            this.lblBreadcrumb = new System.Windows.Forms.Label();
            this.lblSistemaTitulo = new System.Windows.Forms.Label();
            this.pnlLeftFilter = new System.Windows.Forms.Panel();
            this.grpFiltros = new System.Windows.Forms.GroupBox();
            this.btnLimparFiltro = new System.Windows.Forms.Button();
            this.btnAplicarFiltro = new System.Windows.Forms.Button();
            this.txtFiltroUsuario = new System.Windows.Forms.TextBox();
            this.lblFiltroUsuario = new System.Windows.Forms.Label();
            this.cmbFiltroPrioridade = new System.Windows.Forms.ComboBox();
            this.lblFiltroPrioridade = new System.Windows.Forms.Label();
            this.cmbFiltroOrigem = new System.Windows.Forms.ComboBox();
            this.lblFiltroOrigem = new System.Windows.Forms.Label();
            this.cmbFiltroTipo = new System.Windows.Forms.ComboBox();
            this.lblFiltroTipo = new System.Windows.Forms.Label();
            this.txtFiltroId = new System.Windows.Forms.TextBox();
            this.lblFiltroId = new System.Windows.Forms.Label();
            this.treeFilas = new System.Windows.Forms.TreeView();
            this.lblTreeTitle = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.dgvCasos = new System.Windows.Forms.DataGridView();
            this.pnlTopGridHeader = new System.Windows.Forms.Panel();
            this.btnAbrirCasoSelecionado = new System.Windows.Forms.Button();
            this.lblOrigemResumo = new System.Windows.Forms.Label();
            this.lblListaTrabalhoTitulo = new System.Windows.Forms.Label();
            this.pnlChartCanvas = new System.Windows.Forms.Panel();
            this.pnlChartHeader = new System.Windows.Forms.Panel();
            this.lblChartLegend = new System.Windows.Forms.Label();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.pnlMiddleBar = new System.Windows.Forms.Panel();
            this.btnActualizar = new System.Windows.Forms.Button();
            this.lblTotalSelecionado = new System.Windows.Forms.Label();
            this.pnlTopHeader.SuspendLayout();
            this.pnlLeftFilter.SuspendLayout();
            this.grpFiltros.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).BeginInit();
            this.pnlTopGridHeader.SuspendLayout();
            this.pnlChartHeader.SuspendLayout();
            this.pnlMiddleBar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopHeader
            // 
            this.pnlTopHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(56)))));
            this.pnlTopHeader.Controls.Add(this.btnSairSessao);
            this.pnlTopHeader.Controls.Add(this.lblUsuarioLogado);
            this.pnlTopHeader.Controls.Add(this.lblBreadcrumb);
            this.pnlTopHeader.Controls.Add(this.lblSistemaTitulo);
            this.pnlTopHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopHeader.Name = "pnlTopHeader";
            this.pnlTopHeader.Size = new System.Drawing.Size(1366, 46);
            this.pnlTopHeader.TabIndex = 0;
            // 
            // btnSairSessao
            // 
            this.btnSairSessao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSairSessao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(45)))), ((int)(((byte)(55)))));
            this.btnSairSessao.FlatAppearance.BorderSize = 0;
            this.btnSairSessao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSairSessao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSairSessao.ForeColor = System.Drawing.Color.White;
            this.btnSairSessao.Location = new System.Drawing.Point(1272, 9);
            this.btnSairSessao.Name = "btnSairSessao";
            this.btnSairSessao.Size = new System.Drawing.Size(80, 28);
            this.btnSairSessao.TabIndex = 0;
            this.btnSairSessao.Text = "Terminar";
            this.btnSairSessao.UseVisualStyleBackColor = false;
            this.btnSairSessao.Click += new System.EventHandler(this.btnSairSessao_Click);
            // 
            // lblUsuarioLogado
            // 
            this.lblUsuarioLogado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUsuarioLogado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUsuarioLogado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(235)))), ((int)(((byte)(245)))));
            this.lblUsuarioLogado.Location = new System.Drawing.Point(940, 14);
            this.lblUsuarioLogado.Name = "lblUsuarioLogado";
            this.lblUsuarioLogado.Size = new System.Drawing.Size(320, 18);
            this.lblUsuarioLogado.TabIndex = 1;
            this.lblUsuarioLogado.Text = "Perito: berta.chindie (Berta Chindie) | SERNIC-DPM";
            this.lblUsuarioLogado.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblBreadcrumb
            // 
            this.lblBreadcrumb.AutoSize = true;
            this.lblBreadcrumb.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBreadcrumb.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(200)))), ((int)(((byte)(230)))));
            this.lblBreadcrumb.Location = new System.Drawing.Point(295, 14);
            this.lblBreadcrumb.Name = "lblBreadcrumb";
            this.lblBreadcrumb.Size = new System.Drawing.Size(272, 17);
            this.lblBreadcrumb.TabIndex = 2;
            this.lblBreadcrumb.Text = "Gestão de Pessoas  >  Fila de Análise Pericial";
            // 
            // lblSistemaTitulo
            // 
            this.lblSistemaTitulo.AutoSize = true;
            this.lblSistemaTitulo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblSistemaTitulo.ForeColor = System.Drawing.Color.White;
            this.lblSistemaTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblSistemaTitulo.Name = "lblSistemaTitulo";
            this.lblSistemaTitulo.Size = new System.Drawing.Size(263, 20);
            this.lblSistemaTitulo.TabIndex = 3;
            this.lblSistemaTitulo.Text = "SIBINAC | SERNIC — Revisor Pericial";
            // 
            // pnlLeftFilter
            // 
            this.pnlLeftFilter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.pnlLeftFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLeftFilter.Controls.Add(this.grpFiltros);
            this.pnlLeftFilter.Controls.Add(this.treeFilas);
            this.pnlLeftFilter.Controls.Add(this.lblTreeTitle);
            this.pnlLeftFilter.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeftFilter.Location = new System.Drawing.Point(0, 46);
            this.pnlLeftFilter.Name = "pnlLeftFilter";
            this.pnlLeftFilter.Size = new System.Drawing.Size(258, 722);
            this.pnlLeftFilter.TabIndex = 2;
            // 
            // grpFiltros
            // 
            this.grpFiltros.Controls.Add(this.btnLimparFiltro);
            this.grpFiltros.Controls.Add(this.btnAplicarFiltro);
            this.grpFiltros.Controls.Add(this.txtFiltroUsuario);
            this.grpFiltros.Controls.Add(this.lblFiltroUsuario);
            this.grpFiltros.Controls.Add(this.cmbFiltroPrioridade);
            this.grpFiltros.Controls.Add(this.lblFiltroPrioridade);
            this.grpFiltros.Controls.Add(this.cmbFiltroOrigem);
            this.grpFiltros.Controls.Add(this.lblFiltroOrigem);
            this.grpFiltros.Controls.Add(this.cmbFiltroTipo);
            this.grpFiltros.Controls.Add(this.lblFiltroTipo);
            this.grpFiltros.Controls.Add(this.txtFiltroId);
            this.grpFiltros.Controls.Add(this.lblFiltroId);
            this.grpFiltros.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFiltros.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpFiltros.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.grpFiltros.Location = new System.Drawing.Point(0, 263);
            this.grpFiltros.Name = "grpFiltros";
            this.grpFiltros.Padding = new System.Windows.Forms.Padding(10);
            this.grpFiltros.Size = new System.Drawing.Size(256, 457);
            this.grpFiltros.TabIndex = 0;
            this.grpFiltros.TabStop = false;
            this.grpFiltros.Text = "Filtros de Pesquisa";
            // 
            // btnLimparFiltro
            // 
            this.btnLimparFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnLimparFiltro.FlatAppearance.BorderSize = 0;
            this.btnLimparFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimparFiltro.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnLimparFiltro.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnLimparFiltro.Location = new System.Drawing.Point(132, 282);
            this.btnLimparFiltro.Name = "btnLimparFiltro";
            this.btnLimparFiltro.Size = new System.Drawing.Size(110, 30);
            this.btnLimparFiltro.TabIndex = 0;
            this.btnLimparFiltro.Text = "Limpar";
            this.btnLimparFiltro.UseVisualStyleBackColor = false;
            this.btnLimparFiltro.Click += new System.EventHandler(this.btnLimparFiltro_Click);
            // 
            // btnAplicarFiltro
            // 
            this.btnAplicarFiltro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnAplicarFiltro.FlatAppearance.BorderSize = 0;
            this.btnAplicarFiltro.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAplicarFiltro.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAplicarFiltro.ForeColor = System.Drawing.Color.White;
            this.btnAplicarFiltro.Location = new System.Drawing.Point(12, 282);
            this.btnAplicarFiltro.Name = "btnAplicarFiltro";
            this.btnAplicarFiltro.Size = new System.Drawing.Size(110, 30);
            this.btnAplicarFiltro.TabIndex = 1;
            this.btnAplicarFiltro.Text = "Filtrar";
            this.btnAplicarFiltro.UseVisualStyleBackColor = false;
            this.btnAplicarFiltro.Click += new System.EventHandler(this.btnAplicarFiltro_Click);
            // 
            // txtFiltroUsuario
            // 
            this.txtFiltroUsuario.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFiltroUsuario.Location = new System.Drawing.Point(12, 244);
            this.txtFiltroUsuario.Name = "txtFiltroUsuario";
            this.txtFiltroUsuario.Size = new System.Drawing.Size(230, 23);
            this.txtFiltroUsuario.TabIndex = 2;
            // 
            // lblFiltroUsuario
            // 
            this.lblFiltroUsuario.AutoSize = true;
            this.lblFiltroUsuario.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltroUsuario.Location = new System.Drawing.Point(12, 226);
            this.lblFiltroUsuario.Name = "lblFiltroUsuario";
            this.lblFiltroUsuario.Size = new System.Drawing.Size(121, 15);
            this.lblFiltroUsuario.TabIndex = 3;
            this.lblFiltroUsuario.Text = "Operador de Captura:";
            // 
            // cmbFiltroPrioridade
            // 
            this.cmbFiltroPrioridade.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroPrioridade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroPrioridade.Items.AddRange(new object[] {
            "Todas",
            "4 - Normal",
            "6 - Alta",
            "8 - Urgente"});
            this.cmbFiltroPrioridade.Location = new System.Drawing.Point(12, 194);
            this.cmbFiltroPrioridade.Name = "cmbFiltroPrioridade";
            this.cmbFiltroPrioridade.Size = new System.Drawing.Size(230, 23);
            this.cmbFiltroPrioridade.TabIndex = 4;
            // 
            // lblFiltroPrioridade
            // 
            this.lblFiltroPrioridade.AutoSize = true;
            this.lblFiltroPrioridade.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltroPrioridade.Location = new System.Drawing.Point(12, 176);
            this.lblFiltroPrioridade.Name = "lblFiltroPrioridade";
            this.lblFiltroPrioridade.Size = new System.Drawing.Size(64, 15);
            this.lblFiltroPrioridade.TabIndex = 5;
            this.lblFiltroPrioridade.Text = "Prioridade:";
            // 
            // cmbFiltroOrigem
            // 
            this.cmbFiltroOrigem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroOrigem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroOrigem.Items.AddRange(new object[] {
            "Todas",
            "Scanner",
            "NIST",
            "Imagem"});
            this.cmbFiltroOrigem.Location = new System.Drawing.Point(12, 144);
            this.cmbFiltroOrigem.Name = "cmbFiltroOrigem";
            this.cmbFiltroOrigem.Size = new System.Drawing.Size(230, 23);
            this.cmbFiltroOrigem.TabIndex = 6;
            // 
            // lblFiltroOrigem
            // 
            this.lblFiltroOrigem.AutoSize = true;
            this.lblFiltroOrigem.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltroOrigem.Location = new System.Drawing.Point(12, 126);
            this.lblFiltroOrigem.Name = "lblFiltroOrigem";
            this.lblFiltroOrigem.Size = new System.Drawing.Size(121, 15);
            this.lblFiltroOrigem.TabIndex = 7;
            this.lblFiltroOrigem.Text = "Origem de Aquisição:";
            // 
            // cmbFiltroTipo
            // 
            this.cmbFiltroTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFiltroTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbFiltroTipo.Items.AddRange(new object[] {
            "Todos",
            "Crime",
            "Pedido de Emprego",
            "Licença de Arma de Fogo"});
            this.cmbFiltroTipo.Location = new System.Drawing.Point(12, 94);
            this.cmbFiltroTipo.Name = "cmbFiltroTipo";
            this.cmbFiltroTipo.Size = new System.Drawing.Size(230, 23);
            this.cmbFiltroTipo.TabIndex = 8;
            // 
            // lblFiltroTipo
            // 
            this.lblFiltroTipo.AutoSize = true;
            this.lblFiltroTipo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltroTipo.Location = new System.Drawing.Point(12, 76);
            this.lblFiltroTipo.Name = "lblFiltroTipo";
            this.lblFiltroTipo.Size = new System.Drawing.Size(92, 15);
            this.lblFiltroTipo.TabIndex = 9;
            this.lblFiltroTipo.Text = "Tipo de Registo:";
            // 
            // txtFiltroId
            // 
            this.txtFiltroId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtFiltroId.Location = new System.Drawing.Point(12, 44);
            this.txtFiltroId.Name = "txtFiltroId";
            this.txtFiltroId.Size = new System.Drawing.Size(230, 23);
            this.txtFiltroId.TabIndex = 10;
            // 
            // lblFiltroId
            // 
            this.lblFiltroId.AutoSize = true;
            this.lblFiltroId.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblFiltroId.Location = new System.Drawing.Point(12, 26);
            this.lblFiltroId.Name = "lblFiltroId";
            this.lblFiltroId.Size = new System.Drawing.Size(82, 15);
            this.lblFiltroId.TabIndex = 11;
            this.lblFiltroId.Text = "ID do Boletim:";
            // 
            // treeFilas
            // 
            this.treeFilas.BackColor = System.Drawing.Color.White;
            this.treeFilas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.treeFilas.Dock = System.Windows.Forms.DockStyle.Top;
            this.treeFilas.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.treeFilas.FullRowSelect = true;
            this.treeFilas.HideSelection = false;
            this.treeFilas.Location = new System.Drawing.Point(0, 28);
            this.treeFilas.Name = "treeFilas";
            this.treeFilas.Size = new System.Drawing.Size(256, 235);
            this.treeFilas.TabIndex = 1;
            this.treeFilas.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeFilas_AfterSelect);
            // 
            // lblTreeTitle
            // 
            this.lblTreeTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(222)))), ((int)(((byte)(232)))));
            this.lblTreeTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTreeTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTreeTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTreeTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTreeTitle.Name = "lblTreeTitle";
            this.lblTreeTitle.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblTreeTitle.Size = new System.Drawing.Size(256, 28);
            this.lblTreeTitle.TabIndex = 2;
            this.lblTreeTitle.Text = "Filas de Trabalho (Categorias)";
            this.lblTreeTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(258, 46);
            this.splitMain.Name = "splitMain";
            this.splitMain.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.dgvCasos);
            this.splitMain.Panel1.Controls.Add(this.pnlTopGridHeader);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.pnlChartCanvas);
            this.splitMain.Panel2.Controls.Add(this.pnlChartHeader);
            this.splitMain.Panel2.Controls.Add(this.pnlMiddleBar);
            this.splitMain.Size = new System.Drawing.Size(1010, 722);
            this.splitMain.SplitterDistance = 370;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // dgvCasos
            // 
            this.dgvCasos.AllowUserToAddRows = false;
            this.dgvCasos.AllowUserToDeleteRows = false;
            this.dgvCasos.AllowUserToResizeRows = false;
            this.dgvCasos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCasos.BackgroundColor = System.Drawing.Color.White;
            this.dgvCasos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCasos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCasos.ColumnHeadersHeight = 32;
            this.dgvCasos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCasos.EnableHeadersVisualStyles = false;
            this.dgvCasos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.dgvCasos.Location = new System.Drawing.Point(0, 36);
            this.dgvCasos.MultiSelect = false;
            this.dgvCasos.Name = "dgvCasos";
            this.dgvCasos.ReadOnly = true;
            this.dgvCasos.RowHeadersVisible = false;
            this.dgvCasos.RowTemplate.Height = 28;
            this.dgvCasos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCasos.Size = new System.Drawing.Size(1010, 334);
            this.dgvCasos.TabIndex = 0;
            this.dgvCasos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCasos_CellDoubleClick);
            // 
            // pnlTopGridHeader
            // 
            this.pnlTopGridHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(235)))), ((int)(((byte)(242)))));
            this.pnlTopGridHeader.Controls.Add(this.btnAbrirCasoSelecionado);
            this.pnlTopGridHeader.Controls.Add(this.lblOrigemResumo);
            this.pnlTopGridHeader.Controls.Add(this.lblListaTrabalhoTitulo);
            this.pnlTopGridHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopGridHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlTopGridHeader.Name = "pnlTopGridHeader";
            this.pnlTopGridHeader.Size = new System.Drawing.Size(1010, 36);
            this.pnlTopGridHeader.TabIndex = 1;
            // 
            // btnAbrirCasoSelecionado
            // 
            this.btnAbrirCasoSelecionado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAbrirCasoSelecionado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnAbrirCasoSelecionado.FlatAppearance.BorderSize = 0;
            this.btnAbrirCasoSelecionado.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirCasoSelecionado.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirCasoSelecionado.ForeColor = System.Drawing.Color.White;
            this.btnAbrirCasoSelecionado.Location = new System.Drawing.Point(842, 4);
            this.btnAbrirCasoSelecionado.Name = "btnAbrirCasoSelecionado";
            this.btnAbrirCasoSelecionado.Size = new System.Drawing.Size(156, 28);
            this.btnAbrirCasoSelecionado.TabIndex = 0;
            this.btnAbrirCasoSelecionado.Text = "Analisar Caso Selecionado";
            this.btnAbrirCasoSelecionado.UseVisualStyleBackColor = false;
            this.btnAbrirCasoSelecionado.Click += new System.EventHandler(this.btnAbrirCasoSelecionado_Click);
            // 
            // lblOrigemResumo
            // 
            this.lblOrigemResumo.AutoSize = true;
            this.lblOrigemResumo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblOrigemResumo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblOrigemResumo.Location = new System.Drawing.Point(375, 10);
            this.lblOrigemResumo.Name = "lblOrigemResumo";
            this.lblOrigemResumo.Size = new System.Drawing.Size(463, 15);
            this.lblOrigemResumo.TabIndex = 1;
            this.lblOrigemResumo.Text = "Clique num pilar do gráfico abaixo para filtrar ou dê duplo clique no caso para a" +
    "nalisar";
            // 
            // lblListaTrabalhoTitulo
            // 
            this.lblListaTrabalhoTitulo.AutoSize = true;
            this.lblListaTrabalhoTitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblListaTrabalhoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblListaTrabalhoTitulo.Location = new System.Drawing.Point(10, 9);
            this.lblListaTrabalhoTitulo.Name = "lblListaTrabalhoTitulo";
            this.lblListaTrabalhoTitulo.Size = new System.Drawing.Size(288, 17);
            this.lblListaTrabalhoTitulo.TabIndex = 2;
            this.lblListaTrabalhoTitulo.Text = "Lista de Trabalho — Todas as Filas Pendentes";
            // 
            // pnlChartCanvas
            // 
            this.pnlChartCanvas.BackColor = System.Drawing.Color.White;
            this.pnlChartCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCanvas.Location = new System.Drawing.Point(0, 64);
            this.pnlChartCanvas.Name = "pnlChartCanvas";
            this.pnlChartCanvas.Size = new System.Drawing.Size(1010, 282);
            this.pnlChartCanvas.TabIndex = 0;
            this.pnlChartCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChartCanvas_Paint);
            this.pnlChartCanvas.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pnlChartCanvas_MouseClick);
            this.pnlChartCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlChartCanvas_MouseMove);
            // 
            // pnlChartHeader
            // 
            this.pnlChartHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlChartHeader.Controls.Add(this.lblChartLegend);
            this.pnlChartHeader.Controls.Add(this.lblChartTitle);
            this.pnlChartHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlChartHeader.Location = new System.Drawing.Point(0, 36);
            this.pnlChartHeader.Name = "pnlChartHeader";
            this.pnlChartHeader.Size = new System.Drawing.Size(1010, 28);
            this.pnlChartHeader.TabIndex = 1;
            // 
            // lblChartLegend
            // 
            this.lblChartLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblChartLegend.AutoSize = true;
            this.lblChartLegend.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblChartLegend.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.lblChartLegend.Location = new System.Drawing.Point(565, 7);
            this.lblChartLegend.Name = "lblChartLegend";
            this.lblChartLegend.Size = new System.Drawing.Size(502, 13);
            this.lblChartLegend.TabIndex = 0;
            this.lblChartLegend.Text = "Cores dinâmicas:  ■ 0 (Vazio)   ■ 1-3 (Baixo)   ■ 4-8 (Moderado)   ■ 9-14 (Elevad" +
    "o)   ■ 15+ (Crítico)";
            // 
            // lblChartTitle
            // 
            this.lblChartTitle.AutoSize = true;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.lblChartTitle.Location = new System.Drawing.Point(12, 6);
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(412, 15);
            this.lblChartTitle.TabIndex = 1;
            this.lblChartTitle.Text = "Filas Pendentes por Categoria (Clique numa barra para filtrar a lista acima)";
            // 
            // pnlMiddleBar
            // 
            this.pnlMiddleBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(220)))), ((int)(((byte)(228)))));
            this.pnlMiddleBar.Controls.Add(this.btnActualizar);
            this.pnlMiddleBar.Controls.Add(this.lblTotalSelecionado);
            this.pnlMiddleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMiddleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlMiddleBar.Name = "pnlMiddleBar";
            this.pnlMiddleBar.Size = new System.Drawing.Size(1010, 36);
            this.pnlMiddleBar.TabIndex = 2;
            // 
            // btnActualizar
            // 
            this.btnActualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualizar.BackColor = System.Drawing.Color.White;
            this.btnActualizar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnActualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActualizar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnActualizar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnActualizar.Location = new System.Drawing.Point(906, 5);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(92, 26);
            this.btnActualizar.TabIndex = 0;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = false;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // lblTotalSelecionado
            // 
            this.lblTotalSelecionado.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotalSelecionado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblTotalSelecionado.Location = new System.Drawing.Point(360, 4);
            this.lblTotalSelecionado.Name = "lblTotalSelecionado";
            this.lblTotalSelecionado.Size = new System.Drawing.Size(280, 28);
            this.lblTotalSelecionado.TabIndex = 2;
            this.lblTotalSelecionado.Text = "30";
            this.lblTotalSelecionado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // PeritoDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlLeftFilter);
            this.Controls.Add(this.pnlTopHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1150, 680);
            this.Name = "PeritoDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIBINAC — Revisor Pericial Biométrico (Fila de Trabalho)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.PeritoDashboardForm_Load);
            this.pnlTopHeader.ResumeLayout(false);
            this.pnlTopHeader.PerformLayout();
            this.pnlLeftFilter.ResumeLayout(false);
            this.grpFiltros.ResumeLayout(false);
            this.grpFiltros.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCasos)).EndInit();
            this.pnlTopGridHeader.ResumeLayout(false);
            this.pnlTopGridHeader.PerformLayout();
            this.pnlChartHeader.ResumeLayout(false);
            this.pnlChartHeader.PerformLayout();
            this.pnlMiddleBar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopHeader;
        private System.Windows.Forms.Label lblSistemaTitulo;
        private System.Windows.Forms.Label lblBreadcrumb;
        private System.Windows.Forms.Label lblUsuarioLogado;
        private System.Windows.Forms.Button btnSairSessao;

        private System.Windows.Forms.Panel pnlLeftFilter;
        private System.Windows.Forms.Label lblTreeTitle;
        private System.Windows.Forms.TreeView treeFilas;
        private System.Windows.Forms.GroupBox grpFiltros;
        private System.Windows.Forms.Label lblFiltroId;
        private System.Windows.Forms.TextBox txtFiltroId;
        private System.Windows.Forms.Label lblFiltroTipo;
        private System.Windows.Forms.ComboBox cmbFiltroTipo;
        private System.Windows.Forms.Label lblFiltroOrigem;
        private System.Windows.Forms.ComboBox cmbFiltroOrigem;
        private System.Windows.Forms.Label lblFiltroPrioridade;
        private System.Windows.Forms.ComboBox cmbFiltroPrioridade;
        private System.Windows.Forms.Label lblFiltroUsuario;
        private System.Windows.Forms.TextBox txtFiltroUsuario;
        private System.Windows.Forms.Button btnAplicarFiltro;
        private System.Windows.Forms.Button btnLimparFiltro;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel pnlTopGridHeader;
        private System.Windows.Forms.Label lblListaTrabalhoTitulo;
        private System.Windows.Forms.Label lblOrigemResumo;
        private System.Windows.Forms.Button btnAbrirCasoSelecionado;
        private System.Windows.Forms.DataGridView dgvCasos;

        private System.Windows.Forms.Panel pnlMiddleBar;
        private System.Windows.Forms.Label lblTotalSelecionado;
        private System.Windows.Forms.Button btnActualizar;

        private System.Windows.Forms.Panel pnlChartHeader;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartLegend;
        private System.Windows.Forms.Panel pnlChartCanvas;
    }
}
