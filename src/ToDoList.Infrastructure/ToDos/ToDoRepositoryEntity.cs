using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Infrastructure.ToDos
{
    public class ToDoRepositoryEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public int Status { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? DeletedAt { get; set; }
        public Guid? ToDoParentId { get; set; } 
    }
}
