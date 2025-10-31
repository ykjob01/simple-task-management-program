namespace TaskApi.Tests.IntegrationTests;

using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using TaskCore.DTOs;
using Xunit;

public class TasksControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public TasksControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var registerDto = new RegisterDto(
            Username: $"testuser_{Guid.NewGuid()}",
            Email: $"test_{Guid.NewGuid()}@example.com",
            Password: "Test123"
        );

        var response = await _client.PostAsJsonAsync("/api/auth/register", registerDto);
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDto>>();
        return result!.Data!.Token;
    }

    [Fact]
    public async Task CreateTask_WithValidData_ReturnsCreated()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        var taskDto = new TaskCreateDto("Test Task", "Description", null, 1);

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", taskDto);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.Equal("Test Task", result.Data.Title);
    }

    [Fact]
    public async Task CreateTask_WithoutAuth_ReturnsUnauthorized()
    {
        // Arrange
        var taskDto = new TaskCreateDto("Test Task", "Description", null, 1);

        // Act
        var response = await _client.PostAsJsonAsync("/api/tasks", taskDto);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetTasks_WithAuth_ReturnsTasksList()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create a task first
        await _client.PostAsJsonAsync("/api/tasks", new TaskCreateDto("Task 1", "Desc", null, 1));

        // Act
        var response = await _client.GetAsync("/api/tasks");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TaskResponseDto>>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.NotNull(result.Data);
        Assert.NotEmpty(result.Data.Items);
    }

    [Fact]
    public async Task GetTaskById_ValidId_ReturnsTask()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create a task
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", 
            new TaskCreateDto("Test Task", "Desc", null, 1));
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        var taskId = createResult!.Data!.Id;

        // Act
        var response = await _client.GetAsync($"/api/tasks/{taskId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("Test Task", result.Data!.Title);
    }

    [Fact]
    public async Task UpdateTask_ValidUpdate_ReturnsUpdatedTask()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create a task
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", 
            new TaskCreateDto("Original Title", "Desc", null, 1));
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        var taskId = createResult!.Data!.Id;

        var updateDto = new TaskUpdateDto("Updated Title", "Updated Desc", null, 2, true);

        // Act
        var response = await _client.PutAsJsonAsync($"/api/tasks/{taskId}", updateDto);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal("Updated Title", result.Data!.Title);
        Assert.True(result.Data.Completed);
    }

    [Fact]
    public async Task DeleteTask_ValidId_ReturnsSuccess()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create a task
        var createResponse = await _client.PostAsJsonAsync("/api/tasks", 
            new TaskCreateDto("Task to Delete", "Desc", null, 1));
        var createResult = await createResponse.Content.ReadFromJsonAsync<ApiResponse<TaskResponseDto>>();
        var taskId = createResult!.Data!.Id;

        // Act
        var response = await _client.DeleteAsync($"/api/tasks/{taskId}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<bool>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.True(result.Data);
    }

    [Fact]
    public async Task GetTasks_WithPagination_ReturnsPagedResults()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create multiple tasks
        for (int i = 1; i <= 5; i++)
        {
            await _client.PostAsJsonAsync("/api/tasks", 
                new TaskCreateDto($"Task {i}", "Desc", null, 1));
        }

        // Act
        var response = await _client.GetAsync("/api/tasks?page=1&pageSize=3");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TaskResponseDto>>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(3, result.Data!.Items.Count);
        Assert.Equal(1, result.Data.Page);
        Assert.Equal(3, result.Data.PageSize);
    }

    [Fact]
    public async Task GetTasks_WithFilter_ReturnsFilteredResults()
    {
        // Arrange
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        
        // Create tasks
        await _client.PostAsJsonAsync("/api/tasks", new TaskCreateDto("Task 1", "Desc", null, 1));
        
        // Get the task and mark it as completed
        var getResponse = await _client.GetAsync("/api/tasks");
        var getTasks = await getResponse.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TaskResponseDto>>>();
        var taskId = getTasks!.Data!.Items[0].Id;
        
        await _client.PutAsJsonAsync($"/api/tasks/{taskId}", 
            new TaskUpdateDto("Task 1", "Desc", null, 1, true));

        // Act
        var response = await _client.GetAsync("/api/tasks?completed=true");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        
        var result = await response.Content.ReadFromJsonAsync<ApiResponse<PagedResult<TaskResponseDto>>>();
        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.All(result.Data!.Items, task => Assert.True(task.Completed));
    }
}

