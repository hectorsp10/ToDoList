using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.ProposeSubToDos
{
    internal class SubToDoProposer : ISubToDoProposer
    {
        private readonly IToDoRepository toDoRepository;
        private readonly ISubToDoAIDataGenerator subToDoAIDataGenerator;

        public SubToDoProposer(IToDoRepository toDoRepository, ISubToDoAIDataGenerator subToDoGenerator)
        {
            this.toDoRepository = toDoRepository;
            this.subToDoAIDataGenerator = subToDoGenerator;
        }

        public async Task<List<SubToDoProposalDto>> SubToDoProposeAsync(Guid toDoId, CancellationToken cancellationToken)
        {
            ToDoId toDoIdEntity = ToDoId.From(toDoId);
            ToDoEntity? toDo = await toDoRepository.GetByIdAsync(toDoIdEntity, cancellationToken);

            if (toDo == null)
            {
                throw new ToDoNotFoundException($"To-Do with ID {toDoId} not found");
            }

            //toDo.EnsureCanBeSplit();

            List<SubToDoAIDataDTO> subToDosData = await subToDoAIDataGenerator.GenerateAsync(
                toDo.ToDoTitle.Value, toDo.ToDoDescription.Value, cancellationToken);

            List<SubToDoProposalDto> subToDoProposals = new List<SubToDoProposalDto>();
            foreach (SubToDoAIDataDTO subToDoData in subToDosData)
            {
                subToDoProposals.Add(new SubToDoProposalDto(
                    subToDoData.Title,
                    subToDoData.Description,
                    toDoId));
            }

            return subToDoProposals;
        }
    }
}
