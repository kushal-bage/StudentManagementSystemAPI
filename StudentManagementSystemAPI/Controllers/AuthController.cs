using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudentManagementSystemAPI.Data;
using StudentManagementSystemAPI.DTOs;
using StudentManagementSystemAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace StudentManagementSystemAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        //private readonly IConfiguration _config;

        //public AuthController(IConfiguration config)
        //{
        //    _config = config;
        //}

        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        //[HttpPost("login")]
        //public IActionResult Login(LoginDTO dto)
        //{
        //    if (dto.Username == "admin" && dto.Password == "123")
        //    {
        //        var user = new User
        //        {
        //            Username = dto.Username,
        //            Role = "Admin"
        //        };
        //        //var token = GenerateToken(dto.Username);
        //        var token = GenerateToken(user);

        //        return Ok(new
        //        {
        //            token = token
        //        });
        //    }

        //    return Unauthorized();
        //}

        [HttpPost("login")]
        public IActionResult Login(LoginDTO dto)
        {
            var user = _context.Users
                .FirstOrDefault(x => x.Username == dto.Username
                                  && x.Password == dto.Password);

            if (user == null)
            {
                return Unauthorized();
            }

            var token = GenerateToken(user);

            return Ok(new
            {
                token = token
            });
        }

        // private string GenerateToken(string username)
        private string GenerateToken(User user)
        {
            var claims = new[]
            {
                //new Claim(ClaimTypes.Name, username)
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]));

            var creds = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(60),
                signingCredentials: creds);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}