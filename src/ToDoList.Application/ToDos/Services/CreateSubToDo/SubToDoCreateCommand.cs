using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.ToDos.Services.CreateSubToDo
{
    public sealed record SubToDoCreateCommand
    {
        public string Title { get; }
        public string? Description { get; }
        public DateTime? DueDate { get; }
        public Guid ToDoParentId { get; }

        public SubToDoCreateCommand(string title, string? description, DateTime? dueDate, Guid toDoParentId)
        {
            Title = title;
            Description = description;
            DueDate = dueDate;
            ToDoParentId = toDoParentId;
        }
    }
}
