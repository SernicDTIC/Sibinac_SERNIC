using System;
using System.Drawing;
using System.Windows.Forms;
using SibinacDesktop.Models;

namespace SibinacDesktop.Forms.Modules;

public class ModuloForm : Form
{
	private readonly ModuloSistema _modulo;

	private readonly Usuario _utilizador;

	public ModuloForm(ModuloSistema modulo, Usuario utilizador)
	{
		_modulo = modulo;
		_utilizador = utilizador;
		BuildInterface();
	}

	public void ConfigurarArea(Rectangle area)
	{
		StartPosition = FormStartPosition.Manual;
		Location = area.Location;
		Size = area.Size;
		MinimumSize = new Size(480, 360);
	}

	private void BuildInterface()
	{
		Text = "SIBINAC — " + _modulo.Titulo;
		StartPosition = FormStartPosition.CenterParent;
		Width = 900;
		Height = 600;
		MinimumSize = new Size(720, 480);
		BackColor = Color.FromArgb(241, 244, 248);
		Font = new Font("Segoe UI", 9f);
		Panel panel = new Panel
		{
			Dock = DockStyle.Top,
			Height = 70,
			BackColor = Color.FromArgb(15, 35, 60)
		};
		Label value = new Label
		{
			Text = _modulo.Icone,
			Font = new Font("Segoe MDL2 Assets", 18f),
			ForeColor = Color.FromArgb(212, 160, 23),
			AutoSize = true,
			Location = new Point(18, 18)
		};
		Label value2 = new Label
		{
			Text = _modulo.Titulo.ToUpperInvariant(),
			Font = new Font("Segoe UI Semibold", 14f, FontStyle.Bold),
			ForeColor = Color.White,
			AutoSize = true,
			Location = new Point(64, 16)
		};
		Label label = new Label();
		label.Text = "Sessão: " + _utilizador?.NomeExibicao + " (" + _utilizador?.Perfil + ")";
		label.Font = new Font("Segoe UI", 8.5f);
		label.ForeColor = Color.FromArgb(190, 205, 224);
		label.AutoSize = true;
		label.Location = new Point(64, 44);
		Label value3 = label;
		Button button = new Button
		{
			Text = "✕",
			FlatStyle = FlatStyle.Flat,
			BackColor = Color.FromArgb(200, 50, 30),
			ForeColor = Color.White,
			Font = new Font("Segoe UI", 11f, FontStyle.Bold),
			Size = new Size(34, 30),
			Cursor = Cursors.Hand,
			Anchor = (AnchorStyles.Top | AnchorStyles.Right),
			Location = new Point(850, 20)
		};
		button.FlatAppearance.BorderSize = 0;
		button.Click += (object s, EventArgs e) =>
		{
			Close();
		};
		panel.Controls.Add(value);
		panel.Controls.Add(value2);
		panel.Controls.Add(value3);
		panel.Controls.Add(button);
		Panel panel2 = new Panel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(24)
		};
		Label value4 = new Label
		{
			Text = "Ambiente «" + _modulo.Titulo + "»\r\n\r\nMódulo em implementação.\r\nAs funcionalidades deste ambiente serão disponibilizadas nas próximas iterações do SIBINAC.",
			Font = new Font("Segoe UI", 11f),
			ForeColor = Color.FromArgb(100, 116, 139),
			AutoSize = true,
			Location = new Point(24, 40)
		};
		panel2.Controls.Add(value4);
		Controls.Add(panel2);
		Controls.Add(panel);
	}
}
