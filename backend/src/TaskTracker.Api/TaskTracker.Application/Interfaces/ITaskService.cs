using TaskTracker.Application.DTOs.Tasks;

namespace TaskTracker.Application.Interfaces;

public interface ITaskService
{
    Task<IEnumerable<TaskResponse>> GetAllAsync(
        Guid userId, CancellationToken cancellationToken = default);

    Task<TaskResponse?> GetByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default);

    Task<TaskResponse> CreateAsync(
        Guid userId,
        CreateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<TaskResponse?> UpdateAsync(
        Guid userId,
        int id,
        UpdateTaskRequest request,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default);

    Task<bool> CompleteAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default);
}