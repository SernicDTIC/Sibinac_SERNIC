using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Latente.CompararRegisto
{
    public partial class FormCompararRegistoLatente : Form
    {
        private readonly Usuario _utilizador;

        public FormCompararRegistoLatente() : this(null) { }

        public FormCompararRegistoLatente(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
        }

        private void btnCarregarA_Click(object sender, EventArgs e) => CarregarImagem(picLadoA, "Selecionar Impressão A");
        private void btnCarregarB_Click(object sender, EventArgs e) => CarregarImagem(picLadoB, "Selecionar Impressão B");

        private void CarregarImagem(PictureBox destino, string titulo)
        {
            using (var ofd = new OpenFileDialog
            {
                Title = titulo,
                Filter = "Imagens (*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff)|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.tiff"
            })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read, FileShare.Read))
                    using (var img = Image.FromStream(fs))
                    {
                        var antiga = destino.Image;
                        destino.Image = new Bitmap(img);
                        antiga?.Dispose();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Não foi possível carregar a imagem:\n{ex.Message}", "SIBINAC — Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void trkScore_Scroll(object sender, EventArgs e)
        {
            lblScoreValor.Text = $"{trkScore.Value}%";
        }

        private void btnPositivo_Click(object sender, EventArgs e) => RegistarParecer("Positivo (Coincidência)");
        private void btnInconclusivo_Click(object sender, EventArgs e) => RegistarParecer("Inconclusivo");
        private void btnNegativo_Click(object sender, EventArgs e) => RegistarParecer("Negativo (Exclusão)");

        private void RegistarParecer(string decisao)
        {
            var perito = _utilizador?.NomeExibicao ?? "Operador";
            MessageBox.Show(
                this,
                $"Parecer registado localmente:\n\n• Resultado: {decisao}\n• Semelhança: {trkScore.Value}%\n• Perito: {perito}\n• Notas: {txtObservacoes.Text}",
                "SIBINAC — Comparação Latente",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
