using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Latente.CompararRegisto;
using SibinacDesktop.Forms.Latente.ManutencaoDados;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Latente.PaginaPrincipal
{
    public partial class FormPaginaPrincipalLatente : Form
    {
        private readonly Usuario _utilizador;

        public FormPaginaPrincipalLatente() : this(null) { }

        public FormPaginaPrincipalLatente(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvRecentes);
        }

        private async void FormPaginaPrincipalLatente_Load(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            var offlineBoletins = OfflineQueueService.ListarTodos()
                .Count(x => string.Equals(x.Tipo, BoletimOfflineSync.TipoOperacao, StringComparison.OrdinalIgnoreCase));
            lblKpiOfflineValor.Text = offlineBoletins.ToString();

            var res = await Task.Run(() =>
            {
                var b = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_boletim", out var okB);
                var z = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_zona", out var okZ);
                var dt = SernicUiHelper.ConsultarTabelaSegura(
                    "SELECT * FROM tbl_boletim ORDER BY id DESC LIMIT 40", out _);
                return (okB, b, okZ, z, dt);
            });

            if (IsDisposed) return;
            lblKpiTotalValor.Text = res.okB ? res.b.ToString() : "—";
            lblKpiZonasValor.Text = res.okZ ? res.z.ToString() : "—";
            dgvRecentes.DataSource = res.dt;
        }

        private void btnNovaAquisicao_Click(object sender, EventArgs e)
        {
            var mod = new ModuloSistema("LAT-AQUIS-BOL", "Aquisição de Boletim", "Captura de boletins de latentes.", "\ue896");
            SernicUiHelper.AbrirJanelaFilha(this, new FormSelecaoWorkflow(mod, _utilizador));
        }

        private void btnManutencao_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormManutencaoDadosLatente(_utilizador));
        }

        private void btnComparar_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormCompararRegistoLatente(_utilizador));
        }
    }
}
