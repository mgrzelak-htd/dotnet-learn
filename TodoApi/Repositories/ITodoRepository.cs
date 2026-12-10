using TodoApi.Models;

namespace TodoApi.Repositories;

public interface ITodoRepository
{
    Task<IReadOnlyList<Todo>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Todo?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Todo> CreateAsync(TodoCreate todoCreate, CancellationToken cancellationToken = default);
    Task<Todo?> UpdateAsync(int id, TodoUpdate todoUpdate, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
