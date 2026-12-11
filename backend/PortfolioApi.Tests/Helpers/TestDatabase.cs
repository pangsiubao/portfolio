using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PortfolioApi.Data;

namespace PortfolioApi.Tests.Helpers;

// Maakt voor elke test een nieuwe, lege SQLite-database in het geheugen.
// Zo beïnvloeden tests elkaar niet en zijn ze herhaalbaar.
public sealed class TestDatabase : IDisposable
{
    private readonly SqliteConnection _connectie;

    public TestDatabase()
    {
        _connectie = new SqliteConnection("DataSource=:memory:");
        _connectie.Open(); // de database bestaat zolang deze connectie open is

        using var context = MaakContext();
        context.Database.EnsureCreated(); // tabellen + startdata (HasData)
    }

    public PortfolioDbContext MaakContext()
    {
        var options = new DbContextOptionsBuilder<PortfolioDbContext>()
            .UseSqlite(_connectie)
            .Options;
        return new PortfolioDbContext(options);
    }

    public void Dispose() => _connectie.Dispose();
}
