using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using VideoGameCharacterApi.Data;
using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public class VideoGameCharacterService(AppDbContext context) : IVideoGameCharacterService
{
  
    public async Task<CreateCharacterResponseDto> AddCharacterAsync(CreateCharacterDto character)
    {
        var result = new Character
        {
            Name = character.Name,
            Game = character.Game,
            Role = character.Role
        };

        context.Characters.Add(result);
        await context.SaveChangesAsync();

        return new CreateCharacterResponseDto
        {
            Id = result.Id,
            Name = result.Name,
            Game = result.Game,
            Role = result.Role
        };
    }

    public async Task<bool> DeleteCharacterAsync(int id)
    {
        var result = await context.Characters.FindAsync(id);

        if (result is null)
            return false;

        context.Characters.Remove(result);
        await context.SaveChangesAsync();

        return true;
    }

    public async Task<List<GetCharacterDto>> GetAllCharactersAsync()
    {
        return await context.Characters.Select(c => new GetCharacterDto
        {
            Name = c.Name,
            Game = c.Game,
            Role = c.Role
        }).ToListAsync();
    }

    public async Task<GetCharacterDto?> GetCharacterByIdAsync(int id)
    {
        var character = await context.Characters.FindAsync(id);

        if (character is null)
            return null;

        GetCharacterDto characterResponse = new GetCharacterDto
        {
            Name = character.Name,
            Game = character.Game,
            Role = character.Role
        };

        return characterResponse;
    }

    public async Task<bool> UpdateCharacterAsync(int id, UpdateCharacterDto character)
    {
        var existingCharacter = await context.Characters.FindAsync(id);

        if (existingCharacter is null)
            return false;

        existingCharacter.Name = character.Name;
        existingCharacter.Game = character.Game;
        existingCharacter.Role = character.Role;

        await context.SaveChangesAsync();

        return true;
    }
}