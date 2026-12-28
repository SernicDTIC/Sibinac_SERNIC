using System.ComponentModel.DataAnnotations;

namespace Sibinac.Api.Models;

/// <summary>Dados do endpoint legado de cadastro, que cria contas com perfil Consulta.</summary>
public sealed record CreatePublicUserRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public required string Username { get; init; }

    [Required, StringLength(128, MinimumLength = 6)]
    public required string Password { get; init; }

    [Required, StringLength(200, MinimumLength = 1)]
    public required string Nome { get; init; }

    [EmailAddress, StringLength(320)]
    public string? Email { get; init; }
}

/// <summary>Dados da conta criada, sem incluir a palavra-passe ou o hash.</summary>
public sealed record PublicUserCreatedResponse(
    long Id,
    string Username,
    string Nome,
    string Perfil,
    string? Email);

/// <summary>Resposta de sucesso do cadastro compatível com clientes antigos.</summary>
public sealed record CreatePublicUserResponse(
    bool Success,
    PublicUserCreatedResponse Usuario);
