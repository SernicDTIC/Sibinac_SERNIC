using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Controls;

namespace SibinacDesktop.Forms.AoVivo.AquisicaoAoVivo
{
    public partial class FormDashboardAquisicao : Form
    {
        private ConfiguracaoEstacao _config;
        private readonly string _agente;
        private List<RegistoAquisicaoAoVivo> _registos = new List<RegistoAquisicaoAoVivo>();

        public FormDashboardAquisicao()
            : this("Agente SERNIC")
        {
        }

        public FormDashboardAquisicao(string agente)
        {
            _agente = string.IsNullOrWhiteSpace(agente) ? "Agente SERNIC" : agente;
            InitializeComponent();
            EstiloSibinac.AplicarBase(this);

            dgvRecentes.Columns.Add("nr", "Nº Registo");
            dgvRecentes.Columns.Add("nome", "Nome Completo");
            dgvRecentes.Columns.Add("nivel", "Nível Orgânico");
            dgvRecentes.Columns.Add("unidade", "Unidade");
            dgvRecentes.Columns.Add("data", "Data");
            dgvRecentes.Columns.Add("sync", "Estado");
        }

        private void FormDashboardAquisicao_Load(object sender, EventArgs e)
        {
            _config = AquisicaoStorageService.CarregarConfigEstacao();
            AtualizarDashboard();
        }

        private void AtualizarDashboard()
        {
            lblUnidade.Text = $"Unidade: {EtapasCatalogo.ObterNomeNivel(_config.Nivel)} — {_config.NomeUnidade} | Scanner: {_config.ModeloScanner}";
            lblBadgeRede.Text = _config.ModoOfflineForcado ? "Modo Offline (Local)" : "SQLite • Pronto";
            lblBadgeRede.BackColor = _config.ModoOfflineForcado ? Paleta.Dourado : Paleta.CianoLogo;

            var resumo = AquisicaoStorageService.ObterResumoDashboard();
            lblKpiTotal.Text = $"Total Capturados\r\n{resumo.Total}";
            lblKpiHoje.Text = $"Capturados Hoje\r\n{resumo.Hoje}";
            lblKpiPendentes.Text = $"Pendentes Sync\r\n{resumo.Pendentes}";
            lblKpiQualidade.Text = $"Qualidade Média\r\n{resumo.QualidadeMedia:0}%";

            _registos = AquisicaoStorageService.ListarRegistos(false);
            dgvRecentes.Rows.Clear();
            foreach (var r in _registos)
            {
                int i = dgvRecentes.Rows.Add(r.NumeroRegisto, r.NomeCompleto,
                    EtapasCatalogo.ObterNomeNivel(r.NivelOrganico), r.NomeUnidade,
                    r.CriadoEm.ToString("dd/MM/yyyy HH:mm"), r.EstadoSincronizacao);
                dgvRecentes.Rows[i].Tag = r;
            }
        }

        private void btnNovaAquisicao_Click(object sender, EventArgs e)
        {
            bool repetir;
            do
            {
                repetir = false;
                using (var frm = new FormNovaAquisicao(_config, _agente))
                {
                    frm.WindowState = FormWindowState.Normal;
                    frm.StartPosition = FormStartPosition.Manual;
                    frm.Bounds = Bounds;
                    frm.ShowDialog(this);
                    repetir = frm.DesejaNovaAquisicao;
                }
            } while (repetir);

            AtualizarDashboard();
        }

        private void btnRegistos_Click(object sender, EventArgs e)
        {
            using (var frm = new FormRegistosAquisicao())
            {
                frm.ShowDialog(this);
            }
            AtualizarDashboard();
        }

        private void btnSincronizar_Click(object sender, EventArgs e)
        {
            int n = AquisicaoStorageService.SincronizarPendentes();
            MessageBox.Show(n == 0 ? "Não existem registos pendentes de sincronização." : $"{n} registo(s) sincronizado(s) com sucesso.",
                "SIBINAC — Sincronização", MessageBoxButtons.OK, MessageBoxIcon.Information);
            AtualizarDashboard();
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dgvRecentes.CurrentRow?.Tag is RegistoAquisicaoAoVivo reg)
                BoletimImpressaoService.VisualizarEImprimirFrenteVerso(reg, this);
            else
                MessageBox.Show("Selecione um registo na tabela para imprimir o boletim.", "SIBINAC",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEditor_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog { Filter = "Imagens|*.png;*.jpg;*.jpeg;*.bmp;*.tif;*.webp" })
            {
                if (ofd.ShowDialog(this) != DialogResult.OK) return;
                byte[] bytes = System.IO.File.ReadAllBytes(ofd.FileName);
                using (var editor = new FormEditorImagemBiometrica(bytes, false, System.IO.Path.GetFileName(ofd.FileName)))
                {
                    editor.ShowDialog(this);
                }
            }
        }

        private void btnConfigUnidade_Click(object sender, EventArgs e)
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Configuração da Unidade Orgânica — SERNIC";
                dlg.Size = new Size(460, 290);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;

                var lblN = new Label { Text = "Nível Orgânico:", Left = 16, Top = 18, Width = 120 };
                var cmbN = new ComboBox { Left = 144, Top = 15, Width = 286, DropDownStyle = ComboBoxStyle.DropDownList };
                foreach (NivelOrganicoSernic nv in Enum.GetValues(typeof(NivelOrganicoSernic)))
                    cmbN.Items.Add(nv);
                cmbN.SelectedItem = _config.Nivel;

                var lblU = new Label { Text = "Nome da Unidade:", Left = 16, Top = 52, Width = 120 };
                var txtU = new TextBox { Left = 144, Top = 49, Width = 286, Text = _config.NomeUnidade };

                var lblC = new Label { Text = "Código:", Left = 16, Top = 86, Width = 120 };
                var txtC = new TextBox { Left = 144, Top = 83, Width = 286, Text = _config.CodigoUnidade };

                var lblP = new Label { Text = "Província:", Left = 16, Top = 120, Width = 120 };
                var txtP = new TextBox { Left = 144, Top = 117, Width = 286, Text = _config.Provincia };

                var chkOff = new CheckBox { Text = "Operar em Modo Offline (guardar apenas no SQLite local)", Left = 144, Top = 152, Width = 290, Checked = _config.ModoOfflineForcado };

                var ok = new Button { Text = "Guardar", DialogResult = DialogResult.OK, Left = 264, Top = 198, Width = 80 };
                var cancel = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Left = 350, Top = 198, Width = 80 };

                dlg.Controls.AddRange(new Control[] { lblN, cmbN, lblU, txtU, lblC, txtC, lblP, txtP, chkOff, ok, cancel });
                dlg.AcceptButton = ok;
                dlg.CancelButton = cancel;

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    _config.Nivel = (NivelOrganicoSernic)cmbN.SelectedItem;
                    _config.NomeUnidade = txtU.Text.Trim();
                    _config.CodigoUnidade = txtC.Text.Trim();
                    _config.Provincia = txtP.Text.Trim();
                    _config.ModoOfflineForcado = chkOff.Checked;
                    AquisicaoStorageService.GuardarConfigEstacao(_config);
                    AtualizarDashboard();
                }
            }
        }
    }
}
