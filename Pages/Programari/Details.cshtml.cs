using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;
using System.Linq;

namespace Proiect_Salon.Pages.Programari
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Programare Programare { get; set; } = default!;

        
        private async Task<int?> GetCurrentClientIdAsync()
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return null;

            return await _context.Clienti
                .Where(c => c.IdentityUserId == identityUserId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var programare = await _context.Programari
                .AsNoTracking()
                .Include(p => p.Client)
                .Include(p => p.Angajat)
                .Include(p => p.Serviciu)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (programare == null)
                return NotFound();

            
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null) return Forbid();

                if (programare.ClientId != clientId.Value)
                    return Forbid();
            }

            Programare = programare;
            return Page();
        }
    }
}
