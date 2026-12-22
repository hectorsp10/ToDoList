using ToDoList.Application.ToDos.DTOs;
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
            ToDoId toDoIdValueObject = ToDoId.From(toDoId);
            var toDoEntity = await toDoRepository.GetByIdAsync(toDoIdValueObject, cancellationToken);

            if (toDoEntity == null)
            {
                throw new ToDoNotFoundException($"ToDo with ID {toDoIdValueObject.Value} not found.");
            }

            return ToDoDto.FromEntity(toDoEntity);
        }
    }
}
