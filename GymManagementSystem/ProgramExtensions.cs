using GymManagementSystem.Contexts;
using GymManagementSystem.DataSeeding;
using Microsoft.EntityFrameworkCore;


namespace GymManagementSystem
{
    public static  class ProgramExtensions
    {
        public static async Task MigrateAndSeedingDatabaseAsync(this WebApplication app)
        {

            using var scope = app.Services.CreateScope();
            var dbcontext = scope.ServiceProvider.GetRequiredService<GymDbContext>();
            var Logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            var path = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "Files");

            var PendingMigrations = await dbcontext.Database.GetPendingMigrationsAsync();

            if (PendingMigrations.Any())
            {
                await dbcontext.Database.MigrateAsync();
                Logger.LogInformation($"Apply {PendingMigrations.Count()} Pending Migrations");
            }

            await GymDataSeeding.SeedAsync(dbcontext, path, Logger);
        }
    }
}