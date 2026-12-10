using Biblioteca.Domain.Entities;

namespace Biblioteca.Application.Interfaces;

public interface ILivroService
{
    Task<IEnumerable<Livro>> ListarAsync();
    Task<Livro?> BuscarPorIdAsync(int id);
    Task<Livro> CadastrarAsync(Livro livro);
    Task AtualizarAsync(Livro livro);
    Task ExcluirAsync(int id);
}
