namespace ToDoList.API.ToDos.Contracts
{
    public record SearchToDoRequest
    {
        public string? TitleContains { get; init; }
        public DateTime? DueDateFrom { get; init; }
        public DateTime? DueDateTo { get; init; }
        public DateTime? CreationDateFrom { get; init; }
        public DateTime? CreationDateTo { get; init; }
    }
}
