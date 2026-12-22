using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Update;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.Update
{
    public class ToDoUpdaterTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly ToDoUpdater toDoUpdater;
        private readonly ToDoEntity existingToDoEntity;

        public ToDoUpdaterTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.toDoUpdater = new ToDoUpdater(this.toDoRepository.Object);
            this.existingToDoEntity = ToDoEntityMother.GenerateCorrectly();

            this.toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == this.existingToDoEntity.ToDoId.Value),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(this.existingToDoEntity);
        }

        [Fact]
        public async Task WhenToDoExists_ShouldSaveAndReturnDtoWithCommandData()
        {
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectly(id: existingToDoEntity.ToDoId.Value);
            CancellationTokenSource cancellationTokenSource = new();

            ToDoDto updatedToDoDto = await toDoUpdater.UpdateAsync(command, cancellationTokenSource.Token);

            toDoRepository.Verify(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == command.Id),
                    cancellationTokenSource.Token),
                Times.Once);
            toDoRepository.Verify(repository => repository.UpdateAsync(
                    It.Is<ToDoEntity>(entity =>
                        entity.ToDoId.Value == command.Id &&
                        entity.ToDoTitle.Value == command.Title &&
                        entity.ToDoDescription.Value == command.Description &&
                        entity.ToDoStatus.Value == command.Status &&
                        entity.ToDoDueDate.Value == command.DueDate),
                    cancellationTokenSource.Token),
                Times.Once);

            using (new AssertionScope())
            {
                updatedToDoDto.Id.Should().Be(command.Id);
                updatedToDoDto.Title.Should().Be(command.Title);
                updatedToDoDto.Description.Should().Be(command.Description);
                updatedToDoDto.Status.Should().Be(command.Status);
                updatedToDoDto.DueDate.Should().Be(command.DueDate);
                updatedToDoDto.CreationDate.Should().Be(existingToDoEntity.ToDoCreationDate.Value);
            }
        }

        [Fact]
        public async Task WhenDescriptionAndDueDateAreNull_ShouldKeepPreviousValues()
        {
            string? previousDescription = existingToDoEntity.ToDoDescription.Value;
            DateTime? previousDueDate = existingToDoEntity.ToDoDueDate.Value;
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectlyWithoutDescriptionAndDueDate(
                id: existingToDoEntity.ToDoId.Value);

            ToDoDto updatedToDoDto = await toDoUpdater.UpdateAsync(command, CancellationToken.None);

            using (new AssertionScope())
            {
                updatedToDoDto.Title.Should().Be(command.Title);
                updatedToDoDto.Status.Should().Be(command.Status);
                updatedToDoDto.Description.Should().Be(previousDescription);
                updatedToDoDto.DueDate.Should().Be(previousDueDate);
            }
        }

        [Fact]
        public async Task WhenToDoDoesNotExist_ShouldThrowToDoNotFoundException_AndNotCallUpdateAsync()
        {
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectly();

            Func<Task> act = () => toDoUpdater.UpdateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoNotFoundException>();

            toDoRepository.Verify(repository => repository.UpdateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task WhenIdIsEmpty_ShouldThrowInvalidToDoException_AndNotCallRepository()
        {
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectly(id: Guid.Empty);

            Func<Task> act = () => toDoUpdater.UpdateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            using (new AssertionScope())
            {
                toDoRepository.Verify(repository => repository.GetByIdAsync(
                        It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                    Times.Never);
                toDoRepository.Verify(repository => repository.UpdateAsync(
                        It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                    Times.Never);
            }
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task WhenTitleIsInvalid_ShouldThrowInvalidToDoException_AndNotCallUpdateAsync(string title)
        {
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectly(
                id: existingToDoEntity.ToDoId.Value,
                title: title);

            Func<Task> act = () => toDoUpdater.UpdateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.UpdateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task WhenStatusIsNotDefined_ShouldThrowInvalidToDoException_AndNotCallUpdateAsync()
        {
            ToDoUpdateCommand command = ToDoUpdateCommandMother.GenerateCorrectly(
                id: existingToDoEntity.ToDoId.Value,
                status: (ToDoStatusEnum)99);

            Func<Task> act = () => toDoUpdater.UpdateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.UpdateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
