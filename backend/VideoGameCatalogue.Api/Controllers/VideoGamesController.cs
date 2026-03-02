using Microsoft.AspNetCore.Mvc;
using VideoGameCatalogue.Api.Dtos;
using VideoGameCatalogue.Api.Models;
using VideoGameCatalogue.Api.Services.Interfaces;

namespace VideoGameCatalogue.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VideoGamesController : ControllerBase
{
    private readonly IVideoGameService _service;

    public VideoGamesController(IVideoGameService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<List<VideoGameDto>>> GetAll([FromQuery] string? search, [FromQuery] string? sort, [FromQuery] bool desc = false)
    {
        var options = new VideoGameQueryOptions
        {
            Search = search,
            Sort = sort,
            Desc = desc
        };

        var result = await _service.GetAllAsync(options);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VideoGameDto>> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<VideoGameDto>> Create([FromBody] VideoGameUpsertDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<VideoGameDto>> Update(int id, [FromBody] VideoGameUpsertDto dto)
    {
        var updated = await _service.UpdateAsync(id, dto);
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
