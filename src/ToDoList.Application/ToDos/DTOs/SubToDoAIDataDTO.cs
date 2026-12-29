using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.ToDos.DTOs
{
    public sealed record SubToDoAIDataDTO(
        string Title,
        string? Description);
}
