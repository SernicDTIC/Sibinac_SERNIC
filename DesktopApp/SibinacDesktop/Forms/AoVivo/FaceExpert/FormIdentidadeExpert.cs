using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo;

namespace SibinacDesktop.Forms.AoVivo.FaceExpert
{
    public partial class FormIdentidadeExpert : Form
    {
        private readonly RegistoAquisicaoAoVivo _registo;
        private readonly string _nomeFallback;
        private readonly string _codigoFallback;
        private readonly string _estadoFallback;
        private readonly List<Image> _imagensEmUso = new List<Image>();

        private EtapaAquisicao _etapaSelecionada = EtapaAquisicao.FaceFrontal;

        public FormIdentidadeExpert()
            : this(null, "Identidade", "N/D", "Demonstração")
        {
        }

        public FormIdentidadeExpert(RegistoAquisicaoAoVivo registo)
            : this(registo, null, null, null)
        {
        }

        public FormIdentidadeExpert(RegistoAquisicaoAoVivo registo, string nomeFallback, string codigoFallback, string estadoFallback)
        {
            _registo = registo;
            _nomeFallback = nomeFallback ?? "Identidade";
            _codigoFallback = codigoFallback ?? "N/D";
            _estadoFallback = estadoFallback ?? "Demonstração";

            if (_registo != null)
            {
                try
                {
                    AquisicaoStorageService.CarregarImagensRegisto(_registo);
                }
                catch
                {
                }
            }

            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            PreencherDados();
            AtualizarDestaqueSelecionado();

            FormClosed += (s, e) => LiberarImagens();
        }

        private void PreencherDados()
        {
            string nome = ObterNomeExibicao();
            string codigo = _registo?.NumeroRegisto ?? _codigoFallback;
            Text = $"Face Expert — {nome} ({codigo})";
            lblTitulo.Text = nome;

            if (_registo != null)
            {
                string cadastro = string.IsNullOrWhiteSpace(_registo.NumeroCadastro) ? "N/D" : _registo.NumeroCadastro;
                lblSubtitulo.Text = $"Nº Registo: {_registo.NumeroRegisto}   |   Nº Cadastro: {cadastro}   |   Unidade: {_registo.NomeUnidade}";

                bool sincronizado = string.Equals(_registo.EstadoSincronizacao, "SincronizadoCentral", StringComparison.OrdinalIgnoreCase);
                lblBadgeEstado.Text = sincronizado ? "Sincronizado Central" : "Pendente Sync (Local)";
                lblBadgeEstado.BackColor = sincronizado ? Paleta.Sucesso : Paleta.Vermelho;

                btnImprimirBoletim.Enabled = true;

                txtNomeCompleto.Text = ValorOuTraco(_registo.NomeCompleto);
                txtNumeroBI.Text = ValorOuTraco(_registo.NumeroBI);
                txtNomePai.Text = ValorOuTraco(_registo.NomePai);
                txtNomeMae.Text = ValorOuTraco(_registo.NomeMae);
                txtDataNascimento.Text = ValorOuTraco(_registo.DataNascimento);
                txtSexo.Text = ValorOuTraco(_registo.Sexo);
                txtEstadoCivil.Text = ValorOuTraco(_registo.EstadoCivil);
                txtNacionalidade.Text = ValorOuTraco(_registo.Nacionalidade);
                txtNaturalDe.Text = ValorOuTraco(_registo.NaturalDe);
                txtProvincia.Text = ValorOuTraco(_registo.Provincia);
                txtDistrito.Text = ValorOuTraco(_registo.Distrito);
                txtPostoAdmin.Text = ValorOuTraco(_registo.PostoAdministrativo);
                txtLocalidade.Text = ValorOuTraco(_registo.Localidade);
                txtResidencia.Text = ValorOuTraco(_registo.Residencia);
                txtLocalTrabalho.Text = ValorOuTraco(_registo.LocalTrabalho);
                txtEnderecoTrabalho.Text = ValorOuTraco(_registo.EnderecoLocalTrabalho);
                txtMotivo.Text = ValorOuTraco(_registo.MotivoBoletim);
                txtEntidade.Text = ValorOuTraco(_registo.EntidadeIdentificadora);
                txtDataIdentificacao.Text = ValorOuTraco(_registo.DataIdentificacao);
                txtAgente.Text = ValorOuTraco(_registo.Agente);
                txtNivelOrganico.Text = EtapasCatalogo.ObterNomeNivel(_registo.NivelOrganico);
                txtUnidade.Text = ValorOuTraco(_registo.NomeUnidade);
                txtNumeroRegisto.Text = ValorOuTraco(_registo.NumeroRegisto);
                txtNumeroCadastro.Text = ValorOuTraco(_registo.NumeroCadastro);
                txtDataCaptura.Text = _registo.CriadoEm.ToString("dd/MM/yyyy HH:mm");
                txtEstadoSync.Text = ValorOuTraco(_registo.EstadoSincronizacao);
            }
            else
            {
                lblSubtitulo.Text = $"Código: {_codigoFallback}   |   Registo ilustrativo (sem ficha biométrica persistida)";
                lblBadgeEstado.Text = "Demonstração";
                lblBadgeEstado.BackColor = Paleta.Dourado;
                btnImprimirBoletim.Enabled = false;

                txtNomeCompleto.Text = _nomeFallback;
                txtNumeroRegisto.Text = _codigoFallback;
                txtEstadoSync.Text = _estadoFallback;
            }

            CarregarCartaoFacial(EtapaAquisicao.FaceFrontal, picFaceFrontal, lblMetaFrontal);
            CarregarCartaoFacial(EtapaAquisicao.FaceLateralEsquerda, picFaceLateralEsq, lblMetaLateralEsq);
            CarregarCartaoFacial(EtapaAquisicao.FaceLateralDireita, picFaceLateralDir, lblMetaLateralDir);
        }

        private void CarregarCartaoFacial(EtapaAquisicao etapa, PictureBox pic, Label lblMeta)
        {
            ImagemBiometricaCapturada cap = null;
            if (_registo != null && _registo.Capturas != null)
            {
                _registo.Capturas.TryGetValue(etapa, out cap);
            }

            bool temFoto = cap?.PngBytes != null && cap.PngBytes.Length > 0;
            if (temFoto)
            {
                Image img = BytesParaImagem(cap.PngBytes);
                if (img != null)
                {
                    _imagensEmUso.Add(img);
                    pic.Image = img;
                }

                string origem = string.IsNullOrWhiteSpace(cap.Origem) ? "—" : cap.Origem;
                lblMeta.Text = $"Qualidade: {cap.Qualidade}%  •  {(cap.EncaixeValido ? "Íntegra" : "Verificar")}\r\nOrigem: {origem}";
                lblMeta.ForeColor = Paleta.TextoSuave;
            }
            else
            {
                pic.Image = null;
                pic.Paint -= PicSemFoto_Paint;
                pic.Paint += PicSemFoto_Paint;
                lblMeta.Text = "Não disponível\r\nOrigem: —";
                lblMeta.ForeColor = Paleta.Vermelho;
            }
        }

        private void PicSemFoto_Paint(object sender, PaintEventArgs e)
        {
            if (sender is PictureBox pic && pic.Image == null)
            {
                using var f = new Font("Segoe UI", 9F, FontStyle.Regular);
                using var b = new SolidBrush(Paleta.TextoSuave);
                var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("Sem foto capturada", f, b, pic.ClientRectangle, sf);
            }
        }

        private void LiberarImagens()
        {
            foreach (var img in _imagensEmUso)
            {
                try { img?.Dispose(); } catch { }
            }
            _imagensEmUso.Clear();
        }

        private void AtualizarDestaqueSelecionado()
        {
            pnlCardFrontal.BackColor = _etapaSelecionada == EtapaAquisicao.FaceFrontal
                ? Color.FromArgb(245, 229, 210)
                : Paleta.FundoApp;
            pnlCardLateralEsq.BackColor = _etapaSelecionada == EtapaAquisicao.FaceLateralEsquerda
                ? Color.FromArgb(245, 229, 210)
                : Paleta.FundoApp;
            pnlCardLateralDir.BackColor = _etapaSelecionada == EtapaAquisicao.FaceLateralDireita
                ? Color.FromArgb(245, 229, 210)
                : Paleta.FundoApp;
        }

        private void CardFrontal_Click(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceFrontal;
            AtualizarDestaqueSelecionado();
        }

        private void CardFrontal_DoubleClick(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceFrontal;
            AtualizarDestaqueSelecionado();
            AmpliarFoto(_etapaSelecionada);
        }

        private void CardLateralEsq_Click(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceLateralEsquerda;
            AtualizarDestaqueSelecionado();
        }

        private void CardLateralEsq_DoubleClick(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceLateralEsquerda;
            AtualizarDestaqueSelecionado();
            AmpliarFoto(_etapaSelecionada);
        }

        private void CardLateralDir_Click(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceLateralDireita;
            AtualizarDestaqueSelecionado();
        }

        private void CardLateralDir_DoubleClick(object sender, EventArgs e)
        {
            _etapaSelecionada = EtapaAquisicao.FaceLateralDireita;
            AtualizarDestaqueSelecionado();
            AmpliarFoto(_etapaSelecionada);
        }

        private void btnImprimirBoletim_Click(object sender, EventArgs e)
        {
            if (_registo == null)
            {
                MessageBox.Show("Esta identidade é apenas de demonstração e não possui boletim completo gravado.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            BoletimImpressaoService.VisualizarEImprimirFrenteVerso(_registo, this);
        }

        private void btnAmpliarFoto_Click(object sender, EventArgs e)
        {
            AmpliarFoto(_etapaSelecionada);
        }

        private void btnEditorFacial_Click(object sender, EventArgs e)
        {
            if (_registo == null || !_registo.Capturas.TryGetValue(_etapaSelecionada, out var cap) || cap?.PngBytes == null || cap.PngBytes.Length == 0)
            {
                MessageBox.Show("Não existe imagem facial capturada para a vista selecionada.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string titulo = EtapasCatalogo.ObterTitulo(_etapaSelecionada);
            using var editor = new FormEditorImagemBiometrica(cap.PngBytes, false, $"{_registo.NumeroRegisto} — {titulo}");
            editor.ShowDialog(this);
        }

        private void AmpliarFoto(EtapaAquisicao etapa)
        {
            if (_registo == null || !_registo.Capturas.TryGetValue(etapa, out var cap) || cap?.PngBytes == null || cap.PngBytes.Length == 0)
            {
                MessageBox.Show("Não existe imagem facial disponível para ampliar.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var img = BytesParaImagem(cap.PngBytes);
            if (img == null) return;

            using var dlg = new Form
            {
                Text = $"{ObterNomeExibicao()} — {EtapasCatalogo.ObterTitulo(etapa)}",
                Size = new Size(760, 620),
                StartPosition = FormStartPosition.CenterParent,
                BackColor = Color.FromArgb(26, 20, 16)
            };

            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                Image = img,
                SizeMode = PictureBoxSizeMode.Zoom,
                Padding = new Padding(12)
            };
            dlg.Controls.Add(pic);
            dlg.ShowDialog(this);
        }

        private void btnExportarFotos_Click(object sender, EventArgs e)
        {
            if (_registo == null)
            {
                MessageBox.Show("Não existem fotos faciais reais para exportar.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var etapasFaciais = new[]
            {
                (EtapaAquisicao.FaceFrontal, "frontal"),
                (EtapaAquisicao.FaceLateralEsquerda, "lateral_esquerda"),
                (EtapaAquisicao.FaceLateralDireita, "lateral_direita")
            };

            int disponiveis = 0;
            foreach (var (etapa, _) in etapasFaciais)
            {
                if (_registo.Capturas.TryGetValue(etapa, out var c) && c?.PngBytes?.Length > 0)
                    disponiveis++;
            }

            if (disponiveis == 0)
            {
                MessageBox.Show("Este registo não possui fotos faciais para exportar.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var fbd = new FolderBrowserDialog
            {
                Description = "Selecione a pasta para guardar as fotos faciais"
            };
            if (fbd.ShowDialog(this) != DialogResult.OK) return;

            string baseNome = SanitizeFileName(_registo.NumeroRegisto);
            int exportadas = 0;
            foreach (var (etapa, sufixo) in etapasFaciais)
            {
                if (_registo.Capturas.TryGetValue(etapa, out var cap) && cap?.PngBytes?.Length > 0)
                {
                    string destino = Path.Combine(fbd.SelectedPath, $"{baseNome}_{sufixo}.png");
                    File.WriteAllBytes(destino, cap.PngBytes);
                    exportadas++;
                }
            }

            MessageBox.Show($"{exportadas} foto(s) facial(is) exportada(s) com sucesso.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCopiarDados_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();
            if (_registo != null)
            {
                sb.AppendLine($"Nome Completo: {_registo.NomeCompleto}");
                sb.AppendLine($"Nº Registo: {_registo.NumeroRegisto}");
                sb.AppendLine($"Nº Cadastro: {_registo.NumeroCadastro}");
                sb.AppendLine($"Nº BI: {_registo.NumeroBI}");
                sb.AppendLine($"Sexo: {_registo.Sexo} | Estado Civil: {_registo.EstadoCivil}");
                sb.AppendLine($"Data de Nascimento: {_registo.DataNascimento}");
                sb.AppendLine($"Nacionalidade: {_registo.Nacionalidade} | Natural de: {_registo.NaturalDe}");
                sb.AppendLine($"Pai: {_registo.NomePai} | Mãe: {_registo.NomeMae}");
                sb.AppendLine($"Província: {_registo.Provincia} | Distrito: {_registo.Distrito}");
                sb.AppendLine($"Posto Admin.: {_registo.PostoAdministrativo} | Localidade: {_registo.Localidade}");
                sb.AppendLine($"Residência: {_registo.Residencia}");
                sb.AppendLine($"Local de Trabalho: {_registo.LocalTrabalho}");
                sb.AppendLine($"Motivo: {_registo.MotivoBoletim}");
                sb.AppendLine($"Unidade: {_registo.NomeUnidade} | Agente: {_registo.Agente}");
            }
            else
            {
                sb.AppendLine($"Nome: {_nomeFallback}");
                sb.AppendLine($"Código: {_codigoFallback}");
                sb.AppendLine($"Estado: {_estadoFallback}");
            }

            Clipboard.SetText(sb.ToString().TrimEnd());
            MessageBox.Show("Dados biográficos copiados para a área de transferência.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private string ObterNomeExibicao()
        {
            if (_registo != null && !string.IsNullOrWhiteSpace(_registo.NomeCompleto))
                return _registo.NomeCompleto;
            return _nomeFallback;
        }

        private static string ValorOuTraco(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? "—" : valor;
        }

        private static Image BytesParaImagem(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0) return null;
            try
            {
                using var ms = new MemoryStream(bytes);
                using var tmp = Image.FromStream(ms);
                return new Bitmap(tmp);
            }
            catch
            {
                return null;
            }
        }

        private static string SanitizeFileName(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return "identidade";
            foreach (char c in Path.GetInvalidFileNameChars())
                nome = nome.Replace(c, '_');
            return nome;
        }
    }
}
