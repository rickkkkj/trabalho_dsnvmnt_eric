using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

/// <summary>
/// Regras de negócio do Autor.
///  - RN01: não é permitido excluir um autor que possua livros vinculados.
///  - RN02: a data de nascimento não pode estar no futuro.
/// </summary>
public class AutorService : IAutorService
{
    private readonly IAutorRepository _autorRepository;

    public AutorService(IAutorRepository autorRepository)
    {
        _autorRepository = autorRepository;
    }

    public Task<IEnumerable<Autor>> ListarAsync() => _autorRepository.ObterTodosAsync();

    public Task<Autor?> BuscarPorIdAsync(int id) => _autorRepository.ObterPorIdAsync(id);

    public async Task<Autor> CadastrarAsync(Autor autor)
    {
        Validar(autor);
        await _autorRepository.AdicionarAsync(autor);
        return autor;
    }

    public async Task AtualizarAsync(Autor autor)
    {
        var existente = await _autorRepository.ObterPorIdAsync(autor.Id)
            ?? throw new EntidadeNaoEncontradaException($"Autor {autor.Id} não encontrado.");

        Validar(autor);

        existente.Nome = autor.Nome.Trim();
        existente.Nacionalidade = autor.Nacionalidade.Trim();
        existente.DataNascimento = autor.DataNascimento.Date;

        await _autorRepository.AtualizarAsync(existente);
    }

    public async Task ExcluirAsync(int id)
    {
        var autor = await _autorRepository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException($"Autor {id} não encontrado.");

        // RN01: impedir exclusão do pai se existirem filhos
        if (await _autorRepository.PossuiLivrosAsync(id))
            throw new RegraNegocioException(
                $"Não é possível excluir o autor \"{autor.Nome}\" porque existem livros vinculados a ele.");

        await _autorRepository.RemoverAsync(autor);
    }

    private static void Validar(Autor autor)
    {
        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new RegraNegocioException("O nome do autor é obrigatório.");

        if (string.IsNullOrWhiteSpace(autor.Nacionalidade))
            throw new RegraNegocioException("A nacionalidade do autor é obrigatória.");

        // RN02: data de nascimento não pode ser futura
        if (autor.DataNascimento.Date > DateTime.Today)
            throw new RegraNegocioException("A data de nascimento não pode estar no futuro.");

        autor.Nome = autor.Nome.Trim();
        autor.Nacionalidade = autor.Nacionalidade.Trim();
        autor.DataNascimento = autor.DataNascimento.Date;
    }
}
