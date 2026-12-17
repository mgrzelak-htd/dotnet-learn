using System.Globalization;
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

        var byId = group.MapGroup("/{id:int}").AddEndpointFilter(RequirePositiveId);

        byId.MapGet("/", async Task<Results<Ok<TodoResponse>, NotFound>> (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.GetByIdAsync(id, ct) is { } todo
                ? TypedResults.Ok(TodoResponse.From(todo))
                : TypedResults.NotFound())
            .WithName("GetTodoById");

        byId.MapPut("/", async Task<Results<Ok<TodoResponse>, NotFound>> (int id, UpdateTodoRequest request, ITodoRepository repo, CancellationToken ct) =>
            await repo.UpdateAsync(id, request.Title, request.Completed, ct) is { } todo
                ? TypedResults.Ok(TodoResponse.From(todo))
                : TypedResults.NotFound());

        byId.MapDelete("/", async Task<Results<NoContent, NotFound>> (int id, ITodoRepository repo, CancellationToken ct) =>
            await repo.DeleteAsync(id, ct) ? TypedResults.NoContent() : TypedResults.NotFound());

        return app;
    }

    private static async ValueTask<object?> RequirePositiveId(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var raw = Convert.ToString(context.HttpContext.Request.RouteValues["id"], CultureInfo.InvariantCulture);

        return int.TryParse(raw, CultureInfo.InvariantCulture, out var id) && id >= 1
            ? await next(context)
            : TypedResults.ValidationProblem(new Dictionary<string, string[]> { ["id"] = ["The id is not in the correct format."] });
    }
}
