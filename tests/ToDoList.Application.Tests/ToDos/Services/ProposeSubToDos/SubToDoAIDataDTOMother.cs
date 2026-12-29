using Bogus;
using ToDoList.Application.ToDos.DTOs;

namespace ToDoList.Application.Tests.ToDos.Services.ProposeSubToDos
{
    public static class SubToDoAIDataDTOMother
    {
        private static readonly Faker faker = new Faker();

        public static SubToDoAIDataDTO GenerateCorrectly(
            string? title = null,
            string? description = null)
        {
            return new SubToDoAIDataDTO(
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                description ?? faker.Lorem.Paragraph());
        }
    }
}
