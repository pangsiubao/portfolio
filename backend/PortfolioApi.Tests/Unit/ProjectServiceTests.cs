using PortfolioApi.Dtos;
using PortfolioApi.Services;
using PortfolioApi.Tests.Helpers;

namespace PortfolioApi.Tests.Unit;

public class ProjectServiceTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private static ProjectCreateDto NieuwProject() => new()
    {
        Titel = "Testproject",
        Beschrijving = "Beschrijving",
        Categorie = "C#",
        GitHubUrl = "https://github.com/test/test",
        Datum = new DateTime(2026, 11, 1)
    };

    [Fact]
    public async Task GetAllAsync_GeeftAlleStartprojectenTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var projecten = await service.GetAllAsync();

        // Assert
        Assert.Equal(5, projecten.Count);
    }

    [Fact]
    public async Task GetByIdAsync_BestaandId_GeeftProjectTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var project = await service.GetByIdAsync(2);

        // Assert
        Assert.NotNull(project);
        Assert.Equal("Portfolio Website", project.Titel);
    }

    [Fact]
    public async Task GetByIdAsync_OnbekendId_GeeftNull()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var project = await service.GetByIdAsync(999);

        // Assert
        Assert.Null(project);
    }

    [Fact]
    public async Task CreateAsync_SlaatProjectOpEnGeeftNieuwIdTerug()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var resultaat = await service.CreateAsync(NieuwProject());

        // Assert
        Assert.True(resultaat.Id > 0);
        using var controle = _db.MaakContext();
        Assert.Equal(6, controle.Projects.Count());
    }

    [Fact]
    public async Task UpdateAsync_BestaandId_PastProjectAan()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);
        var dto = NieuwProject();
        dto.Titel = "Nieuwe titel";

        // Act
        var gelukt = await service.UpdateAsync(1, dto);

        // Assert
        Assert.True(gelukt);
        using var controle = _db.MaakContext();
        Assert.Equal("Nieuwe titel", controle.Projects.Find(1)!.Titel);
    }

    [Fact]
    public async Task UpdateAsync_OnbekendId_GeeftFalse()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var gelukt = await service.UpdateAsync(999, NieuwProject());

        // Assert
        Assert.False(gelukt);
    }

    [Fact]
    public async Task DeleteAsync_BestaandId_VerwijdertProject()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var gelukt = await service.DeleteAsync(1);

        // Assert
        Assert.True(gelukt);
        using var controle = _db.MaakContext();
        Assert.Null(controle.Projects.Find(1));
    }

    [Fact]
    public async Task DeleteAsync_OnbekendId_GeeftFalse()
    {
        // Arrange
        using var context = _db.MaakContext();
        var service = new ProjectService(context);

        // Act
        var gelukt = await service.DeleteAsync(999);

        // Assert
        Assert.False(gelukt);
    }
}
