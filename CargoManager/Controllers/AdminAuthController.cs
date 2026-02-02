using CargoManager.Models;

using Microsoft.AspNetCore.Mvc;

using Microsoft.IdentityModel.Tokens;

using System.IdentityModel.Tokens.Jwt;

using System.Security.Claims;

using System.Text;


namespace CargoManager.Controllers

{

    [Route("api/[controller]")]

    [ApiController]

    public class AdminAuthController : ControllerBase

    {

        private readonly CargoManagerDbContext _context;

        public AdminAuthController(CargoManagerDbContext context)

        {

            _context = context;

        }

        [HttpPost("Login")]

        public IActionResult Login([FromBody] LoginModel login)

        {

            Administrator? existing = _context.Administrators.FirstOrDefault(x => x.Email == login.Email && x.PasswordHash == login.Password);

            AuthResponseModel response = new AuthResponseModel();

            if (existing != null)

            {

                var token = GenerateJwtToken(existing);

                response.UserName = existing.Name;

                response.UserId = existing.AdministratorId;

                response.UserEmail = existing.Email;

                response.Token = token;

                response.Role = "admin";

                return Ok(response);

            }

            return BadRequest();

        }
        private string GenerateJwtToken(Administrator existing)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, existing.Name),
                new Claim(ClaimTypes.Email, existing.Email),
                new Claim("role", "admin")
            };

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Thisismysecretkeyforjwtapplicationindotnet8"));
            var signInCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: "https://localhost:7280",
                audience: "https://localhost:4200",
                claims: claims,
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: signInCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }

    }

}

