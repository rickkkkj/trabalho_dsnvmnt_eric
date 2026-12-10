using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces;

public interface IAutorRepository : IRepository<Autor>
{
    Task<bool> ExisteAsync(int id);
    Task<bool> PossuiLivrosAsync(int autorId);
}
