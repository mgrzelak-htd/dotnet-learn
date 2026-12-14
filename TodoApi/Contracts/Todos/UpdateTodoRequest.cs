using System.ComponentModel.DataAnnotations;

namespace TodoApi.Contracts.Todos;

public record UpdateTodoRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    public required bool Completed { get; init; }
}
