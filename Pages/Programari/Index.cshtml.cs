using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;
using Microsoft.AspNetCore.Identity;

namespace Proiect_Salon.Pages.Programari
{
    public class IndexModel : PageModel
    {
        private readonly SalonContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(SalonContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Programare> Programare { get; set; } = new List<Programare>();

        // SEARCH + FILTERS (GET)
        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? Data { get; set; }

        [BindProperty(SupportsGet = true)]
        public int? AngajatId { get; set; }

        [BindProperty(SupportsGet = true)]
        public StatusProgramare? Status { get; set; }

        // dropdown angajati
        public SelectList Angajati { get; set; } = null!;

        // ✅ HELPER: ia ClientId pentru userul logat
        private async Task<int?> GetCurrentClientIdAsync()
        {
            var identityUserId = _userManager.GetUserId(User);
            if (identityUserId == null) return null;

            return await _context.Clienti
                .Where(c => c.IdentityUserId == identityUserId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync();
        }

        public async Task OnGetAsync()
        {
            // dropdown Angajati
            var ang = await _context.Angajati
                .AsNoTracking()
                .Select(a => new { a.Id, NumeComplet = a.Nume + " " + a.Prenume })
                .OrderBy(x => x.NumeComplet)
                .ToListAsync();

            Angajati = new SelectList(ang, "Id", "NumeComplet");

            // query principal
            var query = _context.Programari
                .AsNoTracking()
                .Include(p => p.Angajat)
                .Include(p => p.Client)
                .Include(p => p.Serviciu)
                .AsQueryable();

            // ✅ FILTRU DE SECURITATE: dacă e Client, vede doar programările lui
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null)
                {
                    Programare = new List<Programare>();
                    return;
                }

                query = query.Where(p => p.ClientId == clientId.Value);
            }

            // ======= filtrele tale existente =======

            // Filtru Data (zi)
            if (Data.HasValue)
            {
                var d = Data.Value.Date;
                var dEnd = d.AddDays(1);
                query = query.Where(p => p.DataOra >= d && p.DataOra < dEnd);
            }

            // Filtru Angajat
            if (AngajatId.HasValue && AngajatId.Value > 0)
            {
                query = query.Where(p => p.AngajatId == AngajatId.Value);
            }

            // Filtru Status
            if (Status.HasValue)
            {
                query = query.Where(p => p.Status == Status.Value);
            }

            // Search (client + serviciu + angajat)
            if (!string.IsNullOrWhiteSpace(SearchString))
            {
                var s = SearchString.Trim();

                query = query.Where(p =>
                    (p.Client != null && ((p.Client.Nume + " " + p.Client.Prenume).Contains(s))) ||
                    (p.Serviciu != null && p.Serviciu.Nume.Contains(s)) ||
                    (p.Angajat != null && ((p.Angajat.Nume + " " + p.Angajat.Prenume).Contains(s)))
                );
            }

            Programare = await query
                .OrderBy(p => p.DataOra)
                .ToListAsync();
        }
    }
}
