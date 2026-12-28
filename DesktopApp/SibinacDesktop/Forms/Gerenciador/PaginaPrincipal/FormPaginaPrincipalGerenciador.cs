using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Gerenciador.ManutencaoDados;
using SibinacDesktop.Forms.Gerenciador.PreferenciasUsuario;
using SibinacDesktop.Forms.Gerenciador.VisualizadorCentral;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Gerenciador.PaginaPrincipal
{
    public partial class FormPaginaPrincipalGerenciador : Form
    {
        private readonly Usuario _utilizador;

        public FormPaginaPrincipalGerenciador() : this(null) { }

        public FormPaginaPrincipalGerenciador(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvAuditoria);
            if (_utilizador != null)
                lblSubtitulo.Text = $"Visão geral executiva • Operador: {_utilizador.NomeExibicao} ({_utilizador.Perfil})";
        }

        private async void FormPaginaPrincipalGerenciador_Load(object sender, EventArgs e)
        {
            await AtualizarPainelAsync();
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            await AtualizarPainelAsync();
        }

        private void btnSincronizar_Click(object sender, EventArgs e)
        {
            OfflineSyncWorker.DispararAgora();
            MessageBox.Show(this, "Sincronização da fila offline iniciada em segundo plano.", "SIBINAC — Gerenciador", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async Task AtualizarPainelAsync()
        {
            var resumoFila = OfflineQueueService.ObterResumo();
            lblKpiFilaValor.Text = resumoFila.TotalActivos.ToString();

            var resultado = await Task.Run(() =>
            {
                var u = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_usuario", out var okU);
                var b = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_boletim", out var okB);
                var s = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_sessao", out var okS);
                var dt = SernicUiHelper.ConsultarTabelaSegura(
                    "SELECT id, username, acao, detalhe, criado_em FROM tbl_auditoria ORDER BY criado_em DESC LIMIT 50",
                    out var erro);
                return (online: okU || okB || okS, u, b, s, dt, erro);
            });

            if (IsDisposed) return;

            if (resultado.online)
            {
                lblEstadoRede.BackColor = Paleta.Sucesso;
                lblEstadoRede.Text = "● PostgreSQL Online";
                lblKpiUtilizadoresValor.Text = resultado.u.ToString();
                lblKpiBoletinsValor.Text = resultado.b.ToString();
                lblKpiSessoesValor.Text = resultado.s.ToString();
            }
            else
            {
                lblEstadoRede.BackColor = Paleta.Aviso;
                lblEstadoRede.Text = "● Modo Offline";
                lblKpiUtilizadoresValor.Text = "—";
                lblKpiBoletinsValor.Text = "—";
                lblKpiSessoesValor.Text = "—";
            }

            dgvAuditoria.DataSource = resultado.dt;
        }

        private void btnAbrirManutencao_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormManutencaoDadosGerenciador(_utilizador));
        }

        private void btnAbrirVisualizador_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormVisualizadorCentral(_utilizador));
        }

        private void btnAbrirPreferencias_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormPreferenciasUsuario(_utilizador));
        }
    }
}
