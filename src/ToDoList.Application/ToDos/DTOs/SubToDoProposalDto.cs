using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.DTOs
{
    public sealed record SubToDoProposalDto(
        string Title,
        string? Description,
        Guid ParentId);
}
