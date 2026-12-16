using System;
using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class AnalisePericialForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnalisePericialForm));
            this.pnlTopBar = new System.Windows.Forms.Panel();
            this.btnDetalhesTransacao = new System.Windows.Forms.Button();
            this.btnCompararCandidatos = new System.Windows.Forms.Button();
            this.lblPeritoWork = new System.Windows.Forms.Label();
            this.lblCasoFilaBadge = new System.Windows.Forms.Label();
            this.lblCasoIdTitulo = new System.Windows.Forms.Label();
            this.btnVoltarLista = new System.Windows.Forms.Button();
            this.tabAnalise = new System.Windows.Forms.TabControl();
            this.tabImpressoes = new System.Windows.Forms.TabPage();
            this.pnlEditorIndividual = new System.Windows.Forms.Panel();
            this.picDedoAmpliado = new System.Windows.Forms.PictureBox();
            this.pnlEditorFerramentas = new System.Windows.Forms.Panel();
            this.btnSalvarDedo = new System.Windows.Forms.Button();
            this.btnExportarImagem = new System.Windows.Forms.Button();
            this.btnProcessarImpressao = new System.Windows.Forms.Button();
            this.numLimiteMinucia = new System.Windows.Forms.NumericUpDown();
            this.lblLimiteMinucia = new System.Windows.Forms.Label();
            this.cmbPrefComposta = new System.Windows.Forms.ComboBox();
            this.lblPrefComposta = new System.Windows.Forms.Label();
            this.cmbInversao = new System.Windows.Forms.ComboBox();
            this.lblInversao = new System.Windows.Forms.Label();
            this.chkSalvarAutoProxima = new System.Windows.Forms.CheckBox();
            this.grpMaoVisual = new System.Windows.Forms.GroupBox();
            this.pnlEditorTop = new System.Windows.Forms.Panel();
            this.btnFecharEditorDedo = new System.Windows.Forms.Button();
            this.lblEditorDedoTitulo = new System.Windows.Forms.Label();
            this.tblGridDedos = new System.Windows.Forms.TableLayoutPanel();
            this.tabDemograficos = new System.Windows.Forms.TabPage();
            this.pnlDemograficosContainer = new System.Windows.Forms.Panel();
            this.tabTipo1 = new System.Windows.Forms.TabPage();
            this.dgvTipo1 = new System.Windows.Forms.DataGridView();
            this.pnlBottomActions = new System.Windows.Forms.Panel();
            this.btnCancelar = new System.Windows.Forms.Button();
            this.btnPausar = new System.Windows.Forms.Button();
            this.btnAprovarSalvar = new System.Windows.Forms.Button();
            this.chkProximoCaso = new System.Windows.Forms.CheckBox();
            this.btnRejeitar = new System.Windows.Forms.Button();
            this.btnParametrosPesquisa = new System.Windows.Forms.Button();
            this.lblResumoQualidade = new System.Windows.Forms.Label();
            this.pnlTopBar.SuspendLayout();
            this.tabAnalise.SuspendLayout();
            this.tabImpressoes.SuspendLayout();
            this.pnlEditorIndividual.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDedoAmpliado)).BeginInit();
            this.pnlEditorFerramentas.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimiteMinucia)).BeginInit();
            this.pnlEditorTop.SuspendLayout();
            this.tabDemograficos.SuspendLayout();
            this.tabTipo1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipo1)).BeginInit();
            this.pnlBottomActions.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopBar
            // 
            this.pnlTopBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(56)))));
            this.pnlTopBar.Controls.Add(this.btnDetalhesTransacao);
            this.pnlTopBar.Controls.Add(this.btnCompararCandidatos);
            this.pnlTopBar.Controls.Add(this.lblPeritoWork);
            this.pnlTopBar.Controls.Add(this.lblCasoFilaBadge);
            this.pnlTopBar.Controls.Add(this.lblCasoIdTitulo);
            this.pnlTopBar.Controls.Add(this.btnVoltarLista);
            this.pnlTopBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTopBar.Name = "pnlTopBar";
            this.pnlTopBar.Size = new System.Drawing.Size(1366, 44);
            this.pnlTopBar.TabIndex = 2;
            // 
            // btnDetalhesTransacao
            // 
            this.btnDetalhesTransacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDetalhesTransacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnDetalhesTransacao.FlatAppearance.BorderSize = 0;
            this.btnDetalhesTransacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetalhesTransacao.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnDetalhesTransacao.ForeColor = System.Drawing.Color.White;
            this.btnDetalhesTransacao.Location = new System.Drawing.Point(870, 8);
            this.btnDetalhesTransacao.Name = "btnDetalhesTransacao";
            this.btnDetalhesTransacao.Size = new System.Drawing.Size(145, 28);
            this.btnDetalhesTransacao.TabIndex = 5;
            this.btnDetalhesTransacao.Text = "Detalhes Transação";
            this.btnDetalhesTransacao.UseVisualStyleBackColor = false;
            this.btnDetalhesTransacao.Click += new System.EventHandler(this.btnDetalhesTransacao_Click);
            // 
            // btnCompararCandidatos
            // 
            this.btnCompararCandidatos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCompararCandidatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.btnCompararCandidatos.FlatAppearance.BorderSize = 0;
            this.btnCompararCandidatos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompararCandidatos.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCompararCandidatos.ForeColor = System.Drawing.Color.White;
            this.btnCompararCandidatos.Location = new System.Drawing.Point(715, 8);
            this.btnCompararCandidatos.Name = "btnCompararCandidatos";
            this.btnCompararCandidatos.Size = new System.Drawing.Size(148, 28);
            this.btnCompararCandidatos.TabIndex = 4;
            this.btnCompararCandidatos.Text = "Comparação (1:1 / 1:N)";
            this.btnCompararCandidatos.UseVisualStyleBackColor = false;
            this.btnCompararCandidatos.Click += new System.EventHandler(this.btnCompararCandidatos_Click);
            // 
            // lblPeritoWork
            // 
            this.lblPeritoWork.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPeritoWork.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPeritoWork.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.lblPeritoWork.Location = new System.Drawing.Point(1024, 13);
            this.lblPeritoWork.Name = "lblPeritoWork";
            this.lblPeritoWork.Size = new System.Drawing.Size(330, 18);
            this.lblPeritoWork.TabIndex = 0;
            this.lblPeritoWork.Text = "Perito: berta.chindie";
            this.lblPeritoWork.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCasoFilaBadge
            // 
            this.lblCasoFilaBadge.AutoSize = true;
            this.lblCasoFilaBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.lblCasoFilaBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblCasoFilaBadge.ForeColor = System.Drawing.Color.White;
            this.lblCasoFilaBadge.Location = new System.Drawing.Point(435, 13);
            this.lblCasoFilaBadge.Name = "lblCasoFilaBadge";
            this.lblCasoFilaBadge.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
            this.lblCasoFilaBadge.Size = new System.Drawing.Size(197, 19);
            this.lblCasoFilaBadge.TabIndex = 1;
            this.lblCasoFilaBadge.Text = "Controlo de Qualidade | Scanner";
            // 
            // lblCasoIdTitulo
            // 
            this.lblCasoIdTitulo.AutoSize = true;
            this.lblCasoIdTitulo.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCasoIdTitulo.ForeColor = System.Drawing.Color.White;
            this.lblCasoIdTitulo.Location = new System.Drawing.Point(160, 12);
            this.lblCasoIdTitulo.Name = "lblCasoIdTitulo";
            this.lblCasoIdTitulo.Size = new System.Drawing.Size(165, 19);
            this.lblCasoIdTitulo.TabIndex = 2;
            this.lblCasoIdTitulo.Text = "Boletim: 000000000001";
            // 
            // btnVoltarLista
            // 
            this.btnVoltarLista.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(65)))), ((int)(((byte)(85)))));
            this.btnVoltarLista.FlatAppearance.BorderSize = 0;
            this.btnVoltarLista.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltarLista.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnVoltarLista.ForeColor = System.Drawing.Color.White;
            this.btnVoltarLista.Location = new System.Drawing.Point(10, 8);
            this.btnVoltarLista.Name = "btnVoltarLista";
            this.btnVoltarLista.Size = new System.Drawing.Size(135, 28);
            this.btnVoltarLista.TabIndex = 3;
            this.btnVoltarLista.Text = "← Voltar à Fila";
            this.btnVoltarLista.UseVisualStyleBackColor = false;
            this.btnVoltarLista.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // tabAnalise
            // 
            this.tabAnalise.Controls.Add(this.tabImpressoes);
            this.tabAnalise.Controls.Add(this.tabDemograficos);
            this.tabAnalise.Controls.Add(this.tabTipo1);
            this.tabAnalise.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabAnalise.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tabAnalise.Location = new System.Drawing.Point(0, 44);
            this.tabAnalise.Name = "tabAnalise";
            this.tabAnalise.SelectedIndex = 0;
            this.tabAnalise.Size = new System.Drawing.Size(1366, 676);
            this.tabAnalise.TabIndex = 0;
            // 
            // tabImpressoes
            // 
            this.tabImpressoes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.tabImpressoes.Controls.Add(this.pnlEditorIndividual);
            this.tabImpressoes.Controls.Add(this.tblGridDedos);
            this.tabImpressoes.Location = new System.Drawing.Point(4, 26);
            this.tabImpressoes.Name = "tabImpressoes";
            this.tabImpressoes.Padding = new System.Windows.Forms.Padding(6);
            this.tabImpressoes.Size = new System.Drawing.Size(1358, 646);
            this.tabImpressoes.TabIndex = 0;
            this.tabImpressoes.Text = "Impressões digitais";
            // 
            // pnlEditorIndividual
            // 
            this.pnlEditorIndividual.BackColor = System.Drawing.Color.White;
            this.pnlEditorIndividual.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditorIndividual.Controls.Add(this.picDedoAmpliado);
            this.pnlEditorIndividual.Controls.Add(this.pnlEditorFerramentas);
            this.pnlEditorIndividual.Controls.Add(this.pnlEditorTop);
            this.pnlEditorIndividual.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEditorIndividual.Location = new System.Drawing.Point(6, 6);
            this.pnlEditorIndividual.Name = "pnlEditorIndividual";
            this.pnlEditorIndividual.Size = new System.Drawing.Size(1346, 634);
            this.pnlEditorIndividual.TabIndex = 0;
            this.pnlEditorIndividual.Visible = false;
            // 
            // picDedoAmpliado
            // 
            this.picDedoAmpliado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(252)))));
            this.picDedoAmpliado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picDedoAmpliado.Location = new System.Drawing.Point(0, 36);
            this.picDedoAmpliado.Name = "picDedoAmpliado";
            this.picDedoAmpliado.Size = new System.Drawing.Size(964, 596);
            this.picDedoAmpliado.TabIndex = 0;
            this.picDedoAmpliado.TabStop = false;
            this.picDedoAmpliado.Paint += new System.Windows.Forms.PaintEventHandler(this.picDedoAmpliado_Paint);
            this.picDedoAmpliado.MouseClick += new System.Windows.Forms.MouseEventHandler(this.picDedoAmpliado_MouseClick);
            // 
            // pnlEditorFerramentas
            // 
            this.pnlEditorFerramentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.pnlEditorFerramentas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlEditorFerramentas.Controls.Add(this.btnSalvarDedo);
            this.pnlEditorFerramentas.Controls.Add(this.btnExportarImagem);
            this.pnlEditorFerramentas.Controls.Add(this.btnProcessarImpressao);
            this.pnlEditorFerramentas.Controls.Add(this.numLimiteMinucia);
            this.pnlEditorFerramentas.Controls.Add(this.lblLimiteMinucia);
            this.pnlEditorFerramentas.Controls.Add(this.cmbPrefComposta);
            this.pnlEditorFerramentas.Controls.Add(this.lblPrefComposta);
            this.pnlEditorFerramentas.Controls.Add(this.cmbInversao);
            this.pnlEditorFerramentas.Controls.Add(this.lblInversao);
            this.pnlEditorFerramentas.Controls.Add(this.chkSalvarAutoProxima);
            this.pnlEditorFerramentas.Controls.Add(this.grpMaoVisual);
            this.pnlEditorFerramentas.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlEditorFerramentas.Location = new System.Drawing.Point(964, 36);
            this.pnlEditorFerramentas.Name = "pnlEditorFerramentas";
            this.pnlEditorFerramentas.Size = new System.Drawing.Size(380, 596);
            this.pnlEditorFerramentas.TabIndex = 1;
            // 
            // btnSalvarDedo
            // 
            this.btnSalvarDedo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnSalvarDedo.FlatAppearance.BorderSize = 0;
            this.btnSalvarDedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalvarDedo.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSalvarDedo.ForeColor = System.Drawing.Color.White;
            this.btnSalvarDedo.Location = new System.Drawing.Point(16, 535);
            this.btnSalvarDedo.Name = "btnSalvarDedo";
            this.btnSalvarDedo.Size = new System.Drawing.Size(346, 36);
            this.btnSalvarDedo.TabIndex = 0;
            this.btnSalvarDedo.Text = "Salvar Alterações do Dedo";
            this.btnSalvarDedo.UseVisualStyleBackColor = false;
            this.btnSalvarDedo.Click += new System.EventHandler(this.btnFecharEditorDedo_Click);
            // 
            // btnExportarImagem
            // 
            this.btnExportarImagem.BackColor = System.Drawing.Color.White;
            this.btnExportarImagem.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnExportarImagem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportarImagem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnExportarImagem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.btnExportarImagem.Location = new System.Drawing.Point(16, 384);
            this.btnExportarImagem.Name = "btnExportarImagem";
            this.btnExportarImagem.Size = new System.Drawing.Size(346, 30);
            this.btnExportarImagem.TabIndex = 1;
            this.btnExportarImagem.Text = "Exportar Imagem WSQ / PNG";
            this.btnExportarImagem.UseVisualStyleBackColor = false;
            this.btnExportarImagem.Click += new System.EventHandler(this.btnExportarImagem_Click);
            // 
            // btnProcessarImpressao
            // 
            this.btnProcessarImpressao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(64)))), ((int)(((byte)(175)))));
            this.btnProcessarImpressao.FlatAppearance.BorderSize = 0;
            this.btnProcessarImpressao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcessarImpressao.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnProcessarImpressao.ForeColor = System.Drawing.Color.White;
            this.btnProcessarImpressao.Location = new System.Drawing.Point(16, 344);
            this.btnProcessarImpressao.Name = "btnProcessarImpressao";
            this.btnProcessarImpressao.Size = new System.Drawing.Size(346, 32);
            this.btnProcessarImpressao.TabIndex = 2;
            this.btnProcessarImpressao.Text = "Reprocessar Extração de Minúcias";
            this.btnProcessarImpressao.UseVisualStyleBackColor = false;
            this.btnProcessarImpressao.Click += new System.EventHandler(this.btnProcessarImpressao_Click);
            // 
            // numLimiteMinucia
            // 
            this.numLimiteMinucia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numLimiteMinucia.Location = new System.Drawing.Point(16, 304);
            this.numLimiteMinucia.Name = "numLimiteMinucia";
            this.numLimiteMinucia.Size = new System.Drawing.Size(346, 23);
            this.numLimiteMinucia.TabIndex = 3;
            this.numLimiteMinucia.Value = new decimal(new int[] {
            35,
            0,
            0,
            0});
            // 
            // lblLimiteMinucia
            // 
            this.lblLimiteMinucia.AutoSize = true;
            this.lblLimiteMinucia.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLimiteMinucia.Location = new System.Drawing.Point(16, 284);
            this.lblLimiteMinucia.Name = "lblLimiteMinucia";
            this.lblLimiteMinucia.Size = new System.Drawing.Size(214, 15);
            this.lblLimiteMinucia.TabIndex = 4;
            this.lblLimiteMinucia.Text = "Limite de Minúcia (Qualidade Mínima):";
            // 
            // cmbPrefComposta
            // 
            this.cmbPrefComposta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPrefComposta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbPrefComposta.Items.AddRange(new object[] {
            "Automático",
            "Alta Definição Cristas",
            "Suavização Ruído"});
            this.cmbPrefComposta.Location = new System.Drawing.Point(16, 250);
            this.cmbPrefComposta.Name = "cmbPrefComposta";
            this.cmbPrefComposta.Size = new System.Drawing.Size(346, 23);
            this.cmbPrefComposta.TabIndex = 5;
            // 
            // lblPrefComposta
            // 
            this.lblPrefComposta.AutoSize = true;
            this.lblPrefComposta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblPrefComposta.Location = new System.Drawing.Point(16, 230);
            this.lblPrefComposta.Name = "lblPrefComposta";
            this.lblPrefComposta.Size = new System.Drawing.Size(127, 15);
            this.lblPrefComposta.TabIndex = 6;
            this.lblPrefComposta.Text = "Preferência Composta:";
            // 
            // cmbInversao
            // 
            this.cmbInversao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInversao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbInversao.Items.AddRange(new object[] {
            "Nenhum",
            "Horizontal",
            "Vertical",
            "Tons de Cinza"});
            this.cmbInversao.Location = new System.Drawing.Point(16, 196);
            this.cmbInversao.Name = "cmbInversao";
            this.cmbInversao.Size = new System.Drawing.Size(346, 23);
            this.cmbInversao.TabIndex = 7;
            // 
            // lblInversao
            // 
            this.lblInversao.AutoSize = true;
            this.lblInversao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInversao.Location = new System.Drawing.Point(16, 176);
            this.lblInversao.Name = "lblInversao";
            this.lblInversao.Size = new System.Drawing.Size(54, 15);
            this.lblInversao.TabIndex = 8;
            this.lblInversao.Text = "Inversão:";
            // 
            // chkSalvarAutoProxima
            // 
            this.chkSalvarAutoProxima.AutoSize = true;
            this.chkSalvarAutoProxima.Checked = true;
            this.chkSalvarAutoProxima.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSalvarAutoProxima.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkSalvarAutoProxima.Location = new System.Drawing.Point(16, 144);
            this.chkSalvarAutoProxima.Name = "chkSalvarAutoProxima";
            this.chkSalvarAutoProxima.Size = new System.Drawing.Size(216, 19);
            this.chkSalvarAutoProxima.TabIndex = 9;
            this.chkSalvarAutoProxima.Text = "Salvar automaticamente na próxima";
            // 
            // grpMaoVisual
            // 
            this.grpMaoVisual.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpMaoVisual.Location = new System.Drawing.Point(14, 12);
            this.grpMaoVisual.Name = "grpMaoVisual";
            this.grpMaoVisual.Size = new System.Drawing.Size(350, 120);
            this.grpMaoVisual.TabIndex = 10;
            this.grpMaoVisual.TabStop = false;
            this.grpMaoVisual.Text = "Seleção Anatómica (Rolados / Planos)";
            this.grpMaoVisual.Paint += new System.Windows.Forms.PaintEventHandler(this.grpMaoVisual_Paint);
            // 
            // pnlEditorTop
            // 
            this.pnlEditorTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlEditorTop.Controls.Add(this.btnFecharEditorDedo);
            this.pnlEditorTop.Controls.Add(this.lblEditorDedoTitulo);
            this.pnlEditorTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlEditorTop.Location = new System.Drawing.Point(0, 0);
            this.pnlEditorTop.Name = "pnlEditorTop";
            this.pnlEditorTop.Size = new System.Drawing.Size(1344, 36);
            this.pnlEditorTop.TabIndex = 2;
            // 
            // btnFecharEditorDedo
            // 
            this.btnFecharEditorDedo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFecharEditorDedo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
            this.btnFecharEditorDedo.FlatAppearance.BorderSize = 0;
            this.btnFecharEditorDedo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFecharEditorDedo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnFecharEditorDedo.ForeColor = System.Drawing.Color.White;
            this.btnFecharEditorDedo.Location = new System.Drawing.Point(1165, 4);
            this.btnFecharEditorDedo.Name = "btnFecharEditorDedo";
            this.btnFecharEditorDedo.Size = new System.Drawing.Size(168, 28);
            this.btnFecharEditorDedo.TabIndex = 0;
            this.btnFecharEditorDedo.Text = "Voltar ao Boletim Completo";
            this.btnFecharEditorDedo.UseVisualStyleBackColor = false;
            this.btnFecharEditorDedo.Click += new System.EventHandler(this.btnFecharEditorDedo_Click);
            // 
            // lblEditorDedoTitulo
            // 
            this.lblEditorDedoTitulo.AutoSize = true;
            this.lblEditorDedoTitulo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEditorDedoTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblEditorDedoTitulo.Location = new System.Drawing.Point(12, 8);
            this.lblEditorDedoTitulo.Name = "lblEditorDedoTitulo";
            this.lblEditorDedoTitulo.Size = new System.Drawing.Size(278, 19);
            this.lblEditorDedoTitulo.TabIndex = 1;
            this.lblEditorDedoTitulo.Text = "Edição Biométrica Individual — Dedo #1";
            // 
            // tblGridDedos
            // 
            this.tblGridDedos.ColumnCount = 5;
            this.tblGridDedos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblGridDedos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblGridDedos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblGridDedos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblGridDedos.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tblGridDedos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblGridDedos.Location = new System.Drawing.Point(6, 6);
            this.tblGridDedos.Name = "tblGridDedos";
            this.tblGridDedos.RowCount = 3;
            this.tblGridDedos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblGridDedos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33F));
            this.tblGridDedos.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.34F));
            this.tblGridDedos.Size = new System.Drawing.Size(1346, 634);
            this.tblGridDedos.TabIndex = 1;
            // 
            // tabDemograficos
            // 
            this.tabDemograficos.BackColor = System.Drawing.Color.White;
            this.tabDemograficos.Controls.Add(this.pnlDemograficosContainer);
            this.tabDemograficos.Location = new System.Drawing.Point(4, 26);
            this.tabDemograficos.Name = "tabDemograficos";
            this.tabDemograficos.Size = new System.Drawing.Size(1358, 646);
            this.tabDemograficos.TabIndex = 1;
            this.tabDemograficos.Text = "Demográficos";
            // 
            // pnlDemograficosContainer
            // 
            this.pnlDemograficosContainer.AutoScroll = true;
            this.pnlDemograficosContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDemograficosContainer.Location = new System.Drawing.Point(0, 0);
            this.pnlDemograficosContainer.Name = "pnlDemograficosContainer";
            this.pnlDemograficosContainer.Padding = new System.Windows.Forms.Padding(20);
            this.pnlDemograficosContainer.Size = new System.Drawing.Size(1358, 646);
            this.pnlDemograficosContainer.TabIndex = 0;
            // 
            // tabTipo1
            // 
            this.tabTipo1.BackColor = System.Drawing.Color.White;
            this.tabTipo1.Controls.Add(this.dgvTipo1);
            this.tabTipo1.Location = new System.Drawing.Point(4, 26);
            this.tabTipo1.Name = "tabTipo1";
            this.tabTipo1.Size = new System.Drawing.Size(1358, 646);
            this.tabTipo1.TabIndex = 2;
            this.tabTipo1.Text = "Tipo 1";
            // 
            // dgvTipo1
            // 
            this.dgvTipo1.AllowUserToAddRows = false;
            this.dgvTipo1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTipo1.BackgroundColor = System.Drawing.Color.White;
            this.dgvTipo1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTipo1.Location = new System.Drawing.Point(0, 0);
            this.dgvTipo1.Name = "dgvTipo1";
            this.dgvTipo1.ReadOnly = true;
            this.dgvTipo1.RowHeadersVisible = false;
            this.dgvTipo1.Size = new System.Drawing.Size(1358, 646);
            this.dgvTipo1.TabIndex = 0;
            // 
            // pnlBottomActions
            // 
            this.pnlBottomActions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlBottomActions.Controls.Add(this.btnCancelar);
            this.pnlBottomActions.Controls.Add(this.btnPausar);
            this.pnlBottomActions.Controls.Add(this.btnAprovarSalvar);
            this.pnlBottomActions.Controls.Add(this.chkProximoCaso);
            this.pnlBottomActions.Controls.Add(this.btnRejeitar);
            this.pnlBottomActions.Controls.Add(this.btnParametrosPesquisa);
            this.pnlBottomActions.Controls.Add(this.lblResumoQualidade);
            this.pnlBottomActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottomActions.Location = new System.Drawing.Point(0, 720);
            this.pnlBottomActions.Name = "pnlBottomActions";
            this.pnlBottomActions.Size = new System.Drawing.Size(1366, 48);
            this.pnlBottomActions.TabIndex = 1;
            // 
            // btnCancelar
            // 
            this.btnCancelar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancelar.BackColor = System.Drawing.Color.White;
            this.btnCancelar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelar.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnCancelar.Location = new System.Drawing.Point(1255, 9);
            this.btnCancelar.Name = "btnCancelar";
            this.btnCancelar.Size = new System.Drawing.Size(95, 30);
            this.btnCancelar.TabIndex = 0;
            this.btnCancelar.Text = "Cancelar";
            this.btnCancelar.UseVisualStyleBackColor = false;
            this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
            // 
            // btnPausar
            // 
            this.btnPausar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPausar.BackColor = System.Drawing.Color.White;
            this.btnPausar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPausar.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnPausar.Location = new System.Drawing.Point(1155, 9);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new System.Drawing.Size(90, 30);
            this.btnPausar.TabIndex = 1;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);
            // 
            // btnAprovarSalvar
            // 
            this.btnAprovarSalvar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAprovarSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnAprovarSalvar.FlatAppearance.BorderSize = 0;
            this.btnAprovarSalvar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAprovarSalvar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnAprovarSalvar.ForeColor = System.Drawing.Color.White;
            this.btnAprovarSalvar.Location = new System.Drawing.Point(1015, 9);
            this.btnAprovarSalvar.Name = "btnAprovarSalvar";
            this.btnAprovarSalvar.Size = new System.Drawing.Size(130, 30);
            this.btnAprovarSalvar.TabIndex = 2;
            this.btnAprovarSalvar.Text = "Concluir / Salvar";
            this.btnAprovarSalvar.UseVisualStyleBackColor = false;
            this.btnAprovarSalvar.Click += new System.EventHandler(this.btnAprovarSalvar_Click);
            // 
            // chkProximoCaso
            // 
            this.chkProximoCaso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chkProximoCaso.AutoSize = true;
            this.chkProximoCaso.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.chkProximoCaso.Location = new System.Drawing.Point(936, 15);
            this.chkProximoCaso.Name = "chkProximoCaso";
            this.chkProximoCaso.Size = new System.Drawing.Size(70, 19);
            this.chkProximoCaso.TabIndex = 3;
            this.chkProximoCaso.Text = "Próximo";
            // 
            // btnRejeitar
            // 
            this.btnRejeitar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRejeitar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnRejeitar.FlatAppearance.BorderSize = 0;
            this.btnRejeitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRejeitar.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnRejeitar.ForeColor = System.Drawing.Color.White;
            this.btnRejeitar.Location = new System.Drawing.Point(837, 9);
            this.btnRejeitar.Name = "btnRejeitar";
            this.btnRejeitar.Size = new System.Drawing.Size(85, 30);
            this.btnRejeitar.TabIndex = 4;
            this.btnRejeitar.Text = "Rejeitar";
            this.btnRejeitar.UseVisualStyleBackColor = false;
            this.btnRejeitar.Click += new System.EventHandler(this.btnRejeitar_Click);
            // 
            // btnParametrosPesquisa
            // 
            this.btnParametrosPesquisa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnParametrosPesquisa.BackColor = System.Drawing.Color.White;
            this.btnParametrosPesquisa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnParametrosPesquisa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnParametrosPesquisa.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.btnParametrosPesquisa.Location = new System.Drawing.Point(672, 9);
            this.btnParametrosPesquisa.Name = "btnParametrosPesquisa";
            this.btnParametrosPesquisa.Size = new System.Drawing.Size(155, 30);
            this.btnParametrosPesquisa.TabIndex = 5;
            this.btnParametrosPesquisa.Text = "Parâmetros de pesquisa";
            this.btnParametrosPesquisa.UseVisualStyleBackColor = false;
            this.btnParametrosPesquisa.Click += new System.EventHandler(this.btnParametrosPesquisa_Click);
            // 
            // lblResumoQualidade
            // 
            this.lblResumoQualidade.AutoSize = true;
            this.lblResumoQualidade.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblResumoQualidade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblResumoQualidade.Location = new System.Drawing.Point(14, 15);
            this.lblResumoQualidade.Name = "lblResumoQualidade";
            this.lblResumoQualidade.Size = new System.Drawing.Size(232, 15);
            this.lblResumoQualidade.TabIndex = 6;
            this.lblResumoQualidade.Text = "Controlo de qualidade: impressões da BD";
            // 
            // AnalisePericialForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1366, 768);
            this.Controls.Add(this.tabAnalise);
            this.Controls.Add(this.pnlBottomActions);
            this.Controls.Add(this.pnlTopBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AnalisePericialForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Análise Pericial de Boletim Decadactilar";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.AnalisePericialForm_Load);
            this.pnlTopBar.ResumeLayout(false);
            this.pnlTopBar.PerformLayout();
            this.tabAnalise.ResumeLayout(false);
            this.tabImpressoes.ResumeLayout(false);
            this.pnlEditorIndividual.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDedoAmpliado)).EndInit();
            this.pnlEditorFerramentas.ResumeLayout(false);
            this.pnlEditorFerramentas.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numLimiteMinucia)).EndInit();
            this.pnlEditorTop.ResumeLayout(false);
            this.pnlEditorTop.PerformLayout();
            this.tabDemograficos.ResumeLayout(false);
            this.tabTipo1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipo1)).EndInit();
            this.pnlBottomActions.ResumeLayout(false);
            this.pnlBottomActions.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Button btnVoltarLista;
        private System.Windows.Forms.Label lblCasoIdTitulo;
        private System.Windows.Forms.Label lblCasoFilaBadge;
        private System.Windows.Forms.Label lblPeritoWork;
        private System.Windows.Forms.Button btnCompararCandidatos;
        private System.Windows.Forms.Button btnDetalhesTransacao;

        private System.Windows.Forms.TabControl tabAnalise;
        private System.Windows.Forms.TabPage tabImpressoes;
        private System.Windows.Forms.TabPage tabDemograficos;
        private System.Windows.Forms.TabPage tabTipo1;

        private System.Windows.Forms.TableLayoutPanel tblGridDedos;
        private System.Windows.Forms.Panel pnlEditorIndividual;
        private System.Windows.Forms.Panel pnlEditorTop;
        private System.Windows.Forms.Label lblEditorDedoTitulo;
        private System.Windows.Forms.Button btnFecharEditorDedo;
        private System.Windows.Forms.PictureBox picDedoAmpliado;
        private System.Windows.Forms.Panel pnlEditorFerramentas;
        private System.Windows.Forms.GroupBox grpMaoVisual;
        private System.Windows.Forms.CheckBox chkSalvarAutoProxima;
        private System.Windows.Forms.Label lblInversao;
        private System.Windows.Forms.ComboBox cmbInversao;
        private System.Windows.Forms.Label lblPrefComposta;
        private System.Windows.Forms.ComboBox cmbPrefComposta;
        private System.Windows.Forms.Label lblLimiteMinucia;
        private System.Windows.Forms.NumericUpDown numLimiteMinucia;
        private System.Windows.Forms.Button btnProcessarImpressao;
        private System.Windows.Forms.Button btnExportarImagem;
        private System.Windows.Forms.Button btnSalvarDedo;

        private System.Windows.Forms.Panel pnlDemograficosContainer;
        private System.Windows.Forms.DataGridView dgvTipo1;

        private System.Windows.Forms.Panel pnlBottomActions;
        private System.Windows.Forms.Label lblResumoQualidade;
        private System.Windows.Forms.Button btnParametrosPesquisa;
        private System.Windows.Forms.Button btnRejeitar;
        private System.Windows.Forms.CheckBox chkProximoCaso;
        private System.Windows.Forms.Button btnAprovarSalvar;
        private System.Windows.Forms.Button btnPausar;
        private System.Windows.Forms.Button btnCancelar;
    }
}
