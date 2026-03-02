using VideoGameCatalogue.Api.Dtos;
using VideoGameCatalogue.Api.Models;

namespace VideoGameCatalogue.Api.Services.Interfaces;

public interface IVideoGameService
{
    Task<List<VideoGameDto>> GetAllAsync(VideoGameQueryOptions options);
    Task<VideoGameDto> GetByIdAsync(int id);
    Task<VideoGameDto> CreateAsync(VideoGameUpsertDto dto);
    Task<VideoGameDto> UpdateAsync(int id, VideoGameUpsertDto dto);
    Task DeleteAsync(int id);
}
