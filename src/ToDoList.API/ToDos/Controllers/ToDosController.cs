using Microsoft.AspNetCore.Mvc;
using ToDoList.API.ToDos.Contracts;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;

namespace ToDoList.API.ToDos.Controllers
{
    [ApiController]
    [Route("api/to-dos")]
    public class ToDosController : ControllerBase
    {
        private readonly IToDoCreator toDoCreator;

        public ToDosController(IToDoCreator toDoCreator)
        {
            this.toDoCreator = toDoCreator;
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
    }
}
