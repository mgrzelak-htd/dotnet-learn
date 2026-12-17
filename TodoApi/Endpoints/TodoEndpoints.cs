using Microsoft.AspNetCore.Http.HttpResults;
using SharpGrip.FluentValidation.AutoValidation.Endpoints.Extensions;
using TodoApi.Contracts.Todos;
using TodoApi.Repositories;

namespace TodoApi.Endpoints;

public static class TodoEndpoints
{
    public static IEndpointRouteBuilder MapTodoEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/todos").WithTags("Todos").AddFluentValidationAutoValidation();

        group.MapGet("/", async (ITodoRepository repo, CancellationToken ct) =>
            TypedResults.Ok((await repo.GetAllAsync(ct)).Select(TodoResponse.From)));

        group.MapPost("/", async (CreateTodoRequest request, ITodoRepository repo, CancellationToken ct) =>
        {
            var todo = await repo.CreateAsync(request.Title, request.Completed, ct);
            return TypedResults.CreatedAtRoute(TodoResponse.From(todo), "GetTodoById", new { id = todo.Id });
        });

        group.MapGet("/{id:int}", async Task<Results<Ok<TodoResponse>, NotFound>> (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.GetByIdAsync(id, ct) is { } todo
                ? TypedResults.Ok(TodoResponse.From(todo))
                : TypedResults.NotFound())
            .WithName("GetTodoById");

        group.MapPut("/{id:int}", async Task<Results<Ok<TodoResponse>, NotFound>> (int id, UpdateTodoRequest request, ITodoRepository repo, CancellationToken ct) =>
            await repo.UpdateAsync(id, request.Title, request.Completed, ct) is { } todo
                ? TypedResults.Ok(TodoResponse.From(todo))
                : TypedResults.NotFound());

        group.MapDelete("/{id:int}", async Task<Results<NoContent, NotFound>> (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.DeleteAsync(id, ct) ? TypedResults.NoContent() : TypedResults.NotFound());

        return app;
    }
}
