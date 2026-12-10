using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

/// <summary>
/// Regras de negócio do Livro.
///  - RN03: a quantidade em estoque não pode ser negativa.
///  - RN04: o ano de publicação deve estar entre 1450 (prensa de Gutenberg) e o ano atual.
///  - RN05: o livro deve estar vinculado a um autor existente.
/// </summary>
public class LivroService : ILivroService
{
    public const int AnoMinimoPublicacao = 1450;

    private readonly ILivroRepository _livroRepository;
    private readonly IAutorRepository _autorRepository;

    public LivroService(ILivroRepository livroRepository, IAutorRepository autorRepository)
    {
        _livroRepository = livroRepository;
        _autorRepository = autorRepository;
    }

    public Task<IEnumerable<Livro>> ListarAsync() => _livroRepository.ObterTodosComAutorAsync();

    public Task<Livro?> BuscarPorIdAsync(int id) => _livroRepository.ObterPorIdComAutorAsync(id);

    public async Task<Livro> CadastrarAsync(Livro livro)
    {
        await ValidarAsync(livro);
        await _livroRepository.AdicionarAsync(livro);
        return livro;
    }

    public async Task AtualizarAsync(Livro livro)
    {
        var existente = await _livroRepository.ObterPorIdAsync(livro.Id)
            ?? throw new EntidadeNaoEncontradaException($"Livro {livro.Id} não encontrado.");

        await ValidarAsync(livro);

        existente.Titulo = livro.Titulo;
        existente.AnoPublicacao = livro.AnoPublicacao;
        existente.QuantidadeEstoque = livro.QuantidadeEstoque;
        existente.AutorId = livro.AutorId;

        await _livroRepository.AtualizarAsync(existente);
    }

    public async Task ExcluirAsync(int id)
    {
        var livro = await _livroRepository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException($"Livro {id} não encontrado.");

        await _livroRepository.RemoverAsync(livro);
    }

    private async Task ValidarAsync(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            throw new RegraNegocioException("O título do livro é obrigatório.");

        // RN03
        if (livro.QuantidadeEstoque < 0)
            throw new RegraNegocioException("A quantidade em estoque não pode ser negativa.");

        // RN04
        var anoAtual = DateTime.Today.Year;
        if (livro.AnoPublicacao < AnoMinimoPublicacao || livro.AnoPublicacao > anoAtual)
            throw new RegraNegocioException(
                $"O ano de publicação deve estar entre {AnoMinimoPublicacao} e {anoAtual}.");

        // RN05
        if (!await _autorRepository.ExisteAsync(livro.AutorId))
            throw new RegraNegocioException($"O autor informado (Id {livro.AutorId}) não existe.");

        livro.Titulo = livro.Titulo.Trim();
    }
}
