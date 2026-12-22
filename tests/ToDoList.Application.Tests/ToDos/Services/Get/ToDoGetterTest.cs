using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Get;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.Get
{
    public class ToDoGetterTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly ToDoGetter toDoGetter;

        public ToDoGetterTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.toDoGetter = new ToDoGetter(this.toDoRepository.Object);
        }

        [Fact]
        public async Task WhenToDoExists_ShouldReturnDtoWithEntityData()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly();
            CancellationTokenSource cancellationTokenSource = new();
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == toDoEntity.ToDoId.Value),
                    cancellationTokenSource.Token))
                .ReturnsAsync(toDoEntity);

            ToDoDto toDoDto = await toDoGetter.GetAsync(toDoEntity.ToDoId.Value, cancellationTokenSource.Token);

            using (new AssertionScope())
            {
                toDoDto.Id.Should().Be(toDoEntity.ToDoId.Value);
                toDoDto.Title.Should().Be(toDoEntity.ToDoTitle.Value);
                toDoDto.Description.Should().Be(toDoEntity.ToDoDescription.Value);
                toDoDto.Status.Should().Be(toDoEntity.ToDoStatus.Value);
                toDoDto.CreationDate.Should().Be(toDoEntity.ToDoCreationDate.Value);
                toDoDto.DueDate.Should().Be(toDoEntity.ToDoDueDate.Value);
            }
        }

        [Fact]
        public async Task WhenToDoDoesNotExist_ShouldThrowToDoNotFoundException()
        {
            Guid id = Guid.NewGuid();
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ToDoEntity?)null);

            Func<Task> act = () => toDoGetter.GetAsync(id, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoNotFoundException>()
                .WithMessage($"*{id}*");
        }

        [Fact]
        public async Task WhenIdIsEmpty_ShouldThrowInvalidToDoException_AndNotCallGetByIdAsync()
        {
            Func<Task> act = () => toDoGetter.GetAsync(Guid.Empty, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.GetByIdAsync(
                    It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
