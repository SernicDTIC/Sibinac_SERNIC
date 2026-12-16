using System;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SIBINAC.Pericia
{
    public partial class ParametrosPesquisaForm : Form
    {
        public int LimiarScore { get; private set; } = 1200;
        public int RotacaoMaximaGraus { get; private set; } = 30;
        public int MaxCandidatos { get; private set; } = 20;
        public string ModoPesquisa { get; private set; } = "1:N Tenprint / Latent";

        public ParametrosPesquisaForm()
        {
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
        }

        private void ParametrosPesquisaForm_Load(object sender, EventArgs e)
        {
            numScore.Value = LimiarScore;
            numRotacao.Value = RotacaoMaximaGraus;
            numMaxCandidatos.Value = MaxCandidatos;
            cmbModoPesquisa.SelectedItem = ModoPesquisa;
            if (cmbModoPesquisa.SelectedIndex < 0) cmbModoPesquisa.SelectedIndex = 0;
        }

        private void btnAplicar_Click(object sender, EventArgs e)
        {
            LimiarScore = (int)numScore.Value;
            RotacaoMaximaGraus = (int)numRotacao.Value;
            MaxCandidatos = (int)numMaxCandidatos.Value;
            ModoPesquisa = cmbModoPesquisa.SelectedItem?.ToString() ?? "1:N Tenprint / Latent";
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
