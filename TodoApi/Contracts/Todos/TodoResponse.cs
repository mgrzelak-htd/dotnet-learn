using TodoApi.Models;

namespace TodoApi.Contracts.Todos;

public record TodoResponse(int Id, string Title, bool Completed)
{
    public static TodoResponse From(Todo todo) => new(todo.Id, todo.Title, todo.Completed);
}
