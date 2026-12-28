using System;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Gerenciador.VisualizadorCentral
{
    public partial class FormVisualizadorCentral : Form
    {
        private readonly Usuario _utilizador;
        private DataTable _tabelaAtual = new DataTable();

        public FormVisualizadorCentral() : this(null) { }

        public FormVisualizadorCentral(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvRegistos);
            cboFonte.SelectedIndex = 0;
        }

        private async void FormVisualizadorCentral_Load(object sender, EventArgs e)
        {
            await PesquisarAsync();
        }

        private async void btnPesquisar_Click(object sender, EventArgs e)
        {
            await PesquisarAsync();
        }

        private async Task PesquisarAsync()
        {
            var fonte = cboFonte.SelectedItem?.ToString() ?? "Boletins";
            string sql;
            switch (fonte)
            {
                case "Pessoas":
                    sql = "SELECT id, numero_registo, nome_completo, sexo, nascimento, naturalidade, nacionalidade, estado_civil, provincia, distrito, status FROM vw_captura ORDER BY criado_em DESC LIMIT 200";
                    break;
                case "Análises Periciais":
                    sql = "SELECT * FROM tbl_analise_pericia ORDER BY atualizado_em DESC LIMIT 200";
                    break;
                case "Aquisições ao Vivo":
                    sql = "SELECT * FROM tbl_aquisicao_aovivo ORDER BY id DESC LIMIT 200";
                    break;
                default:
                    sql = "SELECT * FROM tbl_boletim ORDER BY id DESC LIMIT 200";
                    break;
            }

            lblStatus.Text = $"A consultar {fonte}...";
            var res = await Task.Run(() =>
            {
                var dt = SernicUiHelper.ConsultarTabelaSegura(sql, out var erro);
                return (dt, erro);
            });

            if (IsDisposed) return;
            _tabelaAtual = res.dt;
            AplicarFiltroLocal();

            lblStatus.Text = res.erro == null
                ? $"{fonte}: {dgvRegistos.Rows.Count} registo(s) carregado(s)."
                : $"Sem ligação ao PostgreSQL ({res.erro}).";
        }

        private void AplicarFiltroLocal()
        {
            var termo = (txtPesquisa.Text ?? string.Empty).Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(termo) || _tabelaAtual.Columns.Count == 0)
            {
                dgvRegistos.DataSource = _tabelaAtual;
                return;
            }

            var filtros = new StringBuilder();
            foreach (DataColumn col in _tabelaAtual.Columns)
            {
                if (filtros.Length > 0) filtros.Append(" OR ");
                filtros.Append($"CONVERT([{col.ColumnName}], 'System.String') LIKE '%{termo}%'");
            }
            var dv = _tabelaAtual.DefaultView;
            dv.RowFilter = filtros.ToString();
            dgvRegistos.DataSource = dv;
        }

        private void dgvRegistos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRegistos.CurrentRow == null)
            {
                txtDetalhe.Clear();
                return;
            }

            var sb = new StringBuilder();
            foreach (DataGridViewColumn col in dgvRegistos.Columns)
            {
                var val = dgvRegistos.CurrentRow.Cells[col.Index].Value;
                sb.AppendLine($"{col.HeaderText}:");
                sb.AppendLine($"  {val}");
                sb.AppendLine();
            }
            txtDetalhe.Text = sb.ToString();
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            SernicUiHelper.ExportarGridParaCsv(this, dgvRegistos, "visualizador_central");
        }
    }
}
