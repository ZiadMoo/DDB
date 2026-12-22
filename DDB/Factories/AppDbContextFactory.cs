using DDB.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json;

namespace DDB.Factories;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        // Try to find appsettings.json
        var appSettingsPath = "appsettings.json";
        if (!File.Exists(appSettingsPath))
        {
            appSettingsPath = Path.Combine("DDB", "appsettings.json");
        }

        // Read connection string from appsettings.json
        var json = File.ReadAllText(appSettingsPath);
        using (var doc = JsonDocument.Parse(json))
        {
            var root = doc.RootElement;
            var connectionString = root
                .GetProperty("ConnectionStrings")
                .GetProperty("DefaultConnection")
                .GetString();

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException("Connection string 'DefaultConnection' not found or is empty.");
            }

            optionsBuilder.UseNpgsql(connectionString);
        }

        return new AppDbContext(optionsBuilder.Options);
    }
}
