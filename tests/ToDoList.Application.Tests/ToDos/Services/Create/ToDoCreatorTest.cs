using FluentAssertions;
using FluentAssertions.Execution;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Application.ToDos.Services.Create;
using ToDoList.Domain.ToDos.Entities;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.Repositories;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Application.Tests.ToDos.Services.Create
{
    public class ToDoCreatorTest
    {
        private readonly Mock<IToDoRepository> toDoRepository;
        private readonly ToDoCreator toDoCreator;

        public ToDoCreatorTest()
        {
            this.toDoRepository = new Mock<IToDoRepository>();
            this.toDoCreator = new ToDoCreator(this.toDoRepository.Object);
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnDtoWithCommandData()
        {
            ToDoCreateCommand toDoCreateCommand = ToDoCreateCommandMother.GenerateCorrectly();
            CancellationTokenSource cancellationTokenSource = new();

            ToDoDto createdToDoDto = await toDoCreator.CreateAsync(toDoCreateCommand, cancellationTokenSource.Token);

            toDoRepository.Verify(repository => repository.CreateAsync(
                    It.Is<ToDoEntity>(entity =>
                        entity.ToDoId.Value == createdToDoDto.Id &&
                        entity.ToDoTitle.Value == toDoCreateCommand.Title),
                    cancellationTokenSource.Token),
                Times.Once);

            using (new AssertionScope())
            {
                createdToDoDto.Id.Should().NotBeEmpty();
                createdToDoDto.Title.Should().Be(toDoCreateCommand.Title);
                createdToDoDto.Description.Should().Be(toDoCreateCommand.Description);
                createdToDoDto.DueDate.Should().Be(toDoCreateCommand.DueDate);
                createdToDoDto.Status.Should().Be(ToDoStatusEnum.NotStarted);
                createdToDoDto.CreationDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(10));
            }
        }

        [Fact]
        public async Task WhenAFieldIsInvalid_ThenShouldThrowInvalidToDoException_AndNotCallCreateAsync()
        {
            ToDoCreateCommand command = ToDoCreateCommandMother.GenerateCorrectly(title: "   ");

            Func<Task> act = () => toDoCreator.CreateAsync(command, CancellationToken.None);

            await act.Should().ThrowAsync<InvalidToDoException>();

            toDoRepository.Verify(repository => repository.CreateAsync(
                    It.IsAny<ToDoEntity>(), It.IsAny<CancellationToken>()),
                Times.Never);
        }
    }
}
