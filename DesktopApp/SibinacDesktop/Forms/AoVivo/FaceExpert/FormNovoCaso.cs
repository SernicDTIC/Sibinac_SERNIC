using System;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.AoVivo.FaceExpert;

public partial class FormNovoCaso : Form
{
    internal CasoFaceExpert CasoCriado { get; private set; }

    public FormNovoCaso()
    {
        InitializeComponent();
        EstiloSibinac.AplicarBase(this);
    }

    private void BtnCriar_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtCodigo.Text) || string.IsNullOrWhiteSpace(txtResponsavel.Text))
        {
            lblErro.Text = "Preencha o código e o responsável.";
            return;
        }

        CasoCriado = new CasoFaceExpert
        {
            Codigo = txtCodigo.Text.Trim(),
            Tipo = cmbTipo.SelectedItem.ToString(),
            Estado = "Pendente",
            Prioridade = cmbPrioridade.SelectedItem.ToString(),
            Responsavel = txtResponsavel.Text.Trim(),
            Origem = cmbOrigem.SelectedItem.ToString(),
            CriadoEm = DateTime.Now,
            Identidades = 0
        };
        DialogResult = DialogResult.OK;
        Close();
    }

}
