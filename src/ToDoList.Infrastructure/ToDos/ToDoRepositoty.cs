using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;
using ToDoList.Infrastructure.Shared;

namespace ToDoList.Infrastructure.ToDos
{
    internal sealed class ToDoRepository : IToDoRepository
    {
        private readonly AppDbContext dbContext;
        public ToDoRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<ToDoEntity?> GetByIdAsync(ToDoId toDoId, CancellationToken cancellationToken)
        {
            ToDoRepositoryEntity? row = await dbContext.ToDos
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == toDoId.Value, cancellationToken);

            return row is null ? null : ToDoMapper.ToEntity(row);
        }

        public async Task<List<ToDoEntity>> ListAllAsync(CancellationToken cancellationToken)
        {
            List<ToDoRepositoryEntity> rows = await dbContext.ToDos
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return rows.Select(ToDoMapper.ToEntity).ToList();
        }

        public async Task<List<ToDoEntity>> SearchAsync(ToDoSearchCriteria searchCriteria, CancellationToken cancellationToken)
        {
            List<ToDoRepositoryEntity> rows = await dbContext.ToDos
                .AsNoTracking()
                .Where(toDo =>
                    (string.IsNullOrEmpty(searchCriteria.TitleContains) || toDo.Title.Contains(searchCriteria.TitleContains)) &&
                    (!searchCriteria.DueDateFrom.HasValue || toDo.DueDate >= searchCriteria.DueDateFrom.Value) &&
                    (!searchCriteria.DueDateTo.HasValue || toDo.DueDate <= searchCriteria.DueDateTo.Value) &&
                    (!searchCriteria.CreationDateFrom.HasValue || toDo.CreationDate >= searchCriteria.CreationDateFrom.Value) &&
                    (!searchCriteria.CreationDateTo.HasValue || toDo.CreationDate <= searchCriteria.CreationDateTo.Value)
                )
                .ToListAsync(cancellationToken);

            return rows.Select(ToDoMapper.ToEntity).ToList();
        }

        public async Task CreateAsync(ToDoEntity toDoEntity, CancellationToken cancellationToken)
        {
            dbContext.ToDos.Add(ToDoMapper.ToRepositoryEntity(toDoEntity));
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(ToDoEntity toDoEntity, CancellationToken cancellationToken)
        {
            ToDoRepositoryEntity? row = await dbContext.ToDos
                .FirstOrDefaultAsync(t => t.Id == toDoEntity.ToDoId.Value, cancellationToken);

            if (row is null)
            {
                return;
            }

            ToDoRepositoryEntity updated = ToDoMapper.ToRepositoryEntity(toDoEntity);
            row.Title = updated.Title;
            row.Description = updated.Description;
            row.Status = updated.Status;
            row.DueDate = updated.DueDate;

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task SoftDeleteAsync(ToDoId toDoId, CancellationToken cancellationToken)
        {
            await dbContext.ToDos
                .Where(t => t.Id == toDoId.Value)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.DeletedAt, DateTime.UtcNow), cancellationToken);


        }
    }
}
