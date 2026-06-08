using NodaTime;
using SetGameApi.Dtos;
using SetGameApi.Interfaces;
using SetGameApi.Models;

namespace SetGameApi.Services;

public class GamesService( 
    IGamesRepository repository, 
    IGamesMapper mapper,
    IDeckGenerator generator,
    ISetFinder setFinder
    ) : IGamesService
{
    public async Task<int> CreateGameAsync(int userId)
    {
        var deck = generator.GenerateDeck();

        var game = new Game
        {
            UserId = userId,
            Cards = BuildDeck(deck),
            StartedAt = SystemClock.Instance.GetCurrentInstant(),
            IsFinished = false
        };
        
        await repository.AddAsync(game);
        await repository.SaveChangesAsync();
        
        return game.Id;
    }

    public async Task<GameDto?> GetGameAsync(int gameId, int userId)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        if (game == null) 
            throw new KeyNotFoundException("Game not found!");
        if (game.UserId != userId)
            throw new UnauthorizedAccessException();

        return mapper.ToDto(game);
    }

    public async Task<List<GameDto>> GetUserGamesAsync(int userId)
    {
        var games = await repository.GetByUserIdAsync(userId);
        if  (games == null)
            throw new KeyNotFoundException("Game not found!");
        Console.WriteLine(games.Count);
        
        return mapper.ToDtoList(games);
    }
    

    public async Task SelectCardsAsync(int gameId, List<int> cardIds)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        UpdateGameState(game!);
        
        if (game == null) 
            throw new KeyNotFoundException("Game not found!");
        if (cardIds.Count != 3)
            throw new ArgumentException("Exactly 3 cards must be selected!");
        if (!setFinder.IsValidSet(cardIds))
            throw new ArgumentException("Selected cards are not a valid set!");
        
        ValidateCardsExistOnTable(game, cardIds);
        AddFoundSet(game, cardIds);
        MoveCardsToFoundSet(game, cardIds);
        UpdateGameState(game);
        
        await repository.SaveChangesAsync();
    }

    public async Task<HintDto> GetHintAsync(int gameId)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        if (game == null) 
            throw new KeyNotFoundException("Game not found!");
        
        var tableCards = game.Cards
            .Where(c => c.Location == CardLocation.Table)
            .ToList();
        if (tableCards.Count < 3)
            throw new InvalidOperationException("Table cards are not available!");
        
        var cardIds = tableCards
            .Select(c => c.CardId)
            .ToList();
        
        var foundSet = setFinder.FindSet(cardIds);
        if (foundSet == null)
            throw new InvalidOperationException("No valid set found");
        
        var foundCards = tableCards
            .Where(c => foundSet.Contains(c.CardId))
            .Take(2) // hint = 2 cards
            .ToList();
        
        return mapper.ToHintDto(foundCards);
    }

    public async Task EndGameAsync(int gameId, int userId)
    {
        var game = await repository.GetByIdAsync(gameId);
        if (game == null) 
            throw new KeyNotFoundException("Game not found!");
        if (game.UserId != userId)
            throw new UnauthorizedAccessException();
        if (game.IsFinished) 
            throw new InvalidOperationException("Game is already finished!");
        
        game.IsFinished = true;
        
        await repository.SaveChangesAsync();
    }

    public async Task<bool> DeleteGameAsync(int gameId, int userId)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        if (game == null) 
            throw new Exception("Game not found!");
        if (!game.IsFinished) 
            throw new  Exception("Game is not finished!");
        
        repository.Remove(game);
        await repository.SaveChangesAsync();
        
        return true;
    }

    public async Task<GameCardDto?> DrawCardAsync(int gameId, int userId)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        if (game == null) 
            throw new Exception("Game not found!");
        if (game.UserId != userId)
            throw new UnauthorizedAccessException();
        if (game.IsFinished) 
            throw new Exception("Game is finished!");
        
        // Get random card from Deck and place on Table
        var cardsInDeck = game.Cards
            .Where(c => c.Location == CardLocation.Deck)
            .ToList();
        
        if (cardsInDeck.Count == 0) 
            throw new Exception("No cards in deck!");
        
        var card = cardsInDeck[_random.Next(cardsInDeck.Count)];
        
        card.Location = CardLocation.Table;

        var drawnCard = mapper.ToCardDto(card);
        
        UpdateGameState(game);

        await repository.SaveChangesAsync();

        return drawnCard;
    }

    public async Task<int> GetAvailableSetCountAsync(int gameId)
    {
        var game = await repository.GetByIdWithDetailsAsync(gameId);
        if (game == null)
            throw new KeyNotFoundException("Game not found!");
        
        var tableCards = game.Cards
            .Where(c => c.Location == CardLocation.Table)
            .Select(c => c.CardId)
            .ToList();
        
        return setFinder.CountMaxDisjointSets(tableCards);
    }

    private static List<GameCard> BuildDeck(List<int> deck)
    {
        return deck.Select((t, i) => new GameCard
            {
                CardId = t,
                Location = i < 12
                    ? CardLocation.Table
                    : CardLocation.Deck
            })
            .ToList();
    }
    
    private static void ValidateCardsExistOnTable(Game game, List<int> cardIds)
    {
        var valid = game.Cards
            .Where(c => c.Location == CardLocation.Table)
            .Select(c => c.CardId)
            .ToHashSet();
        
        if (!cardIds.All(valid.Contains))
            throw new InvalidOperationException("Some cards are not on the table!");
    }

    private static void AddFoundSet(Game game, List<int> cardIds)
    {
        game.FoundSets.Add(new FoundSet
        {
            Card1Id = cardIds[0],
            Card2Id = cardIds[1],
            Card3Id = cardIds[2],
        });
    }

    private static void MoveCardsToFoundSet(Game game, List<int> cardIds)
    {
        var cards = game.Cards
            .Where(c => cardIds.Contains(c.CardId));

        foreach (var card in cards)
        {
            card.Location = CardLocation.FoundSet;
        }
    }

    private void UpdateGameState(Game game)
    {
        var cardsOnTable = game.Cards.Count(c => c.Location == CardLocation.Table);
        var cardsInDeck = game.Cards.Count(c => c.Location == CardLocation.Deck);
        var availableSetCount = GetAvailableSetCountAsync(game.Id).Result;

        if (cardsInDeck == 0 && cardsOnTable <= 12 && availableSetCount == 0) game.IsFinished = true;
    }
    
    private readonly Random _random = new();
}