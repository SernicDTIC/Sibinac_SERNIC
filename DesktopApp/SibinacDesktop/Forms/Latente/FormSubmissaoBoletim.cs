using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.Latente;

public partial class FormSubmissaoBoletim : Form
{
    private readonly bool _sucesso;
    private bool _hoverNovaAquisicao;
    private bool _hoverFechar;

    public FormSubmissaoBoletim(bool sucesso, string numeroRegisto, string resolucao,
        string adicionarUlf, string basesPesquisa, int impressões, int zonas, int folhas,
        string detalheErro = null)
    {
        _sucesso = sucesso;
        InitializeComponent();
        ConfigurarConteudo(numeroRegisto, resolucao, adicionarUlf, basesPesquisa,
            impressões, zonas, folhas, detalheErro);
    }

    private void ConfigurarConteudo(string numeroRegisto, string resolucao, string adicionarUlf,
        string basesPesquisa, int impressões, int zonas, int folhas, string detalheErro)
    {
        BackColor = Paleta.FundoAvinado;
        pnlCabecalho.BackColor = Paleta.CastanhoPetroleo;
        pnlCabecalho.Paint += PnlCabecalho_Paint;
        pnlResumo.BackColor = Paleta.Cartao;
        pnlResumo.Paint += PnlResumo_Paint;
        pnlMetricas.Paint += PnlMetricas_Paint;
        pnlDetalhes.Paint += PnlDetalhes_Paint;
        btnNovaAquisicao.BackColor = Paleta.Vermelho;
        btnNovaAquisicao.ForeColor = Color.White;
        btnFechar.BackColor = Paleta.Cartao;
        btnFechar.ForeColor = Paleta.Texto;
        btnNovaAquisicao.FlatAppearance.BorderSize = 0;
        btnFechar.FlatAppearance.BorderSize = 1;
        btnFechar.FlatAppearance.BorderColor = Paleta.Borda;
        btnNovaAquisicao.MouseEnter += (s, e) => { _hoverNovaAquisicao = true; btnNovaAquisicao.Invalidate(); };
        btnNovaAquisicao.MouseLeave += (s, e) => { _hoverNovaAquisicao = false; btnNovaAquisicao.Invalidate(); };
        btnFechar.MouseEnter += (s, e) => { _hoverFechar = true; btnFechar.Invalidate(); };
        btnFechar.MouseLeave += (s, e) => { _hoverFechar = false; btnFechar.Invalidate(); };
        btnNovaAquisicao.Paint += BtnNovaAquisicao_Paint;
        btnFechar.Paint += BtnFechar_Paint;

        lblTitulo.Text = _sucesso ? "✓  Submissão concluída" : "⚠  Falha na submissão";
        lblSubtitulo.Text = _sucesso
            ? "O boletim foi enviado para controlo de qualidade da Perícia."
            : "Não foi possível guardar o boletim na base de dados.";
        lblIcone.Text = _sucesso ? "✓" : "!";
        lblIcone.ForeColor = _sucesso ? Paleta.Sucesso : Paleta.Perigo;
        lblIcone.BackColor = _sucesso ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
        lblEstado.Text = _sucesso ? "REGISTO SUBMETIDO COM SUCESSO" : "ERRO AO SUBMETER";
        lblEstado.ForeColor = lblIcone.ForeColor;

        lblNumeroRegisto.Text = numeroRegisto;
        lblResolucao.Text = resolucao + " • ULF: " + adicionarUlf;
        lblUlf.Text = adicionarUlf;
        lblBases.Text = string.IsNullOrWhiteSpace(basesPesquisa) ? "Nenhuma" : basesPesquisa;
        lblImpressões.Text = impressões.ToString();
        lblZonas.Text = zonas.ToString();
        lblFolhas.Text = folhas.ToString();
        lblEstadoFinal.Text = _sucesso
            ? "ℹ  Aguardando avaliação de qualidade e aprovação pericial."
            : "⚠  Detalhe: " + (detalheErro ?? "Erro desconhecido.");

        btnNovaAquisicao.Text = _sucesso ? "＋  Nova Aquisição" : "↻  Tentar Nova Aquisição";
        btnFechar.Text = "✕  Fechar";
    }

    private void PnlCabecalho_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var brush = new SolidBrush(Paleta.Dourado);
        e.Graphics.FillRectangle(brush, 0, pnlCabecalho.Height - 4, pnlCabecalho.Width, 4);
    }

    private void PnlResumo_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = CriarCaminhoArredondado(pnlResumo.ClientRectangle, 14);
        using var brush = new SolidBrush(Paleta.Cartao);
        using var pen = new Pen(Paleta.Borda, 1f);
        e.Graphics.FillPath(brush, path);
        e.Graphics.DrawPath(pen, path);
    }

    private void PnlMetricas_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Paleta.Borda, 1f);
        int largura = pnlMetricas.Width / 3;
        e.Graphics.DrawLine(pen, largura, 8, largura, pnlMetricas.Height - 8);
        e.Graphics.DrawLine(pen, largura * 2, 8, largura * 2, pnlMetricas.Height - 8);
    }

    private void PnlDetalhes_Paint(object sender, PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var pen = new Pen(Paleta.Borda, 1f);
        e.Graphics.DrawLine(pen, 0, pnlDetalhes.Height - 1, pnlDetalhes.Width, pnlDetalhes.Height - 1);
    }

    private void BtnNovaAquisicao_Paint(object sender, PaintEventArgs e)
    {
        DesenharBotao(e.Graphics, btnNovaAquisicao,
            _hoverNovaAquisicao ? ControlPaint.Light(Paleta.Vermelho, 0.08f) : Paleta.Vermelho,
            Color.White, Color.Transparent);
    }

    private void BtnFechar_Paint(object sender, PaintEventArgs e)
    {
        DesenharBotao(e.Graphics, btnFechar,
            _hoverFechar ? Paleta.FundoAvinado : Paleta.Cartao,
            Paleta.Texto, Paleta.Borda);
    }

    private static void DesenharBotao(Graphics graphics, Button botao, Color fundo, Color texto, Color borda)
    {
        if (botao == null) return;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, botao.Width - 1, botao.Height - 1);
        using var path = CriarCaminhoArredondado(rect, 10);
        using var brush = new SolidBrush(fundo);
        graphics.FillPath(brush, path);
        if (borda != Color.Transparent)
        {
            using var pen = new Pen(borda, 1f);
            graphics.DrawPath(pen, path);
        }
        TextRenderer.DrawText(graphics, botao.Text, botao.Font, botao.ClientRectangle,
            texto, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    private static GraphicsPath CriarCaminhoArredondado(Rectangle bounds, int raio)
    {
        int diametro = Math.Min(raio * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diametro, diametro, 180, 90);
        path.AddArc(bounds.Right - diametro, bounds.Y, diametro, diametro, 270, 90);
        path.AddArc(bounds.Right - diametro, bounds.Bottom - diametro, diametro, diametro, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diametro, diametro, diametro, 90, 90);
        path.CloseFigure();
        return path;
    }

    private void btnNovaAquisicao_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Retry;
        Close();
    }

    private void btnFechar_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
