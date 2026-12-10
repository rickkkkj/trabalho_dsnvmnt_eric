using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public class AutorRepository : Repository<Autor>, IAutorRepository
{
    public AutorRepository(BibliotecaDbContext context) : base(context) { }

    public override async Task<IEnumerable<Autor>> ObterTodosAsync() =>
        await _dbSet.AsNoTracking().OrderBy(a => a.Nome).ToListAsync();

    public Task<bool> ExisteAsync(int id) =>
        _dbSet.AnyAsync(a => a.Id == id);

    public Task<bool> PossuiLivrosAsync(int autorId) =>
        _context.Livros.AnyAsync(l => l.AutorId == autorId);
}
