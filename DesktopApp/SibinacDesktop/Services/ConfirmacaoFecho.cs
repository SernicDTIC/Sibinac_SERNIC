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

                DialogResult r = Perguntar(
                    form,
                    "Confirmar fecho",
                    "Deseja fechar esta janela?");
                if (r != DialogResult.Yes)
                    e.Cancel = true;
            };

            form.FormClosed += (s, e) =>
            {
                lock (_fechoAutorizado) { _fechoAutorizado.Remove(form); }
                lock (_formulariosRegistados) { _formulariosRegistados.Remove(form); }
            };
        }

        public static DialogResult Perguntar(Form owner, string titulo, string mensagem)
        {
            using (var popup = new FormPopupConfirmacao(titulo, mensagem))
            {
                Rectangle area = AreaAplicacao.ObterAreaUtil(Screen.FromControl(owner).WorkingArea);
                popup.Location = new Point(
                    area.Left + Math.Max(0, (area.Width - popup.Width) / 2),
                    area.Top + Math.Max(0, (area.Height - popup.Height) / 2));
                return popup.ShowDialog(owner);
            }
        }
    }
}
