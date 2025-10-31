namespace TaskApi.Tests.UnitTests;

using AutoMapper;
using Moq;
using TaskApi.Services;
using TaskCore.DTOs;
using TaskCore.Entities;
using TaskCore.Interfaces;
using Xunit;

public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _mockRepo;
    private readonly Mock<IMapper> _mockMapper;
    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _mockRepo = new Mock<ITaskRepository>();
        _mockMapper = new Mock<IMapper>();
        _service = new TaskService(_mockRepo.Object, _mockMapper.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_ValidDto_ReturnsTaskResponseDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var dto = new TaskCreateDto("Test Task", "Description", null, 1);
        var taskItem = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            Description = dto.Description,
            Priority = dto.Priority,
            UserId = userId,
            User = new User { Id = userId, Username = "testuser", Email = "test@test.com", PasswordHash = "hash", Role = "USER" }
        };
        var expectedResponse = new TaskResponseDto
        {
            Id = taskItem.Id,
            Title = taskItem.Title,
            Description = taskItem.Description,
            CreatedAt = taskItem.CreatedAt,
            Deadline = taskItem.Deadline,
            Completed = taskItem.Completed,
            Priority = taskItem.Priority,
            UserId = taskItem.UserId,
            Username = "testuser"
        };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<TaskItem>()))
            .ReturnsAsync(taskItem);
        _mockRepo.Setup(r => r.GetByIdAsync(taskItem.Id))
            .ReturnsAsync(taskItem);
        _mockMapper.Setup(m => m.Map<TaskResponseDto>(taskItem))
            .Returns(expectedResponse);

        // Act
        var result = await _service.CreateTaskAsync(userId, dto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResponse.Title, result.Title);
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ValidId_ReturnsTaskResponseDto()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test Task",
            UserId = userId,
            User = new User { Id = userId, Username = "testuser", Email = "test@test.com", PasswordHash = "hash", Role = "USER" }
        };
        var expectedResponse = new TaskResponseDto
        {
            Id = taskId,
            Title = "Test Task",
            UserId = userId,
            Username = "testuser"
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _mockMapper.Setup(m => m.Map<TaskResponseDto>(task)).Returns(expectedResponse);

        // Act
        var result = await _service.GetTaskByIdAsync(taskId, userId, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResponse.Title, result.Title);
    }

    [Fact]
    public async Task GetTaskByIdAsync_UserNotOwner_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var differentUserId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Test",
            UserId = differentUserId,
            User = new User { Id = differentUserId, Username = "other", Email = "other@test.com", PasswordHash = "hash", Role = "USER" }
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId))
            .ReturnsAsync(task);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.GetTaskByIdAsync(taskId, userId, false)
        );
    }

    [Fact]
    public async Task GetTaskByIdAsync_TaskNotFound_ThrowsException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync((TaskItem?)null);

        // Act & Assert
        await Assert.ThrowsAsync<Exception>(
            () => _service.GetTaskByIdAsync(taskId, userId, false)
        );
    }

    [Fact]
    public async Task GetTaskByIdAsync_AdminUser_CanAccessAnyTask()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var adminUserId = Guid.NewGuid();
        var taskOwnerId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Other User Task",
            UserId = taskOwnerId,
            User = new User { Id = taskOwnerId, Username = "taskowner", Email = "owner@test.com", PasswordHash = "hash", Role = "USER" }
        };
        var expectedResponse = new TaskResponseDto
        {
            Id = taskId,
            Title = "Other User Task",
            UserId = taskOwnerId,
            Username = "taskowner"
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _mockMapper.Setup(m => m.Map<TaskResponseDto>(task)).Returns(expectedResponse);

        // Act
        var result = await _service.GetTaskByIdAsync(taskId, adminUserId, true);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResponse.Title, result.Title);
    }

    [Fact]
    public async Task UpdateTaskAsync_ValidUpdate_ReturnsUpdatedTask()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Old Title",
            UserId = userId,
            User = new User { Id = userId, Username = "testuser", Email = "test@test.com", PasswordHash = "hash", Role = "USER" }
        };
        var updateDto = new TaskUpdateDto("Updated Title", "Updated Description", null, 2, true);
        var expectedResponse = new TaskResponseDto
        {
            Id = taskId,
            Title = "Updated Title",
            UserId = userId,
            Username = "testuser"
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _mockRepo.Setup(r => r.UpdateAsync(It.IsAny<TaskItem>())).ReturnsAsync(task);
        _mockMapper.Setup(m => m.Map<TaskResponseDto>(task)).Returns(expectedResponse);

        // Act
        var result = await _service.UpdateTaskAsync(taskId, userId, updateDto, false);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(expectedResponse.Title, result.Title);
        _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>()), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_ValidDelete_ReturnsTrue()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Task to Delete",
            UserId = userId,
            User = new User { Id = userId, Username = "testuser", Email = "test@test.com", PasswordHash = "hash", Role = "USER" }
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);
        _mockRepo.Setup(r => r.DeleteAsync(taskId)).ReturnsAsync(true);

        // Act
        var result = await _service.DeleteTaskAsync(taskId, userId, false);

        // Assert
        Assert.True(result);
        _mockRepo.Verify(r => r.DeleteAsync(taskId), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_UserNotOwner_ThrowsUnauthorizedAccessException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var differentUserId = Guid.NewGuid();
        var task = new TaskItem
        {
            Id = taskId,
            Title = "Other User Task",
            UserId = differentUserId,
            User = new User { Id = differentUserId, Username = "other", Email = "other@test.com", PasswordHash = "hash", Role = "USER" }
        };

        _mockRepo.Setup(r => r.GetByIdAsync(taskId)).ReturnsAsync(task);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _service.DeleteTaskAsync(taskId, userId, false)
        );
    }
}