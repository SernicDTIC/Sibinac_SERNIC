using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Pessoa.CompararRegisto
{
    public partial class FormCompararRegistoPessoa : Form
    {
        private readonly Usuario _utilizador;
        private DataTable _pessoas = new DataTable();

        private sealed class ItemPessoa
        {
            public int Indice { get; set; }
            public string Rotulo { get; set; }
            public override string ToString() => Rotulo;
        }

        public FormCompararRegistoPessoa() : this(null) { }

        public FormCompararRegistoPessoa(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvComparacao);
        }

        private async void FormCompararRegistoPessoa_Load(object sender, EventArgs e)
        {
            await CarregarPessoasAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await CarregarPessoasAsync();
        }

        private async Task CarregarPessoasAsync()
        {
            var dt = await Task.Run(() => SernicUiHelper.ConsultarTabelaSegura(
                "SELECT id, numero_registo, nome_completo, sexo, nascimento, naturalidade, nacionalidade, estado_civil, provincia, distrito, posto_administrativo, localidade, residencia, nome_pai, nome_mae FROM vw_captura ORDER BY criado_em DESC LIMIT 200",
                out _));
            if (IsDisposed) return;
            _pessoas = dt;
            cboPessoaA.Items.Clear();
            cboPessoaB.Items.Clear();

            for (int i = 0; i < _pessoas.Rows.Count; i++)
            {
                var r = _pessoas.Rows[i];
                var id = _pessoas.Columns.Contains("numero_registo") ? Convert.ToString(r["numero_registo"])
                    : (_pessoas.Columns.Contains("id") ? Convert.ToString(r["id"]) : i.ToString());
                var nome = _pessoas.Columns.Contains("nome_completo") ? Convert.ToString(r["nome_completo"])
                    : $"Pessoa #{id}";
                var item = new ItemPessoa { Indice = i, Rotulo = $"{id} — {nome}" };
                cboPessoaA.Items.Add(item);
                cboPessoaB.Items.Add(item);
            }

            if (cboPessoaA.Items.Count > 0) cboPessoaA.SelectedIndex = 0;
            if (cboPessoaB.Items.Count > 1) cboPessoaB.SelectedIndex = 1;
            else if (cboPessoaB.Items.Count > 0) cboPessoaB.SelectedIndex = 0;
        }

        private void btnComparar_Click(object sender, EventArgs e)
        {
            if (!(cboPessoaA.SelectedItem is ItemPessoa a) || !(cboPessoaB.SelectedItem is ItemPessoa b))
            {
                MessageBox.Show(this, "Seleccione dois registos para comparar.", "SIBINAC — Comparação", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var rowA = _pessoas.Rows[a.Indice];
            var rowB = _pessoas.Rows[b.Indice];
            var dt = new DataTable();
            dt.Columns.Add("Campo");
            dt.Columns.Add("Registo A");
            dt.Columns.Add("Registo B");
            dt.Columns.Add("Resultado");

            int iguais = 0;
            int total = 0;
            foreach (DataColumn col in _pessoas.Columns)
            {
                var vA = Convert.ToString(rowA[col]).Trim();
                var vB = Convert.ToString(rowB[col]).Trim();
                var match = string.Equals(vA, vB, StringComparison.OrdinalIgnoreCase);
                total++;
                if (match) iguais++;
                dt.Rows.Add(col.ColumnName, vA, vB, match ? "Igual" : "Diferente");
            }

            dgvComparacao.DataSource = dt;
            foreach (DataGridViewRow r in dgvComparacao.Rows)
            {
                var res = Convert.ToString(r.Cells["Resultado"].Value);
                r.Cells["Resultado"].Style.ForeColor = res == "Igual" ? Paleta.Sucesso : Paleta.Perigo;
                r.Cells["Resultado"].Style.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            }

            var pct = total > 0 ? (iguais * 100 / total) : 0;
            lblSemelhanca.Text = $"{pct}% igual";
            lblSemelhanca.ForeColor = pct >= 70 ? Paleta.Sucesso : Paleta.Aviso;
        }
    }
}
