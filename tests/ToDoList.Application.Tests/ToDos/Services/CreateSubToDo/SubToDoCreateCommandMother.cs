using Bogus;
using ToDoList.Application.ToDos.Services.CreateSubToDo;

namespace ToDoList.Application.Tests.ToDos.Services.CreateSubToDo
{
    public static class SubToDoCreateCommandMother
    {
        private static readonly Faker faker = new Faker();

        public static SubToDoCreateCommand GenerateCorrectly(
            string? title = null,
            string? description = null,
            DateTime? dueDate = null,
            Guid? toDoParentId = null)
        {
            return new SubToDoCreateCommand(
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                description ?? faker.Lorem.Paragraph(),
                dueDate ?? faker.Date.Future().ToUniversalTime(),
                toDoParentId ?? Guid.NewGuid());
        }
    }
}
