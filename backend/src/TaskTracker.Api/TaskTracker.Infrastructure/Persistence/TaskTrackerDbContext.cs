using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Domain.Entities;
namespace TaskTracker.Infrastructure.Persistence
{
    public class TaskTrackerDbContext:DbContext
    {
        public TaskTrackerDbContext(DbContextOptions<TaskTrackerDbContext> options) : base(options)
        { 
        }

        public DbSet<TaskItem> Tasks => Set<TaskItem>();
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TaskTrackerDbContext).Assembly);
        }
    }
}
