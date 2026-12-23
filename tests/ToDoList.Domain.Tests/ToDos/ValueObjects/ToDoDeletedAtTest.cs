using Bogus;
using FluentAssertions;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Domain.Tests.ToDos.ValueObjects
{
    public class ToDoDeletedAtTest
    {
        private readonly Faker faker = new();

        [Fact]
        public void SetDate_ShouldKeepGivenDate()
        {
            DateTime value = faker.Date.Future();

            ToDoDeletedAt deletedAt = ToDoDeletedAt.SetDate(value);

            deletedAt.Value.Should().Be(value);
        }

        [Fact]
        public void WhenDateIsNull_ShouldHaveNullValue()
        {
            ToDoDeletedAt deletedAt = ToDoDeletedAt.SetDate(null);

            deletedAt.Value.Should().BeNull();
        }
    }
}
