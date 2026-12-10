using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Domain.Entities;

/// <summary>
/// Entidade pai: um Autor pode ter vários Livros (1:N).
/// </summary>
public class Autor
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do autor.")]
    [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a nacionalidade.")]
    [StringLength(80, ErrorMessage = "A nacionalidade deve ter no máximo 80 caracteres.")]
    public string Nacionalidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a data de nascimento.")]
    [Display(Name = "Data de nascimento")]
    [DataType(DataType.Date)]
    public DateTime DataNascimento { get; set; }

    // Navegação 1:N
    public ICollection<Livro> Livros { get; set; } = new List<Livro>();
}
