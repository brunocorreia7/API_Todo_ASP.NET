using System.Net;
using System.Net.Http.Json;
using TodoApi.DTOs;
using Xunit;

namespace TodoApi.IntegrationTests;

public sealed class TodosEndpointsTests : IDisposable
{
    private readonly TodoApiFactory _factory = new();
    private readonly HttpClient _client;

    public TodosEndpointsTests()
    {
        _client = _factory.CreateAuthenticatedClient();
    }

    [Fact]
    public async Task Create_TrimsFields_AndReturnsLocationAndCreatedTodo()
    {
        var response = await _client.PostAsJsonAsync("/api/todos", new
        {
            title = "  Comprar leite  ",
            description = "  Integral  "
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var todo = await response.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(todo);
        Assert.True(todo.Id > 0);
        Assert.Equal("Comprar leite", todo.Title);
        Assert.Equal("Integral", todo.Description);
        Assert.False(todo.IsCompleted);
        Assert.Null(todo.CompletedAt);
    }

    [Theory]
    [InlineData("   ")]
    public async Task Create_RejectsInvalidTitle(string title)
    {
        var response = await _client.PostAsJsonAsync("/api/todos", new { title });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Create_RejectsTitleLongerThanLimit()
    {
        var response = await _client.PostAsJsonAsync("/api/todos", new { title = new string('a', 101) });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_FiltersByCompletionStatus()
    {
        await _client.PostAsJsonAsync("/api/todos", new { title = "Pendente" });
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new { title = "Concluída" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(created);

        await _client.PatchAsync($"/api/todos/{created.Id}/toggle", null);

        var completed = await _client.GetFromJsonAsync<List<TodoResponseDto>>("/api/todos?isCompleted=true");
        var pending = await _client.GetFromJsonAsync<List<TodoResponseDto>>("/api/todos?isCompleted=false");

        Assert.NotNull(completed);
        Assert.NotNull(pending);
        Assert.Single(completed);
        Assert.Equal("Concluída", completed[0].Title);
        Assert.Single(pending);
        Assert.Equal("Pendente", pending[0].Title);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundForMissingTodo()
    {
        var response = await _client.GetAsync("/api/todos/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ChangesFieldsAndSetsCompletionTimestamp()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new { title = "Rascunho" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(created);

        var response = await _client.PutAsJsonAsync($"/api/todos/{created.Id}", new
        {
            title = "  Revisado  ",
            description = "  Detalhes  ",
            isCompleted = true
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(updated);
        Assert.Equal("Revisado", updated.Title);
        Assert.Equal("Detalhes", updated.Description);
        Assert.True(updated.IsCompleted);
        Assert.NotNull(updated.CompletedAt);
    }

    [Fact]
    public async Task Toggle_AlternatesStatusAndClearsCompletionTimestamp()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new { title = "Alternar" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(created);

        var firstToggle = await _client.PatchAsync($"/api/todos/{created.Id}/toggle", null);
        var completed = await firstToggle.Content.ReadFromJsonAsync<TodoResponseDto>();
        var secondToggle = await _client.PatchAsync($"/api/todos/{created.Id}/toggle", null);
        var pending = await secondToggle.Content.ReadFromJsonAsync<TodoResponseDto>();

        Assert.Equal(HttpStatusCode.OK, firstToggle.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondToggle.StatusCode);
        Assert.NotNull(completed);
        Assert.True(completed.IsCompleted);
        Assert.NotNull(completed.CompletedAt);
        Assert.NotNull(pending);
        Assert.False(pending.IsCompleted);
        Assert.Null(pending.CompletedAt);
    }

    [Fact]
    public async Task Delete_RemovesExistingTodoAndReturnsNotFoundAfterward()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/todos", new { title = "Excluir" });
        var created = await createResponse.Content.ReadFromJsonAsync<TodoResponseDto>();
        Assert.NotNull(created);

        var deleteResponse = await _client.DeleteAsync($"/api/todos/{created.Id}");
        var getResponse = await _client.GetAsync($"/api/todos/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
