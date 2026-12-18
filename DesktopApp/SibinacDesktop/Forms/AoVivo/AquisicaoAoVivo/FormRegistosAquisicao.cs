using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormRegistosAquisicao : Form
    {
        private List<RegistoAquisicaoAoVivo> _todos = new List<RegistoAquisicaoAoVivo>();

        public FormRegistosAquisicao()
        {
            InitializeComponent();
            dgvRegistos.Columns.Add("nr", "Nº Registo");
            dgvRegistos.Columns.Add("nome", "Nome Completo");
            dgvRegistos.Columns.Add("bi", "B.I.");
            dgvRegistos.Columns.Add("unidade", "Unidade");
            dgvRegistos.Columns.Add("data", "Data");
            dgvRegistos.Columns.Add("estado", "Sincronização");
            dgvRegistos.Columns.Add("hash", "SHA-256");
        }

        private void FormRegistosAquisicao_Load(object sender, EventArgs e)
        {
            Carregar();
        }

        private void Carregar()
        {
            _todos = AquisicaoStorageService.ListarRegistos(false);
            Filtrar();
        }

        private void Filtrar()
        {
            string termo = (txtPesquisa.Text ?? "").Trim();
            dgvRegistos.Rows.Clear();
            int n = 0;
            foreach (var r in _todos)
            {
                if (termo.Length > 0 &&
                    r.NumeroRegisto.IndexOf(termo, StringComparison.OrdinalIgnoreCase) < 0 &&
                    r.NomeCompleto.IndexOf(termo, StringComparison.OrdinalIgnoreCase) < 0 &&
                    r.NumeroBI.IndexOf(termo, StringComparison.OrdinalIgnoreCase) < 0)
                    continue;

                string h = string.IsNullOrEmpty(r.HashIntegridadeGeral) ? "—" : r.HashIntegridadeGeral.Substring(0, Math.Min(12, r.HashIntegridadeGeral.Length)) + "…";
                int idx = dgvRegistos.Rows.Add(r.NumeroRegisto, r.NomeCompleto, r.NumeroBI, r.NomeUnidade,
                    r.CriadoEm.ToString("dd/MM/yyyy HH:mm"), r.EstadoSincronizacao, h);
                dgvRegistos.Rows[idx].Tag = r;
                n++;
            }
            lblInfo.Text = n == 1 ? "1 registo" : $"{n} registos";
        }

        private void txtPesquisa_TextChanged(object sender, EventArgs e) => Filtrar();
        private void btnAtualizar_Click(object sender, EventArgs e) => Carregar();

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dgvRegistos.CurrentRow?.Tag is RegistoAquisicaoAoVivo reg)
                BoletimImpressaoService.VisualizarEImprimirFrenteVerso(reg, this);
        }

        private void btnFechar_Click(object sender, EventArgs e) => Close();
    }
}
