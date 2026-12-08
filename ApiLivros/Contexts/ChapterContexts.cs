using ApiLivros.Models;
using Microsoft.EntityFrameworkCore;
namespace ApiLivros.Contexts;
public class ChapterContext : DbContext
{
    public ChapterContext(DbContextOptions<ChapterContext> options) : base(options)
    {}
    public DbSet<Livro> Livros { get; set; }
}