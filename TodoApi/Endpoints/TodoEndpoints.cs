using TodoApi.Models;
using TodoApi.Repositories;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todos").WithTags("Todos");

        group.MapGet("/", async (ITodoRepository repo, CancellationToken ct) =>
            TypedResults.Ok(await repo.GetAllAsync(ct)));

        group.MapGet("/{id:int}", async (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.GetByIdAsync(id, ct) is { } todo
                ? Results.Ok(todo)
                : Results.NotFound())
            .WithName("GetTodoById");

        group.MapPost("/", async (TodoCreate input, ITodoRepository repo, CancellationToken ct) =>
        {
            var todo = await repo.CreateAsync(input, ct);
            return Results.CreatedAtRoute("GetTodoById", new { id = todo.Id }, todo);
        });

        group.MapPut("/{id:int}", async (int id, TodoUpdate input, ITodoRepository repo, CancellationToken ct) =>
            await repo.UpdateAsync(id, input, ct) is { } todo
                ? Results.Ok(todo)
                : Results.NotFound());

        group.MapDelete("/{id:int}", async (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.DeleteAsync(id, ct) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
