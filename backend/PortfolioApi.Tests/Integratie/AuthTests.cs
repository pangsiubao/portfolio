using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using PortfolioApi.Auth;
using PortfolioApi.Dtos;

namespace PortfolioApi.Tests.Integratie;

public class AuthTests : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory _factory;

    public AuthTests(PortfolioApiFactory factory)
    {
        _factory = factory;
        _factory.MaakDatabase();
    }

    private HttpClient NieuweClient() => _factory.MaakBrowserClient();

    [Fact]
    public async Task Register_NieuweGebruiker_KrijgtRolGast()
    {
        // Arrange
        var client = NieuweClient();
        var gegevens = new { email = "nieuw@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", gegevens);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var gebruiker = await response.Content.ReadFromJsonAsync<GebruikerDto>();
        Assert.Equal(new List<string> { Rollen.Gast }, gebruiker!.Rollen);
    }

    [Fact]
    public async Task Register_TeZwakWachtwoord_Geeft400()
    {
        // Arrange
        var client = NieuweClient();
        var gegevens = new { email = "zwak@test.nl", wachtwoord = "abcdefgh" };

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/register", gegevens);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Login_FoutWachtwoord_Geeft401()
    {
        // Arrange
        var client = NieuweClient();
        await client.PostAsJsonAsync("/api/auth/register", new { email = "fout@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord });

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "fout@test.nl", wachtwoord = "Verkeerd1!" });

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_GoedWachtwoord_ZetCookie()
    {
        // Arrange
        var client = NieuweClient();
        await client.PostAsJsonAsync("/api/auth/register", new { email = "goed@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord });

        // Act
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email = "goed@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord });

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains(response.Headers.GetValues("Set-Cookie"), c => c.StartsWith("PortfolioAuth="));
    }

    [Fact]
    public async Task Me_NaInloggen_GeeftRollenUitCookie()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync(Rollen.Editor);

        // Act
        var gebruiker = await client.GetFromJsonAsync<GebruikerDto>("/api/auth/me");

        // Assert
        Assert.Contains(Rollen.Editor, gebruiker!.Rollen);
    }

    [Fact]
    public async Task Logout_DaarnaGeeftMe401()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync();

        // Act
        var logout = await client.PostAsync("/api/auth/logout", null);
        var me = await client.GetAsync("/api/auth/me");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, me.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderCsrfToken_Geeft400_MetToken201()
    {
        // Arrange: een gewone client (wél cookies, géén automatische CsrfHandler)
        var client = _factory.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });
        var gegevens = new { email = "csrf@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord };

        async Task<HttpResponseMessage> PostMetToken(string url, object inhoud)
        {
            var csrf = await client.GetFromJsonAsync<CsrfTokenDto>("/api/auth/csrf");
            var verzoek = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(inhoud) };
            verzoek.Headers.Add("X-CSRF-TOKEN", csrf!.Token);
            return await client.SendAsync(verzoek);
        }

        (await PostMetToken("/api/auth/register", gegevens)).EnsureSuccessStatusCode();
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var gebruiker = await userManager.FindByEmailAsync(gegevens.email);
            await userManager.AddToRoleAsync(gebruiker!, Rollen.Editor);
        }
        (await PostMetToken("/api/auth/login", gegevens)).EnsureSuccessStatusCode();
        var blog = new { titel = "CSRF", inhoud = "Test", publicatiedatum = "2026-11-01" };

        // Act: ingelogd als Editor, één keer zonder en één keer met token
        var zonderToken = await client.PostAsJsonAsync("/api/blogposts", blog);
        var metToken = await PostMetToken("/api/blogposts", blog);

        // Assert: alleen het ontbrekende token maakt het verschil
        Assert.Equal(HttpStatusCode.BadRequest, zonderToken.StatusCode);
        Assert.Equal(HttpStatusCode.Created, metToken.StatusCode);
    }

    [Fact]
    public async Task RolWijziging_WerktPasNaOpnieuwInloggen()
    {
        // Arrange: ingelogd als Gast, daarna wordt de gebruiker Editor gemaakt
        var client = NieuweClient();
        var gegevens = new { email = "promotie@test.nl", wachtwoord = PortfolioApiFactory.TestWachtwoord };
        await client.PostAsJsonAsync("/api/auth/register", gegevens);
        await client.PostAsJsonAsync("/api/auth/login", gegevens);
        using (var scope = _factory.Services.CreateScope())
        {
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var gebruiker = await userManager.FindByEmailAsync(gegevens.email);
            await userManager.AddToRoleAsync(gebruiker!, Rollen.Editor);
        }
        var blog = new { titel = "Promotie", inhoud = "Test", publicatiedatum = "2026-11-01" };

        // Act
        var voorOpnieuwInloggen = await client.PostAsJsonAsync("/api/blogposts", blog);
        await client.PostAsJsonAsync("/api/auth/login", gegevens);
        var naOpnieuwInloggen = await client.PostAsJsonAsync("/api/blogposts", blog);

        // Assert: de oude cookie bevat de rol Editor nog niet
        Assert.Equal(HttpStatusCode.Forbidden, voorOpnieuwInloggen.StatusCode);
        Assert.Equal(HttpStatusCode.Created, naOpnieuwInloggen.StatusCode);
    }
}
