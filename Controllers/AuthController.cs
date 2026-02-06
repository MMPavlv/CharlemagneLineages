using ExampleWork.App;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ExampleWork.Controllers
{
    public sealed record LoginRequest(string Email, string Password);

    [ApiController]
    [Route("[controller]/[action]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IJwtTokenService _jwt;

        public AuthController(UserManager<IdentityUser> userManager, IJwtTokenService jwt)
        {
            _userManager = userManager;
            _jwt = jwt;
        }

        [HttpPost(Name = "Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            var user = await _userManager.FindByEmailAsync(req.Email);
            if (user is null) return Unauthorized(new { error = "Invalid credentials" });

            var ok = await _userManager.CheckPasswordAsync(user, req.Password);
            if (!ok) return Unauthorized(new { error = "Invalid credentials" });

            var (token, expiresAt) = await _jwt.CreateTokenAsync(user);

            return Ok(new
            {
                access_token = token,
                token_type = "Bearer",
                expires_at_utc = expiresAt
            });
        }
    }
}
