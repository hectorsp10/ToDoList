using Microsoft.AspNetCore.Mvc;
using ToDoList.API.ToDos.Contracts;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Application.ToDos.Services.Search;

namespace ToDoList.API.ToDos.Controllers
{
    [ApiController]
    [Route("api/to-dos")]
    public class ToDosController : ControllerBase
    {
        private readonly IToDoCreator toDoCreator;
        private readonly IToDoSearcher toDoSearcher;

        public ToDosController(IToDoCreator toDoCreator, IToDoSearcher toDoSearcher)
        {
            this.toDoCreator = toDoCreator;
            this.toDoSearcher = toDoSearcher;
        }

        [HttpPost]
        [ProducesResponseType<ToDoApiResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ToDoApiResponse>> CreateToDo(
            [FromBody] CreateToDoRequest request, 
            CancellationToken cancellationToken)
        {
            ToDoCreateCommand createCommand = new ToDoCreateCommand(
                request.Title,
                request.Description,
                request.DueDate
            );

            ToDoDto dto = await toDoCreator.CreateAsync(createCommand, cancellationToken);

            ToDoApiResponse response =  new ToDoApiResponse
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreationDate = dto.CreationDate,
                DueDate = dto.DueDate
            };

            return Created($"/api/to-dos/{dto.Id}", response);
        }

        [HttpGet]
        [ProducesResponseType<List<ToDoApiResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<ToDoApiResponse>>> SearchToDos(
            [FromQuery] SearchToDoRequest request,
            CancellationToken cancellationToken)
        {
            ToDoSearchQuery toDoSearchQuery = new ToDoSearchQuery(
                request.TitleContains,
                request.DueDateFrom,
                request.DueDateTo,
                request.CreationDateFrom,
                request.CreationDateTo
            );

            List<ToDoDto> toDoDtos = await toDoSearcher.SearchAsync(toDoSearchQuery, cancellationToken);

            List<ToDoApiResponse> responses = toDoDtos.Select(dto => new ToDoApiResponse
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreationDate = dto.CreationDate,
                DueDate = dto.DueDate
            }).ToList();

            return Ok(responses);
        }
    }
}
