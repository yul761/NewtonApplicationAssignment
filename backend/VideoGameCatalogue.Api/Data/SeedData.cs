using VideoGameCatalogue.Api.Entities;

namespace VideoGameCatalogue.Api.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        if (context.VideoGames.Any())
        {
            return;
        }

        var games = new List<VideoGame>
        {
            new() { Title = "The Witcher 3: Wild Hunt", Genre = "RPG", ReleaseDate = new DateTime(2015, 5, 19), Price = 39.99m, Publisher = "CD Projekt" },
            new() { Title = "Hades", Genre = "Roguelike", ReleaseDate = new DateTime(2020, 9, 17), Price = 24.99m, Publisher = "Supergiant Games" },
            new() { Title = "Forza Horizon 5", Genre = "Racing", ReleaseDate = new DateTime(2021, 11, 9), Price = 59.99m, Publisher = "Xbox Game Studios" },
            new() { Title = "Elden Ring", Genre = "Action RPG", ReleaseDate = new DateTime(2022, 2, 25), Price = 59.99m, Publisher = "Bandai Namco" },
            new() { Title = "Stardew Valley", Genre = "Simulation", ReleaseDate = new DateTime(2016, 2, 26), Price = 14.99m, Publisher = "ConcernedApe" },
            new() { Title = "Portal 2", Genre = "Puzzle", ReleaseDate = new DateTime(2011, 4, 19), Price = 9.99m, Publisher = "Valve" },
            new() { Title = "Celeste", Genre = "Platformer", ReleaseDate = new DateTime(2018, 1, 25), Price = 19.99m, Publisher = "Matt Makes Games" },
            new() { Title = "Civilization VI", Genre = "Strategy", ReleaseDate = new DateTime(2016, 10, 21), Price = 29.99m, Publisher = "2K" },
            new() { Title = "Minecraft", Genre = "Sandbox", ReleaseDate = new DateTime(2011, 11, 18), Price = 26.95m, Publisher = "Mojang" },
            new() { Title = "Baldur's Gate 3", Genre = "RPG", ReleaseDate = new DateTime(2023, 8, 3), Price = 59.99m, Publisher = "Larian Studios" }
        };

        await context.VideoGames.AddRangeAsync(games);
        await context.SaveChangesAsync();
    }
}
