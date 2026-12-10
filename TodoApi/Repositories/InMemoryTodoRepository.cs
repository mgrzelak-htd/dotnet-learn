using System.Collections.Concurrent;
using TodoApi.Models;

namespace TodoApi.Repositories;

public sealed class InMemoryTodoRepository : ITodoRepository
{
    private readonly ConcurrentDictionary<int, Todo> _todos = new();
    private int _lastId;

    public Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Todo>>(_todos.Values.OrderBy(t => t.Id).ToList());

    public Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_todos.GetValueOrDefault(id));

    public Task<Todo> CreateAsync(TodoCreate todoCreate, CancellationToken cancellationToken = default)
    {
        var todo = new Todo(Interlocked.Increment(ref _lastId), todoCreate.Title, todoCreate.Completed);
        _todos[todo.Id] = todo;
        return Task.FromResult(todo);
    }

    public Task<Todo?> UpdateAsync(int id, TodoUpdate todoUpdate, CancellationToken cancellationToken = default)
    {
        if (_todos.TryGetValue(id, out var existing))
        {
            var updated = existing with { Title = todoUpdate.Title, Completed = todoUpdate.Completed };

            if (_todos.TryUpdate(id, updated, existing))
            {
                return Task.FromResult<Todo?>(updated);
            }
        }

        return Task.FromResult<Todo?>(null);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_todos.TryRemove(id, out _));
}
