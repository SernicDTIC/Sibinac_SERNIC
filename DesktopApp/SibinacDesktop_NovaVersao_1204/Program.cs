using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SibinacDesktop.Forms.Main;
using SibinacDesktop.Services;

namespace SibinacDesktop
{
    internal static class Program
    {
        private static readonly HashSet<Control> _cursorMaoAplicado = new HashSet<Control>();

        /// <summary>
        /// The main entry point for the application.
        /// Fluxo: SplashScreen (varredura) + Menu lateral + Portal Web de login
        /// em simultâneo → menu só fica operacional após login web.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Idle += AplicarCursorMaoGlobal;

            var authApi = new AuthApiService();

            using (var splash = new SplashScreenForm { AuthApi = authApi })
            {
                // O splash executa a varredura; o menu lateral aparece
                // juntamente com o portal web, mas inactivo até ao login.
                splash.Show();

                var menu = new MenuLateralForm(authApi);
                Application.Run(menu);
            }
        }

        private static void AplicarCursorMaoGlobal(object sender, EventArgs e)
        {
            foreach (Form form in Application.OpenForms)
                AplicarCursorMao(form);
        }

        private static void AplicarCursorMao(Control raiz)
        {
            var filhos = new List<Control>();
            try { foreach (Control c in raiz.Controls) filhos.Add(c); }
            catch { return; }

            foreach (Control filho in filhos)
            {
                try
                {
                    if (filho == null || filho.IsDisposed || !filho.IsHandleCreated)
                        continue;

                    if (filho is Button && _cursorMaoAplicado.Add(filho))
                        filho.Cursor = Cursors.Hand;

                    AplicarCursorMao(filho);
                }
                catch { /* controlo a ser destruído — ignora */ }
            }
        }
    }
}
