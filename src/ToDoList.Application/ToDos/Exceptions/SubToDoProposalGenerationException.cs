using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.ToDos.Exceptions
{
    public sealed class SubToDoProposalGenerationException : Exception
    {
        public SubToDoProposalGenerationException(string message, Exception? innerException = null)
            : base(message, innerException)
        {
        }
    }
}
