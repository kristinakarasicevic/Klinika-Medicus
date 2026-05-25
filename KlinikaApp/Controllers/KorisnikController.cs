using KlinikaApp.Data;
using KlinikaApp.Models;
using KlinikaApp.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace KlinikaApp.Controllers
{
    public class KorisnikController : Controller
    {
        private readonly KlinikaContext _context;
        private readonly UserManager<TblKorisnik> _userManager; //klasa iz Identity frameworka koja upravlja korisnicima
        private readonly SignInManager<TblKorisnik> _signInManager; //klasa iz Identity frameworka koja upravlja prijavama korisnika
        public KorisnikController(KlinikaContext context, UserManager<TblKorisnik> userManager, SignInManager<TblKorisnik> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: Korisnik
        [AllowAnonymous]
        public async Task<IActionResult> Index()  //vraca listu korisnika
        {
            var korisnici = await _userManager.Users.Include(u => u.Uloga).ToListAsync(); //uzima sve korisnike iz baze zajedno sa njihovim ulogama, koristi UserManager
            return View(korisnici); //prosledjuje listu korisnika viewu
        }


        // GET: Korisnik/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id) //trazi korisnika sa odredjenim idjem
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblKorisnik = await _userManager.Users.Include(u => u.Uloga).FirstOrDefaultAsync(u => u.Id == id); //uzima korisnika sa odredjenim idjem iz baze zajedno sa njegovom ulogom
            if (tblKorisnik == null)
            {
                return NotFound();
            }

            return View(tblKorisnik); //prosledjuje korisnika viewu
        }


        //kao registracija, ali to sve radi admin pa je create
        //  |
        //  V

        // GET: Korisnik/Create 
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["UlogaId"] = new SelectList(_context.TblUloge, "Id", "Name");

            return View(new KorisnikViewModel());
        }

        // POST: Korisnik/Create
        // (REGISTRACIJA)

        /// To protect from overposting attacks, enable the specific properties you want to bind to.
        /// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Ime,Prezime,Email,Lozinka,PotvrdaLozinke,Telefon,UlogaId,Biografija")] KorisnikViewModel korisnik, IFormFile slikaFile)
        {
            bool isValid = ModelState.IsValid;
            if (ModelState.IsValid)
            {
                var tblKorisnik = new TblKorisnik
                {
                    Ime = korisnik.Ime,
                    Prezime = korisnik.Prezime,
                    Email = korisnik.Email,
                    UserName = korisnik.Email,
                    Telefon = korisnik.Telefon,
                    UlogaId = korisnik.UlogaId,
                    Biografija = korisnik.Biografija,
                    //PasswordHash = new PasswordHasher<TblKorisnik>().HashPassword(null, korisnik.Lozinka), //to ce biti postavljeno dole, manager ce to da uradi
                    SecurityStamp = Guid.NewGuid().ToString()
                };

                //ako je uneta slika, ucitaj je u bajt niz
                if (slikaFile != null && slikaFile.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        await slikaFile.CopyToAsync(ms);
                        tblKorisnik.Slika = ms.ToArray();
                    }
                }
                // forsiranje password validatora
                foreach (var validator in _userManager.PasswordValidators)
                {
                    var validationResult = await validator.ValidateAsync(_userManager, tblKorisnik, korisnik.Lozinka);
                    if (!validationResult.Succeeded)
                    {
                        foreach (var e in validationResult.Errors)
                            ModelState.AddModelError("", e.Description);
                    }
                }


                var result = await _userManager.CreateAsync(tblKorisnik, korisnik.Lozinka); //kreira korisnika u bazi sa unetom lozinkom (hashuje je i cuva hash u bazi)
                if (result.Succeeded) //ako je kreiranje uspesno
                {
                    var uloga = await _context.TblUloge.FindAsync(korisnik.UlogaId); //nadje ulogu u bazi preko idja
                    if (uloga != null) //ako je uloga pronadjena
                        await _userManager.AddToRoleAsync(tblKorisnik, uloga.Name); //doda korisnika u tu ulogu

                    return RedirectToAction("Index", "Korisnik"); //vrati na listu korisnika
                }
                foreach (var error in result.Errors) 
                    ModelState.AddModelError("", error.Description);

            }
            
            ViewData["UlogaId"] = new SelectList(_context.TblUloge, "Id", "Name", korisnik.UlogaId);
            return View(korisnik); // vrati nazad u formu ako nije validno sa podacima koji su uneti
        }

        // GET: Korisnik/Edit/5
        [Authorize] //svi korisnici mogu da menjaju SVOJ profil
        public async Task<IActionResult> Edit(int? id) // trazi korisnika za edit sa odredjenim idjem
        {
            if (id == null)
            {
                return NotFound();
            }

            // ID ulogovanog korisnika
            var currentUserId = int.Parse(_userManager.GetUserId(User));

            // Ako korisnik nije admin i pokušava da menja tudj profil zabranice mu
            var isAdmin = User.IsInRole("Admin");
            if (!isAdmin && currentUserId != id)
            {
                return Forbid(); // 403 - nema dozvolu
            }
            var tblKorisnik = await _userManager.Users.FirstOrDefaultAsync(u => u.Id == id);//nadje korisnika u bazi
            if (tblKorisnik == null)
            {
                return NotFound();
            }

            var korisnik = new KorisnikViewModel //kreira viewmodel da bi se prikazali podaci bez lozinke
            {
                Id = tblKorisnik.Id,
                Ime = tblKorisnik.Ime,
                Prezime = tblKorisnik.Prezime,
                Email = tblKorisnik.Email,
                Telefon = tblKorisnik.Telefon,
                UlogaId = tblKorisnik.UlogaId,
                Biografija = tblKorisnik.Biografija
                // Lozinka se NE postavlja u ViewModel
            };

            ViewData["UlogaId"] = new SelectList(_context.TblUloge, "Id", "Name", korisnik.UlogaId); //za dropdown listu u formi, selektuje trenutnu ulogu
                                    
            
            ViewData["UlogaId"] = new SelectList(_context.TblUloge, "Id", "Name", korisnik.UlogaId);
            return View(korisnik);
        }

        // POST: Korisnik/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Ime,Prezime,Email,Lozinka,PotvrdaLozinke,Telefon,UlogaId,Biografija")] KorisnikViewModel korisnik, IFormFile slikaFile, string returnUrl) //uzima podatke iz forme
        {
            if (id != korisnik.Id)
                return NotFound();

            if (string.IsNullOrEmpty(korisnik.Lozinka))
            {
                ModelState.Remove("Lozinka");
                ModelState.Remove("PotvrdaLozinke");
            }
            ModelState.Remove("slikaFile");
            ModelState.Remove("returnUrl");
            if (ModelState.IsValid)
            {
                var tblKorisnik = await _userManager.FindByIdAsync(id.ToString()); //nadje korisnika u bazi
                if (tblKorisnik == null)
                    return NotFound();

                //azurira podatke korisnika kog je nasao u bazi
                tblKorisnik.Ime = korisnik.Ime;
                tblKorisnik.Prezime = korisnik.Prezime;
                tblKorisnik.Email = korisnik.Email;
                tblKorisnik.Telefon = korisnik.Telefon;
                tblKorisnik.UlogaId = korisnik.UlogaId;
                tblKorisnik.Biografija = korisnik.Biografija;

                //ako je uneta nova slika, ucitaj je u bajt niz
                if (slikaFile != null && slikaFile.Length > 0)
                {
                    using (var ms = new MemoryStream())
                    {
                        await slikaFile.CopyToAsync(ms);
                        tblKorisnik.Slika = ms.ToArray();
                    }
                }

                var result = await _userManager.UpdateAsync(tblKorisnik); //azurira korisnika u bazi, bez lozinke
                if (!string.IsNullOrEmpty(korisnik.Lozinka))  //ako je uneta nova lozinka
                {
                    // forsiranje password validatora
                    foreach (var validator in _userManager.PasswordValidators)
                    {
                        var validationResult = await validator.ValidateAsync(_userManager, tblKorisnik, korisnik.Lozinka);
                        if (!validationResult.Succeeded)
                        {
                            foreach (var e in validationResult.Errors)
                                ModelState.AddModelError("", e.Description);
                        }
                    }
                    var token = await _userManager.GeneratePasswordResetTokenAsync(tblKorisnik); //generise token za reset lozinke
                    var passResult = await _userManager.ResetPasswordAsync(tblKorisnik, token, korisnik.Lozinka); //postavlja novu lozinku
                    if (!passResult.Succeeded) //ako nije uspelo postavljanje lozinke
                    {
                        foreach (var error in passResult.Errors) //dodaje greske u model state
                            ModelState.AddModelError("", error.Description);
                    }
                    else //uspesno promenjena lozina
                    {
                        if (!string.IsNullOrEmpty(returnUrl))
                            return Redirect(returnUrl);
                        else
                            return RedirectToAction("Index", "Korisnik");
                    }

                }
           
                if (result.Succeeded && ModelState.IsValid) //ako je azuriranje uspesno
                {

                    if (!string.IsNullOrEmpty(returnUrl))
                        return Redirect(returnUrl);
                    else
                        return RedirectToAction("Index", "Korisnik");

                }
                foreach (var error in result.Errors) //ako nije uspelo azuriranje, dodaje greske u model state
                    ModelState.AddModelError("", error.Description);
            }
            var state = ModelState;
            ViewData["UlogaId"] = new SelectList(_context.TblUloge, "Id", "Name", korisnik.UlogaId); //za dropdown listu u formi, selektuje trenutnu ulogu
            return View(korisnik);
        }

        // GET: Korisnik/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblKorisnik = await _userManager.Users.Include(u => u.Uloga).FirstOrDefaultAsync(u => u.Id == id); //uzima korisnika sa odredjenim idjem iz baze zajedno sa njegovom ulogom

            if (tblKorisnik == null)
            {
                return NotFound();
            }

            return View(tblKorisnik);
        }

        // POST: Korisnik/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblKorisnik = await _userManager.FindByIdAsync(id.ToString()); //nadje korisnika u bazi
            if (tblKorisnik != null)
            {
                await _userManager.DeleteAsync(tblKorisnik); //obrisi korisnika iz baze
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Korisnik/Login
        [AllowAnonymous] //dozvoljava pristup bez prijave
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            bool state = ModelState.IsValid;
            if (!ModelState.IsValid)
                return View(model);
            
            var result = await _signInManager.PasswordSignInAsync( //proverava da li su podaci za prijavu tacni
                model.Email,
                model.Password,
                model.RememberMe,
                lockoutOnFailure: false
            );

            if (result.Succeeded) //ako je prijava uspesna
                return RedirectToAction("Index", "Klinika");

            if (result.IsLockedOut) //ako je nalog zakljucan
                ModelState.AddModelError("", "This account is locked.");
            else
                ModelState.AddModelError("", "Invalid login attempt.");

            return View(model);
        }


        // POST: Korisnik/Logout
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();    //odjavljuje korisnika
            return RedirectToAction("Index", "Klinika");   //vrati na pocetnu stranu
        }
    }
}
