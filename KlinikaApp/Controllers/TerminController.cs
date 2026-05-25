using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KlinikaApp.Data;
using KlinikaApp.Models;
using Microsoft.AspNetCore.Identity;

namespace KlinikaApp.Controllers
{
    public class TerminController : Controller
    {
        private readonly KlinikaContext _context;
        private readonly UserManager<TblKorisnik> _userManager;

        public TerminController(KlinikaContext context, UserManager<TblKorisnik> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // metoda za filtriranje termina prema ulozi
        private async Task<IQueryable<TblTermin>> GetTerminiForCurrentUser()
        {
            var korisnik = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(korisnik);

            IQueryable<TblTermin> termini = _context.TblTermini
                .Include(t => t.Doktor)
                .Include(t => t.Pacijent);

            if (roles.Contains("Doktor"))
            {
                termini = termini.Where(t => t.DoktorId == korisnik.Id);
            }

            return termini;
        }

        // metoda za proveru da li se termin preklapa sa nekim postojeæim terminom
        private bool TerminSePreklapa(TblTermin noviTermin)
        {
            var termini = _context.TblTermini.AsNoTracking()
                .Where(t => (t.DoktorId == noviTermin.DoktorId || t.PacijentId == noviTermin.PacijentId)
                            && t.TerminId != noviTermin.TerminId)
                .ToList();

            foreach (var termin in termini)
            {
                var start = termin.VremePocetka;
                var end = termin.VremePocetka.AddMinutes(termin.TrajanjeMinuta);

                var noviStart = noviTermin.VremePocetka;
                var noviEnd = noviTermin.VremePocetka.AddMinutes(noviTermin.TrajanjeMinuta);

                if (noviStart < end && start < noviEnd)
                {
                    return true;
                }
            }

            return false;
        }

        // GET: Termin
        public async Task<IActionResult> Index()
        {
            var termini = await GetTerminiForCurrentUser();
            return View(await termini.ToListAsync());
        }

        // GET: Termin/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var termini = await GetTerminiForCurrentUser();
            var tblTermin = await termini.FirstOrDefaultAsync(t => t.TerminId == id);

            if (tblTermin == null)
                return NotFound();

            return View(tblTermin);
        }

        // GET: Termin/Create
        public async Task<IActionResult> Create()
        {
            var doktori = await _userManager.GetUsersInRoleAsync("Doktor");
            ViewData["DoktorId"] = new SelectList(
                doktori.Select(k => new { KorisnikId = k.Id, FullName = k.Ime + " " + k.Prezime }),
                "KorisnikId",
                "FullName"
            );

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName"
            );

            return View(new TblTermin());
        }

        // POST: Termin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TerminId,PacijentId,DoktorId,VremePocetka,TrajanjeMinuta,Status")] TblTermin tblTermin)
        {
            if (TerminSePreklapa(tblTermin))
            {
                ModelState.AddModelError("", "nije moguce zakazati dati termin, proveriti dostupnost doktora/pacijenta");
            }

            if (ModelState.IsValid)
            {
                _context.Add(tblTermin);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            var doktori = await _userManager.GetUsersInRoleAsync("Doktor");
            ViewData["DoktorId"] = new SelectList(
                doktori.Select(k => new { KorisnikId = k.Id, FullName = k.Ime + " " + k.Prezime }),
                "KorisnikId",
                "FullName",
                tblTermin.DoktorId
            );

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblTermin.PacijentId
            );

            return View(tblTermin);
        }

        // GET: Termin/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var termini = await GetTerminiForCurrentUser();
            var tblTermin = await termini.FirstOrDefaultAsync(t => t.TerminId == id);

            if (tblTermin == null)
                return NotFound(); // doktor ne vidi tudje termine

            var doktori = await _userManager.GetUsersInRoleAsync("Doktor");
            ViewData["DoktorId"] = new SelectList(
                doktori.Select(k => new { KorisnikId = k.Id, FullName = k.Ime + " " + k.Prezime }),
                "KorisnikId",
                "FullName",
                tblTermin.DoktorId
            );

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblTermin.PacijentId
            );

            return View(tblTermin);
        }

        // POST: Termin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TerminId,PacijentId,DoktorId,VremePocetka,TrajanjeMinuta,Status")] TblTermin tblTermin)
        {
            if (id != tblTermin.TerminId)
                return NotFound();

            var termini = await GetTerminiForCurrentUser();
            if (!await termini.AnyAsync(t => t.TerminId == id))
                return Forbid();

            if (TerminSePreklapa(tblTermin))
            {
                ModelState.AddModelError("", "nije moguce zakazati dati termin, proveriti dostupnost doktora/pacijenta");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblTermin);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblTerminExists(tblTermin.TerminId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            var doktori = await _userManager.GetUsersInRoleAsync("Doktor");
            ViewData["DoktorId"] = new SelectList(
                doktori.Select(k => new { KorisnikId = k.Id, FullName = k.Ime + " " + k.Prezime }),
                "KorisnikId",
                "FullName",
                tblTermin.DoktorId
            );

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblTermin.PacijentId
            );

            return View(tblTermin);
        }

        // GET: Termin/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var termini = await GetTerminiForCurrentUser();
            var tblTermin = await termini.FirstOrDefaultAsync(t => t.TerminId == id);

            if (tblTermin == null)
                return NotFound(); // doktor ne vidi tudje termine

            return View(tblTermin);
        }

        // POST: Termin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var termini = await GetTerminiForCurrentUser();
            var tblTermin = await termini.FirstOrDefaultAsync(t => t.TerminId == id);

            if (tblTermin == null)
                return Forbid();

            _context.TblTermini.Remove(tblTermin);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblTerminExists(int id)
        {
            return _context.TblTermini.Any(e => e.TerminId == id);
        }
    }
}
