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
    public class IndexModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public IndexModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        public IList<Review> Review { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Review = await _context.Reviewuri
                .Include(r => r.Programare).ToListAsync();
        }
    }
}
