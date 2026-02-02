using CargoManager.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeAuthController : ControllerBase
    {
        private readonly CargoManagerDbContext _context;

        public EmployeeAuthController(CargoManagerDbContext context)
        {
            _context = context;
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var existing = _context.Employees.FirstOrDefault(x => x.Email == login.Email);
            if (existing == null)
                return BadRequest("Invalid email or password.");

            var passwordHasher = new PasswordHasher<Employee>();
            var result = passwordHasher.VerifyHashedPassword(existing, existing.PasswordHash, login.Password);

            if (result == PasswordVerificationResult.Success)
            {
                var token = GenerateJwtToken(existing);

                var response = new AuthResponseModel
                {
                    UserName = existing.Name,
                    UserId = existing.EmployeeId,
                    UserEmail = existing.Email,
                    Token = token,
                    Role = "employee",
                };

                return Ok(response);
            }

            return BadRequest("Invalid email or password.");
        }

        private string GenerateJwtToken(Employee existing)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, existing.Name),
                new Claim(ClaimTypes.Email, existing.Email),
                new Claim("role", "employee")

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