using projetTP.Repositories;
using Microsoft.AspNetCore.Identity;
using projetTP.Data;
using Microsoft.EntityFrameworkCore;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using projetTP.Models;
using projetTP.Services;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

Console.WriteLine("MONGO CONNEXION : " + builder.Configuration["MongoDbSettings:ConnectionString"]);

// 1. Lier la configuration
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 2. Enregistrer les services
// ATTENTION : J'ai changé AddSingleton par AddScoped pour ReviewService pour éviter la Captive Dependency
builder.Services.AddScoped<ReviewService>(); 
builder.Services.AddScoped<RentalService>();

// 3. Configuration des bases de données (MySQL)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    )
);

builder.Services.AddDbContext<RentalDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection2"),
        new MySqlServerVersion(new Version(8, 0, 0))
    ).LogTo(Console.WriteLine, LogLevel.Information)
);
builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = false;
    // Politique de mot de passe
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppIdentityDbContext>();

// 4. Enregistrement des Repositories et Services
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();

// builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<,>)); // Désactivé (Q1)

// 5. Configuration de MVC
builder.Services.AddControllersWithViews();

// 6. Configuration d'Identity
builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseMySql(builder.Configuration.GetConnectionString("IdentityConnection"),
    new MySqlServerVersion(new Version(8, 0, 0))));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
    options.SignIn.RequireConfirmedAccount = false)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddRazorPages(); // Nécessaire pour les pages Identity

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// ==========================================
// CORRECTION Q7 : L'ordre est important !
// ==========================================
app.UseAuthentication(); // <-- DOIT ÊTRE AVANT
app.UseAuthorization();  // <-- DOIT ÊTRE APRÈS

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();
app.MapControllers();
// Exécuter le Seed pour Identity
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        await DbSeeder.SeedRolesAndAdminAsync(services, app.Configuration);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Une erreur est survenue lors du seed de la base de données.");
    }
}
app.Run();