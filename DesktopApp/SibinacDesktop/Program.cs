using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Services;

namespace SibinacDesktop;

internal static class Program
{
	private static readonly HashSet<Control> _cursorMaoAplicado = new HashSet<Control>();

	[STAThread]
	private static void Main()
	{
		Application.EnableVisualStyles();
		Application.SetCompatibleTextRenderingDefault(defaultValue: false);
		Application.Idle += AplicarCursorMaoGlobal;
		AuthApiService authApi = new AuthApiService();
		using SplashScreenForm splashScreenForm = new SplashScreenForm
		{
			AuthApi = authApi
		};
		splashScreenForm.Show();
		Application.Run(new MenuLateralForm(authApi));
	}

	private static void AplicarCursorMaoGlobal(object sender, EventArgs e)
	{
		foreach (Form openForm in Application.OpenForms)
		{
			AplicarCursorMao(openForm);
		}
	}

	private static void AplicarCursorMao(Control raiz)
	{
		foreach (Control control in raiz.Controls)
		{
			if (control is Button && _cursorMaoAplicado.Add(control))
			{
				control.Cursor = Cursors.Hand;
			}
			AplicarCursorMao(control);
		}
	}
}
