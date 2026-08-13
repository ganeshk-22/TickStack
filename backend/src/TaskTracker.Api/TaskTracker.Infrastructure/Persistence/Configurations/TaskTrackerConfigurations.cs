using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskTracker.Domain.Entities;

namespace TaskTracker.Infrastructure.Persistence.Configurations
{
    public class TaskTrackerConfigurations:IEntityTypeConfiguration<TaskItem>
    {
        public void Confiure(EntityTypeBuilder<TaskItem> builder)
        {
            builder.ToTable("Tasks");
            builder.HasKey(x=>x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);

            builder.Property(x => x.Descripiton).HasMaxLength(1000);

            builder.Property(x => x.Status).IsRequired();

            builder.Property(x => x.Priority).IsRequired();

            builder.Property(x=>x.CreateAt).IsRequired();
        }
    }
}
