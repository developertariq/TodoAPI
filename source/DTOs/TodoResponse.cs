namespace TodoAPI.DTOs;

public record TodoResponse(long Id, string Title, bool IsComplete);