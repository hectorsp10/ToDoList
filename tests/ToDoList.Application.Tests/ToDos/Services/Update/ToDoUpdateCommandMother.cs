using Bogus;
using ToDoList.Application.ToDos.Services.Update;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.Update
{
    public static class ToDoUpdateCommandMother
    {
        private static readonly Faker faker = new Faker();

        public static ToDoUpdateCommand GenerateCorrectly(
            Guid? id = null,
            string? title = null,
            string? description = null,
            ToDoStatusEnum? status = null,
            DateTime? dueDate = null)
        {
            return new ToDoUpdateCommand(
                id ?? Guid.NewGuid(),
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                description ?? faker.Lorem.Paragraph(),
                status ?? faker.PickRandom<ToDoStatusEnum>(),
                dueDate ?? faker.Date.Future().ToUniversalTime());
        }

        public static ToDoUpdateCommand GenerateCorrectlyWithoutDescriptionAndDueDate(
            Guid? id = null,
            string? title = null,
            ToDoStatusEnum? status = null)
        {
            return new ToDoUpdateCommand(
                id ?? Guid.NewGuid(),
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                null,
                status ?? faker.PickRandom<ToDoStatusEnum>(),
                null);
        }
    }
}
