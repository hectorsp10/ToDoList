using Microsoft.AspNetCore.Mvc;
using ToDoList.API.ToDos.Contracts;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Application.ToDos.Services.CreateSubToDo;
using ToDoList.Application.ToDos.Services.Get;
using ToDoList.Application.ToDos.Services.ProposeSubToDos;
using ToDoList.Application.ToDos.Services.Search;
using ToDoList.Application.ToDos.Services.SoftDelete;
using ToDoList.Application.ToDos.Services.Update;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.API.ToDos.Controllers
{
    [ApiController]
    [Route("api/to-dos")]
    public class ToDosController : ControllerBase
    {
        private readonly IToDoCreator toDoCreator;
        private readonly IToDoSearcher toDoSearcher;
        private readonly IToDoUpdater toDoUpdater;
        private readonly IToDoGetter toDoGetter;
        private readonly IToDoSoftDeleter toDoSoftDeleter;
        private readonly ISubToDoProposer subToDoProposer;
        private readonly ISubToDoCreator subToDoCreator;

        public ToDosController(
            IToDoCreator toDoCreator,
            IToDoSearcher toDoSearcher,
            IToDoUpdater toDoUpdater,
            IToDoGetter toDoGetter,
            IToDoSoftDeleter toDoSoftDeleter,
            ISubToDoProposer subToDoProposer,
            ISubToDoCreator subToDoCreator)
        {
            this.toDoCreator = toDoCreator;
            this.toDoSearcher = toDoSearcher;
            this.toDoUpdater = toDoUpdater;
            this.toDoGetter = toDoGetter;
            this.toDoSoftDeleter = toDoSoftDeleter;
            this.subToDoProposer = subToDoProposer;
            this.subToDoCreator = subToDoCreator;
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

            ToDoApiResponse response = new ToDoApiResponse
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

        [HttpGet("{id:guid}")]
        [ProducesResponseType<ToDoApiResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ToDoApiResponse>> GetToDo(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            ToDoDto dto = await toDoGetter.GetAsync(id, cancellationToken);

            ToDoApiResponse response = new ToDoApiResponse
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreationDate = dto.CreationDate,
                DueDate = dto.DueDate,
                ToDoParentId = dto.ToDoParentId
            };

            return Ok(response);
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
                DueDate = dto.DueDate,
                ToDoParentId = dto.ToDoParentId
            }).ToList();

            return Ok(responses);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType<ToDoApiResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ToDoApiResponse>> UpdateToDo(
            [FromRoute] Guid id,
            [FromBody] UpdateToDoRequest request,
            CancellationToken cancellationToken)
        {
            ToDoUpdateCommand updateCommand = new ToDoUpdateCommand(
                id,
                request.Title,
                request.Description,
                (ToDoStatusEnum)request.Status,
                request.DueDate
            );

            ToDoDto dto = await toDoUpdater.UpdateAsync(updateCommand, cancellationToken);

            ToDoApiResponse response = new ToDoApiResponse
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreationDate = dto.CreationDate,
                DueDate = dto.DueDate,
                ToDoParentId = dto.ToDoParentId
            };

            return Ok(response);
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType<ToDoId>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ToDoId>> SoftDeleteToDo(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            ToDoId toDoId = await toDoSoftDeleter.SoftDeleteAsync(id, cancellationToken);

            return Ok(toDoId);
        }


        [HttpPost("{id:guid}/sub-to-dos/proposals")]
        [ProducesResponseType<List<SubToDoProposalResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
        public async Task<ActionResult<List<SubToDoProposalResponse>>> ProposeSubToDos(
            [FromRoute] Guid id,
            CancellationToken cancellationToken)
        {
            List<SubToDoProposalDto> subToDoDtos = await subToDoProposer.SubToDoProposeAsync(id, cancellationToken);

            List<SubToDoProposalResponse> response = subToDoDtos.Select(dto => new SubToDoProposalResponse
            {
                Title = dto.Title,
                Description = dto.Description,
                ParentId = dto.ParentId
            }).ToList();

            return Ok(response);
        }

        [HttpPost("sub-to-do")]
        [ProducesResponseType<ToDoApiResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ToDoApiResponse>> CreateSubToDo(
            [FromBody] CreateSubToDoRequest request,
            CancellationToken cancellationToken)
        {
            SubToDoCreateCommand createCommand = new SubToDoCreateCommand(
                request.Title,
                request.Description,
                request.ToDoParentId
            );

            ToDoDto dto = await subToDoCreator.SubToDoCreateAsync(createCommand, cancellationToken);

            ToDoApiResponse response = new ToDoApiResponse
            {
                Id = dto.Id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                CreationDate = dto.CreationDate,
                DueDate = dto.DueDate,
                ToDoParentId = dto.ToDoParentId
            };

            return Created($"/api/to-dos/{dto.Id}", response);
        }
    }
}
