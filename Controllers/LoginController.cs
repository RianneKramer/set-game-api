using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.Mvc;
using SetGameApi.Dtos;
using SetGameApi.Services;

namespace SetGameApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class LoginController(ILoginService service) : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin user)
        {
            if (!service.ValidateCredentials(user.Username, user.Password)) return Unauthorized();
            var token = service.GenerateToken(user.Username);
            return Ok(new { token });
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetValues()
        {
            return new JsonResult("HelloWorld");
        }
    }
}
