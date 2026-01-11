using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AngajatiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public AngajatiController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Angajat>>> GetAll()
        => await _db.Angajati.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Angajat>> GetById(int id)
    {
        var a = await _db.Angajati.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return a is null ? NotFound() : Ok(a);
    }
}
