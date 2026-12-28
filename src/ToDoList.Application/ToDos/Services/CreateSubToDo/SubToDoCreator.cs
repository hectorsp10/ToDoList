using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.CreateSubToDo
{
    internal class SubToDoCreator : ISubToDoCreator
    {
        private readonly IToDoRepository toDoRepository;

        public SubToDoCreator(IToDoRepository toDoRepository)
        {
            this.toDoRepository = toDoRepository;
        }

        public async Task<ToDoDto> SubToDoCreateAsync(SubToDoCreateCommand subToDoCreateCommand, CancellationToken cancellationToken)
        {
            ToDoEntity toDoParentEntity = await EnsureParentExists(subToDoCreateCommand.ToDoParentId, cancellationToken);
            await EnsureParentIsNotDeleted(toDoParentEntity);


            ToDoEntity toDoEntity = ToDoEntity.CreateWithParent(
                subToDoCreateCommand.Title,
                subToDoCreateCommand.Description,
                subToDoCreateCommand.DueDate,
                subToDoCreateCommand.ToDoParentId
            );

            await toDoRepository.CreateAsync(toDoEntity, cancellationToken);

            return ToDoDto.FromEntity(toDoEntity);
        }

        private async Task<ToDoEntity> EnsureParentExists(Guid toDoParentId, CancellationToken cancellationToken)
        {
            ToDoId parentId = ToDoId.From(toDoParentId);

            ToDoEntity? toDoParentEntity = await toDoRepository.GetByIdAsync(parentId, cancellationToken);

            if (toDoParentEntity == null)
            {
                throw new ToDoNotFoundException($"To-Do parent with ID {parentId} not found");
            }
            return toDoParentEntity;
        }

        private async Task EnsureParentIsNotDeleted(ToDoEntity toDoParentEntity)
        {
            if (toDoParentEntity.ToDoDeletedAt != null)
            {
                throw new ToDoDeletedException($"To-Do parent with ID {toDoParentEntity.ToDoId} is deleted");
            }
        }
    }
}
