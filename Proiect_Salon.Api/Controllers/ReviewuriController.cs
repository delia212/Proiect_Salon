using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

public record CreateReviewRequest(int ProgramareId, int Rating, string? Comentariu);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReviewuriController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ReviewuriController(ApplicationDbContext db) => _db = db;

    private async Task<Client?> GetCurrentClient()
    {
        var userId =
            User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId)) return null;

        return await _db.Clienti.FirstOrDefaultAsync(c => c.IdentityUserId == userId);
    }

    
    // GET /api/Reviewuri/me
    [HttpGet("me")]
    public async Task<ActionResult<List<Review>>> GetMine()
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        var items = await _db.Reviewuri
            .AsNoTracking()
            .Where(r => r.Programare != null && r.Programare.ClientId == client.Id)
            .OrderByDescending(r => r.Id)
            .ToListAsync();

        return Ok(items);
    }

    // POST /api/Reviewuri
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReviewRequest req)
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        
        if (req.Rating < 1 || req.Rating > 5)
            return BadRequest("Rating-ul trebuie sa fie intre 1 si 5.");

        
        var prog = await _db.Programari
            .Include(p => p.Review)
            .FirstOrDefaultAsync(p => p.Id == req.ProgramareId && p.ClientId == client.Id);

        if (prog is null)
            return NotFound("Programarea nu exista sau nu iti apartine.");

        if (prog.Status != StatusProgramare.Finalizata)
            return BadRequest("Poti lasa review doar dupa finalizarea programarii.");

        if (prog.Review is not null)
            return BadRequest("Ai dat deja review pentru aceasta programare.");

        var review = new Review
        {
            ProgramareId = prog.Id,
            Rating = req.Rating,
            Comentariu = req.Comentariu
        };

        _db.Reviewuri.Add(review);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            
            return BadRequest("Ai dat deja review pentru aceasta programare.");
        }

        return Ok(review);
    }
}
