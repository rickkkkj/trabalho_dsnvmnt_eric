using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Biblioteca.Web.Controllers;

public class AutoresController : Controller
{
    private readonly IAutorService _autorService;

    public AutoresController(IAutorService autorService)
    {
        _autorService = autorService;
    }

    // GET: /Autores
    public async Task<IActionResult> Index()
    {
        return View(await _autorService.ListarAsync());
    }

    // GET: /Autores/Create
    public IActionResult Create()
    {
        return View(new Autor { DataNascimento = DateTime.Today.AddYears(-30) });
    }

    // POST: /Autores/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Nome,Nacionalidade,DataNascimento")] Autor autor)
    {
        if (!ModelState.IsValid)
            return View(autor);

        try
        {
            await _autorService.CadastrarAsync(autor);
            TempData["Sucesso"] = "Autor cadastrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(autor);
        }
    }

    // GET: /Autores/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var autor = await _autorService.BuscarPorIdAsync(id);
        if (autor is null)
            return NotFound();

        return View(autor);
    }

    // POST: /Autores/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Nacionalidade,DataNascimento")] Autor autor)
    {
        if (id != autor.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(autor);

        try
        {
            await _autorService.AtualizarAsync(autor);
            TempData["Sucesso"] = "Autor atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(autor);
        }
    }

    // GET: /Autores/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var autor = await _autorService.BuscarPorIdAsync(id);
        if (autor is null)
            return NotFound();

        return View(autor);
    }

    // POST: /Autores/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _autorService.ExcluirAsync(id);
            TempData["Sucesso"] = "Autor excluído com sucesso.";
        }
        catch (EntidadeNaoEncontradaException)
        {
            return NotFound();
        }
        catch (RegraNegocioException ex)
        {
            // RN01: autor com livros vinculados
            TempData["Erro"] = ex.Message;
        }

        return RedirectToAction(nameof(Index));
    }
}
