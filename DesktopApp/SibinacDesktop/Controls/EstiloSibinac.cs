using System;
using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Controls;

public static class EstiloSibinac
{
    public static void AplicarBase(Form formulario)
    {
        if (formulario == null) return;

        formulario.BackColor = Paleta.FundoAvinado;
        formulario.Font = new Font("Segoe UI", 9f);
        AplicarControles(formulario);
    }

    private static void AplicarControles(Control raiz)
    {
        foreach (Control controlo in raiz.Controls)
        {
            if (controlo is Button botao && botao.BackColor == SystemColors.Control)
            {
                botao.FlatStyle = FlatStyle.Flat;
                botao.FlatAppearance.BorderSize = 0;
                botao.Cursor = Cursors.Hand;
                botao.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

                string texto = (botao.Text ?? "").ToLowerInvariant();
                if (texto.Contains("cancel") || texto.Contains("fechar") || texto.Contains("voltar"))
                {
                    botao.BackColor = Paleta.Cartao;
                    botao.ForeColor = Paleta.Texto;
                    botao.FlatAppearance.BorderSize = 1;
                    botao.FlatAppearance.BorderColor = Paleta.Borda;
                }
                else if (texto.Contains("rejeit") || texto.Contains("sair") || texto.Contains("elimin"))
                {
                    botao.BackColor = Paleta.Perigo;
                    botao.ForeColor = Color.White;
                }
                else
                {
                    botao.BackColor = Paleta.Vermelho;
                    botao.ForeColor = Color.White;
                }
            }
            else if (controlo is TextBox caixa && caixa.BackColor == SystemColors.Window)
            {
                caixa.BackColor = Paleta.Cartao;
                caixa.ForeColor = Paleta.Texto;
                caixa.BorderStyle = BorderStyle.FixedSingle;
            }
            else if (controlo is ComboBox combo && combo.BackColor == SystemColors.Window)
            {
                combo.BackColor = Paleta.Cartao;
                combo.ForeColor = Paleta.Texto;
                combo.FlatStyle = FlatStyle.Flat;
            }
            else if (controlo is Label etiqueta && etiqueta.ForeColor == SystemColors.ControlText)
            {
                etiqueta.ForeColor = Paleta.Texto;
            }
            else if (controlo is GroupBox grupo)
            {
                grupo.ForeColor = Paleta.Texto;
                grupo.BackColor = Paleta.Cartao;
            }
            else if (controlo is DataGridView tabela)
            {
                tabela.BackgroundColor = Paleta.Cartao;
                tabela.GridColor = Paleta.Borda;
                tabela.EnableHeadersVisualStyles = false;
                tabela.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
                tabela.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
                tabela.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                tabela.DefaultCellStyle.ForeColor = Paleta.Texto;
                tabela.DefaultCellStyle.SelectionBackColor = Paleta.VermelhoEscuro;
                tabela.DefaultCellStyle.SelectionForeColor = Color.White;
                tabela.AlternatingRowsDefaultCellStyle.BackColor = Paleta.FundoAvinado;
            }
            else if (controlo is TabControl abas)
            {
                abas.BackColor = Paleta.FundoAvinado;
                abas.ForeColor = Paleta.Texto;
            }

            if (controlo.HasChildren)
                AplicarControles(controlo);
        }
    }
}
