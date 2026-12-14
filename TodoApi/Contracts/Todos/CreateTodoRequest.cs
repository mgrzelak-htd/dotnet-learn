using System.ComponentModel.DataAnnotations;

namespace TodoApi.Contracts.Todos;

public record CreateTodoRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    public bool Completed { get; init; }
}
