using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System.IO;
using Microting.EntityFrameworkCore.MySql.Infrastructure; // Nécessaire pour UseMySql

namespace projetTP.Data
{
    public class AppIdentityDbContextFactory : IDesignTimeDbContextFactory<AppIdentityDbContext>
    {
        public AppIdentityDbContext CreateDbContext(string[] args)
        {
            // 1. Lire le fichier appsettings.json
            IConfigurationRoot configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json")
                .Build();

            // 2. Récupérer la chaîne de connexion "IdentityConnection"
            var connectionString = configuration.GetConnectionString("IdentityConnection");

            // 3. Construire les options pour le DbContext
            var optionsBuilder = new DbContextOptionsBuilder<AppIdentityDbContext>();
            optionsBuilder.UseMySql(connectionString, new MySqlServerVersion(new Version(8, 0, 0)));

            // 4. Retourner une nouvelle instance du contexte
            return new AppIdentityDbContext(optionsBuilder.Options);
        }
    }
}