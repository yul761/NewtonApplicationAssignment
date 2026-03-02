using System.ComponentModel.DataAnnotations;

namespace VideoGameCatalogue.Api.Entities;

public class VideoGame
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Genre { get; set; }

    public DateTime ReleaseDate { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [MaxLength(120)]
    public string? Publisher { get; set; }
}
