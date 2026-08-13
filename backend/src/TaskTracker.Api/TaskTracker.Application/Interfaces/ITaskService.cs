using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Application.DTOs.Tasks;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Application.Interfaces
{
    public interface ITaskService
    {
        Task<IEnumerable<TaskResponse>> GetAllAsync();
        Task<TaskResponse?> GetByIdAsync(int id);
        Task<TaskResponse> CreateAsync(CreateTaskRequest request);
        Task<TaskResponse?> UpdateAsync(int id, UpdateTaskRequest request);
        Task<bool> DeleteAsync(int id);
        Task<bool> CompleteAsync(int id);
    }
}
