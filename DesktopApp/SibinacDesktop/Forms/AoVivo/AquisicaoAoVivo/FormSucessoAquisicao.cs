using System;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormSucessoAquisicao : Form
    {
        private readonly RegistoAquisicaoAoVivo _registo;
        public bool DesejaNovaAquisicao { get; private set; }

        public FormSucessoAquisicao()
        {
            InitializeComponent();
        }

        public FormSucessoAquisicao(RegistoAquisicaoAoVivo registo)
        {
            _registo = registo;
            InitializeComponent();
            if (_registo != null)
            {
                string estado = _registo.EstadoSincronizacao == "SincronizadoCentral"
                    ? "Sincronizado com o servidor central"
                    : "Guardado localmente (modo offline — pendente de sincronização)";

                string hashCurto = string.IsNullOrEmpty(_registo.HashIntegridadeGeral)
                    ? "—"
                    : _registo.HashIntegridadeGeral.Substring(0, Math.Min(28, _registo.HashIntegridadeGeral.Length)) + "...";

                lblResumo.Text =
                    $"Nº de Registo: {_registo.NumeroRegisto}\n" +
                    $"Nome: {_registo.NomeCompleto}\n" +
                    $"Unidade: {_registo.NomeUnidade}\n" +
                    $"Estado: {estado}\n" +
                    $"SHA-256: {hashCurto}";
            }
        }

        private void btnNovaAquisicao_Click(object sender, EventArgs e)
        {
            DesejaNovaAquisicao = true;
            DialogResult = DialogResult.Retry;
            Close();
        }

        private void btnImprimirBoletim_Click(object sender, EventArgs e)
        {
            BoletimImpressaoService.VisualizarEImprimirFrenteVerso(_registo, this);
        }
    }
}
