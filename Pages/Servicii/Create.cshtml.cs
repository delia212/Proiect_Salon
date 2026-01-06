using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Servicii
{
    public class CreateModel : PageModel
    {
        private readonly SalonContext _context;

        public CreateModel(SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Serviciu Serviciu { get; set; } = new();

        [BindProperty]
        public List<int> CategoriiSelectate { get; set; } = new();

        public IList<Categorie> Categorii { get; set; } = new List<Categorie>();
        public SelectList AngajatiSelectList { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync()
        {
            await IncarcaListeAsync(selectedAngajatId: null);
            return Page();
        }

        private async Task IncarcaListeAsync(int? selectedAngajatId)
        {
            Categorii = await _context.Categorii
                .AsNoTracking()
                .OrderBy(c => c.Nume)
                .ToListAsync();

            var angajati = await _context.Angajati
                .AsNoTracking()
                .Select(a => new
                {
                    a.Id,
                    NumeComplet = a.Nume + " " + a.Prenume
                })
                .OrderBy(x => x.NumeComplet)
                .ToListAsync();

            // IMPORTANT: selected value ca să păstreze selecția
            AngajatiSelectList = new SelectList(angajati, "Id", "NumeComplet", selectedAngajatId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Validare: minim o categorie
            if (CategoriiSelectate == null || CategoriiSelectate.Count == 0)
            {
                ModelState.AddModelError(nameof(CategoriiSelectate), "Selectează cel puțin o categorie.");
            }

            // Validare: angajat selectat (Id > 0)
            if (Serviciu.AngajatId <= 0)
            {
                ModelState.AddModelError("Serviciu.AngajatId", "Selectează un angajat.");
            }

            if (!ModelState.IsValid)
            {
                await IncarcaListeAsync(selectedAngajatId: Serviciu.AngajatId);
                return Page();
            }

            // Salvează serviciul
            _context.Servicii.Add(Serviciu);
            await _context.SaveChangesAsync();

            // Salvează legăturile serviciu-categorie
            foreach (var catId in CategoriiSelectate)
            {
                _context.ServiciuCategorii.Add(new ServiciuCategorie
                {
                    ServiciuId = Serviciu.Id,
                    CategorieId = catId
                });
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
