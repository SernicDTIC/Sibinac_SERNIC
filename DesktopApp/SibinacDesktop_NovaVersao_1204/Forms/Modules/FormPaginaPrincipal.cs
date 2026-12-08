using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Modules
{
    /// <summary>
    /// Página Principal em formato de dashboard geral.
    /// Os blocos visíveis são filtrados conforme o perfil/nível de acesso
    /// do utilizador autenticado, cobrindo as funcionalidades futuras do SIBINAC.
    /// </summary>
    public partial class FormPaginaPrincipal : Form
    {
        private enum NivelAcesso
        {
            Consulta = Acesso.Consulta,
            Operador = Acesso.Operador,
            Expert = Acesso.Expert,
            Administrador = Acesso.Administrador,
            SuperAdmin = Acesso.SuperAdmin
        }

        private sealed class Funcionalidade
        {
            public string Codigo;
            public string Area;
            public string Titulo;
            public string Descricao;
            public string Icone;
            public NivelAcesso NivelMinimo;
        }

        private static readonly Color CorFundo = Color.FromArgb(247, 250, 252);
        private static readonly Color CorTopo = Color.FromArgb(13, 27, 42);
        private static readonly Color CorAco = Color.FromArgb(29, 91, 140);
        private static readonly Color CorCiano = Color.FromArgb(0, 170, 220);
        private static readonly Color CorDourado = Color.FromArgb(0, 200, 230);
        private static readonly Color CorCartao = Color.White;
        private static readonly Color CorTextoFraco = Color.FromArgb(100, 116, 139);

        private readonly ModuloSistema _modulo;
        private readonly Usuario _utilizador;

        private static readonly Funcionalidade[] Funcionalidades =
        {
            new Funcionalidade { Codigo="DASH-GERAL", Area="", Titulo="Dashboard Geral", Descricao="Visão consolidada de indicadores e acesso rápido às áreas do SIBINAC.", Icone="\uE80F", NivelMinimo=NivelAcesso.Consulta },
            new Funcionalidade { Codigo="GER-PREF-USR", Area="GER", Titulo="Preferências do Usuário", Descricao="Personalização de interface, atalhos e parâmetros individuais.", Icone="\uE713", NivelMinimo=NivelAcesso.Consulta },
            new Funcionalidade { Codigo="GER-VIS-CENT", Area="", Titulo="Visualizador Central", Descricao="Consulta unificada de registos, boletins e evidências.", Icone="\uE8A1", NivelMinimo=NivelAcesso.Operador },
            new Funcionalidade { Codigo="GER-MAN-DADOS", Area="GER", Titulo="Manutenção de Dados", Descricao="Gestão de tabelas, catálogos e dados mestres do sistema.", Icone="\uE90F", NivelMinimo=NivelAcesso.Administrador },
            new Funcionalidade { Codigo="GER-REL-ADM", Area="GER", Titulo="Relatórios e Auditoria", Descricao="Relatórios operacionais, trilhos de auditoria e exportações.", Icone="\uE9D9", NivelMinimo=NivelAcesso.Administrador },
            new Funcionalidade { Codigo="GER-USR-ADM", Area="GER", Titulo="Gestão de Utilizadores", Descricao="Criação, perfis, permissões e bloqueio de contas.", Icone="\uE716", NivelMinimo=NivelAcesso.Administrador },
            new Funcionalidade { Codigo="LAT-AQUIS-BOL", Area="LAT", Titulo="Aquisição de Boletim", Descricao="Captura de impressões, segmentação e submissão de latentes.", Icone="\uE896", NivelMinimo=NivelAcesso.Operador },
            new Funcionalidade { Codigo="LAT-COMP-REG", Area="LAT", Titulo="Comparar Registo Latente", Descricao="Comparação de impressões latentes contra bases seleccionadas.", Icone="\uE8C8", NivelMinimo=NivelAcesso.Operador },
            new Funcionalidade { Codigo="LAT-PER-ANA", Area="LAT", Titulo="Perito Latentes", Descricao="Análise pericial, validação de qualidade e pareceres técnicos.", Icone="\uE77B", NivelMinimo=NivelAcesso.Operador },
            new Funcionalidade { Codigo="LAT-MAN-DADOS", Area="LAT", Titulo="Manutenção Latentes", Descricao="Gestão de padrões, exclusões e qualidade de bases latentes.", Icone="\uE90F", NivelMinimo=NivelAcesso.Administrador },
            new Funcionalidade { Codigo="PES-PAG-PRIN", Area="PES", Titulo="Página Principal Pessoa", Descricao="Contexto de trabalho para registos e dados de pessoas.", Icone="\uE80F", NivelMinimo=NivelAcesso.Consulta },
            new Funcionalidade { Codigo="PES-COMP-REG", Area="PES", Titulo="Comparar Registo Pessoa", Descricao="Pesquisa e comparação de dados demográficos e biométricos.", Icone="\uE8C8", NivelMinimo=NivelAcesso.Operador },
            new Funcionalidade { Codigo="PES-MAN-DADOS", Area="PES", Titulo="Manutenção de Pessoas", Descricao="Actualização de registos, infracções e dados associados.", Icone="\uE90F", NivelMinimo=NivelAcesso.Expert },
            new Funcionalidade { Codigo="SIS-INT-API", Area="", Titulo="Integrações e APIs", Descricao="Conectores externos, sincronização e serviços do sistema.", Icone="\uE943", NivelMinimo=NivelAcesso.SuperAdmin }
        };

        public FormPaginaPrincipal()
        {
            InitializeComponent();
            SibinacDesktop.Services.ConfirmacaoFecho.Registar(this);
        }

        public FormPaginaPrincipal(ModuloSistema modulo, Usuario utilizador) : this()
        {
            _modulo = modulo;
            _utilizador = utilizador;
        }

        public void ConfigurarArea(Rectangle area)
        {
            StartPosition = FormStartPosition.Manual;
            Location = area.Location;
            Size = area.Size;
            MinimumSize = new Size(720, 480);
        }

        private void FormPaginaPrincipal_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;

            Text = "SIBINAC — Dashboard Geral";
            lblTitulo.Text = "DASHBOARD GERAL";
            lblSubtitulo.Text = _modulo?.Titulo ?? "Visão global do sistema";
            lblSessao.Text = $"Sessão: {_utilizador?.NomeExibicao ?? "—"} • {_utilizador?.Perfil ?? "Sem perfil"}";

            MontarIndicadores();
            MontarFuncionalidades();
            lblRodapeInfo.Text = "© 2026 SERNIC • SIBINAC • República de Moçambique";
        }

        private void MontarIndicadores()
        {
            int total = Funcionalidades.Length;
            int visiveis = 0;
            var areas = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var f in Funcionalidades)
            {
                if (!TemAcesso(f)) continue;
                visiveis++;
                if (!string.IsNullOrWhiteSpace(f.Area)) areas.Add(f.Area);
            }

            AdicionarIndicador("Funcionalidades", visiveis + " / " + total);
            AdicionarIndicador("Áreas com acesso", areas.Count.ToString());
            AdicionarIndicador("Nível", NomeNivel(NivelDoPerfil(_utilizador?.Perfil)));
        }

        private void AdicionarIndicador(string titulo, string valor)
        {
            var painel = new Panel
            {
                Width = 210,
                Height = 74,
                BackColor = CorCartao,
                Margin = new Padding(10, 8, 10, 8)
            };

            var lblValor = new Label
            {
                Text = valor,
                Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold),
                ForeColor = CorAco,
                AutoSize = true,
                Location = new Point(14, 10)
            };

            var lblTitulo = new Label
            {
                Text = titulo.ToUpperInvariant(),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = CorTextoFraco,
                AutoSize = true,
                Location = new Point(14, 44)
            };

            painel.Controls.Add(lblValor);
            painel.Controls.Add(lblTitulo);
            flowIndicadores.Controls.Add(painel);
        }

        private void MontarFuncionalidades()
        {
            foreach (var f in Funcionalidades)
            {
                if (!TemAcesso(f)) continue;
                flowFuncionalidades.Controls.Add(CriarCartaoFuncionalidade(f));
            }

            if (flowFuncionalidades.Controls.Count == 0)
            {
                var lblVazio = new Label
                {
                    Text = "Não existem funcionalidades disponíveis para o nível de acesso actual.",
                    Font = new Font("Segoe UI", 11F),
                    ForeColor = CorTextoFraco,
                    AutoSize = true,
                    Margin = new Padding(12)
                };
                flowFuncionalidades.Controls.Add(lblVazio);
            }
        }

        private Control CriarCartaoFuncionalidade(Funcionalidade f)
        {
            var cartao = new Panel
            {
                Width = 264,
                Height = 148,
                BackColor = CorCartao,
                Margin = new Padding(10),
                Cursor = Cursors.Hand,
                Tag = f
            };

            var pnlIcone = new Panel
            {
                Width = 44,
                Height = 44,
                BackColor = CorAco,
                Location = new Point(14, 14)
            };
            pnlIcone.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = RoundedRect(new Rectangle(0, 0, pnlIcone.Width - 1, pnlIcone.Height - 1), 10))
                using (var brush = new SolidBrush(CorAco))
                    e.Graphics.FillPath(brush, path);
                TextRenderer.DrawText(e.Graphics, f.Icone ?? "\uE80F", new Font("Segoe MDL2 Assets", 18F), pnlIcone.ClientRectangle, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            };

            var lblTitulo = new Label
            {
                Text = f.Titulo,
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = true,
                Location = new Point(70, 16),
                MaximumSize = new Size(180, 0)
            };

            var lblArea = new Label
            {
                Text = NomeArea(f.Area),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = CorCiano,
                AutoSize = true,
                Location = new Point(70, 38)
            };

            var lblDescricao = new Label
            {
                Text = f.Descricao,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = CorTextoFraco,
                Location = new Point(14, 74),
                Size = new Size(236, 48)
            };

            var lblStatus = new Label
            {
                Text = "EM IMPLEMENTAÇÃO",
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = CorDourado,
                AutoSize = true,
                Location = new Point(14, 126)
            };

            cartao.Controls.Add(pnlIcone);
            cartao.Controls.Add(lblTitulo);
            cartao.Controls.Add(lblArea);
            cartao.Controls.Add(lblDescricao);
            cartao.Controls.Add(lblStatus);
            cartao.Click += CartaoFuncionalidade_Click;
            pnlIcone.Click += CartaoFuncionalidade_Click;
            return cartao;
        }

        private void CartaoFuncionalidade_Click(object sender, EventArgs e)
        {
            Control origem = sender as Control;
            while (origem != null && !(origem is Panel p && p.Tag is Funcionalidade))
                origem = origem.Parent;

            if (!(origem is Panel cartao) || !(cartao.Tag is Funcionalidade f))
                return;

            MessageBox.Show(
                $"Funcionalidade: {f.Titulo}\r\nÁrea: {NomeArea(f.Area)}\r\n\r\n{f.Descricao}\r\n\r\nEsta funcionalidade está planeada para uma próxima iteração do SIBINAC.",
                "SIBINAC — Dashboard",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private bool TemAcesso(Funcionalidade f)
        {
            var perfil = _utilizador?.Perfil ?? "";
            var nivel = NivelDoPerfil(perfil);
            if (nivel < f.NivelMinimo) return false;
            if (nivel >= NivelAcesso.SuperAdmin) return true;
            if (f.NivelMinimo == NivelAcesso.Consulta || string.IsNullOrWhiteSpace(f.Area)) return nivel >= f.NivelMinimo;
            return PerfilGenerico(perfil) || AreaCombina(perfil, f.Area);
        }

        private static NivelAcesso NivelDoPerfil(string perfil) =>
            (NivelAcesso)Acesso.NivelDoPerfil(perfil);

        private static bool PerfilGenerico(string perfil)
        {
            var p = (perfil ?? "").ToLowerInvariant();
            return p.Contains("operador") || p.Contains("analista") || p.Contains("tecnico") || p.Contains("especialista");
        }

        private static bool AreaCombina(string perfil, string area)
        {
            var p = (perfil ?? "").ToLowerInvariant();
            switch ((area ?? "").ToUpperInvariant())
            {
                case "GER": return p.Contains("gerenciador") || p.Contains("gerente") || p.Contains("administrador") || p.Contains("sistema");
                case "LAT": return p.Contains("latente") || p.Contains("perito") || p.Contains("biometr") || p.Contains("digital");
                case "PES": return p.Contains("pessoa") || p.Contains("pessoas") || p.Contains("registo") || p.Contains("civil") || p.Contains("expert");
                default: return true;
            }
        }

        private static string NomeArea(string area)
        {
            switch ((area ?? "").ToUpperInvariant())
            {
                case "GER": return "Gerenciador";
                case "LAT": return "Latente";
                case "PES": return "Pessoa";
                default: return "Geral";
            }
        }

        private static string NomeNivel(NivelAcesso nivel) => Acesso.NomeNivel((int)nivel);

        private static System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
