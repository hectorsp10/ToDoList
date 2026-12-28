using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Domain.ToDos.Exceptions
{
    public class ToDoDeletedException : Exception
    {
        public ToDoDeletedException(string message) : base(message)
        {
        }
    }
}
