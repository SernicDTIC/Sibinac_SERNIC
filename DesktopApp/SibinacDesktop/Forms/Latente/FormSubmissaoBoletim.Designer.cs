using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Latente;

partial class FormSubmissaoBoletim
{
    private System.ComponentModel.IContainer components = null;
    private Panel pnlCabecalho;
    private Label lblTitulo;
    private Label lblSubtitulo;
    private Panel pnlResumo;
    private Panel pnlMetricas;
    private Panel pnlDetalhes;
    private Label lblIcone;
    private Label lblEstado;
    private Label lblNumeroRegisto;
    private Label lblResolucao;
    private Label lblUlf;
    private Label lblBases;
    private Label lblImpressões;
    private Label lblZonas;
    private Label lblFolhas;
    private Label lblEstadoFinal;
    private Label lblMetricasTitulo;
    private Label lblDetalhesTitulo;
    private Label lblRotuloImpressões;
    private Label lblRotuloZonas;
    private Label lblRotuloFolhas;
    private Label lblRotuloRegisto;
    private Label lblRotuloResolucao;
    private Label lblRotuloBases;
    private Button btnNovaAquisicao;
    private Button btnFechar;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSubmissaoBoletim));
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.pnlResumo = new System.Windows.Forms.Panel();
            this.lblEstado = new System.Windows.Forms.Label();
            this.lblIcone = new System.Windows.Forms.Label();
            this.lblMetricasTitulo = new System.Windows.Forms.Label();
            this.pnlMetricas = new System.Windows.Forms.Panel();
            this.lblRotuloImpressões = new System.Windows.Forms.Label();
            this.lblRotuloZonas = new System.Windows.Forms.Label();
            this.lblRotuloFolhas = new System.Windows.Forms.Label();
            this.lblImpressões = new System.Windows.Forms.Label();
            this.lblZonas = new System.Windows.Forms.Label();
            this.lblFolhas = new System.Windows.Forms.Label();
            this.lblDetalhesTitulo = new System.Windows.Forms.Label();
            this.pnlDetalhes = new System.Windows.Forms.Panel();
            this.lblRotuloRegisto = new System.Windows.Forms.Label();
            this.lblRotuloResolucao = new System.Windows.Forms.Label();
            this.lblRotuloBases = new System.Windows.Forms.Label();
            this.lblNumeroRegisto = new System.Windows.Forms.Label();
            this.lblResolucao = new System.Windows.Forms.Label();
            this.lblBases = new System.Windows.Forms.Label();
            this.lblEstadoFinal = new System.Windows.Forms.Label();
            this.lblUlf = new System.Windows.Forms.Label();
            this.btnNovaAquisicao = new System.Windows.Forms.Button();
            this.btnFechar = new System.Windows.Forms.Button();
            this.pnlCabecalho.SuspendLayout();
            this.pnlResumo.SuspendLayout();
            this.pnlMetricas.SuspendLayout();
            this.pnlDetalhes.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlCabecalho.Controls.Add(this.lblSubtitulo);
            this.pnlCabecalho.Controls.Add(this.lblTitulo);
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Location = new System.Drawing.Point(0, 0);
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Size = new System.Drawing.Size(500, 82);
            this.pnlCabecalho.TabIndex = 3;
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(222)))), ((int)(((byte)(210)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(24, 46);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(344, 15);
            this.lblSubtitulo.TabIndex = 0;
            this.lblSubtitulo.Text = "O boletim foi enviado para controlo de qualidade da Perícia.";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(22, 14);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(262, 30);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "✓  Submissão concluída";
            // 
            // pnlResumo
            // 
            this.pnlResumo.BackColor = System.Drawing.Color.White;
            this.pnlResumo.Controls.Add(this.lblEstado);
            this.pnlResumo.Controls.Add(this.lblIcone);
            this.pnlResumo.Controls.Add(this.lblMetricasTitulo);
            this.pnlResumo.Controls.Add(this.pnlMetricas);
            this.pnlResumo.Controls.Add(this.lblDetalhesTitulo);
            this.pnlResumo.Controls.Add(this.pnlDetalhes);
            this.pnlResumo.Location = new System.Drawing.Point(20, 98);
            this.pnlResumo.Name = "pnlResumo";
            this.pnlResumo.Size = new System.Drawing.Size(460, 286);
            this.pnlResumo.TabIndex = 2;
            // 
            // lblEstado
            // 
            this.lblEstado.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblEstado.Location = new System.Drawing.Point(70, 24);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(260, 24);
            this.lblEstado.TabIndex = 0;
            this.lblEstado.Text = "REGISTO SUBMETIDO COM SUCESSO";
            // 
            // lblIcone
            // 
            this.lblIcone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.lblIcone.Font = new System.Drawing.Font("Segoe UI Symbol", 20F, System.Drawing.FontStyle.Bold);
            this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(150)))), ((int)(((byte)(105)))));
            this.lblIcone.Location = new System.Drawing.Point(18, 14);
            this.lblIcone.Name = "lblIcone";
            this.lblIcone.Size = new System.Drawing.Size(44, 44);
            this.lblIcone.TabIndex = 1;
            this.lblIcone.Text = "✓";
            this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblMetricasTitulo
            // 
            this.lblMetricasTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblMetricasTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblMetricasTitulo.Location = new System.Drawing.Point(18, 68);
            this.lblMetricasTitulo.Name = "lblMetricasTitulo";
            this.lblMetricasTitulo.Size = new System.Drawing.Size(240, 18);
            this.lblMetricasTitulo.TabIndex = 2;
            this.lblMetricasTitulo.Text = "📊  RESUMO DA AQUISIÇÃO";
            // 
            // pnlMetricas
            // 
            this.pnlMetricas.Controls.Add(this.lblRotuloImpressões);
            this.pnlMetricas.Controls.Add(this.lblRotuloZonas);
            this.pnlMetricas.Controls.Add(this.lblRotuloFolhas);
            this.pnlMetricas.Controls.Add(this.lblImpressões);
            this.pnlMetricas.Controls.Add(this.lblZonas);
            this.pnlMetricas.Controls.Add(this.lblFolhas);
            this.pnlMetricas.Location = new System.Drawing.Point(18, 90);
            this.pnlMetricas.Name = "pnlMetricas";
            this.pnlMetricas.Size = new System.Drawing.Size(424, 58);
            this.pnlMetricas.TabIndex = 3;
            // 
            // lblRotuloImpressões
            // 
            this.lblRotuloImpressões.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRotuloImpressões.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloImpressões.Location = new System.Drawing.Point(0, 2);
            this.lblRotuloImpressões.Name = "lblRotuloImpressões";
            this.lblRotuloImpressões.Size = new System.Drawing.Size(141, 18);
            this.lblRotuloImpressões.TabIndex = 0;
            this.lblRotuloImpressões.Text = "◉ IMPRESSÕES";
            this.lblRotuloImpressões.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRotuloZonas
            // 
            this.lblRotuloZonas.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRotuloZonas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloZonas.Location = new System.Drawing.Point(141, 2);
            this.lblRotuloZonas.Name = "lblRotuloZonas";
            this.lblRotuloZonas.Size = new System.Drawing.Size(141, 18);
            this.lblRotuloZonas.TabIndex = 1;
            this.lblRotuloZonas.Text = "⛶ ZONAS";
            this.lblRotuloZonas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblRotuloFolhas
            // 
            this.lblRotuloFolhas.Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblRotuloFolhas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloFolhas.Location = new System.Drawing.Point(282, 2);
            this.lblRotuloFolhas.Name = "lblRotuloFolhas";
            this.lblRotuloFolhas.Size = new System.Drawing.Size(141, 18);
            this.lblRotuloFolhas.TabIndex = 2;
            this.lblRotuloFolhas.Text = "▤ FOLHAS";
            this.lblRotuloFolhas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblImpressões
            // 
            this.lblImpressões.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblImpressões.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.lblImpressões.Location = new System.Drawing.Point(0, 20);
            this.lblImpressões.Name = "lblImpressões";
            this.lblImpressões.Size = new System.Drawing.Size(141, 28);
            this.lblImpressões.TabIndex = 3;
            this.lblImpressões.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblZonas
            // 
            this.lblZonas.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblZonas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.lblZonas.Location = new System.Drawing.Point(141, 20);
            this.lblZonas.Name = "lblZonas";
            this.lblZonas.Size = new System.Drawing.Size(141, 28);
            this.lblZonas.TabIndex = 4;
            this.lblZonas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblFolhas
            // 
            this.lblFolhas.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblFolhas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(52)))), ((int)(((byte)(14)))));
            this.lblFolhas.Location = new System.Drawing.Point(282, 20);
            this.lblFolhas.Name = "lblFolhas";
            this.lblFolhas.Size = new System.Drawing.Size(141, 28);
            this.lblFolhas.TabIndex = 5;
            this.lblFolhas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDetalhesTitulo
            // 
            this.lblDetalhesTitulo.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblDetalhesTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblDetalhesTitulo.Location = new System.Drawing.Point(18, 156);
            this.lblDetalhesTitulo.Name = "lblDetalhesTitulo";
            this.lblDetalhesTitulo.Size = new System.Drawing.Size(240, 18);
            this.lblDetalhesTitulo.TabIndex = 4;
            this.lblDetalhesTitulo.Text = "ℹ  DETALHES DO REGISTO";
            // 
            // pnlDetalhes
            // 
            this.pnlDetalhes.Controls.Add(this.lblRotuloRegisto);
            this.pnlDetalhes.Controls.Add(this.lblRotuloResolucao);
            this.pnlDetalhes.Controls.Add(this.lblRotuloBases);
            this.pnlDetalhes.Controls.Add(this.lblNumeroRegisto);
            this.pnlDetalhes.Controls.Add(this.lblResolucao);
            this.pnlDetalhes.Controls.Add(this.lblBases);
            this.pnlDetalhes.Controls.Add(this.lblEstadoFinal);
            this.pnlDetalhes.Location = new System.Drawing.Point(18, 178);
            this.pnlDetalhes.Name = "pnlDetalhes";
            this.pnlDetalhes.Size = new System.Drawing.Size(424, 96);
            this.pnlDetalhes.TabIndex = 5;
            // 
            // lblRotuloRegisto
            // 
            this.lblRotuloRegisto.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRotuloRegisto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloRegisto.Location = new System.Drawing.Point(0, 0);
            this.lblRotuloRegisto.Name = "lblRotuloRegisto";
            this.lblRotuloRegisto.Size = new System.Drawing.Size(124, 18);
            this.lblRotuloRegisto.TabIndex = 0;
            this.lblRotuloRegisto.Text = "#  Registo";
            // 
            // lblRotuloResolucao
            // 
            this.lblRotuloResolucao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRotuloResolucao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloResolucao.Location = new System.Drawing.Point(0, 23);
            this.lblRotuloResolucao.Name = "lblRotuloResolucao";
            this.lblRotuloResolucao.Size = new System.Drawing.Size(124, 18);
            this.lblRotuloResolucao.TabIndex = 1;
            this.lblRotuloResolucao.Text = "◩  Resolução / ULF";
            // 
            // lblRotuloBases
            // 
            this.lblRotuloBases.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblRotuloBases.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblRotuloBases.Location = new System.Drawing.Point(0, 46);
            this.lblRotuloBases.Name = "lblRotuloBases";
            this.lblRotuloBases.Size = new System.Drawing.Size(124, 18);
            this.lblRotuloBases.TabIndex = 2;
            this.lblRotuloBases.Text = "⛁  Bases";
            // 
            // lblNumeroRegisto
            // 
            this.lblNumeroRegisto.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNumeroRegisto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblNumeroRegisto.Location = new System.Drawing.Point(128, 0);
            this.lblNumeroRegisto.Name = "lblNumeroRegisto";
            this.lblNumeroRegisto.Size = new System.Drawing.Size(296, 18);
            this.lblNumeroRegisto.TabIndex = 3;
            // 
            // lblResolucao
            // 
            this.lblResolucao.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblResolucao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblResolucao.Location = new System.Drawing.Point(128, 23);
            this.lblResolucao.Name = "lblResolucao";
            this.lblResolucao.Size = new System.Drawing.Size(296, 18);
            this.lblResolucao.TabIndex = 4;
            // 
            // lblBases
            // 
            this.lblBases.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBases.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblBases.Location = new System.Drawing.Point(128, 46);
            this.lblBases.Name = "lblBases";
            this.lblBases.Size = new System.Drawing.Size(296, 18);
            this.lblBases.TabIndex = 5;
            // 
            // lblEstadoFinal
            // 
            this.lblEstadoFinal.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
            this.lblEstadoFinal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblEstadoFinal.Location = new System.Drawing.Point(0, 70);
            this.lblEstadoFinal.Name = "lblEstadoFinal";
            this.lblEstadoFinal.Size = new System.Drawing.Size(424, 24);
            this.lblEstadoFinal.TabIndex = 6;
            this.lblEstadoFinal.Text = "ℹ  Aguardando avaliação de qualidade e aprovação pericial.";
            // 
            // lblUlf
            // 
            this.lblUlf.Location = new System.Drawing.Point(0, 0);
            this.lblUlf.Name = "lblUlf";
            this.lblUlf.Size = new System.Drawing.Size(100, 23);
            this.lblUlf.TabIndex = 0;
            // 
            // btnNovaAquisicao
            // 
            this.btnNovaAquisicao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnNovaAquisicao.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovaAquisicao.FlatAppearance.BorderSize = 0;
            this.btnNovaAquisicao.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovaAquisicao.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNovaAquisicao.ForeColor = System.Drawing.Color.White;
            this.btnNovaAquisicao.Location = new System.Drawing.Point(20, 400);
            this.btnNovaAquisicao.Name = "btnNovaAquisicao";
            this.btnNovaAquisicao.Size = new System.Drawing.Size(222, 42);
            this.btnNovaAquisicao.TabIndex = 1;
            this.btnNovaAquisicao.Text = "＋  Nova Aquisição";
            this.btnNovaAquisicao.UseVisualStyleBackColor = false;
            this.btnNovaAquisicao.Click += new System.EventHandler(this.btnNovaAquisicao_Click);
            // 
            // btnFechar
            // 
            this.btnFechar.BackColor = System.Drawing.Color.White;
            this.btnFechar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFechar.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(203)))), ((int)(((byte)(213)))), ((int)(((byte)(225)))));
            this.btnFechar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFechar.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnFechar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.btnFechar.Location = new System.Drawing.Point(252, 400);
            this.btnFechar.Name = "btnFechar";
            this.btnFechar.Size = new System.Drawing.Size(228, 42);
            this.btnFechar.TabIndex = 0;
            this.btnFechar.Text = "✕  Fechar";
            this.btnFechar.UseVisualStyleBackColor = false;
            this.btnFechar.Click += new System.EventHandler(this.btnFechar_Click);
            // 
            // FormSubmissaoBoletim
            // 
            this.AcceptButton = this.btnNovaAquisicao;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnFechar;
            this.ClientSize = new System.Drawing.Size(500, 460);
            this.Controls.Add(this.btnFechar);
            this.Controls.Add(this.btnNovaAquisicao);
            this.Controls.Add(this.pnlResumo);
            this.Controls.Add(this.pnlCabecalho);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormSubmissaoBoletim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "SIBINAC — Resultado da submissão";
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlCabecalho.PerformLayout();
            this.pnlResumo.ResumeLayout(false);
            this.pnlMetricas.ResumeLayout(false);
            this.pnlDetalhes.ResumeLayout(false);
            this.ResumeLayout(false);

    }

}
