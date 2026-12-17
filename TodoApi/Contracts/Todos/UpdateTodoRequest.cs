namespace TodoApi.Contracts.Todos;

public record UpdateTodoRequest
{
    public string? Title { get; init; }

    public bool? Completed { get; init; }
}
