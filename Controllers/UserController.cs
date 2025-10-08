using investify.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace investify.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController: BaseController
{
    private readonly ILogger<UserController> _logger;
    private readonly IConfiguration _configuration;
    // Injete aqui seu UserService ou Repository
    // private readonly IUserService _userService;

    public UserController(ILogger<UserController> logger, IConfiguration configuration)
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

            // Validações
            if (string.IsNullOrWhiteSpace(registerDto.Email) || string.IsNullOrWhiteSpace(registerDto.Password))
            {
                _logger.LogWarning("Registration failed: Invalid input for {Email}", registerDto.Email);
                return BadRequest(new { message = "Email and password are required" });
            }

            // TODO: Verificar se o usuário já existe
            // TODO: Hash da senha (use BCrypt.Net-Next)
            // var hashedPassword = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            
            // TODO: Salvar usuário no banco
            // await _userService.CreateUserAsync(registerDto);

            _logger.LogInformation("User registered successfully: {Email}", registerDto.Email);
            
            return Ok(new { message = "User registered successfully" });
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

            // TODO: Buscar usuário no banco
            // var user = await _userService.GetUserByEmailAsync(loginDto.Email);
            
            // TODO: Verificar senha (use BCrypt.Net-Next)
            // if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            // {
            //     _logger.LogWarning("Login failed: Invalid credentials for {Email}", loginDto.Email);
            //     return Unauthorized(new { message = "Invalid credentials" });
            // }

            // Simulação - remova após implementar a lógica real
            if (loginDto.Email != "admin@example.com" || loginDto.Password != "admin")
            {
                _logger.LogWarning("Login failed: Invalid credentials for {Email}", loginDto.Email);
                return Unauthorized(new { message = "Invalid credentials" });
            }

            var token = GenerateJwtToken(loginDto.Email, "user-id-123");
            
            _logger.LogInformation("User logged in successfully: {Email}", loginDto.Email);
            
            return Ok(new 
            { 
                token = token,
                email = loginDto.Email,
                expiresIn = 3600 // 1 hora em segundos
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

            _logger.LogInformation("Profile accessed by user: {Email}", email);

            // TODO: Buscar dados completos do usuário no banco
            // var user = await _userService.GetUserByIdAsync(userId);

            return Ok(new 
            { 
                userId = userId,
                email = email,
                message = "Profile data retrieved successfully"
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving profile");
            return StatusCode(500, new { message = "An error occurred while retrieving profile" });
        }
    }

    [Authorize]
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto updateDto)
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            _logger.LogInformation("Updating profile for user: {Email}", email);

            // TODO: Atualizar dados do usuário
            // await _userService.UpdateUserAsync(userId, updateDto);

            _logger.LogInformation("Profile updated successfully for user: {Email}", email);

            return Ok(new { message = "Profile updated successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating profile");
            return StatusCode(500, new { message = "An error occurred while updating profile" });
        }
    }

    [Authorize]
    [HttpDelete("account")]
    public async Task<IActionResult> DeleteAccount()
    {
        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;

            _logger.LogWarning("Account deletion requested by user: {Email}", email);

            // TODO: Deletar usuário do banco
            // await _userService.DeleteUserAsync(userId);

            _logger.LogInformation("Account deleted successfully for user: {Email}", email);

            return Ok(new { message = "Account deleted successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting account");
            return StatusCode(500, new { message = "An error occurred while deleting account" });
        }
    }

    private string GenerateJwtToken(string email, string userId)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey not configured");
        
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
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
// DTOs - coloque no final do arquivo UserController.cs
public class RegisterDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Name { get; set; }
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