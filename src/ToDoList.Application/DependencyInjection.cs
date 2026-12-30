using Microsoft.Extensions.DependencyInjection;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Application.ToDos.Services.CreateSubToDo;
using ToDoList.Application.ToDos.Services.Get;
using ToDoList.Application.ToDos.Services.ProposeSubToDos;
using ToDoList.Application.ToDos.Services.Search;
using ToDoList.Application.ToDos.Services.SoftDelete;
using ToDoList.Application.ToDos.Services.Update;

namespace ToDoList.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication
            (this IServiceCollection services)
        {
            services.AddScoped<IToDoCreator, ToDoCreator>();
            services.AddScoped<IToDoSearcher, ToDoSearcher>();
            services.AddScoped<IToDoUpdater, ToDoUpdater>();
            services.AddScoped<IToDoGetter, ToDoGetter>();
            services.AddScoped<IToDoSoftDeleter, ToDoSoftDeleter>();
            services.AddScoped<ISubToDoProposer, SubToDoProposer>();
            services.AddScoped<ISubToDoCreator, SubToDoCreator>();

            return services;
        }
    }
}
