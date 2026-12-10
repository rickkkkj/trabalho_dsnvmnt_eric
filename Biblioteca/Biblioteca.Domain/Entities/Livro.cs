using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade filha: cada Livro pertence a um único Autor.
/// </summary>
public class Livro
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título do livro.")]
    [StringLength(200, ErrorMessage = "O título deve ter no máximo 200 caracteres.")]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ano de publicação.")]
    [Display(Name = "Ano de publicação")]
    public int AnoPublicacao { get; set; }

    [Required(ErrorMessage = "Informe a quantidade em estoque.")]
    [Display(Name = "Quantidade em estoque")]
    public int QuantidadeEstoque { get; set; }

    // Chave estrangeira
    [Required(ErrorMessage = "Selecione um autor.")]
    [Display(Name = "Autor")]
    public int AutorId { get; set; }

    // Navegação
    public Autor? Autor { get; set; }
}
