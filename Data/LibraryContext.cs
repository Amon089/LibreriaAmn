using Microsoft.EntityFrameworkCore;
using LibreriaMVC.Models;

namespace LibreriaMVC.Data
{
    public class LibraryContext : DbContext
    {
        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Libro> Libros { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Table configuration (explicitly mapping to match requested schema)
            modelBuilder.Entity<Usuario>().ToTable("Usuarios");
            modelBuilder.Entity<Libro>().ToTable("Libros");
            modelBuilder.Entity<Prestamo>().ToTable("Prestamos");
        }
    }
}
