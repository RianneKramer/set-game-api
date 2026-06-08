using SetGameApi.Interfaces;

namespace SetGameApi.Services;

public class DeckGenerator : IDeckGenerator
{
    public List<int> GenerateDeck()
    {
        return Enumerable.Range(0, 81)
            .OrderBy(_ => Guid.NewGuid())
            .ToList();
    }
}