using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SetGameApi.Interfaces;

namespace SetGameApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GamesController(IGamesService service) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateGame()
        {
            var userId = GetUserId();
            var gameId = await service.CreateGameAsync(userId);
            
            return Ok(gameId);
        }
        
        [Authorize]
        [HttpGet("{gameId}")]
        public async Task<IActionResult> GetGame(int gameId)
        {
            var userId = GetUserId();
            
            var game = await service.GetGameAsync(gameId, userId);
            return Ok(game);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserGames()
        {
            var userId = GetUserId();
            
            var games = await service.GetUserGamesAsync(userId);
            return Ok(games);
        }

        [HttpPost("{gameId}/select-cards")]
        public async Task<IActionResult> SelectCards(int gameId, List<int> cardIds)
        {
            await service.SelectCardsAsync(gameId, cardIds);
            return NoContent();
        }

        [HttpGet("{gameId}/hint")]
        public async Task<IActionResult> GetHint(int gameId)
        {
            var hint = await service.GetHintAsync(gameId);
            
            return Ok(hint);
        }
        
        [Authorize]
        [HttpPatch("{gameId}/end")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> EndGame(int gameId)
        {
            var userId = GetUserId();

            await service.EndGameAsync(gameId, userId);
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{gameId}")]
        public async Task<IActionResult> DeleteGame(int gameId)
        { 
            var userId = GetUserId();
            var success = await service.DeleteGameAsync(gameId, userId);
            
            if (!success) return BadRequest("Game not found or deleted or still active");
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{gameId}")]
        public async Task<IActionResult> DrawCard(int gameId)
        {
            var userId = GetUserId();
            
            var drawCard = await service.DrawCardAsync(gameId, userId);
            return Ok(drawCard);
        }

        [HttpGet("{gameId}/available-sets")]
        public async Task<IActionResult> GetAvailableSets(int gameId)
        {
            var setCount = await service.GetAvailableSetCountAsync(gameId);
            return Ok(setCount);
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return -1;
            var userId = int.Parse(userIdClaim.Value);
            return userId;
        }
    }
}
