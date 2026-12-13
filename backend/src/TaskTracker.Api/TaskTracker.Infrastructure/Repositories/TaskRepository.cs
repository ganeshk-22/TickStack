using Microsoft.EntityFrameworkCore;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.Infrastructure.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskTrackerDbContext _context;

    public TaskRepository(TaskTrackerDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync(
        Guid userId, CancellationToken cancellationToken = default)
    {
        // Filter in the database so users can only read their own tasks.
        return await _context.Tasks
            .AsNoTracking()
            .Where(task => task.UserId == userId)
            .OrderBy(task => task.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskItem?> GetByIdAsync(
        Guid userId, int id, CancellationToken cancellationToken = default)
    {
        return await _context.Tasks
            .FirstOrDefaultAsync(
                task => task.Id == id && task.UserId == userId,
                cancellationToken);
    }

    public async Task<TaskItem> AddAsync(
        Guid userId, TaskItem task, CancellationToken cancellationToken = default)
    {
        if (task.UserId != userId)
        {
            throw new InvalidOperationException(
                "The task owner does not match the authenticated user.");
        }

        await _context.Tasks.AddAsync(task, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return task;
    }

    public async Task UpdateAsync(
        Guid userId, TaskItem task, CancellationToken cancellationToken = default)
    {
        if (task.UserId != userId)
        {
            throw new InvalidOperationException(
                "The task owner does not match the authenticated user.");
        }

        _context.Tasks.Update(task);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(
        Guid userId, TaskItem task, CancellationToken cancellationToken = default)
    {
        if (task.UserId != userId)
        {
            throw new InvalidOperationException(
                "The task owner does not match the authenticated user.");
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync(cancellationToken);
    }
}