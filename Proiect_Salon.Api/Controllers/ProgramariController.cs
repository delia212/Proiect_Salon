using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;

namespace Proiect_Salon.Api.Controllers;

public record CreateProgramareRequest(
    int AngajatId,
    int ServiciuId,
    int DisponibilitateAngajatId
);

public record UpdateProgramareRequest(
    int? ServiciuId,
    int? DisponibilitateAngajatId,
    StatusProgramare? Status 
);

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProgramariController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ProgramariController(ApplicationDbContext db) => _db = db;

    private static bool EsteEditabila(StatusProgramare status)
        => status == StatusProgramare.Noua || status == StatusProgramare.Confirmata;

    private async Task<Client?> GetCurrentClient()
    {
        var userId =
            User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (string.IsNullOrWhiteSpace(userId)) return null;

        return await _db.Clienti.FirstOrDefaultAsync(c => c.IdentityUserId == userId);
    }

    // GET /api/Programari/me
    [HttpGet("me")]
    public async Task<ActionResult<List<Programare>>> GetMine()
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        var items = await _db.Programari
            .AsNoTracking()
            .Where(p => p.ClientId == client.Id)
            .OrderByDescending(p => p.DataOra)
            .ToListAsync();

        return Ok(items);
    }

    // GET /api/Programari/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Programare>> GetById(int id)
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        var item = await _db.Programari
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == client.Id);

        return item is null ? NotFound("Programarea nu exista.") : Ok(item);
    }

    // POST /api/Programari
    [HttpPost]
    public async Task<ActionResult<Programare>> Create([FromBody] CreateProgramareRequest req)
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        
        var slot = await _db.DisponibilitatiAngajati
            .FirstOrDefaultAsync(d => d.Id == req.DisponibilitateAngajatId);

        if (slot is null) return NotFound("Slotul nu exista.");
        if (slot.EsteRezervat) return BadRequest("Slotul este deja rezervat.");
        if (slot.AngajatId != req.AngajatId) return BadRequest("Slotul nu apartine angajatului ales.");

       
        if (!await _db.Angajati.AnyAsync(a => a.Id == req.AngajatId))
            return NotFound("Angajatul nu exista.");

        if (!await _db.Servicii.AnyAsync(s => s.Id == req.ServiciuId))
            return NotFound("Serviciul nu exista.");

        // creeaza programarea
        var programare = new Programare
        {
            ClientId = client.Id,
            AngajatId = req.AngajatId,
            ServiciuId = req.ServiciuId,
            DisponibilitateAngajatId = req.DisponibilitateAngajatId,
            DataOra = slot.Start,
            Status = StatusProgramare.Noua
        };

        _db.Programari.Add(programare);

        // marcheaza slot rezervat
        slot.EsteRezervat = true;

        await _db.SaveChangesAsync();
        return Ok(programare);
    }

    // PUT /api/Programari/{id}
    [HttpPut("{id:int}")]
    public async Task<ActionResult<Programare>> Update(int id, [FromBody] UpdateProgramareRequest req)
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        var programare = await _db.Programari
            .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == client.Id);

        if (programare is null) return NotFound("Programarea nu exista.");

        if (!EsteEditabila(programare.Status))
            return BadRequest("Programarea nu mai poate fi editata (este anulata sau finalizata).");

        // update serviciu 
        if (req.ServiciuId.HasValue && req.ServiciuId.Value != programare.ServiciuId)
        {
            if (!await _db.Servicii.AnyAsync(s => s.Id == req.ServiciuId.Value))
                return NotFound("Serviciul nu exista.");

            programare.ServiciuId = req.ServiciuId.Value;
        }

        // update slot  - elibereaza vechi, rezerva nou
        if (req.DisponibilitateAngajatId.HasValue &&
            req.DisponibilitateAngajatId.Value != programare.DisponibilitateAngajatId)
        {
            var slotNou = await _db.DisponibilitatiAngajati
                .FirstOrDefaultAsync(d => d.Id == req.DisponibilitateAngajatId.Value);

            if (slotNou is null) return NotFound("Slotul nou nu exista.");
            if (slotNou.EsteRezervat) return BadRequest("Slotul nou este deja rezervat.");

            // slot nou trebuie sa fie pentru acelasi angajat ca programarea
            if (slotNou.AngajatId != programare.AngajatId)
                return BadRequest("Slotul nou nu apartine aceluiasi angajat.");

            // elibereaza slot vechi (daca exista)
            if (programare.DisponibilitateAngajatId.HasValue)
            {
                var slotVechi = await _db.DisponibilitatiAngajati
                    .FirstOrDefaultAsync(d => d.Id == programare.DisponibilitateAngajatId.Value);

                if (slotVechi is not null)
                    slotVechi.EsteRezervat = false;
            }

            // rezerva slot nou
            programare.DisponibilitateAngajatId = slotNou.Id;
            programare.DataOra = slotNou.Start;
            slotNou.EsteRezervat = true;
        }

        
        if (req.Status.HasValue)
        {
            if (req.Status.Value != StatusProgramare.Anulata)
                return BadRequest("Din aplicatia client poti seta doar statusul Anulata.");

            // elibereaza slotul (daca exista)
            if (programare.DisponibilitateAngajatId.HasValue)
            {
                var slot = await _db.DisponibilitatiAngajati
                    .FirstOrDefaultAsync(d => d.Id == programare.DisponibilitateAngajatId.Value);

                if (slot is not null)
                    slot.EsteRezervat = false;
            }

            programare.Status = StatusProgramare.Anulata;
        }

        await _db.SaveChangesAsync();
        return Ok(programare);
    }

    // DELETE /api/Programari/{id} 
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = await GetCurrentClient();
        if (client is null) return Unauthorized("Client-ul curent nu a fost gasit.");

        var programare = await _db.Programari
            .FirstOrDefaultAsync(p => p.Id == id && p.ClientId == client.Id);

        if (programare is null) return NotFound("Programarea nu exista.");

        if (!EsteEditabila(programare.Status))
            return BadRequest("Programarea nu mai poate fi stearsa (este anulata sau finalizata).");

        // elibereaza slotul (daca exista)
        if (programare.DisponibilitateAngajatId.HasValue)
        {
            var slot = await _db.DisponibilitatiAngajati
                .FirstOrDefaultAsync(d => d.Id == programare.DisponibilitateAngajatId.Value);

            if (slot is not null)
                slot.EsteRezervat = false;
        }

        _db.Programari.Remove(programare);
        await _db.SaveChangesAsync();

        return NoContent();
    }
}
