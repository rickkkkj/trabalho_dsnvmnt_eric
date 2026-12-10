using Biblioteca.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Data;

public class BibliotecaDbContext : DbContext
{
    public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

    public DbSet<Autor> Autores => Set<Autor>();
    public DbSet<Livro> Livros => Set<Livro>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Autor>(entity =>
        {
            entity.ToTable("Autores");
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Nome).IsRequired().HasMaxLength(150);
            entity.Property(a => a.Nacionalidade).IsRequired().HasMaxLength(80);
            entity.Property(a => a.DataNascimento).HasColumnType("date");
        });

        modelBuilder.Entity<Livro>(entity =>
        {
            entity.ToTable("Livros");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.Titulo).IsRequired().HasMaxLength(200);
            entity.Property(l => l.AnoPublicacao).IsRequired();
            entity.Property(l => l.QuantidadeEstoque).IsRequired();

            // Relacionamento 1:N — Autor (1) -> Livro (N)
            entity.HasOne(l => l.Autor)
                  .WithMany(a => a.Livros)
                  .HasForeignKey(l => l.AutorId)
                  .OnDelete(DeleteBehavior.Restrict); // reforça a RN01 no banco
        });
    }
}
