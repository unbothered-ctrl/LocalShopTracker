using LocalShopTracker.Models;
using LocalShopTracker.Services;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace LocalShopTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly MongoDbService _db;
        public AuthController(MongoDbService db) => _db = db;

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            var existing = await _db.Users.Find(u => u.Email == user.Email).FirstOrDefaultAsync();
            if (existing != null) return BadRequest("Email already registered.");

            await _db.Users.InsertOneAsync(user);
            return Ok(new { message = "Registration successful", user });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginReq)
        {
            var user = await _db.Users
                .Find(u => u.Email == loginReq.Email && u.Password == loginReq.Password)
                .FirstOrDefaultAsync();

            if (user == null) return Unauthorized("Invalid email or password.");
            return Ok(new { message = "Login successful", user });
        }
    }
}