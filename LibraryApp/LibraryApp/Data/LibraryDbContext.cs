using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;

namespace LibraryApp.Data
{
    public class LibraryDbContext : DbContext
    {
        public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
        {
        }

        public DbSet<Libro> Libros { get; set; }
        public DbSet<Prestamo> Prestamos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Libro
            modelBuilder.Entity<Libro>(entity =>
            {
                entity.Property(l => l.Titulo).HasMaxLength(100).IsRequired();
                entity.Property(l => l.Autor).HasMaxLength(50).IsRequired();
                entity.Property(l => l.Disponible).HasDefaultValue(true);
            });

            // Configuración de Prestamo
            modelBuilder.Entity<Prestamo>(entity =>
            {
                entity.Property(p => p.Estudiante).HasMaxLength(50).IsRequired();
                entity.Property(p => p.FechaPrestamo).HasDefaultValueSql("GETDATE()");

                entity.HasOne(p => p.Libro)
                    .WithMany(l => l.Prestamos)
                    .HasForeignKey(p => p.LibroId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}