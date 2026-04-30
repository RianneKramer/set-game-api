using SetGameApi.Dtos;
using SetGameApi.Models;

namespace SetGameApi.Interfaces;

public interface IGamesMapper
{
    GameDto ToDto(Game game);
    List<GameDto> ToDtoList(List<Game> games);
    GameCardDto ToCardDto(GameCard card);
    List<GameCardDto> ToCardDtoList(List<GameCard> cards);
    HintDto ToHintDto(List<GameCard> cards);
}