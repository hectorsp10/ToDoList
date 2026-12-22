using Bogus;
using ToDoList.Application.ToDos.Services.Search;

namespace ToDoList.Application.Tests.ToDos.Services.Search
{
    public static class ToDoSearchQueryMother
    {
        private static readonly Faker faker = new Faker();

        public static ToDoSearchQuery GenerateCorrectly(
            string? titleContains = null,
            DateTime? dueDateFrom = null,
            DateTime? dueDateTo = null,
            DateTime? creationDateFrom = null,
            DateTime? creationDateTo = null)
        {
            return new ToDoSearchQuery(
                titleContains ?? faker.Lorem.Word(),
                dueDateFrom ?? faker.Date.Soon().ToUniversalTime(),
                dueDateTo ?? faker.Date.Future().ToUniversalTime(),
                creationDateFrom ?? faker.Date.Past().ToUniversalTime(),
                creationDateTo ?? faker.Date.Recent().ToUniversalTime());
        }
    }
}
