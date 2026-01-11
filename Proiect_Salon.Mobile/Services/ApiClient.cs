using System.Net.Http.Headers;
using System.Net.Http.Json;
using Proiect_Salon.Mobile.Models;

namespace Proiect_Salon.Mobile.Services;

public class ApiClient
{
    private const string TokenKey = "auth_token";
    private readonly HttpClient _http;

    public ApiClient(HttpClient http)
    {
        _http = http;

        // dacă nu e setat din MauiProgram, îl setăm aici (dublu-safe)
        if (_http.BaseAddress == null)
            _http.BaseAddress = new Uri(ApiConfig.BaseUrl);
    }

    // ---------------- TOKEN ----------------
    public Task<string?> GetTokenAsync()
        => SecureStorage.GetAsync(TokenKey);

    public async Task<bool> IsLoggedInAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrWhiteSpace(token);
    }

    public async Task SaveTokenAsync(string token)
    {
        await SecureStorage.SetAsync(TokenKey, token);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
    }

    public Task LogoutAsync()
    {
        SecureStorage.Remove(TokenKey);
        _http.DefaultRequestHeaders.Authorization = null;
        return Task.CompletedTask;
    }

    public async Task EnsureAuthHeaderAsync()
    {
        if (_http.DefaultRequestHeaders.Authorization is not null)
            return;

        var token = await GetTokenAsync();

        if (!string.IsNullOrWhiteSpace(token))
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        else
            _http.DefaultRequestHeaders.Authorization = null;
    }

    private static string BuildError(string prefix, HttpResponseMessage res, string body)
        => $"{prefix}: {(int)res.StatusCode} {res.ReasonPhrase}\n{body}";

    // ---------------- AUTH ----------------
    public async Task RegisterAsync(string email, string password)
    {
        // folosim exact aceleași DTO-uri ca în proiectul tău
        var res = await _http.PostAsJsonAsync("/api/Auth/register", new RegisterRequest(email, password));
        var body = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new Exception(BuildError("Register failed", res, body));
    }

    public async Task LoginAsync(string email, string password)
    {
        var res = await _http.PostAsJsonAsync("/api/Auth/login", new LoginRequest(email, password));
        var body = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new Exception(BuildError("Login failed", res, body));

        var data = await res.Content.ReadFromJsonAsync<AuthResponse>();

        if (data?.Token is null || string.IsNullOrWhiteSpace(data.Token))
            throw new Exception("Login failed: token lipsă în răspuns.");

        await SaveTokenAsync(data.Token);
    }

    // ---------------- ANGAJATI ----------------
    public async Task<List<AngajatDto>> GetAngajatiAsync()
    {
        return await _http.GetFromJsonAsync<List<AngajatDto>>("/api/Angajati")
               ?? new List<AngajatDto>();
    }

    // ---------------- SERVICII ----------------
    public async Task<List<ServiciuDto>> GetServiciiAsync()
    {
        return await _http.GetFromJsonAsync<List<ServiciuDto>>("/api/Servicii")
               ?? new List<ServiciuDto>();
    }

    // ---------------- DISPONIBILITATI ----------------
    public async Task<List<DisponibilitateDto>> GetDisponibilitatiAsync()
    {
        return await _http.GetFromJsonAsync<List<DisponibilitateDto>>("/api/DisponibilitatiAngajati")
               ?? new List<DisponibilitateDto>();
    }

    // ---------------- PROGRAMARI ----------------
    public async Task<List<ProgramareDto>> GetProgramariMeAsync()
    {
        await EnsureAuthHeaderAsync();

        return await _http.GetFromJsonAsync<List<ProgramareDto>>("/api/Programari/me")
               ?? new List<ProgramareDto>();
    }

    public async Task<ProgramareDto?> CreateProgramareAsync(CreateProgramareRequest req)
    {
        await EnsureAuthHeaderAsync();

        var res = await _http.PostAsJsonAsync("/api/Programari", req);
        if (!res.IsSuccessStatusCode) return null;

        return await res.Content.ReadFromJsonAsync<ProgramareDto>();
    }

    // ---------------- REVIEW ----------------
    public async Task<ReviewDto?> CreateReviewAsync(CreateReviewRequest req)
    {
        await EnsureAuthHeaderAsync();

        var res = await _http.PostAsJsonAsync("/api/Reviewuri", req);
        if (!res.IsSuccessStatusCode) return null;

        return await res.Content.ReadFromJsonAsync<ReviewDto>();
    }
}
