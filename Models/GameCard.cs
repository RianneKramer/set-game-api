namespace SetGameApi.Models;

public class GameCard
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; }
    public int CardId { get; set; } // 0-80
    
    public CardLocation Location { get; set; }
}