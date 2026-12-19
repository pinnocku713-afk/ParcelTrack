using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ParcelTrack.Controllers.Api
{
    public class LoginInput
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = "";

        [Required]
        public string Password { get; set; } = "";
    }

    [ApiController]
    [AllowAnonymous]
    [Route("api/auth")]
    public class AuthApiController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _users;
        private readonly IConfiguration _config;

        public AuthApiController(UserManager<IdentityUser> users, IConfiguration config)
        {
            _users = users;
            _config = config;
        }

        
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginInput input)
        {
            IdentityUser? user = await _users.FindByEmailAsync(input.Email);
            if (user == null)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            bool password_ok = await _users.CheckPasswordAsync(user, input.Password);
            if (!password_ok)
            {
                return Unauthorized(new { message = "Invalid email or password." });
            }

            IList<string> roles = await _users.GetRolesAsync(user);

            List<Claim> claims = new List<Claim>();
            claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id));
            claims.Add(new Claim(ClaimTypes.Email, user.Email ?? ""));
            foreach (string role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            SymmetricSecurityKey key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
            SigningCredentials credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),
                signingCredentials: credentials);

            string token_text = new JwtSecurityTokenHandler().WriteToken(token);
            return Ok(new { token = token_text });
        }


    }
}



