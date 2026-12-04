using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.ToDos.Services.Update
{
    public sealed record ToDoUpdateCommand
    {
        public Guid Id { get; }
        public string Title { get; }
        public string? Description { get; }
        public ToDoStatusEnum Status { get; }
        public DateTime? DueDate { get; }

        public ToDoUpdateCommand(
            Guid id, 
            string title, 
            string? description, 
            ToDoStatusEnum status, 
            DateTime? dueDate)
        {
            Id = id;
            Title = title;
            Description = description;
            Status = status;
            DueDate = dueDate;
        }
    }
}
