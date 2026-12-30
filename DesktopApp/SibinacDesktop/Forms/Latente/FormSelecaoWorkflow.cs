using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Latente;

public partial class FormSelecaoWorkflow : Form
{
	private readonly ModuloSistema _modulo;

	private readonly Usuario _utilizador;

	private string _workflowSelecionado = "Captura de Boletim";

	private IContainer components;

	private TableLayoutPanel tblPrincipal;

	private Panel pnlBarraTopo;

	private Label lblTituloTopo;

	private Label lblSubTituloTopo;

	private Label lblSessaoTopo;

	private Panel pnlConteudo;

	private TableLayoutPanel tblWorkflow;

	private Label lblInstrucao;

	private CardButton _btnCaptura;

	private CardButton _btnDigitalizacao;

	private CardButton _btnAcessoLegitimo;

	private Panel pnlRodape;

	private Button _btnRegisto;

	public FormSelecaoWorkflow()
	{
		InitializeComponent();
		AplicarIdentidadeVisual();
		EstiloSibinac.AplicarBase(this);
	}

	private void AplicarIdentidadeVisual()
	{
		pnlBarraTopo.BackColor = Paleta.CastanhoPetroleo;
		pnlBarraTopo.Paint += (s, e) =>
		{
			int w = pnlBarraTopo.Width;
			int y = pnlBarraTopo.Height - 4;
			int w1 = (int)(w * 0.65f);
			int w2 = (int)(w * 0.25f);
			using var b1 = new SolidBrush(Paleta.Vermelho);
			using var b2 = new SolidBrush(Paleta.Dourado);
			using var b3 = new SolidBrush(Paleta.CianoLogo);
			e.Graphics.FillRectangle(b1, 0, y, w1, 4);
			e.Graphics.FillRectangle(b2, w1, y, w2, 4);
			e.Graphics.FillRectangle(b3, w1 + w2, y, w - (w1 + w2), 4);
		};

		pnlConteudo.BackColor = Paleta.FundoAvinado;
		pnlConteudo.Resize += (s, e) => CentralizarWorkflow();
		pnlRodape.BackColor = Paleta.FundoAvinado;
		pnlRodape.Paint += (s, e) =>
		{
			using var pen = new Pen(Paleta.Borda, 1f);
			e.Graphics.DrawLine(pen, 24, 0, pnlRodape.Width - 24, 0);
		};

		lblTituloTopo.ForeColor = Color.White;
		lblSubTituloTopo.ForeColor = Paleta.Dourado;
		lblSessaoTopo.ForeColor = Paleta.CianoLogo;
		lblInstrucao.ForeColor = Paleta.TextoSuave;

		_btnRegisto.BackColor = Paleta.Vermelho;
		_btnRegisto.ForeColor = Color.White;
		_btnRegisto.FlatAppearance.BorderSize = 0;
		_btnRegisto.Cursor = Cursors.Hand;
		_btnRegisto.Width = 290;
		_btnRegisto.Height = 48;
		_btnRegisto.MouseEnter += (s, e) => _btnRegisto.BackColor = Paleta.VermelhoEscuro;
		_btnRegisto.MouseLeave += (s, e) => _btnRegisto.BackColor = Paleta.Vermelho;

		BackColor = Paleta.FundoAvinado;
		CentralizarWorkflow();
	}

	private void CentralizarWorkflow()
	{
		if (tblWorkflow == null || pnlConteudo == null) return;
		tblWorkflow.Dock = DockStyle.None;
		int maxW = Math.Min(900, Math.Max(780, pnlConteudo.ClientSize.Width - 48));
		int maxH = Math.Min(355, Math.Max(310, pnlConteudo.ClientSize.Height - 24));
		tblWorkflow.Size = new Size(maxW, maxH);
		tblWorkflow.Location = new Point(
			Math.Max(0, (pnlConteudo.ClientSize.Width - tblWorkflow.Width) / 2),
			Math.Max(0, (pnlConteudo.ClientSize.Height - tblWorkflow.Height) / 2));
	}

	public FormSelecaoWorkflow(ModuloSistema modulo, Usuario utilizador)
		: this()
	{
		_modulo = modulo;
		_utilizador = utilizador;
	}

	private void FormSelecaoWorkflow_Load(object sender, EventArgs e)
	{
		if (!DesignMode)
		{
			AtualizarTextos();
			SelecionarWorkflow(_workflowSelecionado);
			CentralizarWorkflow();
		}
	}

	private void AtualizarTextos()
	{
		string text = _modulo?.Titulo ?? "Seleção de WorkFlow";
		Text = "SIBINAC — " + text;
		lblTituloTopo.Text = "SELEÇÃO DE WORKFLOW";
		lblSubTituloTopo.Text = _modulo?.Descricao ?? "";
		string text2 = _utilizador?.NomeExibicao ?? "—";
		string text3 = _utilizador?.Perfil ?? "—";
		lblSessaoTopo.Text = "Sessão: " + text2 + " • " + text3;
		lblInstrucao.Text = "Seleccione o workflow desejado e clique no botão abaixo para começar.";
	}

	private void SelecionarWorkflow(string workflow)
	{
		_workflowSelecionado = workflow;
		bool ehCaptura = string.Equals(workflow, "Captura de Boletim", StringComparison.OrdinalIgnoreCase);
		bool ehDigitalizacao = string.Equals(workflow, "Digitalização de Boletim", StringComparison.OrdinalIgnoreCase);
		bool ehAcesso = string.Equals(workflow, "Acesso Legítimo", StringComparison.OrdinalIgnoreCase);

		_btnCaptura.SetSelecionado(ehCaptura);
		if (_btnDigitalizacao != null)
		{
			_btnDigitalizacao.SetSelecionado(ehDigitalizacao);
		}
		_btnAcessoLegitimo.SetSelecionado(ehAcesso);

		if (ehCaptura)
		{
			_btnRegisto.Text = "INICIAR CAPTURA";
		}
		else if (ehDigitalizacao)
		{
			_btnRegisto.Text = "INICIAR DIGITALIZAÇÃO";
		}
		else if (ehAcesso)
		{
			_btnRegisto.Text = "INICIAR ACESSO LEGÍTIMO";
		}
		else
		{
			_btnRegisto.Text = "CONTINUAR";
		}

		lblInstrucao.Text = $"Workflow selecionado: «{_workflowSelecionado}» — clique em «{_btnRegisto.Text}» para continuar.";
	}

	private void BtnCaptura_Click(object sender, EventArgs e)
	{
		SelecionarWorkflow("Captura de Boletim");
	}

	private void BtnDigitalizacao_Click(object sender, EventArgs e)
	{
		SelecionarWorkflow("Digitalização de Boletim");
	}

	private void BtnAcessoLegitimo_Click(object sender, EventArgs e)
	{
		SelecionarWorkflow("Acesso Legítimo");
	}

	private void BtnRegisto_Click(object sender, EventArgs e)
	{
		if (string.Equals(_workflowSelecionado, "Captura de Boletim", StringComparison.OrdinalIgnoreCase))
		{
			Rectangle area = AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
			FormCapturaBoletim formCapturaBoletim = new FormCapturaBoletim(_utilizador);
			formCapturaBoletim.ConfigurarArea(area);
			formCapturaBoletim.Show();
			ConfirmacaoFecho.IgnorarProximoFecho(this);
			Close();
		}
		else if (string.Equals(_workflowSelecionado, "Digitalização de Boletim", StringComparison.OrdinalIgnoreCase))
		{
			Rectangle area = AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea);
			FormDigitalizacaoBoletim formDigitalizacao = new FormDigitalizacaoBoletim(_utilizador);
			formDigitalizacao.ConfigurarArea(area);
			formDigitalizacao.Show();
			ConfirmacaoFecho.IgnorarProximoFecho(this);
			Close();
		}
		else
		{
			MessageBox.Show("O workflow «Acesso Legítimo» será implementado em breve.", "SIBINAC — WorkFlow", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void DisposeLegacy(bool disposing)
	{
		if (disposing && components != null)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponentLegacy()
	{
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SibinacDesktop.Forms.Latente.FormSelecaoWorkflow));
		this.tblPrincipal = new System.Windows.Forms.TableLayoutPanel();
		this.pnlBarraTopo = new System.Windows.Forms.Panel();
		this.lblSessaoTopo = new System.Windows.Forms.Label();
		this.lblSubTituloTopo = new System.Windows.Forms.Label();
		this.lblTituloTopo = new System.Windows.Forms.Label();
		this.pnlConteudo = new System.Windows.Forms.Panel();
		this.tblWorkflow = new System.Windows.Forms.TableLayoutPanel();
		this.lblInstrucao = new System.Windows.Forms.Label();
		this._btnCaptura = new SibinacDesktop.Forms.Latente.CardButton();
		this._btnAcessoLegitimo = new SibinacDesktop.Forms.Latente.CardButton();
		this.pnlRodape = new System.Windows.Forms.Panel();
		this._btnRegisto = new System.Windows.Forms.Button();
		this.tblPrincipal.SuspendLayout();
		this.pnlBarraTopo.SuspendLayout();
		this.pnlConteudo.SuspendLayout();
		this.tblWorkflow.SuspendLayout();
		this.pnlRodape.SuspendLayout();
		base.SuspendLayout();
		this.tblPrincipal.ColumnCount = 1;
		this.tblPrincipal.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblPrincipal.Controls.Add(this.pnlBarraTopo, 0, 0);
		this.tblPrincipal.Controls.Add(this.pnlConteudo, 0, 1);
		this.tblPrincipal.Controls.Add(this.pnlRodape, 0, 2);
		this.tblPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tblPrincipal.Location = new System.Drawing.Point(0, 0);
		this.tblPrincipal.Name = "tblPrincipal";
		this.tblPrincipal.RowCount = 3;
		this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76f));
		this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblPrincipal.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110f));
		this.tblPrincipal.Size = new System.Drawing.Size(900, 620);
		this.tblPrincipal.TabIndex = 0;
		this.pnlBarraTopo.BackColor = System.Drawing.Color.FromArgb(15, 35, 60);
		this.pnlBarraTopo.Controls.Add(this.lblSessaoTopo);
		this.pnlBarraTopo.Controls.Add(this.lblSubTituloTopo);
		this.pnlBarraTopo.Controls.Add(this.lblTituloTopo);
		this.pnlBarraTopo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlBarraTopo.Location = new System.Drawing.Point(3, 3);
		this.pnlBarraTopo.Name = "pnlBarraTopo";
		this.pnlBarraTopo.Size = new System.Drawing.Size(894, 70);
		this.pnlBarraTopo.TabIndex = 0;
		this.lblSessaoTopo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
		this.lblSessaoTopo.AutoSize = true;
		this.lblSessaoTopo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSessaoTopo.ForeColor = System.Drawing.Color.FromArgb(190, 205, 224);
		this.lblSessaoTopo.Location = new System.Drawing.Point(650, 30);
		this.lblSessaoTopo.Name = "lblSessaoTopo";
		this.lblSessaoTopo.Size = new System.Drawing.Size(60, 15);
		this.lblSessaoTopo.TabIndex = 2;
		this.lblSessaoTopo.Text = "Sessão: —";
		this.lblSubTituloTopo.AutoSize = true;
		this.lblSubTituloTopo.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblSubTituloTopo.ForeColor = System.Drawing.Color.FromArgb(212, 160, 23);
		this.lblSubTituloTopo.Location = new System.Drawing.Point(24, 46);
		this.lblSubTituloTopo.Name = "lblSubTituloTopo";
		this.lblSubTituloTopo.Size = new System.Drawing.Size(99, 15);
		this.lblSubTituloTopo.TabIndex = 1;
		this.lblSubTituloTopo.Text = "Latente • Boletins";
		this.lblTituloTopo.AutoSize = true;
		this.lblTituloTopo.Font = new System.Drawing.Font("Segoe UI Semibold", 15f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.lblTituloTopo.ForeColor = System.Drawing.Color.White;
		this.lblTituloTopo.Location = new System.Drawing.Point(24, 16);
		this.lblTituloTopo.Name = "lblTituloTopo";
		this.lblTituloTopo.Size = new System.Drawing.Size(240, 28);
		this.lblTituloTopo.TabIndex = 0;
		this.lblTituloTopo.Text = "SELEÇÃO DE WORKFLOW";
		this.pnlConteudo.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		this.pnlConteudo.Controls.Add(this.tblWorkflow);
		this.pnlConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlConteudo.Location = new System.Drawing.Point(3, 79);
		this.pnlConteudo.Name = "pnlConteudo";
		this.pnlConteudo.Padding = new System.Windows.Forms.Padding(24);
		this.pnlConteudo.Size = new System.Drawing.Size(894, 428);
		this.pnlConteudo.TabIndex = 1;
		this.tblWorkflow.ColumnCount = 2;
		this.tblWorkflow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblWorkflow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50f));
		this.tblWorkflow.Controls.Add(this.lblInstrucao, 0, 0);
		this.tblWorkflow.Controls.Add(this._btnCaptura, 0, 1);
		this.tblWorkflow.Controls.Add(this._btnAcessoLegitimo, 1, 1);
		this.tblWorkflow.Dock = System.Windows.Forms.DockStyle.Fill;
		this.tblWorkflow.Location = new System.Drawing.Point(24, 24);
		this.tblWorkflow.Name = "tblWorkflow";
		this.tblWorkflow.RowCount = 2;
		this.tblWorkflow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34f));
		this.tblWorkflow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100f));
		this.tblWorkflow.Size = new System.Drawing.Size(846, 380);
		this.tblWorkflow.TabIndex = 0;
		this.lblInstrucao.Anchor = System.Windows.Forms.AnchorStyles.None;
		this.lblInstrucao.AutoSize = true;
		this.tblWorkflow.SetColumnSpan(this.lblInstrucao, 2);
		this.lblInstrucao.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.lblInstrucao.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
		this.lblInstrucao.Location = new System.Drawing.Point(352, 7);
		this.lblInstrucao.Name = "lblInstrucao";
		this.lblInstrucao.Size = new System.Drawing.Size(142, 19);
		this.lblInstrucao.TabIndex = 0;
		this.lblInstrucao.Text = "Seleccione o workflow";
		this._btnCaptura.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._btnCaptura.BackColor = System.Drawing.Color.Transparent;
		this._btnCaptura.Codigo = "CAPTURA";
		this._btnCaptura.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnCaptura.Descricao = "Registo e captura de novo boletim de impressões latentes.";
		this._btnCaptura.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnCaptura.Font = new System.Drawing.Font("Segoe UI", 9f);
		this._btnCaptura.Icone = "\ue896";
		this._btnCaptura.Location = new System.Drawing.Point(10, 44);
		this._btnCaptura.Margin = new System.Windows.Forms.Padding(10);
		this._btnCaptura.Name = "_btnCaptura";
		this._btnCaptura.Simbolo = "\ue896";
		this._btnCaptura.Size = new System.Drawing.Size(403, 326);
		this._btnCaptura.TabIndex = 1;
		this._btnCaptura.TabStop = false;
		this._btnCaptura.Titulo = "Captura de Boletim";
		this._btnCaptura.UseVisualStyleBackColor = false;
		this._btnCaptura.Click += new System.EventHandler(this.BtnCaptura_Click);
		this._btnAcessoLegitimo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
		this._btnAcessoLegitimo.BackColor = System.Drawing.Color.Transparent;
		this._btnAcessoLegitimo.Codigo = "ACESSO";
		this._btnAcessoLegitimo.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnAcessoLegitimo.Descricao = "Consulta e acesso legítimo a boletins já registados.";
		this._btnAcessoLegitimo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnAcessoLegitimo.Font = new System.Drawing.Font("Segoe UI", 9f);
		this._btnAcessoLegitimo.Icone = "\ue8c8";
		this._btnAcessoLegitimo.Location = new System.Drawing.Point(433, 44);
		this._btnAcessoLegitimo.Margin = new System.Windows.Forms.Padding(10);
		this._btnAcessoLegitimo.Name = "_btnAcessoLegitimo";
		this._btnAcessoLegitimo.Simbolo = "\ue8c8";
		this._btnAcessoLegitimo.Size = new System.Drawing.Size(403, 326);
		this._btnAcessoLegitimo.TabIndex = 2;
		this._btnAcessoLegitimo.TabStop = false;
		this._btnAcessoLegitimo.Titulo = "Acesso Legítimo";
		this._btnAcessoLegitimo.UseVisualStyleBackColor = false;
		this._btnAcessoLegitimo.Click += new System.EventHandler(this.BtnAcessoLegitimo_Click);
		this.pnlRodape.BackColor = System.Drawing.Color.Transparent;
		this.pnlRodape.Controls.Add(this._btnRegisto);
		this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Fill;
		this.pnlRodape.Location = new System.Drawing.Point(3, 513);
		this.pnlRodape.Name = "pnlRodape";
		this.pnlRodape.Padding = new System.Windows.Forms.Padding(24, 0, 24, 0);
		this.pnlRodape.Size = new System.Drawing.Size(894, 104);
		this.pnlRodape.TabIndex = 2;
		this._btnRegisto.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._btnRegisto.BackColor = System.Drawing.Color.FromArgb(2, 132, 199);
		this._btnRegisto.Cursor = System.Windows.Forms.Cursors.Hand;
		this._btnRegisto.FlatAppearance.BorderSize = 0;
		this._btnRegisto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		this._btnRegisto.Font = new System.Drawing.Font("Segoe UI Semibold", 13f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this._btnRegisto.ForeColor = System.Drawing.Color.White;
		this._btnRegisto.Location = new System.Drawing.Point(330, 32);
		this._btnRegisto.Name = "_btnRegisto";
		this._btnRegisto.Size = new System.Drawing.Size(240, 48);
		this._btnRegisto.TabIndex = 0;
		this._btnRegisto.Text = "REGISTO";
		this._btnRegisto.UseVisualStyleBackColor = false;
		this._btnRegisto.Click += new System.EventHandler(this.BtnRegisto_Click);
		base.AutoScaleDimensions = new System.Drawing.SizeF(7f, 15f);
		base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = System.Drawing.Color.FromArgb(241, 244, 248);
		base.ClientSize = new System.Drawing.Size(900, 620);
		base.Controls.Add(this.tblPrincipal);
		this.Font = new System.Drawing.Font("Segoe UI", 9f);
		base.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		base.MaximizeBox = false;
		this.MinimumSize = new System.Drawing.Size(700, 480);
		base.Name = "FormSelecaoWorkflow";
		base.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "SIBINAC — Seleção de WorkFlow";
		base.Load += new System.EventHandler(this.FormSelecaoWorkflow_Load);
		this.tblPrincipal.ResumeLayout(false);
		this.pnlBarraTopo.ResumeLayout(false);
		this.pnlBarraTopo.PerformLayout();
		this.pnlConteudo.ResumeLayout(false);
		this.tblWorkflow.ResumeLayout(false);
		this.tblWorkflow.PerformLayout();
		this.pnlRodape.ResumeLayout(false);
		base.ResumeLayout(false);
	}
}
