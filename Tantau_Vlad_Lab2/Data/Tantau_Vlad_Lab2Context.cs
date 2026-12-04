using Microsoft.EntityFrameworkCore;
using Tantau_Vlad_Lab2.Models;

namespace Tantau_Vlad_Lab2.Data
{
    public class Tantau_Vlad_Lab2Context : DbContext
    {
        public Tantau_Vlad_Lab2Context(DbContextOptions<Tantau_Vlad_Lab2Context> options)
            : base(options)
        {
        }

        public DbSet<Book> Book { get; set; } = default!;
        public DbSet<Publisher> Publisher { get; set; } = default!;
        public DbSet<Author> Author { get; set; } = default!;
        public DbSet<Category> Category { get; set; } = default!;
        public DbSet<BookCategory> BookCategory { get; set; } = default!;
    }
}
