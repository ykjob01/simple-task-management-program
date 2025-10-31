namespace TaskApi.Tests.UnitTests;

using Microsoft.Extensions.Configuration;
using Moq;
using TaskApi.Services;
using TaskCore.DTOs;
using TaskCore.Entities;
using TaskCore.Interfaces;
using Xunit;

public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _mockUserRepo;
    private readonly Mock<IConfiguration> _mockConfig;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockUserRepo = new Mock<IUserRepository>();
        _mockConfig = new Mock<IConfiguration>();
        
        // Setup JWT configuration
        var jwtSection = new Mock<IConfigurationSection>();
        jwtSection.Setup(x => x["Key"]).Returns("this_is_a_very_long_secret_key_for_jwt_token_generation_minimum_32_characters");
        jwtSection.Setup(x => x["Issuer"]).Returns("TaskManagementApi");
        jwtSection.Setup(x => x["Audience"]).Returns("TaskManagementApiUsers");
        jwtSection.Setup(x => x["ExpireMinutes"]).Returns("1440");
        
        _mockConfig.Setup(x => x.GetSection("Jwt")).Returns(jwtSection.Object);
        
        _authService = new AuthService(_mockUserRepo.Object, _mockConfig.Object);
    }

    [Fact]
    public async Task RegisterAsync_ValidData_ReturnsAuthResponse()
    {
        // Arrange
        var registerDto = new RegisterDto("testuser", "test@example.com", "Test123");
        _mockUserRepo.Setup(r => r.UsernameExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockUserRepo.Setup(r => r.EmailExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockUserRepo.Setup(r => r.CreateAsync(It.IsAny<User>())).ReturnsAsync(new User());

        // Act
        var result = await _authService.RegisterAsync(registerDto);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("testuser", result.Username);
        Assert.Equal("test@example.com", result.Email);
        Assert.Equal("USER", result.Role);
    }

    [Fact]
    public async Task RegisterAsync_ExistingUsername_ThrowsException()
    {
        // Arrange
        var registerDto = new RegisterDto("existinguser", "test@example.com", "Test123");
        _mockUserRepo.Setup(r => r.UsernameExistsAsync("existinguser")).ReturnsAsync(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _authService.RegisterAsync(registerDto)
        );
        Assert.Equal("Username already exists", exception.Message);
    }

    [Fact]
    public async Task RegisterAsync_ExistingEmail_ThrowsException()
    {
        // Arrange
        var registerDto = new RegisterDto("newuser", "existing@example.com", "Test123");
        _mockUserRepo.Setup(r => r.UsernameExistsAsync(It.IsAny<string>())).ReturnsAsync(false);
        _mockUserRepo.Setup(r => r.EmailExistsAsync("existing@example.com")).ReturnsAsync(true);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _authService.RegisterAsync(registerDto)
        );
        Assert.Equal("Email already exists", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
    {
        // Arrange
        var password = "Test123";
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Email = "test@example.com",
            PasswordHash = passwordHash,
            Role = "USER"
        };
        
        var loginDto = new LoginDto("testuser", password);
        _mockUserRepo.Setup(r => r.GetByUsernameAsync("testuser")).ReturnsAsync(user);

        // Act
        var result = await _authService.LoginAsync(loginDto);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Token);
        Assert.Equal("testuser", result.Username);
        Assert.Equal("test@example.com", result.Email);
    }

    [Fact]
    public async Task LoginAsync_InvalidUsername_ThrowsException()
    {
        // Arrange
        var loginDto = new LoginDto("nonexistent", "Test123");
        _mockUserRepo.Setup(r => r.GetByUsernameAsync("nonexistent")).ReturnsAsync((User?)null);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _authService.LoginAsync(loginDto)
        );
        Assert.Equal("Invalid username or password", exception.Message);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ThrowsException()
    {
        // Arrange
        var user = new User
        {
            Username = "testuser",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPassword")
        };
        
        var loginDto = new LoginDto("testuser", "WrongPassword");
        _mockUserRepo.Setup(r => r.GetByUsernameAsync("testuser")).ReturnsAsync(user);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<Exception>(
            () => _authService.LoginAsync(loginDto)
        );
        Assert.Equal("Invalid username or password", exception.Message);
    }
}

