using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Infrastructure.ToDos
{
    public static class ToDoMapper
    {
        public static ToDoRepositoryEntity ToRepositoryEntity(ToDoEntity entity)
        {
            return new ToDoRepositoryEntity
            {
                Id = entity.ToDoId.Value,
                Title = entity.ToDoTitle.Value,
                Description = entity.ToDoDescription.Value,
                Status = (int)entity.ToDoStatus.Value,
                CreationDate = entity.ToDoCreationDate.Value,
                DueDate = entity.ToDoDueDate.Value,
                ToDoParentId = entity.ToDoParentId.Value
            };
        }

        public static ToDoEntity ToEntity(ToDoRepositoryEntity repositoryEntity)
        {
            return ToDoEntity.RestoreEntity(
                ToDoId.From(repositoryEntity.Id),
                ToDoTitle.SetTitle(repositoryEntity.Title),
                ToDoDescription.SetDescription(repositoryEntity.Description),
                ToDoStatus.SetStatus((ToDoStatusEnum)repositoryEntity.Status),
                ToDoCreationDate.SetDate(repositoryEntity.CreationDate),
                ToDoDueDate.SetDate(repositoryEntity.DueDate),
                ToDoDeletedAt.SetDate(repositoryEntity.DeletedAt),
                ToDoParentId.SetGuid(repositoryEntity.ToDoParentId)
            );
        }
    }
}
