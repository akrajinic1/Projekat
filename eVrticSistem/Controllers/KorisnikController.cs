using eVrtic.Models;
using EVrtic.Data;
using EVrtic.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace eVrticSistem.Controllers
{
    public class KorisnikController : Controller
    {
        private readonly ApplicationDbContext _context;

        public KorisnikController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Korisnik
        public async Task<IActionResult> Index()
        {
            return View(await _context.Korisnici.ToListAsync());
        }

        // GET: Korisnik/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var korisnik = await _context.Korisnici
                .FirstOrDefaultAsync(m => m.Id == id);

            if (korisnik == null)
            {
                return NotFound();
            }

            return View(korisnik);
        }

        // GET: Korisnik/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Korisnik/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("ImePrezime,Email,LozinkaHash,Uloga")] Korisnik korisnik,
            string? IdentifikacioniKodDjeteta)
        {
            if (korisnik.Uloga == Uloga.ADMINISTRATOR)
            {
                ModelState.AddModelError("Uloga", "Registracija administratora nije dozvoljena.");
            }

            bool emailVecPostoji = await _context.Korisnici
                .AnyAsync(k => k.Email == korisnik.Email);

            if (emailVecPostoji)
            {
                ModelState.AddModelError("Email", "Korisnik sa ovom email adresom već postoji.");
            }

            if (korisnik.Uloga == Uloga.RODITELJ)
            {
                if (string.IsNullOrWhiteSpace(IdentifikacioniKodDjeteta))
                {
                    ModelState.AddModelError("IdentifikacioniKodDjeteta", "Identifikacioni kod djeteta je obavezan.");
                }
                else
                {
                    var dijete = await _context.Djeca
                        .FirstOrDefaultAsync(d => d.IdentifikacioniKod == IdentifikacioniKodDjeteta);

                    if (dijete == null)
                    {
                        ModelState.AddModelError("IdentifikacioniKodDjeteta", "Dijete sa unesenim identifikacionim kodom ne postoji.");
                    }
                    else if (!dijete.Aktivno)
                    {
                        ModelState.AddModelError("IdentifikacioniKodDjeteta", "Identifikacioni kod nije aktivan.");
                    }
                    else if (dijete.RoditeljId != null)
                    {
                        ModelState.AddModelError("IdentifikacioniKodDjeteta", "Ovaj identifikacioni kod je već iskorišten.");
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                return View(korisnik);
            }

            if (korisnik.Uloga == Uloga.RODITELJ)
            {
                var dijete = await _context.Djeca
                    .FirstOrDefaultAsync(d => d.IdentifikacioniKod == IdentifikacioniKodDjeteta);

                if (dijete == null)
                {
                    ModelState.AddModelError("IdentifikacioniKodDjeteta", "Dijete sa unesenim identifikacionim kodom ne postoji.");
                    return View(korisnik);
                }

                var roditelj = new Roditelj
                {
                    ImePrezime = korisnik.ImePrezime,
                    Email = korisnik.Email,
                    LozinkaHash = korisnik.LozinkaHash,
                    Uloga = Uloga.RODITELJ,
                    StatusNaloga = StatusNaloga.AKTIVAN
                };

                _context.Roditelji.Add(roditelj);
                await _context.SaveChangesAsync();

                dijete.RoditeljId = roditelj.Id;
                _context.Djeca.Update(dijete);
                await _context.SaveChangesAsync();

                return RedirectToAction("Edit", "Dijete", new { id = dijete.Id });
            }

            if (korisnik.Uloga == Uloga.ODGAJATELJ)
            {
                var odgajatelj = new Odgajatelj
                {
                    ImePrezime = korisnik.ImePrezime,
                    Email = korisnik.Email,
                    LozinkaHash = korisnik.LozinkaHash,
                    Uloga = Uloga.ODGAJATELJ,
                    StatusNaloga = StatusNaloga.AKTIVAN
                };

                _context.Odgajatelji.Add(odgajatelj);
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Korisnik/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var korisnik = await _context.Korisnici.FindAsync(id);

            if (korisnik == null)
            {
                return NotFound();
            }

            return View(korisnik);
        }

        // POST: Korisnik/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,ImePrezime,Email,LozinkaHash,Uloga,StatusNaloga")] Korisnik korisnik)
        {
            if (id != korisnik.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(korisnik);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KorisnikExists(korisnik.Id))
                    {
                        return NotFound();
                    }

                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(korisnik);
        }

        // GET: Korisnik/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var korisnik = await _context.Korisnici
                .FirstOrDefaultAsync(m => m.Id == id);

            if (korisnik == null)
            {
                return NotFound();
            }

            return View(korisnik);
        }

        // POST: Korisnik/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var korisnik = await _context.Korisnici.FindAsync(id);

            if (korisnik != null)
            {
                korisnik.StatusNaloga = StatusNaloga.DEAKTIVIRAN;
                _context.Update(korisnik);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool KorisnikExists(int id)
        {
            return _context.Korisnici.Any(e => e.Id == id);
        }
    }
}