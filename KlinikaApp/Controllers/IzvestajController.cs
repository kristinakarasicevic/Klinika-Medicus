using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KlinikaApp.Data;
using KlinikaApp.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.AspNetCore.Authorization;

namespace KlinikaApp.Controllers
{
    public class IzvestajController : Controller
    {
        private readonly KlinikaContext _context;

        public IzvestajController(KlinikaContext context)
        {
            _context = context;
        }


        // GET: Izvestaj
        public async Task<IActionResult> Index()
        {
            var klinikaContext = _context.TblIzvestaji.Include(t => t.Doktor).Include(t => t.Karton).Include(t => t.Termin);
            return View(await klinikaContext.ToListAsync());
        }

        // GET: Izvestaj/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblIzvestaj = await _context.TblIzvestaji
                .Include(t => t.Doktor)
                .Include(t => t.Termin)
                .Include(t => t.Karton)
                    .ThenInclude(k => k.Pacijent) // ovo uèitava podatke o pacijentu
                .FirstOrDefaultAsync(m => m.IzvestajId == id);

            if (tblIzvestaj == null)
            {
                return NotFound();
            }

            return View(tblIzvestaj);
        }


        // GET: Izvestaj/Create
        [Authorize(Roles = "Doktor")]
        // GET: Izvestaj/Create
        // GET: Izvestaj/Create
        public IActionResult Create(int? id)
        {
            if (id == null)
                return NotFound();

            var karton = _context.TblKartoni
                .Include(k => k.Pacijent)
                .FirstOrDefault(k => k.KartonId == id);

            if (karton == null)
                return NotFound();

            var doktor = _context.TblKorisnici.FirstOrDefault(k => k.UserName == User.Identity.Name);

            var model = new TblIzvestaj
            {
                DoktorId = doktor?.Id ?? 0,
                KartonId = karton.KartonId
            };

            ViewBag.Karton = karton;

            // Termini pacijenta koji još nemaju izveštaj
            var terminiBezIzvestaja = _context.TblTermini
                .Where(t => t.PacijentId == karton.PacijentId)
                .Where(t => !_context.TblIzvestaji.Any(i => i.TerminId == t.TerminId))
                .Select(t => new { t.TerminId, Datum = t.VremePocetka.ToString("dd.MM.yyyy HH:mm") ?? "Nepoznat datum" })
                .ToList();

            ViewBag.TerminId = new SelectList(terminiBezIzvestaja, "TerminId", "Datum");

            return View(model);
        }


        // POST: Izvestaj/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IzvestajId,TerminId,DoktorId,Datum,Dijagnoza,Terapija,Napomena,KartonId")] TblIzvestaj tblIzvestaj)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblIzvestaj);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "Karton", new { id = tblIzvestaj.KartonId });
            }

            // Ponovo pripremi select listu i karton ako model nije validan
            ViewBag.Karton = _context.TblKartoni
                .Include(k => k.Pacijent)
                .FirstOrDefault(k => k.KartonId == tblIzvestaj.KartonId);

            var terminiBezIzvestaja = _context.TblTermini
                .Where(t => t.PacijentId == tblIzvestaj.KartonId)
                .Where(t => !_context.TblIzvestaji.Any(i => i.TerminId == t.TerminId))
                .ToList();

            ViewData["TerminId"] = new SelectList(terminiBezIzvestaja, "TerminId", "Datum", tblIzvestaj.TerminId);

            return View(tblIzvestaj);
        }



        // GET: Izvestaj/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            // Uèitaj izveštaj zajedno sa Kartonom i Pacijentom, i Doktorom
            var tblIzvestaj = await _context.TblIzvestaji
                .Include(i => i.Karton)
                    .ThenInclude(k => k.Pacijent)
                .Include(i => i.Doktor)
                .FirstOrDefaultAsync(i => i.IzvestajId == id);

            if (tblIzvestaj == null)
                return NotFound();

            var doktori = _context.TblKorisnici
                .Select(k => new { k.Id, PunoIme = k.Ime + " " + k.Prezime })
                .ToList();
            ViewData["DoktorId"] = new SelectList(doktori, "Id", "PunoIme", tblIzvestaj.DoktorId);

            // KartonId i TerminId možeš da ostaviš kao hidden ili SelectList, zavisno od dizajna
            ViewData["KartonId"] = tblIzvestaj.KartonId;
            ViewData["TerminId"] = tblIzvestaj.TerminId;

            return View(tblIzvestaj);
        }

        // POST: Izvestaj/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IzvestajId,TerminId,DoktorId,Datum,Dijagnoza,Terapija,Napomena,KartonId")] TblIzvestaj tblIzvestaj)
        {
            if (id != tblIzvestaj.IzvestajId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblIzvestaj);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblIzvestajExists(tblIzvestaj.IzvestajId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction("Details", "Karton", new { id = tblIzvestaj.KartonId });
            }
            ViewData["DoktorId"] = new SelectList(_context.TblKorisnici, "KorisnikId", "KorisnikId", tblIzvestaj.DoktorId);
            ViewData["KartonId"] = new SelectList(_context.TblKartoni, "KartonId", "KartonId", tblIzvestaj.KartonId);
            ViewData["TerminId"] = new SelectList(_context.TblTermini, "TerminId", "TerminId", tblIzvestaj.TerminId);
            return View(tblIzvestaj);
        }

        // GET: Izvestaj/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblIzvestaj = await _context.TblIzvestaji
                .Include(t => t.Doktor)
                .Include(t => t.Karton)
                .Include(t => t.Termin)
                .FirstOrDefaultAsync(m => m.IzvestajId == id);
            if (tblIzvestaj == null)
            {
                return NotFound();
            }

            return View(tblIzvestaj);
        }

        // POST: Izvestaj/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblIzvestaj = await _context.TblIzvestaji.FindAsync(id);
            if (tblIzvestaj != null)
            {
                _context.TblIzvestaji.Remove(tblIzvestaj);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Details", "Karton", new { id = tblIzvestaj.KartonId });
        }

        private bool TblIzvestajExists(int id)
        {
            return _context.TblIzvestaji.Any(e => e.IzvestajId == id);
        }
    }
}
