using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGameCharacterApi.Models;
using VideoGameCharacterApi.Services;

namespace VideoGameCharacterApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class VideoGameCharactersController : ControllerBase
{
    private readonly IVideoGameCharacterService _videoGameCharacterService;

    public VideoGameCharactersController(IVideoGameCharacterService videoGameCharacterService)
    {
        _videoGameCharacterService = videoGameCharacterService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Character>>> GetCharacters()
    {
        return Ok(await _videoGameCharacterService.GetAllCharactersAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Character>> GetCharacterById(int id)
    {
        var character = await _videoGameCharacterService.GetCharacterByIdAsync(id);

        if (character is null) 
            return NotFound("Character is not found.");

        return Ok(character);
    }
}