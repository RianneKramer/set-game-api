using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SetGameApi.Dtos;
using SetGameApi.Services;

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
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            var gameId = await service.CreateGameAsync(userId);
            
            return Ok(gameId);
        }
        
        [Authorize]
        [HttpGet("{gameId}")]
        public async Task<IActionResult> GetGame(int gameId)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            var game = await service.GetGameAsync(gameId, userId);
            
            return game == null ? NotFound() : Ok(game);
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetUserGames()
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            
            return Ok(await service.GetUserGamesAsync(userId));
        }

        [HttpPost("{gameId}/select-cards")]
        public async Task<IActionResult> SelectCards(int gameId, SelectCardsDto dto)
        {
            var success = await service.SelectCardsAsync(gameId, dto.CardIds);
            
            if (!success) return BadRequest("No valid set");
            return Ok();
        }

        [HttpPost("{gameId}/hint")]
        public async Task<IActionResult> GetHint(int gameId)
        {
            var hint = await service.GetHintAsync(gameId);
            
            return Ok(hint);
        }

        [Authorize]
        [HttpPost("{gameId}/end")]
        public async Task<IActionResult> EndGame(int gameId)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            var success = await service.EndGameAsync(gameId, userId);
            
            if (!success) return BadRequest("Game not found or already ended");
            return Ok();
        }

        [Authorize]
        [HttpDelete("{gameId}")]
        public async Task<IActionResult> DeleteGame(int gameId)
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            var success = await service.DeleteGameAsync(gameId, userId);
            
            if (!success) return BadRequest("Game not found or deleted or still active");
            return NoContent();
        }

        [Authorize]
        [HttpPatch("{gameId}")]
        public async Task<IActionResult> DrawCard(int gameId)
        {
            var userId = ValidateUser();
            
            var draw = await service.DrawCardAsync(gameId, userId);
            return Ok(draw);
        }

        private int ValidateUser()
        {
            var userIdClaim = User.FindFirst("UserId");
            if (userIdClaim == null) return -1;
            var userId = int.Parse(userIdClaim.Value);
            return userId;
        }
    }
}
