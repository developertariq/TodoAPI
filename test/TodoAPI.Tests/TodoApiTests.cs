using System.Data.Common;
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TodoAPI.Data;
using TodoAPI.Models;
using TodoAPI.DTOs;
using Xunit;

namespace TodoAPI.Tests;

public class TodoApiTests : IClassFixture<TodoApiFactory>
{
    private readonly HttpClient _client;
    public TodoApiTests(TodoApiFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task Post_BlankTitle_Returns400()
    {
        var response = await _client.PostAsJsonAsync("/api/todo", new { title = "", isComplete = false });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Post_ThenGet_ReturnsCreatedItem()
    {
        var created = await _client.PostAsJsonAsync("/api/todo", new { title = "Integration", isComplete = false });
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var item = await created.Content.ReadFromJsonAsync<TodoResponse>();
        var fetched = await _client.GetAsync($"/api/todo/{item!.Id}");
        Assert.Equal(HttpStatusCode.OK, fetched.StatusCode);
    }

    [Fact]
    public async Task Update_ExistingItem_Returns204()
    {
        var created = await _client.PostAsJsonAsync("/api/todo", new { title = "Integration", isComplete = false });
        var item = await created.Content.ReadFromJsonAsync<TodoResponse>();

        var updated = await _client.PutAsJsonAsync($"/api/todo/{item!.Id}", new { title = "Integration", isComplete = true });
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
    }

    [Fact]
    public async Task Update_NonExistingItem_Returns404()
    {
        var updated = await _client.PutAsJsonAsync($"/api/todo/999", new { title = "Integration", isComplete = true });
        Assert.Equal(HttpStatusCode.NotFound, updated.StatusCode);
    }

    [Fact]
    public async Task Delete_ExistingItem_Returns204()
    {
        var created = await _client.PostAsJsonAsync("/api/todo", new { title = "Integration", isComplete = false });
        var item = await created.Content.ReadFromJsonAsync<TodoResponse>();

        var updated = await _client.DeleteAsync($"/api/todo/{item!.Id}");
        Assert.Equal(HttpStatusCode.NoContent, updated.StatusCode);
    }

    [Fact]
    public async Task Delete_NonExistingItem_Returns404()
    {
        var updated = await _client.DeleteAsync($"/api/todo/999");
        Assert.Equal(HttpStatusCode.NotFound, updated.StatusCode);
    }
}
