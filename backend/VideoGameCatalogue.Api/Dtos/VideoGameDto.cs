namespace VideoGameCatalogue.Api.Dtos;

public class VideoGameDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public DateTime ReleaseDate { get; set; }
    public decimal Price { get; set; }
    public string? Publisher { get; set; }
}
