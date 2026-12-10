using Biblioteca.Domain.Entities;

namespace Biblioteca.Domain.Interfaces;

public interface ILivroRepository : IRepository<Livro>
{
    /// <summary>Lista os livros já carregando o Autor (Include).</summary>
    Task<IEnumerable<Livro>> ObterTodosComAutorAsync();

    /// <summary>Busca um livro por Id já carregando o Autor (Include).</summary>
    Task<Livro?> ObterPorIdComAutorAsync(int id);
}
