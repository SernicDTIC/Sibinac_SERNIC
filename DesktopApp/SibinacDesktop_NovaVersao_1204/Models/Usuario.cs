using System;

namespace SibinacDesktop.Models
{
    /// <summary>
    /// Representa um utilizador autenticado no portal web SIBINAC.
    /// </summary>
    public class Usuario
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Nome { get; set; }
        public string Perfil { get; set; }
        public string Email { get; set; }
        public bool Ativo { get; set; }
        public DateTime? UltimoAcesso { get; set; }

        public Usuario() { }

        public Usuario(int id, string username, string nome, string perfil, string email)
        {
            Id = id;
            Username = username;
            Nome = nome;
            Perfil = perfil;
            Email = email;
            Ativo = true;
        }

        public string NomeExibicao => string.IsNullOrWhiteSpace(Nome) ? Username : Nome;

        /// <summary>Nível de acesso derivado do perfil (ver Models/Acesso).</summary>
        public int Nivel => Acesso.NivelDoPerfil(Perfil);

        public string NivelNome => Acesso.NomeNivel(Nivel);
    }
}
