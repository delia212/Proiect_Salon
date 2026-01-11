using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;
using Microsoft.AspNetCore.Authorization;


namespace Proiect_Salon.Pages.DisponibilitatiAngajati;

[Authorize(Roles = "Admin,Angajat")]
public class GenereazaOrarModel : PageModel
{
   

    private readonly ApplicationDbContext _context;
    public GenereazaOrarModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public SelectList Angajati { get; set; } = null!;
    public string? Message { get; set; }

    [BindProperty] public int AngajatId { get; set; }
    [BindProperty] public DateTime DataStart { get; set; } = DateTime.Today;
    [BindProperty] public DateTime DataEnd { get; set; } = DateTime.Today.AddDays(6);
    [BindProperty] public TimeSpan OraStart { get; set; } = new(10, 0, 0);
    [BindProperty] public TimeSpan OraSfarsit { get; set; } = new(18, 0, 0);
    [BindProperty] public int SlotMinutes { get; set; } = 30;

    [BindProperty]
    public List<int> ZileSelectate { get; set; } = new();

    public async Task OnGetAsync()
    {
        Angajati = new SelectList(await _context.Angajati.ToListAsync(), "Id", "Nume");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Angajati = new SelectList(await _context.Angajati.ToListAsync(), "Id", "Nume");

        if (AngajatId == 0)
            return AfiseazaEroare("Selecteaza un angajat.");

        if (DataEnd < DataStart)
            return AfiseazaEroare("Data finala trebuie sa fie dupa data de inceput.");

        if (OraSfarsit <= OraStart)
            return AfiseazaEroare("Ora de sfarsit trebuie sa fie dupa ora de inceput.");

        if (ZileSelectate.Count == 0)
            return AfiseazaEroare("Selecteaza cel putin o zi lucrata.");

        int sloturiCreate = 0;

        for (var zi = DataStart.Date; zi <= DataEnd.Date; zi = zi.AddDays(1))
        {
            int ziSaptamana = MapZi(zi.DayOfWeek);
            if (!ZileSelectate.Contains(ziSaptamana))
                continue;

            var start = zi + OraStart;
            var end = zi + OraSfarsit;

            for (var t = start; t.AddMinutes(SlotMinutes) <= end; t = t.AddMinutes(SlotMinutes))
            {
                var slotStart = t;
                var slotEnd = t.AddMinutes(SlotMinutes);

                bool exista = await _context.DisponibilitatiAngajati.AnyAsync(d =>
                    d.AngajatId == AngajatId &&
                    d.Start == slotStart &&
                    d.End == slotEnd);

                if (!exista)
                {
                    _context.DisponibilitatiAngajati.Add(new DisponibilitateAngajat
                    {
                        AngajatId = AngajatId,
                        Start = slotStart,
                        End = slotEnd,
                        EsteRezervat = false
                    });
                    sloturiCreate++;
                }
            }
        }

        await _context.SaveChangesAsync();
        Message = $"Sloturi create: {sloturiCreate}";
        return Page();
    }

    IActionResult AfiseazaEroare(string mesaj)
    {
        Message = mesaj;
        return Page();
    }

    public string NumeZi(int i) => i switch
    {
        1 => "Luni",
        2 => "Marti",
        3 => "Miercuri",
        4 => "Joi",
        5 => "Vineri",
        6 => "Sambata",
        _ => "Duminica"
    };

    static int MapZi(DayOfWeek zi) => zi switch
    {
        DayOfWeek.Monday => 1,
        DayOfWeek.Tuesday => 2,
        DayOfWeek.Wednesday => 3,
        DayOfWeek.Thursday => 4,
        DayOfWeek.Friday => 5,
        DayOfWeek.Saturday => 6,
        _ => 7
    };
}
