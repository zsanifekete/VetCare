
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using VetCare.Infrastructure.Persistence;

namespace VetCare.Tests.Helpers;

public sealed class DatabaseFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    public ApplicationDbContext Context { get; }

    public DatabaseFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new ApplicationDbContext(options);

        Context.Database.EnsureCreated();
        PetTestData.SeedAsync(Context).GetAwaiter().GetResult();
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
