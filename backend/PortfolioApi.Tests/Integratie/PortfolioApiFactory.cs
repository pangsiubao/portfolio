using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PortfolioApi.Data;
using Microsoft.AspNetCore.Mvc.Testing.Handlers;
using PortfolioApi.Tests.Helpers;

namespace PortfolioApi.Tests.Integratie;

// Start de echte API in het geheugen, maar met SQLite in plaats van SQL Server.
public class PortfolioApiFactory : WebApplicationFactory<Program>
{
    private readonly SqliteConnection _connectie = new("DataSource=:memory:");

    // Elke testrun een willekeurig wachtwoord: zo staat er geen wachtwoord in de repository.
    public static readonly string TestWachtwoord = $"Tst!{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connectie.Open();

        builder.ConfigureServices(services =>
        {
            // De SQL Server-registratie uit Program.cs weghalen...
            services.RemoveAll<DbContextOptions<PortfolioDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<PortfolioDbContext>>();
            // ...en vervangen door SQLite in het geheugen.
            services.AddDbContext<PortfolioDbContext>(options => options.UseSqlite(_connectie));
        });
    }

    // Maakt de database aan voordat de eerste test draait.
    public void MaakDatabase()
    {
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<PortfolioDbContext>().Database.EnsureCreated();
    }

    // Een client zoals de browser: bewaart cookies en stuurt bij schrijfverzoeken een CSRF-token mee.
    // Volgorde: eerst CsrfHandler, dan de cookie-handler, zodat ook het token-verzoek de cookies meekrijgt.
    public HttpClient MaakBrowserClient() =>
        CreateDefaultClient(new Uri("https://localhost"), new CsrfHandler(), new CookieContainerHandler());

    // Registreert een gebruiker, geeft (optioneel) een extra rol en logt in.
    // De HttpClient bewaart de cookie en stuurt die bij volgende verzoeken mee.
    public async Task<HttpClient> MaakIngelogdeClientAsync(string? rol = null)
    {
        var client = MaakBrowserClient();
        var email = $"{Guid.NewGuid()}@test.nl";
        var wachtwoord = TestWachtwoord;

        var registratie = await client.PostAsJsonAsync("/api/auth/register", new { email, wachtwoord });
        registratie.EnsureSuccessStatusCode();

        if (rol is not null)
        {
            // Zelfde effect als het lokale SQL-script: rol handmatig toekennen.
            using var scope = Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var gebruiker = await userManager.FindByEmailAsync(email);
            await userManager.AddToRoleAsync(gebruiker!, rol);
        }

        var login = await client.PostAsJsonAsync("/api/auth/login", new { email, wachtwoord });
        login.EnsureSuccessStatusCode();
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        _connectie.Dispose();
    }
}
