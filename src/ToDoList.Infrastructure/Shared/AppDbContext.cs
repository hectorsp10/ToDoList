using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Infrastructure.ToDos;

namespace ToDoList.Infrastructure.Shared
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // Propiedad de la clase AppDbContext para acceder a la tabla de ToDos en la base de datos. P.ej: dbContext.ToDos.Where(x => x.Status == 1).ToList();
        public DbSet<ToDoRepositoryEntity> ToDos => Set<ToDoRepositoryEntity>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
