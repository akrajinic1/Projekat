using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EVrtic.Data;
using EVrtic.Models;

namespace eVrticSistem.Controllers
{
    public class DijeteController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DijeteController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Dijete
        public async Task<IActionResult> Index()
        {
            var djeca = _context.Djeca
                .Include(d => d.Grupa)
                .Include(d => d.Roditelj);

            return View(await djeca.ToListAsync());
        }

        // GET: Dijete/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dijete = await _context.Djeca
                .Include(d => d.Grupa)
                .Include(d => d.Roditelj)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dijete == null)
            {
                return NotFound();
            }

            return View(dijete);
        }

        // GET: Dijete/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Dijete/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdentifikacioniKod,Aktivno")] Dijete dijete)
        {
            if (string.IsNullOrWhiteSpace(dijete.IdentifikacioniKod))
            {
                ModelState.AddModelError("IdentifikacioniKod", "Identifikacioni kod je obavezan.");
            }

            bool kodVecPostoji = await _context.Djeca
                .AnyAsync(d => d.IdentifikacioniKod == dijete.IdentifikacioniKod);

            if (kodVecPostoji)
            {
                ModelState.AddModelError("IdentifikacioniKod", "Dijete sa ovim identifikacionim kodom već postoji.");
            }

            if (ModelState.IsValid)
            {
                dijete.Aktivno = true;

                // Ostali podaci se popunjavaju kasnije.
                dijete.ImePrezime = null;
                dijete.DodatnaNapomena = null;
                dijete.GrupaId = null;
                dijete.RoditeljId = null;

                _context.Add(dijete);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(dijete);
        }

        // GET: Dijete/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dijete = await _context.Djeca.FindAsync(id);

            if (dijete == null)
            {
                return NotFound();
            }

            ViewData["GrupaId"] = new SelectList(_context.Grupe, "Id", "ImeGrupe", dijete.GrupaId);
            ViewData["RoditeljId"] = new SelectList(_context.Roditelji, "Id", "Email", dijete.RoditeljId);

            return View(dijete);
        }

        // POST: Dijete/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Dijete dijete)
        {
            if (id != dijete.Id)
            {
                return NotFound();
            }

            var postojeceDijete = await _context.Djeca.FindAsync(id);

            if (postojeceDijete == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Identifikacioni kod se nikad ne mijenja.
                    // Ostaje vrijednost koja već postoji u bazi.

                    if (User.IsInRole("RODITELJ"))
                    {
                        // Roditelj smije uređivati samo osnovne podatke o djetetu.
                        postojeceDijete.ImePrezime = dijete.ImePrezime;
                        postojeceDijete.DodatnaNapomena = dijete.DodatnaNapomena;
                    }
                    else if (User.IsInRole("ADMINISTRATOR"))
                    {
                        // Administrator smije uređivati sistemske podatke.
                        postojeceDijete.GrupaId = dijete.GrupaId;
                        postojeceDijete.RoditeljId = dijete.RoditeljId;
                        postojeceDijete.Aktivno = dijete.Aktivno;
                    }
                    else
                    {
                        return Forbid();
                    }

                    _context.Update(postojeceDijete);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DijeteExists(dijete.Id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["GrupaId"] = new SelectList(_context.Grupe, "Id", "ImeGrupe", dijete.GrupaId);
            ViewData["RoditeljId"] = new SelectList(_context.Roditelji, "Id", "Email", dijete.RoditeljId);

            return View(dijete);
        }

        // GET: Dijete/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dijete = await _context.Djeca
                .Include(d => d.Grupa)
                .Include(d => d.Roditelj)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (dijete == null)
            {
                return NotFound();
            }

            return View(dijete);
        }

        // POST: Dijete/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var dijete = await _context.Djeca.FindAsync(id);

            if (dijete != null)
            {
                _context.Djeca.Remove(dijete);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool DijeteExists(int id)
        {
            return _context.Djeca.Any(e => e.Id == id);
        }
    }
}