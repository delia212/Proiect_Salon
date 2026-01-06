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
    public class IndexModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public IndexModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Serviciu> Serviciu { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Serviciu = await _context.Servicii
      .Include(s => s.ServiciuCategorii)
          .ThenInclude(sc => sc.Categorie)
      .Include(s => s.Angajat)
      .ToListAsync();

        }
    }
}
