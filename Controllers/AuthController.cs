using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Shopcart.DTO;
using Shopcart.Interface;

namespace Shopcart.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;
        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest req)
        {
            var res = await _userService.RegisterAsync(req);
            if (res == null) return Conflict(new { message = "Email already in use" });
            return Ok(res);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var res = await _userService.LoginAsync(req);
            if (res == null) return Unauthorized(new { message = "Invalid credentials" });
            return Ok(res);
        }

        //[HttpGet("me")]
        //public IActionResult Me()
        //{
        //    if (!User.Identity!.IsAuthenticated) return Unauthorized();
        //    var id = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value;
        //    var email = User.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Email)?.Value;
        //    var display = User.FindFirst("displayName")?.Value;
        //    return Ok(new { id, email, display });
        //}
    }
}
