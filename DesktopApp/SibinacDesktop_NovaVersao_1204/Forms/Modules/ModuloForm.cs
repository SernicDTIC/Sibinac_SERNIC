using System;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Modules
{
    /// <summary>
    /// Janela genérica de ambiente/módulo do SIBINAC.
    /// Servirá de base para as funcionalidades de cada módulo.
    /// </summary>
    public class ModuloForm : Form
    {
        private readonly ModuloSistema _modulo;
        private readonly Usuario _utilizador;

        public ModuloForm(ModuloSistema modulo, Usuario utilizador)
        {
            _modulo = modulo;
            _utilizador = utilizador;
            Services.ConfirmacaoFecho.Registar(this);
            BuildInterface();
        }

        /// <summary>Posiciona o módulo para preencher a área restante do ecrã.</summary>
        public void ConfigurarArea(Rectangle area)
        {
            StartPosition = FormStartPosition.Manual;
            Location = area.Location;
            Size = area.Size;
            MinimumSize = new Size(480, 360);
        }

        private void BuildInterface()
        {
            Text = $"SIBINAC — {_modulo.Titulo}";
            StartPosition = FormStartPosition.CenterParent;
            Width = 900;
            Height = 600;
            MinimumSize = new Size(720, 480);
            BackColor = Color.FromArgb(247, 250, 252);
            Font = new Font("Segoe UI", 9F);

            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = Color.FromArgb(13, 27, 42)
            };

            var lblIcone = new Label
            {
                Text = _modulo.Icone,
                Font = new Font("Segoe MDL2 Assets", 18F),
                ForeColor = Color.FromArgb(0, 200, 230),
                AutoSize = true,
                Location = new Point(18, 18)
            };

            var lblTitulo = new Label
            {
                Text = _modulo.Titulo.ToUpperInvariant(),
                Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(64, 16)
            };

            var lblUtilizador = new Label
            {
                Text = $"Sessão: {_utilizador?.NomeExibicao} ({_utilizador?.Perfil})",
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(190, 205, 224),
                AutoSize = true,
                Location = new Point(64, 44)
            };

            var btnFechar = new Button
            {
                Text = "✕",
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(0, 170, 220),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Size = new Size(34, 30),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Location = new Point(850, 20)
            };
            btnFechar.FlatAppearance.BorderSize = 0;
            btnFechar.Click += (s, e) => Close();

            header.Controls.Add(lblIcone);
            header.Controls.Add(lblTitulo);
            header.Controls.Add(lblUtilizador);
            header.Controls.Add(btnFechar);

            var pnlConteudo = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(24)
            };

            var lblPlaceholder = new Label
            {
                Text = $"Ambiente «{_modulo.Titulo}»\r\n\r\n" +
                       "Módulo em implementação.\r\n" +
                       "As funcionalidades deste ambiente serão disponibilizadas " +
                       "nas próximas iterações do SIBINAC.",
                Font = new Font("Segoe UI", 11F),
                ForeColor = Color.FromArgb(100, 116, 139),
                AutoSize = true,
                Location = new Point(24, 40)
            };

            pnlConteudo.Controls.Add(lblPlaceholder);

            Controls.Add(pnlConteudo);
            Controls.Add(header);
        }
    }
}
