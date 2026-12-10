using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

public class LivroRepository : Repository<Livro>, ILivroRepository
{
    public LivroRepository(BibliotecaDbContext context) : base(context) { }

    public async Task<IEnumerable<Livro>> ObterTodosComAutorAsync() =>
        await _dbSet.AsNoTracking()
                    .Include(l => l.Autor)
                    .OrderBy(l => l.Titulo)
                    .ToListAsync();

    public Task<Livro?> ObterPorIdComAutorAsync(int id) =>
        _dbSet.AsNoTracking()
              .Include(l => l.Autor)
              .FirstOrDefaultAsync(l => l.Id == id);
}
