using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.Get
{
    internal class ToDoGetter : IToDoGetter
    {
        private readonly IToDoRepository toDoRepository;

        public ToDoGetter(IToDoRepository toDoRepository)
        {
            this.toDoRepository = toDoRepository;
        }

        public async Task<ToDoDto> GetAsync(Guid toDoId, CancellationToken cancellationToken)
        {
            ToDoEntity toDoEntity = await CheckToDoExists(toDoId, cancellationToken);

            return ToDoDto.FromEntity(toDoEntity);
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
