using Microsoft.AspNetCore.Mvc;
using SetGameApi.Dtos;
using SetGameApi.Models;
using SetGameApi.Services;

namespace SetGameApi.Controllers;

[ApiController]
[Route("api/set-game")]
public class SetGameController(ISetGameEngine engine) : ControllerBase
{
    [HttpGet("deck")]
    public ActionResult<List<GameCardDto>> GetDeck()
    {
        var deck = engine.CreateDeck().Select(ToDto).ToList();
        return Ok(deck);
    }

    [HttpPost("is-set")]
    public ActionResult<SetValidationResponseDto> IsSet([FromBody] SetValidationRequestDto request)
    {
        if (request.Cards.Count != 3)
        {
            return BadRequest("Exactly 3 cards are required.");
        }

        var isSet = engine.IsSet(request.Cards.Select(ToDomain).ToList());
        return Ok(new SetValidationResponseDto { IsSet = isSet });
    }

    [HttpPost("find-sets")]
    public ActionResult<FindSetsResponseDto> FindSets([FromBody] FindSetsRequestDto request)
    {
        if (request.Cards.Count < 3)
        {
            return BadRequest("At least 3 cards are required.");
        }

        var sets = engine.FindSets(request.Cards.Select(ToDomain).ToList())
            .Select(set => set.Select(ToDto).ToList())
            .ToList();

        return Ok(new FindSetsResponseDto { Sets = sets });
    }

    private static GameCard ToDomain(GameCardDto dto) => new()
    {
        Shape = dto.Shape,
        Color = dto.Color,
        Number = dto.Number,
        Shade = dto.Shade
    };

    private static GameCardDto ToDto(GameCard card) => new()
    {
        Shape = card.Shape,
        Color = card.Color,
        Number = card.Number,
        Shade = card.Shade
    };
}
