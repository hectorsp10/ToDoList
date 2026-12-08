using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Domain.ToDos.Exceptions
{
    public class ToDoNotFoundException : Exception
    {
        public ToDoNotFoundException(string message) : base(message)
        {
        }
    }
}
