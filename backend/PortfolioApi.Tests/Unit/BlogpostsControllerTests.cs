using Microsoft.AspNetCore.Mvc;
using PortfolioApi.Controllers;
using PortfolioApi.Dtos;
using PortfolioApi.Services;
using PortfolioApi.Tests.Helpers;

namespace PortfolioApi.Tests.Unit;

// Test of de controller de juiste HTTP-resultaten (200, 201, 204, 404) teruggeeft.
public class BlogpostsControllerTests : IDisposable
{
    private readonly TestDatabase _db = new();

    public void Dispose() => _db.Dispose();

    private BlogpostsController MaakController() => new(new BlogpostService(_db.MaakContext()));

    private static BlogpostCreateDto NieuwBlogpost() => new()
    {
        Titel = "Testblog", Inhoud = "Inhoud", Publicatiedatum = new DateTime(2026, 11, 1)
    };

    [Fact]
    public async Task GetAll_Geeft200MetLijst()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        var lijst = Assert.IsType<List<BlogpostDto>>(ok.Value);
        Assert.Equal(6, lijst.Count);
    }

    [Fact]
    public async Task GetById_BestaandId_Geeft200()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.GetById(1);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(resultaat.Result);
        Assert.Equal(1, Assert.IsType<BlogpostDto>(ok.Value).Id);
    }

    [Fact]
    public async Task GetById_OnbekendId_Geeft404()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(resultaat.Result);
    }

    [Fact]
    public async Task Create_Geeft201MetLocatie()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.Create(NieuwBlogpost());

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(resultaat.Result);
        Assert.Equal(nameof(BlogpostsController.GetById), created.ActionName);
        Assert.Equal("Testblog", Assert.IsType<BlogpostDto>(created.Value).Titel);
    }

    [Fact]
    public async Task Update_BestaandId_Geeft204()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.Update(1, NieuwBlogpost());

        // Assert
        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task Update_OnbekendId_Geeft404()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.Update(999, NieuwBlogpost());

        // Assert
        Assert.IsType<NotFoundResult>(resultaat);
    }

    [Fact]
    public async Task Delete_BestaandId_Geeft204()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(resultaat);
    }

    [Fact]
    public async Task Delete_OnbekendId_Geeft404()
    {
        // Arrange
        var controller = MaakController();

        // Act
        var resultaat = await controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(resultaat);
    }
}
