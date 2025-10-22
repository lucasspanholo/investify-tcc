using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController: BaseController
{
    private readonly ILogger<UserController> _logger;
    private readonly IConfiguration _configuration;
    // Injete aqui seu UserService ou Repository
    // private readonly IUserService _userService;

    public UserController(investify.Data.AppDbContext context, ILogger<UserController> logger, IConfiguration configuration) : base(context)
    {
        _logger = logger;
        _configuration = configuration;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
    {
        try
        {
            _logger.LogInformation("Attempting to register user: {Email}", registerDto.Email);

            if (string.IsNullOrWhiteSpace(registerDto.Email) || string.IsNullOrWhiteSpace(registerDto.Password))
            {
                _logger.LogWarning("Registration failed: Invalid input for {Email}", registerDto.Email);
                return BadRequest(new { message = "Email and password are required" });
            }

            var exists = await _context.Users.AnyAsync(u => u.Email == registerDto.Email);
            if (exists)
            {
                return Conflict(new { message = "User already exists" });
            }

            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var user = new User
            {
                Email = registerDto.Email,
                Name = registerDto.Name ?? registerDto.Email,
                Password = hashedPassword,
                Role = string.IsNullOrWhiteSpace(registerDto.Role) ? "User" : registerDto.Role,
                IsEmailVerified = false,
                CapitalDisponivel = registerDto.CapitalDisponivel,
                AreasInteresse = (registerDto.AreasInteresse ?? new List<int>()).Select(i => (AreaInteresse)i).ToList()
            };

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);

            return Ok(new { message = "User registered successfully", id = user.Id, role = user.Role });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user: {Email}", registerDto.Email);
            return StatusCode(500, new { message = "An error occurred while registering user" });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        try
        {
            _logger.LogInformation("Login attempt for user: {Email}", loginDto.Email);

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginDto.Email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password))
            {
                _logger.LogWarning("Login failed: Invalid credentials for {Email}", loginDto.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = GenerateJwtToken(user.Email, user.Id.ToString(), user.Role);

            _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);

            return Ok(new 
            { 
                token = token,
                email = user.Email,
                role = user.Role,
                expiresIn = 3600
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user: {Email}", loginDto.Email);
            return StatusCode(500, new { message = "An error occurred during login" });
        }
    }

    [Authorize]
    [HttpGet("profile")]
    public IActionResult GetProfile()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            _logger.LogInformation("Profile accessed by user: {Email}", email);

            return Ok(new 
            { 
                userId = userId,
                email = email,
                role = role,
                message = "Profile data retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving profile");
            return StatusCode(500, new { message = "An error occurred while retrieving profile" });
        }
    }

    private string GenerateJwtToken(string email, string userId, string role)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            new Claim(ClaimTypes.Role, role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var token = new JwtSecurityToken(
            issuer: jwtSettings["Issuer"],
            audience: jwtSettings["Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

// DTOs
public class RegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Name { get; set; }
    public string? Role { get; set; }
    public decimal CapitalDisponivel { get; set; }
    public List<int>? AreasInteresse { get; set; }
}

public class LoginDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class UpdateProfileDto
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
}