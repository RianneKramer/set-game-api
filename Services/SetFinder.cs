using SetGameApi.Dtos;
using SetGameApi.Interfaces;

namespace SetGameApi.Services;

public class SetFinder : ISetFinder
{
    public bool IsValidSet(List<int>? cardIds)
    {
        if (cardIds == null || cardIds.Count != 3) return false;
        var a = Decode(cardIds[0]);
        var b = Decode(cardIds[1]);
        var c = Decode(cardIds[2]);
        return IsSet(a, b, c);
    }

    public int[]? FindSet(List<int> cardIds)
    {
        for (var i = 0; i < cardIds.Count - 2; i++)
        {
            for (var j = i + 1; j < cardIds.Count - 1; j++)
            {
                for (var k = j + 1; k < cardIds.Count; k++)
                {
                    var a = Decode(cardIds[i]);
                    var b = Decode(cardIds[j]);
                    var c = Decode(cardIds[k]);
                    if (IsSet(a, b, c))
                        return [cardIds[i], cardIds[j], cardIds[k]];
                }
            }
        }
        return null;
    }

    public int CountMaxDisjointSets(List<int> cardIds)
    {
        var allSets = FindAllSets(cardIds);
        return FindMaxDisjointSets(allSets);
    }

    private static CardPropDto Decode(int cardId)
    {
        var cardProperties = new CardPropDto
        {
            Count = (cardId % 3) + 1,
            Shape = (cardId / 3) % 3,
            Fill = (cardId / 9) % 3,
            Color = (cardId / 27) % 3
        };
        return cardProperties;
    }

    private static bool IsSet(CardPropDto a, CardPropDto b, CardPropDto c)
    {
        return Check(a.Count, b.Count, c.Count)
               && Check(a.Shape, b.Shape, c.Shape)
               && Check(a.Fill, b.Fill, c.Fill)
               && Check(a.Color, b.Color, c.Color);

        static bool Check<T>(T x, T y, T z) =>
            (EqualityComparer<T>.Default.Equals(x, y) && EqualityComparer<T>.Default.Equals(y, z))
            || (!EqualityComparer<T>.Default.Equals(x, y)
                && !EqualityComparer<T>.Default.Equals(x, z)
                && !EqualityComparer<T>.Default.Equals(y, z));
    }
    
    private List<int[]> FindAllSets(List<int> cardIds)
    {
        var sets = new List<int[]>();

        for (int i = 0; i < cardIds.Count - 2; i++)
        for (int j = i + 1; j < cardIds.Count - 1; j++)
        for (int k = j + 1; k < cardIds.Count; k++)
        {
            var a = Decode(cardIds[i]);
            var b = Decode(cardIds[j]);
            var c = Decode(cardIds[k]);

            if (IsSet(a, b, c))
            {
                sets.Add([cardIds[i], cardIds[j], cardIds[k]]);
            }
        }
        return sets;
    }
    
    private int FindMaxDisjointSets(List<int[]> sets)
    {
        return Backtrack(sets, new HashSet<int>(), 0);
    }

    private int Backtrack(List<int[]> sets, HashSet<int> usedCards, int index)
    {
        if (index >= sets.Count)
            return 0;

        int max = 0;

        for (int i = index; i < sets.Count; i++)
        {
            var set = sets[i];

            // check overlap
            if (set.Any(card => usedCards.Contains(card)))
                continue;

            // choose
            foreach (var card in set)
                usedCards.Add(card);

            int count = 1 + Backtrack(sets, usedCards, i + 1);
            max = Math.Max(max, count);

            // undo (backtrack)
            foreach (var card in set)
                usedCards.Remove(card);
        }

        return max;
    }
}