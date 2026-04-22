using SetGameApi.Dtos;
using SetGameApi.Models;

namespace SetGameApi.Services;

public interface IGamesService
{
    Task<int> CreateGameAsync(int userId);
    Task<GameDto?> GetGameAsync(int gameId, int userId);
    Task<List<GameDto>> GetUserGamesAsync(int userId);
    Task<bool> SelectCardsAsync(int gameId, List<int>  cardIds);
    Task<List<int>?> GetHintAsync(int gameId);
    Task<bool> EndGameAsync(int gameId, int userId);
    Task<bool> DeleteGameAsync(int gameId, int userId);
    Task<GameCardDto?> DrawCardAsync(int gameId, int userId);
}