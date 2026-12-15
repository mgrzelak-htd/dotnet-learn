using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Repositories;

public sealed class TodoRepository(TodoDbContext db) : ITodoRepository
{
    public async Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await db.Todos.AsNoTracking().OrderBy(t => t.Id).ToListAsync(cancellationToken);

    public Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        db.Todos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<Todo> CreateAsync(string title, bool completed, CancellationToken cancellationToken = default)
    {
        var todo = new Todo(0, title, completed);
        db.Todos.Add(todo);
        await db.SaveChangesAsync(cancellationToken);
        return todo;
    }

    public async Task<Todo?> UpdateAsync(int id, string? title, bool? completed, CancellationToken cancellationToken = default)
    {
        var updated = await db.Todos
            .Where(t => t.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(t => t.Title, t => title ?? t.Title)
                .SetProperty(t => t.Completed, t => completed ?? t.Completed), cancellationToken);

        return updated == 0 ? null : await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        await db.Todos.Where(t => t.Id == id).ExecuteDeleteAsync(cancellationToken) > 0;
}
