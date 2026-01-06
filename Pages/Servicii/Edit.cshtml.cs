using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Servicii
{
    public class EditModel : PageModel
    {
        private readonly SalonContext _context;

        public EditModel(SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Serviciu Serviciu { get; set; } = default!;

        public SelectList AngajatiList { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            Serviciu = await _context.Servicii
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (Serviciu == null)
                return NotFound();

            await IncarcaAngajatiAsync(Serviciu.AngajatId);
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await IncarcaAngajatiAsync(Serviciu.AngajatId);

            // Angajat obligatoriu
            if (Serviciu.AngajatId <= 0)
                ModelState.AddModelError("Serviciu.AngajatId", "Selectează un angajat.");

            // Angajat trebuie să existe
            var angajatOk = await _context.Angajati.AnyAsync(a => a.Id == Serviciu.AngajatId);
            if (!angajatOk)
                ModelState.AddModelError("Serviciu.AngajatId", "Angajat invalid.");

            if (!ModelState.IsValid)
                return Page();

            _context.Attach(Serviciu).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await _context.Servicii.AnyAsync(e => e.Id == Serviciu.Id))
                    return NotFound();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private async Task IncarcaAngajatiAsync(int selectedAngajatId)
        {
            var angajati = await _context.Angajati
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    Text = a.Nume + " " + a.Prenume
                })
                .OrderBy(x => x.Text)
                .ToListAsync();

            AngajatiList = new SelectList(angajati, "Id", "Text", selectedAngajatId);
        }
    }
}
