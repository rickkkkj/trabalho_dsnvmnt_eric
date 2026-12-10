using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade filha (Livro). Rota base: /api/livros
/// </summary>
// [Area("Api")] separa estes controllers dos controllers MVC de mesmo nome,
// evitando que os Tag Helpers (asp-controller/asp-action) gerem links para a API.
[Area("Api")]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class LivrosController : ControllerBase
{
    private readonly ILivroService _livroService;

    public LivrosController(ILivroService livroService)
    {
        _livroService = livroService;
    }

    // GET /api/livros
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<LivroResponse>>> GetAll()
    {
        var livros = await _livroService.ListarAsync();
        return Ok(livros.Select(ParaResponse));
    }

    // GET /api/livros/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> GetById(int id)
    {
        var livro = await _livroService.BuscarPorIdAsync(id);
        if (livro is null)
            return NotFound(new { erro = $"Livro {id} não encontrado." });

        return Ok(ParaResponse(livro));
    }

    // POST /api/livros
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LivroResponse>> Create([FromBody] LivroRequest request)
    {
        try
        {
            var livro = new Livro
            {
                Titulo = request.Titulo,
                AnoPublicacao = request.AnoPublicacao,
                QuantidadeEstoque = request.QuantidadeEstoque,
                AutorId = request.AutorId
            };

            await _livroService.CadastrarAsync(livro);

            var criado = await _livroService.BuscarPorIdAsync(livro.Id);
            return CreatedAtAction(nameof(GetById), new { id = livro.Id }, ParaResponse(criado ?? livro));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // PUT /api/livros/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<LivroResponse>> Update(int id, [FromBody] LivroRequest request)
    {
        try
        {
            var livro = new Livro
            {
                Id = id,
                Titulo = request.Titulo,
                AnoPublicacao = request.AnoPublicacao,
                QuantidadeEstoque = request.QuantidadeEstoque,
                AutorId = request.AutorId
            };

            await _livroService.AtualizarAsync(livro);

            var atualizado = await _livroService.BuscarPorIdAsync(id);
            return Ok(ParaResponse(atualizado!));
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // DELETE /api/livros/5
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _livroService.ExcluirAsync(id);
            return NoContent();
        }
        catch (EntidadeNaoEncontradaException ex)
        {
            return NotFound(new { erro = ex.Message });
        }
    }

    private static LivroResponse ParaResponse(Livro l) =>
        new(l.Id, l.Titulo, l.AnoPublicacao, l.QuantidadeEstoque, l.AutorId, l.Autor?.Nome);
}
