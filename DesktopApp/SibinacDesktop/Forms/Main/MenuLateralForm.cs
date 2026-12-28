using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Main;

public partial class MenuLateralForm : Form
{
    private static readonly Color CorTopoAbas = SibinacDesktop.Controls.Paleta.FundoAvinado;

    private static readonly Color CorAbasAtiva = SibinacDesktop.Controls.Paleta.Dourado;

    private static readonly Color CorFundoSidebar = SibinacDesktop.Controls.Paleta.CastanhoPetroleo;

    private static readonly Color CorFundoSidebarAtivo = SibinacDesktop.Controls.Paleta.Vermelho;

    private const int LarguraForm = AreaAplicacao.LarguraAppBar;

    private readonly AuthApiService _authApi;

    private readonly ServidoresLocais _servidoresLocais;

    private readonly BotaoMenuLateral[] _slotsOpcoes;

    private string _categoriaAtual = "Gerenciador";

    private string _codigoOpcaoAtiva;

    private SplashScreenModulo _splashModulo;

    private static readonly Dictionary<string, List<ModuloSistema>> OpcoesPorCategoria = new Dictionary<string, List<ModuloSistema>>
    {
        ["Gerenciador"] = new List<ModuloSistema>
        {
            new ModuloSistema("GER-PAG-PRIN", "Página Principal", "Acesso à página principal do gerenciador.", "\ue80f"),
            new ModuloSistema("GER-MAN-DADOS", "Manutenção de Dados", "Manutenção e gestão de dados do sistema.", "\ue90f"),
            new ModuloSistema("GER-VIS-CENT", "Visualizador Central", "Consulta no visualizador central.", "\ue8a1"),
            new ModuloSistema("GER-PREF-USR", "Preferências do Usuário", "Configuração de preferências do usuário.", "\ue713")
        },
        ["Latente"] = new List<ModuloSistema>
        {
            new ModuloSistema("LAT-AQUIS-BOL", "Aquisição de Boletim", "Aquisição e registo de boletim de latentes.", "\ue896"),
            new ModuloSistema("LAT-PAG-PRIN", "Página Principal", "Acesso à página principal de latentes.", "\ue80f"),
            new ModuloSistema("LAT-MAN-DADOS", "Manutenção de Dados", "Manutenção de dados de impressões latentes.", "\ue90f"),
            new ModuloSistema("LAT-COMP-REG", "Comparar Registo", "Comparação de registos biométricos/latentes.", "\ue8c8")
        },
        ["Pessoa"] = new List<ModuloSistema>
        {
            new ModuloSistema("PES-PER-LAT", "Perito Latentes", "Módulo de análise de perito em latentes.", "\ue77b"),
            new ModuloSistema("PES-PAG-PRIN", "Página Principal", "Acesso à página principal de pessoa.", "\ue80f"),
            new ModuloSistema("PES-COMP-REG", "Comparar Registo", "Comparação de registos de pessoa.", "\ue8c8")
        },
        ["Ao Vivo"] = new List<ModuloSistema>
        {
            new ModuloSistema("VIVO-PAG-PRIN", "Página Principal", "Painel de entrada do módulo Ao Vivo.", "\ue80f"),
            new ModuloSistema("VIVO-AQUIS-LIVE", "Aquisição ao Vivo", "Captura biométrica e audiovisual em tempo real.", "\ue960"),
            new ModuloSistema("VIVO-FACE-EXPERT", "Face Expert", "Análise avançada e comparação facial em tempo real.", "\ue77b"),
            new ModuloSistema("VIVO-MONIT-TEMP", "Monitorização em Tempo Real", "Acompanhamento contínuo de sessões e eventos ao vivo.", "\ue9d9")
        }
    };

    private Panel pnlSidebar;

    private FlowLayoutPanel pnlCategorias;

    private BotaoMenuLateral btnCatGerenciador;

    private BotaoMenuLateral btnCatLatente;

    private BotaoMenuLateral btnCatPessoa;

    private BotaoMenuLateral btnCatAoVivo;

    private FlowLayoutPanel menuFlowlayout;

    private BotaoMenuLateral btnOptPaginaPrincipal;

    private BotaoMenuLateral btnOptManutencaoDados;

    private BotaoMenuLateral btnOptVisualizadorCentral;

    private BotaoMenuLateral btnOptPreferenciasUsuario;

    private Panel pnlRodape;

    private BotaoMenuLateral btnSair;

    private Label lblBadgeSync;

    private Label lblEstadoSessao;

    private Label lblUtilizador;

    private readonly ToolTip _toolTipSync = new ToolTip();

    public MenuLateralForm()
    {
        InitializeComponent();
        EstiloSibinac.AplicarBase(this);
        ConfigurarRenderizacao();
        _slotsOpcoes = new BotaoMenuLateral[4] { btnOptPaginaPrincipal, btnOptManutencaoDados, btnOptVisualizadorCentral, btnOptPreferenciasUsuario };
        VincularModulosAosBotoes("Gerenciador");
        AtualizarEstadoCategorias();
        ConfirmacaoFecho.Registar(this);
        ConfigurarBadgeSync();
    }

    private void ConfigurarBadgeSync()
    {
        if (lblBadgeSync == null) return;
        AplicarEstadoSync(OfflineSyncWorker.EstadoAtual);
        OfflineSyncWorker.EstadoAlterado += OnEstadoSyncAlterado;
        OfflineQueueService.FilaAlterada += OnFilaOfflineAlterada;
        lblBadgeSync.Click += (s, e) => OfflineSyncWorker.DispararAgora();
        FormClosed += (s, e) =>
        {
            OfflineSyncWorker.EstadoAlterado -= OnEstadoSyncAlterado;
            OfflineQueueService.FilaAlterada -= OnFilaOfflineAlterada;
            _toolTipSync.Dispose();
        };
    }

    private void OnEstadoSyncAlterado(EstadoSincronizacao estado)
    {
        InvokeIfRequired(() => AplicarEstadoSync(estado));
    }

    private void OnFilaOfflineAlterada(ResumoFilaOffline resumo)
    {
        InvokeIfRequired(() =>
        {
            var atual = OfflineSyncWorker.EstadoAtual;
            AplicarEstadoSync(new EstadoSincronizacao
            {
                Online = atual.Online,
                Sincronizando = atual.Sincronizando,
                Pendentes = resumo.Pendentes,
                Conflitos = resumo.Conflitos,
                Erros = resumo.Erros,
                UltimaVerificacaoUtc = atual.UltimaVerificacaoUtc
            });
        });
    }

    private void AplicarEstadoSync(EstadoSincronizacao estado)
    {
        if (lblBadgeSync == null || lblBadgeSync.IsDisposed || estado == null) return;

        if (estado.Sincronizando)
        {
            lblBadgeSync.BackColor = Color.FromArgb(29, 78, 216);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = estado.Pendentes > 0 ? $"↻ Sync ({estado.Pendentes})" : "↻ A sincronizar";
        }
        else if (!estado.Online)
        {
            lblBadgeSync.BackColor = Color.FromArgb(180, 83, 9);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = estado.Pendentes > 0 ? $"● Offline ({estado.Pendentes})" : "● Offline";
        }
        else if (estado.Conflitos > 0)
        {
            lblBadgeSync.BackColor = Color.FromArgb(161, 98, 7);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = $"⚠ Conflitos ({estado.Conflitos})";
        }
        else if (estado.Erros > 0)
        {
            lblBadgeSync.BackColor = Color.FromArgb(185, 28, 28);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = $"! Erros ({estado.Erros})";
        }
        else if (estado.Pendentes > 0)
        {
            lblBadgeSync.BackColor = Color.FromArgb(30, 64, 175);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = $"● Fila ({estado.Pendentes})";
        }
        else
        {
            lblBadgeSync.BackColor = Color.FromArgb(22, 101, 52);
            lblBadgeSync.ForeColor = Color.White;
            lblBadgeSync.Text = "● Online";
        }

        _toolTipSync.SetToolTip(lblBadgeSync, estado.ObterTextoBadge() + "\nClique para verificar/sincronizar agora.");
    }

    private void ConfigurarRenderizacao()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
        HabilitarDoubleBuffer(pnlSidebar);
        HabilitarDoubleBuffer(menuFlowlayout);
        HabilitarDoubleBuffer(pnlCategorias);
        HabilitarDoubleBuffer(pnlRodape);
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        pnlSidebar.BackColor = CorFundoSidebar;
        menuFlowlayout.BackColor = CorFundoSidebar;
        foreach (BotaoMenuLateral botao in _slotsOpcoes ?? Array.Empty<BotaoMenuLateral>())
        {
            botao.Width = LarguraForm - 20;
        }
    }

    private static void HabilitarDoubleBuffer(Control control)
    {
        if (control != null)
        {
            typeof(Control).InvokeMember("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.SetProperty, null, control, new object[1] { true });
        }
    }

    internal MenuLateralForm(AuthApiService authApi, ServidoresLocais servidoresLocais)
        : this()
    {
        _authApi = authApi ?? throw new ArgumentNullException("authApi");
        _servidoresLocais = servidoresLocais ?? throw new ArgumentNullException(nameof(servidoresLocais));
        Icon = CarregarIcone();
        ConfigurarPosicaoEsquerdaTela();
        SelecionarCategoria("Gerenciador");
        AtualizarEstadoSessao();
        _authApi.OnUtilizadorAutenticado += (Usuario u) =>
        {
            InvokeIfRequired(() =>
            {
                AtualizarEstadoSessao();
                SelecionarCategoria(_categoriaAtual);
            });
        };
    }

    private void ConfigurarPosicaoEsquerdaTela()
    {
        Rectangle workingArea = Screen.FromPoint(Point.Empty).WorkingArea;
        StartPosition = FormStartPosition.Manual;
        WindowState = FormWindowState.Normal;
        TopMost = true;
        Location = new Point(workingArea.Left, workingArea.Top);
        Size = new Size(LarguraForm, workingArea.Height);
        MinimumSize = new Size(LarguraForm, 400);
        MaximumSize = new Size(LarguraForm, workingArea.Height);
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        if (!DesignMode && IsHandleCreated && WindowState != FormWindowState.Minimized)
        {
            Rectangle workingArea = Screen.FromPoint(Location).WorkingArea;
            if (Width != LarguraForm)
            {
                Width = LarguraForm;
            }
            if (Left != workingArea.Left)
            {
                Left = workingArea.Left;
            }
        }
    }

    private void MenuLateralForm_Load(object sender, EventArgs e)
    {
        if (!DesignMode)
        {
            ConfigurarPosicaoEsquerdaTela();
        }
    }

    private void BtnCategoria_Click(object sender, EventArgs e)
    {
        if (sender is Button { Tag: string tag })
        {
            SelecionarCategoria(tag);
        }
    }

    private void SelecionarCategoria(string categoria)
    {
        if (OpcoesPorCategoria.ContainsKey(categoria))
        {
            _categoriaAtual = categoria;
            AtualizarEstadoCategorias();
            AtualizarEstiloBotaoCategoria(btnCatGerenciador, categoria == "Gerenciador");
            AtualizarEstiloBotaoCategoria(btnCatLatente, categoria == "Latente");
            AtualizarEstiloBotaoCategoria(btnCatPessoa, categoria == "Pessoa");
            AtualizarEstiloBotaoCategoria(btnCatAoVivo, categoria == "Ao Vivo");
            VincularModulosAosBotoes(categoria);
            AtualizarDisponibilidadeOpcoes();
        }
    }

    private List<ModuloSistema> ModulosVisiveis(string categoria)
    {
        if (_authApi?.UtilizadorWeb == null)
        {
            return OpcoesPorCategoria[categoria].ToList();
        }

        int nivel = _authApi.UtilizadorWeb.Nivel;
        return OpcoesPorCategoria[categoria].Where((ModuloSistema m) => Acesso.PodeVerModulo(m, nivel)).ToList();
    }

    private void AtualizarEstadoCategorias()
    {
        bool autenticado = _authApi?.UtilizadorWeb != null;
        if (btnCatGerenciador != null)
        {
            btnCatGerenciador.Enabled = autenticado && ModulosVisiveis("Gerenciador").Count > 0;
        }
        if (btnCatLatente != null)
        {
            btnCatLatente.Enabled = autenticado && ModulosVisiveis("Latente").Count > 0;
        }
        if (btnCatPessoa != null)
        {
            btnCatPessoa.Enabled = autenticado && ModulosVisiveis("Pessoa").Count > 0;
        }
        if (btnCatAoVivo != null)
        {
            btnCatAoVivo.Enabled = autenticado && ModulosVisiveis("Ao Vivo").Count > 0;
        }
    }

    private static void AtualizarEstiloBotaoCategoria(Button btn, bool ativa)
    {
        btn.BackColor = (ativa ? CorAbasAtiva : CorTopoAbas);
        btn.ForeColor = (ativa ? Color.Black : Color.FromArgb(30, 41, 59));
        if (btn.Font != null && !btn.Font.Bold)
        {
            btn.Font = new Font(btn.Font.FontFamily, btn.Font.Size, FontStyle.Bold);
        }
    }

    private void VincularModulosAosBotoes(string categoria)
    {
        List<ModuloSistema> list = ModulosVisiveis(categoria);
        for (int i = 0; i < _slotsOpcoes.Length; i++)
        {
            BotaoMenuLateral botaoMenuLateral = _slotsOpcoes[i];
            if (i < list.Count)
            {
                ModuloSistema moduloSistema = (ModuloSistema)(botaoMenuLateral.Tag = list[i]);
                botaoMenuLateral.Icone = moduloSistema.Icone;
                botaoMenuLateral.Text = moduloSistema.Titulo;
                botaoMenuLateral.Visible = true;
                AtualizarCorBotaoOpcao(botaoMenuLateral);
            }
            else
            {
                botaoMenuLateral.Tag = null;
                botaoMenuLateral.Icone = null;
                botaoMenuLateral.Text = string.Empty;
                botaoMenuLateral.Visible = false;
                botaoMenuLateral.BackColor = CorFundoSidebar;
            }
        }
    }

    private void AtualizarDisponibilidadeOpcoes()
    {
        bool enabled = _authApi?.UtilizadorWeb != null;
        BotaoMenuLateral[] slotsOpcoes = _slotsOpcoes;
        foreach (BotaoMenuLateral botaoMenuLateral in slotsOpcoes)
        {
            botaoMenuLateral.Enabled = enabled;
            AtualizarCorBotaoOpcao(botaoMenuLateral);
            botaoMenuLateral.Invalidate();
        }
    }

    private void AtualizarCorBotaoOpcao(BotaoMenuLateral btn)
    {
        bool flag = btn.Tag is ModuloSistema moduloSistema && string.Equals(moduloSistema.Codigo, _codigoOpcaoAtiva, StringComparison.OrdinalIgnoreCase);
        btn.BackColor = (flag ? CorFundoSidebarAtivo : CorFundoSidebar);
        btn.ForeColor = (flag ? Color.FromArgb(11, 45, 90) : Color.White);
        btn.BadgeAtivo = flag;
    }

    private void BtnOpcao_Click(object sender, EventArgs e)
    {
        if (sender is Button { Tag: ModuloSistema tag })
        {
            AbrirOpcao(tag);
        }
    }

    private void AbrirOpcao(ModuloSistema opcao)
    {
        if (_authApi?.UtilizadorWeb == null)
        {
            MessageBox.Show("Sessão web não autenticada.\r\nAutentique-se no portal web para aceder aos módulos do SIBINAC.", "SIBINAC — Sessão Necessária", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
        }
        else if (!Acesso.PodeVerModulo(opcao, _authApi.UtilizadorWeb.Nivel))
        {
            MessageBox.Show("O perfil «" + _authApi.UtilizadorWeb.Perfil + "» não tem permissão para abrir «" + opcao.Titulo + "».", "SIBINAC — Acesso Negado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
        else
        {
            MarcarOpcaoAtiva(opcao.Codigo);
            AbrirSplashModulo(opcao);
        }
    }

    private void AbrirSplashModulo(ModuloSistema opcao)
    {
        if (_splashModulo != null && !_splashModulo.IsDisposed)
        {
            ConfirmacaoFecho.IgnorarProximoFecho(_splashModulo);
            _splashModulo.Close();
            _splashModulo = null;
        }
        _splashModulo = new SplashScreenModulo(opcao, _authApi.UtilizadorWeb, _servidoresLocais);
        _splashModulo.FormClosed += (object s, FormClosedEventArgs e) =>
        {
            _splashModulo = null;
        };
        _splashModulo.Show(this);
    }

    private void MarcarOpcaoAtiva(string codigo)
    {
        _codigoOpcaoAtiva = codigo;
        BotaoMenuLateral[] slotsOpcoes = _slotsOpcoes;
        foreach (BotaoMenuLateral botaoMenuLateral in slotsOpcoes)
        {
            AtualizarCorBotaoOpcao(botaoMenuLateral);
            botaoMenuLateral.Invalidate();
        }
    }

    private void AtualizarEstadoSessao()
    {
        Usuario usuario = _authApi?.UtilizadorWeb;
        btnSair.Enabled = usuario != null;
        if (usuario == null)
        {
            lblUtilizador.Text = "Visitante";
            lblEstadoSessao.Text = "Sem sessão web";
        }
        else
        {
            lblUtilizador.Text = usuario.NomeExibicao;
            lblEstadoSessao.Text = usuario.Perfil;
        }
        AtualizarEstadoCategorias();
        AtualizarDisponibilidadeOpcoes();
    }

    private void btnSair_Click(object sender, EventArgs e)
    {
        ConfirmarSaida();
    }

    private void ConfirmarSaida()
    {
        if (ConfirmacaoFecho.Perguntar(
            this,
            "Terminar sessão",
            "Deseja terminar a sessão e fechar o SIBINAC?") != DialogResult.Yes)
            return;
        try
        {
            using WebClient webClient = new WebClient();
            webClient.UploadString("http://127.0.0.1:" + 47832 + "/api/auth/logout", "{}");
        }
        catch
        {
        }
        ConfirmacaoFecho.IgnorarProximoFecho(this);
        Close();
    }

    private void InvokeIfRequired(Action acao)
    {
        if (InvokeRequired)
        {
            Invoke(acao);
        }
        else
        {
            acao();
        }
    }

    private static string CaminhoRecurso(string nome)
    {
        string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", nome);
        if (!File.Exists(text))
        {
            return null;
        }
        return text;
    }

    private static Icon CarregarIcone()
    {
        string text = CaminhoRecurso("Icon.ico");
        if (text == null)
        {
            return SystemIcons.Application;
        }
        try
        {
            return new Icon(text);
        }
        catch
        {
            return SystemIcons.Application;
        }
    }

    private void DisposeLegacy(bool disposing)
    {
        if (disposing && components != null)
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponentLegacy()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuLateralForm));
        this.pnlSidebar = new System.Windows.Forms.Panel();
        this.menuFlowlayout = new System.Windows.Forms.FlowLayoutPanel();
        this.btnOptPaginaPrincipal = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.btnOptManutencaoDados = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.btnOptVisualizadorCentral = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.btnOptPreferenciasUsuario = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.pnlRodape = new System.Windows.Forms.Panel();
        this.btnSair = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.lblEstadoSessao = new System.Windows.Forms.Label();
        this.lblUtilizador = new System.Windows.Forms.Label();
        this.pnlCategorias = new System.Windows.Forms.FlowLayoutPanel();
        this.btnCatGerenciador = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.btnCatLatente = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.btnCatPessoa = new SibinacDesktop.Forms.Main.BotaoMenuLateral();
        this.pnlSidebar.SuspendLayout();
        this.menuFlowlayout.SuspendLayout();
        this.pnlRodape.SuspendLayout();
        this.pnlCategorias.SuspendLayout();
        this.SuspendLayout();
        // 
        // pnlSidebar
        // 
        this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.pnlSidebar.Controls.Add(this.menuFlowlayout);
        this.pnlSidebar.Controls.Add(this.pnlRodape);
        this.pnlSidebar.Controls.Add(this.pnlCategorias);
        this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
        this.pnlSidebar.Name = "pnlSidebar";
        this.pnlSidebar.Size = new System.Drawing.Size(134, 812);
        this.pnlSidebar.TabIndex = 0;
        // 
        // menuFlowlayout
        // 
        this.menuFlowlayout.AutoScroll = true;
        this.menuFlowlayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.menuFlowlayout.Controls.Add(this.btnOptPaginaPrincipal);
        this.menuFlowlayout.Controls.Add(this.btnOptManutencaoDados);
        this.menuFlowlayout.Controls.Add(this.btnOptVisualizadorCentral);
        this.menuFlowlayout.Controls.Add(this.btnOptPreferenciasUsuario);
        this.menuFlowlayout.Dock = System.Windows.Forms.DockStyle.Fill;
        this.menuFlowlayout.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.menuFlowlayout.Location = new System.Drawing.Point(0, 90);
        this.menuFlowlayout.Name = "menuFlowlayout";
        this.menuFlowlayout.Padding = new System.Windows.Forms.Padding(6);
        this.menuFlowlayout.Size = new System.Drawing.Size(134, 650);
        this.menuFlowlayout.TabIndex = 1;
        this.menuFlowlayout.WrapContents = false;
        // 
        // btnOptPaginaPrincipal
        // 
        this.btnOptPaginaPrincipal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.btnOptPaginaPrincipal.BadgeAtivo = false;
        this.btnOptPaginaPrincipal.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOptPaginaPrincipal.FlatAppearance.BorderSize = 0;
        this.btnOptPaginaPrincipal.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
        this.btnOptPaginaPrincipal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOptPaginaPrincipal.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnOptPaginaPrincipal.ForeColor = System.Drawing.Color.White;
        this.btnOptPaginaPrincipal.Icone = "";
        this.btnOptPaginaPrincipal.Location = new System.Drawing.Point(6, 10);
        this.btnOptPaginaPrincipal.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.btnOptPaginaPrincipal.Name = "btnOptPaginaPrincipal";
        this.btnOptPaginaPrincipal.Size = new System.Drawing.Size(114, 92);
        this.btnOptPaginaPrincipal.TabIndex = 0;
        this.btnOptPaginaPrincipal.Text = "Página\r\nPrincipal";
        this.btnOptPaginaPrincipal.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        this.btnOptPaginaPrincipal.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
        this.btnOptPaginaPrincipal.UseVisualStyleBackColor = false;
        this.btnOptPaginaPrincipal.Click += new System.EventHandler(this.BtnOpcao_Click);
        // 
        // btnOptManutencaoDados
        // 
        this.btnOptManutencaoDados.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.btnOptManutencaoDados.BadgeAtivo = false;
        this.btnOptManutencaoDados.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOptManutencaoDados.FlatAppearance.BorderSize = 0;
        this.btnOptManutencaoDados.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
        this.btnOptManutencaoDados.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOptManutencaoDados.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnOptManutencaoDados.ForeColor = System.Drawing.Color.White;
        this.btnOptManutencaoDados.Icone = "";
        this.btnOptManutencaoDados.Location = new System.Drawing.Point(6, 110);
        this.btnOptManutencaoDados.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.btnOptManutencaoDados.Name = "btnOptManutencaoDados";
        this.btnOptManutencaoDados.Size = new System.Drawing.Size(114, 92);
        this.btnOptManutencaoDados.TabIndex = 1;
        this.btnOptManutencaoDados.Text = "Manutenção\r\nde Dados";
        this.btnOptManutencaoDados.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        this.btnOptManutencaoDados.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
        this.btnOptManutencaoDados.UseVisualStyleBackColor = false;
        this.btnOptManutencaoDados.Click += new System.EventHandler(this.BtnOpcao_Click);
        // 
        // btnOptVisualizadorCentral
        // 
        this.btnOptVisualizadorCentral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.btnOptVisualizadorCentral.BadgeAtivo = false;
        this.btnOptVisualizadorCentral.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOptVisualizadorCentral.FlatAppearance.BorderSize = 0;
        this.btnOptVisualizadorCentral.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
        this.btnOptVisualizadorCentral.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOptVisualizadorCentral.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnOptVisualizadorCentral.ForeColor = System.Drawing.Color.White;
        this.btnOptVisualizadorCentral.Icone = "";
        this.btnOptVisualizadorCentral.Location = new System.Drawing.Point(6, 210);
        this.btnOptVisualizadorCentral.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.btnOptVisualizadorCentral.Name = "btnOptVisualizadorCentral";
        this.btnOptVisualizadorCentral.Size = new System.Drawing.Size(114, 92);
        this.btnOptVisualizadorCentral.TabIndex = 2;
        this.btnOptVisualizadorCentral.Text = "Visualizador\r\nCentral";
        this.btnOptVisualizadorCentral.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        this.btnOptVisualizadorCentral.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
        this.btnOptVisualizadorCentral.UseVisualStyleBackColor = false;
        this.btnOptVisualizadorCentral.Click += new System.EventHandler(this.BtnOpcao_Click);
        // 
        // btnOptPreferenciasUsuario
        // 
        this.btnOptPreferenciasUsuario.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.btnOptPreferenciasUsuario.BadgeAtivo = false;
        this.btnOptPreferenciasUsuario.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOptPreferenciasUsuario.FlatAppearance.BorderSize = 0;
        this.btnOptPreferenciasUsuario.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(85)))), ((int)(((byte)(105)))));
        this.btnOptPreferenciasUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOptPreferenciasUsuario.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnOptPreferenciasUsuario.ForeColor = System.Drawing.Color.White;
        this.btnOptPreferenciasUsuario.Icone = "";
        this.btnOptPreferenciasUsuario.Location = new System.Drawing.Point(6, 310);
        this.btnOptPreferenciasUsuario.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.btnOptPreferenciasUsuario.Name = "btnOptPreferenciasUsuario";
        this.btnOptPreferenciasUsuario.Size = new System.Drawing.Size(114, 92);
        this.btnOptPreferenciasUsuario.TabIndex = 3;
        this.btnOptPreferenciasUsuario.Text = "Preferências\r\ndo Usuário";
        this.btnOptPreferenciasUsuario.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
        this.btnOptPreferenciasUsuario.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Opcao;
        this.btnOptPreferenciasUsuario.UseVisualStyleBackColor = false;
        this.btnOptPreferenciasUsuario.Click += new System.EventHandler(this.BtnOpcao_Click);
        // 
        // pnlRodape
        // 
        this.pnlRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(10)))), ((int)(((byte)(24)))), ((int)(((byte)(42)))));
        this.pnlRodape.Controls.Add(this.btnSair);
        this.pnlRodape.Controls.Add(this.lblEstadoSessao);
        this.pnlRodape.Controls.Add(this.lblUtilizador);
        this.pnlRodape.Dock = System.Windows.Forms.DockStyle.Bottom;
        this.pnlRodape.Location = new System.Drawing.Point(0, 740);
        this.pnlRodape.Name = "pnlRodape";
        this.pnlRodape.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.pnlRodape.Size = new System.Drawing.Size(134, 72);
        this.pnlRodape.TabIndex = 2;
        // 
        // btnSair
        // 
        this.btnSair.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
        this.btnSair.BadgeAtivo = false;
        this.btnSair.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSair.FlatAppearance.BorderSize = 0;
        this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSair.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
        this.btnSair.ForeColor = System.Drawing.Color.White;
        this.btnSair.Icone = "";
        this.btnSair.Location = new System.Drawing.Point(6, 37);
        this.btnSair.Name = "btnSair";
        this.btnSair.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        this.btnSair.Size = new System.Drawing.Size(120, 26);
        this.btnSair.TabIndex = 2;
        this.btnSair.Text = "Sair";
        this.btnSair.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Sair;
        this.btnSair.UseVisualStyleBackColor = false;
        this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
        // 
        // lblEstadoSessao
        // 
        this.lblEstadoSessao.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Italic);
        this.lblEstadoSessao.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(229)))), ((int)(((byte)(235)))));
        this.lblEstadoSessao.Location = new System.Drawing.Point(6, 19);
        this.lblEstadoSessao.Name = "lblEstadoSessao";
        this.lblEstadoSessao.Size = new System.Drawing.Size(120, 14);
        this.lblEstadoSessao.TabIndex = 1;
        this.lblEstadoSessao.Text = "Sem sessão web";
        this.lblEstadoSessao.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // lblUtilizador
        // 
        this.lblUtilizador.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
        this.lblUtilizador.ForeColor = System.Drawing.Color.White;
        this.lblUtilizador.Location = new System.Drawing.Point(6, 4);
        this.lblUtilizador.Name = "lblUtilizador";
        this.lblUtilizador.Size = new System.Drawing.Size(120, 15);
        this.lblUtilizador.TabIndex = 0;
        this.lblUtilizador.Text = "Visitante";
        this.lblUtilizador.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
        // 
        // pnlCategorias
        // 
        this.pnlCategorias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
        this.pnlCategorias.Controls.Add(this.btnCatGerenciador);
        this.pnlCategorias.Controls.Add(this.btnCatLatente);
        this.pnlCategorias.Controls.Add(this.btnCatPessoa);
        this.pnlCategorias.Dock = System.Windows.Forms.DockStyle.Top;
        this.pnlCategorias.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
        this.pnlCategorias.Location = new System.Drawing.Point(0, 0);
        this.pnlCategorias.Name = "pnlCategorias";
        this.pnlCategorias.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
        this.pnlCategorias.Size = new System.Drawing.Size(134, 90);
        this.pnlCategorias.TabIndex = 0;
        this.pnlCategorias.WrapContents = false;
        // 
        // btnCatGerenciador
        // 
        this.btnCatGerenciador.BackColor = System.Drawing.Color.White;
        this.btnCatGerenciador.BadgeAtivo = false;
        this.btnCatGerenciador.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCatGerenciador.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.btnCatGerenciador.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
        this.btnCatGerenciador.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCatGerenciador.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnCatGerenciador.ForeColor = System.Drawing.Color.Black;
        this.btnCatGerenciador.Icone = "";
        this.btnCatGerenciador.Location = new System.Drawing.Point(4, 4);
        this.btnCatGerenciador.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
        this.btnCatGerenciador.Name = "btnCatGerenciador";
        this.btnCatGerenciador.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
        this.btnCatGerenciador.Size = new System.Drawing.Size(124, 26);
        this.btnCatGerenciador.TabIndex = 0;
        this.btnCatGerenciador.Tag = "Gerenciador";
        this.btnCatGerenciador.Text = "Gerenciador";
        this.btnCatGerenciador.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
        this.btnCatGerenciador.UseVisualStyleBackColor = false;
        this.btnCatGerenciador.Click += new System.EventHandler(this.BtnCategoria_Click);
        // 
        // btnCatLatente
        // 
        this.btnCatLatente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
        this.btnCatLatente.BadgeAtivo = false;
        this.btnCatLatente.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCatLatente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.btnCatLatente.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
        this.btnCatLatente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCatLatente.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnCatLatente.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
        this.btnCatLatente.Icone = "";
        this.btnCatLatente.Location = new System.Drawing.Point(4, 32);
        this.btnCatLatente.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
        this.btnCatLatente.Name = "btnCatLatente";
        this.btnCatLatente.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
        this.btnCatLatente.Size = new System.Drawing.Size(124, 26);
        this.btnCatLatente.TabIndex = 1;
        this.btnCatLatente.Tag = "Latente";
        this.btnCatLatente.Text = "Latente";
        this.btnCatLatente.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
        this.btnCatLatente.UseVisualStyleBackColor = false;
        this.btnCatLatente.Click += new System.EventHandler(this.BtnCategoria_Click);
        // 
        // btnCatPessoa
        // 
        this.btnCatPessoa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(238)))), ((int)(((byte)(243)))));
        this.btnCatPessoa.BadgeAtivo = false;
        this.btnCatPessoa.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCatPessoa.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
        this.btnCatPessoa.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(225)))), ((int)(((byte)(232)))));
        this.btnCatPessoa.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCatPessoa.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
        this.btnCatPessoa.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
        this.btnCatPessoa.Icone = "";
        this.btnCatPessoa.Location = new System.Drawing.Point(4, 60);
        this.btnCatPessoa.Margin = new System.Windows.Forms.Padding(0, 1, 0, 1);
        this.btnCatPessoa.Name = "btnCatPessoa";
        this.btnCatPessoa.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
        this.btnCatPessoa.Size = new System.Drawing.Size(124, 26);
        this.btnCatPessoa.TabIndex = 2;
        this.btnCatPessoa.Tag = "Pessoa";
        this.btnCatPessoa.Text = "Pessoa";
        this.btnCatPessoa.TipoIcone = SibinacDesktop.Forms.Main.TipoIconeMenu.Categoria;
        this.btnCatPessoa.UseVisualStyleBackColor = false;
        this.btnCatPessoa.Click += new System.EventHandler(this.BtnCategoria_Click);
        // 
        // MenuLateralForm
        // 
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
        this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(35)))), ((int)(((byte)(60)))));
        this.ClientSize = new System.Drawing.Size(134, 812);
        this.Controls.Add(this.pnlSidebar);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
        this.MaximizeBox = false;
        this.MaximumSize = new System.Drawing.Size(150, 2000);
        this.MinimizeBox = false;
        this.MinimumSize = new System.Drawing.Size(150, 400);
        this.Name = "MenuLateralForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
        this.Text = "SIBINAC - App Bar";
        this.Load += new System.EventHandler(this.MenuLateralForm_Load);
        this.pnlSidebar.ResumeLayout(false);
        this.menuFlowlayout.ResumeLayout(false);
        this.pnlRodape.ResumeLayout(false);
        this.pnlCategorias.ResumeLayout(false);
        this.ResumeLayout(false);

    }
}