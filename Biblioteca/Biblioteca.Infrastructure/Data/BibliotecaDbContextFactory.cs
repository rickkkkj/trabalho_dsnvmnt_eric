using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Biblioteca.Infrastructure.Data;

/// <summary>
/// Usada apenas pelas ferramentas do EF (dotnet ef) caso o projeto Web não possa ser usado como startup.
/// </summary>
public class BibliotecaDbContextFactory : IDesignTimeDbContextFactory<BibliotecaDbContext>
{
    public BibliotecaDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<BibliotecaDbContext>()
            .UseNpgsql("Host=localhost;Database=trabalho_dotnet;Username=postgres;Password=postgres")
            .Options;

        return new BibliotecaDbContext(options);
    }
}
