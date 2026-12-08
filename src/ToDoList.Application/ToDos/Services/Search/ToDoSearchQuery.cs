using System;
using System.Collections.Generic;
using System.Text;

namespace ToDoList.Application.ToDos.Services.Search
{
    public class ToDoSearchQuery
    {
        public string? TitleContains { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public DateTime? CreationDateFrom { get; set; }
        public DateTime? CreationDateTo { get; set; }

        public ToDoSearchQuery(
            string? titleContains, 
            DateTime? dueDateFrom, 
            DateTime? dueDateTo, 
            DateTime? creationDateFrom,
            DateTime? creationDateTo)
        {
            TitleContains = titleContains;
            DueDateFrom = dueDateFrom;
            DueDateTo = dueDateTo;
            CreationDateFrom = creationDateFrom;
            CreationDateTo = creationDateTo;
        }
    }
}
