using SetGameApi.Models;

namespace SetGameApi.Services;

public interface ISetGameEngine
{
    List<GameCard> CreateDeck();
    bool IsSet(IReadOnlyList<GameCard> cards);
    List<List<GameCard>> FindSets(IReadOnlyList<GameCard> cards);
}
