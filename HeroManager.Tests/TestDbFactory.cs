using HeroManager.Infrastructure.Data;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace HeroManager.Tests;

public sealed class TestDbFactory : IDisposable
{
    private readonly SqliteConnection _conn;
    public readonly AppDbContext Db;

    public TestDbFactory()
    {
        _conn = new SqliteConnection("DataSource=:memory:");
        _conn.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_conn)
            .EnableSensitiveDataLogging()
            .Options;

        Db = new AppDbContext(options);
        Db.Database.EnsureCreated(); // cria schema + seed
    }

    public void Dispose()
    {
        Db.Dispose();
        _conn.Close();
        _conn.Dispose();
    }
}
