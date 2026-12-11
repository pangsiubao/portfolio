using System.Net;
using System.Net.Http.Json;
using PortfolioApi.Auth;

namespace PortfolioApi.Tests.Integratie;

// Test via echte HTTP-verzoeken of 200/201/204, 401 en 403 kloppen.
public class AutorisatieTests : IClassFixture<PortfolioApiFactory>
{
    private readonly PortfolioApiFactory _factory;

    public AutorisatieTests(PortfolioApiFactory factory)
    {
        _factory = factory;
        _factory.MaakDatabase();
    }

    private static object NieuwProject() => new
    {
        titel = "Integratietest", beschrijving = "Test", categorie = "C#", datum = "2026-11-01"
    };

    private static object NieuweBlogpost() => new
    {
        titel = "Integratietest", inhoud = "Test", publicatiedatum = "2026-11-01"
    };

    [Theory]
    [InlineData("/api/projects")]
    [InlineData("/api/blogposts")]
    public async Task Get_ZonderInloggen_Geeft200(string url)
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.GetAsync(url);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Post_ZonderInloggen_Geeft401()
    {
        // Arrange
        var client = _factory.CreateClient();

        // Act
        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("PUT", "/api/projects/1")]
    [InlineData("DELETE", "/api/projects/1")]
    [InlineData("POST", "/api/blogposts")]
    [InlineData("PUT", "/api/blogposts/1")]
    [InlineData("DELETE", "/api/blogposts/1")]
    public async Task Schrijven_ZonderInloggen_Geeft401(string methode, string url)
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new HttpRequestMessage(new HttpMethod(methode), url)
        {
            Content = JsonContent.Create(url.Contains("projects") ? NieuwProject() : NieuweBlogpost())
        };

        // Act
        var response = await client.SendAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Post_AlsGast_Geeft403()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync(); // alleen rol Gast

        // Act
        var response = await client.PostAsJsonAsync("/api/projects", NieuwProject());

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Delete_AlsGast_Geeft403()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync();

        // Act
        var response = await client.DeleteAsync("/api/blogposts/1");

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData(Rollen.Editor)]
    [InlineData(Rollen.Admin)]
    public async Task Post_AlsEditorOfAdmin_Geeft201(string rol)
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync(rol);

        // Act
        var response = await client.PostAsJsonAsync("/api/blogposts", NieuweBlogpost());

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task PutEnDelete_AlsEditor_Geeft204()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync(Rollen.Editor);
        var aangemaakt = await client.PostAsJsonAsync("/api/projects", NieuwProject());
        var locatie = aangemaakt.Headers.Location!;

        // Act
        var put = await client.PutAsJsonAsync(locatie, NieuwProject());
        var delete = await client.DeleteAsync(locatie);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, put.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
    }

    [Fact]
    public async Task Post_AlsEditorMetOngeldigeData_Geeft400()
    {
        // Arrange
        var client = await _factory.MaakIngelogdeClientAsync(Rollen.Editor);
        var zonderTitel = new { beschrijving = "Test", categorie = "C#" };

        // Act
        var response = await client.PostAsJsonAsync("/api/projects", zonderTitel);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
