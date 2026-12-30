using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.ToDos.Services.CreateSubToDo
{
    public sealed record SubToDoCreateCommand
    {
        public string Title { get; }
        public string? Description { get; }
        public Guid ToDoParentId { get; }

        public SubToDoCreateCommand(string title, string? description, Guid toDoParentId)
        {
            Title = title;
            Description = description;
            ToDoParentId = toDoParentId;
        }
    }
}
