using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KlinikaApp.Data;
using KlinikaApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace KlinikaApp.Controllers
{
    //Controller obradjuje http zahteve
    public class PacijentController : Controller
    {
        //kontekst je klasa koja radi sa bazom
        private readonly KlinikaContext _context;
                                    
        public PacijentController(KlinikaContext context)
        {
            _context = context;
        }

        // GET: Pacijent
        [Authorize(Roles = "Admin,Tehnièko osoblje")]
        public async Task<IActionResult> Index()
        {
            //salje lsitu pacijenata viewu
            return View(await _context.TblPacijenti.ToListAsync());
        }
        
        // GET: Pacijent/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            //na osnovu idja salje podatke o jednom pacijentu viewu
            if (id == null)
            {
                return NotFound();
            }

            var tblPacijent = await _context.TblPacijenti
                .FirstOrDefaultAsync(m => m.PacijentId == id); //prvi koji nadje(i jedini posto je id jedinstven)
            if (tblPacijent == null)
            {
                return NotFound();
            }

            return View(tblPacijent);
        }
        
        // GET: Pacijent/Create
        [Authorize(Roles = "Admin,Tehnièko osoblje")]
        public IActionResult Create()
        { 
            //return View("CreateForm");
            return View();//trazi se view sa istim imenom kao akcija i prikazuje se ---> prikazuje se Create view
        }

        // POST: Pacijent/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost] //metoda se moziva kada se forma submituje
        [ValidateAntiForgeryToken] //stiti od CSRF napada???
        public async Task<IActionResult> Create([Bind("PacijentId,Ime,Prezime,Jmbg,DatumRodjenja,Adresa")] TblPacijent tblPacijent)
        {
            /*
            asp-for="Jmbg" povezuje HTML <input> sa svojstvom Jmbg iz modela TblPacijent

            Kada forma bude submitovana, ASP.NET MVC model binding mehanizam popunjava objekat TblPacijent sa vrednostima iz forme i automatski vrsi validaciju,
            ako nesto ne odgovara upisue to u ModelState.
             */

            if (ModelState.IsValid) //proverava da li su svi podaci validni prema atributima u modelu npr [Required]
            {
                _context.Add(tblPacijent); //ne doaje objekat u bazu, nego samo sprema za dodavanje u odgovarajucu tabelu
                await _context.SaveChangesAsync(); //poziva kontekst da sacuva podatke, tada se tek dodaje novi objekat
                return RedirectToAction(nameof(Index)); //vraca na indeks ako je validno
            }
            return View(tblPacijent); //ako nije validno vraca na formu za create da moze da se ispravi
        }

        // GET: Pacijent/Edit/5
        [Authorize(Roles = "Admin,Tehnièko osoblje")]
        public async Task<IActionResult> Edit(int? id) //uzima korisnika za editovanje sa indeksom 5
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblPacijent = await _context.TblPacijenti.FindAsync(id); //nadje ga u bazi 
            if (tblPacijent == null)
            {
                return NotFound();
            }
            return View(tblPacijent); //vrati korisnika viewu-->edit view
        }

        // POST: Pacijent/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost] //poziva se kada se klikne submit
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Tehnièko osoblje")]
        public async Task<IActionResult> Edit(int id, [Bind("PacijentId,Ime,Prezime,Jmbg,DatumRodjenja,Adresa")] TblPacijent tblPacijent)
        {
            //bind "spakuje" sve podatke u objekat
            if (id != tblPacijent.PacijentId) // TODO: provera da li id iz linka odgovara idju u formi //ova izmena treba da se zabrani u view
            {
                return NotFound();
            }

            if (ModelState.IsValid) //ako je sve validno
            {
                try
                {
                    _context.Update(tblPacijent); //prosledi kontekstu da ga updateuje
                    await _context.SaveChangesAsync(); //sacuvaj
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblPacijentExists(tblPacijent.PacijentId))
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
            return View(tblPacijent);
        }

        // GET: Pacijent/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id) 
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblPacijent = await _context.TblPacijenti
                .FirstOrDefaultAsync(m => m.PacijentId == id); //nadje pacijenta po idju
            if (tblPacijent == null)
            {
                return NotFound();
            }

            return View(tblPacijent); //prikazuje stranicu za potvrdu brisanja izabranog pacijenta (Delete view + podaci o pacijentu koji se brise)
        }
        /*
            GET  /Pacijent/Delete/5   -> Delete()
            POST /Pacijent/Delete/5   -> DeleteConfirmed()
         */


        // POST: Pacijent/Delete/5    //post metoda koja se ponasa kao delete
        [HttpPost, ActionName("Delete")]  //u view je <form asp-action="Delete" method="post">, ali se ovde na to delete posto pozove deleteConfirmed
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id) //brise pacijenta sa idjem
        {
            var tblPacijent = await _context.TblPacijenti.FindAsync(id); //nadje ga u bazi
            if (tblPacijent != null)
            {
                _context.TblPacijenti.Remove(tblPacijent); //kaze kontekstu da ga izbrise
            }

            await _context.SaveChangesAsync(); //sacuva izmene
            return RedirectToAction(nameof(Index)); //vrati na indeks
        }

        private bool TblPacijentExists(int id)
        {
            return _context.TblPacijenti.Any(e => e.PacijentId == id);
        }
    }
}
