using SetGameApi.Models;

namespace SetGameApi.Interfaces;

public interface IGamesRepository
{
    Task<Game?> GetByIdAsync(int gameId);
    Task<Game?> GetByIdWithDetailsAsync(int gameId);
    Task<List<Game>> GetByUserIdAsync(int userId);
    Task AddAsync(Game game);
    Task SaveChangesAsync();
    void Remove(Game game);
}