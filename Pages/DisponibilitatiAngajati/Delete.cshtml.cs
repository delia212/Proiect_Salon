using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;


namespace Proiect_Salon.Pages.DisponibilitatiAngajati
{
    [Authorize(Roles = "Admin,Angajat")]

    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DisponibilitateAngajat DisponibilitateAngajat { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var disponibilitateangajat = await _context.DisponibilitatiAngajati.FirstOrDefaultAsync(m => m.Id == id);

            if (disponibilitateangajat is not null)
            {
                DisponibilitateAngajat = disponibilitateangajat;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var disponibilitateangajat = await _context.DisponibilitatiAngajati.FindAsync(id);
            if (disponibilitateangajat != null)
            {
                DisponibilitateAngajat = disponibilitateangajat;
                _context.DisponibilitatiAngajati.Remove(DisponibilitateAngajat);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
