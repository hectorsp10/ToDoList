using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Repositories;

namespace ToDoList.Application.ToDos.Services.Search
{
    public class ToDoSearcher : IToDoSearcher
    {
        private readonly IToDoRepository toDoRepository;

        public ToDoSearcher(IToDoRepository toDoRepository)
        {
            this.toDoRepository = toDoRepository;
        }

        public async Task<List<ToDoDto>> SearchAsync(ToDoSearchQuery toDoSearchQuery, CancellationToken cancellationToken)
        {
            ToDoSearchCriteria toDoSearchCriteria = new ToDoSearchCriteria(
                toDoSearchQuery.TitleContains,
                toDoSearchQuery.DueDateFrom,
                toDoSearchQuery.DueDateTo,
                toDoSearchQuery.CreationDateFrom,
                toDoSearchQuery.CreationDateTo
            );

            List<ToDoEntity> toDoEntities = await toDoRepository.SearchAsync(toDoSearchCriteria, cancellationToken);

            List<ToDoDto> toDoDtos = toDoEntities.Select(ToDoDto.FromEntity).ToList();

            return toDoDtos;
        }
    }
}
