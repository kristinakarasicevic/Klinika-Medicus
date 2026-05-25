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
    public class KartonController : Controller
    {
        private readonly KlinikaContext _context;
        private readonly UserManager<TblKorisnik> _userManager;

        public KartonController(KlinikaContext context, UserManager<TblKorisnik> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // metoda za filtriranje kartona prema ulozi
        private async Task<IQueryable<TblKarton>> GetKartoniForCurrentUser()
        {
            var korisnik = await _userManager.GetUserAsync(User);
            var roles = await _userManager.GetRolesAsync(korisnik);

            IQueryable<TblKarton> kartoni = _context.TblKartoni
                .Include(k => k.Pacijent);

            if (roles.Contains("Doktor"))
            {
                // doktor vidi samo kartone svojih pacijenata
                var pacijentIds = _context.TblTermini
                    .Where(t => t.DoktorId == korisnik.Id)
                    .Select(t => t.PacijentId)
                    .Distinct();

                kartoni = kartoni.Where(k => pacijentIds.Contains(k.PacijentId));
            }

            return kartoni;
        }

        // GET: Karton
        public async Task<IActionResult> Index()
        {
            var kartoni = await GetKartoniForCurrentUser();
            return View(await kartoni.ToListAsync());
        }

        // GET: Karton/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var kartoni = await GetKartoniForCurrentUser();
            var tblKarton = await kartoni
                .Include(k => k.Pacijent)
                .Include(k => k.TblIzvestajs)
                    .ThenInclude(i => i.Doktor) // ime doktora
                .FirstOrDefaultAsync(k => k.KartonId == id);

            if (tblKarton == null)
                return NotFound();

            return View(tblKarton);
        }


        // GET: Karton/Create
        public IActionResult Create()
        {
            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName"
            );
            return View();
        }

        // POST: Karton/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("KartonId,PacijentId,HronicneBolesti,Alergije,Napomena")] TblKarton tblKarton)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblKarton);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblKarton.PacijentId
            );

            return View(tblKarton);
        }

        // GET: Karton/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var kartoni = await GetKartoniForCurrentUser();
            var tblKarton = await kartoni.FirstOrDefaultAsync(k => k.KartonId == id);

            if (tblKarton == null)
                return NotFound(); // doktor ne vidi tuðe kartone

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblKarton.PacijentId
            );

            return View(tblKarton);
        }

        // POST: Karton/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("KartonId,PacijentId,HronicneBolesti,Alergije,Napomena")] TblKarton tblKarton)
        {
            if (id != tblKarton.KartonId)
                return NotFound();

            var kartoni = await GetKartoniForCurrentUser();
            if (!await kartoni.AnyAsync(k => k.KartonId == id))
                return Forbid(); // doktor ne moze da menja tudje kartone

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblKarton);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblKartonExists(tblKarton.KartonId))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["PacijentId"] = new SelectList(
                _context.TblPacijenti.Select(p => new { PacijentId = p.PacijentId, FullName = p.Ime + " " + p.Prezime }),
                "PacijentId",
                "FullName",
                tblKarton.PacijentId
            );

            return View(tblKarton);
        }

        // GET: Karton/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var kartoni = await GetKartoniForCurrentUser();
            var tblKarton = await kartoni.FirstOrDefaultAsync(k => k.KartonId == id);

            if (tblKarton == null)
                return NotFound(); // doktor ne vidi tudje kartone

            return View(tblKarton);
        }

        // POST: Karton/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kartoni = await GetKartoniForCurrentUser();
            var tblKarton = await kartoni.FirstOrDefaultAsync(k => k.KartonId == id);

            if (tblKarton == null)
                return Forbid();

            _context.TblKartoni.Remove(tblKarton);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblKartonExists(int id)
        {
            return _context.TblKartoni.Any(e => e.KartonId == id);
        }
    }
}
