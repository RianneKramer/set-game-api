using SetGameApi.Models;

namespace SetGameApi.Services;

public interface ISetGameEngine
{
    List<Card> CreateDeck();
    bool IsSet(IReadOnlyList<Card> cards);
    List<List<Card>> FindSets(IReadOnlyList<Card> cards);
}
