using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Servicii
{
    public class DetailsModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public DetailsModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        public Serviciu Serviciu { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var serviciu = await _context.Servicii.FirstOrDefaultAsync(m => m.Id == id);

            if (serviciu is not null)
            {
                Serviciu = serviciu;

                return Page();
            }

            return NotFound();
        }
    }
}
