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

// ==========================================
// 1. CONFIGURATION DES BASES DE DONNÉES (TOUJOURS EN PREMIER)
// ==========================================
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

builder.Services.AddDbContext<AppIdentityDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("IdentityConnection"),
        new MySqlServerVersion(new Version(8, 0, 0))
    ));

// ==========================================
// 2. CONFIGURATION D'IDENTITY (UNE SEULE FOIS, APRÈS LE DbContext)
// ==========================================
builder.Services.AddDefaultIdentity<ApplicationUser>(options => 
{
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppIdentityDbContext>();

builder.Services.AddRazorPages(); 

// ==========================================
// 3. SERVICES ET REPOSITORIES
// ==========================================
builder.Services.Configure<MongoDbSettings>(builder.Configuration.GetSection("MongoDbSettings"));

builder.Services.AddScoped<ReviewService>(); 
builder.Services.AddScoped<IMovieRepository, MovieRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IRentalRepository, RentalRepository>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IRentalService, RentalService>();

// ==========================================
// 4. CONFIGURATION MVC
// ==========================================
builder.Services.AddControllersWithViews();

var app = builder.Build();

// ==========================================
// 5. PIPELINE HTTP (MIDDLEWARES)
// ==========================================
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

// L'ordre est crucial (Q7) : Authentification PUIS Autorisation
app.UseAuthentication(); 
app.UseAuthorization();  

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages();
app.MapControllers();

// ==========================================
// 6. SEED DE LA BASE DE DONNÉES
// ==========================================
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
public partial class Program { }