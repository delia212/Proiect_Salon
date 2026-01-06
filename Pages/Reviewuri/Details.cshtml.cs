using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Reviewuri
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public DetailsModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        public Review Review { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null) return NotFound();

            Review = await _context.Reviewuri
                .AsNoTracking()
                .Include(r => r.Programare).ThenInclude(p => p.Client)
                .Include(r => r.Programare).ThenInclude(p => p.Angajat)
                .Include(r => r.Programare).ThenInclude(p => p.Serviciu)
                .FirstOrDefaultAsync(m => m.Id == id.Value);

            if (Review == null) return NotFound();

            return Page();
        }

    }
}
