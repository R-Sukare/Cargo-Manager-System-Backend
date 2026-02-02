using CargoManager.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Identity;

namespace CargoManager.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerAuthController : ControllerBase
    {
        private readonly CargoManagerDbContext _context;
        private readonly PasswordHasher<Customer> _passwordHasher = new PasswordHasher<Customer>();

        public CustomerAuthController(CargoManagerDbContext context)
        {
            _context = context;
        }

        [HttpPost("Registration")]
        public IActionResult Register([FromBody] Customer cust)
        {
            if (ModelState.IsValid)
            {
                // Hash password
                cust.PasswordHash = _passwordHasher.HashPassword(cust, cust.PasswordHash);

                _context.Customers.Add(cust);
                _context.SaveChanges();
                return CreatedAtAction(nameof(Register), new { userId = cust.CustomerId }, cust);
            }
            return BadRequest("Invalid data");
        }

        [HttpPost("Login")]
        public IActionResult Login([FromBody] LoginModel login)
        {
            var existing = _context.Customers.FirstOrDefault(x => x.Email == login.Email);

            AuthResponseModel response = new AuthResponseModel();
            if (existing != null)
            {
                var result = _passwordHasher.VerifyHashedPassword(existing, existing.PasswordHash, login.Password);
                if (result == PasswordVerificationResult.Success)
                {
                    var token = GenerateJwtToken(existing);

                    response.UserName = existing.Name;
                    response.UserId = existing.CustomerId;
                    response.UserEmail = existing.Email;
                    response.Token = token;
                    response.Role = "customer";
                    return Ok(response);
                }
            }
            return BadRequest("Invalid credentials");
        }

        private string GenerateJwtToken(Customer existing)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, existing.Name),
                new Claim(ClaimTypes.Email, existing.Email),
                new Claim("role", "customer")
            };

            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("Thisismysecretkeyforjwtapplicationindotnet8"));
            var signInCredentials = new SigningCredentials(secretKey, SecurityAlgorithms.HmacSha256);

            var tokenOptions = new JwtSecurityToken(
                issuer: "https://localhost:7280",
                audience: "https://localhost:4200",
                claims: claims,
                expires: DateTime.Now.AddMinutes(1),
                signingCredentials: signInCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
        }
    }
}