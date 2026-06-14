using VideoGameCharacterApi.Dtos;
using VideoGameCharacterApi.Models;

namespace VideoGameCharacterApi.Services;

public interface IVideoGameCharacterService
{
    Task<List<GetCharacterDto>> GetAllCharactersAsync();
    Task<GetCharacterDto?> GetCharacterByIdAsync(int id);
    Task<CreateCharacterResponseDto> AddCharacterAsync(CreateCharacterDto character);
    Task<bool> UpdateCharacterAsync(int id, UpdateCharacterDto character);
    Task<bool> DeleteCharacterAsync(int id);
}