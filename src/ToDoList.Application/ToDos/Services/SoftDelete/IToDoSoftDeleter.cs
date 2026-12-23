using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.SoftDelete
{
    public interface IToDoSoftDeleter
    {
        Task<ToDoId> SoftDeleteAsync(Guid toDoId, CancellationToken cancellationToken);
    }
}
