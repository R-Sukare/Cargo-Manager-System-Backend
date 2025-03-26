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

                return Ok(response);

            }

            return BadRequest();

        }

        private string GenerateJwtToken(Administrator existing)

        {

            // Code to set Claim

            var claims = new[]

            {

                new Claim(ClaimTypes.Name, existing.Name),

                new Claim(ClaimTypes.Email, existing.Email)

            };

            // Code to generate the token

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Thisismysecretkeyforjwtapplicationindotnet8"));

            var signInCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(

                issuer: "https://localhost:7237",

                audience: "https://localhost:7237",

                claims: claims,

                expires: DateTime.Now.AddMinutes(5),

                signingCredentials: signInCredentials

                );

            var tokenString = new JwtSecurityTokenHandler().WriteToken(tokenOptions);

            return tokenString;

        }

    }

}

