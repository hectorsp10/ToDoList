using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;

namespace ToDoList.Application.ToDos.Services.ProposeSubToDos
{
    public interface ISubToDoAIDataGenerator
    {
        Task<List<SubToDoAIDataDTO>> GenerateAsync(
            string title, string? description, CancellationToken cancellationToken);
    }
}
