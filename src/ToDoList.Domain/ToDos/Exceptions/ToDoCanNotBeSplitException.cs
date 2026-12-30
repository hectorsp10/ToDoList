using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Domain.ToDos.Exceptions
{
    public sealed class ToDoCanNotBeSplitException : Exception
    {
        public ToDoCanNotBeSplitException(string message) : base(message)
        {
        }
    }
}
