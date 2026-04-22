namespace SetGameApi.Models;

public class Card
{
    public int Id { get; set; } // 0-80
    public required string Shape { get; init; }
    public required string Color { get; init; }
    public required int Number { get; init; }
    public required string Shade { get; init; }
}
