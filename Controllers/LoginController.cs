using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SetGameApi.Dtos;
using SetGameApi.Interfaces;

namespace SetGameApi.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class LoginController(ILoginService service) : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLogin user)
        {
            var token = service.LoginAsync(user.Username, user.Password).Result;
            return Ok(new {token});
        }

        [Authorize]
        [HttpGet]
        public IActionResult GetValues()
        {
            return new JsonResult("HelloWorld");
        }
    }
}
