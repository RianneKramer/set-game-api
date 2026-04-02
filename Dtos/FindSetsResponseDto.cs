namespace SetGameApi.Dtos;

public class FindSetsResponseDto
{
    public required List<List<GameCardDto>> Sets { get; init; }
}
