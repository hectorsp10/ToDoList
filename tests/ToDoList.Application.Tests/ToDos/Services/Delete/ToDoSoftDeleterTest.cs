using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using ToDoList.Application.ToDos.Services.SoftDelete;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.Delete
{
    public class ToDoSoftDeleterTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly ToDoSoftDeleter toDoSoftDeleter;
        private readonly ToDoEntity existingToDoEntity;

        public ToDoSoftDeleterTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.toDoSoftDeleter = new ToDoSoftDeleter(this.toDoRepository.Object);
            this.existingToDoEntity = ToDoEntityMother.GenerateCorrectly();

            this.toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == this.existingToDoEntity.ToDoId.Value),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.existingToDoEntity);
        }

        [Fact]
        public async Task WhenToDoExists_ShouldReturnDeletedToDoId()
        {
            Guid id = existingToDoEntity.ToDoId.Value;

            ToDoId deletedToDoId = await toDoSoftDeleter.SoftDeleteAsync(id, CancellationToken.None);

            deletedToDoId.Value.Should().Be(id);
        }

        [Fact]
        public async Task WhenToDoExists_ShouldCallRepositorySoftDeleteAsyncOnce()
        {
            Guid id = existingToDoEntity.ToDoId.Value;
            CancellationTokenSource cancellationTokenSource = new();

            await toDoSoftDeleter.SoftDeleteAsync(id, cancellationTokenSource.Token);

            toDoRepository.Verify(repository => repository.SoftDeleteAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == id),
                    cancellationTokenSource.Token),
                Times.Once);
        }

        [Fact]
        public async Task WhenToDoDoesNotExist_ShouldThrowToDoNotFoundException_AndNotCallSoftDeleteAsync()
        {
            Func<Task> act = () => toDoSoftDeleter.SoftDeleteAsync(Guid.NewGuid(), CancellationToken.None);

            await act.Should().ThrowAsync<ToDoNotFoundException>();

            toDoRepository.Verify(repository => repository.SoftDeleteAsync(
                    It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task WhenIdIsEmpty_ShouldThrowInvalidToDoException_AndNotCallRepository()
        {
            Func<Task> act = () => toDoSoftDeleter.SoftDeleteAsync(Guid.Empty, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            using (new AssertionScope())
            {
                toDoRepository.Verify(repository => repository.GetByIdAsync(
                        It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                    Times.Never);
                toDoRepository.Verify(repository => repository.SoftDeleteAsync(
                        It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                    Times.Never);
            }
        }
    }
}
