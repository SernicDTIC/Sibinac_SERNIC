namespace SibinacDesktop.Models
{
    /// <summary>
    /// Módulo/ambiente do menu lateral que exige segunda autenticação.
    /// </summary>
    public class ModuloSistema
    {
        public string Codigo { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string Icone { get; set; }

        public ModuloSistema(string codigo, string titulo, string descricao, string icone)
        {
            Codigo = codigo;
            Titulo = titulo;
            Descricao = descricao;
            Icone = icone;
        }
    }
}
