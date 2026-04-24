using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using LibreriaMVC.Data;
using LibreriaMVC.Models;

namespace LibreriaMVC.Controllers
{
    public class PrestamosController : Controller
    {
        private readonly LibraryContext _context;

        public PrestamosController(LibraryContext context)
        {
            _context = context;
        }

        // GET: Prestamos
        public async Task<IActionResult> Index()
        {
            var libraryContext = _context.Prestamos.Include(p => p.Libro).Include(p => p.Usuario);
            return View(await libraryContext.ToListAsync());
        }

        // GET: Prestamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.ID_Prestamo == id);
            if (prestamo == null) return NotFound();

            return View(prestamo);
        }

        // GET: Prestamos/Create
        public IActionResult Create()
        {
            ViewData["ID_Libro"] = new SelectList(_context.Libros, "ID_Libro", "Titulo");
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Nombre");
            return View();
        }

        // POST: Prestamos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ID_Usuario,ID_Libro,Fecha_Salida,Fecha_Vencimiento,Estado")] Prestamo prestamo)
        {
            if (ModelState.IsValid)
            {
                _context.Add(prestamo);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ID_Libro"] = new SelectList(_context.Libros, "ID_Libro", "Titulo", prestamo.ID_Libro);
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Nombre", prestamo.ID_Usuario);
            return View(prestamo);
        }

        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();
            ViewData["ID_Libro"] = new SelectList(_context.Libros, "ID_Libro", "Titulo", prestamo.ID_Libro);
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Nombre", prestamo.ID_Usuario);
            return View(prestamo);
        }

        // POST: Prestamos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ID_Prestamo,ID_Usuario,ID_Libro,Fecha_Salida,Fecha_Vencimiento,Fecha_Devolucion,Estado")] Prestamo prestamo)
        {
            if (id != prestamo.ID_Prestamo) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(prestamo);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PrestamoExists(prestamo.ID_Prestamo)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["ID_Libro"] = new SelectList(_context.Libros, "ID_Libro", "Titulo", prestamo.ID_Libro);
            ViewData["ID_Usuario"] = new SelectList(_context.Usuarios, "ID_Usuario", "Nombre", prestamo.ID_Usuario);
            return View(prestamo);
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var prestamo = await _context.Prestamos
                .Include(p => p.Libro)
                .Include(p => p.Usuario)
                .FirstOrDefaultAsync(m => m.ID_Prestamo == id);
            if (prestamo == null) return NotFound();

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
            return _context.Prestamos.Any(e => e.ID_Prestamo == id);
        }
    }
}
