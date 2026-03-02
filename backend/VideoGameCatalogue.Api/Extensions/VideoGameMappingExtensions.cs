using VideoGameCatalogue.Api.Dtos;
using VideoGameCatalogue.Api.Entities;

namespace VideoGameCatalogue.Api.Extensions;

public static class VideoGameMappingExtensions
{
    public static VideoGameDto ToDto(this VideoGame entity)
    {
        return new VideoGameDto
        {
            Id = entity.Id,
            Title = entity.Title,
            Genre = entity.Genre,
            ReleaseDate = entity.ReleaseDate,
            Price = entity.Price,
            Publisher = entity.Publisher
        };
    }

    public static void ApplyFromDto(this VideoGame entity, VideoGameUpsertDto dto)
    {
        entity.Title = dto.Title.Trim();
        entity.Genre = string.IsNullOrWhiteSpace(dto.Genre) ? null : dto.Genre.Trim();
        entity.ReleaseDate = dto.ReleaseDate;
        entity.Price = dto.Price;
        entity.Publisher = string.IsNullOrWhiteSpace(dto.Publisher) ? null : dto.Publisher.Trim();
    }
}
