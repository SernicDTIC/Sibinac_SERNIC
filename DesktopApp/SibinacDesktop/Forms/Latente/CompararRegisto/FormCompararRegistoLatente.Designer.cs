namespace SibinacDesktop.Forms.Latente.CompararRegisto
{
    partial class FormCompararRegistoLatente
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlTopo;
        private System.Windows.Forms.Label lblIcone;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.SplitContainer splitImagens;
        private System.Windows.Forms.GroupBox grpLadoA;
        private System.Windows.Forms.Button btnCarregarA;
        private System.Windows.Forms.PictureBox picLadoA;
        private System.Windows.Forms.GroupBox grpLadoB;
        private System.Windows.Forms.Button btnCarregarB;
        private System.Windows.Forms.PictureBox picLadoB;
        private System.Windows.Forms.Panel pnlParecer;
        private System.Windows.Forms.Label lblScoreTitulo;
        private System.Windows.Forms.TrackBar trkScore;
        private System.Windows.Forms.Label lblScoreValor;
        private System.Windows.Forms.TextBox txtObservacoes;
        private System.Windows.Forms.Button btnPositivo;
        private System.Windows.Forms.Button btnInconclusivo;
        private System.Windows.Forms.Button btnNegativo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.splitImagens = new System.Windows.Forms.SplitContainer();
            this.grpLadoA = new System.Windows.Forms.GroupBox();
            this.btnCarregarA = new System.Windows.Forms.Button();
            this.picLadoA = new System.Windows.Forms.PictureBox();
            this.grpLadoB = new System.Windows.Forms.GroupBox();
            this.btnCarregarB = new System.Windows.Forms.Button();
            this.picLadoB = new System.Windows.Forms.PictureBox();
            this.pnlParecer = new System.Windows.Forms.Panel();
            this.lblScoreTitulo = new System.Windows.Forms.Label();
            this.trkScore = new System.Windows.Forms.TrackBar();
            this.lblScoreValor = new System.Windows.Forms.Label();
            this.txtObservacoes = new System.Windows.Forms.TextBox();
            this.btnPositivo = new System.Windows.Forms.Button();
            this.btnInconclusivo = new System.Windows.Forms.Button();
            this.btnNegativo = new System.Windows.Forms.Button();
            this.pnlTopo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitImagens)).BeginInit();
            this.splitImagens.Panel1.SuspendLayout();
            this.splitImagens.Panel2.SuspendLayout();
            this.splitImagens.SuspendLayout();
            this.grpLadoA.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLadoA)).BeginInit();
            this.grpLadoB.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLadoB)).BeginInit();
            this.pnlParecer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkScore)).BeginInit();
            this.SuspendLayout();

            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Height = 76;
            this.pnlTopo.Controls.Add(this.lblIcone);
            this.pnlTopo.Controls.Add(this.lblTitulo);
            this.pnlTopo.Controls.Add(this.lblSubtitulo);

            this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 24F);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblIcone.Location = new System.Drawing.Point(18, 18);
            this.lblIcone.Size = new System.Drawing.Size(44, 40);
            this.lblIcone.Text = "\uE8C8";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(68, 14);
            this.lblTitulo.Text = "Latente — Comparar Registo (1:1)";

            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
            this.lblSubtitulo.Location = new System.Drawing.Point(70, 44);
            this.lblSubtitulo.Text = "Comparação lado a lado de impressões digitais latentes e candidatos";

            this.splitImagens.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitImagens.SplitterDistance = 520;
            this.splitImagens.Panel1.Padding = new System.Windows.Forms.Padding(12, 12, 6, 8);
            this.splitImagens.Panel1.Controls.Add(this.grpLadoA);
            this.splitImagens.Panel2.Padding = new System.Windows.Forms.Padding(6, 12, 12, 8);
            this.splitImagens.Panel2.Controls.Add(this.grpLadoB);

            this.grpLadoA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLadoA.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpLadoA.Text = "Impressão A (Latente / Referência)";
            this.grpLadoA.Controls.Add(this.picLadoA);
            this.grpLadoA.Controls.Add(this.btnCarregarA);

            this.btnCarregarA.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCarregarA.Height = 32;
            this.btnCarregarA.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnCarregarA.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCarregarA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarregarA.ForeColor = System.Drawing.Color.White;
            this.btnCarregarA.Text = "Carregar Imagem A...";
            this.btnCarregarA.UseVisualStyleBackColor = false;
            this.btnCarregarA.Click += new System.EventHandler(this.btnCarregarA_Click);

            this.picLadoA.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picLadoA.BackColor = System.Drawing.Color.FromArgb(24, 15, 11);
            this.picLadoA.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.grpLadoB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpLadoB.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpLadoB.Text = "Impressão B (Candidato)";
            this.grpLadoB.Controls.Add(this.picLadoB);
            this.grpLadoB.Controls.Add(this.btnCarregarB);

            this.btnCarregarB.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnCarregarB.Height = 32;
            this.btnCarregarB.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
            this.btnCarregarB.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCarregarB.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCarregarB.ForeColor = System.Drawing.Color.White;
            this.btnCarregarB.Text = "Carregar Imagem B...";
            this.btnCarregarB.UseVisualStyleBackColor = false;
            this.btnCarregarB.Click += new System.EventHandler(this.btnCarregarB_Click);

            this.picLadoB.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picLadoB.BackColor = System.Drawing.Color.FromArgb(24, 15, 11);
            this.picLadoB.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.pnlParecer.BackColor = System.Drawing.Color.FromArgb(255, 248, 235);
            this.pnlParecer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlParecer.Height = 108;
            this.pnlParecer.Controls.Add(this.lblScoreTitulo);
            this.pnlParecer.Controls.Add(this.trkScore);
            this.pnlParecer.Controls.Add(this.lblScoreValor);
            this.pnlParecer.Controls.Add(this.txtObservacoes);
            this.pnlParecer.Controls.Add(this.btnPositivo);
            this.pnlParecer.Controls.Add(this.btnInconclusivo);
            this.pnlParecer.Controls.Add(this.btnNegativo);

            this.lblScoreTitulo.AutoSize = true;
            this.lblScoreTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblScoreTitulo.Location = new System.Drawing.Point(16, 16);
            this.lblScoreTitulo.Text = "Semelhança estimada:";

            this.trkScore.Location = new System.Drawing.Point(155, 10);
            this.trkScore.Maximum = 100;
            this.trkScore.Size = new System.Drawing.Size(220, 45);
            this.trkScore.TickFrequency = 10;
            this.trkScore.Value = 50;
            this.trkScore.Scroll += new System.EventHandler(this.trkScore_Scroll);

            this.lblScoreValor.AutoSize = true;
            this.lblScoreValor.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblScoreValor.ForeColor = System.Drawing.Color.FromArgb(236, 61, 13);
            this.lblScoreValor.Location = new System.Drawing.Point(382, 13);
            this.lblScoreValor.Text = "50%";

            this.txtObservacoes.Location = new System.Drawing.Point(16, 54);
            this.txtObservacoes.Multiline = true;
            this.txtObservacoes.Size = new System.Drawing.Size(560, 40);
            this.txtObservacoes.Text = "Observações periciais / contagem de minúcias...";

            this.btnPositivo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnPositivo.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnPositivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPositivo.FlatAppearance.BorderSize = 0;
            this.btnPositivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPositivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnPositivo.ForeColor = System.Drawing.Color.White;
            this.btnPositivo.Location = new System.Drawing.Point(615, 52);
            this.btnPositivo.Size = new System.Drawing.Size(135, 38);
            this.btnPositivo.Text = "✓  Positivo";
            this.btnPositivo.UseVisualStyleBackColor = false;
            this.btnPositivo.Click += new System.EventHandler(this.btnPositivo_Click);

            this.btnInconclusivo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnInconclusivo.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnInconclusivo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInconclusivo.FlatAppearance.BorderSize = 0;
            this.btnInconclusivo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInconclusivo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnInconclusivo.ForeColor = System.Drawing.Color.White;
            this.btnInconclusivo.Location = new System.Drawing.Point(758, 52);
            this.btnInconclusivo.Size = new System.Drawing.Size(140, 38);
            this.btnInconclusivo.Text = "?  Inconclusivo";
            this.btnInconclusivo.UseVisualStyleBackColor = false;
            this.btnInconclusivo.Click += new System.EventHandler(this.btnInconclusivo_Click);

            this.btnNegativo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnNegativo.BackColor = System.Drawing.Color.FromArgb(200, 60, 60);
            this.btnNegativo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNegativo.FlatAppearance.BorderSize = 0;
            this.btnNegativo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNegativo.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNegativo.ForeColor = System.Drawing.Color.White;
            this.btnNegativo.Location = new System.Drawing.Point(906, 52);
            this.btnNegativo.Size = new System.Drawing.Size(130, 38);
            this.btnNegativo.Text = "✕  Negativo";
            this.btnNegativo.UseVisualStyleBackColor = false;
            this.btnNegativo.Click += new System.EventHandler(this.btnNegativo_Click);

            this.BackColor = System.Drawing.Color.FromArgb(240, 244, 248);
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.Controls.Add(this.splitImagens);
            this.Controls.Add(this.pnlParecer);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FormCompararRegistoLatente";
            this.Text = "SIBINAC — Latente | Comparar Registo";

            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.splitImagens.Panel1.ResumeLayout(false);
            this.splitImagens.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitImagens)).EndInit();
            this.splitImagens.ResumeLayout(false);
            this.grpLadoA.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLadoA)).EndInit();
            this.grpLadoB.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLadoB)).EndInit();
            this.pnlParecer.ResumeLayout(false);
            this.pnlParecer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkScore)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
