using NodaTime;

namespace SetGameApi.Models;

public class Game
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; }
    
    public List<GameCard> Cards { get; set; }
    public List<FoundSet> FoundSets { get; set; }
    
    public Instant StartedAt { get; set; }
    public bool IsFinished { get; set; }
}