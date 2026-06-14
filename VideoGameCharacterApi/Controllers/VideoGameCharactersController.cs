using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VideoGameCharacterApi.Dtos;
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
    public async Task<ActionResult<List<GetCharacterDto>>> GetCharacters()
    {
        var characters = await  _videoGameCharacterService.GetAllCharactersAsync();

        return Ok(characters);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Character>> GetCharacterById(int id)
    {
        var character = await _videoGameCharacterService.GetCharacterByIdAsync(id);

        if (character is null) 
            return NotFound("Character is not found.");

        return Ok(character);
    }

    [HttpPost]
    public async Task<ActionResult<GetCharacterDto>> AddCharacter(CreateCharacterDto character)
    {
        var result = await _videoGameCharacterService.AddCharacterAsync(character);

        return CreatedAtAction(nameof(GetCharacterById), new {id = result.Id}, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> UpdateCharacter(int id, UpdateCharacterDto character)
    {
        var result = await _videoGameCharacterService.UpdateCharacterAsync(id, character);
        
        return result ? NoContent() : NotFound("Character with searched Id is not found.");
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteCharacter(int id)
    {
        var deleted = await _videoGameCharacterService.DeleteCharacterAsync(id);

        return deleted ? NoContent() : NotFound("Character with the given Id was not found.");
    }

}