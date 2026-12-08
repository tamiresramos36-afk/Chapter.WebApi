using ApiLivros.Contexts;
using ApiLivros.Models;

namespace ApiLivros.Repositories;

public class LivroRepository
{
    private readonly ChapterContext _context;

    public LivroRepository(ChapterContext context)
    {
        _context = context;
    }
    public List<Livro> Listar()
    {
        return _context.Livros.ToList();
    }
    public Livro? BuscarPorId(int id)
    {
        return _context.Livros.Find(id);
    }
    public void Cadastrar(Livro livro)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
        throw new ArgumentException("O título é obrigatório.");
        livro.Id = 0;
        _context.Livros.Add(livro);
        _context.SaveChanges();
    }
    public bool Atualizar(int id, Livro livro)
    {
        Livro? livroBanco = _context.Livros.Find(id);
        if (livroBanco == null) return false;
        livroBanco.Titulo = livro.Titulo;
        livroBanco.QuantidadePaginas = livro.QuantidadePaginas;
        livroBanco.Disponivel = livro.Disponivel;
        _context.SaveChanges();
        return true;
    }
    public bool Deletar (int id)
    {
        Livro? livro = _conteext.Livros.Find(id);
        if (livro == null) return false;
        _context.Livros.Remove(livro);
        _context.SaveChanges();
        return true;
    }
}