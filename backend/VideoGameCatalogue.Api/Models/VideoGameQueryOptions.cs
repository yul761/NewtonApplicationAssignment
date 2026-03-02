namespace VideoGameCatalogue.Api.Models;

public class VideoGameQueryOptions
{
    public string? Search { get; set; }
    public string? Sort { get; set; }
    public bool Desc { get; set; }
}
