using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Latente
{
    /// <summary>
    /// Janela modal para pesquisar, pré-visualizar (Frente e Verso + Demográficos)
    /// e selecionar um boletim armazenado em sibinac.tbl_boletim_digitalizado
    /// para carregamento no fluxo de Captura de Boletim (extração de impressões digitais).
    /// </summary>
    public partial class FormCarregarBoletimDigitalizado : Form
    {
        private static readonly Color CorVermelho = Paleta.Vermelho;
        private static readonly Color CorDourado = Paleta.Dourado;
        private static readonly Color CorCiano = Paleta.CianoLogo;
        private static readonly Color CorBorda = Paleta.Borda;

        private readonly List<BoletimDigitalizado> _registos = new List<BoletimDigitalizado>();
        private readonly Usuario _utilizador;
        private readonly bool _podeEliminar;
        private BoletimDigitalizado _detalheAtual;
        private bool _carregandoLista;

        public BoletimDigitalizado BoletimSelecionado { get; private set; }

        public FormCarregarBoletimDigitalizado(Usuario utilizador = null)
        {
            _utilizador = utilizador;
            _podeEliminar = _utilizador != null && _utilizador.Nivel >= Acesso.Administrador;

            InitializeComponent();
            VincularEventosEVisuais();
            EstiloSibinac.AplicarBase(this);

            _btnEliminar.Visible = _podeEliminar;
            _btnEliminar.Enabled = false;

            Load += (s, e) => AjustarAoEcra();
            Shown += async (s, e) => await CarregarListaAsync(mostrarProgresso: true);
        }

        private void AjustarAoEcra()
        {
            var area = Screen.FromControl(this).WorkingArea;
            int larguraAlvo = Math.Min(1380, area.Width - 40);
            int alturaAlvo = Math.Min(840, area.Height - 40);
            if (Width < larguraAlvo) Width = larguraAlvo;
            if (Height < alturaAlvo) Height = alturaAlvo;
            if (Width > area.Width - 20) Width = area.Width - 20;
            if (Height > area.Height - 20) Height = area.Height - 20;
            Left = area.Left + Math.Max(0, (area.Width - Width) / 2);
            Top = area.Top + Math.Max(0, (area.Height - Height) / 2);
        }

        private void VincularEventosEVisuais()
        {
            _pnlFaixa.Paint += (s, e) =>
            {
                int w = _pnlFaixa.Width;
                using var b1 = new SolidBrush(CorVermelho);
                using var b2 = new SolidBrush(CorDourado);
                using var b3 = new SolidBrush(CorCiano);
                e.Graphics.FillRectangle(b1, 0, 0, (int)(w * 0.65f), 4);
                e.Graphics.FillRectangle(b2, (int)(w * 0.65f), 0, (int)(w * 0.25f), 4);
                e.Graphics.FillRectangle(b3, (int)(w * 0.90f), 0, w - (int)(w * 0.90f), 4);
            };

            _pnlFiltros.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawLine(pen, 0, _pnlFiltros.Height - 1, _pnlFiltros.Width, _pnlFiltros.Height - 1);
            };

            _pnlRodape.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawLine(pen, 0, 0, _pnlRodape.Width, 0);
            };

            _pnlPreview.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawRectangle(pen, 0, 0, _pnlPreview.Width - 1, _pnlPreview.Height - 1);
            };

            _lblDetalheResumo.Paint += (s, e) =>
            {
                using var pen = new Pen(CorBorda);
                e.Graphics.DrawRectangle(pen, 0, 0, _lblDetalheResumo.Width - 1, _lblDetalheResumo.Height - 1);
            };

            _picPreviewFrente.Paint += PicPreview_Paint;
            _picPreviewVerso.Paint += PicPreview_Paint;

            _cmbStatus.SelectedIndex = 0;
            _txtPesquisa.TextChanged += async (s, e) => await CarregarListaAsync(mostrarProgresso: false);
            _cmbStatus.SelectedIndexChanged += async (s, e) =>
            {
                if (IsHandleCreated && Visible)
                    await CarregarListaAsync(mostrarProgresso: true);
            };
            _btnAtualizar.Click += async (s, e) => await CarregarListaAsync(mostrarProgresso: true);

            _btnEliminar.Click += BtnEliminar_Click;
            _btnCancelar.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            _btnCarregar.Click += BtnCarregar_Click;

            _pnlRodape.Resize += (s, e) =>
            {
                int r = _pnlRodape.ClientSize.Width - 16;
                _btnCarregar.Location = new Point(r - _btnCarregar.Width, 10);
                _btnCancelar.Location = new Point(_btnCarregar.Left - _btnCancelar.Width - 10, 10);
            };

            _grid.SelectionChanged += Grid_SelectionChanged;
            _grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnCarregar_Click(s, e); };
            _grid.CellFormatting += Grid_CellFormatting;
        }

        private static void PicPreview_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not PictureBox pic || pic.Image != null) return;
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var f = new Font("Segoe UI", 8f);
            using var br = new SolidBrush(Color.FromArgb(148, 163, 184));
            e.Graphics.DrawString("Sem imagem", f, br, pic.ClientRectangle, sf);
        }

        private async Task CarregarListaAsync(bool mostrarProgresso)
        {
            if (_carregandoLista) return;
            _carregandoLista = true;
            try
            {
                Cursor = Cursors.WaitCursor;
                string filtro = _txtPesquisa.Text.Trim();
                string status = _cmbStatus.SelectedItem?.ToString() ?? "Todos";

                List<BoletimDigitalizado> lista;
                if (mostrarProgresso)
                {
                    lista = await FormProgressBar.ExecutarAsync(
                        this,
                        "A carregar boletins digitalizados...",
                        "A consultar estado de captura na base de dados...",
                        async dlg =>
                        {
                            var res = await Task.Run(() => DatabaseService.ListarBoletinsDigitalizados(filtro, status));
                            dlg.AtualizarProgresso(100, "Lista atualizada com sucesso.");
                            await Task.Delay(80);
                            return res;
                        },
                        indeterminado: true);
                }
                else
                {
                    lista = await Task.Run(() => DatabaseService.ListarBoletinsDigitalizados(filtro, status));
                }

                if (IsDisposed) return;

                _registos.Clear();
                _registos.AddRange(lista);

                _grid.Rows.Clear();
                int qtdCapturados = 0;
                foreach (var b in _registos)
                {
                    bool capturado = b.JaCapturadoNaBd || string.Equals(b.Status, "Capturado", StringComparison.OrdinalIgnoreCase);
                    if (capturado) qtdCapturados++;
                    string statusExibicao = capturado ? "✔ Capturado" : "Pendente";

                    int rowIdx = _grid.Rows.Add(
                        b.Id,
                        b.NumeroRegisto,
                        b.NomeCompleto,
                        string.IsNullOrWhiteSpace(b.NumeroBI) ? "—" : b.NumeroBI,
                        string.IsNullOrWhiteSpace(b.TipoBoletim) ? "Cartão MZ" : b.TipoBoletim,
                        b.ResumoPaginas,
                        b.ResolucaoPpi.ToString(),
                        statusExibicao,
                        b.CriadoEm.ToString("dd/MM/yyyy HH:mm"));

                    if (capturado)
                    {
                        _grid.Rows[rowIdx].DefaultCellStyle.BackColor = Color.FromArgb(240, 253, 244);
                        _grid.Rows[rowIdx].Cells["colStatus"].ToolTipText = b.CapturadoEm.HasValue
                            ? $"Captura já armazenada na base de dados em {b.CapturadoEm.Value:dd/MM/yyyy HH:mm}."
                            : "Captura já armazenada na base de dados.";
                    }
                    else
                    {
                        _grid.Rows[rowIdx].Cells["colStatus"].ToolTipText = "Ainda não foi feita a captura biométrica deste boletim.";
                    }
                }

                int qtdPendentes = _registos.Count - qtdCapturados;
                _lblContador.Text = $"{_registos.Count} boletim(ns)  •  {qtdPendentes} pendente(s)  •  {qtdCapturados} capturado(s)";
                if (_grid.Rows.Count == 0)
                {
                    LimparPreview();
                }
            }
            catch (Exception ex)
            {
                _lblContador.Text = "Erro ao carregar lista";
                MessageBox.Show(this,
                    "Não foi possível consultar os boletins digitalizados na base de dados.\r\n\r\nDetalhe: " + ex.Message,
                    "SIBINAC — Base de Dados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _carregandoLista = false;
                if (!IsDisposed)
                    Cursor = Cursors.Default;
            }
        }

        private void Grid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.Columns[e.ColumnIndex].Name != "colStatus") return;
            string st = e.Value?.ToString() ?? "";
            if (st.IndexOf("Capturado", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                e.CellStyle.ForeColor = Paleta.Sucesso;
                e.CellStyle.Font = new Font("Segoe UI", 8.4f, FontStyle.Bold);
            }
            else
            {
                e.CellStyle.ForeColor = Color.FromArgb(2, 132, 199);
                e.CellStyle.Font = new Font("Segoe UI", 8.4f, FontStyle.Bold);
            }
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (_grid.SelectedRows.Count == 0)
            {
                LimparPreview();
                return;
            }

            long id = Convert.ToInt64(_grid.SelectedRows[0].Cells["colId"].Value);
            try
            {
                var full = DatabaseService.ObterBoletimDigitalizadoPorId(id);
                _detalheAtual = full;
                if (full == null)
                {
                    LimparPreview();
                    return;
                }

                AtualizarImagemPreview(_picPreviewFrente, BoletimDigitalizado.BytesParaImagem(full.ImagemFrente));
                AtualizarImagemPreview(_picPreviewVerso, BoletimDigitalizado.BytesParaImagem(full.ImagemVerso));

                bool capturado = full.JaCapturadoNaBd || string.Equals(full.Status, "Capturado", StringComparison.OrdinalIgnoreCase);
                string estadoTexto = capturado
                    ? (full.CapturadoEm.HasValue
                        ? $"✔ Capturado (na BD desde {full.CapturadoEm.Value:dd/MM/yyyy HH:mm})"
                        : "✔ Capturado (já armazenado na BD)")
                    : "⏳ Pendente de captura";

                _lblDetalheResumo.Text =
                    $"Nº Registo: {full.NumeroRegisto}\r\n" +
                    $"Nome: {full.NomeCompleto}\r\n" +
                    $"Alcunha: {ValorOuTraco(full.Alcunha)}\r\n" +
                    $"BI / Doc: {ValorOuTraco(full.NumeroBI)}\r\n" +
                    $"Nascimento: {ValorOuTraco(full.DataNascimento)}  |  Sexo: {ValorOuTraco(full.Sexo)}\r\n" +
                    $"Pai: {ValorOuTraco(full.NomePai)}\r\n" +
                    $"Mãe: {ValorOuTraco(full.NomeMae)}\r\n" +
                    $"Processo: {ValorOuTraco(full.NumeroProcesso)}  |  Auto: {ValorOuTraco(full.NumeroAuto)}\r\n" +
                    $"Naturalidade: {ValorOuTraco(full.Naturalidade)}  |  Nac.: {ValorOuTraco(full.Nacionalidade)}\r\n" +
                    $"Província / Distrito: {ValorOuTraco(full.Provincia)} / {ValorOuTraco(full.Distrito)}\r\n" +
                    $"Residência: {ValorOuTraco(full.Residencia)}\r\n" +
                    $"Infrações: {ValorOuTraco(full.Infracoes)}\r\n" +
                    $"────────────────────────────\r\n" +
                    $"Páginas: {full.ResumoPaginas}  |  {full.ResolucaoPpi} PPI\r\n" +
                    $"Operador: {ValorOuTraco(full.OperadorNome)} ({ValorOuTraco(full.OperadorPerfil)})\r\n" +
                    $"Digitalizado em: {full.CriadoEm:dd/MM/yyyy HH:mm}\r\n" +
                    $"Estado: {estadoTexto}";

                _btnCarregar.Enabled = full.TemFrente || full.TemVerso;
                _btnCarregar.Text = capturado ? "⚠  Carregar Novamente" : "✔  Carregar para Captura";
                _btnEliminar.Enabled = _podeEliminar;
            }
            catch (Exception ex)
            {
                LimparPreview();
                _lblDetalheResumo.Text = "Erro ao carregar pré-visualização: " + ex.Message;
            }
        }

        private static void AtualizarImagemPreview(PictureBox pic, Image nova)
        {
            var old = pic.Image;
            pic.Image = nova;
            old?.Dispose();
            pic.Invalidate();
        }

        private void LimparPreview()
        {
            _detalheAtual = null;
            AtualizarImagemPreview(_picPreviewFrente, null);
            AtualizarImagemPreview(_picPreviewVerso, null);
            _lblDetalheResumo.Text = "Selecione um boletim na lista para visualizar os detalhes e as imagens frente e verso.";
            _btnCarregar.Enabled = false;
            _btnCarregar.Text = "✔  Carregar para Captura";
            _btnEliminar.Enabled = false;
        }

        private void BtnCarregar_Click(object sender, EventArgs e)
        {
            if (_detalheAtual == null) return;

            bool capturado = _detalheAtual.JaCapturadoNaBd || string.Equals(_detalheAtual.Status, "Capturado", StringComparison.OrdinalIgnoreCase);
            if (capturado)
            {
                string quando = _detalheAtual.CapturadoEm.HasValue
                    ? $" em {_detalheAtual.CapturadoEm.Value:dd/MM/yyyy HH:mm}"
                    : "";
                var resp = MessageBox.Show(this,
                    $"Atenção: o boletim «{_detalheAtual.NumeroRegisto}» ({_detalheAtual.NomeCompleto}) já possui captura armazenada na base de dados{quando}.\r\n\r\n" +
                    "Para evitar trabalho duplicado, confirme se pretende carregá-lo novamente.",
                    "SIBINAC — Boletim Já Capturado",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp != DialogResult.Yes) return;
            }

            BoletimSelecionado = _detalheAtual;
            DialogResult = DialogResult.OK;
            Close();
        }

        private async void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (!_podeEliminar)
            {
                MessageBox.Show(this,
                    "Apenas utilizadores com perfil de Administrador podem eliminar boletins digitalizados.",
                    "SIBINAC — Acesso Restrito",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_detalheAtual == null) return;
            var confirm = MessageBox.Show(this,
                $"Deseja realmente eliminar o boletim digitalizado «{_detalheAtual.NumeroRegisto}» ({_detalheAtual.NomeCompleto})?",
                "SIBINAC — Confirmar Eliminação",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                long idEliminar = _detalheAtual.Id;
                await FormProgressBar.ExecutarAsync(
                    this,
                    "A eliminar boletim...",
                    "A remover o registo da base de dados...",
                    async dlg =>
                    {
                        await Task.Run(() => DatabaseService.EliminarBoletimDigitalizado(idEliminar));
                        dlg.AtualizarProgresso(100, "Registo eliminado.");
                        await Task.Delay(120);
                    },
                    indeterminado: true);

                await CarregarListaAsync(mostrarProgresso: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao eliminar registo: " + ex.Message, "SIBINAC — Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string ValorOuTraco(string s) => string.IsNullOrWhiteSpace(s) ? "—" : s.Trim();
    }
}
