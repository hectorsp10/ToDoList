using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.Services.Update;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.SoftDelete
{
    internal class ToDoSoftDeleter : IToDoSoftDeleter
    {
        private readonly IToDoRepository toDoRepository;

        public ToDoSoftDeleter(IToDoRepository toDoRepository)
        {
            this.toDoRepository = toDoRepository;
        }

        public async Task<ToDoId> SoftDeleteAsync(Guid toDoId, CancellationToken cancellationToken)
        {
            ToDoEntity toDoEntity = await CheckToDoExists(toDoId, cancellationToken);

            await toDoRepository.SoftDeleteAsync(toDoEntity.ToDoId, cancellationToken);

            return toDoEntity.ToDoId;
        }

        private async Task<ToDoEntity> CheckToDoExists(Guid id, CancellationToken cancellationToken)
        {
            ToDoId toDoId = ToDoId.From(id);

            ToDoEntity? toDoEntity = await toDoRepository.GetByIdAsync(toDoId, cancellationToken);

            if (toDoEntity == null)
            {
                throw new ToDoNotFoundException($"To-Do with ID {toDoId} not found");
            }

            return toDoEntity;
        }
    }
}
