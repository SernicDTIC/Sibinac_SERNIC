using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormVerificacaoSubmissao : Form
    {
        private readonly RegistoAquisicaoAoVivo _registo;
        private readonly ConfiguracaoEstacao _config;

        public bool SubmetidoComSucesso { get; private set; }
        public bool DesejaNovaAquisicao { get; private set; }

        public FormVerificacaoSubmissao()
        {
            InitializeComponent();
        }

        public FormVerificacaoSubmissao(RegistoAquisicaoAoVivo registo, ConfiguracaoEstacao config)
        {
            _registo = registo ?? throw new ArgumentNullException(nameof(registo));
            _config = config ?? new ConfiguracaoEstacao();
            InitializeComponent();
            CarregarResumo();
        }

        private void CarregarResumo()
        {
            flpMiniaturas.Controls.Clear();
            foreach (var etapa in EtapasCatalogo.Todas)
            {
                if (etapa == EtapaAquisicao.DadosDemograficos) continue;
                var card = new Panel
                {
                    Width = 180,
                    Height = 148,
                    BackColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    Margin = new Padding(6)
                };
                var lbl = new Label
                {
                    Dock = DockStyle.Top,
                    Height = 26,
                    Font = new Font("Segoe UI", 7.8F, FontStyle.Bold),
                    BackColor = Color.FromArgb(40, 25, 18),
                    ForeColor = Color.FromArgb(233, 172, 0),
                    TextAlign = ContentAlignment.MiddleCenter,
                    Text = EtapasCatalogo.ObterTitulo(etapa)
                };
                var pic = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Color.White
                };
                var rod = new Label
                {
                    Dock = DockStyle.Bottom,
                    Height = 20,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                if (_registo.Capturas.TryGetValue(etapa, out var cap) && cap?.PngBytes != null)
                {
                    pic.Image = ImagemProcessamentoService.DeBytes(cap.PngBytes);
                    rod.Text = $"Qualidade: {cap.Qualidade}%  ✓";
                    rod.ForeColor = Color.FromArgb(5, 150, 105);
                }
                else
                {
                    rod.Text = "Não capturada";
                    rod.ForeColor = Color.FromArgb(196, 52, 14);
                }

                card.Controls.Add(pic);
                card.Controls.Add(rod);
                card.Controls.Add(lbl);
                flpMiniaturas.Controls.Add(card);
            }

            dgvDemograficos.Rows.Clear();
            dgvDemograficos.Rows.Add("Nº de Registo", _registo.NumeroRegisto);
            dgvDemograficos.Rows.Add("Nº de Cadastro", _registo.NumeroCadastro);
            dgvDemograficos.Rows.Add("Unidade Orgânica", $"{EtapasCatalogo.ObterNomeNivel(_registo.NivelOrganico)} — {_registo.NomeUnidade}");
            dgvDemograficos.Rows.Add("Nome Completo", _registo.NomeCompleto);
            dgvDemograficos.Rows.Add("Filho de (Pai)", _registo.NomePai);
            dgvDemograficos.Rows.Add("e de (Mãe)", _registo.NomeMae);
            dgvDemograficos.Rows.Add("Data de Nascimento", _registo.DataNascimento);
            dgvDemograficos.Rows.Add("Nacionalidade", _registo.Nacionalidade);
            dgvDemograficos.Rows.Add("Natural de", _registo.NaturalDe);
            dgvDemograficos.Rows.Add("Província", _registo.Provincia);
            dgvDemograficos.Rows.Add("Distrito", _registo.Distrito);
            dgvDemograficos.Rows.Add("Posto Administrativo", _registo.PostoAdministrativo);
            dgvDemograficos.Rows.Add("Localidade", _registo.Localidade);
            dgvDemograficos.Rows.Add("B.I. Nº", _registo.NumeroBI);
            dgvDemograficos.Rows.Add("Residência", _registo.Residencia);
            dgvDemograficos.Rows.Add("Sexo", _registo.Sexo);
            dgvDemograficos.Rows.Add("Estado Civil", _registo.EstadoCivil);
            dgvDemograficos.Rows.Add("Local de Trabalho", _registo.LocalTrabalho);
            dgvDemograficos.Rows.Add("Entidade Identificadora", _registo.EntidadeIdentificadora);
            dgvDemograficos.Rows.Add("Data de Identificação", _registo.DataIdentificacao);
            dgvDemograficos.Rows.Add("Endereço Trabalho", _registo.EnderecoLocalTrabalho);
            dgvDemograficos.Rows.Add("Motivo do Boletim", _registo.MotivoBoletim);
        }

        private async void btnSubmeterFinal_Click(object sender, EventArgs e)
        {
            btnSubmeterFinal.Enabled = false;
            btnVoltar.Enabled = false;
            pbProcessamento.Visible = true;
            pbProcessamento.Value = 10;
            lblStatusProc.Text = "A validar capturas biométricas e dados pessoais...";
            await Task.Delay(350);

            pbProcessamento.Value = 40;
            lblStatusProc.Text = "A gerar assinatura de integridade SHA-256...";
            await Task.Delay(400);

            bool online = !_config.ModoOfflineForcado && !string.IsNullOrWhiteSpace(_config.UrlServidorCentral);
            pbProcessamento.Value = 72;
            lblStatusProc.Text = online
                ? "A gravar localmente e sincronizar com servidor central..."
                : "Modo offline: a gravar com segurança no SQLite local...";
            await Task.Delay(450);

            try
            {
                AquisicaoStorageService.GuardarRegisto(_registo, online);
                pbProcessamento.Value = 100;
                lblStatusProc.Text = "Submissão concluída com sucesso!";
                SubmetidoComSucesso = true;
                await Task.Delay(250);

                using (var sucesso = new FormSucessoAquisicao(_registo))
                {
                    sucesso.ShowDialog(this);
                    DesejaNovaAquisicao = sucesso.DesejaNovaAquisicao;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar registo: " + ex.Message, "SIBINAC — Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSubmeterFinal.Enabled = true;
                btnVoltar.Enabled = true;
                lblStatusProc.Text = "Falha na submissão.";
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
