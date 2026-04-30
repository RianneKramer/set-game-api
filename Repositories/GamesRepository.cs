using Microsoft.EntityFrameworkCore;
using SetGameApi.Data;
using SetGameApi.Interfaces;
using SetGameApi.Models;

namespace SetGameApi.Repositories;

public class GamesRepository(SetGameDbContext context) : IGamesRepository
{
    public async Task<Game?> GetByIdAsync(int gameId)
    {
        return await  context.Games
            .FirstOrDefaultAsync(g => g.Id == gameId);
    }

    public async Task<Game?> GetByIdWithDetailsAsync(int gameId)
    {
        return await context.Games
            .Include(g => g.Cards)
            .Include(g => g.FoundSets)
            .FirstOrDefaultAsync(g => g.Id == gameId);
    }

    public async Task<List<Game>> GetByUserIdAsync(int userId)
    {
        return await context.Games
            .Where(u => u.UserId == userId)
            .Include(g => g.Cards)
            .Include(g => g.FoundSets)
            .ToListAsync();
    }

    public async Task AddAsync(Game game)
    {
        await context.Games.AddAsync(game);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }

    public void Remove(Game game)
    {
        context.Games.Remove(game);
    }
}