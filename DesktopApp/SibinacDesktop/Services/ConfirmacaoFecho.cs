using System;
using System.Drawing;
using System.Collections.Generic;
using System.Windows.Forms;
using SibinacDesktop.Forms.Main;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// Confirma o fecho de janelas principais do SIBINAC e cancela a ação
    /// quando o utilizador escolhe continuar a trabalhar.
    /// </summary>
    public static class ConfirmacaoFecho
    {
        // Formulários cujo próximo fecho foi autorizado programaticamente
        // (ex.: transição Workflow → Captura de Boletim) — não perguntam.
        private static readonly HashSet<Form> _fechoAutorizado = new HashSet<Form>();
        private static readonly HashSet<Form> _formulariosRegistados = new HashSet<Form>();

        /// <summary>
        /// Autoriza o próximo fecho do formulário sem pedir confirmação.
        /// Usar antes de Close()/Hide() intencional (navegação entre etapas).
        /// </summary>
        public static void IgnorarProximoFecho(Form form)
        {
            if (form == null) return;
            lock (_fechoAutorizado) { _fechoAutorizado.Add(form); }
        }

        public static void Registar(Form form)
        {
            if (form == null) return;
            lock (_formulariosRegistados)
            {
                if (!_formulariosRegistados.Add(form))
                    return;
            }

            form.FormClosing += (s, e) =>
            {
                if (e.CloseReason != CloseReason.UserClosing)
                    return;

                bool autorizado;
                lock (_fechoAutorizado)
                {
                    autorizado = _fechoAutorizado.Remove(form);
                }
                if (autorizado)
                    return;

                DialogResult r;
                if (form is MenuLateralForm || form is FormBemVindo)
                {
                    r = PerguntarSaidaSistema(form);
                }
                else
                {
                    string nomeTela = ObterNomeTela(form);
                    r = Perguntar(
                        form,
                        "Fechar janela",
                        $"Está prestes a sair de «{nomeTela}».\r\nDeseja fechar esta tela e voltar ao ecrã inicial?",
                        "Não",
                        "Sim, Fechar");
                }

                if (r != DialogResult.Yes)
                    e.Cancel = true;
            };

            form.FormClosed += (s, e) =>
            {
                lock (_fechoAutorizado) { _fechoAutorizado.Remove(form); }
                lock (_formulariosRegistados) { _formulariosRegistados.Remove(form); }
            };
        }

        public static DialogResult PerguntarSaidaSistema(Form owner)
        {
            return Perguntar(
                owner,
                "Sair do sistema",
                "Tem a certeza que deseja sair do SIBINAC?\r\nA sessão atual será encerrada e todas as janelas serão fechadas.",
                "Não",
                "Sim, Sair do Sistema");
        }

        public static DialogResult Perguntar(Form owner, string titulo, string mensagem)
        {
            return Perguntar(owner, titulo, mensagem, "Não", "Sim, Fechar");
        }

        public static DialogResult Perguntar(Form owner, string titulo, string mensagem, string textoNao, string textoSim)
        {
            using (var popup = new FormPopupConfirmacao(titulo, mensagem, textoNao, textoSim))
            {
                Rectangle area = AreaAplicacao.ObterAreaUtil(Screen.FromControl(owner).WorkingArea);
                popup.Location = new Point(
                    area.Left + Math.Max(0, (area.Width - popup.Width) / 2),
                    area.Top + Math.Max(0, (area.Height - popup.Height) / 2));
                return popup.ShowDialog(owner);
            }
        }

        private static string ObterNomeTela(Form form)
        {
            string titulo = form?.Text?.Trim();
            if (string.IsNullOrWhiteSpace(titulo))
                return "esta janela";

            string[] prefixos =
            {
                "SIBINAC — ",
                "SIBINAC - ",
                "SIBINAC | ",
                "SERNIC — ",
                "SERNIC - ",
                "SERNIC | "
            };

            foreach (var prefixo in prefixos)
            {
                if (titulo.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase))
                {
                    string limpo = titulo.Substring(prefixo.Length).Trim();
                    if (!string.IsNullOrWhiteSpace(limpo))
                        return limpo;
                }
            }

            return titulo;
        }
    }
}
