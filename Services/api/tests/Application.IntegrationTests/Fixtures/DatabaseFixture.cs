using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using RedCross.Infrastructure;
using RedCross.Infrastructure.Data.Extensions;

namespace Application.IntegrationTests.Fixtures;

public class DatabaseFixture : WebApplicationFactory<Program>
{
    private const string ConnectionString =
        "Server=localhost;Database=TestVolunteerManagementDb;User Id=sa;Password=SwN12345678;Encrypt=False;TrustServerCertificate=True";

    private static readonly object _lock = new();
    private static bool _databaseInitialized;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        
        base.ConfigureWebHost(builder);
    }

    public DatabaseFixture()
    {
        lock (_lock)
        {
            if (!_databaseInitialized)
            {
                using (var context = CreateContext())
                {
                    context.Database.EnsureDeleted();
                    context.Database.EnsureCreated();
                    
                    foreach (var volunteer in context.Volunteers)
                        context.Volunteers.Remove(volunteer);
                    
                    context.Volunteers.AddRange(InitialData.Volunteers);
                    context.SaveChanges();
                }

                _databaseInitialized = true;
            }
        }
    }
    
    private ApplicationDbContext CreateContext()
        => new(
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseSqlServer(ConnectionString)
                .Options);
}