using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SibinacDesktop.Services
{
    public static class AreaAplicacao
    {
        public const int LarguraAppBar = 150;

        public static Rectangle ObterAreaUtil(Rectangle areaTrabalho)
        {
            int larguraAppBar = Math.Min(LarguraAppBar, Math.Max(0, areaTrabalho.Width - 1));
            return new Rectangle(
                areaTrabalho.Left + larguraAppBar,
                areaTrabalho.Top,
                Math.Max(1, areaTrabalho.Width - larguraAppBar),
                areaTrabalho.Height);
        }
    }

    /// <summary>
    /// Minimiza para a barra de tarefas a janela do navegador que
    /// apresenta o portal de autenticação web do SIBINAC,
    /// identificada pelo título da página.
    /// </summary>
    public static class MinimizarNavegador
    {
        private const int SW_MINIMIZE = 6;

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>Minimiza janelas visíveis cujo título contenha o filtro.</summary>
        public static void MinimizarJanelasComTitulo(string filtro, int tentativas = 6)
        {
            Task.Run(async () =>
            {
                // O título do navegador actualiza após o carregamento da página;
                // tenta algumas vezes com pequenos intervalos.
                for (int i = 0; i < tentativas; i++)
                {
                    await Task.Delay(700);
                    try
                    {
                        EnumWindows((hWnd, lParam) =>
                        {
                            if (!IsWindowVisible(hWnd)) return true;

                            uint pidDono;
                            GetWindowThreadProcessId(hWnd, out pidDono);
                            if (pidDono == (uint)Process.GetCurrentProcess().Id)
                                return true; // nunca minimiza janelas da própria app

                            var sb = new StringBuilder(512);
                            GetWindowText(hWnd, sb, sb.Capacity);
                            var titulo = sb.ToString();

                            if (titulo.IndexOf(filtro, StringComparison.OrdinalIgnoreCase) >= 0)
                                ShowWindowAsync(hWnd, SW_MINIMIZE);

                            return true;
                        }, IntPtr.Zero);
                    }
                    catch { }
                }
            });
        }
    }
}
