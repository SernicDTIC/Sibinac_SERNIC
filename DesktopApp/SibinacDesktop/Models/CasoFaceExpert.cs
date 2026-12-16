using System;

namespace SibinacDesktop.Models
{
    public sealed class CasoFaceExpert
    {
        public string Codigo { get; set; }
        public string Tipo { get; set; }
        public string Estado { get; set; }
        public string Prioridade { get; set; }
        public string Responsavel { get; set; }
        public string Origem { get; set; }
        public DateTime CriadoEm { get; set; }
        public int Identidades { get; set; }
    }
}
