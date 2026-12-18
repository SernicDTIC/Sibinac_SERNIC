using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Latente;

public partial class FormImportarBoletimEstudio : Form
{
	private static readonly Color CorSernicNavy = Paleta.CastanhoPetroleo;
	private static readonly Color CorSernicVermelho = Paleta.Vermelho;
	private static readonly Color CorSernicDourado = Paleta.Dourado;
	private static readonly Color CorFundoBase = Paleta.FundoAvinado;
	private static readonly Color CorBordaSuave = Paleta.Borda;

	private Image _origBoletim;
	private Image _origFoto;
	private Image _backupBoletim;
	private Image _backupFoto;
	private Bitmap _procBoletim;
	private Bitmap _procFoto;

	private int _rotBoletim;
	private int _rotFoto;
	private bool _flipHBoletim;
	private bool _flipVBoletim;
	private bool _editarFoto;
	private readonly bool _iniciarDiretoNoEditor;
	private bool _cropAtivo;
	// Coordenadas normalizadas [0..1] relativas à imagem exibida no preview
	private RectangleF _cropNorm = new RectangleF(0.08f, 0.08f, 0.84f, 0.84f);
	private RectangleF _cropNormInicial;
	private RectangleF _cropAnteriorAntesDesenho;
	private PointF _cropAnchorNorm;
	private Point _cropMouseInicial;
	private int _cropAlcaAtiva = -1; // -1=nenhuma, 0..7=alças, 9=mover interior, 10=nova seleção livre
	private bool _atualizando;
	private readonly ToolTip _toolTip = new ToolTip();

	public Image ImagemBoletimFinal { get; private set; }
	public Image ImagemFotoFinal { get; private set; }
	public string SlotDestino { get; }

	public FormImportarBoletimEstudio()
		: this(null, null, false, "FormMz")
	{
	}

	public FormImportarBoletimEstudio(Image boletimInicial, Image fotoInicial,
		bool iniciarDiretoNoEditor, string slotDestino)
	{
		InitializeComponent();

		_iniciarDiretoNoEditor = iniciarDiretoNoEditor;
		_origBoletim = boletimInicial != null ? (Image)boletimInicial.Clone() : null;
		_origFoto = fotoInicial != null ? (Image)fotoInicial.Clone() : null;
		_backupBoletim = _origBoletim != null ? (Image)_origBoletim.Clone() : null;
		_backupFoto = _origFoto != null ? (Image)_origFoto.Clone() : null;
		SlotDestino = string.IsNullOrWhiteSpace(slotDestino) ? "FormMz" : slotDestino;

		AplicarEstilosInstitucionais();
		AplicarModoEdicao();
		_cmbColorizacao.SelectedIndex = 0;
		_cropAtivo = false;
		btnCancelarCrop.Visible = false;
		_picPreviewAtivo.Cursor = Cursors.Default;
		AtualizarPrevisualizacao();
	}

	private void AplicarModoEdicao()
	{
		if (!_iniciarDiretoNoEditor) return;

		btnAdd1.Enabled = false;
		btnDel1.Enabled = false;
		btnAdd2.Enabled = false;
		btnDel2.Enabled = false;

		EstilizarBotaoDesativado(btnAdd1);
		EstilizarBotaoDesativado(btnDel1);
		EstilizarBotaoDesativado(btnAdd2);
		EstilizarBotaoDesativado(btnDel2);

		const string msg = "Modo de edição: adição e remoção desativadas para preservar a imagem atual.";
		_toolTip.SetToolTip(btnAdd1, msg);
		_toolTip.SetToolTip(btnDel1, msg);
		_toolTip.SetToolTip(btnAdd2, msg);
		_toolTip.SetToolTip(btnDel2, msg);

		lblTit.Text = "Estúdio de Edição e Aprimoramento Biométrico";
		lblSub.Text = "Modo de edição — ajuste, recorte ou aprimore a imagem atual (adição/remoção desativadas)";
	}

	private static void EstilizarBotaoDesativado(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 1;
		btn.FlatAppearance.BorderColor = Color.FromArgb(220, 224, 230);
		btn.BackColor = Color.FromArgb(241, 245, 249);
		btn.ForeColor = Color.FromArgb(148, 163, 184);
		btn.Cursor = Cursors.No;
	}

	private void AplicarEstilosInstitucionais()
	{
		BackColor = CorFundoBase;
		pnlHeader.BackColor = CorSernicNavy;
		pnlLinha.BackColor = CorSernicVermelho;
		pnlSlots.BackColor = CorFundoBase;
		pnlFerramentas.BackColor = CorFundoBase;
		pnlCentroPrev.BackColor = CorFundoBase;

		grpSlot1.ForeColor = CorSernicNavy;
		grpSlot2.ForeColor = CorSernicNavy;
		grpAjustes.ForeColor = CorSernicNavy;
		grpPrev.ForeColor = CorSernicNavy;

		_lblValBrilho.ForeColor = CorSernicVermelho;
		_lblValContraste.ForeColor = CorSernicVermelho;
		_lblValSaturacao.ForeColor = CorSernicVermelho;
		_lblValDehaze.ForeColor = CorSernicVermelho;
		_lblValNitidez.ForeColor = CorSernicVermelho;
		_lblValGama.ForeColor = CorSernicVermelho;

		EstilizarBotaoPrimario(btnOk, CorSernicVermelho, Color.White);
		EstilizarBotaoSecundario(btnCancel);
		EstilizarBotaoSecundario(btnReset);
		EstilizarBotaoSecundario(btnRestaurarOriginal);
		EstilizarBotaoSecundario(_btnCrop);
		EstilizarBotaoSecundario(btnCancelarCrop);

		EstilizarBotaoPrimario(btnAdd1, CorSernicNavy, Color.White);
		EstilizarBotaoSecundario(btnDel1);
		EstilizarBotaoSecundario(btnFlipH);
		EstilizarBotaoSecundario(btnFlipV);
		EstilizarBotaoIcone(btnRotEsq1);
		EstilizarBotaoIcone(btnRotDir1);

		EstilizarBotaoPrimario(btnAdd2, CorSernicNavy, Color.White);
		EstilizarBotaoSecundario(btnDel2);
		EstilizarBotaoIcone(btnRotEsq2);
		EstilizarBotaoIcone(btnRotDir2);

		EstilizarBotaoPrimario(btnPresetForense, CorSernicDourado, CorSernicNavy);
	}

	private static void EstilizarBotaoPrimario(Button btn, Color fundo, Color texto)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderSize = 0;
		btn.BackColor = fundo;
		btn.ForeColor = texto;
		btn.Cursor = Cursors.Hand;
	}

	private static void EstilizarBotaoSecundario(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderColor = CorBordaSuave;
		btn.FlatAppearance.BorderSize = 1;
		btn.BackColor = Color.FromArgb(241, 245, 249);
		btn.ForeColor = CorSernicNavy;
		btn.Cursor = Cursors.Hand;
	}

	private static void EstilizarBotaoIcone(Button btn)
	{
		btn.FlatStyle = FlatStyle.Flat;
		btn.FlatAppearance.BorderColor = CorBordaSuave;
		btn.BackColor = Color.FromArgb(238, 242, 247);
		btn.ForeColor = CorSernicNavy;
		btn.Cursor = Cursors.Hand;
	}

	// === Eventos ===
	private void BtnOk_Click(object sender, EventArgs e)
	{
		ImagemBoletimFinal = _procBoletim != null ? (Image)_procBoletim.Clone() : (_origBoletim != null ? (Image)_origBoletim.Clone() : null);
		ImagemFotoFinal = _procFoto != null ? (Image)_procFoto.Clone() : (_origFoto != null ? (Image)_origFoto.Clone() : null);
		DialogResult = DialogResult.OK;
		Close();
	}

	private void BtnCancel_Click(object sender, EventArgs e)
	{
		DialogResult = DialogResult.Cancel;
		Close();
	}

	private void BtnReset_Click(object sender, EventArgs e) => ResetarParametros();

	private void BtnRestaurarOriginal_Click(object sender, EventArgs e)
	{
		if (_editarFoto)
		{
			if (_backupFoto == null) return;
			_origFoto?.Dispose();
			_origFoto = (Image)_backupFoto.Clone();
			_rotFoto = 0;
		}
		else
		{
			if (_backupBoletim == null) return;
			_origBoletim?.Dispose();
			_origBoletim = (Image)_backupBoletim.Clone();
			_rotBoletim = 0;
			_flipHBoletim = false;
			_flipVBoletim = false;
		}
		DesativarModoCrop();
		ResetarParametros();
	}

	private void BtnCrop_Click(object sender, EventArgs e)
	{
		if (_picPreviewAtivo.Image == null)
		{
			MessageBox.Show(this, "Não existe nenhuma imagem carregada para recortar.", "SERNIC / SIBINAC", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}
		if (_cropAtivo)
		{
			AplicarCropSelecionado();
		}
		else
		{
			AtivarModoCrop();
		}
	}

	private void BtnCancelarCrop_Click(object sender, EventArgs e)
	{
		DesativarModoCrop();
		_picPreviewAtivo.Invalidate();
	}

	private void AtivarModoCrop()
	{
		_cropAtivo = true;
		_cropNorm = new RectangleF(0.08f, 0.08f, 0.84f, 0.84f);
		_cropAlcaAtiva = -1;
		_btnCrop.Text = "✓  Aplicar Recorte";
		EstilizarBotaoPrimario(_btnCrop, Color.FromArgb(5, 150, 105), Color.White);
		btnCancelarCrop.Visible = true;
		_picPreviewAtivo.Cursor = Cursors.Cross;
		_picPreviewAtivo.Invalidate();
	}

	private void DesativarModoCrop()
	{
		_cropAtivo = false;
		_cropAlcaAtiva = -1;
		_btnCrop.Text = "✂  Recortar";
		EstilizarBotaoSecundario(_btnCrop);
		btnCancelarCrop.Visible = false;
		_picPreviewAtivo.Cursor = Cursors.Default;
	}

	protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
	{
		if (_cropAtivo)
		{
			if (keyData == Keys.Escape)
			{
				DesativarModoCrop();
				_picPreviewAtivo.Invalidate();
				return true;
			}
			if (keyData == Keys.Enter)
			{
				AplicarCropSelecionado();
				return true;
			}
		}
		return base.ProcessCmdKey(ref msg, keyData);
	}

	private void FormImportarBoletimEstudio_KeyDown(object sender, KeyEventArgs e)
	{
		if (!_cropAtivo) return;
		if (e.KeyCode == Keys.Escape)
		{
			DesativarModoCrop();
			_picPreviewAtivo.Invalidate();
			e.Handled = true;
		}
		else if (e.KeyCode == Keys.Enter)
		{
			AplicarCropSelecionado();
			e.Handled = true;
		}
	}

	private void PicBoletim_Click(object sender, EventArgs e)
	{
		if (_editarFoto) DesativarModoCrop();
		_editarFoto = false;
		AtualizarPrevisualizacao();
	}

	private void PicFoto_Click(object sender, EventArgs e)
	{
		if (_origFoto != null)
		{
			if (!_editarFoto) DesativarModoCrop();
			_editarFoto = true;
			AtualizarPrevisualizacao();
		}
	}

	private void BtnRotEsq1_Click(object sender, EventArgs e) { _rotBoletim = (_rotBoletim + 270) % 360; AtualizarPrevisualizacao(); }
	private void BtnRotDir1_Click(object sender, EventArgs e) { _rotBoletim = (_rotBoletim + 90) % 360; AtualizarPrevisualizacao(); }
	private void BtnAdd1_Click(object sender, EventArgs e) => CarregarImagemSlot(isFoto: false);
	private void BtnDel1_Click(object sender, EventArgs e) { DesativarModoCrop(); _origBoletim?.Dispose(); _origBoletim = null; _procBoletim?.Dispose(); _procBoletim = null; AtualizarPrevisualizacao(); }
	private void BtnFlipH_Click(object sender, EventArgs e) { _flipHBoletim = !_flipHBoletim; AtualizarPrevisualizacao(); }
	private void BtnFlipV_Click(object sender, EventArgs e) { _flipVBoletim = !_flipVBoletim; AtualizarPrevisualizacao(); }

	private void BtnRotEsq2_Click(object sender, EventArgs e) { _rotFoto = (_rotFoto + 270) % 360; AtualizarPrevisualizacao(); }
	private void BtnRotDir2_Click(object sender, EventArgs e) { _rotFoto = (_rotFoto + 90) % 360; AtualizarPrevisualizacao(); }
	private void BtnAdd2_Click(object sender, EventArgs e) => CarregarImagemSlot(isFoto: true);
	private void BtnDel2_Click(object sender, EventArgs e) { DesativarModoCrop(); _origFoto?.Dispose(); _origFoto = null; _procFoto?.Dispose(); _procFoto = null; _editarFoto = false; AtualizarPrevisualizacao(); }

	private void Slider_Scroll(object sender, EventArgs e) => AtualizarPrevisualizacao();
	private void Filtro_Changed(object sender, EventArgs e) => AtualizarPrevisualizacao();

	private void BtnPresetForense_Click(object sender, EventArgs e)
	{
		_atualizando = true;
		_trkBrilho.Value = 8;
		_trkContraste.Value = 32;
		_trkSaturacao.Value = -100;
		_trkDehaze.Value = 35;
		_trkNitidez.Value = 45;
		_trkGama.Value = 105;
		_cmbColorizacao.SelectedIndex = 1;
		_chkEqualizarHist.Checked = true;
		_chkBinarizar.Checked = false;
		_chkInverter.Checked = false;
		_atualizando = false;
		AtualizarPrevisualizacao();
	}

	// === Operações de imagem ===
	private void CarregarImagemSlot(bool isFoto)
	{
		using OpenFileDialog ofd = new OpenFileDialog();
		ofd.Title = isFoto ? "Selecionar Cartão de Foto" : "Selecionar Imagem do Boletim";
		ofd.Filter = "Imagens|*.png;*.jpg;*.jpeg;*.tif;*.tiff;*.bmp|Todos os ficheiros|*.*";
		if (ofd.ShowDialog(this) == DialogResult.OK)
		{
			Image img = Image.FromFile(ofd.FileName);
			DesativarModoCrop();
			if (isFoto)
			{
				_origFoto?.Dispose();
				_origFoto = img;
				_rotFoto = 0;
				_editarFoto = true;
			}
			else
			{
				_origBoletim?.Dispose();
				_origBoletim = img;
				_rotBoletim = 0;
				_flipHBoletim = false;
				_flipVBoletim = false;
				_editarFoto = false;
			}
			AtualizarPrevisualizacao();
		}
	}

	private void ResetarParametros()
	{
		_atualizando = true;
		_rotBoletim = 0;
		_rotFoto = 0;
		_flipHBoletim = false;
		_flipVBoletim = false;
		_trkBrilho.Value = 0;
		_trkContraste.Value = 0;
		_trkSaturacao.Value = 0;
		_trkDehaze.Value = 0;
		_trkNitidez.Value = 0;
		_trkGama.Value = 100;
		_cmbColorizacao.SelectedIndex = 0;
		_chkEqualizarHist.Checked = false;
		_chkBinarizar.Checked = false;
		_chkInverter.Checked = false;
		_atualizando = false;
		AtualizarPrevisualizacao();
	}

	private void AtualizarPrevisualizacao()
	{
		if (_atualizando) return;

		_lblValBrilho.Text = _trkBrilho.Value.ToString();
		_lblValContraste.Text = _trkContraste.Value.ToString();
		_lblValSaturacao.Text = _trkSaturacao.Value.ToString();
		_lblValDehaze.Text = _trkDehaze.Value + "%";
		_lblValNitidez.Text = _trkNitidez.Value + "%";
		_lblValGama.Text = (_trkGama.Value / 100f).ToString("0.00");

		if (_origBoletim != null)
		{
			_procBoletim?.Dispose();
			_procBoletim = ProcessarImagem(_origBoletim, _rotBoletim, _flipHBoletim, _flipVBoletim);
			_picBoletim.Image = _procBoletim;
		}
		else
		{
			_picBoletim.Image = null;
		}

		if (_origFoto != null)
		{
			_procFoto?.Dispose();
			_procFoto = ProcessarImagem(_origFoto, _rotFoto, false, false);
			_picFoto.Image = _procFoto;
		}
		else
		{
			_picFoto.Image = null;
		}

		_picPreviewAtivo.Image = (_editarFoto && _procFoto != null) ? _procFoto : _procBoletim;
		_picPreviewAtivo.Invalidate();
	}

	private RectangleF RectImagemPreview()
	{
		Image imagem = _picPreviewAtivo.Image;
		if (imagem == null || imagem.Width <= 0 || imagem.Height <= 0)
			return RectangleF.Empty;
		float escala = Math.Min(
			_picPreviewAtivo.ClientSize.Width / (float)imagem.Width,
			_picPreviewAtivo.ClientSize.Height / (float)imagem.Height);
		float largura = imagem.Width * escala;
		float altura = imagem.Height * escala;
		return new RectangleF(
			(_picPreviewAtivo.ClientSize.Width - largura) / 2f,
			(_picPreviewAtivo.ClientSize.Height - altura) / 2f,
			largura, altura);
	}

	private RectangleF CropParaCliente(RectangleF rectImg)
	{
		return new RectangleF(
			rectImg.X + _cropNorm.X * rectImg.Width,
			rectImg.Y + _cropNorm.Y * rectImg.Height,
			_cropNorm.Width * rectImg.Width,
			_cropNorm.Height * rectImg.Height);
	}

	private static PointF[] AlcasCrop(RectangleF r)
	{
		float mx = r.X + r.Width / 2f;
		float my = r.Y + r.Height / 2f;
		return new PointF[8]
		{
			new PointF(r.Left, r.Top),     // 0: NW
			new PointF(mx, r.Top),         // 1: N
			new PointF(r.Right, r.Top),    // 2: NE
			new PointF(r.Right, my),       // 3: E
			new PointF(r.Right, r.Bottom), // 4: SE
			new PointF(mx, r.Bottom),      // 5: S
			new PointF(r.Left, r.Bottom),  // 6: SW
			new PointF(r.Left, my)         // 7: W
		};
	}

	private static int AlcaCropNaPosicao(RectangleF r, Point p)
	{
		PointF[] alcas = AlcasCrop(r);
		const float raio = 12f;
		// Prioriza cantos (0, 2, 4, 6) antes das arestas (1, 3, 5, 7)
		int[] ordem = { 0, 2, 4, 6, 1, 3, 5, 7 };
		foreach (int i in ordem)
		{
			float dx = p.X - alcas[i].X;
			float dy = p.Y - alcas[i].Y;
			if (dx * dx + dy * dy <= raio * raio) return i;
		}
		if (r.Contains(p)) return 9; // mover interior
		return -1;
	}

	private static Cursor CursorAlcaCrop(int alca) => alca switch
	{
		0 or 4 => Cursors.SizeNWSE,
		2 or 6 => Cursors.SizeNESW,
		1 or 5 => Cursors.SizeNS,
		3 or 7 => Cursors.SizeWE,
		9 => Cursors.SizeAll,
		_ => Cursors.Cross
	};

	private void PicPreviewAtivo_MouseDown(object sender, MouseEventArgs e)
	{
		if (!_cropAtivo || e.Button != MouseButtons.Left || _picPreviewAtivo.Image == null) return;
		RectangleF rectImg = RectImagemPreview();
		if (rectImg.IsEmpty || rectImg.Width <= 0 || rectImg.Height <= 0) return;

		RectangleF rectCrop = CropParaCliente(rectImg);
		int alca = AlcaCropNaPosicao(rectCrop, e.Location);
		_cropMouseInicial = e.Location;
		_cropNormInicial = _cropNorm;

		if (alca >= 0)
		{
			// Duplo clique dentro da seleção aplica o recorte imediatamente
			if (alca == 9 && e.Clicks == 2)
			{
				AplicarCropSelecionado();
				return;
			}
			_cropAlcaAtiva = alca;
			_picPreviewAtivo.Cursor = CursorAlcaCrop(alca);
		}
		else
		{
			// Clique fora: iniciar nova seleção livre em qualquer direção
			float nx = Math.Max(0f, Math.Min(1f, (e.X - rectImg.X) / rectImg.Width));
			float ny = Math.Max(0f, Math.Min(1f, (e.Y - rectImg.Y) / rectImg.Height));
			_cropAnteriorAntesDesenho = _cropNorm;
			_cropAnchorNorm = new PointF(nx, ny);
			_cropNorm = new RectangleF(nx, ny, 0f, 0f);
			_cropAlcaAtiva = 10;
			_picPreviewAtivo.Cursor = Cursors.Cross;
		}
		_picPreviewAtivo.Capture = true;
		_picPreviewAtivo.Invalidate();
	}

	private void PicPreviewAtivo_MouseMove(object sender, MouseEventArgs e)
	{
		if (!_cropAtivo || _picPreviewAtivo.Image == null) return;
		RectangleF rectImg = RectImagemPreview();
		if (rectImg.IsEmpty || rectImg.Width <= 0 || rectImg.Height <= 0) return;

		if (!_picPreviewAtivo.Capture || _cropAlcaAtiva < 0)
		{
			int hover = AlcaCropNaPosicao(CropParaCliente(rectImg), e.Location);
			_picPreviewAtivo.Cursor = CursorAlcaCrop(hover);
			return;
		}

		if (_cropAlcaAtiva == 10)
		{
			float curX = Math.Max(0f, Math.Min(1f, (e.X - rectImg.X) / rectImg.Width));
			float curY = Math.Max(0f, Math.Min(1f, (e.Y - rectImg.Y) / rectImg.Height));
			float left = Math.Min(_cropAnchorNorm.X, curX);
			float top = Math.Min(_cropAnchorNorm.Y, curY);
			float right = Math.Max(_cropAnchorNorm.X, curX);
			float bottom = Math.Max(_cropAnchorNorm.Y, curY);
			_cropNorm = RectangleF.FromLTRB(left, top, right, bottom);
			_picPreviewAtivo.Invalidate();
			return;
		}

		float dx = (e.X - _cropMouseInicial.X) / rectImg.Width;
		float dy = (e.Y - _cropMouseInicial.Y) / rectImg.Height;
		const float minTam = 0.03f;

		if (_cropAlcaAtiva == 9)
		{
			float nx = Math.Max(0f, Math.Min(1f - _cropNormInicial.Width, _cropNormInicial.X + dx));
			float ny = Math.Max(0f, Math.Min(1f - _cropNormInicial.Height, _cropNormInicial.Y + dy));
			_cropNorm = new RectangleF(nx, ny, _cropNormInicial.Width, _cropNormInicial.Height);
		}
		else
		{
			float left = _cropNormInicial.Left;
			float top = _cropNormInicial.Top;
			float right = _cropNormInicial.Right;
			float bottom = _cropNormInicial.Bottom;

			switch (_cropAlcaAtiva)
			{
				case 0: left = Math.Max(0f, Math.Min(right - minTam, left + dx)); top = Math.Max(0f, Math.Min(bottom - minTam, top + dy)); break;
				case 1: top = Math.Max(0f, Math.Min(bottom - minTam, top + dy)); break;
				case 2: right = Math.Min(1f, Math.Max(left + minTam, right + dx)); top = Math.Max(0f, Math.Min(bottom - minTam, top + dy)); break;
				case 3: right = Math.Min(1f, Math.Max(left + minTam, right + dx)); break;
				case 4: right = Math.Min(1f, Math.Max(left + minTam, right + dx)); bottom = Math.Min(1f, Math.Max(top + minTam, bottom + dy)); break;
				case 5: bottom = Math.Min(1f, Math.Max(top + minTam, bottom + dy)); break;
				case 6: left = Math.Max(0f, Math.Min(right - minTam, left + dx)); bottom = Math.Min(1f, Math.Max(top + minTam, bottom + dy)); break;
				case 7: left = Math.Max(0f, Math.Min(right - minTam, left + dx)); break;
			}
			_cropNorm = RectangleF.FromLTRB(left, top, right, bottom);
		}
		_picPreviewAtivo.Invalidate();
	}

	private void PicPreviewAtivo_MouseUp(object sender, MouseEventArgs e)
	{
		if (!_cropAtivo || !_picPreviewAtivo.Capture) return;
		_picPreviewAtivo.Capture = false;
		if (_cropAlcaAtiva == 10 && (_cropNorm.Width < 0.02f || _cropNorm.Height < 0.02f))
		{
			_cropNorm = _cropAnteriorAntesDesenho;
		}
		_cropAlcaAtiva = -1;
		_picPreviewAtivo.Invalidate();
	}

	private void PicPreviewAtivo_Paint(object sender, PaintEventArgs e)
	{
		if (!_cropAtivo || _picPreviewAtivo.Image == null) return;
		RectangleF rectImg = RectImagemPreview();
		if (rectImg.IsEmpty) return;

		RectangleF rect = CropParaCliente(rectImg);
		Graphics g = e.Graphics;
		g.SmoothingMode = SmoothingMode.AntiAlias;

		// 1. Escurecer a área exterior que será cortada
		using (var mascara = new SolidBrush(Color.FromArgb(145, 15, 23, 42)))
		{
			g.FillRectangle(mascara, rectImg.X, rectImg.Y, rectImg.Width, Math.Max(0f, rect.Top - rectImg.Y));
			g.FillRectangle(mascara, rectImg.X, rect.Bottom, rectImg.Width, Math.Max(0f, rectImg.Bottom - rect.Bottom));
			g.FillRectangle(mascara, rectImg.X, rect.Top, Math.Max(0f, rect.Left - rectImg.X), rect.Height);
			g.FillRectangle(mascara, rect.Right, rect.Top, Math.Max(0f, rectImg.Right - rect.Right), rect.Height);
		}

		// 2. Grelha regra dos terços
		using (var penGrid = new Pen(Color.FromArgb(135, 255, 255, 255), 1f) { DashStyle = DashStyle.Dash })
		{
			float tx = rect.Width / 3f;
			float ty = rect.Height / 3f;
			g.DrawLine(penGrid, rect.X + tx, rect.Top, rect.X + tx, rect.Bottom);
			g.DrawLine(penGrid, rect.X + tx * 2f, rect.Top, rect.X + tx * 2f, rect.Bottom);
			g.DrawLine(penGrid, rect.Left, rect.Y + ty, rect.Right, rect.Y + ty);
			g.DrawLine(penGrid, rect.Left, rect.Y + ty * 2f, rect.Right, rect.Y + ty * 2f);
		}

		// 3. Borda nítida (dourada com contorno branco)
		using (var penExt = new Pen(Color.White, 2f))
		using (var penInt = new Pen(CorSernicDourado, 1.5f))
		{
			g.DrawRectangle(penExt, rect.X, rect.Y, rect.Width, rect.Height);
			g.DrawRectangle(penInt, rect.X, rect.Y, rect.Width, rect.Height);
		}

		// 4. 8 alças de redimensionamento
		PointF[] alcas = AlcasCrop(rect);
		using (var fundoAlca = new SolidBrush(Color.White))
		using (var bordaAlca = new Pen(CorSernicNavy, 1.5f))
		{
			foreach (PointF a in alcas)
			{
				RectangleF hr = new RectangleF(a.X - 5f, a.Y - 5f, 10f, 10f);
				g.FillRectangle(fundoAlca, hr);
				g.DrawRectangle(bordaAlca, hr.X, hr.Y, hr.Width, hr.Height);
			}
		}

		// 5. Etiqueta com dimensões reais em pixels da área selecionada
		Image img = _picPreviewAtivo.Image;
		int pxW = Math.Max(1, (int)Math.Round(_cropNorm.Width * img.Width));
		int pxH = Math.Max(1, (int)Math.Round(_cropNorm.Height * img.Height));
		string badge = $"{pxW} × {pxH} px  (Enter aplicar • Esc cancelar)";
		using var fontBadge = new Font("Segoe UI", 7.5f, FontStyle.Bold);
		SizeF sz = g.MeasureString(badge, fontBadge);
		float bx = Math.Max(rectImg.X + 2f, rect.X);
		float by = (rect.Y - sz.Height - 6f >= rectImg.Y) ? (rect.Y - sz.Height - 6f) : (rect.Y + 6f);
		using var fundoBadge = new SolidBrush(Color.FromArgb(215, 15, 23, 42));
		g.FillRectangle(fundoBadge, bx, by, sz.Width + 8f, sz.Height + 2f);
		g.DrawString(badge, fontBadge, Brushes.White, bx + 4f, by + 1f);
	}

	private void AplicarCropSelecionado()
	{
		Image origemBase = _editarFoto ? _origFoto : _origBoletim;
		if (origemBase == null) return;

		if (_cropNorm.Width < 0.01f || _cropNorm.Height < 0.01f)
		{
			MessageBox.Show(this, "Selecione uma área válida para recortar antes de aplicar.", "SERNIC / SIBINAC", MessageBoxButtons.OK, MessageBoxIcon.Information);
			return;
		}

		// Aplicar rotação e espelhamento ANTES do recorte preservando pixels e DPI originais
		float dpiX = origemBase.HorizontalResolution > 0 ? origemBase.HorizontalResolution : 96f;
		float dpiY = origemBase.VerticalResolution > 0 ? origemBase.VerticalResolution : 96f;
		Bitmap baseOrientada = new Bitmap(origemBase.Width, origemBase.Height, PixelFormat.Format24bppRgb);
		baseOrientada.SetResolution(dpiX, dpiY);
		using (Graphics g = Graphics.FromImage(baseOrientada))
		{
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.DrawImage(origemBase,
				new Rectangle(0, 0, origemBase.Width, origemBase.Height),
				new Rectangle(0, 0, origemBase.Width, origemBase.Height),
				GraphicsUnit.Pixel);
		}
		int rot = _editarFoto ? _rotFoto : _rotBoletim;
		RotateFlipType rf = RotateFlipType.RotateNoneFlipNone;
		if (rot == 90) rf = RotateFlipType.Rotate90FlipNone;
		else if (rot == 180) rf = RotateFlipType.Rotate180FlipNone;
		else if (rot == 270) rf = RotateFlipType.Rotate270FlipNone;
		if (rf != RotateFlipType.RotateNoneFlipNone) baseOrientada.RotateFlip(rf);
		if (!_editarFoto && _flipHBoletim) baseOrientada.RotateFlip(RotateFlipType.RotateNoneFlipX);
		if (!_editarFoto && _flipVBoletim) baseOrientada.RotateFlip(RotateFlipType.RotateNoneFlipY);

		int xOrigem = Math.Max(0, Math.Min(baseOrientada.Width - 1, (int)Math.Round(_cropNorm.X * baseOrientada.Width)));
		int yOrigem = Math.Max(0, Math.Min(baseOrientada.Height - 1, (int)Math.Round(_cropNorm.Y * baseOrientada.Height)));
		int largura = Math.Max(1, Math.Min(baseOrientada.Width - xOrigem, (int)Math.Round(_cropNorm.Width * baseOrientada.Width)));
		int altura = Math.Max(1, Math.Min(baseOrientada.Height - yOrigem, (int)Math.Round(_cropNorm.Height * baseOrientada.Height)));

		var recorte = new Bitmap(largura, altura, PixelFormat.Format24bppRgb);
		recorte.SetResolution(baseOrientada.HorizontalResolution, baseOrientada.VerticalResolution);
		using (Graphics gRec = Graphics.FromImage(recorte))
		{
			gRec.InterpolationMode = InterpolationMode.HighQualityBicubic;
			gRec.DrawImage(baseOrientada,
				new Rectangle(0, 0, largura, altura),
				new Rectangle(xOrigem, yOrigem, largura, altura),
				GraphicsUnit.Pixel);
		}
		baseOrientada.Dispose();

		if (_editarFoto)
		{
			_origFoto?.Dispose();
			_origFoto = recorte;
			_rotFoto = 0;
		}
		else
		{
			_origBoletim?.Dispose();
			_origBoletim = recorte;
			_rotBoletim = 0;
			_flipHBoletim = false;
			_flipVBoletim = false;
		}

		DesativarModoCrop();
		AtualizarPrevisualizacao();
	}

	private Bitmap ProcessarImagem(Image origem, int rotacao, bool flipH, bool flipV)
	{
		Bitmap bmp = new Bitmap(origem.Width, origem.Height, PixelFormat.Format24bppRgb);
		using (Graphics g = Graphics.FromImage(bmp))
		{
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.DrawImage(origem, 0, 0, origem.Width, origem.Height);
		}

		RotateFlipType rf = RotateFlipType.RotateNoneFlipNone;
		if (rotacao == 90) rf = RotateFlipType.Rotate90FlipNone;
		else if (rotacao == 180) rf = RotateFlipType.Rotate180FlipNone;
		else if (rotacao == 270) rf = RotateFlipType.Rotate270FlipNone;
		if (rf != RotateFlipType.RotateNoneFlipNone) bmp.RotateFlip(rf);
		if (flipH) bmp.RotateFlip(RotateFlipType.RotateNoneFlipX);
		if (flipV) bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);

		int w = bmp.Width;
		int h = bmp.Height;
		BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
		int stride = Math.Abs(data.Stride);
		byte[] buf = new byte[stride * h];
		Marshal.Copy(data.Scan0, buf, 0, buf.Length);

		float brilho = _trkBrilho.Value * 1.25f;
		float contrasteFator = (259f * (_trkContraste.Value + 255f)) / (255f * (259f - _trkContraste.Value));
		float satFator = 1f + (_trkSaturacao.Value / 100f);
		float dehaze = _trkDehaze.Value / 100f;
		float gama = Math.Max(0.2f, _trkGama.Value / 100f);
		int modoCor = _cmbColorizacao.SelectedIndex;
		bool equalizar = _chkEqualizarHist.Checked;
		bool binarizar = _chkBinarizar.Checked;
		bool inverter = _chkInverter.Checked;

		byte minLum = 255, maxLum = 0;
		if (equalizar || binarizar)
		{
			for (int y = 0; y < h; y++)
			{
				int row = y * stride;
				for (int x = 0; x < w; x++)
				{
					int idx = row + x * 3;
					byte lum = (byte)((buf[idx + 2] * 299 + buf[idx + 1] * 587 + buf[idx] * 114) / 1000);
					if (lum < minLum) minLum = lum;
					if (lum > maxLum) maxLum = lum;
				}
			}
		}
		float spanLum = Math.Max(1f, maxLum - minLum);
		byte limiarBin = (byte)((minLum + maxLum) / 2);

		byte[] lutGama = new byte[256];
		for (int i = 0; i < 256; i++)
		{
			double norm = i / 255.0;
			lutGama[i] = (byte)Math.Max(0, Math.Min(255, Math.Round(Math.Pow(norm, 1.0 / gama) * 255.0)));
		}

		for (int y = 0; y < h; y++)
		{
			int row = y * stride;
			for (int x = 0; x < w; x++)
			{
				int idx = row + x * 3;
				float b = buf[idx];
				float g = buf[idx + 1];
				float r = buf[idx + 2];

				if (dehaze > 0.01f)
				{
					float minC = Math.Min(r, Math.Min(g, b));
					float airlight = 235f;
					float t = Math.Max(0.25f, 1f - dehaze * 0.75f * (minC / airlight));
					r = (r - airlight * (1f - t)) / t;
					g = (g - airlight * (1f - t)) / t;
					b = (b - airlight * (1f - t)) / t;
				}

				r = contrasteFator * (r + brilho - 128f) + 128f;
				g = contrasteFator * (g + brilho - 128f) + 128f;
				b = contrasteFator * (b + brilho - 128f) + 128f;

				float lum = 0.299f * r + 0.587f * g + 0.114f * b;
				r = lum + satFator * (r - lum);
				g = lum + satFator * (g - lum);
				b = lum + satFator * (b - lum);

				if (equalizar)
				{
					r = (r - minLum) * (255f / spanLum);
					g = (g - minLum) * (255f / spanLum);
					b = (b - minLum) * (255f / spanLum);
				}

				if (modoCor == 1)
				{
					float gray = 0.299f * r + 0.587f * g + 0.114f * b;
					r = g = b = gray;
				}
				else if (modoCor == 2)
				{
					float gray = 0.299f * r + 0.587f * g + 0.114f * b;
					r = gray * 0.78f;
					g = gray * 0.92f;
					b = Math.Min(255f, gray * 1.15f + 18f);
				}
				else if (modoCor == 3)
				{
					float sr = r * 0.393f + g * 0.769f + b * 0.189f;
					float sg = r * 0.349f + g * 0.686f + b * 0.168f;
					float sb = r * 0.272f + g * 0.534f + b * 0.131f;
					r = sr; g = sg; b = sb;
				}
				else if (modoCor == 4)
				{
					r = b = g;
				}
				else if (modoCor == 5)
				{
					g = b = r;
				}

				byte rb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)r))];
				byte gb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)g))];
				byte bb = lutGama[(byte)Math.Max(0, Math.Min(255, (int)b))];

				if (binarizar)
				{
					byte lFinal = (byte)((rb * 299 + gb * 587 + bb * 114) / 1000);
					byte vBin = (lFinal < limiarBin) ? (byte)0 : (byte)255;
					rb = gb = bb = vBin;
				}

				if (inverter)
				{
					rb = (byte)(255 - rb);
					gb = (byte)(255 - gb);
					bb = (byte)(255 - bb);
				}

				buf[idx] = bb;
				buf[idx + 1] = gb;
				buf[idx + 2] = rb;
			}
		}

		float sharp = _trkNitidez.Value / 100f;
		if (sharp > 0.02f && w > 3 && h > 3)
		{
			byte[] copia = (byte[])buf.Clone();
			float amount = sharp * 1.6f;
			for (int y = 1; y < h - 1; y++)
			{
				int row = y * stride;
				int rowUp = (y - 1) * stride;
				int rowDn = (y + 1) * stride;
				for (int x = 1; x < w - 1; x++)
				{
					int c = row + x * 3;
					for (int ch = 0; ch < 3; ch++)
					{
						int center = copia[c + ch];
						int blur = (copia[rowUp + x * 3 + ch] + copia[rowDn + x * 3 + ch] + copia[c - 3 + ch] + copia[c + 3 + ch]) >> 2;
						int val = (int)(center + amount * (center - blur));
						buf[c + ch] = (byte)Math.Max(0, Math.Min(255, val));
					}
				}
			}
		}

		Marshal.Copy(buf, 0, data.Scan0, buf.Length);
		bmp.UnlockBits(data);
		return bmp;
	}
}
