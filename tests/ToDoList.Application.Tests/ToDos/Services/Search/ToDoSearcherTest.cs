using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Search;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Repositories;

namespace ToDoList.Application.Tests.ToDos.Services.Search
{
    public class ToDoSearcherTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly ToDoSearcher toDoSearcher;

        public ToDoSearcherTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.toDoSearcher = new ToDoSearcher(this.toDoRepository.Object);
        }

        [Fact]
        public async Task SearchAsync_ShouldPassQueryValuesAsCriteriaToRepository()
        {
            ToDoSearchQuery query = ToDoSearchQueryMother.GenerateCorrectly();
            CancellationTokenSource cancellationTokenSource = new();
            toDoRepository
                .Setup(repository => repository.SearchAsync(It.IsAny<ToDoSearchCriteria>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ToDoEntity>());

            await toDoSearcher.SearchAsync(query, cancellationTokenSource.Token);

            toDoRepository.Verify(repository => repository.SearchAsync(
                    It.Is<ToDoSearchCriteria>(criteria =>
                        criteria.TitleContains == query.TitleContains &&
                        criteria.DueDateFrom == query.DueDateFrom &&
                        criteria.DueDateTo == query.DueDateTo &&
                        criteria.CreationDateFrom == query.CreationDateFrom &&
                        criteria.CreationDateTo == query.CreationDateTo),
                    cancellationTokenSource.Token),
                Times.Once);
        }

        [Fact]
        public async Task WhenRepositoryReturnsToDos_ShouldReturnDtosInSameOrder()
        {
            List<ToDoEntity> toDoEntities = new()
            {
                ToDoEntityMother.GenerateCorrectly(),
                ToDoEntityMother.GenerateCorrectly(),
                ToDoEntityMother.GenerateCorrectly()
            };
            toDoRepository
                .Setup(repository => repository.SearchAsync(It.IsAny<ToDoSearchCriteria>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(toDoEntities);

            List<ToDoDto> toDoDtos = await toDoSearcher.SearchAsync(ToDoSearchQueryMother.GenerateCorrectly(), CancellationToken.None);

            toDoDtos.Should().Equal(toDoEntities.Select(ToDoDto.FromEntity));
        }

        [Fact]
        public async Task WhenNoToDosMatch_ShouldReturnEmptyList()
        {
            toDoRepository
                .Setup(repository => repository.SearchAsync(It.IsAny<ToDoSearchCriteria>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<ToDoEntity>());

            List<ToDoDto> toDoDtos = await toDoSearcher.SearchAsync(ToDoSearchQueryMother.GenerateCorrectly(), CancellationToken.None);

            using (new AssertionScope())
            {
                toDoDtos.Should().NotBeNull();
                toDoDtos.Should().BeEmpty();
            }
        }
    }
}
