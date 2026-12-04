using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;

namespace ToDoList.Application.ToDos.Services.Update
{
    public interface IToDoUpdater
    {
        Task<ToDoDto> UpdateAsync(ToDoUpdateCommand toDoUpdateCommand, CancellationToken cancellationToken);
    }
}
