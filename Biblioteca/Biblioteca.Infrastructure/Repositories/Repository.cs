using Biblioteca.Domain.Interfaces;
using Biblioteca.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Biblioteca.Infrastructure.Repositories;

/// <summary>
/// Implementação genérica do Repository Pattern com EF Core.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    protected readonly BibliotecaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(BibliotecaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public virtual async Task<IEnumerable<T>> ObterTodosAsync() =>
        await _dbSet.AsNoTracking().ToListAsync();

    public virtual async Task<T?> ObterPorIdAsync(int id) =>
        await _dbSet.FindAsync(id);

    public virtual async Task AdicionarAsync(T entidade)
    {
        await _dbSet.AddAsync(entidade);
        await _context.SaveChangesAsync();
    }

    public virtual async Task AtualizarAsync(T entidade)
    {
        _dbSet.Update(entidade);
        await _context.SaveChangesAsync();
    }

    public virtual async Task RemoverAsync(T entidade)
    {
        _dbSet.Remove(entidade);
        await _context.SaveChangesAsync();
    }
}
