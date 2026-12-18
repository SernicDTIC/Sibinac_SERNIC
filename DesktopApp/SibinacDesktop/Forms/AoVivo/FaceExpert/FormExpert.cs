using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo;
using SibinacDesktop.Models;
using SibinacDesktop.Services;
using CasoExpert = SibinacDesktop.Models.CasoFaceExpert;

namespace SibinacDesktop.Forms.AoVivo.FaceExpert;

public partial class FormExpert : Form
{
    private sealed class IdentidadeExpert
    {
        public string Nome { get; set; }
        public string Codigo { get; set; }
        public string Estado { get; set; }
        public int Correspondencias { get; set; }
        public Color Cor { get; set; }
        public RegistoAquisicaoAoVivo Registo { get; set; }
        public byte[] FotoFrontalBytes { get; set; }
    }

    private readonly Usuario _utilizador;
    private readonly List<CasoExpert> _casos;
    private readonly List<IdentidadeExpert> _identidades;
    private readonly Dictionary<string, Button> _botoesNavegacao;
    private readonly Dictionary<string, Panel> _vistas;
    private Label _lblCasosAtivos;
    private DataGridView _dgvResumo;

    public FormExpert()
        : this(null)
    {
    }

    public FormExpert(Usuario utilizador)
    {
        _utilizador = utilizador;
        _botoesNavegacao = new Dictionary<string, Button>(StringComparer.OrdinalIgnoreCase);
        _vistas = new Dictionary<string, Panel>(StringComparer.OrdinalIgnoreCase);
        _casos = DatabaseService.ListarCasosFaceExpert();
        _identidades = CriarIdentidadesDemo();

        InitializeComponent();
        ConfigurarInterfaceDinamica();
        EstiloSibinac.AplicarBase(this);
        PopularDados();
        MostrarVista("Painel");
    }

    private static List<IdentidadeExpert> CriarIdentidadesDemo()
    {
        try
        {
            var capturados = AquisicaoStorageService.ListarRegistos(true);
            if (capturados != null && capturados.Count > 0)
            {
                var reais = new List<IdentidadeExpert>();
                Color[] cores = { Paleta.Vermelho, Paleta.Dourado, Paleta.Ciano, Paleta.Sucesso, Paleta.VermelhoEscuro, Paleta.CianoLogo };
                for (int i = 0; i < capturados.Count; i++)
                {
                    var r = capturados[i];
                    byte[] fotoFrontal = null;
                    if (r.Capturas != null && r.Capturas.TryGetValue(EtapaAquisicao.FaceFrontal, out var cap) && cap?.PngBytes?.Length > 0)
                    {
                        fotoFrontal = cap.PngBytes;
                    }
                    reais.Add(new IdentidadeExpert
                    {
                        Nome = string.IsNullOrWhiteSpace(r.NomeCompleto) ? r.NumeroRegisto : r.NomeCompleto,
                        Codigo = r.NumeroRegisto,
                        Estado = r.EstadoSincronizacao == "SincronizadoCentral" ? "Aquisição ao Vivo" : "Offline Local",
                        Correspondencias = 0,
                        Cor = cores[i % cores.Length],
                        Registo = r,
                        FotoFrontalBytes = fotoFrontal
                    });
                }
                return reais;
            }
        }
        catch { }

        return new List<IdentidadeExpert>
        {
            new IdentidadeExpert { Nome = "Identidade 01", Codigo = "ID-984210", Estado = "Demonstração", Correspondencias = 3, Cor = Paleta.Vermelho },
            new IdentidadeExpert { Nome = "Identidade 02", Codigo = "ID-731808", Estado = "Demonstração", Correspondencias = 2, Cor = Paleta.Dourado },
            new IdentidadeExpert { Nome = "Identidade 03", Codigo = "ID-625194", Estado = "Demonstração", Correspondencias = 5, Cor = Paleta.Ciano },
            new IdentidadeExpert { Nome = "Identidade 04", Codigo = "ID-448772", Estado = "Demonstração", Correspondencias = 1, Cor = Paleta.Sucesso },
            new IdentidadeExpert { Nome = "Identidade 05", Codigo = "ID-217633", Estado = "Demonstração", Correspondencias = 4, Cor = Paleta.VermelhoEscuro },
            new IdentidadeExpert { Nome = "Identidade 06", Codigo = "ID-109544", Estado = "Demonstração", Correspondencias = 2, Cor = Paleta.CianoLogo }
        };
    }

    private void ConfigurarInterfaceDinamica()
    {
        BackColor = Paleta.FundoApp;
        pnlTopo.BackColor = Paleta.CastanhoPetroleo;
        pnlNavegacao.BackColor = Paleta.CastanhoPetroleo;
        pnlConteudo.BackColor = Paleta.FundoApp;
        pnlCabecalho.BackColor = Paleta.Cartao;

        lblMarca.ForeColor = Paleta.Dourado;
        lblUtilizador.Text = _utilizador?.NomeExibicao ?? "Utilizador";
        lblTituloVista.ForeColor = Paleta.Texto;
        lblSubtituloVista.ForeColor = Paleta.TextoSuave;

        btnTerminar.BackColor = Paleta.Vermelho;
        btnTerminar.FlatAppearance.MouseOverBackColor = Misturar(Paleta.Vermelho, Color.White, 0.12f);
        btnTerminar.Click += (s, e) => Close();

        btnPesquisar.BackColor = Paleta.CastanhoPetroleo;
        btnPesquisar.FlatAppearance.MouseOverBackColor = Misturar(Paleta.CastanhoPetroleo, Color.White, 0.12f);
        btnPesquisar.Click += (s, e) => AplicarPesquisa();

        btnNovoCaso.BackColor = Paleta.Vermelho;
        btnNovoCaso.FlatAppearance.MouseOverBackColor = Misturar(Paleta.Vermelho, Color.White, 0.12f);
        btnNovoCaso.Click += BtnNovoCaso_Click;

        txtPesquisa.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                AplicarPesquisa();
            }
        };

        _vistas["Painel"] = pnlPainel;
        _vistas["Casos"] = pnlCasos;
        _vistas["Identidades"] = pnlIdentidades;
        _vistas["Lineups"] = pnlLineups;

        CriarNavegacao();
        CriarPainelPrincipal();
        CriarVistaCasos();
        CriarVistaIdentidades();
        CriarVistaLineups();

        Resize += (s, e) =>
        {
            lblUtilizador.Location = new Point(Math.Max(250, Width - 330), 21);
            btnTerminar.Location = new Point(Math.Max(450, Width - 96), 17);
        };
    }

    private void CriarNavegacao()
    {
        Label lblSecao = CriarRotulo("ÁREA DE TRABALHO", 8, FontStyle.Bold, Paleta.Dourado);
        lblSecao.Location = new Point(18, 22);
        lblSecao.AutoSize = true;
        pnlNavegacao.Controls.Add(lblSecao);

        string[] itens =
        {
            "Painel|",
            "Casos|",
            "Identidades|",
            "Lineups|"
        };

        int y = 54;
        foreach (string item in itens)
        {
            string[] partes = item.Split('|');
            Button botao = CriarBotaoNavegacao(partes[0], partes[1]);
            botao.Location = new Point(12, y);
            botao.Size = new Size(196, 48);
            botao.Click += (s, e) => MostrarVista(partes[0]);
            pnlNavegacao.Controls.Add(botao);
            _botoesNavegacao[partes[0]] = botao;
            y += 54;
        }

        Panel pnlAviso = CriarPainel(Color.FromArgb(54, 33, 24), new DockStyle(), 0);
        pnlAviso.Dock = DockStyle.Bottom;
        pnlAviso.Height = 104;
        pnlAviso.Padding = new Padding(14);

        Label lblEstado = CriarRotulo("● SISTEMA OPERACIONAL", 8, FontStyle.Bold, Paleta.Sucesso);
        lblEstado.Location = new Point(14, 15);
        lblEstado.AutoSize = true;
        Label lblDescricao = CriarRotulo("Motor facial disponível\nÚltima sincronização: agora", 8, FontStyle.Regular, Color.FromArgb(220, 205, 190));
        lblDescricao.Location = new Point(14, 43);
        lblDescricao.Size = new Size(176, 42);
        pnlAviso.Controls.Add(lblEstado);
        pnlAviso.Controls.Add(lblDescricao);
        pnlNavegacao.Controls.Add(pnlAviso);
    }

    private void CriarPainelPrincipal()
    {
        flpMetricas = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 142,
            BackColor = Paleta.FundoApp,
            Padding = new Padding(22, 16, 10, 10)
        };
        Panel cartaoCasosAtivos = CriarCartaoMetrica("Casos ativos", "0", "Em análise e pendentes", Paleta.Vermelho);
        _lblCasosAtivos = (Label)cartaoCasosAtivos.Controls[0];
        flpMetricas.Controls.Add(cartaoCasosAtivos);
        flpMetricas.Controls.Add(CriarCartaoMetrica("Identidades", "Demo", "Dados ilustrativos", Paleta.Dourado));
        flpMetricas.Controls.Add(CriarCartaoMetrica("Correspondências", "Demo", "Sem análise biométrica", Paleta.Ciano));
        flpMetricas.Controls.Add(CriarCartaoMetrica("Lineups", "Demo", "Dados não persistidos", Paleta.Sucesso));

        Panel pnlResumo = CriarPainel(Paleta.Cartao, DockStyle.Fill, 0);
        pnlResumo.Padding = new Padding(22);

        Label lblResumo = CriarRotulo("Atividade recente", 13, FontStyle.Bold, Paleta.Texto);
        lblResumo.Location = new Point(22, 16);
        lblResumo.AutoSize = true;
        pnlResumo.Controls.Add(lblResumo);

        _dgvResumo = CriarTabelaCasos();
        _dgvResumo.Location = new Point(22, 48);
        _dgvResumo.Size = new Size(Math.Max(620, pnlResumo.Width - 44), 260);
        _dgvResumo.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        _dgvResumo.DataSource = _casos.Take(4).ToList();
        _dgvResumo.CellDoubleClick += (s, e) => AbrirDetalhesCaso(e.RowIndex);
        pnlResumo.Controls.Add(_dgvResumo);

        pnlPainel.Controls.Add(pnlResumo);
        pnlPainel.Controls.Add(flpMetricas);
    }

    private void CriarVistaCasos()
    {
        Panel pnlFiltros = CriarPainel(Paleta.Cartao, DockStyle.Top, 82);
        pnlFiltros.Padding = new Padding(18, 12, 18, 10);

        cmbEstado = CriarCombo(new[] { "Todos os estados", "Pendente", "Em análise", "Validado", "Concluído" }, new Point(18, 28));
        cmbPrioridade = CriarCombo(new[] { "Todas as prioridades", "Alta", "Média", "Baixa" }, new Point(230, 28));
        cmbOrigem = CriarCombo(new[] { "Todas as origens", "Aquisição ao Vivo", "Face Expert", "Portal SIBINAC" }, new Point(442, 28));

        Button btnFiltrar = CriarBotao("Aplicar filtros", Paleta.Vermelho, Color.White);
        btnFiltrar.Location = new Point(654, 27);
        btnFiltrar.Size = new Size(120, 28);
        btnFiltrar.Click += (s, e) => AplicarFiltros();

        Button btnLimpar = CriarBotao("Limpar", Paleta.FundoSuave, Paleta.Texto);
        btnLimpar.Location = new Point(782, 27);
        btnLimpar.Size = new Size(78, 28);
        btnLimpar.Click += (s, e) =>
        {
            cmbEstado.SelectedIndex = 0;
            cmbPrioridade.SelectedIndex = 0;
            cmbOrigem.SelectedIndex = 0;
            txtPesquisa.Clear();
            AplicarFiltros();
        };

        pnlFiltros.Controls.Add(cmbEstado);
        pnlFiltros.Controls.Add(cmbPrioridade);
        pnlFiltros.Controls.Add(cmbOrigem);
        pnlFiltros.Controls.Add(btnFiltrar);
        pnlFiltros.Controls.Add(btnLimpar);

        Panel pnlTabela = CriarPainel(Paleta.Cartao, DockStyle.Fill, 0);
        pnlTabela.Padding = new Padding(18);

        lblContagemCasos = CriarRotulo($"{_casos.Count} casos encontrados", 9, FontStyle.Bold, Paleta.TextoSuave);
        lblContagemCasos.Location = new Point(18, 12);
        lblContagemCasos.AutoSize = true;
        pnlTabela.Controls.Add(lblContagemCasos);

        dgvCasos = CriarTabelaCasos();
        dgvCasos.Location = new Point(18, 38);
        dgvCasos.Size = new Size(760, 430);
        dgvCasos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvCasos.DataSource = _casos;
        dgvCasos.CellDoubleClick += (s, e) => AbrirDetalhesCaso(e.RowIndex);
        pnlTabela.Controls.Add(dgvCasos);

        pnlCasos.Controls.Add(pnlTabela);
        pnlCasos.Controls.Add(pnlFiltros);
    }

    private void CriarVistaIdentidades()
    {
        Panel pnlContainer = CriarPainel(Paleta.FundoApp, DockStyle.Fill, 0);
        pnlContainer.AutoScroll = true;
        flpIdentidades = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Paleta.FundoApp,
            AutoScroll = true,
            Padding = new Padding(18, 18, 18, 18)
        };

        foreach (IdentidadeExpert identidade in _identidades)
        {
            flpIdentidades.Controls.Add(CriarCartaoIdentidade(identidade));
        }

        pnlContainer.Controls.Add(flpIdentidades);
        pnlIdentidades.Controls.Add(pnlContainer);
    }

    private void CriarVistaLineups()
    {
        TableLayoutPanel tabela = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Paleta.FundoApp,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(20)
        };
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tabela.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        tabela.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        tabela.Controls.Add(CriarCartaoLineup("Demonstração: FE-184", "4 candidatos de exemplo", "Sem dados reais", Paleta.Vermelho), 0, 0);
        tabela.Controls.Add(CriarCartaoLineup("Demonstração: FE-179", "6 candidatos de exemplo", "Sem dados reais", Paleta.Sucesso), 1, 0);
        tabela.Controls.Add(CriarCartaoLineup("Demonstração: FE-171", "5 candidatos de exemplo", "Sem dados reais", Paleta.Dourado), 0, 1);
        tabela.Controls.Add(CriarCartaoLineup("Lineup", "Gestão ainda indisponível", "Não persistido", Paleta.Ciano), 1, 1);
        pnlLineups.Controls.Add(tabela);
    }

    private void MostrarVista(string nome)
    {
        foreach (KeyValuePair<string, Panel> par in _vistas)
        {
            par.Value.Visible = string.Equals(par.Key, nome, StringComparison.OrdinalIgnoreCase);
        }

        foreach (KeyValuePair<string, Button> par in _botoesNavegacao)
        {
            bool ativo = string.Equals(par.Key, nome, StringComparison.OrdinalIgnoreCase);
            par.Value.BackColor = ativo ? Paleta.Vermelho : Color.Transparent;
            par.Value.ForeColor = ativo ? Color.White : Color.FromArgb(224, 211, 198);
        }

        string subtitulo;
        switch (nome)
        {
            case "Casos":
                subtitulo = "Gestão completa de processos de análise facial.";
                break;
            case "Identidades":
                subtitulo = "Consulta, validação e comparação de identidades.";
                break;
            case "Lineups":
                subtitulo = "Construção e revisão de apresentações comparativas.";
                break;
            default:
                subtitulo = "Visão operacional de casos, identidades e comparações faciais.";
                break;
        }

        lblTituloVista.Text = nome == "Painel" ? "Painel Face Expert" : "Face Expert — " + nome;
        lblSubtituloVista.Text = subtitulo;
        txtPesquisa.Visible = nome != "Lineups";
        btnPesquisar.Visible = nome != "Lineups";
        btnNovoCaso.Visible = nome == "Casos" || nome == "Painel";
    }

    private void PopularDados()
    {
        if (dgvCasos != null)
        {
            dgvCasos.DataSource = _casos;
        }
        if (_dgvResumo != null)
        {
            _dgvResumo.DataSource = _casos.Take(4).ToList();
        }
        if (lblContagemCasos != null)
        {
            lblContagemCasos.Text = $"{_casos.Count} casos encontrados";
        }
        if (_lblCasosAtivos != null)
        {
            _lblCasosAtivos.Text = _casos.Count(c => c.Estado == "Pendente" || c.Estado == "Em análise").ToString();
        }
    }

    private void AplicarPesquisa()
    {
        string termo = txtPesquisa.Text.Trim();
        if (string.IsNullOrEmpty(termo))
        {
            AplicarFiltros();
            return;
        }

        if (dgvCasos != null)
        {
            List<CasoExpert> resultados = _casos.Where(c =>
                c.Codigo.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0 ||
                c.Tipo.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0 ||
                c.Responsavel.IndexOf(termo, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            dgvCasos.DataSource = resultados;
            lblContagemCasos.Text = $"{resultados.Count} casos encontrados";
            MostrarVista("Casos");
        }
    }

    private void AplicarFiltros()
    {
        IEnumerable<CasoExpert> consulta = _casos;
        if (cmbEstado.SelectedIndex > 0)
        {
            consulta = consulta.Where(c => c.Estado == cmbEstado.SelectedItem.ToString());
        }
        if (cmbPrioridade.SelectedIndex > 0)
        {
            consulta = consulta.Where(c => c.Prioridade == cmbPrioridade.SelectedItem.ToString());
        }
        if (cmbOrigem.SelectedIndex > 0)
        {
            consulta = consulta.Where(c => c.Origem == cmbOrigem.SelectedItem.ToString());
        }

        List<CasoExpert> resultado = consulta.ToList();
        dgvCasos.DataSource = resultado;
        lblContagemCasos.Text = $"{resultado.Count} casos encontrados";
    }

    private void BtnNovoCaso_Click(object sender, EventArgs e)
    {
        using FormNovoCaso novoCaso = new FormNovoCaso();
        if (novoCaso.ShowDialog(this) == DialogResult.OK)
        {
            if (!DatabaseService.CriarCasoFaceExpert(novoCaso.CasoCriado))
            {
                MessageBox.Show("Já existe um caso com esse código.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _casos.Insert(0, novoCaso.CasoCriado);
            PopularDados();
            MostrarVista("Casos");
            MessageBox.Show("Caso criado com sucesso.", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void AbrirDetalhesCaso(int indice)
    {
        if (indice < 0 || dgvCasos?.DataSource is not List<CasoExpert> casos || indice >= casos.Count)
        {
            return;
        }

        using FormDetalhesCaso detalhes = new FormDetalhesCaso(casos[indice]);
        detalhes.ShowDialog(this);
    }

    private DataGridView CriarTabelaCasos()
    {
        DataGridView tabela = new DataGridView
        {
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Paleta.Cartao,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            ColumnHeadersHeight = 38,
            EnableHeadersVisualStyles = false,
            MultiSelect = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            RowTemplate = { Height = 38 },
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        tabela.ColumnHeadersDefaultCellStyle.BackColor = Paleta.CastanhoPetroleo;
        tabela.ColumnHeadersDefaultCellStyle.ForeColor = Paleta.Dourado;
        tabela.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        tabela.DefaultCellStyle.Font = new Font("Segoe UI", 8.7F);
        tabela.DefaultCellStyle.ForeColor = Paleta.Texto;
        tabela.DefaultCellStyle.SelectionBackColor = Paleta.VermelhoEscuro;
        tabela.DefaultCellStyle.SelectionForeColor = Color.White;
        tabela.AlternatingRowsDefaultCellStyle.BackColor = Paleta.FundoAvinado;

        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Código", DataPropertyName = "Codigo", FillWeight = 115 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tipo", DataPropertyName = "Tipo", FillWeight = 120 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Estado", DataPropertyName = "Estado", FillWeight = 90 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Prioridade", DataPropertyName = "Prioridade", FillWeight = 72 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Responsável", DataPropertyName = "Responsavel", FillWeight = 110 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Origem", DataPropertyName = "Origem", FillWeight = 115 });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Criado", DataPropertyName = "CriadoEm", FillWeight = 95, DefaultCellStyle = { Format = "dd/MM/yyyy HH:mm" } });
        tabela.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "IDs", DataPropertyName = "Identidades", FillWeight = 45 });
        return tabela;
    }

    private Panel CriarCartaoMetrica(string titulo, string valor, string detalhe, Color cor)
    {
        Panel cartao = CriarPainel(Paleta.Cartao, new DockStyle(), 0);
        cartao.Margin = new Padding(0, 0, 14, 0);
        cartao.Size = new Size(215, 112);
        cartao.Paint += (s, e) =>
        {
            e.Graphics.FillRectangle(new SolidBrush(cor), 0, 0, 6, cartao.Height);
        };

        Label lblValor = CriarRotulo(valor, 24, FontStyle.Bold, cor);
        lblValor.Location = new Point(18, 10);
        lblValor.AutoSize = true;
        Label lblTitulo = CriarRotulo(titulo, 9, FontStyle.Bold, Paleta.Texto);
        lblTitulo.Location = new Point(18, 45);
        lblTitulo.AutoSize = true;
        Label lblDetalhe = CriarRotulo(detalhe, 8, FontStyle.Regular, Paleta.TextoSuave);
        lblDetalhe.Location = new Point(18, 69);
        lblDetalhe.Size = new Size(185, 30);
        cartao.Controls.Add(lblValor);
        cartao.Controls.Add(lblTitulo);
        cartao.Controls.Add(lblDetalhe);
        return cartao;
    }

    private Panel CriarCartaoIdentidade(IdentidadeExpert identidade)
    {
        Panel cartao = CriarPainel(Paleta.Cartao, new DockStyle(), 0);
        cartao.Margin = new Padding(0, 0, 14, 14);
        cartao.Size = new Size(260, 170);

        PictureBox avatar = new PictureBox
        {
            Location = new Point(18, 18),
            Size = new Size(70, 70),
            BackColor = identidade.FotoFrontalBytes != null && identidade.FotoFrontalBytes.Length > 0
                ? Color.FromArgb(245, 240, 235)
                : identidade.Cor,
            SizeMode = PictureBoxSizeMode.Zoom,
            BorderStyle = BorderStyle.FixedSingle
        };
        if (identidade.FotoFrontalBytes != null && identidade.FotoFrontalBytes.Length > 0)
        {
            try
            {
                using var ms = new MemoryStream(identidade.FotoFrontalBytes);
                using var tmp = Image.FromStream(ms);
                Image img = new Bitmap(tmp);
                avatar.Image = img;
                avatar.Disposed += (s, e) => img.Dispose();
            }
            catch
            {
                avatar.BackColor = identidade.Cor;
            }
        }
        if (avatar.Image == null)
        {
            avatar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using Font fonte = new Font("Segoe MDL2 Assets", 24, FontStyle.Regular);
                using SolidBrush pincel = new SolidBrush(Color.White);
                string icone = "\ue77b";
                SizeF tamanho = e.Graphics.MeasureString(icone, fonte);
                e.Graphics.DrawString(icone, fonte, pincel, (avatar.Width - tamanho.Width) / 2, (avatar.Height - tamanho.Height) / 2);
            };
        }

        Label lblNome = CriarRotulo(identidade.Nome, 11, FontStyle.Bold, Paleta.Texto);
        lblNome.Location = new Point(104, 22);
        lblNome.Size = new Size(138, 22);
        Label lblCodigo = CriarRotulo(identidade.Codigo, 8, FontStyle.Regular, Paleta.TextoSuave);
        lblCodigo.Location = new Point(104, 47);
        lblCodigo.AutoSize = true;
        Label lblEstado = CriarRotulo(identidade.Estado, 8, FontStyle.Bold, identidade.Cor);
        lblEstado.Location = new Point(104, 69);
        lblEstado.AutoSize = true;

        Label lblCorrespondencias = CriarRotulo($"{identidade.Correspondencias} correspondências", 9, FontStyle.Bold, Paleta.Texto);
        lblCorrespondencias.Location = new Point(18, 108);
        lblCorrespondencias.AutoSize = true;

        Button btnAbrir = CriarBotao("Abrir identidade", Paleta.CastanhoPetroleo, Color.White);
        btnAbrir.Location = new Point(18, 134);
        btnAbrir.Size = new Size(224, 26);
        btnAbrir.Click += (s, e) =>
        {
            using var frm = new FormIdentidadeExpert(identidade.Registo, identidade.Nome, identidade.Codigo, identidade.Estado);
            frm.ShowDialog(this);
        };

        cartao.Controls.Add(avatar);
        cartao.Controls.Add(lblNome);
        cartao.Controls.Add(lblCodigo);
        cartao.Controls.Add(lblEstado);
        cartao.Controls.Add(lblCorrespondencias);
        cartao.Controls.Add(btnAbrir);
        return cartao;
    }

    private Panel CriarCartaoLineup(string titulo, string candidatos, string estado, Color cor)
    {
        Panel cartao = CriarPainel(Paleta.Cartao, new DockStyle(), 0);
        cartao.Margin = new Padding(10);
        cartao.Padding = new Padding(20);

        Label lblTitulo = CriarRotulo(titulo, 14, FontStyle.Bold, Paleta.Texto);
        lblTitulo.Location = new Point(20, 18);
        lblTitulo.AutoSize = true;
        Label lblCandidatos = CriarRotulo(candidatos, 10, FontStyle.Regular, Paleta.TextoSuave);
        lblCandidatos.Location = new Point(20, 48);
        lblCandidatos.AutoSize = true;
        Label lblEstado = CriarRotulo(estado, 9, FontStyle.Bold, cor);
        lblEstado.Location = new Point(20, 78);
        lblEstado.AutoSize = true;
        Button btnAbrir = CriarBotao("Abrir", cor, Color.White);
        btnAbrir.Location = new Point(20, 112);
        btnAbrir.Size = new Size(110, 30);
        btnAbrir.Click += (s, e) => MessageBox.Show($"{titulo}\n{estado}", "Face Expert", MessageBoxButtons.OK, MessageBoxIcon.Information);

        cartao.Controls.Add(lblTitulo);
        cartao.Controls.Add(lblCandidatos);
        cartao.Controls.Add(lblEstado);
        cartao.Controls.Add(btnAbrir);
        return cartao;
    }

    private Button CriarBotaoNavegacao(string texto, string icone)
    {
        Button botao = CriarBotao($"{icone}   {texto}", Color.Transparent, Color.FromArgb(224, 211, 198));
        botao.FlatAppearance.BorderSize = 0;
        botao.FlatAppearance.MouseOverBackColor = Color.FromArgb(54, 33, 24);
        botao.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        botao.TextAlign = ContentAlignment.MiddleLeft;
        botao.Padding = new Padding(14, 0, 0, 0);
        return botao;
    }

    private ComboBox CriarCombo(string[] itens, Point local)
    {
        ComboBox combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Segoe UI", 8.5F),
            Location = local,
            Size = new Size(196, 26)
        };
        combo.Items.AddRange(itens);
        combo.SelectedIndex = 0;
        return combo;
    }

    private static Panel CriarPainel(Color cor, DockStyle dock, int altura)
    {
        Panel painel = new Panel
        {
            BackColor = cor,
            Dock = dock
        };
        if (altura > 0)
        {
            painel.Height = altura;
        }
        return painel;
    }

    private static Label CriarRotulo(string texto, float tamanho, FontStyle estilo, Color cor)
    {
        return new Label
        {
            Text = texto,
            Font = new Font("Segoe UI", tamanho, estilo),
            ForeColor = cor,
            BackColor = Color.Transparent
        };
    }

    private static Button CriarBotao(string texto, Color fundo, Color textoCor)
    {
        Button botao = new Button
        {
            Text = texto,
            BackColor = fundo,
            ForeColor = textoCor,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        botao.FlatAppearance.BorderSize = 0;
        botao.FlatAppearance.MouseOverBackColor = fundo == Color.Transparent ? Color.FromArgb(54, 33, 24) : Misturar(fundo, Color.White, 0.12f);
        return botao;
    }

    private static Color Misturar(Color primeiro, Color segundo, float proporcao)
    {
        return Color.FromArgb(
            (int)(primeiro.R + (segundo.R - primeiro.R) * proporcao),
            (int)(primeiro.G + (segundo.G - primeiro.G) * proporcao),
            (int)(primeiro.B + (segundo.B - primeiro.B) * proporcao));
    }
}
