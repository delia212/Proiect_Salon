using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;
using Proiect_Salon.Models;

namespace Proiect_Salon.Pages.Programari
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

        // Parametri GET (pentru reload din UI)
        [BindProperty(SupportsGet = true)]
        public int ServiciuId { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DataSelectata { get; set; }

        // Dropdown lists
        public SelectList Clienti { get; set; } = null!;
        public SelectList Servicii { get; set; } = null!;
        public SelectList Sloturi { get; set; } = null!;

        // Afișare angajat
        public string NumeAngajat { get; set; } = "";

        [BindProperty]
        public Programare Programare { get; set; } = new();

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
            await IncarcaListeAsync();

            // dacă s-a ales serviciu din query (?ServiciuId=3)
            if (ServiciuId > 0)
            {
                var serviciu = await _context.Servicii
                    .Include(s => s.Angajat)
                    .FirstOrDefaultAsync(s => s.Id == ServiciuId);

                if (serviciu != null)
                {
                    NumeAngajat = $"{serviciu.Angajat.Nume} {serviciu.Angajat.Prenume}";
                    Programare.ServiciuId = ServiciuId;
                    Programare.AngajatId = serviciu.AngajatId;
                }
            }

            // ✅ dacă e client, setăm automat ClientId (și UI-ul îl poate ascunde)
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId.HasValue)
                    Programare.ClientId = clientId.Value;
            }
        }

        private async Task IncarcaListeAsync()
        {
            // ✅ dacă e Client, nu mai încărcăm lista de clienți (nu are voie să aleagă alt client)
            if (!User.IsInRole("Client"))
            {
                Clienti = new SelectList(
                    await _context.Clienti
                        .AsNoTracking()
                        .Select(c => new { c.Id, NumeComplet = c.Nume + " " + c.Prenume })
                        .ToListAsync(),
                    "Id", "NumeComplet");
            }
            else
            {
                Clienti = new SelectList(new List<object>(), "Id", "Text");
            }

            Servicii = new SelectList(
                await _context.Servicii
                    .AsNoTracking()
                    .Select(s => new { s.Id, s.Nume })
                    .ToListAsync(),
                "Id", "Nume");

            // Sloturi în funcție de ServiciuId -> AngajatId + DataSelectata
            if (ServiciuId > 0 && DataSelectata.HasValue)
            {
                var serviciu = await _context.Servicii
                    .AsNoTracking()
                    .FirstOrDefaultAsync(s => s.Id == ServiciuId);

                if (serviciu == null)
                {
                    Sloturi = new SelectList(new List<object>(), "Id", "Text");
                    return;
                }

                var angajatId = serviciu.AngajatId;

                var zi = DataSelectata.Value.Date;
                var ziEnd = zi.AddDays(1);

                var sloturi = await _context.DisponibilitatiAngajati
                    .AsNoTracking()
                    .Where(d => d.AngajatId == angajatId
                                && !d.EsteRezervat
                                && d.Start >= zi
                                && d.Start < ziEnd
                                && d.Start >= DateTime.Now)
                    .OrderBy(d => d.Start)
                    .Select(d => new
                    {
                        d.Id,
                        Text = d.Start.ToString("dd.MM.yyyy HH:mm") + " - " + d.End.ToString("HH:mm")
                    })
                    .ToListAsync();

                Sloturi = new SelectList(sloturi, "Id", "Text");
            }
            else
            {
                Sloturi = new SelectList(new List<object>(), "Id", "Text");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Reîncarcă listele (ca să nu pice pagina la return Page())
            await IncarcaListeAsync();

            // ✅ dacă e client, setăm ClientId automat și nu îl validăm din UI
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null) return Forbid();

                Programare.ClientId = clientId.Value;
            }
            else
            {
                // Validări simple (doar pentru admin/angajat, care aleg clientul din dropdown)
                if (!User.IsInRole("Client") && Programare.ClientId == 0)
                    ModelState.AddModelError("Programare.ClientId", "Selectează clientul.");

            }

            if (Programare.ServiciuId == 0)
                ModelState.AddModelError("Programare.ServiciuId", "Selectează serviciul.");

            if (Programare.DisponibilitateAngajatId == null || Programare.DisponibilitateAngajatId == 0)
                ModelState.AddModelError("Programare.DisponibilitateAngajatId", "Selectează un slot.");

            // Setăm angajatul server-side, din Serviciu (nu din hidden)
            var serviciu = await _context.Servicii
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == Programare.ServiciuId);

            if (serviciu == null)
            {
                ModelState.AddModelError("Programare.ServiciuId", "Serviciu invalid.");
                return Page();
            }

            Programare.AngajatId = serviciu.AngajatId;

            if (!ModelState.IsValid)
                return Page();

            var slotId = Programare.DisponibilitateAngajatId!.Value;

            var slot = await _context.DisponibilitatiAngajati
                .FirstOrDefaultAsync(d => d.Id == slotId);

            if (slot == null)
            {
                ModelState.AddModelError("", "Slot invalid.");
                return Page();
            }

            // NU permitem programări în trecut
            if (slot.Start < DateTime.Now)
            {
                ModelState.AddModelError("", "Nu poți face o programare în trecut.");
                await IncarcaListeAsync();
                return Page();
            }

            if (slot.EsteRezervat)
            {
                ModelState.AddModelError("", "Slot deja rezervat.");
                return Page();
            }

            // Verificare safety: slotul trebuie să fie al angajatului serviciului
            if (slot.AngajatId != Programare.AngajatId)
            {
                ModelState.AddModelError("", "Slotul nu aparține angajatului serviciului ales.");
                return Page();
            }

            // completare automată
            Programare.DataOra = slot.Start;
            Programare.Status = StatusProgramare.Noua;

            // rezervă slotul
            slot.EsteRezervat = true;

            _context.Programari.Add(Programare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
