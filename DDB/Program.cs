using Microsoft.EntityFrameworkCore;
using DDB.Persistence;
using DDB.Repositories;
using DDB.Repositories.Interfaces;
using DDB.Services;
using DDB.Services.Interfaces;
using DDB.Setup;

namespace DDB
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            builder.Services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    builder.Configuration.GetConnectionString("DefaultConnection"),
                    npgsqlOptions => 
                    {
                        // CockroachDB compatibility settings
                        npgsqlOptions.SetPostgresVersion(15, 0);
                    }
                )
            );

            builder.Services.AddScoped<IUserRepository, UserRepository>();
            builder.Services.AddScoped<IEventRepository, EventRepository>();
            builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
            builder.Services.AddScoped<ITicketInventoryRepository, TicketInventoryRepository>();
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddScoped<IEventService, EventService>();
            builder.Services.AddScoped<IReservationService, ReservationService>();
            builder.Services.AddScoped<ITicketInventoryService, TicketInventoryService>();
            var app = builder.Build();

            // Apply migrations to CockroachDB without table locking issues
            ApplyDatabaseMigrations(app);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }

        private static void ApplyDatabaseMigrations(WebApplication app)
        {
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    Console.WriteLine("\n🔄 Applying database migrations to CockroachDB...");

                    // Apply migrations without table locking (CockroachDB compatible)
                    MigrationHelper.ApplyMigrationsWithoutLocking(dbContext);

                    Console.WriteLine("✅ Database migrations completed successfully!\n");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n❌ Migration failed: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}\n");
                    throw;
                }
            }
        }
    }
}
