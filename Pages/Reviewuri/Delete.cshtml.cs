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
    public class DeleteModel : PageModel
    {
        private readonly Proiect_Salon.Data.SalonContext _context;

        public DeleteModel(Proiect_Salon.Data.SalonContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Review Review { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var review = await _context.Reviewuri.FirstOrDefaultAsync(m => m.Id == id);

            if (review is not null)
            {
                Review = review;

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

            var review = await _context.Reviewuri.FindAsync(id);
            if (review != null)
            {
                Review = review;
                _context.Reviewuri.Remove(Review);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
