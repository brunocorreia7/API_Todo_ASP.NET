using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<PagedResult<TodoResponseDto>> GetAllAsync(int page, int pageSize, bool? isCompleted = null);
    Task<TodoResponseDto?> GetByIdAsync(int id);
    Task<TodoResponseDto> CreateAsync(CreateTodoDto dto);
    Task<TodoResponseDto?> UpdateAsync(int id, UpdateTodoDto dto);
    Task<TodoResponseDto?> ToggleAsync(int id);
    Task<bool> DeleteAsync(int id);
}
