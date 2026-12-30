using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.API.ToDos.Contracts
{
    public record ToDoApiResponse
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ToDoStatusEnum Status { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? DueDate { get; set; }
        public Guid? ToDoParentId { get; set; }
    }
}
