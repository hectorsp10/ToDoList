using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.CreateSubToDo;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.ProposeSubToDos
{
    public interface ISubToDoProposer
    {
        Task<List<SubToDoProposalDto>> SubToDoProposeAsync(Guid toDoId, CancellationToken cancellationToken);
    }
}
