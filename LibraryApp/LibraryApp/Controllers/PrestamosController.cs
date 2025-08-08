using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class PrestamosController : Controller
    {
        private readonly LibraryDbContext _context;

        public PrestamosController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: Prestamos
        public async Task<IActionResult> Index()
        {
            var libraryDbContext = _context.Prestamos.Include(p => p.Libro);
            return View(await libraryDbContext.ToListAsync());
        }

        // GET: Prestamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamo == null)
            {
                return NotFound();
            }

            return View(prestamo);
        }

        public IActionResult Create()
        {
            ViewData["LibroId"] = new SelectList(_context.Libros.Where(l => l.Disponible), "Id", "Titulo");
            return View();
        }

        // POST: Prestamos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("LibroId,Estudiante")] Prestamo prestamo)
        {
            // Limpia errores de campos no mapeados (como hicimos en Libros)
            ModelState.Remove("Libro"); // Ignora la propiedad de navegación

            if (ModelState.IsValid)
            {
                using var transaction = await _context.Database.BeginTransactionAsync();
                try
                {
                    // Verifica disponibilidad del libro (bloquea el registro)
                    var libro = await _context.Libros
                        .Where(l => l.Id == prestamo.LibroId && l.Disponible)
                        .FirstOrDefaultAsync();

                    if (libro == null)
                    {
                        ModelState.AddModelError("LibroId", "El libro no está disponible");
                        ViewData["LibroId"] = new SelectList(_context.Libros.Where(l => l.Disponible), "Id", "Titulo");
                        return View(prestamo);
                    }

                    // Asigna fechas
                    prestamo.FechaPrestamo = DateTime.Now;
                    prestamo.FechaDevolucion = null;

                    // Actualiza el libro
                    libro.Disponible = false;
                    _context.Update(libro);

                    // Guarda el préstamo
                    _context.Prestamos.Add(prestamo);
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    TempData["Success"] = $"Préstamo registrado. Libro: {libro.Titulo}";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    ModelState.AddModelError("", $"Error: {ex.Message}");
                }
            }

            ViewData["LibroId"] = new SelectList(_context.Libros.Where(l => l.Disponible), "Id", "Titulo", prestamo.LibroId);
            return View(prestamo);
        }

        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            return View(prestamo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,LibroId,Estudiante,FechaPrestamo,FechaDevolucion")] Prestamo prestamo)
        {
            // Limpia entradas no reconocidas del ModelState
            ModelState.Remove("Libro"); // Ignora la propiedad de navegación
            ModelState.Remove("Prestamos"); // Por si acaso existe otro campo residual

            if (id != prestamo.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Lógica para manejar la devolución (marcar libro como disponible)
                    if (prestamo.FechaDevolucion.HasValue)
                    {
                        var libro = await _context.Libros.FindAsync(prestamo.LibroId);
                        if (libro != null) libro.Disponible = true;
                    }

                    _context.Update(prestamo);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Préstamo actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrestamoExists(prestamo.Id)) return NotFound();
                    throw;
                }
            }

            // Si hay errores, recarga el dropdown de libros
            ViewData["LibroId"] = new SelectList(_context.Libros, "Id", "Titulo", prestamo.LibroId);
            return View(prestamo);
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamo == null)
            {
                return NotFound();
            }

            return View(prestamo);
        }

        // POST: Prestamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo != null)
            {
                _context.Prestamos.Remove(prestamo);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PrestamoExists(int id)
        {
            return _context.Prestamos.Any(e => e.Id == id);
        }

        // GET: Prestamos/Devolver/5
        public async Task<IActionResult> Devolver(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .FirstOrDefaultAsync(p => p.Id == id && !p.FechaDevolucion.HasValue);

            if (prestamo == null) return NotFound();

            return View(prestamo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Devolver(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var prestamo = await _context.Prestamos
                    .Include(p => p.Libro)
                    .FirstOrDefaultAsync(p => p.Id == id);

                if (prestamo == null)
                {
                    return Json(new { success = false, message = "Préstamo no encontrado" });
                }

                if (prestamo.FechaDevolucion.HasValue)
                {
                    return Json(new { success = false, message = "Este préstamo ya fue devuelto" });
                }

                // Registrar devolución con fecha actual
                prestamo.FechaDevolucion = DateTime.Now;
                prestamo.Libro.Disponible = true;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Json(new
                {
                    success = true,
                    message = "Devolución registrada correctamente",
                    fechaDevolucion = prestamo.FechaDevolucion.Value.ToString("dd/MM/yyyy"),
                    libroId = prestamo.Libro.Id
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return Json(new { success = false, message = ex.Message });
            }
        }

        public class DevolucionViewModel
        {
            public int id { get; set; }
            public string fechaDevolucion { get; set; }
        }
    }
}
