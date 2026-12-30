using System;
using System.Collections.Generic;
using System.Text;
using ToDoList.Domain.ToDos.Exceptions;
using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.Domain.ToDos.Entities
{
    public class ToDoEntity
    {
        public ToDoId ToDoId { get; private set; }
        public ToDoTitle ToDoTitle { get; private set; }
        public ToDoDescription ToDoDescription { get; private set; }
        public ToDoStatus ToDoStatus { get; private set; }
        public ToDoCreationDate ToDoCreationDate { get; private set; }
        public ToDoDueDate ToDoDueDate { get; private set; }
        public ToDoDeletedAt ToDoDeletedAt { get; private set; }
        public ToDoParentId ToDoParentId { get; private set; }


        public ToDoEntity(
            ToDoId toDoId, 
            ToDoTitle toDoTitle, 
            ToDoDescription toDoDescription, 
            ToDoStatus toDoStatus, 
            ToDoCreationDate toDoCreationDate, 
            ToDoDueDate toDoDueDate,
            ToDoDeletedAt toDoDeletedAt,
            ToDoParentId toDoParentId)
        {
            ToDoId = toDoId;
            ToDoTitle = toDoTitle;
            ToDoDescription = toDoDescription;
            ToDoStatus = toDoStatus;
            ToDoCreationDate = toDoCreationDate;
            ToDoDueDate = toDoDueDate;
            ToDoDeletedAt = toDoDeletedAt;
            ToDoParentId = toDoParentId;
        }

        public static ToDoEntity Create(
            string toDoTitle,
            string? toDoDescription,
            DateTime? toDoDueDate)
        {
            return new ToDoEntity(
                ToDoId.New(),
                ToDoTitle.SetTitle(toDoTitle),
                ToDoDescription.SetDescription(toDoDescription),
                ToDoStatus.SetStatus(ToDoStatusEnum.NotStarted),
                ToDoCreationDate.SetDateNow(),
                ToDoDueDate.SetDate(toDoDueDate),
                ToDoDeletedAt.SetDate(null),
                ToDoParentId.SetGuid(null)
            );
        }

        public static ToDoEntity CreateWithParent(
            string toDoTitle,
            string? toDoDescription,
            DateTime? toDoDueDate,
            Guid toDoParentId)
        {
            return new ToDoEntity(
                ToDoId.New(),
                ToDoTitle.SetTitle(toDoTitle),
                ToDoDescription.SetDescription(toDoDescription),
                ToDoStatus.SetStatus(ToDoStatusEnum.NotStarted),
                ToDoCreationDate.SetDateNow(),
                ToDoDueDate.SetDate(toDoDueDate),
                ToDoDeletedAt.SetDate(null),
                ToDoParentId.SetGuid(toDoParentId)
            );
        }

        public static ToDoEntity RestoreEntity(
            ToDoId id,
            ToDoTitle toDoTitle,
            ToDoDescription toDoDescription,
            ToDoStatus toDoStatus,
            ToDoCreationDate toDoCreationDate,
            ToDoDueDate toDoDueDate,
            ToDoDeletedAt toDoDeletedAt,
            ToDoParentId toDoParentId)
        {
            return new ToDoEntity(
                id,
                toDoTitle,
                toDoDescription,
                toDoStatus,
                toDoCreationDate,
                toDoDueDate,
                toDoDeletedAt,
                toDoParentId
            );
        }

        public void UpdateTitle(string toDoTitle)
        {
            ToDoTitle = ToDoTitle.SetTitle(toDoTitle);
        }

        public void UpdateDescription(string toDoDescription)
        {
            ToDoDescription = ToDoDescription.SetDescription(toDoDescription);
        }

        public void UpdateStatus(ToDoStatusEnum toDoStatus)
        {
            ToDoStatus = ToDoStatus.SetStatus(toDoStatus);
        }

        public void UpdateDueDate(DateTime toDoDueDate)
        {
            ToDoDueDate = ToDoDueDate.SetDate(toDoDueDate);
        }

        public void SoftDelete()
        {
            ToDoDeletedAt = ToDoDeletedAt.SetNow();
        }

        public void EnsureCanBeSplit()
        {
            if (ToDoStatus.Value == ToDoStatusEnum.Cancelled || ToDoStatus.Value == ToDoStatusEnum.Finished)
            {
                throw new ToDoCanNotBeSplitException($"To-Do with ID {ToDoId.Value} can not be split because it is {ToDoStatus.Value}");
            }
            if (ToDoDueDate.Value != null && ToDoDueDate.Value < DateTime.UtcNow)
            {
                throw new ToDoCanNotBeSplitException($"To-Do with ID {ToDoId.Value} can not be split because its due date has passed");
            }
            if (ToDoDeletedAt.Value != null)
            {
                throw new ToDoCanNotBeSplitException($"To-Do with ID {ToDoId.Value} can not be split because it has been deleted");
            }
            if (ToDoParentId.Value != null)
            {
                throw new ToDoCanNotBeSplitException($"To-Do with ID {ToDoId.Value} can not be split because it is a child ToDo");
            }
        }
    }
}
