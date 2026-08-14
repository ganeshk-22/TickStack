using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;
using TaskStatus = TaskTracker.Domain.Enums.TaskStatus;
using Microsoft.Extensions.Logging;

namespace TaskTracker.Application.Services
{
    public class TaskService: ITaskService
    {
        private readonly ITaskRepository _repository;
        private readonly ILogger<TaskService> _logger;
        public TaskService(ITaskRepository repository,ILogger<TaskService> logger) {
            _repository = repository;
            _logger = logger;
        }

        public TaskResponse MapToResponse(TaskItem task) {
            return new TaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                Description=task.Description,
                Status=task.Status,
                Priority=task.Priority,
                DueDate=task.DueDate,
                CreatedAt=task.CreatedAt,
                UpdatedAt=task.UpdatedAt
            };
        }
        public async Task<IEnumerable<TaskResponse>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return tasks.Select(MapToResponse);
        }

        public async Task<TaskResponse> GetByIdAsync(int id) {
            _logger.LogInformation("Fetching task with Id {TaskId}",id);

            var task = await _repository.GetByIdAsync(id);
            if (task == null)
            {
                _logger.LogWarning("Task with Id {TaskId} was not found",id);
                return null;
            }

            return MapToResponse(task);
        } 

        public async Task<TaskResponse> CreateAsync(CreateTaskRequest request) {

            _logger.LogInformation("Creating task with title {Title}", request.Title);
            var task = new TaskItem
            {
                Title = request.Title,
                Description = request.Description,
                Priority = request.Priority,
                DueDate = request.DueDate,
                Status=TaskStatus.Pending,
                CreatedAt=DateTime.UtcNow
            };

            await _repository.AddAsync(task);

            _logger.LogInformation("Task created successfully with Id {TaskId}",task.Id);
            return MapToResponse(task);
        }

        public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request) {
            _logger.LogInformation("Updating task with Id {TaskId}",id);
            var task = await _repository.GetByIdAsync(id);

            if (task == null)
            {
                _logger.LogWarning("Cannot update task. Task with Id {TaskId} was not found",id);
                return null;
            }

            task.Title = request.Title;
            task.Description = request.Description;
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            _logger.LogInformation("Task with Id {TaskId} updated successfully", id);

            return MapToResponse(task);
        }

        public async Task<bool> DeleteAsync(int id) {
            _logger.LogInformation("Deleting task with Id {TaskId}",id);

            var task = await _repository.GetByIdAsync(id);
            if (task == null)
            {
                _logger.LogWarning("Cannot delete task. Task with Id {TaskId} was not found",id);
                return false;
            }

            await _repository.DeleteAsync(task);
            _logger.LogInformation("Task with Id {TaskId} deleted successfully",id);
            return true;
        }

        public async Task<bool> CompleteAsync(int id) {
            _logger.LogInformation("Completing task with Id {TaskId}",id);
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
            {
                _logger.LogWarning("Cannot complete task. Task with Id {TaskId} was not found",id);
                return false;
            }

            task.Status = TaskStatus.Completed;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            _logger.LogInformation("Task with Id {TaskId} marked as completed",id);
            return true;
        }
    }
}
