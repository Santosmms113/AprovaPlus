
namespace AprovaPlus.API.Models;

public class Resposta
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public Usuario? Usuario { get; set; }

    public int QuestaoId { get; set; }

    public Questao? Questao { get; set; }

    public int AlternativaId { get; set; }

    public Alternativa? Alternativa { get; set; }

    public bool Correta { get; set; }

    public DateTime DataResposta { get; set; } = DateTime.UtcNow;
}
