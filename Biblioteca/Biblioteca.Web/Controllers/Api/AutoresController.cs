using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers.Api;

/// <summary>
/// API REST da entidade pai (Autor) — opcional no enunciado. Rota base: /api/autores
/// </summary>
// [Area("Api")] separa estes controllers dos controllers MVC de mesmo nome,
// evitando que os Tag Helpers (asp-controller/asp-action) gerem links para a API.
[Area("Api")]
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AutoresController : ControllerBase
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    // GET /api/autores
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<AutorResponse>>> GetAll()
    {
        var autores = await _autorService.ListarAsync();
        return Ok(autores.Select(ParaResponse));
    }

    // GET /api/autores/5
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponse>> GetById(int id)
    {
        var autor = await _autorService.BuscarPorIdAsync(id);
        if (autor is null)
            return NotFound(new { erro = $"Autor {id} não encontrado." });

        return Ok(ParaResponse(autor));
    }

    // POST /api/autores
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AutorResponse>> Create([FromBody] AutorRequest request)
    {
        try
        {
            var autor = new Autor
            {
                Nome = request.Nome,
                Nacionalidade = request.Nacionalidade,
                DataNascimento = request.DataNascimento
            };

            await _autorService.CadastrarAsync(autor);
            return CreatedAtAction(nameof(GetById), new { id = autor.Id }, ParaResponse(autor));
        }
        catch (RegraNegocioException ex)
        {
            return BadRequest(new { erro = ex.Message });
        }
    }

    // PUT /api/autores/5
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AutorResponse>> Update(int id, [FromBody] AutorRequest request)
    {
        try
        {
            var autor = new Autor
            {
                Id = id,
                Nome = request.Nome,
                Nacionalidade = request.Nacionalidade,
                DataNascimento = request.DataNascimento
            };

            await _autorService.AtualizarAsync(autor);
            return Ok(ParaResponse(autor));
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

    // DELETE /api/autores/5  (bloqueado se o autor tiver livros — RN01)
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _autorService.ExcluirAsync(id);
            return NoContent();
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

    private static AutorResponse ParaResponse(Autor a) =>
        new(a.Id, a.Nome, a.Nacionalidade, a.DataNascimento);
}
