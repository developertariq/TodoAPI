using TodoAPI.Models;

namespace TodoAPI.DTOs;

public static class TodoMappings
{
    public static TodoResponse ToResponse(this TodoItem item) =>
        new(item.Id, item.Title, item.IsComplete);
}