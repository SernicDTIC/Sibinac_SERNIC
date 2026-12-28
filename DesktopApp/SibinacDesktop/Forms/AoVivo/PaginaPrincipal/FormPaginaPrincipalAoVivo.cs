using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo;
using SibinacDesktop.Forms.AoVivo.FaceExpert;
using SibinacDesktop.Forms.AoVivo.MonitorizacaoTempoReal;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.AoVivo.PaginaPrincipal
{
    public partial class FormPaginaPrincipalAoVivo : Form
    {
        private readonly Usuario _utilizador;

        public FormPaginaPrincipalAoVivo() : this(null) { }

        public FormPaginaPrincipalAoVivo(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvAquisicoes);
        }

        private async void FormPaginaPrincipalAoVivo_Load(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await CarregarAsync();
        }

        private async Task CarregarAsync()
        {
            var res = await Task.Run(() =>
            {
                var ms = SernicUiHelper.MedirLatenciaPostgresMs(out var online);
                var aq = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_aquisicao_aovivo", out var okAq);
                var fe = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_face_expert_caso", out var okFe);
                var dt = SernicUiHelper.ConsultarTabelaSegura("SELECT * FROM tbl_aquisicao_aovivo ORDER BY id DESC LIMIT 40", out _);
                return (online, ms, okAq, aq, okFe, fe, dt);
            });

            if (IsDisposed) return;
            lblKpiAquisicoesValor.Text = res.okAq ? res.aq.ToString() : "—";
            lblKpiCasosValor.Text = res.okFe ? res.fe.ToString() : "—";
            lblKpiLatenciaValor.Text = res.online ? $"{res.ms} ms" : "Offline";
            lblKpiLatenciaValor.ForeColor = res.online ? Paleta.Sucesso : Paleta.Aviso;
            dgvAquisicoes.DataSource = res.dt;
        }

        private void btnAbrirAquisicao_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormDashboardAquisicao(_utilizador?.NomeExibicao));
        }

        private void btnAbrirFaceExpert_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormExpert(_utilizador));
        }

        private void btnAbrirMonitorizacao_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormMonitorizacaoTempoReal(_utilizador));
        }
    }
}
