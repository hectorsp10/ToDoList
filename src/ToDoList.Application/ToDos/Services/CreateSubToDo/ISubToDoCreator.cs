using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;

namespace ToDoList.Application.ToDos.Services.CreateSubToDo
{
    public interface ISubToDoCreator
    {
        Task<ToDoDto> SubToDoCreateAsync(SubToDoCreateCommand subToDoCreateCommand, CancellationToken cancellationToken);
    }
}
