using Microsoft.AspNetCore.Mvc;
using AuthApi.Models;
using AuthApi.Data;
using BCrypt.Net;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace AuthApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private string secret = "mysecretkey";

        [HttpPost("register")]
        public IActionResult Register(User user)
        {
            if (UserStore.Users.Any(u => u.Email == user.Email))
                return BadRequest("User exists");

            user.Id = UserStore.Users.Count + 1;
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            UserStore.Users.Add(user);

            return Ok("Registered");
        }

        [HttpPost("login")]
        public IActionResult Login(User login)
        {
            var user = UserStore.Users.FirstOrDefault(u => u.Email == login.Email);

            if (user == null) return BadRequest("User not found");

            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.Password))
                return BadRequest("Wrong password");

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(secret);

            var token = tokenHandler.CreateToken(new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim("id", user.Id.ToString())
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature)
            });

            return Ok(new { token = tokenHandler.WriteToken(token) });
        }
    }
}
