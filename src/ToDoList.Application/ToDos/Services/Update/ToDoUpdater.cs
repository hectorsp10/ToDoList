using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.Update
{
    public class ToDoUpdater : IToDoUpdater
    {
        private readonly IToDoRepository toDoRepository;

        public ToDoUpdater(IToDoRepository toDoRepository)
        {
            this.toDoRepository = toDoRepository;
        }

        public async Task<ToDoDto> UpdateAsync(ToDoUpdateCommand toDoUpdateCommand, CancellationToken cancellationToken)
        {
            ToDoEntity toUpdateToDoEntity = await CheckToDoExists(toDoUpdateCommand, cancellationToken);

            toUpdateToDoEntity.UpdateTitle(toDoUpdateCommand.Title);
            if (!string.IsNullOrEmpty(toDoUpdateCommand.Description))
            {
                toUpdateToDoEntity.UpdateDescription(toDoUpdateCommand.Description);
            }
            if(toDoUpdateCommand.DueDate.HasValue)
            {
                toUpdateToDoEntity.UpdateDueDate(toDoUpdateCommand.DueDate.Value);
            }
            toUpdateToDoEntity.UpdateStatus(toDoUpdateCommand.Status);

            await toDoRepository.UpdateAsync(toUpdateToDoEntity, cancellationToken);
            return ToDoDto.FromEntity(toUpdateToDoEntity);
        }

        private async Task<ToDoEntity> CheckToDoExists(ToDoUpdateCommand toDoUpdateCommand, CancellationToken cancellationToken)
        {
            ToDoId toDoId = ToDoId.From(toDoUpdateCommand.Id);

            ToDoEntity? toDoEntity = await toDoRepository.GetByIdAsync(toDoId, cancellationToken);

            if (toDoEntity == null)
            {
                throw new ToDoNotFoundException($"To-Do with ID {toDoId} not found");
            }

            return toDoEntity;
        }
    }
}
