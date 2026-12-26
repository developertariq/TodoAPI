using System.ComponentModel.DataAnnotations;

namespace TodoAPI.DTOs;

public record CreateTodoRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; init; } = string.Empty;

    public bool IsComplete { get; init; } = false;
}

public record UpdateTodoRequest
{
    [Required]
    [StringLength(200)]
    public string Title { get; init; } = string.Empty;
    [Required]
    public bool IsComplete { get; init; }
}
