using ToDoList.Domain.ToDos.ValueObjects;

namespace ToDoList.API.ToDos.Contracts
{
    public record SubToDoProposalResponse
    {
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public Guid ParentId { get; set; }
    }
}
