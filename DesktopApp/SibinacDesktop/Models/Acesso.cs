namespace SibinacDesktop.Models
{
    /// <summary>
    /// Níveis de acesso do SIBINAC, derivados do perfil guardado na BD
    /// (usuarios.perfil). A mesma escala é usada pela API central e pelo portal web.
    /// </summary>
    public static class Acesso
    {
        public const int Consulta = 1;
        public const int Operador = 2;
        public const int Expert = 3;
        public const int Administrador = 4;
        public const int SuperAdmin = 5;

        /// <summary>Deriva o nível numérico a partir do perfil textual.</summary>
        public static int NivelDoPerfil(string perfil)
        {
            var p = (perfil ?? "").ToLowerInvariant();
            if (p.Contains("super") && (p.Contains("admin") || p.Contains("administrador"))) return SuperAdmin;
            if (p.Contains("administrador") || p.Contains("admin") ||
                p.Contains("gestor") || p.Contains("gerente") ||
                p.Contains("coordenador") || p.Contains("supervisor")) return Administrador;
            if (p.Contains("expert")) return Expert;
            if (p.Contains("operador") || p.Contains("analista") ||
                p.Contains("perito") || p.Contains("tecnico") || p.Contains("especialista")) return Operador;
            return Consulta;
        }

        public static string NomeNivel(int nivel)
        {
            switch (nivel)
            {
                case SuperAdmin: return "SuperAdmin";
                case Administrador: return "Administrador";
                case Expert: return "Expert";
                case Operador: return "Operador";
                default: return "Consulta";
            }
        }

        /// <summary>
        /// Indica se o nível pode abrir o módulo do menu lateral.
        /// SuperAdmin vê tudo; Administrador só Manutenção de Dados;
        /// Expert só a área Pessoa; Operador só Aquisição de Boletim em Latente.
        /// </summary>
        public static bool PodeVerModulo(ModuloSistema modulo, int nivel)
        {
            if (nivel >= SuperAdmin) return true;
            if (modulo == null || string.IsNullOrWhiteSpace(modulo.Codigo)) return false;

            switch (modulo.Codigo)
            {
                case "GER-MAN-DADOS":
                case "LAT-MAN-DADOS":
                    return nivel >= Administrador;

                case "LAT-AQUIS-BOL":
                    return nivel == Operador;

                case "PES-PER-LAT":
                case "PES-PAG-PRIN":
                case "PES-COMP-REG":
                    return nivel == Expert;

                default:
                    return false;
            }
        }
    }
}
