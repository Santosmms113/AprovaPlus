
namespace AprovaPlus.API.Models;

public class Questao
{
    public int Id { get; set; }

    public string Enunciado { get; set; } = string.Empty;

    public string Explicacao { get; set; } = string.Empty;

    public int DisciplinaId { get; set; }

    public Disciplina? Disciplina { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
