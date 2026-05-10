using eVrtic.Models;
using EVrtic.Data;
using EVrtic.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;

namespace eVrticSistem.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string lozinka)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                ModelState.AddModelError("", "Unesite email adresu.");
                return View("Index");
            }

            if (string.IsNullOrWhiteSpace(lozinka))
            {
                ModelState.AddModelError("", "Unesite lozinku.");
                return View("Index");
            }

            var korisnik = await _context.Korisnici
                .FirstOrDefaultAsync(k => k.Email == email && k.LozinkaHash == lozinka);

            if (korisnik == null)
            {
                ModelState.AddModelError("", "Pogrešan email ili lozinka.");
                return View("Index");
            }

            if (korisnik.StatusNaloga != StatusNaloga.AKTIVAN)
            {
                ModelState.AddModelError("", "Korisnički nalog nije aktivan.");
                return View("Index");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, korisnik.Id.ToString()),
                new Claim(ClaimTypes.Name, korisnik.ImePrezime),
                new Claim(ClaimTypes.Email, korisnik.Email),
                new Claim(ClaimTypes.Role, korisnik.Uloga.ToString())
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal
            );

            if (korisnik.Uloga == Uloga.RODITELJ)
            {
                return RedirectToAction("RoditeljHome", "Home");
            }

            if (korisnik.Uloga == Uloga.ODGAJATELJ)
            {
                return RedirectToAction("OdgajateljHome", "Home");
            }

            if (korisnik.Uloga == Uloga.ADMINISTRATOR)
            {
                return RedirectToAction("AdministratorHome", "Home");
            }

            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        public IActionResult RoditeljHome()
        {
            return View();
        }

        public IActionResult OdgajateljHome()
        {
            return View();
        }

        public IActionResult AdministratorHome()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}