using System;
using System.Drawing;
using System.Windows.Forms;

namespace SibinacDesktop.Controls
{
    public static class EstiloTabela
    {
        public static void Aplicar(DataGridView tabela)
        {
            if (tabela == null) throw new ArgumentNullException(nameof(tabela));

            tabela.BackgroundColor = Paleta.Cartao;
            tabela.BorderStyle = BorderStyle.None;
            tabela.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tabela.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tabela.EnableHeadersVisualStyles = false;
            tabela.GridColor = Paleta.Borda;
            tabela.RowHeadersVisible = false;
            tabela.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            tabela.ColumnHeadersHeight = 38;
            tabela.RowTemplate.Height = 34;

            DataGridViewCellStyle cabecalho = tabela.ColumnHeadersDefaultCellStyle;
            cabecalho.BackColor = Paleta.CastanhoPetroleo;
            cabecalho.ForeColor = Paleta.Dourado;
            cabecalho.SelectionBackColor = Paleta.CastanhoPetroleo;
            cabecalho.SelectionForeColor = Paleta.Dourado;
            cabecalho.Alignment = DataGridViewContentAlignment.MiddleLeft;
            cabecalho.Padding = new Padding(8, 0, 8, 0);

            DataGridViewCellStyle celula = tabela.DefaultCellStyle;
            celula.BackColor = Paleta.Cartao;
            celula.ForeColor = Paleta.Texto;
            celula.SelectionBackColor = Paleta.VermelhoEscuro;
            celula.SelectionForeColor = Color.White;
            celula.Padding = new Padding(6, 4, 6, 4);

            DataGridViewCellStyle linhaAlternada = tabela.AlternatingRowsDefaultCellStyle;
            linhaAlternada.BackColor = Paleta.FundoAvinado;
            linhaAlternada.ForeColor = Paleta.Texto;
            linhaAlternada.SelectionBackColor = Paleta.VermelhoEscuro;
            linhaAlternada.SelectionForeColor = Color.White;
        }
    }
}
