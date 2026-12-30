using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.CreateSubToDo;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.CreateSubToDo
{
    public class SubToDoCreatorTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly SubToDoCreator subToDoCreator;

        public SubToDoCreatorTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.subToDoCreator = new SubToDoCreator(this.toDoRepository.Object);
        }

        [Fact]
        public async Task WhenParentCanBeSplit_ShouldSaveSubToDoWithParentId()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly();
            CancellationTokenSource cancellationTokenSource = new();
            SetupExistingParent(ToDoEntityMother.GenerateCorrectly(
                id: command.ToDoParentId, status: ToDoStatusEnum.InProgress));

            ToDoDto createdSubToDoDto = await subToDoCreator.SubToDoCreateAsync(command, cancellationTokenSource.Token);

            toDoRepository.Verify(repository => repository.CreateAsync(
                    It.Is<ToDoEntity>(entity =>
                        entity.ToDoId.Value == createdSubToDoDto.Id &&
                        entity.ToDoTitle.Value == command.Title &&
                        entity.ToDoParentId.Value == command.ToDoParentId),
                    cancellationTokenSource.Token),
                Times.Once);
        }

        [Fact]
        public async Task WhenParentCanBeSplit_ShouldReturnDtoWithCommandData()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly();
            SetupExistingParent(ToDoEntityMother.GenerateCorrectly(
                id: command.ToDoParentId, status: ToDoStatusEnum.InProgress));

            ToDoDto createdSubToDoDto = await subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            using (new AssertionScope())
            {
                createdSubToDoDto.Id.Should().NotBeEmpty().And.NotBe(command.ToDoParentId);
                createdSubToDoDto.Title.Should().Be(command.Title);
                createdSubToDoDto.Description.Should().Be(command.Description);
                createdSubToDoDto.Status.Should().Be(ToDoStatusEnum.NotStarted);
                createdSubToDoDto.CreationDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
            }
        }

        [Fact]
        public async Task WhenParentDoesNotExist_ShouldThrowToDoNotFoundException_AndNotCallCreateAsync()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly();
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ToDoEntity?)null);

            Func<Task> act = () => subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoNotFoundException>()
                .WithMessage($"*{command.ToDoParentId}*");

            VerifyCreateAsyncIsNotCalled();
        }

        [Fact]
        public async Task WhenParentIdIsEmpty_ShouldThrowInvalidToDoException_AndNotCallRepository()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly(toDoParentId: Guid.Empty);

            Func<Task> act = () => subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.GetByIdAsync(
                    It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                Times.Never);
            VerifyCreateAsyncIsNotCalled();
        }

        [Fact]
        public async Task WhenTitleIsInvalid_ShouldThrowInvalidToDoException_AndNotCallCreateAsync()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly(title: "   ");
            SetupExistingParent(ToDoEntityMother.GenerateCorrectly(
                id: command.ToDoParentId, status: ToDoStatusEnum.InProgress));

            Func<Task> act = () => subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            VerifyCreateAsyncIsNotCalled();
        }

        [Theory]
        [InlineData(ToDoStatusEnum.Finished)]
        [InlineData(ToDoStatusEnum.Cancelled)]
        public async Task WhenParentStatusDoesNotAllowSplitting_ShouldThrowToDoCanNotBeSplitException_AndNotCallCreateAsync(
            ToDoStatusEnum status)
        {
            ToDoEntity parent = ToDoEntityMother.GenerateCorrectly(status: status);

            await AssertParentCanNotBeSplit(parent, $"*{parent.ToDoId.Value}*{status}*");
        }

        [Fact]
        public async Task WhenParentDueDateHasPassed_ShouldThrowToDoCanNotBeSplitException_AndNotCallCreateAsync()
        {
            ToDoEntity parent = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, dueDate: DateTime.UtcNow.AddDays(-1));

            await AssertParentCanNotBeSplit(parent, $"*{parent.ToDoId.Value}*due date has passed*");
        }

        [Fact]
        public async Task WhenParentIsDeleted_ShouldThrowToDoCanNotBeSplitException_AndNotCallCreateAsync()
        {
            ToDoEntity parent = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, deletedAt: DateTime.UtcNow.AddDays(-1));

            await AssertParentCanNotBeSplit(parent, $"*{parent.ToDoId.Value}*has been deleted*");
        }

        [Fact]
        public async Task WhenParentIsASubToDo_ShouldThrowToDoCanNotBeSplitException_AndNotCallCreateAsync()
        {
            ToDoEntity parent = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, toDoParentId: Guid.NewGuid());

            await AssertParentCanNotBeSplit(parent, $"*{parent.ToDoId.Value}*is a child ToDo*");
        }

        private async Task AssertParentCanNotBeSplit(ToDoEntity parent, string expectedMessage)
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly(
                toDoParentId: parent.ToDoId.Value);
            SetupExistingParent(parent);

            Func<Task> act = () => subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoCanNotBeSplitException>()
                .WithMessage(expectedMessage);

            VerifyCreateAsyncIsNotCalled();
        }

        private void SetupExistingParent(ToDoEntity parent)
        {
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == parent.ToDoId.Value),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(parent);
        }

        private void VerifyCreateAsyncIsNotCalled()
        {
            toDoRepository.Verify(repository => repository.CreateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
