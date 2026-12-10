using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

public interface IAutorService
{
    Task<IEnumerable<Autor>> ListarAsync();
    Task<Autor?> BuscarPorIdAsync(int id);
    Task<Autor> CadastrarAsync(Autor autor);
    Task AtualizarAsync(Autor autor);
    Task ExcluirAsync(int id);
}
