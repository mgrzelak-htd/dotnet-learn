using System.Net;
using TodoApi.Contracts.Todos;

namespace TodoApi.IntegrationTests;

public class TodoEndpointsTests(TodoApiFactory factory) : IClassFixture<TodoApiFactory>, IAsyncLifetime
{
    private readonly HttpClient _client = factory.CreateClient();

    public ValueTask InitializeAsync() => new(factory.ResetDatabaseAsync());

    public ValueTask DisposeAsync()
    {
        _client.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }

    [Fact]
    public async Task CreateThenGet_ValidTitle_ReturnsCreatedTodo()
    {
        var created = await _client.PostAsJsonAsync("/todos", new { title = "Buy milk" }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var todo = await created.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(todo);

        var fetched = await _client.GetFromJsonAsync<TodoResponse>($"/todos/{todo.Id}", TestContext.Current.CancellationToken);
        Assert.Equal(new TodoResponse(todo.Id, "Buy milk", false), fetched);
    }

    [Fact]
    public async Task Create_EmptyTitle_ReturnsBadRequest()
    {
        var response = await _client.PostAsJsonAsync("/todos", new { title = "" }, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetById_UnknownId_ReturnsNotFound()
    {
        var response = await _client.GetAsync("/todos/999999", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingTodo_ReturnsNoContentAndRemovesTodo()
    {
        var created = await _client.PostAsJsonAsync("/todos", new { title = "x" }, TestContext.Current.CancellationToken);
        var todo = await created.Content.ReadFromJsonAsync<TodoResponse>(TestContext.Current.CancellationToken);

        var deleted = await _client.DeleteAsync($"/todos/{todo!.Id}", TestContext.Current.CancellationToken);
        var after = await _client.GetAsync($"/todos/{todo.Id}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, after.StatusCode);
    }
}
