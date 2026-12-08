using ApiLivros.Models;
using ApiLivros.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace ApiLivros.Controllers;

[ApiController]
[Route"("api/[controller]")]
public class LivrosController : ControllerBase
{
    private readonly LivroRepository _repository;
    public LivrosController(LivroRepository repository)
    {
        _repository = repository;
    }
    [HttpGet]
    public IActionResult Listar()
    {
        return Ok(_repository.Listar());
    }
    [HttpGet("{id}")]
    public IActionResult BuscarPorId(int id)
    {
        Livro? livro = _repository.BuscarPorId(id);
        if (livro == null) return NotFound("Livro não encontrado");
        return Ok(livro);
    }
    [HttpPost]
    public IActionResult Cadastrar(Livro livro)
    {   try
        {
            _repository.Cadastrar(livro);
            return CreatedAtAction(nameof(BuscarPorId), new { id = livro.Id}, livro);
        }
        catch (ArgumentException erro)
        {
            return BadRequest(erro.Message);
        }
        catch (Exception)
        {
            return StatusCode(500, "Erro ao cadastrar o livro")
        }
    }
    [HttpPut("{id}")]
    public IActionResult Atualizar(int id, Livro)
    {
        if (!_repository.Atualizar(id, livro)) return NotFound("Livro não encontrado");
        return NoContent();
    }
    [HttpDelete("{id}")]
    public IActionResult Deletar(int id)
    {
        if (!_repository.Deletar(id) return NotFound("Livro não encontrado"));
        return NoContent();
    }
}