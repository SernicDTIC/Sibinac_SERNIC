using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SibinacDesktop.Services;
using SibinacPaleta = SibinacDesktop.Controls.Paleta;

namespace SIBINAC.Pericia
{
    [System.ComponentModel.DesignerCategory("Form")]
    public partial class EditorImpressaoForm : Form
    {
        private enum FerramentaAtiva
        {
            Selecionar,
            Mover,
            AdicionarMinucia,
            RemoverMinucia,
            Delimitar
        }

        private ImpressaoDedo _original;
        private ImpressaoDedo _trabalho;
        private readonly string _idCaso;
        private readonly string _peritoAtual;
        private readonly List<ImpressaoDedo> _todasImpressoes;
        private readonly List<string> _historico = new List<string>();
        private readonly ToolTip _toolTip = new ToolTip();

        private Bitmap _imagemBase;
        private float _zoom = 1.0f;
        private PointF _pan = PointF.Empty;
        private FerramentaAtiva _ferramenta = FerramentaAtiva.Selecionar;

        // Opções visuais
        private bool _mostrarGrade;
        private bool _mostrarMinucias = true;
        private bool _mostrarDelimitador = true;
        private bool _mostrarMira;
        private bool _modoRoladas = true;
        private bool _paletaRecolhida;
        private bool _espelharHorizontal;
        private int _modoContraste; // 0 = normal, 1 = alto contraste, 2 = tons de cinzento / invertido
        private bool _cristasInvertidas;

        // Interação com o rato
        private bool _arrastandoPan;
        private bool _selecionandoRegiao;
        private Point _pontoArrasteInicial;
        private PointF _inicioRegiao;
        private PointF _fimRegiao;
        private float _ultimaBaseW;
        private float _ultimaBaseH;
        private bool _algumaAlteracaoGuardada;
        private readonly List<Tuple<RectangleF, int>> _rectsDedosMaos = new List<Tuple<RectangleF, int>>();
        private bool _atualizandoCombos;

        public EditorImpressaoForm()
        {
            _original = new ImpressaoDedo
            {
                NumeroDedo = 2,
                CodigoDedo = 2,
                NomeDedo = "2. Indicador Direito",
                Padrao = "W",
                QualidadeNFIQ = 198,
                TotalMinucias = 0,
                Status = "OK",
                BoundingBoxNormalizado = new RectangleF(0.12f, 0.14f, 0.72f, 0.74f)
            };
            _trabalho = Clonar(_original);
            _idCaso = "000000000001";
            _peritoAtual = "Designer";
            _todasImpressoes = new List<ImpressaoDedo> { _original };
            InitializeComponent();
        }

        public EditorImpressaoForm(ImpressaoDedo impressao, string idCaso)
            : this(impressao, idCaso, "perito", null)
        {
        }

        public EditorImpressaoForm(ImpressaoDedo impressao, string idCaso, string peritoAtual, List<ImpressaoDedo> todasImpressoes)
        {
            _original = impressao ?? throw new ArgumentNullException(nameof(impressao));
            _idCaso = string.IsNullOrWhiteSpace(idCaso) ? "000000000001" : idCaso;
            _peritoAtual = string.IsNullOrWhiteSpace(peritoAtual) ? "perito" : peritoAtual;
            _todasImpressoes = (todasImpressoes != null && todasImpressoes.Count > 0)
                ? todasImpressoes.Where(i => i != null).ToList()
                : new List<ImpressaoDedo> { _original };

            _trabalho = Clonar(_original);
            if (_trabalho.BoundingBoxNormalizado.IsEmpty)
            {
                _trabalho.BoundingBoxNormalizado = new RectangleF(0.12f, 0.14f, 0.72f, 0.74f);
            }

            _modoRoladas = !_trabalho.IsPlano;
            InitializeComponent();
            picImagem.MouseWheel += picImagem_MouseWheel;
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
                Status = string.IsNullOrWhiteSpace(origem.Status) ? "OK" : origem.Status,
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

        private void EditorImpressaoForm_Load(object sender, EventArgs e)
        {
            txtIdCaso.Text = _idCaso;
            lblPeritoWork.Text = $"👤 {_peritoAtual} | sernic-est01";
            Text = $"SIBINAC — Editor de Impressão Digital ({_idCaso})";

            ConfigurarTooltips();
            CarregarEdicaoPersistida(_original);
            _trabalho = Clonar(_original);
            if (_trabalho.BoundingBoxNormalizado.IsEmpty)
            {
                _trabalho.BoundingBoxNormalizado = new RectangleF(0.12f, 0.14f, 0.72f, 0.74f);
            }
            PrepararImagemBase();
            CarregarControlesDireita();
            AtualizarBotoesPaleta();
            AtualizarBotoesLaterais();
            AtualizarBotoesModoCaptura();
            AtualizarIndicadores();
            Registar($"Editor aberto para {ObterCodigoCurto(_trabalho)}");
            picMaos.Invalidate();
            picImagem.Invalidate();
        }

        private void CarregarEdicaoPersistida(ImpressaoDedo imp)
        {
            if (imp == null || string.IsNullOrWhiteSpace(_idCaso)) return;
            try
            {
                DatabaseService.CarregarEdicaoImpressao(_idCaso, imp);
            }
            catch
            {
                // Mantém dados em memória caso a base de dados não esteja acessível.
            }
        }

        private void ConfigurarTooltips()
        {
            _toolTip.SetToolTip(btnToolGrade, "Mostrar/ocultar grade de alinhamento");
            _toolTip.SetToolTip(btnToolInfo, "Informações detalhadas desta impressão");
            _toolTip.SetToolTip(btnToolZoomMais, "Aproximar (+25%)");
            _toolTip.SetToolTip(btnToolZoomMenos, "Afastar (−25%)");
            _toolTip.SetToolTip(btnToolMinucias, "Mostrar/ocultar minúcias");
            _toolTip.SetToolTip(btnToolCaixa, "Mostrar/ocultar delimitador");
            _toolTip.SetToolTip(btnToolCristas, "Inverter cristas (negativo)");
            _toolTip.SetToolTip(btnToolAjustar, "Ajustar / repor zoom, deslocamento e rotação");
            _toolTip.SetToolTip(btnToolRodar, "Rodar +90°");
            _toolTip.SetToolTip(btnToolEspelhar, "Espelhar horizontalmente");
            _toolTip.SetToolTip(btnToolQualidade, "Alternar contraste (Normal / Alto / Cinzento)");
            _toolTip.SetToolTip(btnToolMira, "Mostrar/ocultar mira central");

            _toolTip.SetToolTip(btnPalSelect, "Selecionar / Visualizar");
            _toolTip.SetToolTip(btnPalPan, "Mover imagem (Pan)");
            _toolTip.SetToolTip(btnPalAddMinucia, "Adicionar minúcia ao clicar");
            _toolTip.SetToolTip(btnPalDelMinucia, "Remover minúcia mais próxima");
            _toolTip.SetToolTip(btnPalDelimitar, "Delimitar caixa da impressão");
            _toolTip.SetToolTip(btnPalRodarEsq, "Rodar −90°");
            _toolTip.SetToolTip(btnPalContraste, "Aumentar contraste (+20)");
            _toolTip.SetToolTip(btnPalBrilho, "Aumentar brilho (+15)");
            _toolTip.SetToolTip(btnPalAuto, "Realce automático");
            _toolTip.SetToolTip(btnPalInverter, "Espelhar horizontalmente");
            _toolTip.SetToolTip(btnPalDesfazer, "Desfazer última minúcia");
            _toolTip.SetToolTip(btnPalLimparRegiao, "Limpar delimitador");
            _toolTip.SetToolTip(btnPalRepor, "Repor estado original");
            _toolTip.SetToolTip(btnPalVerHist, "Ver histórico de alterações");
            _toolTip.SetToolTip(btnRecalcularLimiar, "Reprocessar com o limiar selecionado");
        }

        private void PrepararImagemBase()
        {
            if (_imagemBase != null)
            {
                _imagemBase.Dispose();
                _imagemBase = null;
            }

            if (_trabalho.ImagemBrutaBytes != null && _trabalho.ImagemBrutaBytes.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(_trabalho.ImagemBrutaBytes))
                    using (var img = Image.FromStream(ms))
                    {
                        _imagemBase = new Bitmap(img);
                    }
                }
                catch
                {
                    _imagemBase = null;
                }
            }
        }

        private void CarregarControlesDireita()
        {
            _atualizandoCombos = true;

            if (_trabalho.Isento && !string.IsNullOrWhiteSpace(_trabalho.MotivoIsencao) &&
                cmbExencao.Items.Contains(_trabalho.MotivoIsencao))
            {
                cmbExencao.SelectedItem = _trabalho.MotivoIsencao;
            }
            else
            {
                cmbExencao.SelectedIndex = 0;
            }

            if (!string.IsNullOrWhiteSpace(_trabalho.PreferenciaComposta) &&
                cmbPreferencia.Items.Contains(_trabalho.PreferenciaComposta))
            {
                cmbPreferencia.SelectedItem = _trabalho.PreferenciaComposta;
            }
            else
            {
                cmbPreferencia.SelectedIndex = 0;
            }

            string limiarStr = Math.Max(0, _trabalho.LimiteMinucia).ToString();
            int idxLimiar = cmbLimiar.Items.IndexOf(limiarStr);
            cmbLimiar.SelectedIndex = idxLimiar >= 0 ? idxLimiar : 0;

            _atualizandoCombos = false;
        }

        private string ObterCodigoCurto(ImpressaoDedo imp)
        {
            int n = imp.NumeroDedo > 0 ? imp.NumeroDedo : (imp.CodigoDedo > 0 ? imp.CodigoDedo : 2);
            return imp.IsPlano ? $"s{n}" : $"f{n}";
        }

        private void AtualizarIndicadores()
        {
            string cod = ObterCodigoCurto(_trabalho);
            string padrao = !string.IsNullOrWhiteSpace(_trabalho.Padrao) ? _trabalho.Padrao : "W";
            int totalMin = Math.Max(_trabalho.TotalMinucias, _trabalho.Minucias?.Count ?? 0);
            string status = string.IsNullOrWhiteSpace(_trabalho.Status) ? "OK" : _trabalho.Status;

            lblStatusCodigo.Text = cod;
            lblStatusPadrao.Text = padrao.Length > 2 ? padrao.Substring(0, 2).ToUpperInvariant() : padrao;
            lblStatusQualidade.Text = $"Q: {_trabalho.QualidadeNFIQ}";
            lblStatusMinucias.Text = $"M: {totalMin}";
            lblStatusEstado.Text = status;

            if (string.Equals(status, "OK", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusEstado.ForeColor = Color.FromArgb(110, 231, 183);
            }
            else if (string.Equals(status, "Alerta", StringComparison.OrdinalIgnoreCase))
            {
                lblStatusEstado.ForeColor = SibinacPaleta.Dourado;
            }
            else
            {
                lblStatusEstado.ForeColor = Color.FromArgb(252, 165, 165);
            }

            lblResumoFerramenta.Text =
                $"Ferramenta: {NomeFerramenta(_ferramenta)}\r\n" +
                $"Zoom: {(int)(_zoom * 100)}%  |  Brilho: {_trabalho.Brilho}  |  Contraste: {_trabalho.Contraste}";
        }

        private static string NomeFerramenta(FerramentaAtiva f)
        {
            switch (f)
            {
                case FerramentaAtiva.Mover: return "Mover (Pan)";
                case FerramentaAtiva.AdicionarMinucia: return "Adicionar Minúcia";
                case FerramentaAtiva.RemoverMinucia: return "Remover Minúcia";
                case FerramentaAtiva.Delimitar: return "Delimitar Região";
                default: return "Selecionar";
            }
        }

        private void AtualizarBotoesLaterais()
        {
            AplicarEstadoBotaoLateral(btnToolGrade, _mostrarGrade);
            AplicarEstadoBotaoLateral(btnToolMinucias, _mostrarMinucias);
            AplicarEstadoBotaoLateral(btnToolCaixa, _mostrarDelimitador);
            AplicarEstadoBotaoLateral(btnToolCristas, _cristasInvertidas);
            AplicarEstadoBotaoLateral(btnToolEspelhar, _espelharHorizontal);
            AplicarEstadoBotaoLateral(btnToolQualidade, _modoContraste != 0);
            AplicarEstadoBotaoLateral(btnToolMira, _mostrarMira);
        }

        private static void AplicarEstadoBotaoLateral(Button btn, bool ativo)
        {
            if (ativo)
            {
                btn.BackColor = SibinacPaleta.Vermelho;
                btn.FlatAppearance.BorderColor = SibinacPaleta.Dourado;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.FromArgb(62, 42, 32);
                btn.FlatAppearance.BorderColor = Color.FromArgb(118, 90, 70);
                btn.ForeColor = Color.FromArgb(255, 248, 235);
            }
        }

        private void AtualizarBotoesPaleta()
        {
            AplicarEstadoBotaoPaleta(btnPalSelect, _ferramenta == FerramentaAtiva.Selecionar);
            AplicarEstadoBotaoPaleta(btnPalPan, _ferramenta == FerramentaAtiva.Mover);
            AplicarEstadoBotaoPaleta(btnPalAddMinucia, _ferramenta == FerramentaAtiva.AdicionarMinucia);
            AplicarEstadoBotaoPaleta(btnPalDelMinucia, _ferramenta == FerramentaAtiva.RemoverMinucia);
            AplicarEstadoBotaoPaleta(btnPalDelimitar, _ferramenta == FerramentaAtiva.Delimitar);
            picImagem.Cursor = _ferramenta == FerramentaAtiva.Mover ? Cursors.SizeAll : Cursors.Cross;
        }

        private static void AplicarEstadoBotaoPaleta(Button btn, bool ativo)
        {
            if (ativo)
            {
                btn.BackColor = SibinacPaleta.Vermelho;
                btn.ForeColor = Color.White;
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(40, 25, 18);
            }
        }

        private void AtualizarBotoesModoCaptura()
        {
            if (_modoRoladas)
            {
                btnRoladas.BackColor = SibinacPaleta.Vermelho;
                btnRoladas.ForeColor = Color.White;
                btnRoladas.FlatAppearance.BorderSize = 0;

                btnPlanas.BackColor = Color.FromArgb(238, 230, 216);
                btnPlanas.ForeColor = Color.FromArgb(40, 25, 18);
                btnPlanas.FlatAppearance.BorderSize = 1;
            }
            else
            {
                btnPlanas.BackColor = SibinacPaleta.Vermelho;
                btnPlanas.ForeColor = Color.White;
                btnPlanas.FlatAppearance.BorderSize = 0;

                btnRoladas.BackColor = Color.FromArgb(238, 230, 216);
                btnRoladas.ForeColor = Color.FromArgb(40, 25, 18);
                btnRoladas.FlatAppearance.BorderSize = 1;
            }
        }

        // ----------------- Renderização da imagem principal -----------------

        private void picImagem_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            Color fundo = _cristasInvertidas ? Color.FromArgb(28, 28, 32) : Color.FromArgb(212, 218, 226);
            g.Clear(fundo);

            var rect = picImagem.ClientRectangle;
            if (rect.Width < 20 || rect.Height < 20) return;

            float baseW = rect.Width * 0.86f;
            float baseH = rect.Height * 0.90f;
            if (_imagemBase != null)
            {
                float escala = Math.Min(baseW / _imagemBase.Width, baseH / _imagemBase.Height);
                baseW = _imagemBase.Width * escala;
                baseH = _imagemBase.Height * escala;
            }

            var state = g.Save();
            g.TranslateTransform(rect.Width / 2f + _pan.X, rect.Height / 2f + _pan.Y);
            g.ScaleTransform((_espelharHorizontal ? -1f : 1f) * _zoom, _zoom);
            if (Math.Abs(_trabalho.AnguloRotacao) > 0.01f)
            {
                g.RotateTransform(_trabalho.AnguloRotacao);
            }

            var area = new RectangleF(-baseW / 2f, -baseH / 2f, baseW, baseH);
            _ultimaBaseW = baseW;
            _ultimaBaseH = baseH;

            if (_imagemBase != null)
            {
                DesenharImagemComFiltros(g, _imagemBase, area);
            }
            else
            {
                DesenharImpressaoDemonstrativa(g, area);
            }

            // Delimitador estilo IDEMIA QC (borda preta/dourada + faixa superior)
            if (_mostrarDelimitador)
            {
                RectangleF box = _selecionandoRegiao
                    ? RectangleF.FromLTRB(
                        Math.Min(_inicioRegiao.X, _fimRegiao.X),
                        Math.Min(_inicioRegiao.Y, _fimRegiao.Y),
                        Math.Max(_inicioRegiao.X, _fimRegiao.X),
                        Math.Max(_inicioRegiao.Y, _fimRegiao.Y))
                    : _trabalho.BoundingBoxNormalizado;

                if (!box.IsEmpty && box.Width > 0.01f && box.Height > 0.01f)
                {
                    var bx = new RectangleF(
                        area.X + box.X * area.Width,
                        area.Y + box.Y * area.Height,
                        box.Width * area.Width,
                        box.Height * area.Height);

                    using (var penDel = new Pen(_cristasInvertidas ? SibinacPaleta.Dourado : Color.FromArgb(40, 25, 18), 2.0f))
                    {
                        g.DrawRectangle(penDel, bx.X, bx.Y, bx.Width, bx.Height);
                        float faixaH = Math.Min(26f, bx.Height * 0.10f);
                        g.DrawLine(penDel, bx.Left, bx.Top + faixaH, bx.Right, bx.Top + faixaH);
                    }
                }
            }

            // Minúcias marcadas
            if (_mostrarMinucias && _trabalho.Minucias != null && _trabalho.Minucias.Count > 0)
            {
                using (var penM = new Pen(SibinacPaleta.Dourado, 1.8f))
                using (var brM = new SolidBrush(SibinacPaleta.Vermelho))
                {
                    foreach (var p in _trabalho.Minucias)
                    {
                        float mx = area.X + p.X * area.Width;
                        float my = area.Y + p.Y * area.Height;
                        g.DrawEllipse(penM, mx - 5f, my - 5f, 10f, 10f);
                        g.FillEllipse(brM, mx - 2.2f, my - 2.2f, 4.4f, 4.4f);
                    }
                }
            }

            g.Restore(state);

            if (_mostrarGrade)
            {
                using (var penG = new Pen(Color.FromArgb(55, 112, 208, 240), 1f))
                {
                    for (int x = 32; x < rect.Width; x += 32) g.DrawLine(penG, x, 0, x, rect.Height);
                    for (int y = 32; y < rect.Height; y += 32) g.DrawLine(penG, 0, y, rect.Width, y);
                }
            }

            if (_mostrarMira)
            {
                using (var penM = new Pen(Color.FromArgb(180, 236, 61, 13), 1f) { DashStyle = DashStyle.Dash })
                {
                    g.DrawLine(penM, rect.Width / 2f, 0, rect.Width / 2f, rect.Height);
                    g.DrawLine(penM, 0, rect.Height / 2f, rect.Width, rect.Height / 2f);
                }
            }
        }

        private void DesenharImagemComFiltros(Graphics g, Bitmap bmp, RectangleF area)
        {
            float c = 1f + (_trabalho.Contraste / 100f) + (_modoContraste == 1 ? 0.35f : 0f);
            float b = _trabalho.Brilho / 255f;
            float offset = 0.5f * (1f - c) + b;

            ColorMatrix cm;
            if (_cristasInvertidas)
            {
                cm = new ColorMatrix(new[]
                {
                    new[] { -c, 0f, 0f, 0f, 0f },
                    new[] { 0f, -c, 0f, 0f, 0f },
                    new[] { 0f, 0f, -c, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { 1f - offset, 1f - offset, 1f - offset, 0f, 1f }
                });
            }
            else if (_modoContraste == 2)
            {
                cm = new ColorMatrix(new[]
                {
                    new[] { 0.299f * c, 0.299f * c, 0.299f * c, 0f, 0f },
                    new[] { 0.587f * c, 0.587f * c, 0.587f * c, 0f, 0f },
                    new[] { 0.114f * c, 0.114f * c, 0.114f * c, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { offset, offset, offset, 0f, 1f }
                });
            }
            else
            {
                cm = new ColorMatrix(new[]
                {
                    new[] { c, 0f, 0f, 0f, 0f },
                    new[] { 0f, c, 0f, 0f, 0f },
                    new[] { 0f, 0f, c, 0f, 0f },
                    new[] { 0f, 0f, 0f, 1f, 0f },
                    new[] { offset, offset, offset, 0f, 1f }
                });
            }

            using (var attr = new ImageAttributes())
            {
                attr.SetColorMatrix(cm);
                var pts = new[]
                {
                    new PointF(area.Left, area.Top),
                    new PointF(area.Right, area.Top),
                    new PointF(area.Left, area.Bottom)
                };
                g.DrawImage(bmp, pts, new RectangleF(0, 0, bmp.Width, bmp.Height), GraphicsUnit.Pixel, attr);
            }
        }

        private void DesenharImpressaoDemonstrativa(Graphics g, RectangleF area)
        {
            using (var brPapel = new SolidBrush(_cristasInvertidas ? Color.FromArgb(40, 40, 46) : Color.FromArgb(228, 232, 236)))
            {
                g.FillRectangle(brPapel, area);
            }

            float cx = area.X + area.Width * 0.44f;
            float cy = area.Y + area.Height * 0.56f;
            float rx = area.Width * 0.34f;
            float ry = area.Height * 0.44f;
            int seed = Math.Max(1, _trabalho.NumeroDedo) * 19;

            Color corCrista = _cristasInvertidas ? Color.FromArgb(225, 235, 245) : Color.FromArgb(28, 34, 44);
            using (var pen = new Pen(corCrista, 1.8f))
            {
                int aneis = Math.Max(16, (int)(Math.Min(rx, ry) / 5.2f));
                for (int i = 1; i <= aneis; i++)
                {
                    float f = i / (float)aneis;
                    float w = rx * 2f * f;
                    float h = ry * 2f * f;
                    float ox = (float)Math.Sin(seed + i * 0.45) * 3.0f;
                    float oy = (float)Math.Cos(seed + i * 0.32) * 2.4f;
                    g.DrawArc(pen, cx - w / 2f + ox, cy - h / 2f + oy, Math.Max(4, w), Math.Max(4, h), -25 + (i % 4) * 8, 325);
                }
            }

            // Linha vertical direita como na digitalização do boletim
            using (var penGuia = new Pen(_cristasInvertidas ? Color.FromArgb(140, 140, 150) : Color.FromArgb(30, 30, 30), 2.2f))
            {
                g.DrawLine(penGuia, area.Right - 36f, area.Top + 4f, area.Right - 36f, area.Bottom - 4f);
            }

            using (var fAviso = new Font("Segoe UI", 7.2F, FontStyle.Italic))
            using (var brAviso = new SolidBrush(_cristasInvertidas ? Color.FromArgb(210, 210, 215) : Color.FromArgb(90, 72, 58)))
            {
                g.DrawString("Pré-visualização demonstrativa (sem imagem AFIS carregada)", fAviso, brAviso, area.Left + 10, area.Top + 8);
            }
        }

        // ----------------- Renderização do diagrama de mãos -----------------

        private void picMaos_Paint(object sender, PaintEventArgs e)
        {
            _rectsDedosMaos.Clear();
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);

            int dedoAtivo = _trabalho.NumeroDedo > 0 ? _trabalho.NumeroDedo : 1;

            // Divisor central
            using (var penDiv = new Pen(Color.FromArgb(220, 210, 194), 1f))
            {
                g.DrawLine(penDiv, picMaos.Width / 2f, 6, picMaos.Width / 2f, picMaos.Height - 6);
            }

            // Mão esquerda (f6–f10) na esquerda do diagrama e mão direita (f1–f5) na direita
            DesenharMao(g, 8, new[] { 10, 9, 8, 7, 6 }, dedoAtivo, true);
            DesenharMao(g, 78, new[] { 1, 2, 3, 4, 5 }, dedoAtivo, false);
        }

        private void DesenharMao(Graphics g, float xInicio, int[] dedos, int dedoAtivo, bool esquerda)
        {
            float[] alturas = esquerda
                ? new[] { 34f, 44f, 50f, 43f, 28f }
                : new[] { 28f, 43f, 50f, 44f, 34f };

            float baseY = 66f;
            float largura = 9f;
            float gap = 3f;

            using (var brNormal = new SolidBrush(Color.FromArgb(100, 86, 76)))
            using (var brAtivo = new SolidBrush(SibinacPaleta.Vermelho))
            using (var brPalma = new SolidBrush(Color.FromArgb(128, 112, 98)))
            using (var penBorda = new Pen(SibinacPaleta.Dourado, 1.5f))
            {
                // Palma
                var palma = new RectangleF(xInicio + 3f, baseY - 2f, 50f, 16f);
                g.FillRectangle(brPalma, palma);

                for (int i = 0; i < 5; i++)
                {
                    int numDedo = dedos[i];
                    float fx = xInicio + i * (largura + gap);
                    float fh = alturas[i];
                    float fy = baseY - fh;
                    var rf = new RectangleF(fx, fy, largura, fh);
                    _rectsDedosMaos.Add(Tuple.Create(rf, numDedo));

                    bool ativo = (numDedo == dedoAtivo);
                    g.FillRectangle(ativo ? brAtivo : brNormal, rf);
                    g.FillEllipse(ativo ? brAtivo : brNormal, fx, fy - largura / 2f, largura, largura);
                    if (ativo)
                    {
                        g.DrawRectangle(penBorda, rf.X, rf.Y, rf.Width, rf.Height);
                    }
                }
            }
        }

        private void picMaos_MouseDown(object sender, MouseEventArgs e)
        {
            var hit = _rectsDedosMaos.FirstOrDefault(r => r.Item1.Contains(e.Location));
            if (hit == null) return;

            int numDedo = hit.Item2;
            var destino = _todasImpressoes.FirstOrDefault(i =>
                (i.NumeroDedo == numDedo || i.CodigoDedo == numDedo) && i.IsPlano == !_modoRoladas);

            if (destino == null)
            {
                MessageBox.Show($"Impressão f{numDedo} ({(_modoRoladas ? "Rolada" : "Plana")}) não está carregada nesta sessão.",
                    "SIBINAC — Editor de Impressão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            TrocarParaImpressao(destino, chkAutoSalvar.Checked);
        }

        private void TrocarParaImpressao(ImpressaoDedo destino, bool guardarAtual)
        {
            if (destino == null) return;
            if (guardarAtual)
            {
                AplicarTrabalhoNoOriginal();
            }

            _original = destino;
            CarregarEdicaoPersistida(_original);
            _trabalho = Clonar(_original);
            if (_trabalho.BoundingBoxNormalizado.IsEmpty)
                _trabalho.BoundingBoxNormalizado = new RectangleF(0.12f, 0.14f, 0.72f, 0.74f);
            _modoRoladas = !_trabalho.IsPlano;
            PrepararImagemBase();
            CarregarControlesDireita();
            AtualizarBotoesModoCaptura();
            AtualizarIndicadores();
            picMaos.Invalidate();
            picImagem.Invalidate();
            Registar($"Alternado para {ObterCodigoCurto(_trabalho)}");
        }

        // ----------------- Interação com o canvas -----------------

        private PointF PontoNormalizado(Point pt)
        {
            if (_ultimaBaseW <= 0 || _ultimaBaseH <= 0) return PointF.Empty;
            var rect = picImagem.ClientRectangle;

            using (var m = new Matrix())
            {
                m.Translate(rect.Width / 2f + _pan.X, rect.Height / 2f + _pan.Y);
                m.Scale((_espelharHorizontal ? -1f : 1f) * _zoom, _zoom);
                if (Math.Abs(_trabalho.AnguloRotacao) > 0.01f)
                {
                    m.Rotate(_trabalho.AnguloRotacao);
                }

                if (m.IsInvertible)
                {
                    m.Invert();
                    var pts = new[] { new PointF(pt.X, pt.Y) };
                    m.TransformPoints(pts);
                    float nx = (pts[0].X + _ultimaBaseW / 2f) / _ultimaBaseW;
                    float ny = (pts[0].Y + _ultimaBaseH / 2f) / _ultimaBaseH;
                    return new PointF(Math.Max(0f, Math.Min(1f, nx)), Math.Max(0f, Math.Min(1f, ny)));
                }
            }

            return PointF.Empty;
        }

        private void picImagem_MouseEnter(object sender, EventArgs e)
        {
            if (!picImagem.Focused && ActiveForm == this) picImagem.Focus();
        }

        private void picImagem_MouseWheel(object sender, MouseEventArgs e)
        {
            float passo = e.Delta > 0 ? 0.25f : -0.25f;
            _zoom = Math.Max(0.25f, Math.Min(4.0f, _zoom + passo));
            AtualizarIndicadores();
            picImagem.Invalidate();
        }

        private void picImagem_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            picImagem.Focus();

            if (_ferramenta == FerramentaAtiva.Mover)
            {
                _arrastandoPan = true;
                _pontoArrasteInicial = e.Location;
                picImagem.Capture = true;
                return;
            }

            if (_ferramenta == FerramentaAtiva.Delimitar)
            {
                _inicioRegiao = PontoNormalizado(e.Location);
                _fimRegiao = _inicioRegiao;
                _selecionandoRegiao = true;
                picImagem.Capture = true;
                return;
            }

            if (_ferramenta == FerramentaAtiva.AdicionarMinucia)
            {
                PointF p = PontoNormalizado(e.Location);
                if (_trabalho.Minucias == null) _trabalho.Minucias = new List<PointF>();
                _trabalho.Minucias.Add(p);
                _trabalho.TotalMinucias = Math.Max(_trabalho.TotalMinucias + 1, _trabalho.Minucias.Count);
                Registar("Minúcia adicionada manualmente");
                AtualizarIndicadores();
                picImagem.Invalidate();
                return;
            }

            if (_ferramenta == FerramentaAtiva.RemoverMinucia && _trabalho.Minucias != null && _trabalho.Minucias.Count > 0)
            {
                PointF p = PontoNormalizado(e.Location);
                int idx = -1;
                float menorDist = float.MaxValue;
                for (int i = 0; i < _trabalho.Minucias.Count; i++)
                {
                    float dx = _trabalho.Minucias[i].X - p.X;
                    float dy = _trabalho.Minucias[i].Y - p.Y;
                    float d = dx * dx + dy * dy;
                    if (d < menorDist)
                    {
                        menorDist = d;
                        idx = i;
                    }
                }
                if (idx >= 0 && menorDist < 0.015f)
                {
                    _trabalho.Minucias.RemoveAt(idx);
                    if (_trabalho.TotalMinucias > 0) _trabalho.TotalMinucias--;
                    Registar("Minúcia removida");
                    AtualizarIndicadores();
                    picImagem.Invalidate();
                }
            }
        }

        private void picImagem_MouseMove(object sender, MouseEventArgs e)
        {
            if (_arrastandoPan)
            {
                _pan = new PointF(_pan.X + (e.X - _pontoArrasteInicial.X), _pan.Y + (e.Y - _pontoArrasteInicial.Y));
                _pontoArrasteInicial = e.Location;
                picImagem.Invalidate();
                return;
            }

            if (_selecionandoRegiao)
            {
                _fimRegiao = PontoNormalizado(e.Location);
                picImagem.Invalidate();
            }
        }

        private void picImagem_MouseUp(object sender, MouseEventArgs e)
        {
            if (_arrastandoPan)
            {
                _arrastandoPan = false;
                picImagem.Capture = false;
                return;
            }

            if (_selecionandoRegiao)
            {
                _selecionandoRegiao = false;
                picImagem.Capture = false;
                _fimRegiao = PontoNormalizado(e.Location);
                var box = RectangleF.FromLTRB(
                    Math.Min(_inicioRegiao.X, _fimRegiao.X),
                    Math.Min(_inicioRegiao.Y, _fimRegiao.Y),
                    Math.Max(_inicioRegiao.X, _fimRegiao.X),
                    Math.Max(_inicioRegiao.Y, _fimRegiao.Y));
                if (box.Width > 0.02f && box.Height > 0.02f)
                {
                    _trabalho.BoundingBoxNormalizado = box;
                    Registar("Delimitador da impressão atualizado");
                }
                picImagem.Invalidate();
            }
        }

        // ----------------- Botões da barra lateral esquerda -----------------

        private void btnToolGrade_Click(object sender, EventArgs e)
        {
            _mostrarGrade = !_mostrarGrade;
            AtualizarBotoesLaterais();
            picImagem.Invalidate();
        }

        private void btnToolInfo_Click(object sender, EventArgs e)
        {
            string info =
                $"Caso: {_idCaso}\n" +
                $"Dedo: {_trabalho.NomeDedo} ({ObterCodigoCurto(_trabalho)})\n" +
                $"Tipo: {(_trabalho.IsPlano ? "Plana" : "Rolada")}\n" +
                $"Padrão: {_trabalho.Padrao}\n" +
                $"Qualidade (NFIQ/Q): {_trabalho.QualidadeNFIQ}\n" +
                $"Minúcias: {Math.Max(_trabalho.TotalMinucias, _trabalho.Minucias?.Count ?? 0)}\n" +
                $"Estado: {_trabalho.Status}\n" +
                $"Exceção: {(_trabalho.Isento ? _trabalho.MotivoIsencao : "Nenhuma")}";
            MessageBox.Show(info, "SIBINAC — Informações da Impressão", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnToolZoomMais_Click(object sender, EventArgs e)
        {
            _zoom = Math.Min(4.0f, _zoom + 0.25f);
            AtualizarIndicadores();
            picImagem.Invalidate();
        }

        private void btnToolZoomMenos_Click(object sender, EventArgs e)
        {
            _zoom = Math.Max(0.25f, _zoom - 0.25f);
            AtualizarIndicadores();
            picImagem.Invalidate();
        }

        private void btnToolMinucias_Click(object sender, EventArgs e)
        {
            _mostrarMinucias = !_mostrarMinucias;
            AtualizarBotoesLaterais();
            picImagem.Invalidate();
        }

        private void btnToolCaixa_Click(object sender, EventArgs e)
        {
            _mostrarDelimitador = !_mostrarDelimitador;
            AtualizarBotoesLaterais();
            picImagem.Invalidate();
        }

        private void btnToolCristas_Click(object sender, EventArgs e)
        {
            _cristasInvertidas = !_cristasInvertidas;
            AtualizarBotoesLaterais();
            Registar(_cristasInvertidas ? "Cristas invertidas ativado" : "Cristas invertidas desativado");
            picImagem.Invalidate();
        }

        private void btnToolAjustar_Click(object sender, EventArgs e)
        {
            _zoom = 1.0f;
            _pan = PointF.Empty;
            _trabalho.AnguloRotacao = 0f;
            _espelharHorizontal = false;
            _modoContraste = 0;
            _cristasInvertidas = false;
            AtualizarBotoesLaterais();
            AtualizarIndicadores();
            picImagem.Invalidate();
            Registar("Vista ajustada ao padrão");
        }

        private void btnToolRodar_Click(object sender, EventArgs e)
        {
            _trabalho.AnguloRotacao = (_trabalho.AnguloRotacao + 90f) % 360f;
            Registar($"Rodado para {_trabalho.AnguloRotacao:0}°");
            picImagem.Invalidate();
        }

        private void btnToolEspelhar_Click(object sender, EventArgs e)
        {
            _espelharHorizontal = !_espelharHorizontal;
            AtualizarBotoesLaterais();
            Registar(_espelharHorizontal ? "Espelhamento horizontal ativado" : "Espelhamento horizontal desativado");
            picImagem.Invalidate();
        }

        private void btnToolQualidade_Click(object sender, EventArgs e)
        {
            _modoContraste = (_modoContraste + 1) % 3;
            AtualizarBotoesLaterais();
            picImagem.Invalidate();
        }

        private void btnToolMira_Click(object sender, EventArgs e)
        {
            _mostrarMira = !_mostrarMira;
            AtualizarBotoesLaterais();
            picImagem.Invalidate();
        }

        // ----------------- Paleta flutuante -----------------

        private void btnPaletaToggle_Click(object sender, EventArgs e)
        {
            _paletaRecolhida = !_paletaRecolhida;
            pnlPaletaCorpo.Visible = !_paletaRecolhida;
            pnlPaletaFlutuante.Height = _paletaRecolhida ? 24 : 272;
            btnPaletaToggle.Text = _paletaRecolhida ? "«" : "»";
        }

        private void btnPalSelect_Click(object sender, EventArgs e) { _ferramenta = FerramentaAtiva.Selecionar; AtualizarBotoesPaleta(); AtualizarIndicadores(); }
        private void btnPalPan_Click(object sender, EventArgs e) { _ferramenta = FerramentaAtiva.Mover; AtualizarBotoesPaleta(); AtualizarIndicadores(); }
        private void btnPalAddMinucia_Click(object sender, EventArgs e) { _ferramenta = FerramentaAtiva.AdicionarMinucia; AtualizarBotoesPaleta(); AtualizarIndicadores(); }
        private void btnPalDelMinucia_Click(object sender, EventArgs e) { _ferramenta = FerramentaAtiva.RemoverMinucia; AtualizarBotoesPaleta(); AtualizarIndicadores(); }
        private void btnPalDelimitar_Click(object sender, EventArgs e) { _ferramenta = FerramentaAtiva.Delimitar; AtualizarBotoesPaleta(); AtualizarIndicadores(); }

        private void btnPalRodarEsq_Click(object sender, EventArgs e)
        {
            _trabalho.AnguloRotacao = (_trabalho.AnguloRotacao - 90f) % 360f;
            Registar($"Rodado para {_trabalho.AnguloRotacao:0}°");
            picImagem.Invalidate();
        }

        private void btnPalContraste_Click(object sender, EventArgs e)
        {
            _trabalho.Contraste = Math.Min(80, _trabalho.Contraste + 20);
            Registar($"Contraste ajustado para {_trabalho.Contraste}");
            AtualizarIndicadores();
            picImagem.Invalidate();
        }

        private void btnPalBrilho_Click(object sender, EventArgs e)
        {
            _trabalho.Brilho = Math.Min(100, _trabalho.Brilho + 15);
            Registar($"Brilho ajustado para {_trabalho.Brilho}");
            AtualizarIndicadores();
            picImagem.Invalidate();
        }

        private void btnPalAuto_Click(object sender, EventArgs e)
        {
            _trabalho.Contraste = Math.Max(_trabalho.Contraste, 28);
            _trabalho.Brilho = Math.Max(_trabalho.Brilho, 10);
            _modoContraste = 1;
            AtualizarBotoesLaterais();
            AtualizarIndicadores();
            Registar("Realce automático aplicado");
            picImagem.Invalidate();
        }

        private void btnPalDesfazer_Click(object sender, EventArgs e)
        {
            if (_trabalho.Minucias != null && _trabalho.Minucias.Count > 0)
            {
                _trabalho.Minucias.RemoveAt(_trabalho.Minucias.Count - 1);
                if (_trabalho.TotalMinucias > 0) _trabalho.TotalMinucias--;
                Registar("Última minúcia desfeita");
                AtualizarIndicadores();
                picImagem.Invalidate();
            }
        }

        private void btnPalLimparRegiao_Click(object sender, EventArgs e)
        {
            _trabalho.BoundingBoxNormalizado = RectangleF.Empty;
            Registar("Delimitador limpo");
            picImagem.Invalidate();
        }

        private void btnPalRepor_Click(object sender, EventArgs e)
        {
            _trabalho = Clonar(_original);
            _zoom = 1.0f;
            _pan = PointF.Empty;
            _espelharHorizontal = false;
            _modoContraste = 0;
            _cristasInvertidas = false;
            CarregarControlesDireita();
            AtualizarBotoesLaterais();
            AtualizarIndicadores();
            Registar("Estado reposto ao original");
            picImagem.Invalidate();
        }

        private void btnPalVerHist_Click(object sender, EventArgs e)
        {
            string texto = _historico.Count == 0
                ? "Nenhuma ação registada."
                : string.Join("\r\n", _historico);
            MessageBox.Show(texto, "SIBINAC — Histórico da Edição", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ----------------- Painel direito -----------------

        private void btnRoladas_Click(object sender, EventArgs e)
        {
            _modoRoladas = true;
            AtualizarBotoesModoCaptura();
            int num = _trabalho.NumeroDedo > 0 ? _trabalho.NumeroDedo : _trabalho.CodigoDedo;
            var alvo = _todasImpressoes.FirstOrDefault(i => (i.NumeroDedo == num || i.CodigoDedo == num) && !i.IsPlano);
            if (alvo != null && !ReferenceEquals(alvo, _original))
            {
                TrocarParaImpressao(alvo, chkAutoSalvar.Checked);
            }
            else
            {
                picMaos.Invalidate();
            }
        }

        private void btnPlanas_Click(object sender, EventArgs e)
        {
            _modoRoladas = false;
            AtualizarBotoesModoCaptura();
            int num = _trabalho.NumeroDedo > 0 ? _trabalho.NumeroDedo : _trabalho.CodigoDedo;
            var alvo = _todasImpressoes.FirstOrDefault(i => (i.NumeroDedo == num || i.CodigoDedo == num) && i.IsPlano);
            if (alvo != null && !ReferenceEquals(alvo, _original))
            {
                TrocarParaImpressao(alvo, chkAutoSalvar.Checked);
            }
            else
            {
                picMaos.Invalidate();
            }
        }

        private void cmbExencao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoCombos) return;
            string sel = cmbExencao.SelectedItem?.ToString() ?? "Nenhuma";
            _trabalho.Isento = !string.Equals(sel, "Nenhuma", StringComparison.OrdinalIgnoreCase);
            _trabalho.MotivoIsencao = _trabalho.Isento ? sel : string.Empty;
            Registar($"Exceção definida: {sel}");
        }

        private void cmbPreferencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoCombos) return;
            _trabalho.PreferenciaComposta = cmbPreferencia.SelectedItem?.ToString() ?? "Automático";
            Registar($"Preferência de composição: {_trabalho.PreferenciaComposta}");
        }

        private void cmbLimiar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_atualizandoCombos) return;
            if (int.TryParse(cmbLimiar.SelectedItem?.ToString(), out int lim))
            {
                _trabalho.LimiteMinucia = lim;
                Registar($"Limiar de minúcias: {lim}");
            }
        }

        private void lblStatusEstado_Click(object sender, EventArgs e)
        {
            _trabalho.Status = string.Equals(_trabalho.Status, "OK", StringComparison.OrdinalIgnoreCase) ? "Alerta" : "OK";
            AtualizarIndicadores();
            Registar($"Estado alterado para {_trabalho.Status}");
        }

        private void btnProcessar_Click(object sender, EventArgs e)
        {
            int marcas = _trabalho.Minucias?.Count ?? 0;
            Registar($"Impressão processada (limiar {_trabalho.LimiteMinucia}, marcações {marcas})");
            AtualizarIndicadores();
            picImagem.Invalidate();
            MessageBox.Show(
                $"Impressão {ObterCodigoCurto(_trabalho)} processada com limiar {_trabalho.LimiteMinucia}.\n\nMarcações manuais: {marcas}\nQualidade registada: {_trabalho.QualidadeNFIQ}",
                "SIBINAC — Processar Impressão", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Exportar imagem da impressão";
                sfd.Filter = "Imagem PNG (*.png)|*.png|Imagem JPEG (*.jpg)|*.jpg";
                sfd.FileName = $"impressao_{ObterCodigoCurto(_trabalho)}_{_idCaso}.png";
                if (sfd.ShowDialog(this) != DialogResult.OK) return;

                int w = Math.Max(320, picImagem.ClientSize.Width);
                int h = Math.Max(320, picImagem.ClientSize.Height);
                using (var exportBmp = new Bitmap(w, h))
                {
                    picImagem.DrawToBitmap(exportBmp, new Rectangle(0, 0, w, h));
                    ImageFormat fmt = string.Equals(Path.GetExtension(sfd.FileName), ".jpg", StringComparison.OrdinalIgnoreCase)
                        ? ImageFormat.Jpeg : ImageFormat.Png;
                    exportBmp.Save(sfd.FileName, fmt);
                }

                Registar("Imagem exportada: " + Path.GetFileName(sfd.FileName));
                MessageBox.Show("Imagem exportada com sucesso.", "SIBINAC — Exportar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AplicarTrabalhoNoOriginal()
        {
            _original.AnguloRotacao = _trabalho.AnguloRotacao;
            _original.Brilho = _trabalho.Brilho;
            _original.Contraste = _trabalho.Contraste;
            _original.Isento = _trabalho.Isento;
            _original.MotivoIsencao = _trabalho.MotivoIsencao;
            _original.PreferenciaComposta = _trabalho.PreferenciaComposta;
            _original.LimiteMinucia = _trabalho.LimiteMinucia;
            _original.BoundingBoxNormalizado = _trabalho.BoundingBoxNormalizado;
            _original.Minucias = new List<PointF>(_trabalho.Minucias ?? new List<PointF>());
            _original.TotalMinucias = _trabalho.TotalMinucias;
            _original.Status = _trabalho.Status;
            _algumaAlteracaoGuardada = true;

            if (!string.IsNullOrWhiteSpace(_idCaso))
            {
                try
                {
                    DatabaseService.GuardarEdicaoImpressao(_idCaso, _original, _peritoAtual);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"As alterações ficaram em memória, mas não foi possível gravar na base de dados:\n{ex.Message}",
                        "SIBINAC — Aviso de Base de Dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private ImpressaoDedo ObterProximaImpressao()
        {
            if (_todasImpressoes == null || _todasImpressoes.Count <= 1) return null;
            int idx = _todasImpressoes.FindIndex(i => ReferenceEquals(i, _original));
            if (idx < 0 || idx + 1 >= _todasImpressoes.Count) return null;
            return _todasImpressoes[idx + 1];
        }

        private void btnGuardarContinuar_Click(object sender, EventArgs e)
        {
            AplicarTrabalhoNoOriginal();
            Registar("Alterações guardadas");
            var proxima = ObterProximaImpressao();
            if (proxima != null)
            {
                TrocarParaImpressao(proxima, false);
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelarContinuar_Click(object sender, EventArgs e)
        {
            var proxima = ObterProximaImpressao();
            if (proxima != null)
            {
                TrocarParaImpressao(proxima, false);
                return;
            }
            DialogResult = _algumaAlteracaoGuardada ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = _algumaAlteracaoGuardada ? DialogResult.OK : DialogResult.Cancel;
            Close();
        }

        private void Registar(string msg)
        {
            _historico.Insert(0, $"{DateTime.Now:HH:mm:ss}  {msg}");
            if (_historico.Count > 40) _historico.RemoveAt(_historico.Count - 1);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _imagemBase?.Dispose();
            _toolTip?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
