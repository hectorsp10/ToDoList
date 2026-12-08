using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;

namespace ToDoList.Application.ToDos.Services.Search
{
    public interface IToDoSearcher
    {
        Task<List<ToDoDto>> SearchAsync(ToDoSearchQuery toDoSearchQuery, CancellationToken cancellationToken);
    }
}
