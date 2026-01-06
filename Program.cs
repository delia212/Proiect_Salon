using System;
using System.Linq;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Proiect_Salon.Data;

var builder = WebApplication.CreateBuilder(args);

// 1) Contextul aplicației
builder.Services.AddDbContext<SalonContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SalonContext")));

// 2) Contextul Identity
builder.Services.AddDbContext<SalonIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SalonContext")));

// 3) Identity + Roles
builder.Services
    .AddDefaultIdentity<IdentityUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SalonIdentityContext>();

// ✅ Politici (Admin / Angajat / Client)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
    options.AddPolicy("EmployeeOrAdmin", p => p.RequireRole("Angajat", "Admin"));
    options.AddPolicy("ClientOrAdmin", p => p.RequireRole("Client", "Admin"));
    options.AddPolicy("Nobody", p => p.RequireAssertion(_ => false));
    options.AddPolicy("AnyAuth", p => p.RequireAuthenticatedUser());

});

// ✅ Reguli pe foldere + pagini
builder.Services.AddRazorPages(options =>
{
    // DOAR ADMIN
    options.Conventions.AuthorizeFolder("/Angajati", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Servicii", "AdminOnly");
    options.Conventions.AuthorizeFolder("/Categorii", "AdminOnly");

    // ANGAJAT + ADMIN
    options.Conventions.AuthorizeFolder("/DisponibilitatiAngajati", "EmployeeOrAdmin");
    options.Conventions.AuthorizeFolder("/GenereazaOrar", "EmployeeOrAdmin");

    // PROGRAMARI user autentificat
    options.Conventions.AuthorizeFolder("/Programari", "AnyAuth");


    //acces clienti create din register
    options.Conventions.AuthorizePage("/Clienti/Create", "Nobody");

    // REVIEWURI:
    // Index/Details rămân neprotejate (toată lumea poate vedea review-urile)
    // CRUD doar Client/Admin
    options.Conventions.AuthorizePage("/Reviewuri/Create", "ClientOrAdmin");
    options.Conventions.AuthorizePage("/Reviewuri/Edit", "AdminOnly");
    options.Conventions.AuthorizePage("/Reviewuri/Delete", "AdminOnly");

    //acces clienti
    options.Conventions.AuthorizePage("/Clienti/Index", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Details", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Edit", "EmployeeOrAdmin");
    options.Conventions.AuthorizePage("/Clienti/Delete", "AdminOnly");
    options.Conventions.AuthorizePage("/Clienti/Create", "Nobody");

});

var app = builder.Build();

// ✅ seed roluri + admin
await SeedRolesAndAdminAsync(app);

// Pipeline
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
