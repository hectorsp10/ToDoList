namespace ToDoList.API.ToDos.Contracts
{
    public record UpdateToDoRequest
    {
        public string Title { get; init; } = null!;
        public string? Description { get; init; }
        public int Status { get; init; }
        public DateTime? DueDate { get; init; }
    }
}
