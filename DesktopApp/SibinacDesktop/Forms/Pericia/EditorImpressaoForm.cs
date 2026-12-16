using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SIBINAC.Pericia
{
    public partial class EditorImpressaoForm : Form
    {
        private readonly ImpressaoDedo _original;
        private readonly ImpressaoDedo _trabalho;
        private readonly string _idCaso;
        private readonly List<string> _historico = new List<string>();
        private Bitmap _imagemBase;
        private Panel _pnlAcoesRapidas;
        private Button _btnMelhorar;
        private Button _btnAumentar;
        private Button _btnDiminuir;
        private Label _lblZoom;
        private float _zoom = 1f;
        private bool _aSelecionarRegiao;
        private PointF _inicioRegiao;
        private PointF _fimRegiao;

        public EditorImpressaoForm(ImpressaoDedo impressao, string idCaso)
        {
            _original = impressao ?? throw new ArgumentNullException(nameof(impressao));
            _idCaso = idCaso ?? string.Empty;
            _trabalho = Clonar(impressao);
            InitializeComponent();
            AplicarTema();
            EstiloSibinac.AplicarBase(this);
            CriarAcoesRapidas();
            PrepararImagem();
            cmbFerramenta.SelectedIndex = 0;
            cmbInversao.SelectedItem = _trabalho.ModoInversao;
            if (cmbInversao.SelectedIndex < 0) cmbInversao.SelectedIndex = 0;
            trkBrilho.Value = Math.Max(trkBrilho.Minimum, Math.Min(trkBrilho.Maximum, _trabalho.Brilho));
            trkContraste.Value = Math.Max(trkContraste.Minimum, Math.Min(trkContraste.Maximum, _trabalho.Contraste));
            ActualizarIndicadores();
            Registar("Editor aberto para " + _trabalho.NomeDedo);
        }

        private static ImpressaoDedo Clonar(ImpressaoDedo origem)
        {
            return new ImpressaoDedo
            {
                NumeroDedo = origem.NumeroDedo,
                CodigoDedo = origem.CodigoDedo,
                NomeDedo = origem.NomeDedo,
                TipoCaptura = origem.TipoCaptura,
                IsPlano = origem.IsPlano,
                Padrao = origem.Padrao,
                QualidadeNFIQ = origem.QualidadeNFIQ,
                TotalMinucias = origem.TotalMinucias,
                Status = origem.Status,
                AnguloRotacao = origem.AnguloRotacao,
                ImagemBrutaBytes = origem.ImagemBrutaBytes == null ? null : (byte[])origem.ImagemBrutaBytes.Clone(),
                Isento = origem.Isento,
                MotivoIsencao = origem.MotivoIsencao,
                PreferenciaComposta = origem.PreferenciaComposta,
                ModoInversao = origem.ModoInversao,
                LimiteMinucia = origem.LimiteMinucia,
                Brilho = origem.Brilho,
                Contraste = origem.Contraste,
                BoundingBoxNormalizado = origem.BoundingBoxNormalizado,
                Minucias = new List<PointF>(origem.Minucias ?? new List<PointF>())
            };
        }

        private void AplicarTema()
        {
            BackColor = Paleta.FundoAvinado;
            pnlCabecalho.BackColor = Paleta.CastanhoPetroleo;
            lblTitulo.ForeColor = Paleta.Dourado;
            lblSubtitulo.ForeColor = Paleta.CianoLogo;
            pnlFerramentas.BackColor = Paleta.Cartao;
            pnlRodape.BackColor = Paleta.FundoSuave;
            btnGuardar.BackColor = Paleta.Vermelho;
            btnExportar.BackColor = Paleta.CastanhoPetroleo;
            picImagem.BackColor = Paleta.Noite;
            btnRestaurar.BackColor = Paleta.Dourado;
            btnRestaurar.ForeColor = Paleta.CastanhoPetroleo;
            btnConferir.BackColor = Paleta.Vermelho;
            btnConferir.ForeColor = Color.White;
            btnCancelar.BackColor = Paleta.Cartao;
            btnCancelar.ForeColor = Paleta.Texto;
            lblTitulo.Text = "Editor de impressão digital";
            lblSubtitulo.Text = "Melhoramento visual, região de interesse e marcação de minúcias";
            btnRodarEsquerda.Text = "↶ Rodar";
            btnRodarDireita.Text = "↷ Rodar";
            btnEspelhar.Text = "⇄ Espelhar";
            btnLimparRegiao.Text = "⌫ Limpar região";
            btnConferir.Text = "✦ Melhorar automaticamente";
            btnRestaurar.Text = "↺ Repor";
            btnExportar.Text = "⇩ Exportar";
            btnGuardar.Text = "✓ Guardar";
            btnCancelar.Text = "Cancelar";
        }

        private void CriarAcoesRapidas()
        {
            _pnlAcoesRapidas = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                BackColor = Paleta.FundoSuave,
                Padding = new Padding(12, 7, 12, 7)
            };
            _btnMelhorar = CriarBotaoRapido("✦ Melhorar", 116, btnMelhorarAutomaticamente_Click, Paleta.Vermelho, Color.White);
            _btnDiminuir = CriarBotaoRapido("−", 36, btnDiminuir_Click, Paleta.Cartao, Paleta.Texto);
            _lblZoom = new Label
            {
                Text = "100%",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Paleta.Texto,
                Location = new Point(170, 8),
                Size = new Size(58, 28)
            };
            _btnAumentar = CriarBotaoRapido("+", 36, btnAumentar_Click, Paleta.Cartao, Paleta.Texto);
            _btnAumentar.Location = new Point(232, 7);
            _btnDiminuir.Location = new Point(130, 7);
            _pnlAcoesRapidas.Controls.Add(_btnMelhorar);
            _pnlAcoesRapidas.Controls.Add(_btnDiminuir);
            _pnlAcoesRapidas.Controls.Add(_lblZoom);
            _pnlAcoesRapidas.Controls.Add(_btnAumentar);
            Controls.Add(_pnlAcoesRapidas);
            _pnlAcoesRapidas.BringToFront();
        }

        private static Button CriarBotaoRapido(string texto, int largura, EventHandler evento, Color fundo, Color frente)
        {
            var botao = new Button
            {
                Text = texto,
                Size = new Size(largura, 30),
                FlatStyle = FlatStyle.Flat,
                BackColor = fundo,
                ForeColor = frente,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            botao.FlatAppearance.BorderSize = 0;
            botao.Click += evento;
            return botao;
        }

        private void btnMelhorarAutomaticamente_Click(object sender, EventArgs e)
        {
            _trabalho.Contraste = Math.Max(_trabalho.Contraste, 24);
            _trabalho.Brilho = Math.Max(_trabalho.Brilho, 8);
            trkContraste.Value = Math.Max(trkContraste.Minimum, Math.Min(trkContraste.Maximum, _trabalho.Contraste));
            trkBrilho.Value = Math.Max(trkBrilho.Minimum, Math.Min(trkBrilho.Maximum, _trabalho.Brilho));
            ActualizarPrevisualizacao();
            ActualizarIndicadores();
            Registar("Melhoramento automático aplicado");
        }

        private void btnAumentar_Click(object sender, EventArgs e)
        {
            _zoom = Math.Min(2f, _zoom + 0.25f);
            ActualizarZoom();
        }

        private void btnDiminuir_Click(object sender, EventArgs e)
        {
            _zoom = Math.Max(0.5f, _zoom - 0.25f);
            ActualizarZoom();
        }

        private void ActualizarZoom()
        {
            _lblZoom.Text = $"{(int)(_zoom * 100)}%";
            picImagem.Invalidate();
        }

        private void PrepararImagem()
        {
            if (_trabalho.ImagemBrutaBytes == null || _trabalho.ImagemBrutaBytes.Length == 0)
            {
                lblEstadoImagem.Text = "Sem imagem biométrica associada a este dedo.";
                picImagem.Enabled = false;
                return;
            }

            using (var stream = new MemoryStream(_trabalho.ImagemBrutaBytes))
            using (var imagem = Image.FromStream(stream))
            {
                _imagemBase = new Bitmap(imagem);
            }

            lblEstadoImagem.Text = $"{_trabalho.TipoCaptura}  |  {_imagemBase.Width} × {_imagemBase.Height} px  |  {_trabalho.Padrao}";
            ActualizarPrevisualizacao();
        }

        private void ActualizarPrevisualizacao()
        {
            if (_imagemBase == null) return;

            var ajustada = new Bitmap(_imagemBase.Width, _imagemBase.Height);
            using (Graphics graphics = Graphics.FromImage(ajustada))
            using (var atributos = new ImageAttributes())
            {
                float contraste = 1f + (_trabalho.Contraste / 100f);
                float brilho = _trabalho.Brilho / 255f;
                float deslocamento = 0.5f * (1f - contraste) + brilho;
                var matriz = new ColorMatrix(new[]
                {
                    new[] { contraste, 0f, 0f, 0f, 0f },
                    new[] { 0f, contraste, 0f, 0f, 0f },
                    new[] { 0f, 0f, contraste, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { deslocamento, deslocamento, deslocamento, 0f, 1f }
                });

                if (string.Equals(cmbInversao.SelectedItem?.ToString(), "Tons de cinzento", StringComparison.Ordinal))
                {
                    matriz = new ColorMatrix(new[]
                    {
                        new[] { 0.299f, 0.299f, 0.299f, 0f, 0f },
                        new[] { 0.587f, 0.587f, 0.587f, 0f, 0f },
                        new[] { 0.114f, 0.114f, 0.114f, 0f, 0f },
                        new[] { 0f, 0f, 0f, 1f, 0f },
                        new[] { deslocamento, deslocamento, deslocamento, 0f, 1f }
                    });
                }

                atributos.SetColorMatrix(matriz);
                graphics.DrawImage(_imagemBase, new Rectangle(0, 0, ajustada.Width, ajustada.Height),
                    0, 0, _imagemBase.Width, _imagemBase.Height, GraphicsUnit.Pixel, atributos);
            }

            ajustada.RotateFlip(RotateFlipType.RotateNoneFlipNone);
            string modo = cmbInversao.SelectedItem?.ToString() ?? "Nenhum";
            if (modo == "Horizontal") ajustada.RotateFlip(RotateFlipType.RotateNoneFlipX);
            if (modo == "Vertical") ajustada.RotateFlip(RotateFlipType.RotateNoneFlipY);
            if (Math.Abs(_trabalho.AnguloRotacao % 360f) > 0.1f)
            {
                var rodada = new Bitmap(ajustada.Width, ajustada.Height);
                using (Graphics graphics = Graphics.FromImage(rodada))
                {
                    graphics.Clear(Color.White);
                    graphics.TranslateTransform(rodada.Width / 2f, rodada.Height / 2f);
                    graphics.RotateTransform(_trabalho.AnguloRotacao);
                    graphics.DrawImage(ajustada, -ajustada.Width / 2f, -ajustada.Height / 2f, ajustada.Width, ajustada.Height);
                }
                ajustada.Dispose();
                ajustada = rodada;
            }

            Image anterior = picImagem.Image;
            picImagem.Image = ajustada;
            if (anterior != null) anterior.Dispose();
            picImagem.Invalidate();
        }

        private RectangleF RectanguloImagemApresentada()
        {
            if (picImagem.Image == null || picImagem.ClientSize.Width <= 0 || picImagem.ClientSize.Height <= 0)
                return RectangleF.Empty;

            float escala = Math.Min(picImagem.ClientSize.Width / (float)picImagem.Image.Width,
                picImagem.ClientSize.Height / (float)picImagem.Image.Height) * _zoom;
            float largura = picImagem.Image.Width * escala;
            float altura = picImagem.Image.Height * escala;
            return new RectangleF((picImagem.ClientSize.Width - largura) / 2f,
                (picImagem.ClientSize.Height - altura) / 2f, largura, altura);
        }

        private PointF PontoNormalizado(Point ponto)
        {
            RectangleF rect = RectanguloImagemApresentada();
            if (rect.Width <= 0 || rect.Height <= 0) return PointF.Empty;
            return new PointF(Math.Max(0f, Math.Min(1f, (ponto.X - rect.X) / rect.Width)),
                Math.Max(0f, Math.Min(1f, (ponto.Y - rect.Y) / rect.Height)));
        }

        private void picImagem_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || picImagem.Image == null) return;
            string ferramenta = cmbFerramenta.SelectedItem?.ToString();
            if (ferramenta == "Marcar minúcia")
            {
                PointF ponto = PontoNormalizado(e.Location);
                _trabalho.Minucias.Add(ponto);
                _trabalho.TotalMinucias++;
                Registar("Minúcia marcada manualmente");
                ActualizarIndicadores();
                picImagem.Invalidate();
            }
            else if (ferramenta == "Delimitar região")
            {
                _inicioRegiao = PontoNormalizado(e.Location);
                _fimRegiao = _inicioRegiao;
                _aSelecionarRegiao = true;
                picImagem.Capture = true;
            }
        }

        private void picImagem_MouseMove(object sender, MouseEventArgs e)
        {
            if (_aSelecionarRegiao)
            {
                _fimRegiao = PontoNormalizado(e.Location);
                picImagem.Invalidate();
            }
        }

        private void picImagem_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_aSelecionarRegiao) return;
            _aSelecionarRegiao = false;
            picImagem.Capture = false;
            _fimRegiao = PontoNormalizado(e.Location);
            RectangleF regiao = RectangleF.FromLTRB(Math.Min(_inicioRegiao.X, _fimRegiao.X),
                Math.Min(_inicioRegiao.Y, _fimRegiao.Y), Math.Max(_inicioRegiao.X, _fimRegiao.X),
                Math.Max(_inicioRegiao.Y, _fimRegiao.Y));
            if (regiao.Width > 0.01f && regiao.Height > 0.01f)
            {
                _trabalho.BoundingBoxNormalizado = regiao;
                Registar("Região de interesse actualizada");
                ActualizarIndicadores();
            }
            picImagem.Invalidate();
        }

        private void picImagem_Paint(object sender, PaintEventArgs e)
        {
            RectangleF rect = RectanguloImagemApresentada();
            RectangleF regiao = _aSelecionarRegiao
                ? RectangleF.FromLTRB(Math.Min(_inicioRegiao.X, _fimRegiao.X), Math.Min(_inicioRegiao.Y, _fimRegiao.Y),
                    Math.Max(_inicioRegiao.X, _fimRegiao.X), Math.Max(_inicioRegiao.Y, _fimRegiao.Y))
                : _trabalho.BoundingBoxNormalizado;

            if (rect.Width > 0 && !regiao.IsEmpty)
            {
                var rectRegiao = new RectangleF(rect.X + regiao.X * rect.Width, rect.Y + regiao.Y * rect.Height,
                    regiao.Width * rect.Width, regiao.Height * rect.Height);
                using (var caneta = new Pen(Paleta.CianoLogo, 2f))
                {
                    e.Graphics.DrawRectangle(caneta, rectRegiao.X, rectRegiao.Y, rectRegiao.Width, rectRegiao.Height);
                }
            }

            if (rect.Width > 0)
            {
                using (var caneta = new Pen(Paleta.Dourado, 2f))
                using (var pincel = new SolidBrush(Paleta.Vermelho))
                {
                    foreach (PointF ponto in _trabalho.Minucias)
                    {
                        float x = rect.X + ponto.X * rect.Width;
                        float y = rect.Y + ponto.Y * rect.Height;
                        e.Graphics.DrawEllipse(caneta, x - 5, y - 5, 10, 10);
                        e.Graphics.FillEllipse(pincel, x - 2, y - 2, 4, 4);
                    }
                }
            }
        }

        private void cmbInversao_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarPrevisualizacao();
            Registar("Modo de visualização: " + (cmbInversao.SelectedItem?.ToString() ?? "Nenhum"));
        }

        private void trkImagem_ValueChanged(object sender, EventArgs e)
        {
            _trabalho.Brilho = trkBrilho.Value;
            _trabalho.Contraste = trkContraste.Value;
            ActualizarPrevisualizacao();
            ActualizarIndicadores();
        }

        private void btnRodarEsquerda_Click(object sender, EventArgs e)
        {
            _trabalho.AnguloRotacao -= 90f;
            ActualizarPrevisualizacao();
            Registar("Imagem rodada 90° à esquerda");
        }

        private void btnRodarDireita_Click(object sender, EventArgs e)
        {
            _trabalho.AnguloRotacao += 90f;
            ActualizarPrevisualizacao();
            Registar("Imagem rodada 90° à direita");
        }

        private void btnEspelhar_Click(object sender, EventArgs e)
        {
            cmbInversao.SelectedItem = cmbInversao.SelectedItem?.ToString() == "Horizontal" ? "Nenhum" : "Horizontal";
            Registar("Orientação horizontal alterada");
        }

        private void btnLimparRegiao_Click(object sender, EventArgs e)
        {
            _trabalho.BoundingBoxNormalizado = RectangleF.Empty;
            picImagem.Invalidate();
            Registar("Região de interesse removida");
            ActualizarIndicadores();
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            _trabalho.AnguloRotacao = _original.AnguloRotacao;
            _trabalho.Brilho = _original.Brilho;
            _trabalho.Contraste = _original.Contraste;
            _trabalho.ModoInversao = _original.ModoInversao;
            _trabalho.BoundingBoxNormalizado = _original.BoundingBoxNormalizado;
            _trabalho.Minucias = new List<PointF>(_original.Minucias ?? new List<PointF>());
            _trabalho.TotalMinucias = _original.TotalMinucias;
            _trabalho.Status = _original.Status;
            cmbInversao.SelectedItem = _trabalho.ModoInversao;
            trkBrilho.Value = Math.Max(trkBrilho.Minimum, Math.Min(trkBrilho.Maximum, _trabalho.Brilho));
            trkContraste.Value = Math.Max(trkContraste.Minimum, Math.Min(trkContraste.Maximum, _trabalho.Contraste));
            ActualizarPrevisualizacao();
            ActualizarIndicadores();
            Registar("Alterações repostas ao estado inicial");
        }

        private void btnConferir_Click(object sender, EventArgs e)
        {
            int marcas = _trabalho.Minucias?.Count ?? 0;
            MessageBox.Show($"O registo contém {marcas} marcações manuais sobre a imagem.\r\n\r\nA extração automática e a classificação NFIQ dependem do motor biométrico integrado, não simulado pelo editor.",
                "SIBINAC — Verificação visual", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Registar("Marcações visuais conferidas");
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (picImagem.Image == null)
            {
                MessageBox.Show("Não existe imagem para exportar.", "SIBINAC — Exportação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialogo = new SaveFileDialog())
            {
                dialogo.Title = "Exportar imagem processada";
                dialogo.Filter = "Imagem PNG (*.png)|*.png|Imagem JPEG (*.jpg)|*.jpg";
                dialogo.FileName = $"impressao_{_trabalho.CodigoDedo}_{_idCaso}.png";
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;

                ImageFormat formato = string.Equals(Path.GetExtension(dialogo.FileName), ".jpg", StringComparison.OrdinalIgnoreCase)
                    ? ImageFormat.Jpeg : ImageFormat.Png;
                picImagem.Image.Save(dialogo.FileName, formato);
                Registar("Imagem exportada: " + Path.GetFileName(dialogo.FileName));
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (_imagemBase == null)
            {
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            _trabalho.ModoInversao = cmbInversao.SelectedItem?.ToString() ?? "Nenhum";
            _trabalho.LimiteMinucia = (int)numLimiteMinucias.Value;
            _original.AnguloRotacao = _trabalho.AnguloRotacao;
            _original.Brilho = _trabalho.Brilho;
            _original.Contraste = _trabalho.Contraste;
            _original.ModoInversao = _trabalho.ModoInversao;
            _original.LimiteMinucia = _trabalho.LimiteMinucia;
            _original.BoundingBoxNormalizado = _trabalho.BoundingBoxNormalizado;
            _original.Minucias = new List<PointF>(_trabalho.Minucias);
            _original.TotalMinucias = _trabalho.TotalMinucias;
            _original.Status = _trabalho.Status;
            Registar("Alterações guardadas no boletim");
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ActualizarIndicadores()
        {
            int marcas = _trabalho.Minucias?.Count ?? 0;
            lblResumo.Text = $"Qualidade registada: {_trabalho.QualidadeNFIQ}  |  Minúcias no registo: {_trabalho.TotalMinucias}  |  Marcações: {marcas}";
            lblRegiao.Text = _trabalho.BoundingBoxNormalizado.IsEmpty
                ? "Região de interesse: não definida"
                : $"Região: {_trabalho.BoundingBoxNormalizado.Width:P0} × {_trabalho.BoundingBoxNormalizado.Height:P0}";
        }

        private void Registar(string descricao)
        {
            string item = DateTime.Now.ToString("HH:mm:ss") + "  " + descricao;
            _historico.Insert(0, item);
            if (_historico.Count > 30) _historico.RemoveAt(_historico.Count - 1);
            lstHistorico.Items.Clear();
            lstHistorico.Items.AddRange(_historico.ToArray());
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Image imagem = picImagem.Image;
            picImagem.Image = null;
            if (imagem != null) imagem.Dispose();
            if (_imagemBase != null) _imagemBase.Dispose();
            base.OnFormClosed(e);
        }
    }
}
