using Microsoft.EntityFrameworkCore;
using Microting.EntityFrameworkCore.MySql.Infrastructure;
using projetTP.Models;
using projetTP.Services;
var builder = WebApplication.CreateBuilder(args);
Console.WriteLine("MONGO CONNEXION : " + builder.Configuration["MongoDbSettings:ConnectionString"]);
// 1. Lier la configuration
builder.Services.Configure<MongoDbSettings>(
    builder.Configuration.GetSection("MongoDbSettings"));

// 2. Enregistrer le service (Singleton est recommandé pour MongoClient)
builder.Services.AddSingleton<ReviewService>();

builder.Services.AddScoped<RentalService>();

// 1. Configuration de la base de données pour MySQL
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

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
    
app.MapControllers();

app.Run();