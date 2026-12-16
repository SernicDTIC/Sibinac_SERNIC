using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Main;

public partial class FormPopupConfirmacao : Form
{
    public FormPopupConfirmacao()
        : this("Confirmar fecho", "Deseja fechar esta janela?")
    {
    }

    public FormPopupConfirmacao(string titulo, string mensagem)
    {
        InitializeComponent();
        lblTitulo.Text = titulo;
        lblMensagem.Text = mensagem;
    }
}
