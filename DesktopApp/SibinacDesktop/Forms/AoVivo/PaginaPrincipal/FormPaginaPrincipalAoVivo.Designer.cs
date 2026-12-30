namespace SibinacDesktop.Forms.AoVivo.PaginaPrincipal
{
    partial class FormPaginaPrincipalAoVivo
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.Button btnAtualizar;
        private System.Windows.Forms.FlowLayoutPanel flpKpis;
        private System.Windows.Forms.Panel pnlKpiAquisicoes;
        private System.Windows.Forms.Label lblKpiAquisicoesTitulo;
        private System.Windows.Forms.Label lblKpiAquisicoesValor;
        private System.Windows.Forms.Panel pnlKpiCasos;
        private System.Windows.Forms.Label lblKpiCasosTitulo;
        private System.Windows.Forms.Label lblKpiCasosValor;
        private System.Windows.Forms.Panel pnlKpiLatencia;
        private System.Windows.Forms.Label lblKpiLatenciaTitulo;
        private System.Windows.Forms.Label lblKpiLatenciaValor;
        private System.Windows.Forms.FlowLayoutPanel flpAtalhos;
        private System.Windows.Forms.Button btnAbrirAquisicao;
        private System.Windows.Forms.Button btnAbrirFaceExpert;
        private System.Windows.Forms.Button btnAbrirMonitorizacao;
        private System.Windows.Forms.GroupBox grpAquisicoes;
        private System.Windows.Forms.DataGridView dgvAquisicoes;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.btnAtualizar = new System.Windows.Forms.Button();
            this.flpKpis = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlKpiAquisicoes = new System.Windows.Forms.Panel();
            this.lblKpiAquisicoesTitulo = new System.Windows.Forms.Label();
            this.lblKpiAquisicoesValor = new System.Windows.Forms.Label();
            this.pnlKpiCasos = new System.Windows.Forms.Panel();
            this.lblKpiCasosTitulo = new System.Windows.Forms.Label();
            this.lblKpiCasosValor = new System.Windows.Forms.Label();
            this.pnlKpiLatencia = new System.Windows.Forms.Panel();
            this.lblKpiLatenciaTitulo = new System.Windows.Forms.Label();
            this.lblKpiLatenciaValor = new System.Windows.Forms.Label();
            this.flpAtalhos = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAbrirAquisicao = new System.Windows.Forms.Button();
            this.btnAbrirFaceExpert = new System.Windows.Forms.Button();
            this.btnAbrirMonitorizacao = new System.Windows.Forms.Button();
            this.grpAquisicoes = new System.Windows.Forms.GroupBox();
            this.dgvAquisicoes = new System.Windows.Forms.DataGridView();
            this.pnlTopo.SuspendLayout();
            this.flpKpis.SuspendLayout();
            this.pnlKpiAquisicoes.SuspendLayout();
            this.pnlKpiCasos.SuspendLayout();
            this.pnlKpiLatencia.SuspendLayout();
            this.flpAtalhos.SuspendLayout();
            this.grpAquisicoes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAquisicoes)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);
            this.pnlTopo.Controls.Add(this.btnAtualizar);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1050, 76);
            this.pnlTopo.TabIndex = 0;
            // 
            // lblIcone
            // 
            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.TabIndex = 0;
            this.lblIcone.Text = "\uE960";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(286, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Ao Vivo — Página Principal";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(455, 17);
            this.lblSubtitulo.TabIndex = 2;
            this.lblSubtitulo.Text = "Captura biométrica em tempo real, Face Expert e monitorização operacional";
            // 
            // btnAtualizar
            // 
            this.btnAtualizar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAtualizar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnAtualizar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAtualizar.FlatAppearance.BorderSize = 0;
            this.btnAtualizar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAtualizar.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.btnAtualizar.ForeColor = System.Drawing.Color.White;
            this.btnAtualizar.Location = new System.Drawing.Point(915, 22);
            this.btnAtualizar.Name = "btnAtualizar";
            this.btnAtualizar.Size = new System.Drawing.Size(115, 34);
            this.btnAtualizar.TabIndex = 3;
            this.btnAtualizar.Text = "Atualizar";
            this.btnAtualizar.UseVisualStyleBackColor = false;
            this.btnAtualizar.Click += new System.EventHandler(this.btnAtualizar_Click);
            // 
            // flpKpis
            // 
            this.flpKpis.Controls.Add(this.pnlKpiAquisicoes);
            this.flpKpis.Controls.Add(this.pnlKpiCasos);
            this.flpKpis.Controls.Add(this.pnlKpiLatencia);
            this.flpKpis.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKpis.Location = new System.Drawing.Point(0, 76);
            this.flpKpis.Name = "flpKpis";
            this.flpKpis.Padding = new System.Windows.Forms.Padding(18, 16, 18, 8);
            this.flpKpis.Size = new System.Drawing.Size(1050, 118);
            this.flpKpis.TabIndex = 1;
            // 
            // pnlKpiAquisicoes
            // 
            this.pnlKpiAquisicoes.BackColor = System.Drawing.Color.White;
            this.pnlKpiAquisicoes.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiAquisicoes.Controls.Add(this.lblKpiAquisicoesTitulo);
            this.pnlKpiAquisicoes.Controls.Add(this.lblKpiAquisicoesValor);
            this.pnlKpiAquisicoes.Location = new System.Drawing.Point(18, 16);
            this.pnlKpiAquisicoes.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiAquisicoes.Name = "pnlKpiAquisicoes";
            this.pnlKpiAquisicoes.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiAquisicoes.TabIndex = 0;
            // 
            // lblKpiAquisicoesTitulo
            // 
            this.lblKpiAquisicoesTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiAquisicoesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiAquisicoesTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiAquisicoesTitulo.Name = "lblKpiAquisicoesTitulo";
            this.lblKpiAquisicoesTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiAquisicoesTitulo.TabIndex = 0;
            this.lblKpiAquisicoesTitulo.Text = "AQUISIÇÕES AO VIVO";
            // 
            // lblKpiAquisicoesValor
            // 
            this.lblKpiAquisicoesValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiAquisicoesValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.lblKpiAquisicoesValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiAquisicoesValor.Name = "lblKpiAquisicoesValor";
            this.lblKpiAquisicoesValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiAquisicoesValor.TabIndex = 1;
            this.lblKpiAquisicoesValor.Text = "—";
            // 
            // pnlKpiCasos
            // 
            this.pnlKpiCasos.BackColor = System.Drawing.Color.White;
            this.pnlKpiCasos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiCasos.Controls.Add(this.lblKpiCasosTitulo);
            this.pnlKpiCasos.Controls.Add(this.lblKpiCasosValor);
            this.pnlKpiCasos.Location = new System.Drawing.Point(292, 16);
            this.pnlKpiCasos.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiCasos.Name = "pnlKpiCasos";
            this.pnlKpiCasos.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiCasos.TabIndex = 1;
            // 
            // lblKpiCasosTitulo
            // 
            this.lblKpiCasosTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiCasosTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiCasosTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiCasosTitulo.Name = "lblKpiCasosTitulo";
            this.lblKpiCasosTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiCasosTitulo.TabIndex = 0;
            this.lblKpiCasosTitulo.Text = "CASOS FACE EXPERT";
            // 
            // lblKpiCasosValor
            // 
            this.lblKpiCasosValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiCasosValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.lblKpiCasosValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiCasosValor.Name = "lblKpiCasosValor";
            this.lblKpiCasosValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiCasosValor.TabIndex = 1;
            this.lblKpiCasosValor.Text = "—";
            // 
            // pnlKpiLatencia
            // 
            this.pnlKpiLatencia.BackColor = System.Drawing.Color.White;
            this.pnlKpiLatencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKpiLatencia.Controls.Add(this.lblKpiLatenciaTitulo);
            this.pnlKpiLatencia.Controls.Add(this.lblKpiLatenciaValor);
            this.pnlKpiLatencia.Location = new System.Drawing.Point(566, 16);
            this.pnlKpiLatencia.Margin = new System.Windows.Forms.Padding(0, 0, 14, 0);
            this.pnlKpiLatencia.Name = "pnlKpiLatencia";
            this.pnlKpiLatencia.Size = new System.Drawing.Size(260, 86);
            this.pnlKpiLatencia.TabIndex = 2;
            // 
            // lblKpiLatenciaTitulo
            // 
            this.lblKpiLatenciaTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiLatenciaTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblKpiLatenciaTitulo.Location = new System.Drawing.Point(14, 12);
            this.lblKpiLatenciaTitulo.Name = "lblKpiLatenciaTitulo";
            this.lblKpiLatenciaTitulo.Size = new System.Drawing.Size(232, 18);
            this.lblKpiLatenciaTitulo.TabIndex = 0;
            this.lblKpiLatenciaTitulo.Text = "LATÊNCIA POSTGRESQL";
            // 
            // lblKpiLatenciaValor
            // 
            this.lblKpiLatenciaValor.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblKpiLatenciaValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblKpiLatenciaValor.Location = new System.Drawing.Point(12, 34);
            this.lblKpiLatenciaValor.Name = "lblKpiLatenciaValor";
            this.lblKpiLatenciaValor.Size = new System.Drawing.Size(232, 40);
            this.lblKpiLatenciaValor.TabIndex = 1;
            this.lblKpiLatenciaValor.Text = "—";
            // 
            // flpAtalhos
            // 
            this.flpAtalhos.Controls.Add(this.btnAbrirAquisicao);
            this.flpAtalhos.Controls.Add(this.btnAbrirFaceExpert);
            this.flpAtalhos.Controls.Add(this.btnAbrirMonitorizacao);
            this.flpAtalhos.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpAtalhos.Location = new System.Drawing.Point(0, 194);
            this.flpAtalhos.Name = "flpAtalhos";
            this.flpAtalhos.Padding = new System.Windows.Forms.Padding(18, 6, 18, 10);
            this.flpAtalhos.Size = new System.Drawing.Size(1050, 66);
            this.flpAtalhos.TabIndex = 2;
            // 
            // btnAbrirAquisicao
            // 
            this.btnAbrirAquisicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnAbrirAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirAquisicao.FlatAppearance.BorderSize = 0;
            this.btnAbrirAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirAquisicao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnAbrirAquisicao.Location = new System.Drawing.Point(18, 6);
            this.btnAbrirAquisicao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirAquisicao.Name = "btnAbrirAquisicao";
            this.btnAbrirAquisicao.Size = new System.Drawing.Size(220, 44);
            this.btnAbrirAquisicao.TabIndex = 0;
            this.btnAbrirAquisicao.Text = "\uE960   Aquisição ao Vivo";
            this.btnAbrirAquisicao.UseVisualStyleBackColor = false;
            this.btnAbrirAquisicao.Click += new System.EventHandler(this.btnAbrirAquisicao_Click);
            // 
            // btnAbrirFaceExpert
            // 
            this.btnAbrirFaceExpert.BackColor = System.Drawing.Color.White;
            this.btnAbrirFaceExpert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirFaceExpert.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAbrirFaceExpert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirFaceExpert.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirFaceExpert.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAbrirFaceExpert.Location = new System.Drawing.Point(250, 6);
            this.btnAbrirFaceExpert.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirFaceExpert.Name = "btnAbrirFaceExpert";
            this.btnAbrirFaceExpert.Size = new System.Drawing.Size(210, 44);
            this.btnAbrirFaceExpert.TabIndex = 1;
            this.btnAbrirFaceExpert.Text = "\uE77B   Face Expert";
            this.btnAbrirFaceExpert.UseVisualStyleBackColor = false;
            this.btnAbrirFaceExpert.Click += new System.EventHandler(this.btnAbrirFaceExpert_Click);
            // 
            // btnAbrirMonitorizacao
            // 
            this.btnAbrirMonitorizacao.BackColor = System.Drawing.Color.White;
            this.btnAbrirMonitorizacao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAbrirMonitorizacao.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnAbrirMonitorizacao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAbrirMonitorizacao.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAbrirMonitorizacao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnAbrirMonitorizacao.Location = new System.Drawing.Point(472, 6);
            this.btnAbrirMonitorizacao.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.btnAbrirMonitorizacao.Name = "btnAbrirMonitorizacao";
            this.btnAbrirMonitorizacao.Size = new System.Drawing.Size(260, 44);
            this.btnAbrirMonitorizacao.TabIndex = 2;
            this.btnAbrirMonitorizacao.Text = "\uE9D9   Monitorização em Tempo Real";
            this.btnAbrirMonitorizacao.UseVisualStyleBackColor = false;
            this.btnAbrirMonitorizacao.Click += new System.EventHandler(this.btnAbrirMonitorizacao_Click);
            // 
            // grpAquisicoes
            // 
            this.grpAquisicoes.Controls.Add(this.dgvAquisicoes);
            this.grpAquisicoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAquisicoes.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.grpAquisicoes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.grpAquisicoes.Location = new System.Drawing.Point(0, 260);
            this.grpAquisicoes.Name = "grpAquisicoes";
            this.grpAquisicoes.Padding = new System.Windows.Forms.Padding(12);
            this.grpAquisicoes.Size = new System.Drawing.Size(1050, 390);
            this.grpAquisicoes.TabIndex = 3;
            this.grpAquisicoes.TabStop = false;
            this.grpAquisicoes.Text = "Últimas Aquisições ao Vivo";
            // 
            // dgvAquisicoes
            // 
            this.dgvAquisicoes.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAquisicoes.Location = new System.Drawing.Point(12, 30);
            this.dgvAquisicoes.Name = "dgvAquisicoes";
            this.dgvAquisicoes.Size = new System.Drawing.Size(1026, 348);
            this.dgvAquisicoes.TabIndex = 0;
            // 
            // FormPaginaPrincipalAoVivo
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.grpAquisicoes);
            this.Controls.Add(this.flpAtalhos);
            this.Controls.Add(this.flpKpis);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormPaginaPrincipalAoVivo";
            this.Text = "SIBINAC — Ao Vivo | Página Principal";
            this.Load += new System.EventHandler(this.FormPaginaPrincipalAoVivo_Load);
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.flpKpis.ResumeLayout(false);
            this.pnlKpiAquisicoes.ResumeLayout(false);
            this.pnlKpiCasos.ResumeLayout(false);
            this.pnlKpiLatencia.ResumeLayout(false);
            this.flpAtalhos.ResumeLayout(false);
            this.grpAquisicoes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAquisicoes)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
