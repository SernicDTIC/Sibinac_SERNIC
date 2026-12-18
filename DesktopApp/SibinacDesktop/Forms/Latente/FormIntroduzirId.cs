using System;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Latente
{
    public partial class FormIntroduzirId : Form
    {
        public string NumeroRegisto => txtNumeroRegisto.Text.Trim();

        public FormIntroduzirId()
        {
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
        }

        public FormIntroduzirId(string numeroInicial) : this()
        {
            if (!string.IsNullOrWhiteSpace(numeroInicial))
                txtNumeroRegisto.Text = numeroInicial;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            BeginInvoke(new Action(() =>
            {
                txtNumeroRegisto.SelectionStart = txtNumeroRegisto.TextLength;
                txtNumeroRegisto.SelectionLength = 0;
                txtNumeroRegisto.BackColor = System.Drawing.Color.White;
            }));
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