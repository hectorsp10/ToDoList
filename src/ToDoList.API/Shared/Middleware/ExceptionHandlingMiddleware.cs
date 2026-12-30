using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Exceptions;

namespace ToDoList.API.Shared.Middleware
{
    internal class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate request;

        public ExceptionHandlingMiddleware(RequestDelegate request)
        {
            this.request = request;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await request(context);
            }
            catch (InvalidToDoException exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemDetails(context, StatusCodes.Status400BadRequest, "Invalid to-do", exception.Message);                
            }
            catch (ToDoNotFoundException exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }
                await WriteProblemDetails(context, StatusCodes.Status404NotFound, "To-do not found", exception.Message);
            }
            catch (ToDoCanNotBeSplitException exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }
                await WriteProblemDetails(context, StatusCodes.Status409Conflict, "To-do can not be split", exception.Message);
            }
            catch (SubToDoProposalGenerationException exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }
                await WriteProblemDetails(context, StatusCodes.Status503ServiceUnavailable, "An error occurred while generating sub to-do proposals", exception.Message);
            }
            catch (Exception exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemDetails(context, StatusCodes.Status500InternalServerError, "Internal error", exception.Message);
            }
        }

        private async Task WriteProblemDetails(HttpContext context, int statusCode, string title, string detail)
        {
            ProblemDetails problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}
