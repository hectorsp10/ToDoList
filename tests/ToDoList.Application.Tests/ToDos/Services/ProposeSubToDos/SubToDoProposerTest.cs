using FluentAssertions;
using Moq;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Exceptions;
using ToDoList.Application.ToDos.Services.ProposeSubToDos;
using ToDoList.Domain.Tests.ToDos.Entities;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.ProposeSubToDos
{
    public class SubToDoProposerTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly Mock<ISubToDoAIDataGenerator> subToDoAIDataGenerator;
        private readonly SubToDoProposer subToDoProposer;

        public SubToDoProposerTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.subToDoAIDataGenerator = new Mock<ISubToDoAIDataGenerator>();
            this.subToDoProposer = new SubToDoProposer(
                this.toDoRepository.Object, this.subToDoAIDataGenerator.Object);
        }

        [Fact]
        public async Task WhenToDoCanBeSplit_ShouldReturnGeneratedProposalsWithParentId()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(status: ToDoStatusEnum.InProgress);
            SubToDoAIDataDTO firstSubToDo = SubToDoAIDataDTOMother.GenerateCorrectly();
            SubToDoAIDataDTO secondSubToDo = SubToDoAIDataDTOMother.GenerateCorrectly();
            SetupExistingToDo(toDoEntity);
            subToDoAIDataGenerator
                .Setup(generator => generator.GenerateAsync(
                    It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([firstSubToDo, secondSubToDo]);

            List<SubToDoProposalDto> proposals = await subToDoProposer.SubToDoProposeAsync(
                toDoEntity.ToDoId.Value, CancellationToken.None);

            proposals.Should().Equal(
                new SubToDoProposalDto(firstSubToDo.Title, firstSubToDo.Description, toDoEntity.ToDoId.Value),
                new SubToDoProposalDto(secondSubToDo.Title, secondSubToDo.Description, toDoEntity.ToDoId.Value));
        }

        [Fact]
        public async Task WhenToDoCanBeSplit_ShouldCallGeneratorWithTitleAndDescription()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(status: ToDoStatusEnum.InProgress);
            CancellationTokenSource cancellationTokenSource = new();
            SetupExistingToDo(toDoEntity);
            subToDoAIDataGenerator
                .Setup(generator => generator.GenerateAsync(
                    It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync([]);

            await subToDoProposer.SubToDoProposeAsync(toDoEntity.ToDoId.Value, cancellationTokenSource.Token);

            subToDoAIDataGenerator.Verify(generator => generator.GenerateAsync(
                    toDoEntity.ToDoTitle.Value,
                    toDoEntity.ToDoDescription.Value,
                    cancellationTokenSource.Token),
                Times.Once);
        }

        [Fact]
        public async Task WhenToDoDoesNotExist_ShouldThrowToDoNotFoundException_AndNotCallGenerator()
        {
            Guid id = Guid.NewGuid();
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((ToDoEntity?)null);

            Func<Task> act = () => subToDoProposer.SubToDoProposeAsync(id, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoNotFoundException>()
                .WithMessage($"*{id}*");

            VerifyGeneratorIsNotCalled();
        }

        [Fact]
        public async Task WhenIdIsEmpty_ShouldThrowInvalidToDoException_AndNotCallRepositoryNorGenerator()
        {
            Func<Task> act = () => subToDoProposer.SubToDoProposeAsync(Guid.Empty, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.GetByIdAsync(
                    It.IsAny<ToDoId>(), It.IsAny<CancellationToken>()),
                Times.Never);
            VerifyGeneratorIsNotCalled();
        }

        [Fact]
        public async Task WhenGeneratorFails_ShouldPropagateSubToDoProposalGenerationException()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(status: ToDoStatusEnum.InProgress);
            SubToDoProposalGenerationException exception = new("The AI service is not available");
            SetupExistingToDo(toDoEntity);
            subToDoAIDataGenerator
                .Setup(generator => generator.GenerateAsync(
                    It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(exception);

            Func<Task> act = () => subToDoProposer.SubToDoProposeAsync(
                toDoEntity.ToDoId.Value, CancellationToken.None);

            (await act.Should().ThrowAsync<SubToDoProposalGenerationException>())
                .Which.Should().BeSameAs(exception);
        }

        [Theory]
        [InlineData(ToDoStatusEnum.Finished)]
        [InlineData(ToDoStatusEnum.Cancelled)]
        public async Task WhenStatusDoesNotAllowSplitting_ShouldThrowToDoCanNotBeSplitException_AndNotCallGenerator(
            ToDoStatusEnum status)
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(status: status);

            await AssertToDoCanNotBeSplit(toDoEntity, $"*{toDoEntity.ToDoId.Value}*{status}*");
        }

        [Fact]
        public async Task WhenDueDateHasPassed_ShouldThrowToDoCanNotBeSplitException_AndNotCallGenerator()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, dueDate: DateTime.UtcNow.AddDays(-1));

            await AssertToDoCanNotBeSplit(toDoEntity, $"*{toDoEntity.ToDoId.Value}*due date has passed*");
        }

        [Fact]
        public async Task WhenToDoIsDeleted_ShouldThrowToDoCanNotBeSplitException_AndNotCallGenerator()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, deletedAt: DateTime.UtcNow.AddDays(-1));

            await AssertToDoCanNotBeSplit(toDoEntity, $"*{toDoEntity.ToDoId.Value}*has been deleted*");
        }

        [Fact]
        public async Task WhenToDoIsASubToDo_ShouldThrowToDoCanNotBeSplitException_AndNotCallGenerator()
        {
            ToDoEntity toDoEntity = ToDoEntityMother.GenerateCorrectly(
                status: ToDoStatusEnum.InProgress, toDoParentId: Guid.NewGuid());

            await AssertToDoCanNotBeSplit(toDoEntity, $"*{toDoEntity.ToDoId.Value}*is a child ToDo*");
        }

        private async Task AssertToDoCanNotBeSplit(ToDoEntity toDoEntity, string expectedMessage)
        {
            SetupExistingToDo(toDoEntity);

            Func<Task> act = () => subToDoProposer.SubToDoProposeAsync(
                toDoEntity.ToDoId.Value, CancellationToken.None);

            await act.Should().ThrowAsync<ToDoCanNotBeSplitException>()
                .WithMessage(expectedMessage);

            VerifyGeneratorIsNotCalled();
        }

        private void SetupExistingToDo(ToDoEntity toDoEntity)
        {
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == toDoEntity.ToDoId.Value),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(toDoEntity);
        }

        private void VerifyGeneratorIsNotCalled()
        {
            subToDoAIDataGenerator.Verify(generator => generator.GenerateAsync(
                    It.IsAny<string>(), It.IsAny<string?>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
