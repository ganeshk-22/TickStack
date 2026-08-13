using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Application.Interfaces;
using TaskTracker.Domain.Entities;
using TaskTracker.Infrastructure.Persistence;

namespace TaskTracker.Infrastructure.Repositories
{
    public class TaskRepository: ITaskRepository
    {
        private readonly TaskTrackerDbContext _context;

        public TaskRepository(TaskTrackerDbContext context) {
            _context = context;
        }

        public async Task<IEnumerable<TaskItem>> GetAllAsync() {
            return await _context.Tasks.AsNoTracking().ToListAsync();
        }

        public async Task<TaskItem> GetByIdAsync(int id) {
            return await _context.Tasks.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<TaskItem> AddAsync(TaskItem task) {
            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task UpdateAsync(TaskItem task) {
            _context.Tasks.Update(task);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TaskItem task) {
            _context.Tasks.Remove(task);
            await _context.SaveChangesAsync();
        }
    }
}
