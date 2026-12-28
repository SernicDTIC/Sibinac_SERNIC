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
        private List<CasoPericial> _todosCasos = new List<CasoPericial>();
        private List<CasoPericial> _casosFiltrados = new List<CasoPericial>();
        private List<Dictionary<string, string>> _favoritos = new List<Dictionary<string, string>>();
        private string _filaSiglaSelecionada = null; // null = Todas
        private int _hoveredBarIndex = -1;
        private bool _sincronizandoFonte = false;
        private readonly Dictionary<int, Rectangle> _barHitRects = new Dictionary<int, Rectangle>();
        private readonly string _peritoAtual;

        // As 9 filas mostradas no gráfico da imagem IMG_20261211_151358.webp
        private readonly (string Sigla, string Nome, TipoFilaPericial? Tipo)[] _filasGrafico = new[]
        {
            ("QCQ",     "Controlo de Qualidade",       (TipoFilaPericial?)TipoFilaPericial.ControloQualidade),
            ("TVQ",     "Verificação Técnica",         null),
            ("PVQ",     "Verificação Primária",        (TipoFilaPericial?)TipoFilaPericial.PessoaPessoa),
            ("2FTVQ",   "2.ª Verificação Técnica",     null),
            ("RVQ",     "Busca Reversa",               (TipoFilaPericial?)TipoFilaPericial.BuscaReversa),
            ("SUPVQ",   "Supervisão",                  null),
            ("SFRVQ",   "Supervisão Busca Reversa",    null),
            ("FSUPRVQ", "Supervisão Final",            (TipoFilaPericial?)TipoFilaPericial.PessoaLatente),
            ("SVQ",     "Verificação de Sistema",      (TipoFilaPericial?)TipoFilaPericial.LatenteLatente)
        };

        public PeritoDashboardForm(string peritoLogado = "berta.chindie (Berta Chindie)")
        {
            _peritoAtual = peritoLogado;
            InitializeComponent();
            AplicarTemaInstitucional();
            EstiloSibinac.AplicarBase(this);
            ConfigurarArea(AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea));

            typeof(Panel).InvokeMember("DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null, pnlChartCanvas, new object[] { true });
        }

        public void ConfigurarArea(Rectangle area)
        {
            WindowState = FormWindowState.Normal;
            StartPosition = FormStartPosition.Manual;
            Location = area.Location;
            MinimumSize = new Size(Math.Min(640, area.Width), Math.Min(360, area.Height));
            Size = area.Size;
            MaximumSize = area.Size;
            PerformLayout();
        }

        internal static void AjustarDialogoDentroDoPai(Form dialogo, Form pai, int margemHorizontal = 64, int margemVertical = 56)
        {
            if (dialogo == null || pai == null) return;

            dialogo.WindowState = FormWindowState.Normal;
            dialogo.MaximizeBox = false;
            dialogo.StartPosition = FormStartPosition.Manual;

            int maxW = Math.Max(420, pai.Width - margemHorizontal);
            int maxH = Math.Max(260, pai.Height - margemVertical);

            int minW = Math.Min(dialogo.MinimumSize.Width, maxW);
            int minH = Math.Min(dialogo.MinimumSize.Height, maxH);
            dialogo.MinimumSize = new Size(minW, minH);
            dialogo.MaximumSize = new Size(maxW, maxH);

            int targetW = Math.Min(Math.Max(dialogo.Width, minW), maxW);
            int targetH = Math.Min(Math.Max(dialogo.Height, minH), maxH);
            dialogo.Size = new Size(targetW, targetH);

            int left = pai.Left + (pai.Width - targetW) / 2;
            int top = pai.Top + (pai.Height - targetH) / 2;
            dialogo.Location = new Point(Math.Max(pai.Left, left), Math.Max(pai.Top, top));
        }

        private void AplicarTemaInstitucional()
        {
            BackColor = Paleta.FundoApp;
            pnlTopHeader.BackColor = Paleta.CastanhoPetroleo;
            pnlFileteOuro.BackColor = Paleta.Dourado;
            pnlLeftFilter.BackColor = Paleta.FundoSuave;
            pnlCamposFiltro.BackColor = Paleta.FundoSuave;
            pnlChartCanvas.BackColor = Paleta.Cartao;
            btnAbrirCasoSelecionado.BackColor = Paleta.Vermelho;
            btnAbrirCasoSelecionado.ForeColor = Color.White;
            btnSairSessao.BackColor = Paleta.Vermelho;
            btnSairSessao.ForeColor = Color.White;
            btnGestaoPessoas.BackColor = Paleta.CianoLogo;
            btnGestaoPessoas.ForeColor = Paleta.CastanhoPetroleo;
            btnPesquisaTopo.BackColor = Paleta.Dourado;
            btnPesquisaTopo.ForeColor = Paleta.CastanhoPetroleo;
            btnCompararTopo.BackColor = Paleta.CastanhoPetroleo;
            btnCompararTopo.ForeColor = Paleta.Dourado;
            btnGuardarFiltro.BackColor = Paleta.CastanhoPetroleo;
            btnGuardarFiltro.ForeColor = Paleta.Dourado;
        }

        private void PeritoDashboardForm_Load(object sender, EventArgs e)
        {
            lblUsuarioLogado.Text = $"Perito: {_peritoAtual} | SERNIC-DPM";
            ConfigurarDataGridView();

            _sincronizandoFonte = true;
            cmbFonteTopo.SelectedIndex = 0;
            lstFontesDados.SelectedIndex = 0;
            _sincronizandoFonte = false;

            RecarregarCasos();
            CarregarFavoritos();
        }

        public void ReceberSubmissaoDoBoletim(CasoPericial novoCaso)
        {
            if (novoCaso == null) return;
            _todosCasos.Insert(0, novoCaso);
            AplicarFiltrosEAtualizarUI();
        }

        private void RecarregarCasos()
        {
            try
            {
                _todosCasos = DatabaseService.ObterCasosPericia();
            }
            catch
            {
                _todosCasos = new List<CasoPericial>();
            }
            AplicarFiltrosEAtualizarUI();
        }

        private void ConfigurarDataGridView()
        {
            dgvCasos.Columns.Clear();
            dgvCasos.AutoGenerateColumns = false;
            dgvCasos.EnableHeadersVisualStyles = false;
            dgvCasos.BackgroundColor = Paleta.Cartao;
            dgvCasos.GridColor = Paleta.Borda;
            dgvCasos.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
            dgvCasos.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
            dgvCasos.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dgvCasos.DefaultCellStyle.Font = new Font("Segoe UI", 9F);
            dgvCasos.DefaultCellStyle.ForeColor = Paleta.Texto;
            dgvCasos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 224, 175);
            dgvCasos.DefaultCellStyle.SelectionForeColor = Paleta.CastanhoPetroleo;
            dgvCasos.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(253, 246, 233);

            var colId = new DataGridViewTextBoxColumn { Name = "colId", HeaderText = "ID", DataPropertyName = "Id", FillWeight = 125 };
            colId.DefaultCellStyle.ForeColor = Paleta.VermelhoEscuro;
            colId.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Underline);

            var colDossier = new DataGridViewTextBoxColumn { Name = "colDossier", HeaderText = "ID Dossiê", DataPropertyName = "DossierId", FillWeight = 105 };
            var colTipo = new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo de Registo", DataPropertyName = "TipoRegisto", FillWeight = 110 };
            var colData = new DataGridViewTextBoxColumn { Name = "colData", HeaderText = "Data", DataPropertyName = "DataSubmissao", FillWeight = 115 };
            colData.DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            var colPrio = new DataGridViewTextBoxColumn { Name = "colPrio", HeaderText = "Prioridade", DataPropertyName = "Prioridade", FillWeight = 70 };
            colPrio.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            var colUsuario = new DataGridViewTextBoxColumn { Name = "colUsuario", HeaderText = "Utilizador", DataPropertyName = "UsuarioOperador", FillWeight = 95 };
            var colEstado = new DataGridViewTextBoxColumn { Name = "colEstado", HeaderText = "Estado", DataPropertyName = "Estado", FillWeight = 115 };
            var colNota = new DataGridViewTextBoxColumn { Name = "colNota", HeaderText = "Nota", DataPropertyName = "Nota", FillWeight = 125 };

            dgvCasos.Columns.AddRange(new DataGridViewColumn[]
            {
                colId, colDossier, colTipo, colData, colPrio, colUsuario, colEstado, colNota
            });

            dgvCasos.CellMouseEnter -= dgvCasos_CellMouseEnter;
            dgvCasos.CellMouseEnter += dgvCasos_CellMouseEnter;
            dgvCasos.CellMouseLeave -= dgvCasos_CellMouseLeave;
            dgvCasos.CellMouseLeave += dgvCasos_CellMouseLeave;
            dgvCasos.CellClick -= dgvCasos_CellClick;
            dgvCasos.CellClick += dgvCasos_CellClick;
        }

        private void CarregarFavoritos()
        {
            lstFavoritos.Items.Clear();
            try
            {
                _favoritos = DatabaseService.CarregarFiltrosFavoritos();
                foreach (var fav in _favoritos)
                {
                    lstFavoritos.Items.Add(fav["nome"]);
                }
            }
            catch
            {
                _favoritos = new List<Dictionary<string, string>>();
            }
        }

        private void AplicarFiltrosEAtualizarUI()
        {
            IEnumerable<CasoPericial> query = _todosCasos;

            if (!string.IsNullOrEmpty(_filaSiglaSelecionada))
            {
                var def = _filasGrafico.FirstOrDefault(f => f.Sigla == _filaSiglaSelecionada);
                if (def.Tipo.HasValue)
                    query = query.Where(c => c.Fila == def.Tipo.Value);
                else
                    query = Enumerable.Empty<CasoPericial>();
            }

            if (!string.IsNullOrWhiteSpace(txtFiltroId.Text))
            {
                string t = txtFiltroId.Text.Trim();
                query = query.Where(c => (c.Id ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroDossier.Text))
            {
                string t = txtFiltroDossier.Text.Trim();
                query = query.Where(c => (c.DossierId ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroTipo.Text))
            {
                string t = txtFiltroTipo.Text.Trim();
                query = query.Where(c => (c.TipoRegisto ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroData.Text))
            {
                string t = txtFiltroData.Text.Trim();
                query = query.Where(c => c.DataSubmissao.ToString("dd/MM/yyyy HH:mm").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroPrioridade.Text))
            {
                string t = txtFiltroPrioridade.Text.Trim();
                query = query.Where(c => c.Prioridade.ToString().Contains(t));
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroUsuario.Text))
            {
                string t = txtFiltroUsuario.Text.Trim();
                query = query.Where(c => (c.UsuarioOperador ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (!string.IsNullOrWhiteSpace(txtFiltroEstado.Text))
            {
                string t = txtFiltroEstado.Text.Trim();
                query = query.Where(c => (c.Estado ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }
            if (cmbFiltroNota.SelectedIndex > 0)
            {
                string t = cmbFiltroNota.SelectedItem.ToString();
                query = query.Where(c => (c.Nota ?? "").IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0
                                      || c.Origem.ToString().IndexOf(t, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            _casosFiltrados = query
                .OrderByDescending(c => c.Prioridade)
                .ThenByDescending(c => c.DataSubmissao)
                .ToList();

            dgvCasos.DataSource = null;
            dgvCasos.DataSource = _casosFiltrados;

            string fonteAtual = lstFontesDados.SelectedItem?.ToString() ?? "Pessoa";
            lblListaTrabalhoTitulo.Text = string.IsNullOrEmpty(_filaSiglaSelecionada)
                ? $"Lista de Trabalho — {fonteAtual}"
                : $"Lista de Trabalho — {fonteAtual} • Fila {_filaSiglaSelecionada}";

            lblTotalSelecionado.Text = _casosFiltrados.Count.ToString();
            pnlChartCanvas.Invalidate();
        }

        private void pnlChartCanvas_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            _barHitRects.Clear();

            int w = pnlChartCanvas.Width;
            int h = pnlChartCanvas.Height;
            if (w < 260 || h < 110) return;

            int left = 46, right = 24, top = 20, bottom = 36;
            Rectangle plot = new Rectangle(left, top, w - left - right, h - top - bottom);

            int[] counts = new int[_filasGrafico.Length];
            for (int i = 0; i < _filasGrafico.Length; i++)
            {
                var tipo = _filasGrafico[i].Tipo;
                counts[i] = tipo.HasValue ? _todosCasos.Count(c => c.Fila == tipo.Value) : 0;
            }

            int maxVal = Math.Max(25, ((counts.Max() + 4) / 5) * 5);
            int steps = 5;

            using (Pen gridPen = new Pen(Color.FromArgb(228, 220, 205), 1))
            using (Pen axisPen = new Pen(Paleta.CastanhoPetroleo, 1.4f))
            using (Font axisFont = new Font("Segoe UI", 8F))
            using (Brush axisBrush = new SolidBrush(Paleta.TextoSuave))
            {
                for (int s = 0; s <= steps; s++)
                {
                    int val = (maxVal * s) / steps;
                    int y = plot.Bottom - (int)((plot.Height * (double)s) / steps);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                    string lbl = val.ToString();
                    SizeF sz = g.MeasureString(lbl, axisFont);
                    g.DrawString(lbl, axisFont, axisBrush, plot.Left - sz.Width - 6, y - sz.Height / 2f);
                }
                g.DrawLine(axisPen, plot.Left, plot.Top, plot.Left, plot.Bottom);
                g.DrawLine(axisPen, plot.Left, plot.Bottom, plot.Right, plot.Bottom);
            }

            int slotW = plot.Width / _filasGrafico.Length;
            int barW = Math.Min(68, Math.Max(28, slotW - 22));

            using (Font valFont = new Font("Segoe UI", 9.5F, FontStyle.Bold))
            using (Font sigFont = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                for (int i = 0; i < _filasGrafico.Length; i++)
                {
                    int count = counts[i];
                    bool selected = _filaSiglaSelecionada == _filasGrafico[i].Sigla;
                    bool hovered = _hoveredBarIndex == i;

                    int barH = count == 0 ? 5 : Math.Max(18, (int)((count / (double)maxVal) * (plot.Height - 10)));
                    int x = plot.Left + (i * slotW) + (slotW - barW) / 2;
                    int y = plot.Bottom - barH;

                    Rectangle rect = new Rectangle(x, y, barW, barH);
                    _barHitRects[i] = new Rectangle(x - 6, plot.Top, barW + 12, plot.Height + 28);

                    Color barColor = count == 0
                        ? Color.FromArgb(182, 174, 162)
                        : (count <= 5 ? Paleta.CianoLogo : (count <= 14 ? Paleta.Dourado : Paleta.Vermelho));

                    if (selected) barColor = Paleta.Vermelho;
                    else if (hovered) barColor = ControlPaint.Light(barColor, 0.12f);

                    using (var brush = new LinearGradientBrush(rect, ControlPaint.Light(barColor, 0.15f), barColor, LinearGradientMode.Vertical))
                    {
                        g.FillRectangle(brush, rect);
                    }

                    if (selected)
                    {
                        using (Pen p = new Pen(Paleta.CastanhoPetroleo, 2f))
                            g.DrawRectangle(p, rect);
                    }

                    string num = count.ToString();
                    SizeF ns = g.MeasureString(num, valFont);
                    using (Brush tb = new SolidBrush(Paleta.CastanhoPetroleo))
                        g.DrawString(num, valFont, tb, x + (barW - ns.Width) / 2f, rect.Top - ns.Height - 2);

                    string sigla = _filasGrafico[i].Sigla;
                    SizeF ss = g.MeasureString(sigla, sigFont);
                    using (Brush sb = new SolidBrush(selected ? Paleta.VermelhoEscuro : Paleta.Texto))
                        g.DrawString(sigla, sigFont, sb, x + (barW - ss.Width) / 2f, plot.Bottom + 7);
                }
            }
        }

        private void pnlChartCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            int newHover = -1;
            foreach (var kv in _barHitRects)
            {
                if (kv.Value.Contains(e.Location))
                {
                    newHover = kv.Key;
                    break;
                }
            }
            if (newHover != _hoveredBarIndex)
            {
                _hoveredBarIndex = newHover;
                pnlChartCanvas.Cursor = _hoveredBarIndex >= 0 ? Cursors.Hand : Cursors.Default;
                pnlChartCanvas.Invalidate();
            }
        }

        private void pnlChartCanvas_MouseClick(object sender, MouseEventArgs e)
        {
            foreach (var kv in _barHitRects)
            {
                if (kv.Value.Contains(e.Location))
                {
                    string sigla = _filasGrafico[kv.Key].Sigla;
                    _filaSiglaSelecionada = (_filaSiglaSelecionada == sigla) ? null : sigla;
                    AplicarFiltrosEAtualizarUI();
                    return;
                }
            }
        }

        private void cmbFonteTopo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_sincronizandoFonte || cmbFonteTopo.SelectedIndex < 0) return;
            _sincronizandoFonte = true;
            lstFontesDados.SelectedIndex = cmbFonteTopo.SelectedIndex;
            _sincronizandoFonte = false;
            AplicarFiltrosEAtualizarUI();
        }

        private void lstFontesDados_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_sincronizandoFonte || lstFontesDados.SelectedIndex < 0) return;
            _sincronizandoFonte = true;
            cmbFonteTopo.SelectedIndex = lstFontesDados.SelectedIndex;
            _sincronizandoFonte = false;
            AplicarFiltrosEAtualizarUI();
        }

        private void CampoFiltro_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltrosEAtualizarUI();
        }

        private void btnAplicarFiltro_Click(object sender, EventArgs e)
        {
            AplicarFiltrosEAtualizarUI();
        }

        private void btnLimparFiltro_Click(object sender, EventArgs e)
        {
            txtFiltroId.Clear();
            txtFiltroDossier.Clear();
            txtFiltroTipo.Clear();
            txtFiltroData.Clear();
            txtFiltroPrioridade.Clear();
            txtFiltroUsuario.Clear();
            txtFiltroEstado.Clear();
            cmbFiltroNota.SelectedIndex = 0;
            _filaSiglaSelecionada = null;
            AplicarFiltrosEAtualizarUI();
        }

        private void btnGuardarFiltro_Click(object sender, EventArgs e)
        {
            string nome = PedirNomeFavorito();
            if (string.IsNullOrWhiteSpace(nome)) return;

            try
            {
                DatabaseService.GuardarFiltroFavorito(
                    nome,
                    txtFiltroId.Text,
                    txtFiltroDossier.Text,
                    txtFiltroTipo.Text,
                    txtFiltroData.Text,
                    txtFiltroPrioridade.Text,
                    txtFiltroUsuario.Text,
                    txtFiltroEstado.Text,
                    cmbFiltroNota.Text);
                CarregarFavoritos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao guardar favorito: " + ex.Message, "SIBINAC", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAtualizarFavoritos_Click(object sender, EventArgs e)
        {
            CarregarFavoritos();
        }

        private void lstFavoritos_DoubleClick(object sender, EventArgs e)
        {
            if (lstFavoritos.SelectedIndex < 0 || lstFavoritos.SelectedIndex >= _favoritos.Count) return;
            var fav = _favoritos[lstFavoritos.SelectedIndex];
            txtFiltroId.Text = fav["id"];
            txtFiltroDossier.Text = fav["dossier"];
            txtFiltroTipo.Text = fav["tipo"];
            txtFiltroData.Text = fav["data"];
            txtFiltroPrioridade.Text = fav["prioridade"];
            txtFiltroUsuario.Text = fav["utilizador"];
            txtFiltroEstado.Text = fav["estado"];
            cmbFiltroNota.Text = fav["nota"];
            AplicarFiltrosEAtualizarUI();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            RecarregarCasos();
        }

        private CasoPericial ObterCasoSelecionado(bool avisar = true)
        {
            if (dgvCasos.CurrentRow != null && dgvCasos.CurrentRow.DataBoundItem is CasoPericial caso)
                return caso;

            if (avisar)
            {
                MessageBox.Show("Selecione primeiro um caso na Lista de Trabalho.", "SIBINAC — Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            return null;
        }

        private void dgvCasos_CellMouseEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvCasos.Columns[e.ColumnIndex].Name == "colId")
            {
                dgvCasos.Cursor = Cursors.Hand;
            }
            else
            {
                dgvCasos.Cursor = Cursors.Default;
            }
        }

        private void dgvCasos_CellMouseLeave(object sender, DataGridViewCellEventArgs e)
        {
            dgvCasos.Cursor = Cursors.Default;
        }

        private void dgvCasos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvCasos.Columns[e.ColumnIndex].Name == "colId")
            {
                dgvCasos.ClearSelection();
                dgvCasos.Rows[e.RowIndex].Selected = true;
                dgvCasos.CurrentCell = dgvCasos.Rows[e.RowIndex].Cells[e.ColumnIndex];
                AbrirTelaAnalisePericial();
            }
        }

        private void dgvCasos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && (e.ColumnIndex < 0 || dgvCasos.Columns[e.ColumnIndex].Name != "colId"))
                AbrirTelaAnalisePericial();
        }

        private void btnAbrirCasoSelecionado_Click(object sender, EventArgs e)
        {
            AbrirTelaAnalisePericial();
        }

        private void AbrirTelaAnalisePericial()
        {
            var caso = ObterCasoSelecionado();
            if (caso == null) return;

            try { DatabaseService.RegistarEventoWorkflow(caso.Id, "lista_trabalho", "controlo_qualidade", "Abertura para análise pericial", _peritoAtual); } catch { }

            using (var frm = new AnalisePericialForm(caso, _peritoAtual))
            {
                AjustarDialogoDentroDoPai(frm, this, 48, 42);
                var result = frm.ShowDialog(this);
                if (result == DialogResult.OK || result == DialogResult.Abort)
                {
                    _todosCasos.Remove(caso);
                    AplicarFiltrosEAtualizarUI();
                }
            }
        }

        private void btnGestaoPessoas_Click(object sender, EventArgs e)
        {
            using (var frm = new GestaoPessoasForm(_peritoAtual, _todosCasos))
            {
                AjustarDialogoDentroDoPai(frm, this, 52, 46);
                frm.ShowDialog(this);
                RecarregarCasos();
            }
        }

        private void btnDetalhesTopo_Click(object sender, EventArgs e)
        {
            var caso = ObterCasoSelecionado();
            if (caso == null) return;

            using (var frm = new DetalhesTransacaoForm(caso))
            {
                AjustarDialogoDentroDoPai(frm, this, 64, 56);
                frm.ShowDialog(this);
            }
        }

        private void btnHistoricoTopo_Click(object sender, EventArgs e)
        {
            var caso = ObterCasoSelecionado();
            if (caso == null) return;

            using (var frm = new HistoricoTransacaoForm(caso))
            {
                AjustarDialogoDentroDoPai(frm, this, 64, 56);
                frm.ShowDialog(this);
            }
        }

        private void btnCompararTopo_Click(object sender, EventArgs e)
        {
            var caso = ObterCasoSelecionado();
            if (caso == null) return;

            using (var frm = new ComparacaoBiometricaForm(caso, _peritoAtual))
            {
                AjustarDialogoDentroDoPai(frm, this, 48, 42);
                frm.ShowDialog(this);
            }
        }

        private void mnuEditor_Click(object sender, EventArgs e)
        {
            var caso = ObterCasoSelecionado();
            if (caso == null) return;

            if (caso.Impressoes == null || caso.Impressoes.Count == 0)
            {
                MessageBox.Show("Este caso ainda não possui impressões digitais carregadas.", "SIBINAC",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var frm = new EditorImpressaoForm(caso.Impressoes[0], caso.Id, _peritoAtual, caso.Impressoes))
            {
                AjustarDialogoDentroDoPai(frm, this, 48, 42);
                frm.ShowDialog(this);
            }
        }

        private void mnuParametros_Click(object sender, EventArgs e)
        {
            using (var frm = new ParametrosPesquisaForm())
            {
                AjustarDialogoDentroDoPai(frm, this, 80, 80);
                frm.ShowDialog(this);
            }
        }

        private static string PedirNomeFavorito()
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Guardar Filtro Favorito";
                dlg.Size = new Size(340, 145);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var lbl = new Label { Text = "Nome do favorito:", Left = 14, Top = 14, Width = 300 };
                var txt = new TextBox { Left = 14, Top = 36, Width = 296 };
                var ok = new Button { Text = "Guardar", DialogResult = DialogResult.OK, Left = 152, Top = 70, Width = 78 };
                var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Left = 236, Top = 70, Width = 74 };

                dlg.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;
                return dlg.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        private void btnSairSessao_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
