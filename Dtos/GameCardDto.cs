namespace SetGameApi.Dtos;

public class GameCardDto
{
    public required string Shape { get; init; }
    public required string Color { get; init; }
    public required int Number { get; init; }
    public required string Shade { get; init; }
}
