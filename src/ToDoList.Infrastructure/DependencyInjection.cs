using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ToDoList.Application.ToDos.Services.ProposeSubToDos;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Infrastructure.Shared;
using ToDoList.Infrastructure.ToDos;

namespace ToDoList.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddHttpClient<OllamaClient>(client =>
            {
                client.BaseAddress = new Uri(configuration["Ollama:BaseUrl"]!);
                client.Timeout = TimeSpan.FromMinutes(3);
            });

            services.AddScoped<IToDoRepository, ToDoRepository>();
            services.AddScoped<ISubToDoAIDataGenerator, OllamaSubToDoDataGenerator>();

            return services;
        }

        public static IServiceProvider ApplyMigrations(this IServiceProvider serviceProvider)
        {
            using IServiceScope scope = serviceProvider.CreateScope();
            AppDbContext dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // Borramos la base de datos local antes de aplicar las migraciones para empezar de cero cada vez que se ejecuta el sistema (para entorno de desarrollo)
            // dbContext.Database.EnsureDeleted();

            dbContext.Database.Migrate();

            return serviceProvider;
        }
    }
}
