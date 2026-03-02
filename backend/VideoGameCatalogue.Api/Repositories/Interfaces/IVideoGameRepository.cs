using VideoGameCatalogue.Api.Entities;
using VideoGameCatalogue.Api.Models;

namespace VideoGameCatalogue.Api.Repositories.Interfaces;

public interface IVideoGameRepository
{
    Task<List<VideoGame>> GetAllAsync(VideoGameQueryOptions options);
    Task<VideoGame?> GetByIdAsync(int id);
    Task<VideoGame> CreateAsync(VideoGame entity);
    Task UpdateAsync(VideoGame entity);
    Task DeleteAsync(VideoGame entity);
}
