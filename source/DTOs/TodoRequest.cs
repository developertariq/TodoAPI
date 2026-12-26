using System.ComponentModel.DataAnnotations;

namespace TodoAPI.DTOs;

public record CreateTodoRequest(
    [property: Required, StringLength(200)] string Title,
    bool IsComplete = false
);

public record UpdateTodoRequest(
    long Id,
    [property: Required, StringLength(200)] string Title,
    bool IsComplete
);