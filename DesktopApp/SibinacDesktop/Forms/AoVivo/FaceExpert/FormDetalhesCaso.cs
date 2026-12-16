using System;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.AoVivo.FaceExpert;

public sealed partial class FormDetalhesCaso : Form
{
    private object _caso;

    public FormDetalhesCaso()
        : this(null)
    {
    }

    public FormDetalhesCaso(object caso)
    {
        _caso = caso;
        InitializeComponent();
        EstiloSibinac.AplicarBase(this);
        PreencherDetalhes();
    }

    private void PreencherDetalhes()
    {
        string[] valores =
        {
            Ler(_caso, "Codigo"),
            Ler(_caso, "Tipo"),
            Ler(_caso, "Estado"),
            Ler(_caso, "Prioridade"),
            Ler(_caso, "Responsavel"),
            Ler(_caso, "Origem"),
            Ler(_caso, "CriadoEm")
        };

        lblValorCodigo.Text = valores[0];
        lblValorTipo.Text = valores[1];
        lblValorEstado.Text = valores[2];
        lblValorPrioridade.Text = valores[3];
        lblValorResponsavel.Text = valores[4];
        lblValorOrigem.Text = valores[5];
        lblValorCriadoEm.Text = valores[6];
    }

    private static string Ler(object objeto, string propriedade)
    {
        object valor = objeto?.GetType().GetProperty(propriedade)?.GetValue(objeto, null);
        if (propriedade == "CriadoEm" && valor is DateTime data)
        {
            return data.ToString("dd/MM/yyyy HH:mm");
        }
        return valor?.ToString() ?? "—";
    }
}
