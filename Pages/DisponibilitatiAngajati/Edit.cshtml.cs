using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;
using Microsoft.AspNetCore.Authorization;


namespace Proiect_Salon.Pages.DisponibilitatiAngajati
{
    [Authorize(Roles = "Admin,Angajat")]

    public class EditModel : PageModel
    {
        private readonly SalonContext _context;

        public EditModel(SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DisponibilitateAngajat DisponibilitateAngajat { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var disponibilitate = await _context.DisponibilitatiAngajati.FirstOrDefaultAsync(d => d.Id == id);

            if (disponibilitate == null)
                return NotFound();

            DisponibilitateAngajat = disponibilitate;

            ViewData["AngajatId"] = new SelectList(_context.Angajati, "Id", "Nume", DisponibilitateAngajat.AngajatId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // ✅ VALIDARE: nu permite în trecut
            if (DisponibilitateAngajat.Start < DateTime.Now)
                ModelState.AddModelError("DisponibilitateAngajat.Start", "Start nu poate fi în trecut.");

            if (DisponibilitateAngajat.End < DateTime.Now)
                ModelState.AddModelError("DisponibilitateAngajat.End", "End nu poate fi în trecut.");

            // ✅ VALIDARE: Start < End
            if (DisponibilitateAngajat.End <= DisponibilitateAngajat.Start)
                ModelState.AddModelError("", "End trebuie să fie după Start.");

            if (!ModelState.IsValid)
            {
                ViewData["AngajatId"] = new SelectList(_context.Angajati, "Id", "Nume", DisponibilitateAngajat.AngajatId);
                return Page();
            }

            _context.Attach(DisponibilitateAngajat).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.DisponibilitatiAngajati.Any(e => e.Id == DisponibilitateAngajat.Id))
                    return NotFound();

                throw;
            }

            return RedirectToPage("./Index");
        }
    }
}
