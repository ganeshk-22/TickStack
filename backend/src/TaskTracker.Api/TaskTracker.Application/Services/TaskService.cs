using Microsoft.Extensions.Logging;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;
using TaskStatus = TaskTracker.Domain.Enums.TaskStatus;

namespace TaskTracker.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        ITaskRepository repository,
        ILogger<TaskService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<IEnumerable<TaskResponse>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var tasks = await _repository.GetAllAsync(
            userId,
            cancellationToken);

        return tasks.Select(MapToResponse);
    }

    public async Task<TaskResponse?> GetByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Fetching task {TaskId} for user {UserId}",
            id,
            userId);

        var task = await _repository.GetByIdAsync(
            userId,
            id,
            cancellationToken);

        if (task is null)
        {
            _logger.LogWarning(
                "Task {TaskId} was not found for user {UserId}",
                id,
                userId);

            return null;
        }

        return MapToResponse(task);
    }

    public async Task<TaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Creating task for user {UserId}",
            userId);

        var task = new TaskItem
        {
            UserId = userId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            Status = TaskStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(
            userId,
            task,
            cancellationToken);

        return MapToResponse(task);
    }

    public async Task<TaskResponse?> UpdateAsync(
        Guid userId,
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(
            userId,
            id,
            cancellationToken);

        if (task is null)
        {
            return null;
        }

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(
            userId,
            task,
            cancellationToken);

        return MapToResponse(task);
    }

    public async Task<bool> DeleteAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(
            userId,
            id,
            cancellationToken);

        if (task is null)
        {
            return false;
        }

        await _repository.DeleteAsync(
            userId,
            task,
            cancellationToken);

        return true;
    }

    public async Task<bool> CompleteAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default)
    {
        var task = await _repository.GetByIdAsync(
            userId,
            id,
            cancellationToken);

        if (task is null)
        {
            return false;
        }

        task.Status = TaskStatus.Completed;
        task.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(
            userId,
            task,
            cancellationToken);

        return true;
    }

    private static TaskResponse MapToResponse(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}