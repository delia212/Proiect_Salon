namespace Proiect_Salon.Mobile.Models;

public record RegisterRequest(string Email, string Password);
public record LoginRequest(string Email, string Password);

public record AuthResponse(string Token);
