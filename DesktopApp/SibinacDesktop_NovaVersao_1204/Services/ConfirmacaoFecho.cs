using System.Collections.Generic;
using System.Windows.Forms;

namespace SibinacDesktop.Services
{
    /// <summary>
    /// Confirmação de fecho de janelas de módulo: pergunta ao utilizador e
    /// cancela o fecho se a resposta não for «Sim」. Só afeta a janela em
    /// causa — nunca o appbar (MenuLateralForm).
    /// </summary>
    public static class ConfirmacaoFecho
    {
        // Formulários cujo próximo fecho foi autorizado programaticamente
        // (ex.: transição Workflow → Captura de Boletim) — não perguntam.
        private static readonly HashSet<Form> _fechoAutorizado = new HashSet<Form>();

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

                var r = MessageBox.Show(
                    form,
                    "Deseja fechar esta janela?",
                    "SIBINAC — Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                    e.Cancel = true;
            };

            form.FormClosed += (s, e) =>
            {
                lock (_fechoAutorizado) { _fechoAutorizado.Remove(form); }
            };
        }
    }
}
