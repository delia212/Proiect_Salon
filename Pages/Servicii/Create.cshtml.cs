using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Pages.Servicii
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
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

            
            AngajatiSelectList = new SelectList(angajati, "Id", "NumeComplet", selectedAngajatId);
        }

        public async Task<IActionResult> OnPostAsync()
        {
           
            if (CategoriiSelectate == null || CategoriiSelectate.Count == 0)
            {
                ModelState.AddModelError(nameof(CategoriiSelectate), "Selectează cel puțin o categorie.");
            }

            
            if (Serviciu.AngajatId <= 0)
            {
                ModelState.AddModelError("Serviciu.AngajatId", "Selectează un angajat.");
            }

            if (!ModelState.IsValid)
            {
                await IncarcaListeAsync(selectedAngajatId: Serviciu.AngajatId);
                return Page();
            }

            
            _context.Servicii.Add(Serviciu);
            await _context.SaveChangesAsync();

            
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
