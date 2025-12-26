using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OnlineBookStore.Models.Entites;

namespace OnlineBookStore.Models
{
    public class database : DbContext
    {

        public database(DbContextOptions<database> options) : base(options)
        {
        }
        public DbSet<Entites.Book> Books { get; set; }
        public DbSet<Entites.Author> Authors { get; set; }
        public DbSet<Entites.Genre> Genres { get; set; }
    }
}
