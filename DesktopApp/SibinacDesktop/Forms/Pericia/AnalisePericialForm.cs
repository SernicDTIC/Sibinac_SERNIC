using System;
using System.Collections.Generic;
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
        private int _limiarScorePesquisa = 1200;
        private int _rotacaoMaximaPesquisa = 30;

        private bool _mostrarDelimitadores = true;
        private bool _modoPilha = false;
        private float _zoomPilha = 1.0f;
        private string _codigoSelecionado = "f1";
        private readonly ToolTip _toolTip = new ToolTip();

        // Ordem visual das 20 impressões (10 roladas + 10 planas nos 3 blocos slap)
        private static readonly string[] OrdemCodigos =
        {
            "f1", "f2", "f3", "f4", "f5",
            "f6", "f7", "f8", "f9", "f10",
            "s10", "s9", "s8", "s7",
            "s6", "s1",
            "s2", "s3", "s4", "s5"
        };

        private sealed class SlotInfo
        {
            public string Codigo;
            public int NumeroDedo;
            public string Nome;
            public bool IsPlano;
            public string GrupoSlap; // null para roladas; "SLAP_ESQ", "SLAP_CENTRO", "SLAP_DIR"
            public float AnguloPadrao;
            public RectangleF RectSlapRel; // Coordenadas normalizadas dentro do PictureBox do slap
            public ImpressaoDedo Modelo;
            public PictureBox PicRolada;
            public CheckBox Chk;
            public ComboBox CmbPadrao;
            public Label LblQ;
            public Label LblM;
            public Label LblStatus;
            public Panel PnlBar;
        }

        private readonly Dictionary<string, SlotInfo> _slots = new Dictionary<string, SlotInfo>(StringComparer.OrdinalIgnoreCase);

        // Referências aos controlos demográficos (aba Descrições)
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
            _peritoAtual = string.IsNullOrWhiteSpace(peritoAtual) ? "perito" : peritoAtual;
            InitializeComponent();
            ConfigurarTooltips();
            EstiloSibinac.AplicarBase(this);
            InicializarMapaDeSlots();
        }

        private void ConfigurarTooltips()
        {
            _toolTip.SetToolTip(btnNavAnterior, "Impressão anterior");
            _toolTip.SetToolTip(btnNavProximo, "Próxima impressão");
            _toolTip.SetToolTip(btnReverterHistorico, "Histórico do fluxo de trabalho");
            _toolTip.SetToolTip(btnExportarRelatorio, "Exportar impressão selecionada (PNG/JPEG)");
            _toolTip.SetToolTip(btnImprimirBoletim, "Pré-visualizar resumo de impressão");
            _toolTip.SetToolTip(btnConfiguracoes, "Parâmetros de pesquisa");
            _toolTip.SetToolTip(btnCompararCandidatos, "Comparar candidatos (1:1 / 1:N)");
            _toolTip.SetToolTip(btnAlternarOrdem, "Alternar vista Cartão / Pilha");

            _toolTip.SetToolTip(btnToolGrade, "Vista em grade (20 impressões)");
            _toolTip.SetToolTip(btnToolInfo, "Detalhes da transação");
            _toolTip.SetToolTip(btnToolZoomMais, "Aumentar zoom");
            _toolTip.SetToolTip(btnToolZoomMenos, "Reduzir zoom");
            _toolTip.SetToolTip(btnToolEditar, "Editar impressão selecionada");
            _toolTip.SetToolTip(btnToolRodar, "Rodar 90° a impressão selecionada");
            _toolTip.SetToolTip(btnToolDelimitadores, "Mostrar / ocultar delimitadores");
            _toolTip.SetToolTip(btnToolAjustar, "Reajustar delimitadores aos dedos");
        }

        private void InicializarMapaDeSlots()
        {
            var definicoes = new (string cod, int num, string nome, bool plano, string grupo, float ang, RectangleF rectSlap, string padrao, int q, int m, string status)[]
            {
                // Linha 1: f1..f5 (roladas mão direita)
                ("f1", 1, "Polegar Direito (Rolado)", false, null, -1.5f, RectangleF.Empty, "W", 216, 200, "OK"),
                ("f2", 2, "Indicador Direito (Rolado)", false, null, 0.0f, RectangleF.Empty, "W", 198, 123, "OK"),
                ("f3", 3, "Médio Direito (Rolado)", false, null, 0.8f, RectangleF.Empty, "\\", 200, 145, "OK"),
                ("f4", 4, "Anelar Direito (Rolado)", false, null, -0.5f, RectangleF.Empty, "W", 193, 153, "OK"),
                ("f5", 5, "Mínimo Direito (Rolado)", false, null, 1.2f, RectangleF.Empty, "W", 104, 96, "OK"),

                // Linha 2: f6..f10 (roladas mão esquerda)
                ("f6", 6, "Polegar Esquerdo (Rolado)", false, null, -1.2f, RectangleF.Empty, "W", 203, 214, "OK"),
                ("f7", 7, "Indicador Esquerdo (Rolado)", false, null, -7.0f, RectangleF.Empty, "\\", 177, 126, "OK"),
                ("f8", 8, "Médio Esquerdo (Rolado)", false, null, -1.5f, RectangleF.Empty, "/", 186, 156, "OK"),
                ("f9", 9, "Anelar Esquerdo (Rolado)", false, null, 3.5f, RectangleF.Empty, "/W", 156, 151, "OK"),
                ("f10", 10, "Mínimo Esquerdo (Rolado)", false, null, -1.0f, RectangleF.Empty, "/W", 125, 94, "OK"),

                // Linha 3 Bloco Esquerdo (Slap 4 dedos mão esquerda: s10, s9, s8, s7)
                ("s10", 10, "Mínimo Esquerdo (Plano)", true, "SLAP_ESQ", 9.0f, new RectangleF(0.06f, 0.56f, 0.19f, 0.40f), "/", 62, 48, "Alerta"),
                ("s9", 9, "Anelar Esquerdo (Plano)", true, "SLAP_ESQ", 8.0f, new RectangleF(0.27f, 0.25f, 0.20f, 0.56f), "/W", 100, 82, "OK"),
                ("s8", 8, "Médio Esquerdo (Plano)", true, "SLAP_ESQ", 8.5f, new RectangleF(0.49f, 0.14f, 0.21f, 0.62f), "/W", 118, 81, "OK"),
                ("s7", 7, "Indicador Esquerdo (Plano)", true, "SLAP_ESQ", 6.5f, new RectangleF(0.73f, 0.34f, 0.21f, 0.58f), "\\", 122, 81, "OK"),

                // Linha 3 Bloco Centro (2 polegares planos: s6, s1)
                ("s6", 6, "Polegar Esquerdo (Plano)", true, "SLAP_CENTRO", 0.0f, new RectangleF(0.06f, 0.18f, 0.40f, 0.76f), "W", 171, 109, "OK"),
                ("s1", 1, "Polegar Direito (Plano)", true, "SLAP_CENTRO", 0.0f, new RectangleF(0.54f, 0.18f, 0.40f, 0.76f), "\\W", 155, 106, "OK"),

                // Linha 3 Bloco Direito (Slap 4 dedos mão direita: s2, s3, s4, s5)
                ("s2", 2, "Indicador Direito (Plano)", true, "SLAP_DIR", -2.5f, new RectangleF(0.06f, 0.44f, 0.20f, 0.50f), "W", 97, 49, "OK"),
                ("s3", 3, "Médio Direito (Plano)", true, "SLAP_DIR", -6.5f, new RectangleF(0.28f, 0.18f, 0.21f, 0.60f), "\\W", 101, 52, "OK"),
                ("s4", 4, "Anelar Direito (Plano)", true, "SLAP_DIR", -11.0f, new RectangleF(0.51f, 0.28f, 0.21f, 0.56f), "W", 69, 53, "Alerta"),
                ("s5", 5, "Mínimo Direito (Plano)", true, "SLAP_DIR", -12.0f, new RectangleF(0.74f, 0.58f, 0.20f, 0.38f), "/", 38, 24, "Alerta")
            };

            foreach (var def in definicoes)
            {
                var slot = new SlotInfo
                {
                    Codigo = def.cod,
                    NumeroDedo = def.num,
                    Nome = def.nome,
                    IsPlano = def.plano,
                    GrupoSlap = def.grupo,
                    AnguloPadrao = def.ang,
                    RectSlapRel = def.rectSlap,
                    PicRolada = Controls.Find("picImp_" + def.cod, true).FirstOrDefault() as PictureBox,
                    Chk = Controls.Find("chkImp_" + def.cod, true).FirstOrDefault() as CheckBox,
                    CmbPadrao = Controls.Find("cmbPadrao_" + def.cod, true).FirstOrDefault() as ComboBox,
                    LblQ = Controls.Find("lblQ_" + def.cod, true).FirstOrDefault() as Label,
                    LblM = Controls.Find("lblM_" + def.cod, true).FirstOrDefault() as Label,
                    LblStatus = Controls.Find("lblStatus_" + def.cod, true).FirstOrDefault() as Label,
                    PnlBar = Controls.Find("pnlBar_" + def.cod, true).FirstOrDefault() as Panel
                };

                // Reutiliza imagem/dados reais do caso carregados do PostgreSQL
                var existente = _caso.Impressoes.FirstOrDefault(i =>
                    i.NumeroDedo == def.num && i.IsPlano == def.plano);

                if (existente == null)
                {
                    existente = new ImpressaoDedo
                    {
                        NumeroDedo = def.num,
                        CodigoDedo = def.num,
                        NomeDedo = def.nome,
                        TipoCaptura = def.plano ? "Plana" : "Rolada",
                        IsPlano = def.plano,
                        Padrao = "",
                        QualidadeNFIQ = 0,
                        TotalMinucias = 0,
                        Status = "N/A",
                        AnguloRotacao = 0f
                    };
                }

                slot.Modelo = existente;
                _slots[def.cod] = slot;
                AtualizarBarraSlot(slot);
            }
        }

        private void AnalisePericialForm_Load(object sender, EventArgs e)
        {
            txtRegistoId.Text = string.IsNullOrWhiteSpace(_caso.Id) ? "000000000001" : _caso.Id;
            txtIncidenteId.Text = string.IsNullOrWhiteSpace(_caso.DossierId) ? "000000000001" : _caso.DossierId;
            lblPeritoWork.Text = $"👤 {_peritoAtual} | ntl-frt01";

            MontarFormularioDemograficos();
            MontarTabelaSimbolos();
            MontarTabelaTipo1();
            MontarTabelaLigacoes();
            MontarTabelaHistoricoFluxo();
            AplicarTemaDataGrids();
            AtualizarResumoQualidade();
            AtualizarDestaqueSelecionado();
        }

        private void AplicarTemaDataGrids()
        {
            foreach (var dgv in new[] { dgvSimbolos, dgvTipo1, dgvLigacoes, dgvHistoricoFluxo })
            {
                dgv.EnableHeadersVisualStyles = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
                dgv.ColumnHeadersHeight = 30;
                dgv.DefaultCellStyle.Font = new Font("Segoe UI", 8.5F);
                dgv.AlternatingRowsDefaultCellStyle.BackColor = Paleta.FundoAvinado;
                dgv.GridColor = Paleta.Borda;
            }
        }

        private void AtualizarBarraSlot(SlotInfo slot)
        {
            if (slot?.Modelo == null) return;
            var imp = slot.Modelo;
            bool temImagem = imp.ImagemBrutaBytes != null && imp.ImagemBrutaBytes.Length > 0;
            if (slot.LblQ != null) slot.LblQ.Text = slot.IsPlano ? $"Q:{imp.QualidadeNFIQ}" : $"Q: {imp.QualidadeNFIQ}";
            if (slot.LblM != null) slot.LblM.Text = slot.IsPlano ? $"M:{imp.TotalMinucias}" : $"M: {imp.TotalMinucias}";
            if (slot.CmbPadrao != null && !string.IsNullOrEmpty(imp.Padrao) && slot.CmbPadrao.Items.Contains(imp.Padrao))
                slot.CmbPadrao.SelectedItem = imp.Padrao;

            bool ok = temImagem && string.Equals(imp.Status, "OK", StringComparison.OrdinalIgnoreCase) && imp.QualidadeNFIQ >= 80;
            if (slot.LblStatus != null)
            {
                if (!temImagem)
                {
                    slot.LblStatus.Text = "N/A";
                    slot.LblStatus.BackColor = Color.FromArgb(148, 163, 184);
                }
                else if (ok)
                {
                    slot.LblStatus.Text = "OK";
                    slot.LblStatus.BackColor = Paleta.Sucesso;
                }
                else
                {
                    slot.LblStatus.Text = slot.IsPlano ? "!" : "ALT";
                    slot.LblStatus.BackColor = Paleta.Aviso;
                }
            }
            if (slot.PnlBar != null)
            {
                bool sel = string.Equals(slot.Codigo, _codigoSelecionado, StringComparison.OrdinalIgnoreCase);
                slot.PnlBar.BackColor = sel
                    ? Color.FromArgb(255, 224, 150)
                    : (ok ? Color.FromArgb(235, 241, 247) : Color.FromArgb(254, 243, 199));
            }
        }

        private void AtualizarDestaqueSelecionado()
        {
            foreach (var s in _slots.Values)
            {
                AtualizarBarraSlot(s);
                s.PicRolada?.Invalidate();
            }
            picSlapEsq.Invalidate();
            picSlapCentro.Invalidate();
            picSlapDir.Invalidate();
            picPilhaPreview.Invalidate();

            if (_slots.TryGetValue(_codigoSelecionado, out var sel))
            {
                lblPilhaInfo.Text = $"Impressão {sel.Codigo} — {sel.Nome}  |  Padrão: {sel.Modelo.Padrao}  |  Q: {sel.Modelo.QualidadeNFIQ}  |  M: {sel.Modelo.TotalMinucias}  |  {sel.Modelo.Status}";
            }
        }

        private void RedesenharTudo()
        {
            foreach (var s in _slots.Values)
                s.PicRolada?.Invalidate();
            picSlapEsq.Invalidate();
            picSlapCentro.Invalidate();
            picSlapDir.Invalidate();
            picPilhaPreview.Invalidate();
        }

        // ----------------- Pintura das impressões e delimitadores -----------------

        private void picImpRolada_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not PictureBox pic || pic.Tag is not string codigo) return;
            if (!_slots.TryGetValue(codigo, out var slot)) return;

            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(232, 236, 241));

            var bounds = new Rectangle(6, 5, Math.Max(20, pic.ClientSize.Width - 12), Math.Max(20, pic.ClientSize.Height - 10));
            bool selecionado = string.Equals(codigo, _codigoSelecionado, StringComparison.OrdinalIgnoreCase);

            // Desenha impressão (imagem real da BD ou textura biométrica de referência)
            DesenharTexturaImpressao(g, bounds, slot.Modelo, slot.Codigo.GetHashCode(), false);

            // Delimitador encaixado (caixa escura com barra superior grossa como na imagem de referência)
            if (_mostrarDelimitadores)
            {
                DesenharDelimitadorEncaixado(g, bounds, slot.Modelo.AnguloRotacao, selecionado, false);
            }
        }

        private void picSlap_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not PictureBox pic || pic.Tag is not string grupo) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(232, 236, 241));

            // Cabeçalho discreto do bloco slap esquerdo (como na imagem)
            if (grupo == "SLAP_ESQ")
            {
                using var f = new Font("Segoe UI", 6.8F, FontStyle.Bold);
                using var b = new SolidBrush(Color.FromArgb(71, 85, 105));
                g.DrawString($"SERNIC LS1/P+  {_caso.DossierId ?? "000000114.C1999"}", f, b, 10, 4);
            }

            foreach (var slot in _slots.Values.Where(s => s.GrupoSlap == grupo))
            {
                var r = slot.RectSlapRel;
                var rect = new Rectangle(
                    (int)(r.X * pic.ClientSize.Width),
                    (int)(r.Y * pic.ClientSize.Height),
                    Math.Max(18, (int)(r.Width * pic.ClientSize.Width)),
                    Math.Max(22, (int)(r.Height * pic.ClientSize.Height)));

                bool sel = string.Equals(slot.Codigo, _codigoSelecionado, StringComparison.OrdinalIgnoreCase);
                DesenharTexturaImpressao(g, rect, slot.Modelo, slot.Codigo.GetHashCode(), true);

                if (_mostrarDelimitadores)
                {
                    DesenharDelimitadorEncaixado(g, rect, slot.Modelo.AnguloRotacao, sel, true, slot.Codigo);
                }
            }
        }

        private void picPilhaPreview_Paint(object sender, PaintEventArgs e)
        {
            if (!_slots.TryGetValue(_codigoSelecionado, out var slot)) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(236, 239, 244));

            int lado = (int)(Math.Min(picPilhaPreview.ClientSize.Width - 60, picPilhaPreview.ClientSize.Height - 40) * _zoomPilha);
            lado = Math.Max(100, lado);
            var rect = new Rectangle(
                (picPilhaPreview.ClientSize.Width - lado) / 2,
                (picPilhaPreview.ClientSize.Height - lado) / 2,
                lado, lado);

            DesenharTexturaImpressao(g, rect, slot.Modelo, slot.Codigo.GetHashCode(), false);
            if (_mostrarDelimitadores)
                DesenharDelimitadorEncaixado(g, rect, slot.Modelo.AnguloRotacao, true, false, slot.Codigo);
        }

        private void picAuxiliar_Paint(object sender, PaintEventArgs e)
        {
            if (sender is not PictureBox pic) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.FromArgb(245, 247, 250));
            var r = new Rectangle(16, 16, Math.Max(20, pic.ClientSize.Width - 32), Math.Max(20, pic.ClientSize.Height - 32));
            using var pen = new Pen(Color.FromArgb(180, 192, 208), 1.5f) { DashStyle = DashStyle.Dash };
            g.DrawRectangle(pen, r);
            using var f = new Font("Segoe UI", 9F, FontStyle.Italic);
            using var br = new SolidBrush(Color.FromArgb(118, 90, 70));
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(pic.Tag?.ToString() ?? "Sem imagem", f, br, r, sf);
        }

        private void DesenharTexturaImpressao(Graphics g, Rectangle destRect, ImpressaoDedo imp, int seed, bool estiloOval)
        {
            if (imp?.ImagemBrutaBytes != null && imp.ImagemBrutaBytes.Length > 0)
            {
                try
                {
                    using var ms = new MemoryStream(imp.ImagemBrutaBytes);
                    using var img = Image.FromStream(ms);
                    var st = g.Save();
                    g.TranslateTransform(destRect.X + destRect.Width / 2f, destRect.Y + destRect.Height / 2f);
                    g.RotateTransform(imp.AnguloRotacao);
                    g.DrawImage(img, new Rectangle(-destRect.Width / 2, -destRect.Height / 2, destRect.Width, destRect.Height));
                    g.Restore(st);
                    return;
                }
                catch { /* fallback visual abaixo */ }
            }

            // Sem imagem real na base de dados: apresenta placeholder explícito
            var state = g.Save();
            var local = new Rectangle(destRect.X + 2, destRect.Y + 2, Math.Max(10, destRect.Width - 4), Math.Max(10, destRect.Height - 4));
            using (var fundo = new SolidBrush(Color.FromArgb(241, 245, 249)))
                g.FillRectangle(fundo, local);
            using (var pen = new Pen(Color.FromArgb(148, 163, 184), 1f) { DashStyle = DashStyle.Dash })
                g.DrawRectangle(pen, local);
            using (var f = new Font("Segoe UI", estiloOval ? 6.5F : 7.5F, FontStyle.Italic))
            using (var br = new SolidBrush(Color.FromArgb(100, 116, 139)))
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                g.DrawString("Sem imagem", f, br, local, sf);
            g.Restore(state);
        }

        private void DesenharDelimitadorEncaixado(Graphics g, Rectangle bounds, float angulo, bool selecionado, bool mostrarEtiqueta, string codigo = null)
        {
            var state = g.Save();
            g.TranslateTransform(bounds.X + bounds.Width / 2f, bounds.Y + bounds.Height / 2f);
            g.RotateTransform(angulo);

            var local = new RectangleF(-bounds.Width / 2f + 2, -bounds.Height / 2f + 2, bounds.Width - 4, bounds.Height - 4);
            Color corBorda = selecionado ? Paleta.Vermelho : Color.FromArgb(20, 28, 42);
            float espessura = selecionado ? 2.1f : 1.4f;

            using var pen = new Pen(corBorda, espessura);
            g.DrawRectangle(pen, local.X, local.Y, local.Width, local.Height);

            // Barra superior grossa característica (como em IMG_20261211_151547.webp)
            float barraH = Math.Max(4f, Math.Min(8f, local.Height * 0.09f));
            using var penBarra = new Pen(selecionado ? Paleta.Dourado : corBorda, 1.3f);
            g.DrawLine(penBarra, local.Left, local.Top + barraH, local.Right, local.Top + barraH);

            if (selecionado)
            {
                using var fillSel = new SolidBrush(Color.FromArgb(28, 236, 61, 13));
                g.FillRectangle(fillSel, local);
            }

            if (mostrarEtiqueta && !string.IsNullOrEmpty(codigo))
            {
                using var f = new Font("Segoe UI", 6.2F, FontStyle.Bold);
                var sz = g.MeasureString(codigo, f);
                var tagRect = new RectangleF(local.Right - sz.Width - 4, local.Top + 1, sz.Width + 3, Math.Max(11, sz.Height - 1));
                using var brBg = new SolidBrush(selecionado ? Paleta.Vermelho : Color.FromArgb(200, 40, 25, 18));
                g.FillRectangle(brBg, tagRect);
                g.DrawString(codigo, f, Brushes.White, tagRect.X + 1.5f, tagRect.Y);
            }

            g.Restore(state);
        }

        // ----------------- Interação com os 20 dedos -----------------

        private void picImpRolada_MouseClick(object sender, MouseEventArgs e)
        {
            if (sender is PictureBox pic && pic.Tag is string codigo)
            {
                _codigoSelecionado = codigo;
                AtualizarDestaqueSelecionado();
            }
        }

        private void picImpRolada_DoubleClick(object sender, EventArgs e)
        {
            if (sender is PictureBox pic && pic.Tag is string codigo && _slots.TryGetValue(codigo, out var slot))
            {
                AbrirEditorIndividual(slot.Modelo);
            }
        }

        private void picSlap_MouseClick(object sender, MouseEventArgs e)
        {
            if (sender is not PictureBox pic || pic.Tag is not string grupo) return;
            foreach (var slot in _slots.Values.Where(s => s.GrupoSlap == grupo))
            {
                var r = slot.RectSlapRel;
                var rect = new Rectangle(
                    (int)(r.X * pic.ClientSize.Width),
                    (int)(r.Y * pic.ClientSize.Height),
                    (int)(r.Width * pic.ClientSize.Width),
                    (int)(r.Height * pic.ClientSize.Height));
                if (rect.Contains(e.Location))
                {
                    _codigoSelecionado = slot.Codigo;
                    AtualizarDestaqueSelecionado();
                    break;
                }
            }
        }

        private void picSlap_DoubleClick(object sender, EventArgs e)
        {
            if (_slots.TryGetValue(_codigoSelecionado, out var slot))
                AbrirEditorIndividual(slot.Modelo);
        }

        private void chkImp_CheckedChanged(object sender, EventArgs e)
        {
            AtualizarResumoQualidade();
        }

        private void cmbPadrao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (sender is ComboBox cmb && cmb.Tag is string codigo && _slots.TryGetValue(codigo, out var slot))
            {
                slot.Modelo.Padrao = cmb.SelectedItem?.ToString() ?? "W";
                AtualizarResumoQualidade();
            }
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            if (sender is Label lbl && lbl.Tag is string codigo && _slots.TryGetValue(codigo, out var slot))
            {
                slot.Modelo.Status = string.Equals(slot.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase) ? "Alerta" : "OK";
                AtualizarBarraSlot(slot);
                AtualizarResumoQualidade();
            }
        }

        private void AbrirEditorIndividual(ImpressaoDedo imp)
        {
            if (imp == null) return;
            var todas = _slots.Values.Select(s => s.Modelo).Where(m => m != null).ToList();
            using var editor = new EditorImpressaoForm(imp, _caso.Id, _peritoAtual, todas);
            PeritoDashboardForm.AjustarDialogoDentroDoPai(editor, this, 48, 42);
            if (editor.ShowDialog(this) == DialogResult.OK)
            {
                AtualizarDestaqueSelecionado();
                AtualizarResumoQualidade();
            }
        }

        // ----------------- Barra superior -----------------

        private void btnPesquisarRegistos_Click(object sender, EventArgs e)
        {
            string termo = (txtRegistoId.Text ?? string.Empty).Trim();
            MessageBox.Show($"Registo activo: {_caso.Id}\nIncidente / Dossiê: {_caso.DossierId}\nFiltro solicitado: {termo}",
                "SIBINAC — Pesquisar Registos", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnNavAnterior_Click(object sender, EventArgs e)
        {
            int idx = Array.IndexOf(OrdemCodigos, _codigoSelecionado);
            idx = (idx <= 0) ? OrdemCodigos.Length - 1 : idx - 1;
            _codigoSelecionado = OrdemCodigos[idx];
            AtualizarDestaqueSelecionado();
        }

        private void btnNavProximo_Click(object sender, EventArgs e)
        {
            int idx = Array.IndexOf(OrdemCodigos, _codigoSelecionado);
            idx = (idx < 0 || idx >= OrdemCodigos.Length - 1) ? 0 : idx + 1;
            _codigoSelecionado = OrdemCodigos[idx];
            AtualizarDestaqueSelecionado();
        }

        private void btnReverterHistorico_Click(object sender, EventArgs e)
        {
            tabAnalise.SelectedTab = tabHistoricoFluxo;
        }

        private void btnExportarRelatorio_Click(object sender, EventArgs e)
        {
            if (!_slots.TryGetValue(_codigoSelecionado, out var slot)) return;
            using var sfd = new SaveFileDialog
            {
                Title = $"Exportar impressão {slot.Codigo}",
                Filter = "Imagem PNG (*.png)|*.png|Imagem JPEG (*.jpg)|*.jpg",
                FileName = $"{_caso.Id}_{slot.Codigo}.png"
            };
            if (sfd.ShowDialog(this) != DialogResult.OK) return;

            using var bmp = new Bitmap(320, 380);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                DesenharTexturaImpressao(g, new Rectangle(12, 12, 296, 356), slot.Modelo, slot.Codigo.GetHashCode(), slot.IsPlano);
                if (_mostrarDelimitadores)
                    DesenharDelimitadorEncaixado(g, new Rectangle(12, 12, 296, 356), slot.Modelo.AnguloRotacao, false, true, slot.Codigo);
            }
            var fmt = sfd.FileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ? ImageFormat.Jpeg : ImageFormat.Png;
            bmp.Save(sfd.FileName, fmt);
            MessageBox.Show($"Impressão {slot.Codigo} exportada com sucesso.", "SIBINAC — Exportação", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnImprimirBoletim_Click(object sender, EventArgs e)
        {
            int ok = _slots.Values.Count(s => string.Equals(s.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase));
            MessageBox.Show($"Resumo para impressão — Boletim {_caso.Id}\nDossiê: {_caso.DossierId}\nImpressões validadas: {ok}/20\nPerito: {_peritoAtual}",
                "SIBINAC — Imprimir Ficha", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAlternarOrdem_Click(object sender, EventArgs e)
        {
            DefinirModoVista(!_modoPilha);
        }

        private void btnModoCartao_Click(object sender, EventArgs e) => DefinirModoVista(false);
        private void btnModoPilha_Click(object sender, EventArgs e) => DefinirModoVista(true);

        private void DefinirModoVista(bool pilha)
        {
            _modoPilha = pilha;
            tblGridDedos.Visible = !pilha;
            pnlModoPilha.Visible = pilha;
            btnModoCartao.BackColor = pilha ? Color.White : Paleta.Vermelho;
            btnModoCartao.ForeColor = pilha ? Paleta.CastanhoPetroleo : Color.White;
            btnModoPilha.BackColor = pilha ? Paleta.Vermelho : Color.White;
            btnModoPilha.ForeColor = pilha ? Color.White : Paleta.CastanhoPetroleo;
            AtualizarDestaqueSelecionado();
        }

        private void cmbFiltroRoladas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string f = cmbFiltroRoladas.SelectedItem?.ToString() ?? "Todas";
            foreach (var s in _slots.Values.Where(x => !x.IsPlano))
            {
                bool visivel = f == "Todas"
                    || (f == "Com alerta" && !string.Equals(s.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase))
                    || (f == "Baixa qualidade" && s.Modelo.QualidadeNFIQ < 120)
                    || (f == "OK" && string.Equals(s.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase));
                if (s.PicRolada?.Parent != null) s.PicRolada.Parent.Visible = visivel;
            }
        }

        private void cmbFiltroPlanas_SelectedIndexChanged(object sender, EventArgs e)
        {
            string f = cmbFiltroPlanas.SelectedItem?.ToString() ?? "Todas";
            pnlBlocoSlapEsq.Visible = f == "Todas" || f == "Mão Esquerda";
            pnlBlocoSlapCentro.Visible = f == "Todas" || f == "Polegares";
            pnlBlocoSlapDir.Visible = f == "Todas" || f == "Mão Direita";
        }

        // ----------------- Barra lateral -----------------

        private void btnToolGrade_Click(object sender, EventArgs e) => DefinirModoVista(false);
        private void btnToolZoomMais_Click(object sender, EventArgs e) { _zoomPilha = Math.Min(2.0f, _zoomPilha + 0.15f); DefinirModoVista(true); }
        private void btnToolZoomMenos_Click(object sender, EventArgs e) { _zoomPilha = Math.Max(0.6f, _zoomPilha - 0.15f); DefinirModoVista(true); }

        private void btnToolEditar_Click(object sender, EventArgs e)
        {
            if (_slots.TryGetValue(_codigoSelecionado, out var slot))
                AbrirEditorIndividual(slot.Modelo);
        }

        private void btnToolRodar_Click(object sender, EventArgs e)
        {
            if (_slots.TryGetValue(_codigoSelecionado, out var slot))
            {
                slot.Modelo.AnguloRotacao = (slot.Modelo.AnguloRotacao + 90f) % 360f;
                RedesenharTudo();
            }
        }

        private void btnToolDelimitadores_Click(object sender, EventArgs e)
        {
            _mostrarDelimitadores = !_mostrarDelimitadores;
            RedesenharTudo();
        }

        private void btnToolAjustar_Click(object sender, EventArgs e)
        {
            foreach (var slot in _slots.Values)
                slot.Modelo.AnguloRotacao = slot.AnguloPadrao;
            _mostrarDelimitadores = true;
            RedesenharTudo();
        }

        // ----------------- Rodapé -----------------

        private void btnControloQualidade_Click(object sender, EventArgs e)
        {
            int ok = _slots.Values.Count(s => string.Equals(s.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase));
            int alerta = _slots.Count - ok;
            int baixaQ = _slots.Values.Count(s => s.Modelo.QualidadeNFIQ < 80);
            MessageBox.Show($"Relatório de Controlo de Qualidade (20 impressões):\n• OK: {ok}\n• Com alerta: {alerta}\n• Qualidade < 80: {baixaQ}",
                "SIBINAC — Controlo de Qualidade", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAlterarIncidenteId_Click(object sender, EventArgs e)
        {
            using var dlg = new Form
            {
                Text = "Alterar ID do Incidente",
                ClientSize = new Size(360, 120),
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };
            var lbl = new Label { Text = "Novo ID de Incidente / Dossiê:", Location = new Point(14, 16), AutoSize = true };
            var txt = new TextBox { Text = txtIncidenteId.Text, Location = new Point(14, 40), Size = new Size(330, 24) };
            var btnOk = new Button { Text = "Aplicar", DialogResult = DialogResult.OK, Location = new Point(182, 78), Size = new Size(78, 28) };
            var btnCanc = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(266, 78), Size = new Size(78, 28) };
            dlg.Controls.AddRange(new Control[] { lbl, txt, btnOk, btnCanc });
            dlg.AcceptButton = btnOk;
            dlg.CancelButton = btnCanc;
            if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(txt.Text))
            {
                _caso.DossierId = txt.Text.Trim();
                txtIncidenteId.Text = _caso.DossierId;
                picSlapEsq.Invalidate();
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            cmbFiltroRoladas.SelectedIndex = 0;
            cmbFiltroPlanas.SelectedIndex = 0;
            _codigoSelecionado = "f1";
            _zoomPilha = 1.0f;
            DefinirModoVista(false);
        }

        private void btnCompararCandidatos_Click(object sender, EventArgs e)
        {
            using var formComp = new ComparacaoBiometricaForm(_caso, _peritoAtual);
            PeritoDashboardForm.AjustarDialogoDentroDoPai(formComp, this, 48, 42);
            formComp.ShowDialog(this);
        }

        private void btnDetalhesTransacao_Click(object sender, EventArgs e)
        {
            using var formDet = new DetalhesTransacaoForm(_caso);
            PeritoDashboardForm.AjustarDialogoDentroDoPai(formDet, this, 64, 52);
            formDet.ShowDialog(this);
        }

        private void btnParametrosPesquisa_Click(object sender, EventArgs e)
        {
            using var formParam = new ParametrosPesquisaForm();
            PeritoDashboardForm.AjustarDialogoDentroDoPai(formParam, this, 48, 42);
            if (formParam.ShowDialog(this) == DialogResult.OK)
            {
                _limiarScorePesquisa = formParam.LimiarScore;
                _rotacaoMaximaPesquisa = formParam.RotacaoMaximaGraus;
                MessageBox.Show($"Parâmetros aplicados: Modo={formParam.ModoPesquisa} | Score={_limiarScorePesquisa} | Rotação=±{_rotacaoMaximaPesquisa}°.",
                    "SIBINAC — Parâmetros de Pesquisa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAprovarSalvar_Click(object sender, EventArgs e)
        {
            GuardarDemograficosNoModelo();
            DatabaseService.ConcluirAnalisePericial(_caso, _peritoAtual, "Concluído", "Análise pericial concluída.");
            MessageBox.Show($"Análise pericial do boletim {_caso.Id} guardada com sucesso.",
                "SIBINAC — Guardar", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void AtualizarResumoQualidade()
        {
            int selecionadas = _slots.Values.Count(s => s.Chk?.Checked ?? true);
            int ok = _slots.Values.Count(s => string.Equals(s.Modelo.Status, "OK", StringComparison.OrdinalIgnoreCase) && s.Modelo.QualidadeNFIQ >= 80);
            lblResumoQualidade.Text = $"Controlo de qualidade: {ok}/20 OK  |  {selecionadas}/20 marcadas  |  Foco: {_codigoSelecionado}";
        }

        // ----------------- Abas auxiliares (Descrições, Símbolos, Tipo 1, Ligações, Histórico) -----------------

        private void MontarFormularioDemograficos()
        {
            pnlDemograficosContainer.Controls.Clear();
            var lblSecao = new Label
            {
                Text = "Descrições e Dados Demográficos",
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                ForeColor = Paleta.CastanhoPetroleo,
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
                ("Tipo de Registo", _cmbTipoRegisto),
                ("Procurado", _cmbProcurado),
                ("Número de Auto", _txtNumeroAuto),
                ("Número de Processo", _txtNumeroProcesso),
                ("Nome Completo", _txtNomeCompleto),
                ("Alcunha", _txtAlcunha),
                ("Nome do Pai", _txtNomePai),
                ("Nome da Mãe", _txtNomeMae),
                ("Data de Nascimento", _txtDataNascimento),
                ("Número de BI", _txtNumeroBI),
                ("Nacionalidade", _cmbNacionalidade),
                ("Naturalidade", _txtNaturalidade),
                ("Província", _cmbProvincia),
                ("Distrito", _txtDistrito),
                ("Residência", _txtResidencia),
                ("Estado Civil", _cmbEstadoCivil),
                ("Sexo", _cmbSexo),
                ("Classificação do Crime", _cmbClassificacaoCrime),
                ("Local de Captura", _txtLocalCaptura),
                ("Data de Captura", _txtDataCaptura),
                ("Identidade Real", _txtIdentidadeReal),
                ("Comentários", _txtComentarios),
                ("Referência", _txtReferencia)
            };

            int y = 46;
            foreach (var l in linhas)
            {
                pnlDemograficosContainer.Controls.Add(new Label
                {
                    Text = l.Rotulo,
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                    ForeColor = Paleta.Texto,
                    Location = new Point(20, y + 3),
                    Size = new Size(210, 20)
                });
                l.Controlo.Location = new Point(240, y);
                l.Controlo.Size = new Size(560, 24);
                pnlDemograficosContainer.Controls.Add(l.Controlo);
                y += 30;
            }

            _chkEurodac = new CheckBox
            {
                Text = "Enviar para Base Integrada Externa",
                Checked = _caso.EnviarEurodac,
                Location = new Point(240, y + 4),
                AutoSize = true
            };
            pnlDemograficosContainer.Controls.Add(_chkEurodac);
        }

        private ComboBox CriarCombo(string padrao, string[] opcoes, string valorAtual)
        {
            var cmb = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9F) };
            cmb.Items.AddRange(opcoes);
            cmb.SelectedItem = valorAtual;
            if (cmb.SelectedIndex < 0) cmb.SelectedItem = padrao;
            if (cmb.SelectedIndex < 0 && cmb.Items.Count > 0) cmb.SelectedIndex = 0;
            return cmb;
        }

        private TextBox CriarTexto(string valor) => new TextBox { Text = valor ?? string.Empty, Font = new Font("Segoe UI", 9F) };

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

        private void MontarTabelaSimbolos()
        {
            dgvSimbolos.Columns.Clear();
            dgvSimbolos.Columns.Add("Tipo", "Tipo");
            dgvSimbolos.Columns.Add("Localizacao", "Localização Corporal");
            dgvSimbolos.Columns.Add("Descricao", "Descrição");
            dgvSimbolos.Rows.Add("Sem registos", "—", "Nenhuma marca particular, cicatriz ou tatuagem associada.");
        }

        private void MontarTabelaTipo1()
        {
            dgvTipo1.Columns.Clear();
            dgvTipo1.Columns.Add("Campo", "Campo NIST Tipo-1");
            dgvTipo1.Columns.Add("Valor", "Valor Registado");
            dgvTipo1.Rows.Add("Tipo de Transacção (1.004)", _caso.TypeOfTrans);
            dgvTipo1.Rows.Add("Data (1.005)", _caso.DataSubmissao.ToString("dd/MM/yyyy"));
            dgvTipo1.Rows.Add("Prioridade (1.006)", _caso.Prioridade.ToString());
            dgvTipo1.Rows.Add("Agência Destino (1.007)", _caso.DestAgency);
            dgvTipo1.Rows.Add("Agência Origem (1.008)", _caso.OrigAgency);
            dgvTipo1.Rows.Add("N.º Controlo Trans. (1.009)", _caso.TransControlNum);
            dgvTipo1.Rows.Add("Ref. Controlo Trans. (1.010)", _caso.TransControlRef);
            dgvTipo1.Rows.Add("Resolução de Digitalização (1.011)", _caso.ScanRes);
            dgvTipo1.Rows.Add("Resolução de Transmissão (1.012)", _caso.TransRes);
        }

        private void MontarTabelaLigacoes()
        {
            dgvLigacoes.Columns.Clear();
            dgvLigacoes.Columns.Add("Pos", "#");
            dgvLigacoes.Columns.Add("Candidato", "ID Candidato / Ligação");
            dgvLigacoes.Columns.Add("Score", "Pontuação");
            dgvLigacoes.Columns.Add("Decisao", "Decisão");
            if (_caso.Candidatos != null && _caso.Candidatos.Count > 0)
            {
                foreach (var c in _caso.Candidatos)
                    dgvLigacoes.Rows.Add(c.Posicao, c.IdCandidato, c.Score, c.EstadoDecisao);
            }
            else
            {
                dgvLigacoes.Rows.Add("—", "Sem ligações externas", "—", "Pendente");
            }
        }

        private void MontarTabelaHistoricoFluxo()
        {
            dgvHistoricoFluxo.Columns.Clear();
            dgvHistoricoFluxo.Columns.Add("De", "De");
            dgvHistoricoFluxo.Columns.Add("Para", "Para");
            dgvHistoricoFluxo.Columns.Add("Evento", "Evento");
            dgvHistoricoFluxo.Columns.Add("Operador", "Operador");
            dgvHistoricoFluxo.Columns.Add("Estacao", "Estação");
            dgvHistoricoFluxo.Columns.Add("DataHora", "Data / Hora");
            dgvHistoricoFluxo.Columns.Add("Duracao", "Duração");

            var hist = _caso.DetalhesTransacao?.HistoricoWorkflow;
            if (hist != null && hist.Count > 0)
            {
                foreach (var h in hist)
                    dgvHistoricoFluxo.Rows.Add(h.From, h.To, h.Event, h.Operator, h.Host, h.DataHora.ToString("dd/MM/yyyy HH:mm"), h.Duracao);
            }
            else
            {
                dgvHistoricoFluxo.Rows.Add("Captura", "Controlo Qualidade", "Submissão inicial", _caso.UsuarioOperador ?? _peritoAtual, "ntl-frt01", _caso.DataSubmissao.ToString("dd/MM/yyyy HH:mm"), "00:00");
            }
        }
    }
}
