using Microsoft.Extensions.DependencyInjection;
using ToDoList.Application.ToDos.Services.Create;

namespace ToDoList.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication
            (this IServiceCollection services)
        {
            services.AddScoped<IToDoCreator, ToDoCreator>();

            return services;
        }
    }
}
