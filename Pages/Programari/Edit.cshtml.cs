using System;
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
    public class EditModel : PageModel
    {
        private readonly SalonContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EditModel(SalonContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Programare Programare { get; set; } = default!;

        public SelectList StatusList { get; set; } = null!;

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

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var prog = await _context.Programari
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.Id == id);

            if (prog == null)
                return NotFound();

            // ✅ OWNER CHECK: clientul poate edita doar programarea lui
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null) return Forbid();

                if (prog.ClientId != clientId.Value)
                    return Forbid();
            }

            Programare = prog;

            await IncarcaListeAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // programarea veche din DB (cu slot vechi)
            var progDb = await _context.Programari
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == Programare.Id);

            if (progDb == null)
                return NotFound();

            // ✅ OWNER CHECK: clientul poate edita doar programarea lui
            if (User.IsInRole("Client"))
            {
                var clientId = await GetCurrentClientIdAsync();
                if (clientId == null) return Forbid();

                if (progDb.ClientId != clientId.Value)
                    return Forbid();

                // ✅ clientul NU are voie să schimbe ClientId din form
                Programare.ClientId = progDb.ClientId;
            }

            // validare: nu în trecut
            if (Programare.DataOra < DateTime.Now)
                ModelState.AddModelError("Programare.DataOra", "Data/ora nu poate fi în trecut.");

            if (!ModelState.IsValid)
            {
                await IncarcaListeAsync();
                return Page();
            }

            var oldSlotId = progDb.DisponibilitateAngajatId;

            // dacă e anulată => eliberăm slotul vechi și salvăm
            if (Programare.Status == StatusProgramare.Anulata)
            {
                if (oldSlotId.HasValue)
                {
                    var oldSlot = await _context.DisponibilitatiAngajati
                        .FirstOrDefaultAsync(d => d.Id == oldSlotId.Value);

                    if (oldSlot != null)
                        oldSlot.EsteRezervat = false;
                }

                // la anulare nu mai contează slotul
                Programare.DisponibilitateAngajatId = null;

                _context.Attach(Programare).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return RedirectToPage("./Index");
            }

            // ---------------------------------------------------------
            // dacă user schimbă DataOra sau AngajatId => căutăm slotul nou
            // ---------------------------------------------------------
            var changedDateOrAngajat =
                progDb.DataOra != Programare.DataOra ||
                progDb.AngajatId != Programare.AngajatId;

            using var trx = await _context.Database.BeginTransactionAsync();
            try
            {
                if (changedDateOrAngajat)
                {
                    // 1) caută slotul nou după AngajatId + Start == DataOra
                    var newSlot = await _context.DisponibilitatiAngajati
                        .FirstOrDefaultAsync(d =>
                            d.AngajatId == Programare.AngajatId &&
                            d.Start == Programare.DataOra);

                    if (newSlot == null)
                    {
                        ModelState.AddModelError("Programare.DataOra",
                            "Nu există disponibilitate pentru data/ora aleasă. Creează întâi slotul la disponibilități.");
                        await trx.RollbackAsync();
                        await IncarcaListeAsync();
                        return Page();
                    }

                    // dacă slotul nou e rezervat de altcineva (și nu e slotul vechi)
                    if (newSlot.EsteRezervat && (!oldSlotId.HasValue || newSlot.Id != oldSlotId.Value))
                    {
                        ModelState.AddModelError("Programare.DataOra", "Slotul ales este deja rezervat.");
                        await trx.RollbackAsync();
                        await IncarcaListeAsync();
                        return Page();
                    }

                    // 2) eliberează slotul vechi
                    if (oldSlotId.HasValue && newSlot.Id != oldSlotId.Value)
                    {
                        var oldSlot = await _context.DisponibilitatiAngajati
                            .FirstOrDefaultAsync(d => d.Id == oldSlotId.Value);

                        if (oldSlot != null)
                            oldSlot.EsteRezervat = false;
                    }

                    // 3) rezervă slotul nou
                    newSlot.EsteRezervat = true;

                    // 4) sincronizează FK-ul programării cu slotul nou
                    Programare.DisponibilitateAngajatId = newSlot.Id;

                    // sincronizează și AngajatId/DataOra cu slotul
                    Programare.DataOra = newSlot.Start;
                    Programare.AngajatId = newSlot.AngajatId;
                }
                else
                {
                    // nu s-a schimbat nimic => păstrează slotul vechi
                    Programare.DisponibilitateAngajatId = oldSlotId;
                }

                // salvează programarea
                _context.Attach(Programare).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                await trx.CommitAsync();
            }
            catch
            {
                await trx.RollbackAsync();
                throw;
            }

            return RedirectToPage("./Index");
        }

        private async Task IncarcaListeAsync()
        {
            StatusList = new SelectList(Enum.GetValues(typeof(StatusProgramare)), Programare.Status);

            ViewData["AngajatId"] = new SelectList(
                await _context.Angajati.AsNoTracking().OrderBy(a => a.Nume).ToListAsync(),
                "Id", "Nume", Programare.AngajatId);

            // ✅ IMPORTANT: pentru client, nu afișăm lista de clienți (nu are voie să schimbe ClientId)
            if (!User.IsInRole("Client"))
            {
                ViewData["ClientId"] = new SelectList(
                    await _context.Clienti.AsNoTracking().OrderBy(c => c.Nume).ToListAsync(),
                    "Id", "Nume", Programare.ClientId);
            }

            ViewData["ServiciuId"] = new SelectList(
                await _context.Servicii.AsNoTracking().OrderBy(s => s.Nume).ToListAsync(),
                "Id", "Nume", Programare.ServiciuId);
        }
    }
}
