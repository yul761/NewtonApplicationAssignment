using VideoGameCatalogue.Api.Dtos;
using VideoGameCatalogue.Api.Entities;
using VideoGameCatalogue.Api.Exceptions;
using VideoGameCatalogue.Api.Extensions;
using VideoGameCatalogue.Api.Models;
using VideoGameCatalogue.Api.Repositories.Interfaces;
using VideoGameCatalogue.Api.Services.Interfaces;

namespace VideoGameCatalogue.Api.Services;

public class VideoGameService : IVideoGameService
{
    private readonly IVideoGameRepository _repository;

    public VideoGameService(IVideoGameRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<VideoGameDto>> GetAllAsync(VideoGameQueryOptions options)
    {
        var entities = await _repository.GetAllAsync(options);
        return entities.Select(e => e.ToDto()).ToList();
    }

    public async Task<VideoGameDto> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        if (entity is null)
        {
            throw new NotFoundException($"Video game with id {id} was not found.");
        }

        return entity.ToDto();
    }

    public async Task<VideoGameDto> CreateAsync(VideoGameUpsertDto dto)
    {
        var entity = new VideoGame();
        entity.ApplyFromDto(dto);

        var created = await _repository.CreateAsync(entity);
        return created.ToDto();
    }

    public async Task<VideoGameDto> UpdateAsync(int id, VideoGameUpsertDto dto)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            throw new NotFoundException($"Video game with id {id} was not found.");
        }

        existing.ApplyFromDto(dto);
        await _repository.UpdateAsync(existing);

        return existing.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
        {
            throw new NotFoundException($"Video game with id {id} was not found.");
        }

        await _repository.DeleteAsync(existing);
    }
}
