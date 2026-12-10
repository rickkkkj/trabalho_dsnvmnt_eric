using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Biblioteca.Web.Controllers;

public class LivrosController : Controller
{
    private readonly ILivroService _livroService;
    private readonly IAutorService _autorService;

    public LivrosController(ILivroService livroService, IAutorService autorService)
    {
        _livroService = livroService;
        _autorService = autorService;
    }

    // GET: /Livros  (lista com o nome do Autor via Include)
    public async Task<IActionResult> Index()
    {
        return View(await _livroService.ListarAsync());
    }

    // GET: /Livros/Create
    public async Task<IActionResult> Create()
    {
        await CarregarAutoresAsync();
        return View(new Livro { AnoPublicacao = DateTime.Today.Year });
    }

    // POST: /Livros/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Titulo,AnoPublicacao,QuantidadeEstoque,AutorId")] Livro livro)
    {
        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(livro.AutorId);
            return View(livro);
        }

        try
        {
            await _livroService.CadastrarAsync(livro);
            TempData["Sucesso"] = "Livro cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(livro.AutorId);
            return View(livro);
        }
    }

    // GET: /Livros/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var livro = await _livroService.BuscarPorIdAsync(id);
        if (livro is null)
            return NotFound();

        await CarregarAutoresAsync(livro.AutorId);
        return View(livro);
    }

    // POST: /Livros/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,AnoPublicacao,QuantidadeEstoque,AutorId")] Livro livro)
    {
        if (id != livro.Id)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await CarregarAutoresAsync(livro.AutorId);
            return View(livro);
        }

        try
        {
            await _livroService.AtualizarAsync(livro);
            TempData["Sucesso"] = "Livro atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await CarregarAutoresAsync(livro.AutorId);
            return View(livro);
        }
    }

    // GET: /Livros/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var livro = await _livroService.BuscarPorIdAsync(id);
        if (livro is null)
            return NotFound();

        return View(livro);
    }

    // POST: /Livros/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _livroService.ExcluirAsync(id);
            TempData["Sucesso"] = "Livro excluído com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>Monta o SelectList de autores usado no &lt;select&gt; dos formulários.</summary>
    private async Task CarregarAutoresAsync(int? autorSelecionado = null)
    {
        var autores = await _autorService.ListarAsync();
        ViewBag.AutorId = new SelectList(autores, nameof(Autor.Id), nameof(Autor.Nome), autorSelecionado);
    }
}
