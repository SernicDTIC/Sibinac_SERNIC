namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    partial class FormVerificacaoSubmissao
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVerificacaoSubmissao));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlFilete = new System.Windows.Forms.Panel();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.flpMiniaturas = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvDemograficos = new System.Windows.Forms.DataGridView();
            this.colCampo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colValor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.pbProcessamento = new System.Windows.Forms.ProgressBar();
            this.lblStatusProc = new System.Windows.Forms.Label();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.btnSubmeterFinal = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDemograficos)).BeginInit();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.pnlFilete);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1043, 56);
            this.pnlTopo.TabIndex = 2;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(220)))), ((int)(((byte)(204)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(17, 32);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(514, 15);
            this.lblSubtitulo.TabIndex = 0;
            this.lblSubtitulo.Text = "Confira todas as impressões digitais, palmares, fotos faciais e dados pessoais an" +
    "tes de confirmar.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(16, 8);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(290, 21);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Verificação Final antes da Submissão";
            // 
            // pnlFilete
            // 
            this.pnlFilete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(112)))), ((int)(((byte)(208)))), ((int)(((byte)(240)))));
            this.pnlFilete.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFilete.Location = new System.Drawing.Point(0, 53);
            this.pnlFilete.Name = "pnlFilete";
            this.pnlFilete.Size = new System.Drawing.Size(1043, 3);
            this.pnlFilete.TabIndex = 2;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 56);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.flpMiniaturas);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.dgvDemograficos);
            this.splitMain.Panel2MinSize = 360;
            this.splitMain.Size = new System.Drawing.Size(1043, 520);
            this.splitMain.SplitterDistance = 620;
            this.splitMain.SplitterWidth = 6;
            this.splitMain.TabIndex = 0;
            // 
            // flpMiniaturas
            // 
            this.flpMiniaturas.AutoScroll = true;
            this.flpMiniaturas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.flpMiniaturas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMiniaturas.Location = new System.Drawing.Point(0, 0);
            this.flpMiniaturas.Name = "flpMiniaturas";
            this.flpMiniaturas.Padding = new System.Windows.Forms.Padding(10);
            this.flpMiniaturas.Size = new System.Drawing.Size(620, 520);
            this.flpMiniaturas.TabIndex = 0;
            // 
            // dgvDemograficos
            // 
            this.dgvDemograficos.AllowUserToAddRows = false;
            this.dgvDemograficos.AllowUserToDeleteRows = false;
            this.dgvDemograficos.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(242)))));
            this.dgvDemograficos.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDemograficos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDemograficos.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvDemograficos.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.dgvDemograficos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvDemograficos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDemograficos.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDemograficos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDemograficos.ColumnHeadersHeight = 36;
            this.dgvDemograficos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDemograficos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCampo,
            this.colValor});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 8.75F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            dataGridViewCellStyle4.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(232)))), ((int)(((byte)(196)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvDemograficos.DefaultCellStyle = dataGridViewCellStyle4;
            this.dgvDemograficos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvDemograficos.EnableHeadersVisualStyles = false;
            this.dgvDemograficos.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(214)))), ((int)(((byte)(194)))));
            this.dgvDemograficos.Location = new System.Drawing.Point(0, 0);
            this.dgvDemograficos.MultiSelect = false;
            this.dgvDemograficos.Name = "dgvDemograficos";
            this.dgvDemograficos.ReadOnly = true;
            this.dgvDemograficos.RowHeadersVisible = false;
            this.dgvDemograficos.RowTemplate.Height = 30;
            this.dgvDemograficos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDemograficos.Size = new System.Drawing.Size(417, 520);
            this.dgvDemograficos.TabIndex = 0;
            // 
            // colCampo
            // 
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.colCampo.DefaultCellStyle = dataGridViewCellStyle3;
            this.colCampo.FillWeight = 38F;
            this.colCampo.HeaderText = "Campo";
            this.colCampo.Name = "colCampo";
            this.colCampo.ReadOnly = true;
            // 
            // colValor
            // 
            this.colValor.FillWeight = 62F;
            this.colValor.HeaderText = "Valor";
            this.colValor.Name = "colValor";
            this.colValor.ReadOnly = true;
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(231)))), ((int)(((byte)(214)))));
            this.pnlRodape.Controls.Add(this.pbProcessamento);
            this.pnlRodape.Controls.Add(this.lblStatusProc);
            this.pnlRodape.Controls.Add(this.btnVoltar);
            this.pnlRodape.Controls.Add(this.btnSubmeterFinal);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 576);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1043, 66);
            this.pnlRodape.TabIndex = 1;
            // 
            // pbProcessamento
            // 
            this.pbProcessamento.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pbProcessamento.Location = new System.Drawing.Point(16, 12);
            this.pbProcessamento.Name = "pbProcessamento";
            this.pbProcessamento.Size = new System.Drawing.Size(713, 18);
            this.pbProcessamento.TabIndex = 0;
            this.pbProcessamento.Visible = false;
            // 
            // lblStatusProc
            // 
            this.lblStatusProc.AutoSize = true;
            this.lblStatusProc.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusProc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblStatusProc.Location = new System.Drawing.Point(16, 36);
            this.lblStatusProc.Name = "lblStatusProc";
            this.lblStatusProc.Size = new System.Drawing.Size(184, 15);
            this.lblStatusProc.TabIndex = 1;
            this.lblStatusProc.Text = "Pronto para submeter o registo.";
            // 
            // btnVoltar
            // 
            this.btnVoltar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVoltar.BackColor = System.Drawing.Color.White;
            this.btnVoltar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVoltar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVoltar.Location = new System.Drawing.Point(751, 16);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(112, 34);
            this.btnVoltar.TabIndex = 2;
            this.btnVoltar.Text = "Voltar / Corrigir";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // btnSubmeterFinal
            // 
            this.btnSubmeterFinal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSubmeterFinal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnSubmeterFinal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSubmeterFinal.FlatAppearance.BorderSize = 0;
            this.btnSubmeterFinal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmeterFinal.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSubmeterFinal.ForeColor = System.Drawing.Color.White;
            this.btnSubmeterFinal.Location = new System.Drawing.Point(873, 16);
            this.btnSubmeterFinal.Name = "btnSubmeterFinal";
            this.btnSubmeterFinal.Size = new System.Drawing.Size(154, 34);
            this.btnSubmeterFinal.TabIndex = 3;
            this.btnSubmeterFinal.Text = "Submeter Registo";
            this.btnSubmeterFinal.UseVisualStyleBackColor = false;
            this.btnSubmeterFinal.Click += new System.EventHandler(this.btnSubmeterFinal_Click);
            // 
            // FormVerificacaoSubmissao
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1043, 642);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormVerificacaoSubmissao";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Verificação e Submissão";
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDemograficos)).EndInit();
            this.pnlRodape.ResumeLayout(false);
            this.pnlRodape.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Panel pnlFilete;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.FlowLayoutPanel flpMiniaturas;
        private System.Windows.Forms.DataGridView dgvDemograficos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCampo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colValor;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.ProgressBar pbProcessamento;
        private System.Windows.Forms.Label lblStatusProc;
        private System.Windows.Forms.Button btnVoltar;
        private System.Windows.Forms.Button btnSubmeterFinal;
    }
}
