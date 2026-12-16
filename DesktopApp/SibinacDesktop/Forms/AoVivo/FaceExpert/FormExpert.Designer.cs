using System;
using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.FaceExpert;

partial class FormExpert
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    private Panel pnlTopo;
    private Panel pnlNavegacao;
    private Panel pnlConteudo;
    private Panel pnlCabecalho;
    private Label lblMarca;
    private Label lblUtilizador;
    private TextBox txtPesquisa;
    private Button btnPesquisar;
    private Button btnNovoCaso;
    private Button btnTerminar;
    private Panel pnlPainel;
    private Panel pnlCasos;
    private Panel pnlIdentidades;
    private Panel pnlLineups;
    private DataGridView dgvCasos;
    private FlowLayoutPanel flpIdentidades;
    private FlowLayoutPanel flpMetricas;
    private ComboBox cmbEstado;
    private ComboBox cmbPrioridade;
    private ComboBox cmbOrigem;
    private Label lblContagemCasos;
    private Label lblTituloVista;
    private Label lblSubtituloVista;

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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormExpert));
            this.pnlTopo = new System.Windows.Forms.Panel();
            this.btnTerminar = new System.Windows.Forms.Button();
            this.lblUtilizador = new System.Windows.Forms.Label();
            this.lblMarca = new System.Windows.Forms.Label();
            this.pnlNavegacao = new System.Windows.Forms.Panel();
            this.pnlConteudo = new System.Windows.Forms.Panel();
            this.pnlPainel = new System.Windows.Forms.Panel();
            this.pnlCasos = new System.Windows.Forms.Panel();
            this.pnlIdentidades = new System.Windows.Forms.Panel();
            this.pnlLineups = new System.Windows.Forms.Panel();
            this.pnlCabecalho = new System.Windows.Forms.Panel();
            this.btnNovoCaso = new System.Windows.Forms.Button();
            this.btnPesquisar = new System.Windows.Forms.Button();
            this.txtPesquisa = new System.Windows.Forms.TextBox();
            this.lblSubtituloVista = new System.Windows.Forms.Label();
            this.lblTituloVista = new System.Windows.Forms.Label();
            this.pnlTopo.SuspendLayout();
            this.pnlConteudo.SuspendLayout();
            this.pnlCabecalho.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTopo
            // 
            this.pnlTopo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlTopo.Controls.Add(this.btnTerminar);
            this.pnlTopo.Controls.Add(this.lblUtilizador);
            this.pnlTopo.Controls.Add(this.lblMarca);
            this.pnlTopo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopo.Location = new System.Drawing.Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new System.Drawing.Size(1120, 72);
            this.pnlTopo.TabIndex = 0;
            // 
            // btnTerminar
            // 
            this.btnTerminar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTerminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnTerminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTerminar.FlatAppearance.BorderSize = 0;
            this.btnTerminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTerminar.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnTerminar.ForeColor = System.Drawing.Color.White;
            this.btnTerminar.Location = new System.Drawing.Point(1024, 17);
            this.btnTerminar.Name = "btnTerminar";
            this.btnTerminar.Size = new System.Drawing.Size(72, 34);
            this.btnTerminar.TabIndex = 2;
            this.btnTerminar.Text = "Terminar";
            this.btnTerminar.UseVisualStyleBackColor = false;
            // 
            // lblUtilizador
            // 
            this.lblUtilizador.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUtilizador.BackColor = System.Drawing.Color.Transparent;
            this.lblUtilizador.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblUtilizador.ForeColor = System.Drawing.Color.White;
            this.lblUtilizador.Location = new System.Drawing.Point(790, 21);
            this.lblUtilizador.Name = "lblUtilizador";
            this.lblUtilizador.Size = new System.Drawing.Size(220, 24);
            this.lblUtilizador.TabIndex = 1;
            this.lblUtilizador.Text = "Utilizador";
            this.lblUtilizador.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.BackColor = System.Drawing.Color.Transparent;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(172)))), ((int)(((byte)(0)))));
            this.lblMarca.Location = new System.Drawing.Point(24, 21);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(298, 32);
            this.lblMarca.TabIndex = 0;
            this.lblMarca.Text = "SIBINAC  /  FACE EXPERT";
            // 
            // pnlNavegacao
            // 
            this.pnlNavegacao.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.pnlNavegacao.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlNavegacao.Location = new System.Drawing.Point(0, 72);
            this.pnlNavegacao.Name = "pnlNavegacao";
            this.pnlNavegacao.Size = new System.Drawing.Size(220, 608);
            this.pnlNavegacao.TabIndex = 1;
            // 
            // pnlConteudo
            // 
            this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlConteudo.Controls.Add(this.pnlPainel);
            this.pnlConteudo.Controls.Add(this.pnlCasos);
            this.pnlConteudo.Controls.Add(this.pnlIdentidades);
            this.pnlConteudo.Controls.Add(this.pnlLineups);
            this.pnlConteudo.Controls.Add(this.pnlCabecalho);
            this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlConteudo.Location = new System.Drawing.Point(220, 72);
            this.pnlConteudo.Name = "pnlConteudo";
            this.pnlConteudo.Size = new System.Drawing.Size(900, 608);
            this.pnlConteudo.TabIndex = 2;
            // 
            // pnlPainel
            // 
            this.pnlPainel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlPainel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPainel.Location = new System.Drawing.Point(0, 112);
            this.pnlPainel.Name = "pnlPainel";
            this.pnlPainel.Size = new System.Drawing.Size(900, 496);
            this.pnlPainel.TabIndex = 0;
            // 
            // pnlCasos
            // 
            this.pnlCasos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlCasos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCasos.Location = new System.Drawing.Point(0, 112);
            this.pnlCasos.Name = "pnlCasos";
            this.pnlCasos.Size = new System.Drawing.Size(900, 496);
            this.pnlCasos.TabIndex = 1;
            this.pnlCasos.Visible = false;
            // 
            // pnlIdentidades
            // 
            this.pnlIdentidades.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlIdentidades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIdentidades.Location = new System.Drawing.Point(0, 112);
            this.pnlIdentidades.Name = "pnlIdentidades";
            this.pnlIdentidades.Size = new System.Drawing.Size(900, 496);
            this.pnlIdentidades.TabIndex = 2;
            this.pnlIdentidades.Visible = false;
            // 
            // pnlLineups
            // 
            this.pnlLineups.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.pnlLineups.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLineups.Location = new System.Drawing.Point(0, 112);
            this.pnlLineups.Name = "pnlLineups";
            this.pnlLineups.Size = new System.Drawing.Size(900, 496);
            this.pnlLineups.TabIndex = 3;
            this.pnlLineups.Visible = false;
            // 
            // pnlCabecalho
            // 
            this.pnlCabecalho.BackColor = System.Drawing.Color.White;
            this.pnlCabecalho.Controls.Add(this.btnNovoCaso);
            this.pnlCabecalho.Controls.Add(this.btnPesquisar);
            this.pnlCabecalho.Controls.Add(this.txtPesquisa);
            this.pnlCabecalho.Controls.Add(this.lblSubtituloVista);
            this.pnlCabecalho.Controls.Add(this.lblTituloVista);
            this.pnlCabecalho.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCabecalho.Location = new System.Drawing.Point(0, 0);
            this.pnlCabecalho.Name = "pnlCabecalho";
            this.pnlCabecalho.Size = new System.Drawing.Size(900, 112);
            this.pnlCabecalho.TabIndex = 4;
            // 
            // btnNovoCaso
            // 
            this.btnNovoCaso.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNovoCaso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(61)))), ((int)(((byte)(13)))));
            this.btnNovoCaso.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNovoCaso.FlatAppearance.BorderSize = 0;
            this.btnNovoCaso.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNovoCaso.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnNovoCaso.ForeColor = System.Drawing.Color.White;
            this.btnNovoCaso.Location = new System.Drawing.Point(746, 76);
            this.btnNovoCaso.Name = "btnNovoCaso";
            this.btnNovoCaso.Size = new System.Drawing.Size(128, 30);
            this.btnNovoCaso.TabIndex = 4;
            this.btnNovoCaso.Text = "+ Novo caso";
            this.btnNovoCaso.UseVisualStyleBackColor = false;
            // 
            // btnPesquisar
            // 
            this.btnPesquisar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(25)))), ((int)(((byte)(18)))));
            this.btnPesquisar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPesquisar.FlatAppearance.BorderSize = 0;
            this.btnPesquisar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPesquisar.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnPesquisar.ForeColor = System.Drawing.Color.White;
            this.btnPesquisar.Location = new System.Drawing.Point(342, 77);
            this.btnPesquisar.Name = "btnPesquisar";
            this.btnPesquisar.Size = new System.Drawing.Size(94, 28);
            this.btnPesquisar.TabIndex = 3;
            this.btnPesquisar.Text = "Pesquisar";
            this.btnPesquisar.UseVisualStyleBackColor = false;
            // 
            // txtPesquisa
            // 
            this.txtPesquisa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPesquisa.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPesquisa.Location = new System.Drawing.Point(26, 78);
            this.txtPesquisa.Name = "txtPesquisa";
            this.txtPesquisa.Size = new System.Drawing.Size(310, 25);
            this.txtPesquisa.TabIndex = 2;
            // 
            // lblSubtituloVista
            // 
            this.lblSubtituloVista.AutoSize = true;
            this.lblSubtituloVista.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtituloVista.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtituloVista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(118)))), ((int)(((byte)(90)))), ((int)(((byte)(70)))));
            this.lblSubtituloVista.Location = new System.Drawing.Point(28, 53);
            this.lblSubtituloVista.Name = "lblSubtituloVista";
            this.lblSubtituloVista.Size = new System.Drawing.Size(337, 15);
            this.lblSubtituloVista.TabIndex = 1;
            this.lblSubtituloVista.Text = "Visão operacional de casos, identidades e comparações faciais.";
            // 
            // lblTituloVista
            // 
            this.lblTituloVista.AutoSize = true;
            this.lblTituloVista.BackColor = System.Drawing.Color.Transparent;
            this.lblTituloVista.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTituloVista.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(27)))), ((int)(((byte)(20)))));
            this.lblTituloVista.Location = new System.Drawing.Point(26, 20);
            this.lblTituloVista.Name = "lblTituloVista";
            this.lblTituloVista.Size = new System.Drawing.Size(249, 37);
            this.lblTituloVista.TabIndex = 0;
            this.lblTituloVista.Text = "Painel Face Expert";
            // 
            // FormExpert
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(248)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1120, 680);
            this.Controls.Add(this.pnlConteudo);
            this.Controls.Add(this.pnlNavegacao);
            this.Controls.Add(this.pnlTopo);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "FormExpert";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "SIBINAC — Face Expert";
            this.pnlTopo.ResumeLayout(false);
            this.pnlTopo.PerformLayout();
            this.pnlConteudo.ResumeLayout(false);
            this.pnlCabecalho.ResumeLayout(false);
            this.pnlCabecalho.PerformLayout();
            this.ResumeLayout(false);

    }

    #endregion
}
