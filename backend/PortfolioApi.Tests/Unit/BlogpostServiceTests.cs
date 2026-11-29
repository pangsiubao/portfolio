using PortfolioApi.Dtos;
using PortfolioApi.Services;
using PortfolioApi.Tests.Helpers;

namespace PortfolioApi.Tests.Unit;

public class BlogpostServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private static BlogpostCreateDto NieuwBlogpost() => new()
    {
        Titel = "Testproject",
        Inhoud = "Inhoud van de test",
        Publicatiedatum = new DateTime(2026, 11, 1)
    };

    [Fact]
    public async Task GetAllAsync_GeeftAlleStartblogpostsTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var projecten = await service.GetAllAsync();

        // Assert
        Assert.Equal(6, projecten.Count);
    }

    [Fact]
    public async Task GetByIdAsync_BestaandId_GeeftBlogpostTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var project = await service.GetByIdAsync(2);

        // Assert
        Assert.NotNull(project);
        Assert.Equal("Python of C#?", project.Titel);
    }

    [Fact]
    public async Task GetByIdAsync_OnbekendId_GeeftNull()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var project = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(project);
    }

    [Fact]
    public async Task CreateAsync_SlaatBlogpostOpEnGeeftNieuwIdTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var resultaat = await service.CreateAsync(NieuwBlogpost());

        // Assert
        Assert.True(resultaat.Id > 0);
        using var controle = _db.MaakContext();
        Assert.Equal(7, controle.Blogposts.Count());
    }

    [Fact]
    public async Task UpdateAsync_BestaandId_PastBlogpostAan()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);
        var dto = NieuwBlogpost();
        dto.Titel = "Nieuwe titel";

        // Act
        var gelukt = await service.UpdateAsync(1, dto);

        // Assert
        Assert.True(gelukt);
        using var controle = _db.MaakContext();
        Assert.Equal("Nieuwe titel", controle.Blogposts.Find(1)!.Titel);
    }

    [Fact]
    public async Task UpdateAsync_OnbekendId_GeeftFalse()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var gelukt = await service.UpdateAsync(999, NieuwBlogpost());

        // Assert
        Assert.False(gelukt);
    }

    [Fact]
    public async Task DeleteAsync_BestaandId_VerwijdertBlogpost()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var gelukt = await service.DeleteAsync(1);

        // Assert
        Assert.True(gelukt);
        using var controle = _db.MaakContext();
        Assert.Null(controle.Blogposts.Find(1));
    }

    [Fact]
    public async Task DeleteAsync_OnbekendId_GeeftFalse()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new BlogpostService(context);

        // Act
        var gelukt = await service.DeleteAsync(999);

        // Assert
        Assert.False(gelukt);
    }
}
