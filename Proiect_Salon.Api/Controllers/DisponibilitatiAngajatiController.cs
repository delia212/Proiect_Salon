using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DisponibilitatiAngajatiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public DisponibilitatiAngajatiController(ApplicationDbContext db) => _db = db;

    
    [HttpGet]
    public async Task<ActionResult<List<DisponibilitateAngajat>>> Get(
        [FromQuery] int angajatId,
        [FromQuery] DateTime? date)
    {
        var q = _db.DisponibilitatiAngajati
            .AsNoTracking()
            .Where(d => d.AngajatId == angajatId && !d.EsteRezervat);

        if (date.HasValue)
        {
            var dayStart = date.Value.Date;
            var dayEnd = dayStart.AddDays(1);
            q = q.Where(d => d.Start >= dayStart && d.Start < dayEnd);
        }

        return await q.OrderBy(d => d.Start).ToListAsync();
    }
}
