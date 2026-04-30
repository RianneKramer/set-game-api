using SetGameApi.Dtos;

namespace SetGameApi.Interfaces;

public interface IGamesService
{
    Task<int> CreateGameAsync(int userId);
    Task<GameDto?> GetGameAsync(int gameId, int userId);
    Task<List<GameDto>> GetUserGamesAsync(int userId);
    Task SelectCardsAsync(int gameId, List<int> cardIds);
    Task<HintDto> GetHintAsync(int gameId);
    Task EndGameAsync(int gameId, int userId);
    Task<bool> DeleteGameAsync(int gameId, int userId);
    Task<GameCardDto?> DrawCardAsync(int gameId, int userId);
    Task<int> GetAvailableSetCountAsync(int gameId);
}