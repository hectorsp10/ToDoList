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
            builder.HasQueryFilter(t => t.DeletedAt == null); // Ignores soft-deleted entities in every query, excluding those that have been deleted (where DeletedAt is not null)
            builder.HasOne<ToDoRepositoryEntity>()
                .WithMany()
                .HasForeignKey(t => t.ToDoParentId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
