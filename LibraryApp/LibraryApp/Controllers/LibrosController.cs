using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryApp.Data;
using LibraryApp.Models;

namespace LibraryApp.Controllers
{
    public class LibrosController : Controller
    {
        private readonly LibraryDbContext _context;

        public LibrosController(LibraryDbContext context)
        {
            _context = context;
        }

        // GET: Libros
        public async Task<IActionResult> Index(string searchString)
        {
            var libros = from l in _context.Libros select l;

            if (!string.IsNullOrEmpty(searchString))
            {
                libros = libros.Where(l => l.Titulo.Contains(searchString) || l.Autor.Contains(searchString));
            }

            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_LibrosTable", await libros.ToListAsync());
            }

            return View(await libros.ToListAsync());
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            return libro == null ? NotFound() : View(libro);
        }

        public IActionResult Create()
        {
            return View(); // Esto muestra el formulario vacío
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Titulo,Autor")] Libro libro)
        {
            ModelState.Remove("Prestamos"); // Ignora el campo no reconocido

            if (ModelState.IsValid)
            {
                libro.Disponible = true;
                _context.Add(libro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(libro);
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros.FindAsync(id);
            return libro == null ? NotFound() : View(libro);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titulo,Autor,Disponible")] Libro libro)
        {
            // Ignora la entrada no reconocida (Prestamos)
            ModelState.Remove("Prestamos");

            if (id != libro.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(libro);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Cambios guardados exitosamente";
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LibroExists(libro.Id)) return NotFound();
                    throw;
                }
            }
            return View(libro);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var libro = await _context.Libros
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            return libro == null ? NotFound() : View(libro);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();

            try
            {
                _context.Libros.Remove(libro);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Libro eliminado exitosamente";
            }
            catch (DbUpdateException ex)
            {
                TempData["Error"] = $"Error al eliminar: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ActualizarDisponibilidad(int id, bool disponible)
        {
            var libro = await _context.Libros.FindAsync(id);
            if (libro != null)
            {
                libro.Disponible = disponible;
                await _context.SaveChangesAsync();
            }
            return Ok();
        }

        private bool LibroExists(int id) => _context.Libros.Any(e => e.Id == id);
    }
}