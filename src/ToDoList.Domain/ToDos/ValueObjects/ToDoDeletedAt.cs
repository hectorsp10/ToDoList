using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Domain.ToDos.ValueObjects
{
    public class ToDoDeletedAt
    {
        public DateTime? Value { get; }

        private ToDoDeletedAt(DateTime? value)
        {
            this.Value = value;
        }

        public static ToDoDeletedAt SetNow()
        {
            return new ToDoDeletedAt(DateTime.UtcNow);
        }

        public static ToDoDeletedAt SetDate(DateTime? value)
        {
            return new ToDoDeletedAt(value);
        }
    }
}
