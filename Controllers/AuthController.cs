using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CandidateApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
namespace CandidateApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IConfiguration _config;
        public AuthController(UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager, IConfiguration config)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _config = config;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest
        req)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var user = new IdentityUser
            {
                UserName = req.Email,
                Email =
            req.Email,
                EmailConfirmed = true
            };
            var result = await _userManager.CreateAsync(user, req.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);
            if (!string.IsNullOrWhiteSpace(req.Role))
                await _userManager.AddToRoleAsync(user, req.Role);
            return Ok();
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest req)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);
            var user = await _userManager.FindByEmailAsync(req.Email);
            if (user == null) return Unauthorized();
            var passOk = await _signInManager.CheckPasswordSignInAsync(user,
            req.Password, false);
            if (!passOk.Succeeded) return Unauthorized();
            var roles = await _userManager.GetRolesAsync(user);
            var claims = new List<Claim>
{
new Claim(JwtRegisteredClaimNames.Sub, user.Id),
new Claim(JwtRegisteredClaimNames.Email, user.Email!),
new Claim(ClaimTypes.Name, user.UserName!)
};
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role,
            r)));
            var key = new
            SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            var creds = new SigningCredentials(key,
            SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(4),
            signingCredentials: creds
            );
            var jwt = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = jwt });
        }
    }
}