
namespace AprovaPlus.API.Models;

public class Usuario
{
    public int Id { get; set; }

    public string Nome { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string SenhaHash { get; set; } = string.Empty;

    public string Tipo { get; set; } = "Aluno";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
