using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacPaleta = SibinacDesktop.Controls.Paleta;

namespace SIBINAC.Pericia
{
    [System.ComponentModel.DesignerCategory("Form")]
    public partial class ComparacaoBiometricaForm : Form
    {
        private readonly CasoPericial _caso;
        private readonly string _peritoAtual;
        private CandidatoComparacao _candidatoSelecionado;
        private ImpressaoDedo _impressaoSelecionada;
        private List<CandidatoComparacao> _candidatosTrabalho;
        private List<ImpressaoDedo> _impressoesComparacao;

        public ComparacaoBiometricaForm()
        {
            _caso = new CasoPericial
            {
                Id = "(design)",
                DetalhesTransacao = new DetalhesTransacaoMBIS(),
                Candidatos = new List<CandidatoComparacao>(),
                Impressoes = new List<ImpressaoDedo>()
            };
            _peritoAtual = "Designer";
            _candidatosTrabalho = new List<CandidatoComparacao>();
            _impressoesComparacao = new List<ImpressaoDedo>();
            InitializeComponent();
        }

        public ComparacaoBiometricaForm(CasoPericial caso, string peritoAtual)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            _peritoAtual = peritoAtual;
            _candidatosTrabalho = (_caso.Candidatos ?? new List<CandidatoComparacao>())
                .Select(c => new CandidatoComparacao
                {
                    Posicao = c.Posicao,
                    IdCandidato = c.IdCandidato,
                    EstadoDecisao = c.EstadoDecisao,
                    Score = c.Score,
                    Visualizado = c.Visualizado,
                    Decisao = c.Decisao,
                    Observacao = c.Observacao
                }).ToList();
            _impressoesComparacao = (_caso.Impressoes ?? new List<ImpressaoDedo>())
                .Where(i => i != null).ToList();
            InitializeComponent();
            AplicarTemaInstitucional();
            EstiloSibinac.AplicarBase(this);
            cmbDedoComparado.SelectedIndexChanged += cmbDedoComparado_SelectedIndexChanged;
        }

        private void ComparacaoBiometricaForm_Load(object sender, EventArgs e)
        {
            lblTituloComparacao.Text = $"Comparação — {_caso.Id} | {_peritoAtual}";
            cmbDedoComparado.Items.Clear();

            foreach (var imp in _impressoesComparacao)
            {
                cmbDedoComparado.Items.Add($"{imp.NomeDedo} ({imp.TipoCaptura})");
            }
            if (cmbDedoComparado.Items.Count > 0)
                cmbDedoComparado.SelectedIndex = 0;

            CarregarListaCandidatos();
        }

        private void AplicarTemaInstitucional()
        {
            BackColor = SibinacPaleta.FundoApp;
            pnlTopo.BackColor = SibinacPaleta.CastanhoPetroleo;
            lblTituloComparacao.ForeColor = SibinacPaleta.Dourado;
            pnlDireita.BackColor = SibinacPaleta.Cartao;
            dgvCandidatos.BackgroundColor = SibinacPaleta.Cartao;
            dgvCandidatos.GridColor = SibinacPaleta.Borda;
            dgvCandidatos.DefaultCellStyle.ForeColor = SibinacPaleta.Texto;
            dgvCandidatos.DefaultCellStyle.SelectionBackColor = SibinacPaleta.VermelhoEscuro;
            dgvCandidatos.DefaultCellStyle.SelectionForeColor = Color.White;
            pnlRodape.BackColor = SibinacPaleta.FundoSuave;
            btnGuardarComparacao.BackColor = SibinacPaleta.Vermelho;
            btnGuardarComparacao.ForeColor = Color.White;
            btnFechar.BackColor = SibinacPaleta.CastanhoPetroleo;
            btnFechar.ForeColor = Color.White;
            lblTituloComparacao.Text = "Comparação biométrica 1:1 / 1:N";
            lblLegendaSonda.Text = "Impressão sonda — boletim atual";
            lblLegendaCandidato.Text = "Impressão de referência — candidato selecionado";
            btnIdent.Text = "✓ Identificado";
            btnNonident.Text = "✕ Não identificado";
            btnNoDecision.Text = "◌ Sem decisão";
            btnGuardarComparacao.Text = "✓ Guardar decisão";
            btnFechar.Text = "Cancelar";
        }

        private void cmbDedoComparado_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indice = cmbDedoComparado.SelectedIndex;
            _impressaoSelecionada = indice >= 0 && indice < _impressoesComparacao.Count
                ? _impressoesComparacao[indice]
                : null;
            picSonda.Invalidate();
        }

        private void CarregarListaCandidatos()
        {
            dgvCandidatos.Rows.Clear();
            foreach (var c in _candidatosTrabalho)
            {
                int idx = dgvCandidatos.Rows.Add(c.Posicao, c.IdCandidato, c.EstadoDecisao, c.Score, c.Visualizado ? "Sim" : "Não");
                dgvCandidatos.Rows[idx].Tag = c;
            }

            if (_candidatosTrabalho.Count > 0 && _candidatoSelecionado == null)
            {
                SelecionarCandidato(_candidatosTrabalho.First());
            }
        }

        private void SelecionarCandidato(CandidatoComparacao cand)
        {
            _candidatoSelecionado = cand;
            cand.Visualizado = true;
            lblInfoCandidato.Text = $"Candidato selecionado: {cand.IdCandidato}  |  Pontuação: {cand.Score}  |  Decisão: {cand.EstadoDecisao}";
            picSonda.Invalidate();
            picCandidato.Invalidate();
        }

        private void dgvCandidatos_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCandidatos.CurrentRow?.Tag is CandidatoComparacao cand)
            {
                SelecionarCandidato(cand);
            }
        }

        private void picSonda_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            graphics.Clear(Color.FromArgb(248, 250, 252));
            if (_impressaoSelecionada?.ImagemBrutaBytes == null || _impressaoSelecionada.ImagemBrutaBytes.Length == 0)
            {
                TextRenderer.DrawText(graphics, "Imagem da sonda indisponível", Font, picSonda.ClientRectangle,
                    SibinacPaleta.TextoSuave, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            using (var stream = new MemoryStream(_impressaoSelecionada.ImagemBrutaBytes))
            using (var imagem = Image.FromStream(stream))
            {
                float escala = Math.Min((picSonda.ClientSize.Width - 16f) / imagem.Width,
                    (picSonda.ClientSize.Height - 16f) / imagem.Height);
                float largura = imagem.Width * escala;
                float altura = imagem.Height * escala;
                var destino = new RectangleF((picSonda.ClientSize.Width - largura) / 2f,
                    (picSonda.ClientSize.Height - altura) / 2f, largura, altura);
                graphics.DrawImage(imagem, destino);
            }
        }

        private void picCandidato_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.FromArgb(248, 250, 252));
            TextRenderer.DrawText(e.Graphics,
                "Imagem de referência não disponível nos dados desta demonstração.\r\nA pontuação apresentada não foi calculada por um motor AFIS.",
                Font, picCandidato.ClientRectangle, SibinacPaleta.TextoSuave,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private void AplicarDecisao(TipoDecisaoComparacao decisao, string rotulo)
        {
            if (_candidatoSelecionado == null) return;
            _candidatoSelecionado.Decisao = decisao;
            _candidatoSelecionado.EstadoDecisao = rotulo;
            if (dgvCandidatos.CurrentRow != null && ReferenceEquals(dgvCandidatos.CurrentRow.Tag, _candidatoSelecionado))
            {
                dgvCandidatos.CurrentRow.Cells[2].Value = rotulo;
                lblInfoCandidato.Text = $"Candidato selecionado: {_candidatoSelecionado.IdCandidato}  |  Pontuação: {_candidatoSelecionado.Score}  |  Decisão: {rotulo}";
            }
        }

        private void btnIdent_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.Ident, "Identificado");
        private void btnNonident_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.Nonident, "Não identificado");
        private void btnNoDecision_Click(object sender, EventArgs e) => AplicarDecisao(TipoDecisaoComparacao.NoDecision, "Sem decisão");

        private void btnFechar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnGuardarComparacao_Click(object sender, EventArgs e)
        {
            foreach (CandidatoComparacao candidato in _caso.Candidatos ?? new List<CandidatoComparacao>())
            {
                CandidatoComparacao atualizado = _candidatosTrabalho.FirstOrDefault(c =>
                    c.Posicao == candidato.Posicao && string.Equals(c.IdCandidato, candidato.IdCandidato, StringComparison.Ordinal));
                if (atualizado == null) continue;
                candidato.Decisao = atualizado.Decisao;
                candidato.EstadoDecisao = atualizado.EstadoDecisao;
                candidato.Visualizado = atualizado.Visualizado;
                candidato.Observacao = atualizado.Observacao;
            }

            MessageBox.Show("Decisão guardada no registo da sessão.", "SIBINAC — Comparação",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
