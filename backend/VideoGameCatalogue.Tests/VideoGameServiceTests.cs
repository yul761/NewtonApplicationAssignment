using Microsoft.EntityFrameworkCore;
using VideoGameCatalogue.Api.Data;
using VideoGameCatalogue.Api.Dtos;
using VideoGameCatalogue.Api.Entities;
using VideoGameCatalogue.Api.Exceptions;
using VideoGameCatalogue.Api.Models;
using VideoGameCatalogue.Api.Repositories;
using VideoGameCatalogue.Api.Services;
using Xunit;

namespace VideoGameCatalogue.Tests;

public class VideoGameServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsSeededItems_WhenPresent()
    {
        await using var context = CreateContext();
        context.VideoGames.AddRange(
            new VideoGame { Title = "Game A", Genre = "Action", ReleaseDate = new DateTime(2020, 1, 1), Price = 10m, Publisher = "Pub A" },
            new VideoGame { Title = "Game B", Genre = "RPG", ReleaseDate = new DateTime(2021, 1, 1), Price = 20m, Publisher = "Pub B" });
        await context.SaveChangesAsync();

        var service = CreateService(context);

        var result = await service.GetAllAsync(new VideoGameQueryOptions());

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNotFound_WhenIdMissing()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        var dto = new VideoGameUpsertDto
        {
            Title = "Updated",
            Genre = "Action",
            ReleaseDate = new DateTime(2022, 1, 1),
            Price = 49.99m,
            Publisher = "Publisher"
        };

        await Assert.ThrowsAsync<NotFoundException>(() => service.UpdateAsync(999, dto));
    }

    [Fact]
    public async Task CreateAsync_PersistsEntity_WhenInputIsValid()
    {
        await using var context = CreateContext();
        var service = CreateService(context);

        var dto = new VideoGameUpsertDto
        {
            Title = "Halo Infinite",
            Genre = "Action",
            ReleaseDate = new DateTime(2022, 1, 1),
            Price = 19.99m,
            Publisher = "Publisher"
        };

        var created = await service.CreateAsync(dto);

        Assert.True(created.Id > 0);
        Assert.Equal("Halo Infinite", created.Title);
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static VideoGameService CreateService(AppDbContext context)
    {
        var repository = new VideoGameRepository(context);
        return new VideoGameService(repository);
    }
}
