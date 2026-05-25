using KlinikaApp.Data;
using KlinikaApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

namespace KlinikaApp.Controllers
{
    
    public class KlinikaController : Controller
    {
        private readonly KlinikaContext _context;

        public KlinikaController(KlinikaContext context)
        {
            _context = context;
        }

        // GET: Klinika
        public async Task<IActionResult> Index()
        {
            var klinike = _context.TblKlinike.ToList();

            if (!klinike.Any())
                return View(null);

            // ako je korisnik prijavljen poziva se API
            if (User.Identity.IsAuthenticated)
            {
                var username = User.Identity.Name; // prijavljeni korisnik

                // pronadje korisnika u bazi po username-u
                var korisnik = await _context.TblKorisnici
                    .FirstOrDefaultAsync(k => k.Email == username);

                if (korisnik != null && !string.IsNullOrEmpty(korisnik.Ime))
                {
                    try
                    {
                        using (var client = new HttpClient())
                        {
                            var response = await client.GetAsync($"https://deklinacija.com/api/{korisnik.Ime}");

                            if (response.IsSuccessStatusCode)
                            {
                                var json = await response.Content.ReadAsStringAsync();
                                var apiResult = JsonSerializer.Deserialize<DeklinacijaResponse>(json,
                                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                                if (apiResult != null && apiResult.Status == "Success")
                                {
                                    ViewBag.Vocative = apiResult.Vocative;
                                    ViewBag.Sex = apiResult.Sex;
                                }
                            }
                        }
                    }
                    catch
                    {
                        // Ako API ne radi
                    }
                }
            }





            //za pocetak postojace samo jedna klinika
            return View(klinike.First());
        }
        /*
        // GET: Klinika/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblKlinika = await _context.TblKlinike
                .FirstOrDefaultAsync(m => m.KlinikaId == id);
            if (tblKlinika == null)
            {
                return NotFound();
            }

            return View(tblKlinika);
        }*/

        // GET: Klinika/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Klinika/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("KlinikaId,Naziv,Opis,DatumOsnivanja,Adresa,Telefon,Email,RadnoVreme")] TblKlinika tblKlinika)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblKlinika);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tblKlinika);
        }

        // GET: Klinika/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblKlinika = await _context.TblKlinike.FindAsync(id);
            if (tblKlinika == null)
            {
                return NotFound();
            }
            return View(tblKlinika);
        }

        // POST: Klinika/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("KlinikaId,Naziv,Opis,DatumOsnivanja,Adresa,Telefon,Email,RadnoVreme")] TblKlinika tblKlinika)
        {
            if (id != tblKlinika.KlinikaId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblKlinika);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblKlinikaExists(tblKlinika.KlinikaId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(tblKlinika);
        }

        // GET: Klinika/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblKlinika = await _context.TblKlinike
                .FirstOrDefaultAsync(m => m.KlinikaId == id);
            if (tblKlinika == null)
            {
                return NotFound();
            }

            return View(tblKlinika);
        }

        // POST: Klinika/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblKlinika = await _context.TblKlinike.FindAsync(id);
            if (tblKlinika != null)
            {
                _context.TblKlinike.Remove(tblKlinika);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblKlinikaExists(int id)
        {
            return _context.TblKlinike.Any(e => e.KlinikaId == id);
        }
    }
}
