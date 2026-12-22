using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.Get
{
    public interface IToDoGetter
    {
        Task<ToDoDto> GetAsync(ToDoId toDoId, CancellationToken cancellationToken);
    }
}
