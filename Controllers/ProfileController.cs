using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SetGameApi.Dtos;
using SetGameApi.Services;

namespace SetGameApi.Controllers
{
    [Route("api/profile")]
    [ApiController]
    public class ProfileController(IProfileService service) : ControllerBase
    {
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<GetUserResponse>> Get()
        {
            var userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId");
            if (userIdClaim == null) return Unauthorized();
            
            var userId = int.Parse(userIdClaim.Value);
            var user = await service.GetUser(userId);
            return user is null ? NotFound() : Ok(user);
        }
    }
}
