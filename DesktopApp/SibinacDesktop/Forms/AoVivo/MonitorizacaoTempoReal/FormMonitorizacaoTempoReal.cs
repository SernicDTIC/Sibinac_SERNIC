using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.AoVivo.MonitorizacaoTempoReal
{
    public partial class FormMonitorizacaoTempoReal : Form
    {
        private readonly Usuario _utilizador;
        private bool _pausado;

        public FormMonitorizacaoTempoReal() : this(null) { }

        public FormMonitorizacaoTempoReal(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
            FormClosed += (s, e) => timerMonitor.Stop();
        }

        private async void FormMonitorizacaoTempoReal_Load(object sender, EventArgs e)
        {
            RegistarEvento($"Monitorização iniciada por {_utilizador?.NomeExibicao ?? Environment.UserName} ({Environment.MachineName}).");
            await ExecutarAmostraAsync();
            timerMonitor.Start();
        }

        private async void timerMonitor_Tick(object sender, EventArgs e)
        {
            if (_pausado) return;
            await ExecutarAmostraAsync();
        }

        private async Task ExecutarAmostraAsync()
        {
            var res = await Task.Run(() =>
            {
                var ms = SernicUiHelper.MedirLatenciaPostgresMs(out var online);
                var resumo = OfflineQueueService.ObterResumo();
                return (online, ms, resumo);
            });

            if (IsDisposed) return;

            lblEstadoDbValor.Text = res.online ? "ONLINE" : "OFFLINE";
            lblEstadoDbValor.ForeColor = res.online ? Paleta.Sucesso : Paleta.Aviso;
            lblLatenciaValor.Text = res.online ? $"{res.ms} ms" : "—";
            lblFilaValor.Text = res.resumo.Pendentes.ToString();
            lblErrosValor.Text = (res.resumo.Conflitos + res.resumo.Erros).ToString();

            RegistarEvento(
                res.online
                    ? $"OK   | PostgreSQL {res.ms} ms | Fila: {res.resumo.Pendentes} | Conflitos: {res.resumo.Conflitos} | Erros: {res.resumo.Erros}"
                    : $"WARN | PostgreSQL indisponível | Fila offline local: {res.resumo.Pendentes}");
        }

        private void RegistarEvento(string msg)
        {
            lstEventos.Items.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {msg}");
            while (lstEventos.Items.Count > 250)
                lstEventos.Items.RemoveAt(lstEventos.Items.Count - 1);
        }

        private void btnSincronizar_Click(object sender, EventArgs e)
        {
            OfflineSyncWorker.DispararAgora();
            RegistarEvento("SYNC | Sincronização manual disparada.");
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            _pausado = !_pausado;
            btnPausar.Text = _pausado ? "▶  Retomar" : "⏸  Pausar";
            RegistarEvento(_pausado ? "INFO | Monitorização em pausa." : "INFO | Monitorização retomada.");
        }
    }
}
