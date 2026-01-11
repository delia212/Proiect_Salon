using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServiciiController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public ServiciiController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Serviciu>>> GetAll()
        => await _db.Servicii.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Serviciu>> GetById(int id)
    {
        var item = await _db.Servicii.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return item is null ? NotFound() : Ok(item);
    }
}
