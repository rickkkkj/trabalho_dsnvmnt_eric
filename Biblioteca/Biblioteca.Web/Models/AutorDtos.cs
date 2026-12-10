using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Web.Models;

/// <summary>Payload de entrada da API (POST/PUT) de Autores.</summary>
public class AutorRequest
{
    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Required, StringLength(80)]
    public string Nacionalidade { get; set; } = string.Empty;

    public DateTime DataNascimento { get; set; }
}

/// <summary>Resposta da API de Autores.</summary>
public record AutorResponse(int Id, string Nome, string Nacionalidade, DateTime DataNascimento);
