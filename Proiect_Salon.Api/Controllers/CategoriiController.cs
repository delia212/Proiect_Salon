using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriiController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public CategoriiController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Categorie>>> GetAll()
        => await _db.Categorii.AsNoTracking().ToListAsync();
}
