using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces;

public interface ITaskRepository
{
    Task<IEnumerable<TaskItem>> GetAllAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAsync(
        Guid userId,
        int id,
        CancellationToken cancellationToken = default);

    Task<TaskItem> AddAsync(
        Guid userId,
        TaskItem task,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Guid userId,
        TaskItem task,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid userId,
        TaskItem task,
        CancellationToken cancellationToken = default);
}