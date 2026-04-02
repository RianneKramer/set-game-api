using SetGameApi.Models;

namespace SetGameApi.Services;

public class SetGameEngine : ISetGameEngine
{
    private static readonly string[] Shapes = ["Diamond", "Squiggle", "Oval"];
    private static readonly string[] Colors = ["Red", "Green", "Purple"];
    private static readonly int[] Numbers = [1, 2, 3];
    private static readonly string[] Shades = ["Solid", "Striped", "Open"];

    public List<GameCard> CreateDeck()
    {
        var deck = new List<GameCard>(81);
        deck.AddRange(
            from shape in Shapes
            from color in Colors
            from number in Numbers
            from shade in Shades
            select new GameCard { Shape = shape, Color = color, Number = number, Shade = shade }
        );

        return deck;
    }

    public bool IsSet(IReadOnlyList<GameCard> cards)
    {
        if (cards.Count != 3)
        {
            return false;
        }

        return IsAllSameOrAllDifferent(cards[0].Shape, cards[1].Shape, cards[2].Shape)
            && IsAllSameOrAllDifferent(cards[0].Color, cards[1].Color, cards[2].Color)
            && IsAllSameOrAllDifferent(cards[0].Number, cards[1].Number, cards[2].Number)
            && IsAllSameOrAllDifferent(cards[0].Shade, cards[1].Shade, cards[2].Shade);
    }

    public List<List<GameCard>> FindSets(IReadOnlyList<GameCard> cards)
    {
        var sets = new List<List<GameCard>>();

        for (var i = 0; i < cards.Count - 2; i++)
        {
            for (var j = i + 1; j < cards.Count - 1; j++)
            {
                for (var k = j + 1; k < cards.Count; k++)
                {
                    var candidate = new List<GameCard> { cards[i], cards[j], cards[k] };
                    if (IsSet(candidate))
                    {
                        sets.Add(candidate);
                    }
                }
            }
        }

        return sets;
    }

    private static bool IsAllSameOrAllDifferent<T>(T first, T second, T third)
        where T : notnull
    {
        var allSame = EqualityComparer<T>.Default.Equals(first, second)
                      && EqualityComparer<T>.Default.Equals(second, third);

        var allDifferent = !EqualityComparer<T>.Default.Equals(first, second)
                           && !EqualityComparer<T>.Default.Equals(first, third)
                           && !EqualityComparer<T>.Default.Equals(second, third);

        return allSame || allDifferent;
    }
}
