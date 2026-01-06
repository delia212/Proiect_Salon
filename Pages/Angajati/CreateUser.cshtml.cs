using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;

namespace Proiect_Salon.Pages.Angajati
{
    [Authorize(Roles = "Admin")]
    public class CreateUserModel : PageModel
    {
        private readonly SalonContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateUserModel(SalonContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public SelectList AngajatiFaraCont { get; set; } = null!;

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Angajat")]
            public int AngajatId { get; set; }

            [Required]
            [EmailAddress]
            [Display(Name = "Email (login)")]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(100, MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Parolă")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirmare parolă")]
            [Compare("Password", ErrorMessage = "Parolele nu coincid.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public async Task OnGetAsync()
        {
            await IncarcaAngajatiAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await IncarcaAngajatiAsync();

            if (!ModelState.IsValid)
                return Page();

            // 1) ia angajatul selectat
            var angajat = await _context.Angajati.FirstOrDefaultAsync(a => a.Id == Input.AngajatId);
            if (angajat == null) return NotFound();

            // dacă are deja cont
            if (!string.IsNullOrWhiteSpace(angajat.IdentityUserId))
            {
                ModelState.AddModelError("", "Acest angajat are deja cont asociat.");
                return Page();
            }

            // 2) creează user Identity
            var user = new IdentityUser
            {
                UserName = Input.Email,
                Email = Input.Email,
                EmailConfirmed = true
            };

            var createRes = await _userManager.CreateAsync(user, Input.Password);
            if (!createRes.Succeeded)
            {
                foreach (var e in createRes.Errors)
                    ModelState.AddModelError("", e.Description);

                return Page();
            }

            // 3) pune în rol Angajat
            var roleRes = await _userManager.AddToRoleAsync(user, "Angajat");
            if (!roleRes.Succeeded)
            {
                // rollback: ștergem user-ul dacă nu putem seta rolul
                await _userManager.DeleteAsync(user);

                foreach (var e in roleRes.Errors)
                    ModelState.AddModelError("", e.Description);

                return Page();
            }

            // 4) leagă angajat -> user
            angajat.IdentityUserId = user.Id;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Contul de Angajat a fost creat cu succes.";
            return RedirectToPage("./Index");
        }

        private async Task IncarcaAngajatiAsync()
        {
            var list = await _context.Angajati
                .AsNoTracking()
                .Where(a => a.IdentityUserId == null || a.IdentityUserId == "")
                .Select(a => new
                {
                    a.Id,
                    Text = a.Nume + " " + a.Prenume + " (Id=" + a.Id + ")"
                })
                .OrderBy(x => x.Text)
                .ToListAsync();

            AngajatiFaraCont = new SelectList(list, "Id", "Text");
        }
    }
}
