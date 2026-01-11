using System;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using Proiect_Salon.Data.Data;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));


builder.Services
    .AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("EmployeeOrAdmin", p => p.RequireRole("Angajat", "Admin"));
    options.AddPolicy("ClientOrAdmin", p => p.RequireRole("Client", "Admin"));
    options.AddPolicy("Nobody", p => p.RequireAssertion(_ => false));
    options.AddPolicy("AnyAuth", p => p.RequireAuthenticatedUser());
});

//  Razor Pages + reguli acces
builder.Services.AddRazorPages(options =>
{
    options.Conventions.AuthorizeFolder("/Angajati", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Servicii", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Categorii", "AdminOnly");

    options.Conventions.AuthorizeFolder("/DisponibilitatiAngajati", "EmployeeOrAdmin");
    options.Conventions.AuthorizeFolder("/GenereazaOrar", "EmployeeOrAdmin");

    options.Conventions.AuthorizeFolder("/Programari", "AnyAuth");

    options.Conventions.AuthorizePage("/Clienti/Create", "Nobody");

    options.Conventions.AuthorizePage("/Reviewuri/Create", "ClientOrAdmin");
    options.Conventions.AuthorizePage("/Reviewuri/Edit", "AdminOnly");
    options.Conventions.AuthorizePage("/Reviewuri/Delete", "AdminOnly");

    options.Conventions.AuthorizePage("/Clienti/Index", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Details", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Edit", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Delete", "AdminOnly");
    options.Conventions.AuthorizePage("/Clienti/Create", "Nobody");
});

var app = builder.Build();


await SeedRolesAndAdminAsync(app);


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();
app.Run();

static async Task SeedRolesAndAdminAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

    string[] roles = { "Admin", "Angajat", "Client" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            var roleRes = await roleManager.CreateAsync(new IdentityRole(role));
            if (!roleRes.Succeeded)
                throw new Exception("Eroare creare rol: " + string.Join("; ", roleRes.Errors.Select(e => e.Description)));
        }
    }

    const string adminEmail = "admin@salon.ro";
    const string adminPassword = "Admin123!";

    var admin = await userManager.FindByEmailAsync(adminEmail);

    if (admin == null)
    {
        admin = new IdentityUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var createRes = await userManager.CreateAsync(admin, adminPassword);
        if (!createRes.Succeeded)
            throw new Exception("Eroare creare admin: " + string.Join("; ", createRes.Errors.Select(e => e.Description)));
    }

    if (!await userManager.IsInRoleAsync(admin, "Admin"))
    {
        var addRoleRes = await userManager.AddToRoleAsync(admin, "Admin");
        if (!addRoleRes.Succeeded)
            throw new Exception("Eroare asignare rol Admin: " + string.Join("; ", addRoleRes.Errors.Select(e => e.Description)));
    }
}
