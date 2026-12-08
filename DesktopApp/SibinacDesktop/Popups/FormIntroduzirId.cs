using System;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.Modules
{
    public partial class FormIntroduzirId : Form
    {
        public string NumeroRegisto => txtNumeroRegisto.Text.Trim();

        public FormIntroduzirId()
        {
            InitializeComponent();
        }

        public FormIntroduzirId(string numeroInicial) : this()
        {
            if (!string.IsNullOrWhiteSpace(numeroInicial))
                txtNumeroRegisto.Text = numeroInicial;
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNumeroRegisto.Text))
            {
                MessageBox.Show(
                    "Introduza o Número de Registo.",
                    "Introduzir ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtNumeroRegisto.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}