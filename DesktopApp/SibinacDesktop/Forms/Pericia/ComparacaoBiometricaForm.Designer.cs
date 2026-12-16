using System.Drawing;
using System.Windows.Forms;

namespace SIBINAC.Pericia
{
    partial class ComparacaoBiometricaForm
    {
        private System.ComponentModel.IContainer components;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ComparacaoBiometricaForm));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.cmbDedoComparado = new System.Windows.Forms.ComboBox();
            this.lblTituloComparacao = new System.Windows.Forms.Label();
            this.splitPrincipal = new System.Windows.Forms.SplitContainer();
            this.pnlEsquerda = new System.Windows.Forms.Panel();
            this.picCandidato = new System.Windows.Forms.PictureBox();
            this.lblLegendaCandidato = new System.Windows.Forms.Label();
            this.picSonda = new System.Windows.Forms.PictureBox();
            this.lblLegendaSonda = new System.Windows.Forms.Label();
            this.pnlDireita = new System.Windows.Forms.Panel();
            this.dgvCandidatos = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.grpDecisao = new System.Windows.Forms.GroupBox();
            this.btnIdent = new System.Windows.Forms.Button();
            this.btnNonident = new System.Windows.Forms.Button();
            this.btnNoDecision = new System.Windows.Forms.Button();
            this.lblInfoCandidato = new System.Windows.Forms.Label();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this.btnGuardarComparacao = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).BeginInit();
            this.splitPrincipal.Panel1.SuspendLayout();
            this.splitPrincipal.Panel2.SuspendLayout();
            this.splitPrincipal.SuspendLayout();
            this.pnlEsquerda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCandidato)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonda)).BeginInit();
            this.pnlDireita.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidatos)).BeginInit();
            this.grpDecisao.SuspendLayout();
            this.pnlRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(24)))), ((int)(((byte)(34)))), ((int)(((byte)(56)))));
            this.pnlTopo.Controls.Add(this.cmbDedoComparado);
            this.pnlTopo.Controls.Add(this.lblTituloComparacao);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1083, 40);
            this.pnlTopo.TabIndex = 2;
            // 
            // cmbDedoComparado
            // 
            this.cmbDedoComparado.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbDedoComparado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDedoComparado.Location = new System.Drawing.Point(1701, 10);
            this.cmbDedoComparado.Name = "cmbDedoComparado";
            this.cmbDedoComparado.Size = new System.Drawing.Size(258, 21);
            this.cmbDedoComparado.TabIndex = 0;
            // 
            // lblTituloComparacao
            // 
            this.lblTituloComparacao.AutoSize = true;
            this.lblTituloComparacao.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTituloComparacao.ForeColor = System.Drawing.Color.White;
            this.lblTituloComparacao.Location = new System.Drawing.Point(12, 11);
            this.lblTituloComparacao.Name = "lblTituloComparacao";
            this.lblTituloComparacao.Size = new System.Drawing.Size(172, 19);
            this.lblTituloComparacao.TabIndex = 1;
            this.lblTituloComparacao.Text = "Comparação Biométrica";
            // 
            // splitPrincipal
            // 
            this.splitPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitPrincipal.Location = new System.Drawing.Point(0, 40);
            this.splitPrincipal.Name = "splitPrincipal";
            // 
            // splitPrincipal.Panel1
            // 
            this.splitPrincipal.Panel1.Controls.Add(this.pnlEsquerda);
            // 
            // splitPrincipal.Panel2
            // 
            this.splitPrincipal.Panel2.Controls.Add(this.pnlDireita);
            this.splitPrincipal.Size = new System.Drawing.Size(1083, 544);
            this.splitPrincipal.SplitterDistance = 706;
            this.splitPrincipal.SplitterWidth = 3;
            this.splitPrincipal.TabIndex = 0;
            // 
            // pnlEsquerda
            // 
            this.pnlEsquerda.Controls.Add(this.picCandidato);
            this.pnlEsquerda.Controls.Add(this.lblLegendaCandidato);
            this.pnlEsquerda.Controls.Add(this.picSonda);
            this.pnlEsquerda.Controls.Add(this.lblLegendaSonda);
            this.pnlEsquerda.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEsquerda.Location = new System.Drawing.Point(0, 0);
            this.pnlEsquerda.Name = "pnlEsquerda";
            this.pnlEsquerda.Padding = new System.Windows.Forms.Padding(9);
            this.pnlEsquerda.Size = new System.Drawing.Size(706, 544);
            this.pnlEsquerda.TabIndex = 0;
            // 
            // picCandidato
            // 
            this.picCandidato.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCandidato.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCandidato.Location = new System.Drawing.Point(9, 283);
            this.picCandidato.Name = "picCandidato";
            this.picCandidato.Size = new System.Drawing.Size(688, 252);
            this.picCandidato.TabIndex = 0;
            this.picCandidato.TabStop = false;
            this.picCandidato.Paint += new System.Windows.Forms.PaintEventHandler(this.picCandidato_Paint);
            // 
            // lblLegendaCandidato
            // 
            this.lblLegendaCandidato.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLegendaCandidato.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegendaCandidato.Location = new System.Drawing.Point(9, 262);
            this.lblLegendaCandidato.Name = "lblLegendaCandidato";
            this.lblLegendaCandidato.Size = new System.Drawing.Size(688, 21);
            this.lblLegendaCandidato.TabIndex = 1;
            this.lblLegendaCandidato.Text = "Referência do candidato (imagem não fornecida)";
            // 
            // picSonda
            // 
            this.picSonda.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picSonda.Dock = System.Windows.Forms.DockStyle.Top;
            this.picSonda.Location = new System.Drawing.Point(9, 28);
            this.picSonda.Name = "picSonda";
            this.picSonda.Size = new System.Drawing.Size(688, 234);
            this.picSonda.TabIndex = 2;
            this.picSonda.TabStop = false;
            this.picSonda.Paint += new System.Windows.Forms.PaintEventHandler(this.picSonda_Paint);
            // 
            // lblLegendaSonda
            // 
            this.lblLegendaSonda.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLegendaSonda.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLegendaSonda.Location = new System.Drawing.Point(9, 9);
            this.lblLegendaSonda.Name = "lblLegendaSonda";
            this.lblLegendaSonda.Size = new System.Drawing.Size(688, 19);
            this.lblLegendaSonda.TabIndex = 3;
            this.lblLegendaSonda.Text = "Impressão sonda selecionada (boletim atual)";
            // 
            // pnlDireita
            // 
            this.pnlDireita.Controls.Add(this.dgvCandidatos);
            this.pnlDireita.Controls.Add(this.grpDecisao);
            this.pnlDireita.Controls.Add(this.lblInfoCandidato);
            this.pnlDireita.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDireita.Location = new System.Drawing.Point(0, 0);
            this.pnlDireita.Name = "pnlDireita";
            this.pnlDireita.Padding = new System.Windows.Forms.Padding(9);
            this.pnlDireita.Size = new System.Drawing.Size(374, 544);
            this.pnlDireita.TabIndex = 0;
            // 
            // dgvCandidatos
            // 
            this.dgvCandidatos.AllowUserToAddRows = false;
            this.dgvCandidatos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCandidatos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dgvCandidatos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCandidatos.Location = new System.Drawing.Point(9, 32);
            this.dgvCandidatos.Name = "dgvCandidatos";
            this.dgvCandidatos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCandidatos.Size = new System.Drawing.Size(356, 403);
            this.dgvCandidatos.TabIndex = 0;
            this.dgvCandidatos.SelectionChanged += new System.EventHandler(this.dgvCandidatos_SelectionChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Posição";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Identificador";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Decisão";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Pontuação";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Revisto";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // grpDecisao
            // 
            this.grpDecisao.Controls.Add(this.btnIdent);
            this.grpDecisao.Controls.Add(this.btnNonident);
            this.grpDecisao.Controls.Add(this.btnNoDecision);
            this.grpDecisao.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpDecisao.Location = new System.Drawing.Point(9, 435);
            this.grpDecisao.Name = "grpDecisao";
            this.grpDecisao.Size = new System.Drawing.Size(356, 100);
            this.grpDecisao.TabIndex = 1;
            this.grpDecisao.TabStop = false;
            this.grpDecisao.Text = "Parecer pericial";
            // 
            // btnIdent
            // 
            this.btnIdent.Location = new System.Drawing.Point(14, 24);
            this.btnIdent.Name = "btnIdent";
            this.btnIdent.Size = new System.Drawing.Size(137, 28);
            this.btnIdent.TabIndex = 0;
            this.btnIdent.Text = "✓ Identificado";
            this.btnIdent.Click += new System.EventHandler(this.btnIdent_Click);
            // 
            // btnNonident
            // 
            this.btnNonident.Location = new System.Drawing.Point(14, 56);
            this.btnNonident.Name = "btnNonident";
            this.btnNonident.Size = new System.Drawing.Size(137, 28);
            this.btnNonident.TabIndex = 1;
            this.btnNonident.Text = "✕ Não identificado";
            this.btnNonident.Click += new System.EventHandler(this.btnNonident_Click);
            // 
            // btnNoDecision
            // 
            this.btnNoDecision.Location = new System.Drawing.Point(161, 24);
            this.btnNoDecision.Name = "btnNoDecision";
            this.btnNoDecision.Size = new System.Drawing.Size(137, 28);
            this.btnNoDecision.TabIndex = 2;
            this.btnNoDecision.Text = "◌ Sem decisão";
            this.btnNoDecision.Click += new System.EventHandler(this.btnNoDecision_Click);
            // 
            // lblInfoCandidato
            // 
            this.lblInfoCandidato.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInfoCandidato.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInfoCandidato.Location = new System.Drawing.Point(9, 9);
            this.lblInfoCandidato.Name = "lblInfoCandidato";
            this.lblInfoCandidato.Size = new System.Drawing.Size(356, 23);
            this.lblInfoCandidato.TabIndex = 2;
            this.lblInfoCandidato.Text = "Candidato Selecionado";
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.pnlRodape.Controls.Add(this.btnGuardarComparacao);
            this.pnlRodape.Controls.Add(this.btnFechar);
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlRodape.Location = new System.Drawing.Point(0, 584);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1083, 40);
            this.pnlRodape.TabIndex = 1;
            // 
            // btnGuardarComparacao
            // 
            this.btnGuardarComparacao.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarComparacao.Location = new System.Drawing.Point(1778, 7);
            this.btnGuardarComparacao.Name = "btnGuardarComparacao";
            this.btnGuardarComparacao.Size = new System.Drawing.Size(94, 26);
            this.btnGuardarComparacao.TabIndex = 0;
            this.btnGuardarComparacao.Text = "✓ Guardar";
            this.btnGuardarComparacao.Click += new System.EventHandler(this.btnGuardarComparacao_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFechar.Location = new System.Drawing.Point(1879, 7);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(86, 26);
            this.btnFechar.TabIndex = 1;
            this.btnFechar.Text = "Cancelar";
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // ComparacaoBiometricaForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 624);
            this.Controls.Add(this.splitPrincipal);
            this.Controls.Add(this.pnlRodape);
            this.Controls.Add(this.pnlTopo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(774, 543);
            this.Name = "ComparacaoBiometricaForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Comparação Biométrica (1:1 / 1:N)";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.splitPrincipal.Panel1.ResumeLayout(false);
            this.splitPrincipal.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitPrincipal)).EndInit();
            this.splitPrincipal.ResumeLayout(false);
            this.pnlEsquerda.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCandidato)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSonda)).EndInit();
            this.pnlDireita.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCandidatos)).EndInit();
            this.grpDecisao.ResumeLayout(false);
            this.pnlRodape.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private Panel pnlTopo;
        private Label lblTituloComparacao;
        private ComboBox cmbDedoComparado;
        private SplitContainer splitPrincipal;
        private Panel pnlEsquerda;
        private Label lblLegendaSonda;
        private PictureBox picSonda;
        private Label lblLegendaCandidato;
        private PictureBox picCandidato;
        private Panel pnlDireita;
        private Label lblInfoCandidato;
        private DataGridView dgvCandidatos;
        private GroupBox grpDecisao;
        private Button btnIdent;
        private Button btnNonident;
        private Button btnNoDecision;
        private Panel pnlRodape;
        private Button btnGuardarComparacao;
        private Button btnFechar;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
