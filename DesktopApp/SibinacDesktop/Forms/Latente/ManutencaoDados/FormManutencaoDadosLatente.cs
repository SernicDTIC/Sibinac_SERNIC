using System;
using System.Data;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Latente.ManutencaoDados
{
    public partial class FormManutencaoDadosLatente : Form
    {
        private readonly Usuario _utilizador;
        private DataTable _boletins = new DataTable();
        private DataTable _zonas = new DataTable();

        public FormManutencaoDadosLatente() : this(null) { }

        public FormManutencaoDadosLatente(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvBoletins);
            SernicUiHelper.EstilizarGrid(dgvZonas);
        }

        private async void FormManutencaoDadosLatente_Load(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            lblStatus.Text = "A carregar boletins e zonas...";
            var res = await Task.Run(() =>
            {
                var dtB = SernicUiHelper.ConsultarTabelaSegura("SELECT * FROM tbl_boletim ORDER BY id DESC LIMIT 200", out var errB);
                var dtZ = SernicUiHelper.ConsultarTabelaSegura("SELECT * FROM tbl_zona ORDER BY id_imagem DESC, classe, codigo LIMIT 200", out _);
                return (dtB, dtZ, errB);
            });
            if (IsDisposed) return;

            _boletins = res.dtB;
            _zonas = res.dtZ;
            AplicarFiltro();
            lblStatus.Text = res.errB == null
                ? $"{_boletins.Rows.Count} boletim(ns) • {_zonas.Rows.Count} zona(s) carregadas."
                : $"Modo offline / erro de consulta: {res.errB}";
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void AplicarFiltro()
        {
            dgvBoletins.DataSource = FiltrarTabela(_boletins, txtFiltro.Text);
            dgvZonas.DataSource = FiltrarTabela(_zonas, txtFiltro.Text);
        }

        private static object FiltrarTabela(DataTable dt, string texto)
        {
            var termo = (texto ?? string.Empty).Trim().Replace("'", "''");
            if (string.IsNullOrEmpty(termo) || dt.Columns.Count == 0)
            {
                dt.DefaultView.RowFilter = string.Empty;
                return dt;
            }
            var sb = new StringBuilder();
            foreach (DataColumn c in dt.Columns)
            {
                if (sb.Length > 0) sb.Append(" OR ");
                sb.Append($"CONVERT([{c.ColumnName}], 'System.String') LIKE '%{termo}%'");
            }
            dt.DefaultView.RowFilter = sb.ToString();
            return dt.DefaultView;
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            var grid = tabDados.SelectedTab == tabZonas ? dgvZonas : dgvBoletins;
            SernicUiHelper.ExportarGridParaCsv(this, grid, "latente_manutencao");
        }
    }
}
