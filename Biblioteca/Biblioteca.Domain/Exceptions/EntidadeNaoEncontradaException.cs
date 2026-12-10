namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada quando o registro procurado não existe (vira 404 Not Found na API).
/// </summary>
public class EntidadeNaoEncontradaException : Exception
{
    public EntidadeNaoEncontradaException(string mensagem) : base(mensagem) { }
}
