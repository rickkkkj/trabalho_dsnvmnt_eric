using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Web.Models;

/// <summary>Payload de entrada da API (POST/PUT) de Livros.</summary>
public class LivroRequest
{
    [Required, StringLength(200)]
    public string Titulo { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public int QuantidadeEstoque { get; set; }

    public int AutorId { get; set; }
}

/// <summary>Resposta da API de Livros (evita ciclo Livro -> Autor -> Livros).</summary>
public record LivroResponse(int Id, string Titulo, int AnoPublicacao, int QuantidadeEstoque, int AutorId, string? AutorNome);
