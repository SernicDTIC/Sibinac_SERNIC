namespace SibinacDesktop.Forms.Modules
{
    partial class FormSelecaoWorkflow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSelecaoWorkflow));
            this.tblPrincipal = new System.Windows.Forms.TableLayoutPanel();
            this.pnlBarraTopo = new System.Windows.Forms.Panel();
            this.lblSessaoTopo = new System.Windows.Forms.Label();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this._btnRegisto = new System.Windows.Forms.Button();
            this.pnlRodape = new System.Windows.Forms.Panel();
            this._btnCaptura = new SibinacDesktop.Forms.Modules.CardButton();
            this._btnAcessoLegitimo = new SibinacDesktop.Forms.Modules.CardButton();
            this.tblPrincipal.SuspendLayout();
            this.pnlBarraTopo.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            this.SuspendLayout();
            // 
            // tblPrincipal
            // 
            this.tblPrincipal.ColumnCount = 1;
            this.tblPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblPrincipal.Controls.Add(this.pnlBarraTopo, 0, 0);
            this.tblPrincipal.Controls.Add(this.pnlConteudo, 0, 1);
            this.tblPrincipal.Controls.Add(this.pnlRodape, 0, 2);
            this.tblPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tblPrincipal.Location = new System.Drawing.Point(0, 0);
            this.tblPrincipal.Name = "tblPrincipal";
            this.tblPrincipal.RowCount = 3;
            this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 56F));
            this.tblPrincipal.Size = new System.Drawing.Size(1307, 748);
            this.tblPrincipal.TabIndex = 0;
            // 
            // pnlBarraTopo
            // 
            this.pnlBarraTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.pnlBarraTopo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlBarraTopo.Controls.Add(this.lblSessaoTopo);
            this.pnlBarraTopo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBarraTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlBarraTopo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlBarraTopo.Name = "pnlBarraTopo";
            this.pnlBarraTopo.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.pnlBarraTopo.Size = new System.Drawing.Size(1307, 34);
            this.pnlBarraTopo.TabIndex = 0;
            // 
            // lblSessaoTopo
            // 
            this.lblSessaoTopo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSessaoTopo.AutoSize = true;
            this.lblSessaoTopo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessaoTopo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(95)))), ((int)(((byte)(102)))), ((int)(((byte)(112)))));
            this.lblSessaoTopo.Location = new System.Drawing.Point(-24, 8);
            this.lblSessaoTopo.Name = "lblSessaoTopo";
            this.lblSessaoTopo.Size = new System.Drawing.Size(60, 15);
            this.lblSessaoTopo.TabIndex = 2;
            this.lblSessaoTopo.Text = "Sessão: —";
            // 
            // pnlConteudo
            // 
            this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.pnlConteudo.Controls.Add(this._btnRegisto);
            this.pnlConteudo.Controls.Add(this._btnCaptura);
            this.pnlConteudo.Controls.Add(this._btnAcessoLegitimo);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(0, 34);
            this.pnlConteudo.Margin = new System.Windows.Forms.Padding(0);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Size = new System.Drawing.Size(1307, 658);
            this.pnlConteudo.TabIndex = 1;
            // 
            // _btnRegisto
            // 
            this._btnRegisto.Anchor = System.Windows.Forms.AnchorStyles.None;
            this._btnRegisto.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(245)))), ((int)(((byte)(247)))));
            this._btnRegisto.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnRegisto.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(204)))), ((int)(((byte)(210)))));
            this._btnRegisto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnRegisto.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._btnRegisto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(82)))), ((int)(((byte)(92)))));
            this._btnRegisto.Location = new System.Drawing.Point(266, 380);
            this._btnRegisto.Name = "_btnRegisto";
            this._btnRegisto.Size = new System.Drawing.Size(711, 52);
            this._btnRegisto.TabIndex = 0;
            this._btnRegisto.Text = "Registo";
            this._btnRegisto.UseVisualStyleBackColor = false;
            this._btnRegisto.Click += new System.EventHandler(this.BtnRegisto_Click);
            // 
            // pnlRodape
            // 
            this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRodape.Location = new System.Drawing.Point(0, 692);
            this.pnlRodape.Margin = new System.Windows.Forms.Padding(0);
            this.pnlRodape.Name = "pnlRodape";
            this.pnlRodape.Size = new System.Drawing.Size(1307, 56);
            this.pnlRodape.TabIndex = 2;
            // 
            // _btnCaptura
            // 
            this._btnCaptura.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnCaptura.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._btnCaptura.Codigo = "CAPTURA";
            this._btnCaptura.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnCaptura.Descricao = "Registo e captura de novo boletim de impressões latentes.";
            this._btnCaptura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnCaptura.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnCaptura.Icone = "";
            this._btnCaptura.Location = new System.Drawing.Point(286, 220);
            this._btnCaptura.Margin = new System.Windows.Forms.Padding(10, 8, 4, 12);
            this._btnCaptura.Name = "_btnCaptura";
            this._btnCaptura.Simbolo = "";
            this._btnCaptura.Size = new System.Drawing.Size(324, 145);
            this._btnCaptura.TabIndex = 1;
            this._btnCaptura.TabStop = false;
            this._btnCaptura.Titulo = "Captura de boletim";
            this._btnCaptura.UseVisualStyleBackColor = false;
            this._btnCaptura.Click += new System.EventHandler(this.BtnCaptura_Click);
            // 
            // _btnAcessoLegitimo
            // 
            this._btnAcessoLegitimo.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this._btnAcessoLegitimo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this._btnAcessoLegitimo.Codigo = "ACESSO";
            this._btnAcessoLegitimo.Cursor = System.Windows.Forms.Cursors.Hand;
            this._btnAcessoLegitimo.Descricao = "Consulta e acesso legítimo a boletins já registados.";
            this._btnAcessoLegitimo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnAcessoLegitimo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this._btnAcessoLegitimo.Icone = "";
            this._btnAcessoLegitimo.Location = new System.Drawing.Point(658, 220);
            this._btnAcessoLegitimo.Margin = new System.Windows.Forms.Padding(4, 8, 10, 12);
            this._btnAcessoLegitimo.Name = "_btnAcessoLegitimo";
            this._btnAcessoLegitimo.Simbolo = "";
            this._btnAcessoLegitimo.Size = new System.Drawing.Size(300, 146);
            this._btnAcessoLegitimo.TabIndex = 2;
            this._btnAcessoLegitimo.TabStop = false;
            this._btnAcessoLegitimo.Titulo = "Acesso Legitimo";
            this._btnAcessoLegitimo.UseVisualStyleBackColor = false;
            this._btnAcessoLegitimo.Click += new System.EventHandler(this.BtnAcessoLegitimo_Click);
            // 
            // FormSelecaoWorkflow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(238)))), ((int)(((byte)(242)))));
            this.ClientSize = new System.Drawing.Size(1307, 748);
            this.Controls.Add(this.tblPrincipal);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(480, 360);
            this.Name = "FormSelecaoWorkflow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SIBINAC — Seleção de WorkFlow";
            this.Load += new System.EventHandler(this.FormSelecaoWorkflow_Load);
            this.tblPrincipal.ResumeLayout(false);
            this.pnlBarraTopo.ResumeLayout(false);
            this.pnlBarraTopo.PerformLayout();
            this.pnlConteudo.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tblPrincipal;
        private System.Windows.Forms.Panel pnlBarraTopo;
        private System.Windows.Forms.Label lblSessaoTopo;
        private System.Windows.Forms.Panel pnlConteudo;
        private CardButton _btnCaptura;
        private CardButton _btnAcessoLegitimo;
        private System.Windows.Forms.Panel pnlRodape;
        private System.Windows.Forms.Button _btnRegisto;
    }
}