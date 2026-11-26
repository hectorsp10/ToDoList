using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Infrastructure.ToDos
{
    public class ToDoRepositoryEntityConfiguration : IEntityTypeConfiguration<ToDoRepositoryEntity>
    {
        public void Configure(EntityTypeBuilder<ToDoRepositoryEntity> builder)
        {
            builder.ToTable("ToDos");
            builder.HasKey(t => t.Id);
            builder.Property(t => t.Title).HasMaxLength(ToDoTitle.MaxLength);
            builder.Property(t => t.Description).HasMaxLength(ToDoDescription.MaxLength);
            builder.Property(t => t.Status).IsRequired();
        }
    }
}
