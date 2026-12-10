namespace TodoApi.Models;

public record Todo(int Id, string Title, bool Completed);

public record TodoCreate(string Title, bool Completed = false);

public record TodoUpdate(string Title, bool Completed);
