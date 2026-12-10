namespace TodoApi.Contracts.Todos;

public record CreateTodoRequest(string Title, bool Completed = false);
