using System.ComponentModel.DataAnnotations;

namespace TodoApi.Contracts.Todos;

public record UpdateTodoRequest
{
    [MaxLength(200)]
    public string? Title { get; init; }

    public bool? Completed { get; init; }
}
