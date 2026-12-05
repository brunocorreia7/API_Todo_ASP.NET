using TodoApi.DTOs;

namespace TodoApi.Services;

public interface ITodoService
{
    Task<IEnumerable<TodoResponseDto>> GetAllAsync(bool? isCompleted = null);
    Task<TodoResponseDto?> GetByIdAsync(int id);
    Task<TodoResponseDto> CreateAsync(CreateTodoDto dto);
    Task<TodoResponseDto?> UpdateAsync(int id, UpdateTodoDto dto);
    Task<TodoResponseDto?> ToggleAsync(int id);
    Task<bool> DeleteAsync(int id);
}
