namespace ToDoList.API.ToDos.Contracts
{
    public record CreateSubToDoRequest
    {
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public Guid ToDoParentId { get; init; }
    }
}
