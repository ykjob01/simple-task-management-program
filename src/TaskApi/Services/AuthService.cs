namespace TaskApi.Services;

using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TaskCore.DTOs;
using TaskCore.Entities;
using TaskCore.Interfaces;
using BCrypt.Net;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IConfiguration _configuration;

    public AuthService(IUserRepository userRepository, IConfiguration configuration)
    {
        _userRepository = userRepository;
        _configuration = configuration;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        // Check if username exists
        if (await _userRepository.UsernameExistsAsync(dto.Username))
        {
            throw new Exception("Username already exists");
        }

        // Check if email exists
        if (await _userRepository.EmailExistsAsync(dto.Email))
        {
            throw new Exception("Email already exists");
        }

        // Hash password
        var passwordHash = BCrypt.HashPassword(dto.Password);

        // Create user
        var user = new User
        {
            Username = dto.Username,
            Email = dto.Email,
            PasswordHash = passwordHash,
            Role = "USER"
        };

        await _userRepository.CreateAsync(user);

        // Generate token
        var token = GenerateJwtToken(user);

        return new AuthResponseDto(token, user.Username, user.Email, user.Role);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        // Get user
        var user = await _userRepository.GetByUsernameAsync(dto.Username);
        if (user == null)
        {
            throw new Exception("Invalid username or password");
        }

        // Verify password
        if (!BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new Exception("Invalid username or password");
        }

        // Generate token
        var token = GenerateJwtToken(user);

        return new AuthResponseDto(token, user.Username, user.Email, user.Role);
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("Jwt");
        var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role)
            }),
            Expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpireMinutes"]!)),
            Issuer = jwtSettings["Issuer"],
            Audience = jwtSettings["Audience"],
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature)
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}