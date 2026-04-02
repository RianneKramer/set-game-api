namespace SetGameApi.Dtos;

public class FindSetsRequestDto
{
    public required List<GameCardDto> Cards { get; init; }
}
