using TodoApi.Contracts.Todos;
using TodoApi.Repositories;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todos").WithTags("Todos");

        group.MapGet("/", async (ITodoRepository repo, CancellationToken ct) =>
            TypedResults.Ok((await repo.GetAllAsync(ct)).Select(TodoResponse.From)));

        group.MapGet("/{id:int}", async (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.GetByIdAsync(id, ct) is { } todo
                ? Results.Ok(TodoResponse.From(todo))
                : Results.NotFound())
            .WithName("GetTodoById");

        group.MapPost("/", async (CreateTodoRequest request, ITodoRepository repo, CancellationToken ct) =>
        {
            var todo = await repo.CreateAsync(request.Title, request.Completed, ct);
            return Results.CreatedAtRoute("GetTodoById", new { id = todo.Id }, TodoResponse.From(todo));
        });

        group.MapPut("/{id:int}", async (int id, UpdateTodoRequest request, ITodoRepository repo, CancellationToken ct) =>
            await repo.UpdateAsync(id, request.Title, request.Completed, ct) is { } todo
                ? Results.Ok(TodoResponse.From(todo))
                : Results.NotFound());

        group.MapDelete("/{id:int}", async (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.DeleteAsync(id, ct) ? Results.NoContent() : Results.NotFound());

        return app;
    }
}
