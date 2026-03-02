using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VideoGameCatalogue.Api.Data;
using VideoGameCatalogue.Api.Dtos;
using Xunit;

namespace VideoGameCatalogue.Tests;

public class VideoGamesApiTests : IClassFixture<VideoGamesApiTests.ApiFactory>
{
    private readonly HttpClient _client;

    public VideoGamesApiTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_ReturnsBadRequest_WhenTitleMissing()
    {
        var dto = new VideoGameUpsertDto
        {
            Title = "",
            Genre = "Action",
            ReleaseDate = new DateTime(2024, 1, 1),
            Price = 59.99m,
            Publisher = "Studio"
        };

        var response = await _client.PostAsJsonAsync("/api/videogames", dto);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Put_ReturnsNotFound_WhenGameDoesNotExist()
    {
        var dto = new VideoGameUpsertDto
        {
            Title = "Missing Game",
            Genre = "Action",
            ReleaseDate = new DateTime(2024, 1, 1),
            Price = 39.99m,
            Publisher = "Studio"
        };

        var response = await _client.PutAsJsonAsync("/api/videogames/99999", dto);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    public class ApiFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.ConfigureServices(services =>
            {
                var descriptors = services
                    .Where(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>))
                    .ToList();

                foreach (var descriptor in descriptors)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<AppDbContext>(options =>
                    options.UseInMemoryDatabase($"VideoGamesApiTests-{Guid.NewGuid()}"));
            });
        }
    }
}
