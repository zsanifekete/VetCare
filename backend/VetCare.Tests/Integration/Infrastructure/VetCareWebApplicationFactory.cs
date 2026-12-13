
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Configuration;
using VetCare.Infrastructure.Persistence;

namespace VetCare.Tests.Integration.Infrastructure;

public class VetCareWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connection;

    public VetCareWebApplicationFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        var testSettings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = "VetCareIntegrationTestKey12345678901234567890",
            ["Jwt:Issuer"] = "VetCare.Tests",
            ["Jwt:Audience"] = "VetCare.Tests",
            ["Jwt:ExpirationInMinutes"] = "60",

            ["Admin:Email"] = "admin@vetcare.test",
            ["Admin:Password"] = "TestAdmin123!",
            ["Admin:FirstName"] = "Test",
            ["Admin:LastName"] = "Administrator"
        };

        foreach (var setting in testSettings)
        {
            builder.UseSetting(setting.Key, setting.Value);
        }

        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(_connection));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing)
        {
            _connection.Dispose();
        }
    }
}
