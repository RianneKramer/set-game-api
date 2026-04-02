namespace SetGameApi.Dtos;

public class SetValidationRequestDto
{
    public required List<GameCardDto> Cards { get; init; }
}
