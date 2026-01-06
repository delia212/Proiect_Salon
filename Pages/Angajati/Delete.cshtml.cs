using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Angajati
{
    public class DeleteModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public DeleteModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Angajat Angajat { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var angajat = await _context.Angajati.FirstOrDefaultAsync(m => m.Id == id);

            if (angajat is not null)
            {
                Angajat = angajat;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            ModelState.Clear();

            // 1) verifică dacă angajatul e folosit în alte tabele
            var areServicii = await _context.Servicii.AnyAsync(s => s.AngajatId == id.Value);
            var areProgramari = await _context.Programari.AnyAsync(p => p.AngajatId == id.Value);
            var areDisponibilitati = await _context.DisponibilitatiAngajati.AnyAsync(d => d.AngajatId == id.Value);

            if (areServicii || areProgramari || areDisponibilitati)
            {
                ModelState.AddModelError("", "Nu poți șterge acest angajat deoarece are servicii/programări/disponibilități asociate.");

                // reîncarcă angajatul pentru a putea afișa pagina din nou
                Angajat = await _context.Angajati
                    .AsNoTracking()
                    .FirstOrDefaultAsync(a => a.Id == id.Value);

                return Page();
            }

            // 2) dacă nu are referințe, îl ștergi
            var angajat = await _context.Angajati.FindAsync(id.Value);
            if (angajat == null)
                return NotFound();

            _context.Angajati.Remove(angajat);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

    }
}
