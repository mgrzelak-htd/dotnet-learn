namespace TodoApi.Contracts.Todos;

public record CreateTodoRequest
{
    public required string Title { get; init; }

    public bool Completed { get; init; }
}
