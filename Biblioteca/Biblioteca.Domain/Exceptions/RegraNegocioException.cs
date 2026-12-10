namespace Biblioteca.Domain.Exceptions;

/// <summary>
/// Lançada quando uma regra de negócio é violada (vira 400 Bad Request na API).
/// </summary>
public class RegraNegocioException : Exception
{
    public RegraNegocioException(string mensagem) : base(mensagem) { }
}
