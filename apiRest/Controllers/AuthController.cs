using apiRest.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Concurrent;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;

namespace apiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        
        private static readonly User demoUser = new User
        {
            Username = "admin",
            Password = "1234"
        };

       
        public static ConcurrentBag<string> LoggedUsers = new();

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            //if (request.Username == demoUser.Username && request.Password == demoUser.Password)
            //{

            //    if (!LoggedUsers.Contains(request.Username))
            //        LoggedUsers.Add(request.Username);

            //    return Ok(new { message = "Login realizado com sucesso!", username = request.Username });
            //}
            //else
            //{
            //    return Unauthorized(new { message = "Usuário ou senha inválidos." });
            //}

            if (!(request.Username == demoUser.Username && request.Password == demoUser.Password))
            {
                return Unauthorized(new { message = "Usuário ou senha inválidos." });
            }

            //var claims = new List<Claim>
            //{
            //    new Claim(ClaimTypes.Name, demoUser.Username ),
            //    new Claim("FullName", demoUser.Username),
            //    new Claim(ClaimTypes.Role, "User"),
            //};

            //var claimsIdentity = new ClaimsIdentity(
            //    claims, CookieAuthenticationDefaults.AuthenticationScheme);

            //var authProperties = new AuthenticationProperties
            //{
            //    ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(10),
            //    IsPersistent = true,
            //};

            //await HttpContext.SignInAsync(
            //    CookieAuthenticationDefaults.AuthenticationScheme,
            //    new ClaimsPrincipal(claimsIdentity),
            //    authProperties);

            ////_logger.LogInformation("User {Email} logged in at {Time}.",
            ////    user.Email, DateTime.UtcNow);

            //return Ok(new { message = "Login realizado com sucesso!", username = request.Username });

            var tokenString = GerarTokenJwt();
            return Ok(new { token = tokenString });
        }

        private string GerarTokenJwt()
        {
            var issuer = "https://localhost:7295";
            var audience = "https://localhost:7295";
            var expiry = DateTime.Now.AddMinutes(60);
            var securityKey = new SymmetricSecurityKey
                              (Encoding.UTF8.GetBytes("ThisIsAStrongSecretKeyForJWTAuthentication"));
            var credentials = new SigningCredentials
                              (securityKey, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(issuer: issuer,
                                             audience: audience,
                                             expires: DateTime.Now.AddMinutes(120),
                                             signingCredentials: credentials);
            var tokenHandler = new JwtSecurityTokenHandler();
            var stringToken = tokenHandler.WriteToken(token);
            return stringToken;
        }
    }
}