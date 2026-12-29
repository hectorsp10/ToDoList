using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.API.ToDos.Contracts
{
    public record SubToDoProposal
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public ToDoStatusEnum Status { get; set; }
        public DateTime? DueDate { get; set; }
    }
}
