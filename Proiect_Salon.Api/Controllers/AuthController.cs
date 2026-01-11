using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Proiect_Salon.Data.Data;
using Proiect_Salon.Data.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Proiect_Salon.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly ApplicationDbContext _db;
    private readonly IConfiguration _cfg;

    public AuthController(UserManager<IdentityUser> userManager, ApplicationDbContext db, IConfiguration cfg)
    {
        _userManager = userManager;
        _db = db;
        _cfg = cfg;
    }

    public record RegisterRequest(string Email, string Password, string Nume, string Prenume, string Telefon);
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string Token);

    [HttpPost("register")]
    public async Task<ActionResult> Register(RegisterRequest req)
    {
        var user = new IdentityUser { UserName = req.Email, Email = req.Email, EmailConfirmed = true };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded) return BadRequest(result.Errors.Select(e => e.Description));

        
        await _userManager.AddToRoleAsync(user, "Client");

        
        _db.Clienti.Add(new Client
        {
            IdentityUserId = user.Id,
            Nume = req.Nume,
            Prenume = req.Prenume,
            Telefon = req.Telefon
        });

        await _db.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponse>> Login(LoginRequest req)
    {
        var user = await _userManager.FindByEmailAsync(req.Email);
        if (user == null) return Unauthorized("Email sau parola greșite");

        var ok = await _userManager.CheckPasswordAsync(user, req.Password);
        if (!ok) return Unauthorized("Email sau parola greșite");

        var token = CreateJwt(user);
        return Ok(new AuthResponse(token));
    }

    private string CreateJwt(IdentityUser user)
    {
        var jwt = _cfg.GetSection("Jwt");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!));

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
        };

        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddMinutes(int.Parse(jwt["ExpireMinutes"]!));

        var token = new JwtSecurityToken(
            issuer: jwt["Issuer"],
            audience: jwt["Audience"],
            claims: claims,
            expires: expires,
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
