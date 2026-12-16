using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SIBINAC.Pericia
{
    public partial class AnalisePericialForm : Form
    {
        private readonly CasoPericial _caso;
        private readonly string _peritoAtual;
        private ImpressaoDedo _dedoEmEdicao;

        private int _limiarScorePesquisa = 1200;
        private int _rotacaoMaximaPesquisa = 30;
        private string _filtroCaptura = "Todos"; // "Todos", "Roladas", "Planas"

        // Referências aos controlos demográficos para guardar alterações no modelo
        private ComboBox _cmbTipoRegisto;
        private ComboBox _cmbProcurado;
        private TextBox _txtNumeroAuto;
        private TextBox _txtNumeroProcesso;
        private TextBox _txtNomeCompleto;
        private TextBox _txtAlcunha;
        private TextBox _txtNomePai;
        private TextBox _txtNomeMae;
        private TextBox _txtDataNascimento;
        private TextBox _txtNumeroBI;
        private ComboBox _cmbNacionalidade;
        private TextBox _txtNaturalidade;
        private ComboBox _cmbProvincia;
        private TextBox _txtDistrito;
        private TextBox _txtResidencia;
        private ComboBox _cmbEstadoCivil;
        private ComboBox _cmbSexo;
        private ComboBox _cmbClassificacaoCrime;
        private TextBox _txtLocalCaptura;
        private TextBox _txtDataCaptura;
        private TextBox _txtIdentidadeReal;
        private TextBox _txtComentarios;
        private TextBox _txtReferencia;
        private CheckBox _chkEurodac;

        public AnalisePericialForm(CasoPericial caso, string peritoAtual)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            _peritoAtual = peritoAtual;
            InitializeComponent();
            AplicarTemaInstitucional();
            EstiloSibinac.AplicarBase(this);
        }

        private void AplicarTemaInstitucional()
        {
            BackColor = Paleta.FundoAvinado;
            pnlTopBar.BackColor = Paleta.CastanhoPetroleo;
            lblCasoIdTitulo.ForeColor = Color.White;
            lblCasoFilaBadge.BackColor = Paleta.Vermelho;
            lblCasoFilaBadge.ForeColor = Color.White;
            lblPeritoWork.ForeColor = Paleta.CianoLogo;
            btnVoltarLista.BackColor = Paleta.CastanhoPetroleo;
            btnCompararCandidatos.BackColor = Paleta.Vermelho;
            btnDetalhesTransacao.BackColor = Paleta.Dourado;
            btnDetalhesTransacao.ForeColor = Paleta.CastanhoPetroleo;
            tabAnalise.BackColor = Paleta.FundoAvinado;
            tabImpressoes.BackColor = Paleta.FundoAvinado;
            tabDemograficos.BackColor = Paleta.Cartao;
            tabTipo1.BackColor = Paleta.Cartao;
            pnlBottomActions.BackColor = Paleta.CastanhoPetroleo;
            lblResumoQualidade.ForeColor = Color.White;
            btnAprovarSalvar.BackColor = Paleta.Vermelho;
            btnRejeitar.BackColor = Paleta.VermelhoEscuro;
            btnPausar.BackColor = Paleta.Dourado;
            btnPausar.ForeColor = Paleta.CastanhoPetroleo;
            btnCancelar.BackColor = Paleta.CastanhoPetroleo;
            btnCancelar.ForeColor = Color.White;
            chkProximoCaso.ForeColor = Color.White;
            btnCompararCandidatos.Text = "🔍 Comparar candidatos";
            btnDetalhesTransacao.Text = "ⓘ Detalhes da transação";
            btnVoltarLista.Text = "← Voltar à fila";
            btnAprovarSalvar.Text = "✓ Concluir e guardar";
            btnRejeitar.Text = "✕ Rejeitar";
            btnPausar.Text = "Ⅱ Pausar";
        }

        private void AnalisePericialForm_Load(object sender, EventArgs e)
        {
            lblCasoIdTitulo.Text = $"Boletim: {_caso.Id}";
            lblCasoFilaBadge.Text = $"{_caso.Estado}  |  Origem: {_caso.Origem}";
            lblPeritoWork.Text = $"Perito: {_peritoAtual}";

            MontarGradeImpressoes();
            MontarFormularioDemograficos();
            MontarTabelaTipo1();
            AtualizarResumoQualidade();
        }

        private void MontarGradeImpressoes()
        {
            tblGridDedos.Controls.Clear();

            var impressoesBaseDados = _caso.Impressoes
                .Where(i => i.ImagemBrutaBytes != null && i.ImagemBrutaBytes.Length > 0)
                .Where(i =>
                {
                    if (_filtroCaptura == "Roladas") return string.Equals(i.TipoCaptura, "Rolada", StringComparison.OrdinalIgnoreCase);
                    if (_filtroCaptura == "Planas") return string.Equals(i.TipoCaptura, "Plana", StringComparison.OrdinalIgnoreCase);
                    return true;
                })
                .Take(15)
                .ToList();

            if (impressoesBaseDados.Count == 0)
            {
                var lblVazio = new Label
                {
                    Text = "Nenhuma impressão digital colhida encontrada na base de dados para este filtro.",
                    Font = new Font("Segoe UI", 10F, FontStyle.Italic),
                    ForeColor = Color.FromArgb(100, 116, 139),
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter
                };
                tblGridDedos.Controls.Add(lblVazio, 0, 0);
                tblGridDedos.SetColumnSpan(lblVazio, 5);
                return;
            }

            for (int i = 0; i < impressoesBaseDados.Count; i++)
            {
                var imp = impressoesBaseDados[i];
                var card = CriarCartaoDedo(imp);
                int row = i / 5;
                int col = i % 5;
                tblGridDedos.Controls.Add(card, col, row);
            }
        }

        private Panel CriarCartaoDedo(ImpressaoDedo imp)
        {
            var card = new Panel
            {
                BackColor = Paleta.Cartao,
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                Margin = new Padding(4),
                Cursor = Cursors.Hand,
                Tag = imp
            };

            var lblTopo = new Label
            {
                Dock = DockStyle.Top,
                Height = 20,
                BackColor = Paleta.FundoAvinado,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Paleta.Texto,
                Text = $" {imp.NomeDedo} [{imp.TipoCaptura}]",
                TextAlign = ContentAlignment.MiddleLeft
            };

            var canvas = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Paleta.Noite,
                Tag = imp
            };
            canvas.Paint += (s, e) => DesenharImpressaoDigital(e.Graphics, canvas.ClientRectangle, imp, false);
            canvas.Click += (s, e) => AbrirEditorIndividual(imp);

            var lblRodape = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                BackColor = Paleta.FundoSuave,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = imp.QualidadeNFIQ >= 110 ? Paleta.Sucesso : Paleta.Aviso,
                Text = $" [{imp.Padrao}]   Q: {imp.QualidadeNFIQ}   M: {imp.TotalMinucias}   {imp.Status}",
                TextAlign = ContentAlignment.MiddleCenter
            };

            card.Controls.Add(canvas);
            card.Controls.Add(lblTopo);
            card.Controls.Add(lblRodape);

            return card;
        }

        private void DesenharImpressaoDigital(Graphics g, Rectangle bounds, ImpressaoDedo imp, bool modoAmpliado)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (imp.ImagemBrutaBytes == null || imp.ImagemBrutaBytes.Length == 0)
                return;

            using (var ms = new MemoryStream(imp.ImagemBrutaBytes))
            using (var imgBD = Image.FromStream(ms))
            {
                int margin = modoAmpliado ? 24 : 8;
                Rectangle destRect = new Rectangle(
                    bounds.X + margin,
                    bounds.Y + margin,
                    Math.Max(20, bounds.Width - margin * 2),
                    Math.Max(20, bounds.Height - margin * 2));

                var state = g.Save();
                float cx = destRect.X + destRect.Width / 2f;
                float cy = destRect.Y + destRect.Height / 2f;
                g.TranslateTransform(cx, cy);
                g.RotateTransform(imp.AnguloRotacao);

                if (imp.ModoInversao == "Horizontal")
                    g.ScaleTransform(-1f, 1f);
                else if (imp.ModoInversao == "Vertical")
                    g.ScaleTransform(1f, -1f);

                Rectangle localRect = new Rectangle(-destRect.Width / 2, -destRect.Height / 2, destRect.Width, destRect.Height);
                float contraste = 1f + (imp.Contraste / 100f);
                float brilho = imp.Brilho / 255f;
                float deslocamento = 0.5f * (1f - contraste) + brilho;
                using (var atributos = new ImageAttributes())
                {
                    var matriz = new ColorMatrix(new[]
                    {
                        new[] { contraste, 0f, 0f, 0f, 0f },
                        new[] { 0f, contraste, 0f, 0f, 0f },
                        new[] { 0f, 0f, contraste, 0f, 0f },
                        new[] { 0f, 0f, 0f, 1f, 0f },
                        new[] { deslocamento, deslocamento, deslocamento, 0f, 1f }
                    });
                    if (imp.ModoInversao == "Tons de cinzento")
                    {
                        matriz = new ColorMatrix(new[]
                        {
                            new[] { 0.299f, 0.299f, 0.299f, 0f, 0f },
                            new[] { 0.587f, 0.587f, 0.587f, 0f, 0f },
                            new[] { 0.114f, 0.114f, 0.114f, 0f, 0f },
                            new[] { 0f, 0f, 0f, 1f, 0f },
                            new[] { deslocamento, deslocamento, deslocamento, 0f, 1f }
                        });
                    }
                    atributos.SetColorMatrix(matriz);
                    g.DrawImage(imgBD, localRect, 0, 0, imgBD.Width, imgBD.Height, GraphicsUnit.Pixel, atributos);
                }

                RectangleF roi = imp.BoundingBoxNormalizado;
                if (!roi.IsEmpty)
                {
                    using (var boxPen = new Pen(SibinacDesktop.Controls.Paleta.CianoLogo, modoAmpliado ? 2.2f : 1.5f))
                    {
                        g.DrawRectangle(boxPen, localRect.X + roi.X * localRect.Width, localRect.Y + roi.Y * localRect.Height,
                            roi.Width * localRect.Width, roi.Height * localRect.Height);
                    }
                }

                g.Restore(state);

                // Desenhar pontos de minúcias colhidas / editadas
                using (var minPen = new Pen(modoAmpliado ? Color.FromArgb(6, 182, 212) : Color.FromArgb(59, 130, 246), modoAmpliado ? 1.8f : 1.1f))
                {
                    int radius = modoAmpliado ? 5 : 2;
                    foreach (var pt in imp.Minucias)
                    {
                        float px = bounds.X + pt.X * bounds.Width;
                        float py = bounds.Y + pt.Y * bounds.Height;
                        g.DrawEllipse(minPen, px - radius, py - radius, radius * 2, radius * 2);
                        if (modoAmpliado)
                        {
                            g.DrawLine(minPen, px, py, px + 8, py - 5);
                        }
                    }
                }
            }
        }

        private void AbrirEditorIndividual(ImpressaoDedo imp)
        {
            using (var editor = new EditorImpressaoForm(imp, _caso.Id))
            {
                if (editor.ShowDialog(this) == DialogResult.OK)
                {
                    MontarGradeImpressoes();
                    AtualizarResumoQualidade();
                }
            }
        }

        private void btnFecharEditorDedo_Click(object sender, EventArgs e)
        {
            if (_dedoEmEdicao != null)
            {
                _dedoEmEdicao.ModoInversao = cmbInversao.SelectedItem?.ToString() ?? "Nenhum";
                _dedoEmEdicao.PreferenciaComposta = cmbPrefComposta.SelectedItem?.ToString() ?? "Automático";
                _dedoEmEdicao.LimiteMinucia = (int)numLimiteMinucia.Value;
                _dedoEmEdicao.Status = _dedoEmEdicao.QualidadeNFIQ >= 110 ? "OK" : "Alerta";
            }

            pnlEditorIndividual.Visible = false;
            tblGridDedos.Visible = true;
            MontarGradeImpressoes();
            AtualizarResumoQualidade();
        }

        private void picDedoAmpliado_Paint(object sender, PaintEventArgs e)
        {
            if (_dedoEmEdicao != null)
            {
                DesenharImpressaoDigital(e.Graphics, picDedoAmpliado.ClientRectangle, _dedoEmEdicao, true);
            }
        }

        private void picDedoAmpliado_MouseClick(object sender, MouseEventArgs e)
        {
            if (_dedoEmEdicao == null || picDedoAmpliado.Width <= 0 || picDedoAmpliado.Height <= 0) return;

            float nx = e.X / (float)picDedoAmpliado.Width;
            float ny = e.Y / (float)picDedoAmpliado.Height;
            _dedoEmEdicao.Minucias.Add(new PointF(nx, ny));
            _dedoEmEdicao.TotalMinucias++;

            lblEditorDedoTitulo.Text = $"Edição Biométrica Individual — {_dedoEmEdicao.NomeDedo}  |  Qualidade: {_dedoEmEdicao.QualidadeNFIQ}  |  Minúcias: {_dedoEmEdicao.TotalMinucias}";
            picDedoAmpliado.Invalidate();
        }

        private void grpMaoVisual_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var handBrush = new SolidBrush(Color.FromArgb(37, 99, 235)))
            {
                g.FillEllipse(handBrush, 45, 55, 55, 48);
                g.FillEllipse(handBrush, 145, 55, 55, 48);
                for (int f = 0; f < 5; f++)
                {
                    g.FillRectangle(handBrush, 44 + f * 12, 26 + (f == 0 ? 14 : 0), 8, 32);
                    g.FillRectangle(handBrush, 144 + f * 12, 26 + (f == 4 ? 14 : 0), 8, 32);
                }
            }
        }

        private void btnProcessarImpressao_Click(object sender, EventArgs e)
        {
            if (_dedoEmEdicao == null) return;
            MessageBox.Show("A imagem e as marcações podem ser revistas no editor. A extração automática de minúcias e a classificação NFIQ dependem do motor biométrico integrado e não são simuladas por esta aplicação.",
                "SIBINAC — Verificação visual", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnExportarImagem_Click(object sender, EventArgs e)
        {
            if (_dedoEmEdicao == null || _dedoEmEdicao.ImagemBrutaBytes == null) return;

            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Exportar Impressão Digital";
                sfd.Filter = "Imagem PNG (*.png)|*.png|Imagem JPEG (*.jpg)|*.jpg";
                sfd.FileName = $"dedo_{_dedoEmEdicao.CodigoDedo}_{_caso.Id}.png";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (var stream = new MemoryStream(_dedoEmEdicao.ImagemBrutaBytes))
                    using (var imagem = Image.FromStream(stream))
                    {
                        ImageFormat formato = string.Equals(Path.GetExtension(sfd.FileName), ".jpg", StringComparison.OrdinalIgnoreCase)
                            ? ImageFormat.Jpeg : ImageFormat.Png;
                        imagem.Save(sfd.FileName, formato);
                    }
                    MessageBox.Show("Imagem biométrica exportada.", "SIBINAC — Exportação",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void MontarFormularioDemograficos()
        {
            pnlDemograficosContainer.Controls.Clear();

            var lblSecao = new Label
            {
                Text = "Informe os dados demográficos (Demographic Data)",
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 12),
                AutoSize = true
            };
            pnlDemograficosContainer.Controls.Add(lblSecao);

            _cmbTipoRegisto = CriarCombo("Crime", new[] { "Crime", "Pedido de Emprego", "Licença de Arma de Fogo" }, _caso.TipoRegisto);
            _cmbProcurado = CriarCombo("Não", new[] { "Não", "Sim" }, _caso.Procurado);
            _txtNumeroAuto = CriarTexto(_caso.NumeroAuto);
            _txtNumeroProcesso = CriarTexto(_caso.NumeroProcesso);
            _txtNomeCompleto = CriarTexto(_caso.NomeCompleto);
            _txtAlcunha = CriarTexto(_caso.Alcunha);
            _txtNomePai = CriarTexto(_caso.NomePai);
            _txtNomeMae = CriarTexto(_caso.NomeMae);
            _txtDataNascimento = CriarTexto(_caso.DataNascimento.ToString("dd/MM/yyyy"));
            _txtNumeroBI = CriarTexto(_caso.NumeroBI);
            _cmbNacionalidade = CriarCombo("MOÇAMBICANA", new[] { "MOÇAMBICANA", "SUL-AFRICANA", "ZIMBABWEANA", "OUTRA" }, _caso.Nacionalidade);
            _txtNaturalidade = CriarTexto(_caso.Naturalidade);
            _cmbProvincia = CriarCombo("MAPUTO CIDADE", new[] { "MAPUTO CIDADE", "MAPUTO PROVÍNCIA", "GAZA", "INHAMBANE", "SOFALA", "MANICA", "TETE", "ZAMBÉZIA", "NAMPULA", "CABO DELGADO", "NIASSA" }, _caso.Provincia);
            _txtDistrito = CriarTexto(_caso.Distrito);
            _txtResidencia = CriarTexto(_caso.Residencia);
            _cmbEstadoCivil = CriarCombo("Solteiro(a)", new[] { "Solteiro(a)", "Casado(a)", "Divorciado(a)", "Viúvo(a)" }, _caso.EstadoCivil);
            _cmbSexo = CriarCombo("Masculino", new[] { "Masculino", "Feminino" }, _caso.Sexo);
            _cmbClassificacaoCrime = CriarCombo("Outros", new[] { "Outros", "Furto / Roubo", "Ofensas Corporais", "Falsificação", "Tráfico" }, _caso.ClassificacaoCrime);
            _txtLocalCaptura = CriarTexto(_caso.LocalCaptura);
            _txtDataCaptura = CriarTexto(_caso.DataCaptura.ToString("dd/MM/yyyy"));
            _txtIdentidadeReal = CriarTexto(_caso.IdentidadeReal);
            _txtComentarios = CriarTexto(_caso.Comentarios);
            _txtReferencia = CriarTexto(_caso.Referencia);

            var linhas = new (string Rotulo, Control Controlo)[]
            {
                ("Tipo de Registo (Record Type)", _cmbTipoRegisto),
                ("Procurado (Wanted)", _cmbProcurado),
                ("Número de Auto", _txtNumeroAuto),
                ("Número de Processo / FIO Person ID", _txtNumeroProcesso),
                ("Nome Completo (Full Name)", _txtNomeCompleto),
                ("Alcunha (Alias)", _txtAlcunha),
                ("Nome do Pai", _txtNomePai),
                ("Nome da Mãe", _txtNomeMae),
                ("Data de Nascimento (DD/MM/YYYY)", _txtDataNascimento),
                ("Número de BI / Documento", _txtNumeroBI),
                ("Nacionalidade (Nationality)", _cmbNacionalidade),
                ("Naturalidade (Place of Birth)", _txtNaturalidade),
                ("Província", _cmbProvincia),
                ("Distrito", _txtDistrito),
                ("Residência (Address)", _txtResidencia),
                ("Estado Civil", _cmbEstadoCivil),
                ("Sexo (Gender)", _cmbSexo),
                ("Classificação do Crime (Offence)", _cmbClassificacaoCrime),
                ("Local de Captura / Apreensão", _txtLocalCaptura),
                ("Data da Captura (Date Fingerprinted)", _txtDataCaptura),
                ("Identidade Real (True Identity)", _txtIdentidadeReal),
                ("Comentários (Comments)", _txtComentarios),
                ("Referência (Reference)", _txtReferencia)
            };

            int y = 48;
            foreach (var linha in linhas)
            {
                var lbl = new Label
                {
                    Text = linha.Rotulo,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(51, 65, 85),
                    Location = new Point(24, y + 4),
                    Size = new Size(255, 22)
                };

                linha.Controlo.Location = new Point(288, y);
                linha.Controlo.Size = new Size(640, 26);

                pnlDemograficosContainer.Controls.Add(lbl);
                pnlDemograficosContainer.Controls.Add(linha.Controlo);
                y += 34;
            }

            _chkEurodac = new CheckBox
            {
                Text = "Enviar para EURODAC / Base Integrada Externa",
                Checked = _caso.EnviarEurodac,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(288, y + 4),
                AutoSize = true
            };
            pnlDemograficosContainer.Controls.Add(_chkEurodac);
        }

        private ComboBox CriarCombo(string padrao, string[] opcoes, string valorAtual)
        {
            var cmb = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5F)
            };
            cmb.Items.AddRange(opcoes);
            cmb.SelectedItem = valorAtual;
            if (cmb.SelectedIndex < 0)
            {
                cmb.SelectedItem = padrao;
                if (cmb.SelectedIndex < 0 && cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            }
            return cmb;
        }

        private TextBox CriarTexto(string valor)
        {
            return new TextBox
            {
                Text = valor ?? string.Empty,
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        private void GuardarDemograficosNoModelo()
        {
            if (_cmbTipoRegisto == null) return;
            _caso.TipoRegisto = _cmbTipoRegisto.SelectedItem?.ToString();
            _caso.Procurado = _cmbProcurado.SelectedItem?.ToString();
            _caso.NumeroAuto = _txtNumeroAuto.Text;
            _caso.NumeroProcesso = _txtNumeroProcesso.Text;
            _caso.NomeCompleto = _txtNomeCompleto.Text;
            _caso.Alcunha = _txtAlcunha.Text;
            _caso.NomePai = _txtNomePai.Text;
            _caso.NomeMae = _txtNomeMae.Text;
            if (DateTime.TryParseExact(_txtDataNascimento.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var dtNasc))
                _caso.DataNascimento = dtNasc;
            _caso.NumeroBI = _txtNumeroBI.Text;
            _caso.Nacionalidade = _cmbNacionalidade.SelectedItem?.ToString();
            _caso.Naturalidade = _txtNaturalidade.Text;
            _caso.Provincia = _cmbProvincia.SelectedItem?.ToString();
            _caso.Distrito = _txtDistrito.Text;
            _caso.Residencia = _txtResidencia.Text;
            _caso.EstadoCivil = _cmbEstadoCivil.SelectedItem?.ToString();
            _caso.Sexo = _cmbSexo.SelectedItem?.ToString();
            _caso.ClassificacaoCrime = _cmbClassificacaoCrime.SelectedItem?.ToString();
            _caso.LocalCaptura = _txtLocalCaptura.Text;
            if (DateTime.TryParseExact(_txtDataCaptura.Text, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out var dtCap))
                _caso.DataCaptura = dtCap;
            _caso.IdentidadeReal = _txtIdentidadeReal.Text;
            _caso.Comentarios = _txtComentarios.Text;
            _caso.Referencia = _txtReferencia.Text;
            _caso.EnviarEurodac = _chkEurodac.Checked;
        }

        private void MontarTabelaTipo1()
        {
            dgvTipo1.Columns.Clear();
            dgvTipo1.Columns.Add("Campo", "Campo NIST Type-1");
            dgvTipo1.Columns.Add("Valor", "Valor Registado");

            dgvTipo1.Rows.Add("Type of Trans (1.004)", _caso.TypeOfTrans);
            dgvTipo1.Rows.Add("Date (1.005)", _caso.DataSubmissao.ToString("dd/MM/yyyy"));
            dgvTipo1.Rows.Add("Priority (1.006)", _caso.Prioridade.ToString());
            dgvTipo1.Rows.Add("Dest Agency (1.007)", _caso.DestAgency);
            dgvTipo1.Rows.Add("Orig Agency (1.008)", _caso.OrigAgency);
            dgvTipo1.Rows.Add("Trans Control Num (1.009)", _caso.TransControlNum);
            dgvTipo1.Rows.Add("Trans Control Ref (1.010)", _caso.TransControlRef);
            dgvTipo1.Rows.Add("Scan Res (1.011)", _caso.ScanRes);
            dgvTipo1.Rows.Add("Trans Res (1.012)", _caso.TransRes);
        }

        private void AtualizarResumoQualidade()
        {
            int total = _caso.Impressoes.Count;
            int validas = _caso.Impressoes.Count(i => string.Equals(i.Status, "OK", StringComparison.OrdinalIgnoreCase));
            lblResumoQualidade.Text = $"Controlo de qualidade: {validas}/{total} impressões validadas na BD — clique numa impressão para editar";
        }

        private void btnCompararCandidatos_Click(object sender, EventArgs e)
        {
            using (var formComp = new ComparacaoBiometricaForm(_caso, _peritoAtual))
            {
                formComp.ShowDialog(this);
            }
        }

        private void btnDetalhesTransacao_Click(object sender, EventArgs e)
        {
            using (var formDet = new DetalhesTransacaoForm(_caso))
            {
                formDet.ShowDialog(this);
            }
        }

        private void btnParametrosPesquisa_Click(object sender, EventArgs e)
        {
            using (var formParam = new ParametrosPesquisaForm())
            {
                if (formParam.ShowDialog(this) == DialogResult.OK)
                {
                    _limiarScorePesquisa = formParam.LimiarScore;
                    _rotacaoMaximaPesquisa = formParam.RotacaoMaximaGraus;
                    MessageBox.Show($"Parâmetros aplicados: Modo={formParam.ModoPesquisa} | Score={_limiarScorePesquisa} | Rotação=±{_rotacaoMaximaPesquisa}°.",
                        "SIBINAC — Parâmetros de Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnRejeitar_Click(object sender, EventArgs e)
        {
            var resp = MessageBox.Show($"Deseja rejeitar o boletim {_caso.Id} e devolvê-lo para recaptura?",
                "Confirmar Rejeição", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (resp == DialogResult.Yes)
            {
                DatabaseService.ConcluirAnalisePericial(_caso, _peritoAtual, "Rejeitado",
                    "Boletim devolvido para recaptura.");
                this.DialogResult = DialogResult.Abort;
                this.Close();
            }
        }

        private void btnAprovarSalvar_Click(object sender, EventArgs e)
        {
            GuardarDemograficosNoModelo();
            DatabaseService.ConcluirAnalisePericial(_caso, _peritoAtual, "Concluído",
                "Análise pericial concluída.");
            MessageBox.Show($"Análise pericial do boletim {_caso.Id} concluída e guardada na base de dados.",
                "SIBINAC — Concluído", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            GuardarDemograficosNoModelo();
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
