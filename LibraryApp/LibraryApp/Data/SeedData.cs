using Microsoft.EntityFrameworkCore;
using LibraryApp.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Linq;

namespace LibraryApp.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using (var context = new LibraryDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<LibraryDbContext>>()))
            {
                if (context.Libros.Any())
                {
                    return; // La base de datos ya tiene datos
                }

                // Semilla de 10 libros
                context.Libros.AddRange(
                    new Libro { Titulo = "Cien años de soledad", Autor = "Gabriel García Márquez", Disponible = true },
                    new Libro { Titulo = "1984", Autor = "George Orwell", Disponible = true },
                    new Libro { Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry", Disponible = false },
                    new Libro { Titulo = "Don Quijote de la Mancha", Autor = "Miguel de Cervantes", Disponible = true },
                    new Libro { Titulo = "Orgullo y prejuicio", Autor = "Jane Austen", Disponible = true },
                    new Libro { Titulo = "Crónica de una muerte anunciada", Autor = "Gabriel García Márquez", Disponible = true },
                    new Libro { Titulo = "El Hobbit", Autor = "J.R.R. Tolkien", Disponible = false },
                    new Libro { Titulo = "Matar a un ruiseñor", Autor = "Harper Lee", Disponible = true },
                    new Libro { Titulo = "Los juegos del hambre", Autor = "Suzanne Collins", Disponible = true },
                    new Libro { Titulo = "La sombra del viento", Autor = "Carlos Ruiz Zafón", Disponible = false }
                );

                context.SaveChanges();

                // Semilla de préstamos asociados a algunos libros
                context.Prestamos.AddRange(
                    new Prestamo
                    {
                        LibroId = 3, // "El Principito" (no disponible)
                        Estudiante = "Ana Torres",
                        FechaPrestamo = DateTime.Parse("2025-01-05"),
                        FechaDevolucion = null
                    },
                    new Prestamo
                    {
                        LibroId = 7, // "El Hobbit" (no disponible)
                        Estudiante = "Luis Méndez",
                        FechaPrestamo = DateTime.Parse("2025-02-10"),
                        FechaDevolucion = null
                    },
                    new Prestamo
                    {
                        LibroId = 10, // "La sombra del viento" (no disponible)
                        Estudiante = "Carlos Rojas",
                        FechaPrestamo = DateTime.Parse("2025-03-15"),
                        FechaDevolucion = null
                    }
                );

                context.SaveChanges();
            }
        }
    }
}