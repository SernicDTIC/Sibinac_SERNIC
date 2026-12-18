using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SIBINAC.Pericia
{
    public partial class GestaoPessoasForm : Form
    {
        private readonly string _peritoAtual;
        private readonly List<CasoPericial> _casosDisponiveis;
        private const string PlaceholderData = "DD/MM/AAAA";

        public GestaoPessoasForm()
        {
            _peritoAtual = "perito";
            _casosDisponiveis = new List<CasoPericial>();
            InitializeComponent();
        }

        public GestaoPessoasForm(string peritoAtual, List<CasoPericial> casosDisponiveis = null)
        {
            _peritoAtual = string.IsNullOrWhiteSpace(peritoAtual) ? "perito" : peritoAtual;
            _casosDisponiveis = casosDisponiveis ?? new List<CasoPericial>();
            InitializeComponent();
            AplicarTema();
            EstiloSibinac.AplicarBase(this);
            ConfigurarPlaceholdersData();
        }

        private void AplicarTema()
        {
            pnlTopo.BackColor = Paleta.CastanhoPetroleo;
            pnlFileteVermelho.BackColor = Paleta.Vermelho;
            lblTitulo.ForeColor = Paleta.Dourado;
            lblBadge.BackColor = Paleta.Dourado;
            lblBadge.ForeColor = Paleta.CastanhoPetroleo;
            BackColor = Paleta.FundoApp;
            pnlFiltros.BackColor = Paleta.FundoApp;
            pnlInfoBanner.BackColor = Paleta.FundoSuave;
            pnlLateralPesquisa.BackColor = Paleta.FundoSuave;
            pnlRodape.BackColor = Paleta.FundoSuave;
            btnPesquisar.BackColor = Paleta.Vermelho;
            btnPesquisar.ForeColor = Color.White;
            btnAlterarAgencia.BackColor = Paleta.CastanhoPetroleo;
            btnAlterarAgencia.ForeColor = Paleta.Dourado;
            btnEliminar.BackColor = Paleta.VermelhoEscuro;
            btnEliminar.ForeColor = Color.White;
        }

        private void ConfigurarPlaceholdersData()
        {
            txtApos.Enter += (s, e) => { if (txtApos.Text == PlaceholderData) { txtApos.Text = ""; txtApos.ForeColor = Paleta.Texto; } };
            txtApos.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtApos.Text)) { txtApos.Text = PlaceholderData; txtApos.ForeColor = Color.Gray; } };
            txtAntes.Enter += (s, e) => { if (txtAntes.Text == PlaceholderData) { txtAntes.Text = ""; txtAntes.ForeColor = Paleta.Texto; } };
            txtAntes.Leave += (s, e) => { if (string.IsNullOrWhiteSpace(txtAntes.Text)) { txtAntes.Text = PlaceholderData; txtAntes.ForeColor = Color.Gray; } };
        }

        private void GestaoPessoasForm_Load(object sender, EventArgs e)
        {
            ExecutarPesquisa();
        }

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            ExecutarPesquisa();
        }

        private void ExecutarPesquisa()
        {
            DateTime? apos = LerData(txtApos.Text);
            DateTime? antes = LerData(txtAntes.Text);
            int limite = (int)nudLimite.Value;

            dgvPessoas.Rows.Clear();

            try
            {
                var registos = DatabaseService.PesquisarPessoasPericia(
                    txtPin.Text,
                    cmbTipoRegisto.Text,
                    txtApelido.Text,
                    txtNome.Text,
                    cmbSexo.Text,
                    apos,
                    antes,
                    limite);

                foreach (var r in registos)
                {
                    dgvPessoas.Rows.Add(
                        r["id"],
                        r["apelido"],
                        r["nome"],
                        r["tipo"],
                        r["sexo"],
                        FormatarDataCurta(r["capturado"]),
                        FormatarDataCurta(r["nascimento"]),
                        FormatarDataCurta(r["capturado"]),
                        r["operador"]);
                }

                lblEstado.Text = registos.Count == 1 ? "1 registo encontrado" : $"{registos.Count} registos encontrados";
                lblBadge.Text = "SQLite • Sincronizado";
                lblBadge.BackColor = Paleta.CianoLogo;
            }
            catch (Exception ex)
            {
                lblEstado.Text = "Erro na consulta: " + ex.Message;
                lblBadge.Text = "Base • Erro";
                lblBadge.BackColor = Paleta.Aviso;
            }
        }

        private static DateTime? LerData(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Trim() == PlaceholderData)
                return null;

            DateTime dt;
            if (DateTime.TryParseExact(texto.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                return dt;
            if (DateTime.TryParse(texto.Trim(), out dt))
                return dt;
            return null;
        }

        private static string FormatarDataCurta(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor)) return "";
            DateTime dt;
            if (DateTime.TryParse(valor, out dt))
                return dt.ToString("dd/MM/yyyy");
            return valor;
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtPin.Clear();
            txtIncidente.Clear();
            cmbTipoRegisto.SelectedIndex = 0;
            txtApelido.Clear();
            txtNome.Clear();
            cmbSexo.SelectedIndex = 0;
            txtApos.Text = PlaceholderData;
            txtApos.ForeColor = Color.Gray;
            txtAntes.Text = PlaceholderData;
            txtAntes.ForeColor = Color.Gray;
            ExecutarPesquisa();
        }

        private void btnAlterarAgencia_Click(object sender, EventArgs e)
        {
            if (dgvPessoas.CurrentRow == null)
            {
                MessageBox.Show("Selecione primeiro um registo na tabela.", "SIBINAC — Gestão de Pessoas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgvPessoas.CurrentRow.Cells[0].Value?.ToString() ?? "";
            string novaAgencia = PedirTexto("Alterar Agência", $"Indique a nova agência / fonte para o registo {id}:", "SERNIC-DPM");
            if (string.IsNullOrWhiteSpace(novaAgencia)) return;

            try
            {
                if (DatabaseService.AtualizarAgenciaBoletim(id, novaAgencia, _peritoAtual))
                {
                    MessageBox.Show("Agência atualizada com sucesso na base de dados.", "SIBINAC — Gestão de Pessoas",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ExecutarPesquisa();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Não foi possível atualizar a agência: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPessoas.CurrentRow == null)
            {
                MessageBox.Show("Selecione primeiro um registo para eliminar.", "SIBINAC — Gestão de Pessoas",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = dgvPessoas.CurrentRow.Cells[0].Value?.ToString() ?? "";
            var confirmacao = MessageBox.Show(
                $"Tem a certeza que deseja eliminar definitivamente o registo '{id}' da base de dados?",
                "SIBINAC — Confirmar Eliminação",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirmacao != DialogResult.Yes) return;

            try
            {
                if (DatabaseService.EliminarRegistoPessoa(id))
                {
                    ExecutarPesquisa();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao eliminar registo: " + ex.Message, "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvPessoas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string id = dgvPessoas.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
            if (string.IsNullOrWhiteSpace(id)) return;

            CasoPericial caso = null;
            foreach (var c in _casosDisponiveis)
            {
                if (string.Equals(c.Id, id, StringComparison.OrdinalIgnoreCase))
                {
                    caso = c;
                    break;
                }
            }

            if (caso == null)
            {
                caso = new CasoPericial
                {
                    Id = id,
                    NomeCompleto = (dgvPessoas.Rows[e.RowIndex].Cells[2].Value?.ToString() ?? "") + " " +
                                   (dgvPessoas.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? ""),
                    TipoRegisto = dgvPessoas.Rows[e.RowIndex].Cells[3].Value?.ToString() ?? "Criminal",
                    Sexo = dgvPessoas.Rows[e.RowIndex].Cells[4].Value?.ToString() ?? "",
                    UsuarioOperador = _peritoAtual,
                    DataSubmissao = DateTime.Now,
                    DetalhesTransacao = new DetalhesTransacaoMBIS { Id = id, PersonId = id },
                    Impressoes = new List<ImpressaoDedo>(),
                    Candidatos = new List<CandidatoComparacao>()
                };
            }

            using (var frm = new AnalisePericialForm(caso, _peritoAtual))
            {
                PeritoDashboardForm.AjustarDialogoDentroDoPai(frm, this, 36, 36);
                frm.ShowDialog(this);
            }
        }

        private static string PedirTexto(string titulo, string mensagem, string padrao)
        {
            using (var dlg = new Form())
            {
                dlg.Text = titulo;
                dlg.Size = new Size(380, 160);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;

                var lbl = new Label { Text = mensagem, Left = 14, Top = 14, Width = 340, Height = 30 };
                var txt = new TextBox { Text = padrao, Left = 14, Top = 48, Width = 334 };
                var ok = new Button { Text = "Confirmar", DialogResult = DialogResult.OK, Left = 188, Top = 82, Width = 80 };
                var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Left = 274, Top = 82, Width = 74 };

                dlg.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;

                return dlg.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
