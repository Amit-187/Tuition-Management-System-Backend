using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SunRiseAcademy.Data;
using SunRiseAcademy.Model;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SunRiseAcademy.Controllers
{
    [ApiController]
    [Route("api/Login")]
    public class AuthController : ControllerBase
    {
        private readonly Jwtsettings _jwtsettings;
        private readonly ApplicationDbContext _context;

        public AuthController(Jwtsettings jwtsettings, ApplicationDbContext context)
        {
            _jwtsettings = jwtsettings;
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] Students login)
        {
            var user = _context.StudentsList.Where(u => u.studentUserName == login.studentUserName).FirstOrDefault();
            if (user != null)
            {
                var Role = user.Role;

                var Claim = new[]
                {
                new Claim(JwtRegisteredClaimNames.Sub, login.studentUserName),
                new Claim("role", Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

                var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtsettings.SecretKey));
                var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

                var token = new JwtSecurityToken
                (
                    issuer: _jwtsettings.Issuer,
                    audience: _jwtsettings.Audience,
                    claims: Claim,
                    expires: DateTime.Now.AddMinutes(_jwtsettings.ExpiryMinute),
                    signingCredentials: creds
                );

                if (string.IsNullOrWhiteSpace(login.studentUserName) || string.IsNullOrWhiteSpace(login.studentPassword))
                    return BadRequest(new { message = "Username and Password are required" });

                var student = _context.StudentsList.Where(u => u.studentUserName == login.studentUserName && u.studentPassword == login.studentPassword).FirstOrDefault();

                if (student != null)
                {


                    return Ok(new
                    {
                        studentUserName = login.studentUserName,
                        message = "Welcome to Sun Rise Academy  ",
                        authToken = new JwtSecurityTokenHandler().WriteToken(token)
                    });
                }
            }
            return Unauthorized(new { message = "Invalid credentials" });
        }

    }
}
