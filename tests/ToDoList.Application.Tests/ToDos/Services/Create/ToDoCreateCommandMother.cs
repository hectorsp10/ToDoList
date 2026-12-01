using Bogus;
using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.Services.Create;

namespace ToDoList.Application.Tests.ToDos.Services.Create
{
    public static class ToDoCreateCommandMother
    {
        private static readonly Faker faker = new Faker();

        public static ToDoCreateCommand GenerateCorrectly(
            string? title = null,
            string? description = null,
            DateTime? dueDate = null)
        {
            return new ToDoCreateCommand(
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                description ?? faker.Lorem.Paragraph(),
                dueDate ?? faker.Date.Future().ToUniversalTime());
        }

        public static ToDoCreateCommand GenerateCorrectlyWithoutDescriptionAndDueDate(
            string? title = null)
        {
            return new ToDoCreateCommand(
                title ?? faker.Lorem.Sentence(3).TrimEnd('.'),
                null,
                null);
        }
    }
}
