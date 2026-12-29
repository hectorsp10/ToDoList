using Bogus;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Domain.Tests.ToDos.Entities
{
    public static class ToDoEntityMother
    {
        private static readonly Faker faker = new Faker();

        public static ToDoEntity GenerateCorrectly(
            Guid? id = null,
            string? title = null,
            string? description = null,
            ToDoStatusEnum? status = null,
            DateTime? creationDate = null,
            DateTime? dueDate = null,
            DateTime? deletedAt = null,
            Guid? toDoParentId = null)
        {
            return ToDoEntity.RestoreEntity(
                ToDoId.From(id ?? Guid.NewGuid()),
                ToDoTitle.SetTitle(title ?? faker.Lorem.Sentence(3).TrimEnd('.')),
                ToDoDescription.SetDescription(description ?? faker.Lorem.Paragraph()),
                ToDoStatus.SetStatus(status ?? faker.PickRandom<ToDoStatusEnum>()),
                ToDoCreationDate.SetDate(creationDate ?? faker.Date.Past().ToUniversalTime()),
                ToDoDueDate.SetDate(dueDate ?? faker.Date.Future().ToUniversalTime()),
                ToDoDeletedAt.SetDate(deletedAt ?? null),
                ToDoParentId.SetGuid(toDoParentId ?? null)
                );
        }
    }
}
