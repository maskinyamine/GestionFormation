using System.Security.Claims;
using GestionFormation.Repositories.Interfaces;
using GestionFormation.Repositories.Sql;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllersWithViews();

// Add configuration
builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

// Register repositories as scoped
builder.Services.AddScoped<IUtilisateurRepository, SqlUtilisateurRepository>();
builder.Services.AddScoped<IFormationRepository, SqlFormationRepository>();
builder.Services.AddScoped<IModuleRepository, SqlModuleRepository>();
builder.Services.AddScoped<ISeanceRepository, SqlSeanceRepository>();
builder.Services.AddScoped<IExamenRepository, SqlExamenRepository>();
builder.Services.AddScoped<INoteRepository, SqlNoteRepository>();
builder.Services.AddScoped<IAbsenceRepository, SqlAbsenceRepository>();
builder.Services.AddScoped<IInscriptionRepository, SqlInscriptionRepository>();

// Add Authentication
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(24);
        options.SlidingExpiration = true;
        options.Cookie.Name = "GestionFormationAuth";
        options.Cookie.HttpOnly = true;
    });

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireClaim(ClaimTypes.Role, "Admin"));
    options.AddPolicy("FormateurOnly", policy => policy.RequireClaim(ClaimTypes.Role, "Formateur"));
    options.AddPolicy("ApprenantOnly", policy => policy.RequireClaim(ClaimTypes.Role, "Apprenant"));
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();
