
using AprovaPlus.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AprovaPlus.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; }

    public DbSet<Disciplina> Disciplinas { get; set; }

    public DbSet<Material> Materiais { get; set; }

    public DbSet<Questao> Questoes { get; set; }

    public DbSet<Alternativa> Alternativas { get; set; }

    public DbSet<Resposta> Respostas { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Impede o cadastro de dois usuários com o mesmo e-mail.
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
