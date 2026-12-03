namespace ToDoList.API.ToDos.Contracts
{
    public record CreateToDoRequest
    {
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
    }
}
