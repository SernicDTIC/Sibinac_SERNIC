using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SIBINAC.Pericia
{
    public partial class PeritoDashboardForm : Form
    {
        private List<CasoPericial> _todosCasos;
        private List<CasoPericial> _casosFiltrados;
        private TipoFilaPericial? _filaSelecionada = null; // null = Todas as filas
        private int _hoveredBarIndex = -1;
        private readonly Dictionary<int, Rectangle> _barHitRects = new Dictionary<int, Rectangle>();
        private readonly string _peritoAtual;

        private readonly (TipoFilaPericial Tipo, string Sigla, string NomeCompleto)[] _categorias = new[]
        {
            (TipoFilaPericial.ControloQualidade, "QCQ", "Controlo de Qualidade"),
            (TipoFilaPericial.BuscaReversa,      "RVQ", "Busca Reversa"),
            (TipoFilaPericial.PessoaPessoa,      "TPQ", "Pessoa / Pessoa"),
            (TipoFilaPericial.PessoaLatente,     "TPLQ", "Pessoa / Latente"),
            (TipoFilaPericial.LatenteLatente,    "LLVQ", "Latente / Latente")
        };

        public PeritoDashboardForm(string peritoLogado = "berta.chindie (Berta Chindie)")
        {
            _peritoAtual = peritoLogado;
            InitializeComponent();
            AplicarTemaInstitucional();
            EstiloSibinac.AplicarBase(this);

            typeof(Panel).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, pnlChartCanvas, new object[] { true });
        }

        private void AplicarTemaInstitucional()
        {
            BackColor = Paleta.FundoAvinado;
            pnlTopHeader.BackColor = Paleta.CastanhoPetroleo;
            lblSistemaTitulo.ForeColor = Paleta.Dourado;
            lblBreadcrumb.ForeColor = Paleta.CianoLogo;
            pnlLeftFilter.BackColor = Paleta.FundoAvinado;
            pnlChartCanvas.BackColor = Paleta.Cartao;
            btnAplicarFiltro.BackColor = Paleta.Vermelho;
            btnAbrirCasoSelecionado.BackColor = Paleta.Vermelho;
            dgvCasos.EnableHeadersVisualStyles = false;
            dgvCasos.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvCasos.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            dgvCasos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCasos.ColumnHeadersHeight = 34;
            dgvCasos.RowTemplate.Height = 30;
        }

        private void PeritoDashboardForm_Load(object sender, EventArgs e)
        {
            lblUsuarioLogado.Text = $"Perito: {_peritoAtual} | SERNIC-DPM";
            ConfigurarDataGridView();
            _todosCasos = DatabaseService.ObterCasosPericia();
            PopularArvoreFilas();
            AplicarFiltrosEAtualizarUI();
        }

        /// <summary>
        /// Método público para ser chamado diretamente pelo Form de Captura de Boletim após submissão
        /// (via Scanner, NIST ou Imagem) para injetar o novo caso na fila dos peritos.
        /// </summary>
        public void ReceberSubmissaoDoBoletim(CasoPericial novoCaso)
        {
            if (novoCaso == null) return;
            _todosCasos.Insert(0, novoCaso);
            PopularArvoreFilas();
            AplicarFiltrosEAtualizarUI();
        }

        private void ConfigurarDataGridView()
        {
            dgvCasos.Columns.Clear();
            dgvCasos.AutoGenerateColumns = false;
            dgvCasos.BackgroundColor = Paleta.Cartao;
            dgvCasos.GridColor = Paleta.Borda;
            dgvCasos.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvCasos.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            dgvCasos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCasos.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCasos.DefaultCellStyle.ForeColor = Paleta.Texto;
            dgvCasos.DefaultCellStyle.SelectionBackColor = Paleta.VermelhoEscuro;
            dgvCasos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvCasos.AlternatingRowsDefaultCellStyle.BackColor = Paleta.FundoAvinado;

            var colId = new DataGridViewTextBoxColumn
            {
                Name = "colId",
                HeaderText = "ID",
                DataPropertyName = "Id",
                FillWeight = 125
            };
            colId.DefaultCellStyle.ForeColor = Paleta.VermelhoEscuro;
            colId.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Underline);

            var colDossier = new DataGridViewTextBoxColumn
            {
                Name = "colDossier",
                HeaderText = "ID do dossiê",
                DataPropertyName = "DossierId",
                FillWeight = 110
            };

            var colTipo = new DataGridViewTextBoxColumn
            {
                Name = "colTipo",
                HeaderText = "Tipo de registo",
                DataPropertyName = "TipoRegisto",
                FillWeight = 110
            };

            var colData = new DataGridViewTextBoxColumn
            {
                Name = "colData",
                HeaderText = "Data",
                DataPropertyName = "DataSubmissao",
                FillWeight = 110
            };
            colData.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

            var colPrio = new DataGridViewTextBoxColumn
            {
                Name = "colPrio",
                HeaderText = "Prioridade",
                DataPropertyName = "Prioridade",
                FillWeight = 65
            };
            colPrio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            var colUsuario = new DataGridViewTextBoxColumn
            {
                Name = "colUsuario",
                HeaderText = "Utilizador",
                DataPropertyName = "UsuarioOperador",
                FillWeight = 90
            };

            var colEstado = new DataGridViewTextBoxColumn
            {
                Name = "colEstado",
                HeaderText = "Estado",
                DataPropertyName = "Estado",
                FillWeight = 90
            };

            var colNota = new DataGridViewTextBoxColumn
            {
                Name = "colNota",
                HeaderText = "Nota",
                DataPropertyName = "Nota",
                FillWeight = 125
            };

            dgvCasos.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colDossier, colTipo, colData, colPrio, colUsuario, colEstado, colNota
            });
        }

        private void PopularArvoreFilas()
        {
            treeFilas.Nodes.Clear();
            var rootNode = new TreeNode($"Todas as Filas ({_todosCasos.Count})") { Tag = null };
            rootNode.NodeFont = new Font("Segoe UI", 9F, FontStyle.Bold);

            foreach (var cat in _categorias)
            {
                int count = _todosCasos.Count(c => c.Fila == cat.Tipo);
                var node = new TreeNode($"{cat.NomeCompleto} [{cat.Sigla}] ({count})")
                {
                    Tag = cat.Tipo
                };
                rootNode.Nodes.Add(node);
            }

            treeFilas.Nodes.Add(rootNode);
            rootNode.Expand();
        }

        private void AplicarFiltrosEAtualizarUI()
        {
            IEnumerable<CasoPericial> query = _todosCasos;

            if (_filaSelecionada.HasValue)
            {
                query = query.Where(c => c.Fila == _filaSelecionada.Value);
            }

            if (!string.IsNullOrWhiteSpace(txtFiltroId.Text))
            {
                string termo = txtFiltroId.Text.Trim();
                query = query.Where(c => (c.Id ?? string.Empty).IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            if (cmbFiltroTipo.SelectedIndex > 0)
            {
                string tipo = cmbFiltroTipo.SelectedItem.ToString();
                query = query.Where(c => string.Equals(c.TipoRegisto, tipo, StringComparison.OrdinalIgnoreCase));
            }

            if (cmbFiltroOrigem.SelectedIndex > 0)
            {
                string origemStr = cmbFiltroOrigem.SelectedItem.ToString();
                if (Enum.TryParse<OrigemAquisicao>(origemStr, out var origemEnum))
                {
                    query = query.Where(c => c.Origem == origemEnum);
                }
            }

            if (cmbFiltroPrioridade.SelectedIndex > 0)
            {
                string prioridadeSelecionada = cmbFiltroPrioridade.SelectedItem.ToString();
                int separador = prioridadeSelecionada.IndexOf(' ');
                string prioridadeTexto = separador > 0 ? prioridadeSelecionada.Substring(0, separador) : prioridadeSelecionada;
                if (int.TryParse(prioridadeTexto, out int prio))
                {
                    query = query.Where(c => c.Prioridade == prio);
                }
            }

            if (!string.IsNullOrWhiteSpace(txtFiltroUsuario.Text))
            {
                string userTerm = txtFiltroUsuario.Text.Trim();
                query = query.Where(c => (c.UsuarioOperador ?? string.Empty).IndexOf(userTerm, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            _casosFiltrados = query.OrderByDescending(c => c.Prioridade).ThenByDescending(c => c.DataSubmissao).ToList();

            dgvCasos.DataSource = null;
            dgvCasos.DataSource = _casosFiltrados;

            // Atualizar cabeçalho e contador central (igual ao "30", "16", "10", "1" do vídeo)
            if (_filaSelecionada.HasValue)
            {
                var cat = _categorias.First(x => x.Tipo == _filaSelecionada.Value);
                lblListaTrabalhoTitulo.Text = $"Lista de Trabalho — {cat.NomeCompleto} ({cat.Sigla})";
            }
            else
            {
                lblListaTrabalhoTitulo.Text = "Lista de Trabalho — Todas as Filas Pendentes";
            }

            lblTotalSelecionado.Text = $"{_casosFiltrados.Count} casos pendentes";
            pnlChartCanvas.Invalidate();
        }

        /// <summary>
        /// Determina a cor dinâmica de cada barra com base na quantidade de informação pendente
        /// e na criticidade/prioridade dos casos aguardando perícia.
        /// </summary>
        private Color ObterCorDinamicaBarra(TipoFilaPericial tipo, int quantidade, bool isSelected, bool isHovered)
        {
            Color baseColor;

            if (quantidade == 0)
            {
                // Sem pendências: Cinza neutro discreto
                baseColor = Color.FromArgb(148, 163, 184);
            }
            else if (quantidade <= 3)
            {
                // Baixo volume pendente: Azul-Petróleo / Ciano (como o '1' no vídeo)
                baseColor = Color.FromArgb(14, 165, 233);
            }
            else if (quantidade <= 8)
            {
                // Volume moderado: Verde Esmeralda
                baseColor = Color.FromArgb(16, 185, 129);
            }
            else if (quantidade <= 14)
            {
                // Volume elevado: Âmbar / Laranja de atenção
                baseColor = Color.FromArgb(245, 158, 11);
            }
            else
            {
                // Volume crítico (15+ casos pendentes): Vermelho Carmesim de alerta
                baseColor = Color.FromArgb(220, 38, 38);
            }

            if (isSelected)
            {
                // Realce mais intenso quando o pilar está selecionado
                return ControlPaint.Dark(baseColor, 0.12f);
            }

            if (isHovered)
            {
                return ControlPaint.Light(baseColor, 0.15f);
            }

            return baseColor;
        }

        private void pnlChartCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            _barHitRects.Clear();

            int w = pnlChartCanvas.Width;
            int h = pnlChartCanvas.Height;
            if (w < 200 || h < 120) return;

            int marginLeft = 58;
            int marginRight = 36;
            int marginTop = 24;
            int marginBottom = 56;

            Rectangle plotArea = new Rectangle(
                marginLeft,
                marginTop,
                w - marginLeft - marginRight,
                h - marginTop - marginBottom
            );

            // Contagem por categoria (considerando origem/filtros globais exceto a própria categoria)
            int[] counts = new int[_categorias.Length];
            int[] scannerCounts = new int[_categorias.Length];
            int[] nistCounts = new int[_categorias.Length];
            int[] imagemCounts = new int[_categorias.Length];

            for (int i = 0; i < _categorias.Length; i++)
            {
                var catCasos = _todosCasos.Where(c => c.Fila == _categorias[i].Tipo).ToList();
                counts[i] = catCasos.Count;
                scannerCounts[i] = catCasos.Count(c => c.Origem == OrigemAquisicao.Scanner);
                nistCounts[i] = catCasos.Count(c => c.Origem == OrigemAquisicao.NIST);
                imagemCounts[i] = catCasos.Count(c => c.Origem == OrigemAquisicao.Imagem);
            }

            int maxVal = Math.Max(20, ((counts.Max() + 4) / 5) * 5);
            int steps = 4;

            using (Pen gridPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            using (Pen axisPen = new Pen(Color.FromArgb(100, 116, 139), 1.5f))
            using (Font axisFont = new Font("Segoe UI", 8.5F))
            using (Brush axisBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
            {
                // Linhas horizontais de grade e escala Y
                for (int s = 0; s <= steps; s++)
                {
                    int val = (maxVal * s) / steps;
                    int y = plotArea.Bottom - (int)((plotArea.Height * (double)s) / steps);
                    g.DrawLine(gridPen, plotArea.Left, y, plotArea.Right, y);

                    string lbl = val.ToString();
                    SizeF sz = g.MeasureString(lbl, axisFont);
                    g.DrawString(lbl, axisFont, axisBrush, plotArea.Left - sz.Width - 8, y - sz.Height / 2f);
                }

                // Eixos X e Y
                g.DrawLine(axisPen, plotArea.Left, plotArea.Top, plotArea.Left, plotArea.Bottom);
                g.DrawLine(axisPen, plotArea.Left, plotArea.Bottom, plotArea.Right, plotArea.Bottom);
            }

            // Desenhar os 5 pilares
            int slotWidth = plotArea.Width / _categorias.Length;
            int barWidth = Math.Min(115, Math.Max(54, slotWidth - 44));

            using (Font valFont = new Font("Segoe UI", 10F, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 7.5F, FontStyle.Regular))
            using (Font catTitleFont = new Font("Segoe UI", 8.5F, FontStyle.Bold))
            using (Font catSiglaFont = new Font("Segoe UI", 8F, FontStyle.Regular))
            {
                for (int i = 0; i < _categorias.Length; i++)
                {
                    int count = counts[i];
                    bool isSelected = _filaSelecionada.HasValue && _filaSelecionada.Value == _categorias[i].Tipo;
                    bool isHovered = (_hoveredBarIndex == i);

                    int barHeight = count == 0
                        ? 6
                        : Math.Max(22, (int)((count / (double)maxVal) * (plotArea.Height - 10)));

                    int x = plotArea.Left + (i * slotWidth) + (slotWidth - barWidth) / 2;
                    int y = plotArea.Bottom - barHeight;

                    Rectangle barRect = new Rectangle(x, y, barWidth, barHeight);
                    // Área clicável estendida até a base para facilitar clique mesmo quando count == 0
                    Rectangle hitRect = new Rectangle(x - 6, plotArea.Top, barWidth + 12, plotArea.Height + 42);
                    _barHitRects[i] = hitRect;

                    Color barColor = ObterCorDinamicaBarra(_categorias[i].Tipo, count, isSelected, isHovered);

                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        barRect,
                        ControlPaint.Light(barColor, 0.08f),
                        barColor,
                        LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(brush, barRect);
                    }

                    // Contorno de seleção ou hover
                    if (isSelected)
                    {
                        using (Pen selPen = new Pen(Color.FromArgb(15, 23, 42), 2.5f))
                        {
                            g.DrawRectangle(selPen, barRect);
                        }
                    }
                    else if (isHovered)
                    {
                        using (Pen hovPen = new Pen(Color.FromArgb(51, 65, 85), 1.5f))
                        {
                            g.DrawRectangle(hovPen, barRect);
                        }
                    }

                    // Número dentro/acima da barra (estilo IDEMIA Reviewer)
                    string countText = count.ToString();
                    SizeF valSize = g.MeasureString(countText, valFont);
                    if (barHeight >= 28)
                    {
                        g.DrawString(countText, valFont, Brushes.White,
                            x + (barWidth - valSize.Width) / 2f,
                            barRect.Bottom - valSize.Height - 4);
                    }
                    else
                    {
                        using (Brush darkBrush = new SolidBrush(Color.FromArgb(30, 41, 59)))
                        {
                            g.DrawString(countText, valFont, darkBrush,
                                x + (barWidth - valSize.Width) / 2f,
                                barRect.Top - valSize.Height - 2);
                        }
                    }

                    // Breakdown discreto de origem (Scanner / NIST / Img) acima da barra quando count > 0
                    if (count > 0)
                    {
                        string breakdown = $"S:{scannerCounts[i]} | N:{nistCounts[i]} | I:{imagemCounts[i]}";
                        SizeF bdSize = g.MeasureString(breakdown, subFont);
                        using (Brush bdBrush = new SolidBrush(Color.FromArgb(71, 85, 105)))
                        {
                            g.DrawString(breakdown, subFont, bdBrush,
                                x + (barWidth - bdSize.Width) / 2f,
                                barRect.Top - bdSize.Height - 3);
                        }
                    }

                    // Rótulos no eixo X: Nome completo + Sigla
                    string nomeCat = _categorias[i].NomeCompleto;
                    string siglaCat = $"({_categorias[i].Sigla})";

                    SizeF nomeSize = g.MeasureString(nomeCat, catTitleFont);
                    SizeF siglaSize = g.MeasureString(siglaCat, catSiglaFont);

                    using (Brush labelBrush = new SolidBrush(isSelected ? Color.FromArgb(29, 78, 216) : Color.FromArgb(30, 41, 59)))
                    using (Brush siglaBrush = new SolidBrush(Color.FromArgb(100, 116, 139)))
                    {
                        g.DrawString(nomeCat, catTitleFont, labelBrush,
                            x + (barWidth - nomeSize.Width) / 2f,
                            plotArea.Bottom + 6);

                        g.DrawString(siglaCat, catSiglaFont, siglaBrush,
                            x + (barWidth - siglaSize.Width) / 2f,
                            plotArea.Bottom + 23);
                    }
                }
            }
        }

        private void pnlChartCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            int newHover = -1;
            foreach (var kvp in _barHitRects)
            {
                if (kvp.Value.Contains(e.Location))
                {
                    newHover = kvp.Key;
                    break;
                }
            }

            if (newHover != _hoveredBarIndex)
            {
                _hoveredBarIndex = newHover;
                pnlChartCanvas.Cursor = (_hoveredBarIndex >= 0) ? Cursors.Hand : Cursors.Default;
                pnlChartCanvas.Invalidate();
            }
        }

        private void pnlChartCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (var kvp in _barHitRects)
            {
                if (kvp.Value.Contains(e.Location))
                {
                    var clickedTipo = _categorias[kvp.Key].Tipo;
                    // Alternar filtro: clicar novamente na barra selecionada volta para "Todas as Filas"
                    if (_filaSelecionada.HasValue && _filaSelecionada.Value == clickedTipo)
                    {
                        _filaSelecionada = null;
                    }
                    else
                    {
                        _filaSelecionada = clickedTipo;
                    }

                    SincronizarSelecaoArvore();
                    AplicarFiltrosEAtualizarUI();
                    return;
                }
            }
        }

        private void SincronizarSelecaoArvore()
        {
            if (treeFilas.Nodes.Count == 0) return;
            var root = treeFilas.Nodes[0];

            if (!_filaSelecionada.HasValue)
            {
                treeFilas.SelectedNode = root;
                return;
            }

            foreach (TreeNode child in root.Nodes)
            {
                if (child.Tag is TipoFilaPericial t && t == _filaSelecionada.Value)
                {
                    treeFilas.SelectedNode = child;
                    break;
                }
            }
        }

        private void treeFilas_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;
            _filaSelecionada = e.Node.Tag as TipoFilaPericial?;
            AplicarFiltrosEAtualizarUI();
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            AplicarFiltrosEAtualizarUI();
        }

        private void btnLimparFiltro_Click(object sender, EventArgs e)
        {
            txtFiltroId.Clear();
            cmbFiltroTipo.SelectedIndex = 0;
            cmbFiltroOrigem.SelectedIndex = 0;
            cmbFiltroPrioridade.SelectedIndex = 0;
            txtFiltroUsuario.Clear();
            _filaSelecionada = null;
            SincronizarSelecaoArvore();
            AplicarFiltrosEAtualizarUI();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            _todosCasos = DatabaseService.ObterCasosPericia();
            PopularArvoreFilas();
            AplicarFiltrosEAtualizarUI();
        }

        private void dgvCasos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                AbrirTelaAnalisePericial();
            }
        }

        private void btnAbrirCasoSelecionado_Click(object sender, EventArgs e)
        {
            AbrirTelaAnalisePericial();
        }

        private void AbrirTelaAnalisePericial()
        {
            if (dgvCasos.CurrentRow == null || !(dgvCasos.CurrentRow.DataBoundItem is CasoPericial caso))
            {
                MessageBox.Show("Selecione primeiro um caso na Lista de Trabalho.", "SIBINAC — Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frmTrabalho = new AnalisePericialForm(caso, _peritoAtual))
            {
                var result = frmTrabalho.ShowDialog(this);
                if (result == DialogResult.OK || result == DialogResult.Abort)
                {
                    _todosCasos.Remove(caso);
                    PopularArvoreFilas();
                    AplicarFiltrosEAtualizarUI();
                }
            }
        }

        private void btnSairSessao_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
