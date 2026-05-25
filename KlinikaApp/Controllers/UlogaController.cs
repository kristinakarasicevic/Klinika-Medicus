using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KlinikaApp.Data;
using KlinikaApp.Models;

namespace KlinikaApp.Controllers
{
    public class UlogaController : Controller
    {
        private readonly KlinikaContext _context;

        public UlogaController(KlinikaContext context)
        {
            _context = context;
        }

        // GET: Uloga
        public async Task<IActionResult> Index()
        {
            return View(await _context.TblUloge.ToListAsync());
        }

        // GET: Uloga/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUloga = await _context.TblUloge
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tblUloga == null)
            {
                return NotFound();
            }

            return View(tblUloga);
        }

        // GET: Uloga/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Uloga/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Naziv")] TblUloga tblUloga)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tblUloga);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tblUloga);
        }

        // GET: Uloga/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUloga = await _context.TblUloge.FindAsync(id);
            if (tblUloga == null)
            {
                return NotFound();
            }
            return View(tblUloga);
        }

        // POST: Uloga/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Naziv")] TblUloga tblUloga)
        {
            if (id != tblUloga.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tblUloga);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TblUlogaExists(tblUloga.Id))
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
            return View(tblUloga);
        }

        // GET: Uloga/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tblUloga = await _context.TblUloge
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tblUloga == null)
            {
                return NotFound();
            }

            return View(tblUloga);
        }

        // POST: Uloga/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tblUloga = await _context.TblUloge.FindAsync(id);
            if (tblUloga != null)
            {
                _context.TblUloge.Remove(tblUloga);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TblUlogaExists(int id)
        {
            return _context.TblUloge.Any(e => e.Id == id);
        }
    }
}
