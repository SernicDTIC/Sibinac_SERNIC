namespace SibinacDesktop.Forms.AoVivo.FaceExpert
{
    partial class FormDetalhesCaso
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlFaixa;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TableLayoutPanel tblDetalhes;
        private System.Windows.Forms.Button btnFechar;
        private System.Windows.Forms.Label lblValorCodigo;
        private System.Windows.Forms.Label lblValorTipo;
        private System.Windows.Forms.Label lblValorEstado;
        private System.Windows.Forms.Label lblValorPrioridade;
        private System.Windows.Forms.Label lblValorResponsavel;
        private System.Windows.Forms.Label lblValorOrigem;
        private System.Windows.Forms.Label lblValorCriadoEm;
        private System.Windows.Forms.Label lblEtiquetaCodigo;
        private System.Windows.Forms.Label lblEtiquetaTipo;
        private System.Windows.Forms.Label lblEtiquetaEstado;
        private System.Windows.Forms.Label lblEtiquetaPrioridade;
        private System.Windows.Forms.Label lblEtiquetaResponsavel;
        private System.Windows.Forms.Label lblEtiquetaOrigem;
        private System.Windows.Forms.Label lblEtiquetaCriadoEm;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormDetalhesCaso));
            this.pnlFaixa = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.tblDetalhes = new System.Windows.Forms.TableLayoutPanel();
            this.lblEtiquetaCodigo = new System.Windows.Forms.Label();
            this.lblValorCodigo = new System.Windows.Forms.Label();
            this.lblEtiquetaTipo = new System.Windows.Forms.Label();
            this.lblValorTipo = new System.Windows.Forms.Label();
            this.lblEtiquetaEstado = new System.Windows.Forms.Label();
            this.lblValorEstado = new System.Windows.Forms.Label();
            this.lblEtiquetaPrioridade = new System.Windows.Forms.Label();
            this.lblValorPrioridade = new System.Windows.Forms.Label();
            this.lblEtiquetaResponsavel = new System.Windows.Forms.Label();
            this.lblValorResponsavel = new System.Windows.Forms.Label();
            this.lblEtiquetaOrigem = new System.Windows.Forms.Label();
            this.lblValorOrigem = new System.Windows.Forms.Label();
            this.lblEtiquetaCriadoEm = new System.Windows.Forms.Label();
            this.lblValorCriadoEm = new System.Windows.Forms.Label();
            this.btnFechar = new System.Windows.Forms.Button();
            this.pnlFaixa.SuspendLayout();
            this.tblDetalhes.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlFaixa
            // 
            this.pnlFaixa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlFaixa.Controls.Add(this.lblTitulo);
            this.pnlFaixa.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFaixa.Location = new System.Drawing.Point(0, 0);
            this.pnlFaixa.Name = "pnlFaixa";
            this.pnlFaixa.Size = new System.Drawing.Size(620, 78);
            this.pnlFaixa.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 20);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(194, 31);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Detalhes do caso";
            // 
            // tblDetalhes
            // 
            this.tblDetalhes.BackColor = System.Drawing.Color.White;
            this.tblDetalhes.ColumnCount = 2;
            this.tblDetalhes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30F));
            this.tblDetalhes.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.tblDetalhes.Controls.Add(this.lblEtiquetaCodigo, 0, 0);
            this.tblDetalhes.Controls.Add(this.lblValorCodigo, 1, 0);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaTipo, 0, 1);
            this.tblDetalhes.Controls.Add(this.lblValorTipo, 1, 1);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaEstado, 0, 2);
            this.tblDetalhes.Controls.Add(this.lblValorEstado, 1, 2);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaPrioridade, 0, 3);
            this.tblDetalhes.Controls.Add(this.lblValorPrioridade, 1, 3);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaResponsavel, 0, 4);
            this.tblDetalhes.Controls.Add(this.lblValorResponsavel, 1, 4);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaOrigem, 0, 5);
            this.tblDetalhes.Controls.Add(this.lblValorOrigem, 1, 5);
            this.tblDetalhes.Controls.Add(this.lblEtiquetaCriadoEm, 0, 6);
            this.tblDetalhes.Controls.Add(this.lblValorCriadoEm, 1, 6);
            this.tblDetalhes.Location = new System.Drawing.Point(24, 98);
            this.tblDetalhes.Name = "tblDetalhes";
            this.tblDetalhes.RowCount = 7;
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571F));
            this.tblDetalhes.Size = new System.Drawing.Size(572, 244);
            this.tblDetalhes.TabIndex = 1;
            // 
            // lblEtiquetaCodigo
            // 
            this.lblEtiquetaCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaCodigo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaCodigo.Location = new System.Drawing.Point(3, 0);
            this.lblEtiquetaCodigo.Name = "lblEtiquetaCodigo";
            this.lblEtiquetaCodigo.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaCodigo.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaCodigo.TabIndex = 0;
            this.lblEtiquetaCodigo.Text = "Código";
            // 
            // lblValorCodigo
            // 
            this.lblValorCodigo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorCodigo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorCodigo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorCodigo.Location = new System.Drawing.Point(174, 0);
            this.lblValorCodigo.Name = "lblValorCodigo";
            this.lblValorCodigo.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorCodigo.Size = new System.Drawing.Size(395, 34);
            this.lblValorCodigo.TabIndex = 1;
            this.lblValorCodigo.Text = "—";
            // 
            // lblEtiquetaTipo
            // 
            this.lblEtiquetaTipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaTipo.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaTipo.Location = new System.Drawing.Point(3, 34);
            this.lblEtiquetaTipo.Name = "lblEtiquetaTipo";
            this.lblEtiquetaTipo.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaTipo.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaTipo.TabIndex = 2;
            this.lblEtiquetaTipo.Text = "Tipo";
            // 
            // lblValorTipo
            // 
            this.lblValorTipo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorTipo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorTipo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorTipo.Location = new System.Drawing.Point(174, 34);
            this.lblValorTipo.Name = "lblValorTipo";
            this.lblValorTipo.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorTipo.Size = new System.Drawing.Size(395, 34);
            this.lblValorTipo.TabIndex = 3;
            this.lblValorTipo.Text = "—";
            // 
            // lblEtiquetaEstado
            // 
            this.lblEtiquetaEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaEstado.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaEstado.Location = new System.Drawing.Point(3, 68);
            this.lblEtiquetaEstado.Name = "lblEtiquetaEstado";
            this.lblEtiquetaEstado.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaEstado.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaEstado.TabIndex = 4;
            this.lblEtiquetaEstado.Text = "Estado";
            // 
            // lblValorEstado
            // 
            this.lblValorEstado.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorEstado.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorEstado.Location = new System.Drawing.Point(174, 68);
            this.lblValorEstado.Name = "lblValorEstado";
            this.lblValorEstado.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorEstado.Size = new System.Drawing.Size(395, 34);
            this.lblValorEstado.TabIndex = 5;
            this.lblValorEstado.Text = "—";
            // 
            // lblEtiquetaPrioridade
            // 
            this.lblEtiquetaPrioridade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaPrioridade.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaPrioridade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaPrioridade.Location = new System.Drawing.Point(3, 102);
            this.lblEtiquetaPrioridade.Name = "lblEtiquetaPrioridade";
            this.lblEtiquetaPrioridade.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaPrioridade.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaPrioridade.TabIndex = 6;
            this.lblEtiquetaPrioridade.Text = "Prioridade";
            // 
            // lblValorPrioridade
            // 
            this.lblValorPrioridade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorPrioridade.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorPrioridade.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorPrioridade.Location = new System.Drawing.Point(174, 102);
            this.lblValorPrioridade.Name = "lblValorPrioridade";
            this.lblValorPrioridade.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorPrioridade.Size = new System.Drawing.Size(395, 34);
            this.lblValorPrioridade.TabIndex = 7;
            this.lblValorPrioridade.Text = "—";
            // 
            // lblEtiquetaResponsavel
            // 
            this.lblEtiquetaResponsavel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaResponsavel.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaResponsavel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaResponsavel.Location = new System.Drawing.Point(3, 136);
            this.lblEtiquetaResponsavel.Name = "lblEtiquetaResponsavel";
            this.lblEtiquetaResponsavel.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaResponsavel.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaResponsavel.TabIndex = 8;
            this.lblEtiquetaResponsavel.Text = "Responsável";
            // 
            // lblValorResponsavel
            // 
            this.lblValorResponsavel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorResponsavel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorResponsavel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorResponsavel.Location = new System.Drawing.Point(174, 136);
            this.lblValorResponsavel.Name = "lblValorResponsavel";
            this.lblValorResponsavel.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorResponsavel.Size = new System.Drawing.Size(395, 34);
            this.lblValorResponsavel.TabIndex = 9;
            this.lblValorResponsavel.Text = "—";
            // 
            // lblEtiquetaOrigem
            // 
            this.lblEtiquetaOrigem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaOrigem.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaOrigem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaOrigem.Location = new System.Drawing.Point(3, 170);
            this.lblEtiquetaOrigem.Name = "lblEtiquetaOrigem";
            this.lblEtiquetaOrigem.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaOrigem.Size = new System.Drawing.Size(165, 34);
            this.lblEtiquetaOrigem.TabIndex = 10;
            this.lblEtiquetaOrigem.Text = "Origem";
            // 
            // lblValorOrigem
            // 
            this.lblValorOrigem.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorOrigem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorOrigem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorOrigem.Location = new System.Drawing.Point(174, 170);
            this.lblValorOrigem.Name = "lblValorOrigem";
            this.lblValorOrigem.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorOrigem.Size = new System.Drawing.Size(395, 34);
            this.lblValorOrigem.TabIndex = 11;
            this.lblValorOrigem.Text = "—";
            // 
            // lblEtiquetaCriadoEm
            // 
            this.lblEtiquetaCriadoEm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblEtiquetaCriadoEm.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEtiquetaCriadoEm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEtiquetaCriadoEm.Location = new System.Drawing.Point(3, 204);
            this.lblEtiquetaCriadoEm.Name = "lblEtiquetaCriadoEm";
            this.lblEtiquetaCriadoEm.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblEtiquetaCriadoEm.Size = new System.Drawing.Size(165, 40);
            this.lblEtiquetaCriadoEm.TabIndex = 12;
            this.lblEtiquetaCriadoEm.Text = "Criado em";
            // 
            // lblValorCriadoEm
            // 
            this.lblValorCriadoEm.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblValorCriadoEm.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblValorCriadoEm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblValorCriadoEm.Location = new System.Drawing.Point(174, 204);
            this.lblValorCriadoEm.Name = "lblValorCriadoEm";
            this.lblValorCriadoEm.Padding = new System.Windows.Forms.Padding(10, 7, 4, 4);
            this.lblValorCriadoEm.Size = new System.Drawing.Size(395, 40);
            this.lblValorCriadoEm.TabIndex = 13;
            this.lblValorCriadoEm.Text = "—";
            // 
            // btnFechar
            // 
            this.btnFechar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnFechar.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnFechar.FlatAppearance.BorderSize = 0;
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnFechar.ForeColor = System.Drawing.Color.White;
            this.btnFechar.Location = new System.Drawing.Point(488, 368);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(108, 34);
            this.btnFechar.TabIndex = 2;
            this.btnFechar.Text = "Fechar";
            this.btnFechar.UseVisualStyleBackColor = false;
            // 
            // FormDetalhesCaso
            // 
            this.AcceptButton = this.btnFechar;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.CancelButton = this.btnFechar;
            this.ClientSize = new System.Drawing.Size(620, 430);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.tblDetalhes);
            this.Controls.Add(this.pnlFaixa);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormDetalhesCaso";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Detalhes do caso — Face Expert";
            this.pnlFaixa.ResumeLayout(false);
            this.pnlFaixa.PerformLayout();
            this.tblDetalhes.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
