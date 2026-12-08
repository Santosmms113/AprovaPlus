
namespace AprovaPlus.API.Models;

public class Material
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Url { get; set; } = string.Empty;

    public int DisciplinaId { get; set; }

    public Disciplina? Disciplina { get; set; }

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
}
