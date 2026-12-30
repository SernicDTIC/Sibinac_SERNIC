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

        try
        {
            using AuthApiService authApi = new AuthApiService();
            using ServidoresLocais servidoresLocais = new ServidoresLocais();
            using MenuLateralForm menuLateral = new MenuLateralForm(authApi, servidoresLocais);
            menuLateral.Show();

            DialogResult resultadoSplash;
            using (SplashScreenForm splashScreenForm = new SplashScreenForm
            {
                AuthApi = authApi,
                ServidoresLocais = servidoresLocais
            })
            {
                resultadoSplash = splashScreenForm.ShowDialog();
            }

            if (resultadoSplash == DialogResult.OK && authApi.UtilizadorWeb != null)
            {
                BoletimOfflineSync.RegistarHandler();
                OfflineSyncWorker.Iniciar(intervaloSegundos: 30);
                FormBemVindo bemVindo = new FormBemVindo(authApi.UtilizadorWeb);
                bemVindo.ConfigurarArea(AreaAplicacao.ObterAreaUtil(Screen.PrimaryScreen.WorkingArea));
                bemVindo.Show(menuLateral);
                Application.Run(menuLateral);
            }
        }
        finally
        {
            OfflineSyncWorker.Parar();
            Application.Idle -= AplicarCursorMaoGlobal;
        }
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
            if (control is Button && control.Enabled && _cursorMaoAplicado.Add(control))
            {
                control.Cursor = Cursors.Hand;
            }
            AplicarCursorMao(control);
        }
    }
}