namespace SetGameApi.Interfaces;

public interface ISetFinder
{
    bool IsValidSet(List<int>? cardIds);
    int[]? FindSet(List<int> cardIds);
    int CountMaxDisjointSets(List<int> cardIds);
}