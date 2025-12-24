using Microsoft.Extensions.DependencyInjection;

namespace RedCross.Infrastructure.Data.Extensions;

public static class DatabaseExtensions
{
    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        
        context.Database.MigrateAsync().GetAwaiter().GetResult();
        
        await SeedAsync(context);
    }

    private static async Task SeedAsync(ApplicationDbContext context)
    {
        await SeedVolunteerAsync(context);
    }

    private static async Task SeedVolunteerAsync(ApplicationDbContext context)
    {
        if (!await context.Volunteers.AnyAsync())
        {
            await context.Volunteers.AddRangeAsync(InitialData.Volunteers);
            await context.SaveChangesAsync();
        }
    }
}