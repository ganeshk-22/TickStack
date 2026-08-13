using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;
using TaskStatus = TaskTracker.Domain.Enums.TaskStatus;

namespace TaskTracker.Application.Services
{
    public class TaskService: ITaskService
    {
        private readonly ITaskRepository _repository;
        public TaskService(ITaskRepository repository) { _repository = repository; }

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
            var task = await _repository.GetByIdAsync(id);
            return task ==null?null:MapToResponse(task);
        } 

        public async Task<TaskResponse> CreateAsync(CreateTaskRequest request) {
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
            return MapToResponse(task);
        }

        public async Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request) {
            var task = await _repository.GetByIdAsync(id);

            if (task == null) return null;

            task.Title = request.Title;
            task.Description = request.Description;
            task.Status = request.Status;
            task.Priority = request.Priority;
            task.DueDate = request.DueDate;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            return MapToResponse(task);
        }

        public async Task<bool> DeleteAsync(int id) {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;

            await _repository.DeleteAsync(task);
            return true;
        }

        public async Task<bool> CompleteAsync(int id) {
            var task = await _repository.GetByIdAsync(id);
            if (task == null) return false;

            task.Status = TaskStatus.Completed;
            task.UpdatedAt = DateTime.UtcNow;

            await _repository.UpdateAsync(task);
            return true;
        }
    }
}
