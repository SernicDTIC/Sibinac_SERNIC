using System;
using System.Data;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Gerenciador.ManutencaoDados
{
    public partial class FormManutencaoDadosGerenciador : Form
    {
        private readonly Usuario _utilizador;

        public FormManutencaoDadosGerenciador() : this(null) { }

        public FormManutencaoDadosGerenciador(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvUtilizadores);
            SernicUiHelper.EstilizarGrid(dgvFilaOffline);
            SernicUiHelper.EstilizarGrid(dgvTabelas);
        }

        private async void FormManutencaoDadosGerenciador_Load(object sender, EventArgs e)
        {
            await CarregarTudoAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await CarregarTudoAsync();
        }

        private async Task CarregarTudoAsync()
        {
            lblStatus.Text = "A carregar dados de manutenção...";
            CarregarFilaOffline();

            var res = await Task.Run(() =>
            {
                var users = SernicUiHelper.ConsultarTabelaSegura(
                    "SELECT id, username, nome, perfil, email, ativo, ultimo_acesso FROM tbl_usuario ORDER BY id",
                    out var errUsers);
                var tabelas = SernicUiHelper.ConsultarTabelaSegura(
                    "SELECT table_name AS tabela, table_type AS tipo FROM information_schema.tables WHERE table_schema = 'sibinac' ORDER BY table_name",
                    out var errTab);
                return (users, errUsers, tabelas, errTab);
            });

            if (IsDisposed) return;
            dgvUtilizadores.DataSource = res.users;
            dgvTabelas.DataSource = res.tabelas;

            var resumo = OfflineQueueService.ObterResumo();
            lblStatus.Text = res.errUsers == null
                ? $"Online • {res.users.Rows.Count} utilizadores • {res.tabelas.Rows.Count} tabelas • {res.errTab ?? "OK"} • {resumo.TotalActivos} item(ns) na fila offline"
                : $"Modo Offline • {resumo.TotalActivos} item(ns) pendente(s) na fila local";
        }

        private void CarregarFilaOffline()
        {
            var dt = new DataTable();
            dt.Columns.Add("OperationId");
            dt.Columns.Add("Tipo");
            dt.Columns.Add("Referencia");
            dt.Columns.Add("Estado");
            dt.Columns.Add("Tentativas");
            dt.Columns.Add("CriadoEm");
            dt.Columns.Add("UltimoErro");

            foreach (var item in OfflineQueueService.ListarTodos())
            {
                dt.Rows.Add(
                    item.OperationId,
                    item.Tipo,
                    item.Referencia,
                    item.Estado,
                    item.Tentativas,
                    item.CriadoEmUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss"),
                    item.UltimoErro ?? string.Empty);
            }
            dgvFilaOffline.DataSource = dt;
        }

        private void btnTestarLigacao_Click(object sender, EventArgs e)
        {
            var ms = SernicUiHelper.MedirLatenciaPostgresMs(out var online);
            if (online)
                MessageBox.Show(this, $"Ligação ao PostgreSQL estabelecida com sucesso!\nLatência: {ms} ms", "SIBINAC — PostgreSQL", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(this, "Não foi possível estabelecer ligação ao servidor PostgreSQL.\nAs operações serão guardadas na fila offline local.", "SIBINAC — PostgreSQL Offline", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnSincronizarFila_Click(object sender, EventArgs e)
        {
            OfflineSyncWorker.DispararAgora();
            lblStatus.Text = "Sincronização da fila offline disparada...";
            CarregarFilaOffline();
        }

        private void btnReagendarItem_Click(object sender, EventArgs e)
        {
            if (dgvFilaOffline.CurrentRow == null) return;
            var opId = Convert.ToString(dgvFilaOffline.CurrentRow.Cells["OperationId"].Value);
            if (string.IsNullOrWhiteSpace(opId)) return;
            OfflineQueueService.ReagendarPendente(opId);
            CarregarFilaOffline();
            OfflineSyncWorker.DispararAgora();
            lblStatus.Text = $"Item {opId} reagendado para envio imediato.";
        }

        private void btnExportarFila_Click(object sender, EventArgs e)
        {
            SernicUiHelper.ExportarGridParaCsv(this, dgvFilaOffline, "fila_offline_sibinac");
        }
    }
}
