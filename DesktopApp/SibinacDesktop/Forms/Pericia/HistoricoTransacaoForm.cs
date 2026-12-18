using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Services;

namespace SIBINAC.Pericia
{
    public partial class HistoricoTransacaoForm : Form
    {
        private readonly CasoPericial _caso;

        public HistoricoTransacaoForm()
        {
            _caso = new CasoPericial
            {
                Id = "000000000001",
                DetalhesTransacao = new DetalhesTransacaoMBIS
                {
                    Id = "000000000001",
                    CurrentState = "controlo_qualidade",
                    HistoricoWorkflow = new List<EventoWorkflowTransacao>()
                }
            };
            InitializeComponent();
        }

        public HistoricoTransacaoForm(CasoPericial caso)
        {
            _caso = caso ?? throw new ArgumentNullException(nameof(caso));
            InitializeComponent();
            AplicarTema();
            EstiloSibinac.AplicarBase(this);
        }

        private void AplicarTema()
        {
            pnlTopo.BackColor = Paleta.CastanhoPetroleo;
            pnlFileteCiano.BackColor = Paleta.CianoLogo;
            lblTitulo.ForeColor = Paleta.Dourado;
            lblBadge.BackColor = Paleta.Dourado;
            lblBadge.ForeColor = Paleta.CastanhoPetroleo;
            BackColor = Paleta.FundoApp;
            pnlIdentificacao.BackColor = Paleta.FundoApp;
            pnlTempos.BackColor = Paleta.FundoSuave;
            btnOk.BackColor = Paleta.Vermelho;
            btnOk.ForeColor = Color.White;
            btnCopiar.BackColor = Paleta.CastanhoPetroleo;
            btnCopiar.ForeColor = Paleta.Dourado;
        }

        private void HistoricoTransacaoForm_Load(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void CarregarDados()
        {
            var det = _caso.DetalhesTransacao ?? new DetalhesTransacaoMBIS { Id = _caso.Id };
            txtId.Text = string.IsNullOrWhiteSpace(det.Id) ? _caso.Id : det.Id;
            txtEstadoAtual.Text = string.IsNullOrWhiteSpace(det.CurrentState)
                ? (string.IsNullOrWhiteSpace(_caso.Estado) ? "controlo_qualidade" : _caso.Estado)
                : det.CurrentState;

            var eventos = new List<EventoWorkflowTransacao>();

            try
            {
                var doBanco = DatabaseService.CarregarHistoricoWorkflow(_caso.Id);
                if (doBanco.Count > 0)
                {
                    eventos.AddRange(doBanco);
                    lblBadge.Text = "SQLite • Sincronizado";
                    lblBadge.BackColor = Paleta.CianoLogo;
                }
                else
                {
                    lblBadge.Text = "Fluxo • Local";
                    lblBadge.BackColor = Paleta.Dourado;
                }
            }
            catch
            {
                lblBadge.Text = "Base • Offline";
                lblBadge.BackColor = Paleta.Aviso;
            }

            if (eventos.Count == 0 && det.HistoricoWorkflow != null && det.HistoricoWorkflow.Count > 0)
            {
                eventos.AddRange(det.HistoricoWorkflow);
            }

            if (eventos.Count == 0)
            {
                DateTime baseDt = _caso.DataSubmissao != DateTime.MinValue ? _caso.DataSubmissao : DateTime.Now;
                string op = string.IsNullOrWhiteSpace(_caso.UsuarioOperador) ? "sistema" : _caso.UsuarioOperador;
                string host = Environment.MachineName;

                eventos.Add(new EventoWorkflowTransacao { From = "inicio", To = "inicializacao_parametros", Event = "SUBMISSAO_DEC", Operator = op, Host = host, DataHora = baseDt });
                eventos.Add(new EventoWorkflowTransacao { From = "inicializacao_parametros", To = "verificacao_duplicados", Event = "concluido", Operator = "sistema", Host = host, DataHora = baseDt.AddSeconds(1) });
                eventos.Add(new EventoWorkflowTransacao { From = "verificacao_duplicados", To = "extracao_minucias", Event = "concluido", Operator = "sistema", Host = host, DataHora = baseDt.AddSeconds(2) });
                eventos.Add(new EventoWorkflowTransacao { From = "extracao_minucias", To = "controlo_qualidade", Event = "aguarda_perito", Operator = "sistema", Host = host, DataHora = baseDt.AddSeconds(5) });
            }

            dgvHistorico.Rows.Clear();
            foreach (var ev in eventos)
            {
                dgvHistorico.Rows.Add(
                    ev.From ?? "—",
                    ev.To ?? "—",
                    ev.Event ?? "—",
                    ev.Operator ?? "—",
                    ev.Host ?? "—",
                    ev.DataHora != DateTime.MinValue ? ev.DataHora.ToString("dd/MM/yyyy HH:mm:ss") : "—");
            }

            lblContador.Text = eventos.Count == 1 ? "1 evento" : $"{eventos.Count} eventos";

            DateTime primeiro = eventos[0].DataHora;
            DateTime ultimo = eventos[eventos.Count - 1].DataHora;
            TimeSpan total = DateTime.Now > primeiro ? DateTime.Now - primeiro : TimeSpan.Zero;
            TimeSpan ativo = ultimo > primeiro ? ultimo - primeiro : TimeSpan.FromSeconds(5);
            TimeSpan inativo = total > ativo ? total - ativo : TimeSpan.Zero;
            TimeSpan estadoAtual = DateTime.Now > ultimo ? DateTime.Now - ultimo : TimeSpan.Zero;

            txtTempoTotal.Text = !string.IsNullOrWhiteSpace(det.TotalElapsed) && det.TotalElapsed != "—" && det.TotalElapsed != "â€”"
                ? det.TotalElapsed : FormatarDuracao(total);
            txtAtivo.Text = !string.IsNullOrWhiteSpace(det.ActiveTime) && det.ActiveTime != "—" && det.ActiveTime != "â€”"
                ? det.ActiveTime : FormatarDuracao(ativo);
            txtInativo.Text = !string.IsNullOrWhiteSpace(det.IdleTime) && det.IdleTime != "—" && det.IdleTime != "â€”"
                ? det.IdleTime : FormatarDuracao(inativo);
            txtTempoEstadoAtual.Text = !string.IsNullOrWhiteSpace(det.ElapsedCurrentState) && det.ElapsedCurrentState != "—" && det.ElapsedCurrentState != "â€”"
                ? det.ElapsedCurrentState : FormatarDuracao(estadoAtual);
        }

        private static string FormatarDuracao(TimeSpan ts)
        {
            if (ts.TotalDays >= 1)
                return $"{(int)ts.TotalDays} d {ts.Hours} h {ts.Minutes} min";
            if (ts.TotalHours >= 1)
                return $"{(int)ts.TotalHours} h {ts.Minutes} min {ts.Seconds} seg";
            if (ts.TotalMinutes >= 1)
                return $"{(int)ts.TotalMinutes} min {ts.Seconds} seg";
            return $"{Math.Max(0, ts.Seconds)} seg";
        }

        private void btnAtualizar_Click(object sender, EventArgs e)
        {
            CarregarDados();
        }

        private void btnCopiar_Click(object sender, EventArgs e)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine($"ID: {txtId.Text}");
                sb.AppendLine($"Estado Atual: {txtEstadoAtual.Text}");
                sb.AppendLine();
                foreach (DataGridViewRow r in dgvHistorico.Rows)
                {
                    sb.AppendLine($"{r.Cells[0].Value} -> {r.Cells[1].Value} | {r.Cells[2].Value} | {r.Cells[3].Value} | {r.Cells[4].Value} | {r.Cells[5].Value}");
                }
                sb.AppendLine();
                sb.AppendLine($"Tempo Total: {txtTempoTotal.Text} | Ativo: {txtAtivo.Text} | Inativo: {txtInativo.Text} | Estado Atual: {txtTempoEstadoAtual.Text}");
                Clipboard.SetText(sb.ToString());
                btnCopiar.Text = "Copiado";
                var t = new Timer { Interval = 1400 };
                t.Tick += (s, args) => { t.Stop(); t.Dispose(); if (!IsDisposed) btnCopiar.Text = "Copiar"; };
                t.Start();
            }
            catch { }
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
