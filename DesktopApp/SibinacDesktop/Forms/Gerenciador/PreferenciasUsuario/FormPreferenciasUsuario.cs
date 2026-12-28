using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;
using System.Windows.Forms;
using SibinacDesktop.Controls;
using SibinacDesktop.Models;
using SibinacDesktop.Services;

namespace SibinacDesktop.Forms.Gerenciador.PreferenciasUsuario
{
    public partial class FormPreferenciasUsuario : Form
    {
        private readonly Usuario _utilizador;
        private static readonly JavaScriptSerializer _json = new JavaScriptSerializer();

        private static string CaminhoFicheiro => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "SIBINAC_SERNIC",
            "preferencias_usuario.json");

        private sealed class PreferenciasLocais
        {
            public string NomeEstacao { get; set; } = Environment.MachineName;
            public string DpiPadrao { get; set; } = "500";
            public int IntervaloSyncSegundos { get; set; } = 30;
            public bool NotificacoesActivas { get; set; } = true;
            public bool ConfirmarSaida { get; set; } = true;
            public bool IniciarSyncAutomatico { get; set; } = true;
        }

        public FormPreferenciasUsuario() : this(null) { }

        public FormPreferenciasUsuario(Usuario utilizador)
        {
            _utilizador = utilizador;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);
        }

        private void FormPreferenciasUsuario_Load(object sender, EventArgs e)
        {
            var prefs = Carregar();
            AplicarNaUi(prefs);
        }

        private PreferenciasLocais Carregar()
        {
            try
            {
                if (File.Exists(CaminhoFicheiro))
                {
                    var p = _json.Deserialize<PreferenciasLocais>(File.ReadAllText(CaminhoFicheiro, Encoding.UTF8));
                    if (p != null) return p;
                }
            }
            catch { }
            return new PreferenciasLocais();
        }

        private void AplicarNaUi(PreferenciasLocais p)
        {
            txtNomeEstacao.Text = string.IsNullOrWhiteSpace(p.NomeEstacao) ? Environment.MachineName : p.NomeEstacao;
            var idx = cboDpi.Items.IndexOf(p.DpiPadrao ?? "500");
            cboDpi.SelectedIndex = idx >= 0 ? idx : 1;
            numSyncIntervalo.Value = Math.Max(numSyncIntervalo.Minimum, Math.Min(numSyncIntervalo.Maximum, p.IntervaloSyncSegundos));
            chkNotificacoes.Checked = p.NotificacoesActivas;
            chkConfirmarSaida.Checked = p.ConfirmarSaida;
            chkIniciarSyncAuto.Checked = p.IniciarSyncAutomatico;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            var prefs = new PreferenciasLocais
            {
                NomeEstacao = txtNomeEstacao.Text.Trim(),
                DpiPadrao = cboDpi.SelectedItem?.ToString() ?? "500",
                IntervaloSyncSegundos = (int)numSyncIntervalo.Value,
                NotificacoesActivas = chkNotificacoes.Checked,
                ConfirmarSaida = chkConfirmarSaida.Checked,
                IniciarSyncAutomatico = chkIniciarSyncAuto.Checked
            };

            Directory.CreateDirectory(Path.GetDirectoryName(CaminhoFicheiro));
            File.WriteAllText(CaminhoFicheiro, _json.Serialize(prefs), Encoding.UTF8);

            if (prefs.IniciarSyncAutomatico)
                OfflineSyncWorker.Iniciar(prefs.IntervaloSyncSegundos);
            else
                OfflineSyncWorker.Parar();

            lblGuardado.Text = $"✓ Guardado às {DateTime.Now:HH:mm:ss}";
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            AplicarNaUi(new PreferenciasLocais());
            lblGuardado.Text = "Valores padrão restaurados (clique em Guardar para confirmar).";
        }
    }
}
