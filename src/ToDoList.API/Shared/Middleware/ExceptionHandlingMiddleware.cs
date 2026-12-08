using Microsoft.AspNetCore.Mvc;
using ToDoList.Domain.ToDos.Exceptions;

namespace ToDoList.API.Shared.Middleware
{
    internal class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate next;

        public ExceptionHandlingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (InvalidToDoException exception)
            {
                if (context.Response.HasStarted)
                {
                    throw;
                }

                await WriteProblemDetails(context, StatusCodes.Status400BadRequest, "Invalid to-do", exception.Message);                
            }
            // TODO
            //catch (ToDoNotFoundException exception)
            //{
            //    // 404 + ProblemDetails
            //}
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
