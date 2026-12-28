using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SIBINAC.Pericia;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Forms.Pessoa.CompararRegisto;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Pessoa.PaginaPrincipal
{
    public partial class FormPaginaPrincipalPessoa : Form
    {
        private readonly Usuario _utilizador;

        public FormPaginaPrincipalPessoa() : this(null) { }

        public FormPaginaPrincipalPessoa(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            SernicUiHelper.EstilizarGrid(dgvPessoas);
        }

        private async void FormPaginaPrincipalPessoa_Load(object sender, EventArgs e)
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
                var p = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_pessoa", out var okP);
                var a = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_analise_pericia", out var okA);
                var b = SernicUiHelper.ContarSeguro("SELECT COUNT(*) FROM tbl_boletim", out var okB);
                var dt = SernicUiHelper.ConsultarTabelaSegura(
                    "SELECT id, numero_registo, nome_completo, sexo, nascimento, provincia, status, criado_em FROM vw_captura ORDER BY criado_em DESC LIMIT 40",
                    out _);
                return (okP, p, okA, a, okB, b, dt);
            });

            if (IsDisposed) return;
            lblKpiPessoasValor.Text = res.okP ? res.p.ToString() : "—";
            lblKpiAnalisesValor.Text = res.okA ? res.a.ToString() : "—";
            lblKpiBoletinsValor.Text = res.okB ? res.b.ToString() : "—";
            dgvPessoas.DataSource = res.dt;
        }

        private void btnPeritoLatentes_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new PeritoDashboardForm(_utilizador?.NomeExibicao ?? "Perito SIBINAC"));
        }

        private void btnCompararPessoa_Click(object sender, EventArgs e)
        {
            SernicUiHelper.AbrirJanelaFilha(this, new FormCompararRegistoPessoa(_utilizador));
        }
    }
}
