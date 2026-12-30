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
        public async Task WhenParentExists_ShouldSaveSubToDoWithParentId()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly();
            CancellationTokenSource cancellationTokenSource = new();
            SetupExistingParent(command.ToDoParentId);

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
        public async Task WhenParentExists_ShouldReturnDtoWithCommandData()
        {
            SubToDoCreateCommand command = SubToDoCreateCommandMother.GenerateCorrectly();
            SetupExistingParent(command.ToDoParentId);

            ToDoDto createdSubToDoDto = await subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            using (new AssertionScope())
            {
                createdSubToDoDto.Id.Should().NotBeEmpty().And.NotBe(command.ToDoParentId);
                createdSubToDoDto.Title.Should().Be(command.Title);
                createdSubToDoDto.Description.Should().Be(command.Description);
                createdSubToDoDto.DueDate.Should().Be(command.DueDate);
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
            SetupExistingParent(command.ToDoParentId);

            Func<Task> act = () => subToDoCreator.SubToDoCreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            VerifyCreateAsyncIsNotCalled();
        }

        private void SetupExistingParent(Guid toDoParentId)
        {
            toDoRepository
                .Setup(repository => repository.GetByIdAsync(
                    It.Is<ToDoId>(toDoId => toDoId.Value == toDoParentId),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(ToDoEntityMother.GenerateCorrectly(id: toDoParentId));
        }

        private void VerifyCreateAsyncIsNotCalled()
        {
            toDoRepository.Verify(repository => repository.CreateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
