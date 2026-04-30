using NodaTime;

namespace SetGameApi.Dtos;

public class GameDto
{
    public int Id { get; set; }
    public bool IsFinished { get; set; }
    public DateTime StartedAt { get; set; }
    public List<GameCardDto> Cards { get; set; }
    public List<FoundSetDto> FoundSets { get; set; }
}