using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Dashboard;

partial class FormPaginaPrincipal
{
	private System.ComponentModel.IContainer components;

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
		this.pnlHeader = new System.Windows.Forms.Panel();
		this.lblIcone = new System.Windows.Forms.Label();
		this.lblTitulo = new System.Windows.Forms.Label();
		this.lblSubtitulo = new System.Windows.Forms.Label();
		this.lblSessao = new System.Windows.Forms.Label();
		this.pnlIndicadores = new System.Windows.Forms.Panel();
		this.flowIndicadores = new System.Windows.Forms.FlowLayoutPanel();
		this.pnlConteudo = new System.Windows.Forms.Panel();
		this.flowFuncionalidades = new System.Windows.Forms.FlowLayoutPanel();
		this.pnlRodape = new System.Windows.Forms.Panel();
		this.lblRodapeInfo = new System.Windows.Forms.Label();
		this.pnlHeader.SuspendLayout();
		this.pnlIndicadores.SuspendLayout();
		this.pnlConteudo.SuspendLayout();
		this.pnlRodape.SuspendLayout();
		base.SuspendLayout();
		this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(40, 25, 18);
		this.pnlHeader.Controls.Add(this.lblIcone);
		this.pnlHeader.Controls.Add(this.lblTitulo);
		this.pnlHeader.Controls.Add(this.lblSubtitulo);
		this.pnlHeader.Controls.Add(this.lblSessao);
		this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlHeader.Location = new System.Drawing.Point(0, 0);
		this.pnlHeader.Name = "pnlHeader";
		this.pnlHeader.Size = new System.Drawing.Size(1180, 96);
		this.pnlHeader.TabIndex = 0;
		this.lblIcone.Font = new System.Drawing.Font("Segoe MDL2 Assets", 26f);
		this.lblIcone.ForeColor = System.Drawing.Color.FromArgb(233, 172, 0);
		this.lblIcone.Location = new System.Drawing.Point(24, 26);
		this.lblIcone.Name = "lblIcone";
		this.lblIcone.Size = new System.Drawing.Size(44, 44);
		this.lblIcone.TabIndex = 0;
		this.lblIcone.Text = "\ue80f";
		this.lblIcone.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		this.lblTitulo.AutoSize = true;
		this.lblTitulo.Font = new System.Drawing.Font("Segoe UI Semibold", 18f, System.Drawing.FontStyle.Bold);
		this.lblTitulo.ForeColor = System.Drawing.Color.White;
		this.lblTitulo.Location = new System.Drawing.Point(86, 22);
		this.lblTitulo.Name = "lblTitulo";
		this.lblTitulo.Size = new System.Drawing.Size(220, 32);
		this.lblTitulo.TabIndex = 1;
		this.lblTitulo.Text = "DASHBOARD GERAL";
		this.lblSubtitulo.AutoSize = true;
		this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(238, 222, 200);
		this.lblSubtitulo.Location = new System.Drawing.Point(88, 58);
		this.lblSubtitulo.Name = "lblSubtitulo";
		this.lblSubtitulo.Size = new System.Drawing.Size(180, 15);
		this.lblSubtitulo.TabIndex = 2;
		this.lblSubtitulo.Text = "Visão global do sistema";
		this.lblSessao.AutoSize = true;
		this.lblSessao.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblSessao.Font = new System.Drawing.Font("Segoe UI", 8.5f);
		this.lblSessao.ForeColor = System.Drawing.Color.FromArgb(238, 222, 200);
		this.lblSessao.Location = new System.Drawing.Point(880, 58);
		this.lblSessao.Name = "lblSessao";
		this.lblSessao.Size = new System.Drawing.Size(260, 15);
		this.lblSessao.TabIndex = 3;
		this.lblSessao.Text = "Sessão: — • Sem perfil";
		this.pnlIndicadores.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlIndicadores.Controls.Add(this.flowIndicadores);
		this.pnlIndicadores.Dock = System.Windows.Forms.DockStyle.Top;
		this.pnlIndicadores.Location = new System.Drawing.Point(0, 96);
		this.pnlIndicadores.Name = "pnlIndicadores";
		this.pnlIndicadores.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
		this.pnlIndicadores.Size = new System.Drawing.Size(1180, 96);
		this.pnlIndicadores.TabIndex = 1;
		this.flowIndicadores.AutoScroll = false;
		this.flowIndicadores.BackColor = System.Drawing.Color.Transparent;
		this.flowIndicadores.Dock = System.Windows.Forms.DockStyle.Fill;
		this.flowIndicadores.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
		this.flowIndicadores.Location = new System.Drawing.Point(14, 8);
		this.flowIndicadores.Name = "flowIndicadores";
		this.flowIndicadores.Size = new System.Drawing.Size(1152, 80);
		this.flowIndicadores.TabIndex = 0;
		this.flowIndicadores.WrapContents = true;
		this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlConteudo.Controls.Add(this.flowFuncionalidades);
		this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlConteudo.Location = new System.Drawing.Point(0, 192);
		this.pnlConteudo.Name = "pnlConteudo";
		this.pnlConteudo.Padding = new System.Windows.Forms.Padding(18);
		this.pnlConteudo.Size = new System.Drawing.Size(1180, 494);
		this.pnlConteudo.TabIndex = 2;
		this.flowFuncionalidades.AutoScroll = true;
		this.flowFuncionalidades.BackColor = System.Drawing.Color.Transparent;
		this.flowFuncionalidades.Dock = System.Windows.Forms.DockStyle.Fill;
		this.flowFuncionalidades.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
		this.flowFuncionalidades.Location = new System.Drawing.Point(18, 18);
		this.flowFuncionalidades.Name = "flowFuncionalidades";
		this.flowFuncionalidades.Size = new System.Drawing.Size(1144, 458);
		this.flowFuncionalidades.TabIndex = 0;
		this.flowFuncionalidades.WrapContents = true;
		this.pnlRodape.BackColor = System.Drawing.Color.White;
		this.pnlRodape.Controls.Add(this.lblRodapeInfo);
		this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
		this.pnlRodape.Location = new System.Drawing.Point(0, 686);
		this.pnlRodape.Name = "pnlRodape";
		this.pnlRodape.Size = new System.Drawing.Size(1180, 34);
		this.pnlRodape.TabIndex = 3;
		this.lblRodapeInfo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.lblRodapeInfo.Font = new System.Drawing.Font("Segoe UI", 8f);
		this.lblRodapeInfo.ForeColor = System.Drawing.Color.FromArgb(118, 90, 70);
		this.lblRodapeInfo.Name = "lblRodapeInfo";
		this.lblRodapeInfo.Size = new System.Drawing.Size(1180, 34);
		this.lblRodapeInfo.TabIndex = 0;
		this.lblRodapeInfo.Text = "© 2026 SERNIC • SIBINAC • República de Moçambique";
		this.lblRodapeInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
		base.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		base.ClientSize = new System.Drawing.Size(1180, 720);
		base.Controls.Add(this.pnlConteudo);
		base.Controls.Add(this.pnlRodape);
		base.Controls.Add(this.pnlIndicadores);
		base.Controls.Add(this.pnlHeader);
		this.Font = new System.Drawing.Font("Segoe UI", 9f);
		this.MinimumSize = new System.Drawing.Size(720, 480);
		base.Name = "FormPaginaPrincipal";
		this.Text = "SIBINAC — Dashboard Geral";
		base.Load += new System.EventHandler(this.FormPaginaPrincipal_Load);
		this.pnlHeader.ResumeLayout(false);
		this.pnlHeader.PerformLayout();
		this.pnlIndicadores.ResumeLayout(false);
		this.pnlConteudo.ResumeLayout(false);
		this.pnlRodape.ResumeLayout(false);
		base.ResumeLayout(false);
	}

	#endregion
}
