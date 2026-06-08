using SetGameApi.Dtos;
using SetGameApi.Models;

namespace SetGameApi.Interfaces;

public interface IGamesMapper
{
    GameDto ToDto(Game game);
    List<GameDto> ToDtoList(List<Game> games);
    GameCardDto ToCardDto(GameCard card);
    HintDto ToHintDto(List<GameCard> cards);
}