using Microsoft.AspNetCore.Mvc;

namespace TaskApi.Controllers;

/// <summary>
/// Hello World Controller - API đơn giản để test
/// Ôn tập: OOP, Collections, Exception Handling trong C#
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase
{
    private readonly ILogger<HelloController> _logger;

    // Constructor - OOP: Dependency Injection
    public HelloController(ILogger<HelloController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// GET: api/hello
    /// Endpoint đơn giản nhất - Hello World
    /// </summary>
    [HttpGet]
    public IActionResult Get()
    {
        _logger.LogInformation("Hello World endpoint called");
        return Ok(new
        {
            message = "Hello World from ASP.NET Core!",
            timestamp = DateTime.UtcNow,
            version = "1.0.0"
        });
    }

    /// <summary>
    /// GET: api/hello/{name}
    /// Chào tên cụ thể
    /// </summary>
    [HttpGet("{name}")]
    public IActionResult GetWithName(string name)
    {
        try
        {
            // Exception Handling: Validate input
            if (string.IsNullOrWhiteSpace(name))
            {
                return BadRequest(new { error = "Name cannot be empty" });
            }

            _logger.LogInformation($"Hello endpoint called with name: {name}");
            
            return Ok(new
            {
                message = $"Hello, {name}!",
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in GetWithName");
            return StatusCode(500, new { error = "Internal server error" });
        }
    }

    /// <summary>
    /// GET: api/hello/info
    /// Thông tin về hệ thống - Collections
    /// </summary>
    [HttpGet("info")]
    public IActionResult GetInfo()
    {
        // Collections: List, Dictionary
        var technologies = new List<string>
        {
            "ASP.NET Core 8.0",
            "C# 12",
            "Entity Framework Core",
            "SQL Server",
            "Docker"
        };

        var info = new Dictionary<string, object>
        {
            { "project", "Task Management System" },
            { "version", "1.0.0" },
            { "technologies", technologies },
            { "endpoints", GetEndpointsList() },
            { "serverTime", DateTime.UtcNow }
        };

        return Ok(info);
    }

    /// <summary>
    /// POST: api/hello/echo
    /// Echo message - nhận và trả về dữ liệu
    /// </summary>
    [HttpPost("echo")]
    public IActionResult Echo([FromBody] EchoRequest request)
    {
        try
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
            {
                return BadRequest(new { error = "Message is required" });
            }

            return Ok(new
            {
                originalMessage = request.Message,
                echoMessage = $"Echo: {request.Message}",
                length = request.Message.Length,
                timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in Echo");
            return StatusCode(500, new { error = ex.Message });
        }
    }

    /// <summary>
    /// GET: api/hello/test-exception
    /// Test exception handling
    /// </summary>
    [HttpGet("test-exception")]
    public IActionResult TestException()
    {
        try
        {
            // Intentionally throw exception for testing
            throw new InvalidOperationException("This is a test exception");
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Test exception caught");
            return BadRequest(new
            {
                error = "InvalidOperationException",
                message = ex.Message,
                handled = true
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error");
            return StatusCode(500, new { error = "Unexpected error occurred" });
        }
    }

    // Private helper method - OOP: Encapsulation
    private List<string> GetEndpointsList()
    {
        return new List<string>
        {
            "GET /api/hello - Hello World",
            "GET /api/hello/{name} - Hello with name",
            "GET /api/hello/info - System info",
            "POST /api/hello/echo - Echo message",
            "GET /api/hello/test-exception - Test exception"
        };
    }
}

// DTO for Echo endpoint - OOP: Class
public class EchoRequest
{
    public string Message { get; set; } = string.Empty;
}

