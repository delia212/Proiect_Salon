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

    public class CreateModel : PageModel
    {
        private readonly SalonContext _context;

        public CreateModel(SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DisponibilitateAngajat DisponibilitateAngajat { get; set; } = new();

        public SelectList Angajati { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync()
        {
            await IncarcaAngajatiAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await IncarcaAngajatiAsync();

            // ✅ VALIDARE: nu permite în trecut
            if (DisponibilitateAngajat.Start < DateTime.Now)
            {
                ModelState.AddModelError("DisponibilitateAngajat.Start", "Start nu poate fi în trecut.");
            }

            if (DisponibilitateAngajat.End < DateTime.Now)
            {
                ModelState.AddModelError("DisponibilitateAngajat.End", "End nu poate fi în trecut.");
            }

            // ✅ VALIDARE: Start < End
            if (DisponibilitateAngajat.End <= DisponibilitateAngajat.Start)
            {
                ModelState.AddModelError("", "End trebuie să fie după Start.");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // nu lăsăm userul să seteze EsteRezervat manual
            DisponibilitateAngajat.EsteRezervat = false;

            _context.DisponibilitatiAngajati.Add(DisponibilitateAngajat);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private async Task IncarcaAngajatiAsync()
        {
            var lista = await _context.Angajati
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    NumeComplet = a.Nume + " " + a.Prenume
                })
                .OrderBy(x => x.NumeComplet)
                .ToListAsync();

            Angajati = new SelectList(lista, "Id", "NumeComplet");
        }
    }
}
