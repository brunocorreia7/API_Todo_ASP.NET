using System.ComponentModel.DataAnnotations;

namespace TodoApi.DTOs;

public record CreateTodoDto(
    [Required, StringLength(100, MinimumLength = 1)] string Title,
    [StringLength(500)] string? Description);

public record UpdateTodoDto(
    [Required, StringLength(100, MinimumLength = 1)] string Title,
    [StringLength(500)] string? Description,
    bool IsCompleted);

public record TodoResponseDto(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    DateTime CreatedAt,
    DateTime? CompletedAt);

public record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalCount,
    int TotalPages);
