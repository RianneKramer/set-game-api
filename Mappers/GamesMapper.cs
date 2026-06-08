using SetGameApi.Dtos;
using SetGameApi.Interfaces;
using SetGameApi.Models;

namespace SetGameApi.Mappers;

public class GamesMapper : IGamesMapper
{
    public GameDto ToDto(Game game)
    {
        return new GameDto
        {
            Id = game.Id,
            Cards = game.Cards.Select(ToCardDto).ToList(),
            FoundSets = game.FoundSets.Select(s => new FoundSetDto
            {
                CardId1 = s.Card1Id,
                CardId2 = s.Card2Id,
                CardId3 = s.Card3Id
            }).ToList(),
            IsFinished = game.IsFinished,
            StartedAt = game.StartedAt.ToDateTimeUtc()
        };
    }

    public List<GameDto> ToDtoList(List<Game> games)
    {
        return games.Select(ToDto).ToList();
    }

    public GameCardDto ToCardDto(GameCard card)
    {
        return new GameCardDto
        {
            CardId = card.CardId,
            Location = card.Location.ToString(),
        };
    }
    
    public HintDto ToHintDto(List<GameCard> cards)
    {
        return new HintDto
        {
            Cards = ToCardDtoList(cards),
        };
    }
    
    private List<GameCardDto> ToCardDtoList(List<GameCard> cards)
    {
        return cards.Select(ToCardDto).ToList();
    }
}