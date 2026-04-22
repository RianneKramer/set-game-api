namespace SetGameApi.Models;

public class FoundSet
{
    public int Id { get; set; }
    public int GameId { get; set; }
    public Game Game { get; set; }
    
    public int Card1Id { get; set; }
    public int Card2Id { get; set; }
    public int Card3Id { get; set; }
}