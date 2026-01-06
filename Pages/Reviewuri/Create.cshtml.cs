using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Reviewuri
{
    public class CreateModel : PageModel
    {
        private readonly SalonContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(SalonContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Review Review { get; set; } = new();

        public SelectList ProgramariDisponibile { get; set; } = null!;

        private async Task<int?> GetCurrentClientIdAsync()
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return null;

            return await _context.Clienti
                .Where(c => c.IdentityUserId == identityUserId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<IActionResult> OnGetAsync()
        {
            // ✅ CLIENT: doar programările lui FINALIZATE și fără review
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null) return Forbid();

                var list = await _context.Programari
                    .AsNoTracking()
                    .Include(p => p.Serviciu)
                    .Where(p => p.ClientId == clientId.Value)
                    .Where(p => p.Status == StatusProgramare.Finalizata)
                    .Where(p => !_context.Reviewuri.Any(r => r.ProgramareId == p.Id))
                    .OrderByDescending(p => p.DataOra)
                    .Select(p => new
                    {
                        p.Id,
                        Text = $"{p.DataOra:dd.MM.yyyy HH:mm} - {p.Serviciu.Nume}"
                    })
                    .ToListAsync();

                ProgramariDisponibile = new SelectList(list, "Id", "Text");
                return Page();
            }

            // ✅ ADMIN: doar programări FINALIZATE fără review (opțional, dar logic)
            if (User.IsInRole("Admin"))
            {
                var list = await _context.Programari
                    .AsNoTracking()
                    .Include(p => p.Client)
                    .Include(p => p.Serviciu)
                    .Where(p => p.Status == StatusProgramare.Finalizata)
                    .Where(p => !_context.Reviewuri.Any(r => r.ProgramareId == p.Id))
                    .OrderByDescending(p => p.DataOra)
                    .Select(p => new
                    {
                        p.Id,
                        Text = $"{p.DataOra:dd.MM.yyyy HH:mm} - {p.Client.Nume} {p.Client.Prenume} - {p.Serviciu.Nume}"
                    })
                    .ToListAsync();

                ProgramariDisponibile = new SelectList(list, "Id", "Text");
                return Page();
            }

            return Forbid(); // angajat nu creează review
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync(); // reîncarcă dropdown
                return Page();
            }

            var programare = await _context.Programari
                .Include(p => p.Client)
                .FirstOrDefaultAsync(p => p.Id == Review.ProgramareId);

            if (programare == null)
                return NotFound();

            var userId = _userManager.GetUserId(User);

            // 🔒 Clientul poate da review DOAR la programarea lui
            if (User.IsInRole("Client"))
            {
                if (programare.Client.IdentityUserId != userId)
                    return Forbid();
            }
            else if (!User.IsInRole("Admin"))
            {
                return Forbid();
            }

            // 🔒 Programarea trebuie să fie FINALIZATĂ
            if (programare.Status != StatusProgramare.Finalizata)
            {
                ModelState.AddModelError("", "Poți lăsa review doar pentru programări finalizate.");
                await OnGetAsync();
                return Page();
            }

            // 🔒 O singură dată per programare
            var exists = await _context.Reviewuri
                .AnyAsync(r => r.ProgramareId == programare.Id);

            if (exists)
            {
                ModelState.AddModelError("", "Ai dat deja review pentru această programare.");
                await OnGetAsync();
                return Page();
            }

            Review.ProgramareId = programare.Id;

            _context.Reviewuri.Add(Review);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
