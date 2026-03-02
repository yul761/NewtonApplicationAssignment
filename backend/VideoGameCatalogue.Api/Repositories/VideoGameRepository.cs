using Microsoft.EntityFrameworkCore;
using VideoGameCatalogue.Api.Data;
using VideoGameCatalogue.Api.Entities;
using VideoGameCatalogue.Api.Models;
using VideoGameCatalogue.Api.Repositories.Interfaces;

namespace VideoGameCatalogue.Api.Repositories;

public class VideoGameRepository : IVideoGameRepository
{
    private readonly AppDbContext _context;

    public VideoGameRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<VideoGame>> GetAllAsync(VideoGameQueryOptions options)
    {
        IQueryable<VideoGame> query = _context.VideoGames.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var searchTerm = options.Search.Trim();
            query = query.Where(v => EF.Functions.Like(v.Title, $"%{searchTerm}%"));
        }

        query = (options.Sort?.ToLower()) switch
        {
            "releasedate" => options.Desc
                ? query.OrderByDescending(v => v.ReleaseDate)
                : query.OrderBy(v => v.ReleaseDate),
            "price" => options.Desc
                ? query.OrderByDescending(v => v.Price)
                : query.OrderBy(v => v.Price),
            _ => options.Desc
                ? query.OrderByDescending(v => v.Title)
                : query.OrderBy(v => v.Title)
        };

        return await query.ToListAsync();
    }

    public async Task<VideoGame?> GetByIdAsync(int id)
    {
        return await _context.VideoGames.FindAsync(id);
    }

    public async Task<VideoGame> CreateAsync(VideoGame entity)
    {
        _context.VideoGames.Add(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async Task UpdateAsync(VideoGame entity)
    {
        _context.VideoGames.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(VideoGame entity)
    {
        _context.VideoGames.Remove(entity);
        await _context.SaveChangesAsync();
    }
}
