using Microsoft.EntityFrameworkCore;
using NodaTime;
using SetGameApi.Data;
using SetGameApi.Dtos;
using SetGameApi.Models;

namespace SetGameApi.Services;

public class GamesService(SetGameDbContext context) : IGamesService
{
    public async Task<int> CreateGameAsync(int userId)
    {
        var deck = Enumerable.Range(0, 81)
            .OrderBy(x => Guid.NewGuid())
            .ToList();

        var game = new Game
        {
            UserId = userId,
            Cards = new List<GameCard>(),
            StartedAt = SystemClock.Instance.GetCurrentInstant(),
            IsFinished = false
        };

        foreach (var card in deck.Take(12))
        {
            game.Cards.Add(new GameCard
            {
                CardId = card,
                Location = CardLocation.Table
            });
        }

        foreach (var card in deck.Skip(12))
        {
            game.Cards.Add(new GameCard
            {
                CardId = card,
                Location = CardLocation.Deck
            });
        }
        
        context.Games.Add(game);
        await context.SaveChangesAsync();
        
        return game.Id;
    }

    public async Task<GameDto?> GetGameAsync(int gameId, int userId)
    {
        var game = await  context.Games
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        
        if (game == null) return null;

        var dto = new GameDto
        {
            Id = game.Id,
            StartedAt = game.StartedAt.ToDateTimeUtc(),
            IsFinished = game.IsFinished,
            Cards = game.Cards.Select(c => new GameCardDto
            {
                CardId = c.CardId,
                Location = c.Location.ToString()
            }).ToList()
        };
        return dto;
    }

    public async Task<List<GameDto>> GetUserGamesAsync(int userId)
        => await  context.Games
            .Select(g => new GameDto
            {
                Id = g.Id,
                StartedAt = g.StartedAt.ToDateTimeUtc(),
                IsFinished = g.IsFinished,
                Cards = g.Cards.Select(c => new GameCardDto
                {
                    CardId = c.CardId,
                    Location = c.Location.ToString()
                }).ToList()
            }).ToListAsync();
    

    public async Task<bool> SelectCardsAsync(int gameId, List<int> cardIds)
    {
        var game = await context.Games
            .Include(g => g.Cards)
            .Include(g => g.FoundSets)
            .FirstOrDefaultAsync(g => g.Id == gameId);
        
        if (game == null || cardIds.Count != 3)
            return false;

        if (!IsValidSet(cardIds))
            return false;
        
        game.FoundSets.Add(new FoundSet
        {
            Card1Id =  cardIds[0],
            Card2Id = cardIds[1],
            Card3Id = cardIds[2],
        });

        var cardsToRemove = game.Cards
            .Where(c => cardIds.Contains(c.CardId))
            .ToList();
        
        context.GameCards.RemoveRange(cardsToRemove);
        
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<List<int>?> GetHintAsync(int gameId)
    {
        var game = await context.Games
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(g => g.Id == gameId);

        var tableCards = game!.Cards
            .Where(c => c.Location == CardLocation.Table)
            .Select(c => c.CardId)
            .ToList();

        var set = FindSet(tableCards);

        return set?.Take(2).ToList();
    }

    public async Task<bool> EndGameAsync(int gameId, int userId)
    {
        var game = await context.Games
            .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        
        if (game == null) return false;
        if (game.IsFinished) return false;
        
        game.IsFinished = true;
        
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteGameAsync(int gameId, int userId)
    {
        var game = await context.Games
            .Include(g => g.Cards)
            .Include(g => g.FoundSets)
            .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        
        if (game == null) return false;
        if (!game.IsFinished) return false;
        
        context.Games.Remove(game);
        await context.SaveChangesAsync();
        
        return true;
    }

    public async Task<GameCardDto?> DrawCardAsync(int gameId, int userId)
    {
        var game = await context.Games
            .Include(g => g.Cards)
            .FirstOrDefaultAsync(g => g.Id == gameId && g.UserId == userId);
        if (game == null) return null;
        
        // Get random card from Deck and place on Table
        var cards = game.Cards
            .Where(c => c.Location == CardLocation.Deck)
            .ToList();
        
        if (cards.Count == 0) return null;
        
        var random = new Random();
        var card = cards[random.Next(cards.Count)];
        
        card.Location = CardLocation.Table;

        var dto = new GameCardDto
        {
            CardId = card.Id,
            Location = card.Location.ToString()
        };
        
        await context.SaveChangesAsync();

        return dto;
    }

    private bool IsValidSet(List<int> cardIds)
    {
        return true;
    }

    private List<int> FindSet(List<int> cards)
    {
        // backtracking
        return cards.Take(3).ToList();
    }
}