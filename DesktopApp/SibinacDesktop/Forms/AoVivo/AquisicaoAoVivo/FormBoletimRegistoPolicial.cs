using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormBoletimRegistoPolicial : Form
    {
        private readonly RegistoAquisicaoAoVivo _registo;

        public FormBoletimRegistoPolicial()
        {
            InitializeComponent();
        }

        public FormBoletimRegistoPolicial(RegistoAquisicaoAoVivo registo)
        {
            _registo = registo ?? throw new ArgumentNullException(nameof(registo));
            InitializeComponent();
            PreencherBoletim();
        }

        private void PreencherBoletim()
        {
            if (_registo == null) return;
            AquisicaoStorageService.CarregarImagensRegisto(_registo);

            lblNumCadastro.Text = $"Nº DE CADASTRO: {_registo.NumeroCadastro}";
            lblNumRegisto.Text = $"Nº DE REGISTO: {_registo.NumeroRegisto}";

            lblNomeCompleto.Text = $"Nome Completo: {_registo.NomeCompleto}";
            lblPai.Text = $"Filho de: {_registo.NomePai}";
            lblMae.Text = $"e de: {_registo.NomeMae}";
            lblDataNasc.Text = $"Data de nasc.: {_registo.DataNascimento}";
            lblNacionalidade.Text = $"Nacionalidade: {_registo.Nacionalidade}";
            lblNaturalDe.Text = $"Natural de: {_registo.NaturalDe}";
            lblProvincia.Text = $"Província de: {_registo.Provincia}";
            lblDistrito.Text = $"Distrito: {_registo.Distrito}";
            lblPostoAdmin.Text = $"Posto Admin.: {_registo.PostoAdministrativo}";
            lblLocalidade.Text = $"Localidade: {_registo.Localidade}";
            lblBI.Text = $"B.I. Nº: {_registo.NumeroBI}";
            lblSexo.Text = $"Sexo: {_registo.Sexo}";
            lblResidencia.Text = $"Residência: {_registo.Residencia}";
            lblEstadoCivil.Text = $"Estado Civil: {_registo.EstadoCivil}";
            lblLocalTrabalho.Text = $"Local de trabalho: {_registo.LocalTrabalho}";
            lblDataIdentificacao.Text = $"Data de Identificação: {_registo.DataIdentificacao}";
            lblEntidade.Text = $"Entidade Identificadora: {_registo.EntidadeIdentificadora}";
            lblEnderecoTrabalho.Text = $"Endereço do Local de Trabalho: {_registo.EnderecoLocalTrabalho}";
            lblMotivo.Text = $"Motivo pelo qual se preenche o boletim: {_registo.MotivoBoletim}";

            string agente = string.IsNullOrWhiteSpace(_registo.Agente) ? "—" : _registo.Agente;
            lblRodapePalmar.Text = $"Registo: {_registo.NumeroRegisto}  |  Nome: {_registo.NomeCompleto}  |  Agente: {agente}";

            CarregarFoto(picFaceFrontal, EtapaAquisicao.FaceFrontal);
            CarregarFoto(picFaceLateralEsq, EtapaAquisicao.FaceLateralEsquerda);
            CarregarFoto(picFaceLateralDir, EtapaAquisicao.FaceLateralDireita);
            CarregarMaoEmCincoSlots(EtapaAquisicao.MaoDireitaRoladas, picDir1, picDir2, picDir3, picDir4, picDir5);
            CarregarMaoEmCincoSlots(EtapaAquisicao.MaoEsquerdaRoladas, picEsq1, picEsq2, picEsq3, picEsq4, picEsq5);
            CarregarFoto(pic4DedosEsq, EtapaAquisicao.QuatroDedosEsquerda);
            CarregarFoto(picDoisPolegares, EtapaAquisicao.DoisPolegares);
            CarregarFoto(pic4DedosDir, EtapaAquisicao.QuatroDedosDireita);
            CarregarFoto(picPalmaDireita, EtapaAquisicao.PalmaDireita);
            CarregarFoto(picLateralPalmaDireita, EtapaAquisicao.LateralPalmaDireita);
            CarregarFoto(picLateralPalmaEsquerda, EtapaAquisicao.LateralPalmaEsquerda);
            CarregarFoto(picPalmaEsquerda, EtapaAquisicao.PalmaEsquerda);
        }

        private void CarregarFoto(PictureBox pic, EtapaAquisicao etapa)
        {
            if (!_registo.Capturas.TryGetValue(etapa, out var cap) || cap?.PngBytes == null) return;
            pic.Image?.Dispose();
            pic.Image = ImagemProcessamentoService.DeBytes(cap.PngBytes);
        }

        private void CarregarMaoEmCincoSlots(EtapaAquisicao etapa, params PictureBox[] slots)
        {
            if (slots == null || slots.Length == 0) return;

            foreach (var slot in slots)
            {
                slot.Image?.Dispose();
                slot.Image = null;
            }

            if (!_registo.Capturas.TryGetValue(etapa, out var cap) || cap?.PngBytes == null) return;

            using (var origem = ImagemProcessamentoService.DeBytes(cap.PngBytes))
            {
                if (origem == null || origem.Width <= 0 || origem.Height <= 0) return;

                int total = slots.Length;
                for (int i = 0; i < total; i++)
                {
                    int x1 = (int)Math.Round(i * (origem.Width / (double)total));
                    int x2 = (int)Math.Round((i + 1) * (origem.Width / (double)total));
                    int largura = Math.Max(1, x2 - x1);
                    var srcRect = new Rectangle(x1, 0, largura, origem.Height);

                    var fatia = new Bitmap(largura, origem.Height);
                    using (var g = Graphics.FromImage(fatia))
                    {
                        g.Clear(Color.White);
                        g.DrawImage(origem, new Rectangle(0, 0, largura, origem.Height), srcRect, GraphicsUnit.Pixel);
                    }
                    slots[i].Image = fatia;
                }
            }
        }

        private void CampoDemografico_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Label lbl) || lbl.Width <= 0 || lbl.Height <= 0) return;

            var g = e.Graphics;
            using (var fundo = new SolidBrush(lbl.BackColor))
                g.FillRectangle(fundo, lbl.ClientRectangle);

            string texto = lbl.Text ?? string.Empty;
            int idx = texto.IndexOf(':');
            string rotulo = idx >= 0 ? texto.Substring(0, idx + 1) : texto;
            string valor = idx >= 0 ? texto.Substring(idx + 1).Trim() : string.Empty;

            if (valor.Length > 0 && valor.Trim('_').Length == 0)
                valor = string.Empty;

            var flags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
            Size tamRotulo = TextRenderer.MeasureText(g, rotulo, lbl.Font, new Size(lbl.Width, lbl.Height), flags);

            int textY = Math.Max(0, lbl.Height - tamRotulo.Height - 4);
            var rectRotulo = new Rectangle(0, textY, Math.Min(tamRotulo.Width, lbl.Width), tamRotulo.Height);
            TextRenderer.DrawText(g, rotulo, lbl.Font, rectRotulo, lbl.ForeColor, flags);

            int lineX1 = Math.Min(lbl.Width - 2, tamRotulo.Width + 4);
            int lineX2 = lbl.Width - 2;
            int lineY = lbl.Height - 3;

            if (lineX2 > lineX1)
            {
                if (!string.IsNullOrEmpty(valor))
                {
                    var rectValor = new Rectangle(lineX1 + 2, textY, Math.Max(1, lineX2 - lineX1 - 2), tamRotulo.Height);
                    TextRenderer.DrawText(g, valor, lbl.Font, rectValor, lbl.ForeColor,
                        TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                }

                using (var penLinha = new Pen(Color.FromArgb(80, 70, 62), 1f))
                    g.DrawLine(penLinha, lineX1, lineY, lineX2, lineY);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            ImprimirFrenteVersoDoDesigner();
        }

        public void ImprimirFrenteVersoDoDesigner()
        {
            int pagina = 0;
            var doc = new PrintDocument();
            doc.DocumentName = "Boletim_MODELO_BIP_" + (_registo?.NumeroRegisto ?? "SERNIC");
            if (doc.PrinterSettings.CanDuplex)
                doc.PrinterSettings.Duplex = Duplex.Vertical;

            doc.DefaultPageSettings.Margins = new Margins(24, 24, 20, 20);
            doc.BeginPrint += (s, e) => pagina = 0;
            doc.PrintPage += (s, e) =>
            {
                Panel alvo = (pagina == 0) ? pnlPaginaFrente : pnlPaginaVerso;
                using (var bmp = new Bitmap(alvo.Width, alvo.Height))
                {
                    alvo.DrawToBitmap(bmp, new Rectangle(0, 0, alvo.Width, alvo.Height));
                    float escala = Math.Min((float)e.MarginBounds.Width / bmp.Width,
                                            (float)e.MarginBounds.Height / bmp.Height);
                    int w = (int)(bmp.Width * escala);
                    int h = (int)(bmp.Height * escala);
                    int x = e.MarginBounds.Left + (e.MarginBounds.Width - w) / 2;
                    int y = e.MarginBounds.Top + (e.MarginBounds.Height - h) / 2;
                    e.Graphics.DrawImage(bmp, x, y, w, h);
                }

                if (pagina == 0)
                {
                    pagina = 1;
                    e.HasMorePages = true;
                }
                else
                {
                    e.HasMorePages = false;
                }
            };

            using (var preview = new PrintPreviewDialog { Document = doc, Width = 960, Height = 720, Text = "Pré-visualização — Boletim de Registo Policial (Frente e Verso)" })
            {
                preview.ShowDialog(this);
            }
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
