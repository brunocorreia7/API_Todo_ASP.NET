using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.DTOs;
using TodoApi.Models;

namespace TodoApi.Services;

public class TodoService(AppDbContext db) : ITodoService
{
    public async Task<IEnumerable<TodoResponseDto>> GetAllAsync(bool? isCompleted = null)
    {
        var query = db.Todos.AsNoTracking();

        if (isCompleted.HasValue)
            query = query.Where(t => t.IsCompleted == isCompleted.Value);

        var items = await query.OrderByDescending(t => t.Id).ToListAsync();
        return items.Select(ToDto);
    }

    public async Task<TodoResponseDto?> GetByIdAsync(int id)
    {
        var item = await db.Todos.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        return item is null ? null : ToDto(item);
    }

    public async Task<TodoResponseDto> CreateAsync(CreateTodoDto dto)
    {
        var item = new TodoItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description?.Trim()
        };

        db.Todos.Add(item);
        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<TodoResponseDto?> UpdateAsync(int id, UpdateTodoDto dto)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return null;

        item.Title = dto.Title.Trim();
        item.Description = dto.Description?.Trim();
        SetCompletion(item, dto.IsCompleted);

        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<TodoResponseDto?> ToggleAsync(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return null;

        SetCompletion(item, !item.IsCompleted);

        await db.SaveChangesAsync();
        return ToDto(item);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await db.Todos.FindAsync(id);
        if (item is null) return false;

        db.Todos.Remove(item);
        await db.SaveChangesAsync();
        return true;
    }

    private static void SetCompletion(TodoItem item, bool completed)
    {
        if (item.IsCompleted == completed) return;

        item.IsCompleted = completed;
        item.CompletedAt = completed ? DateTime.UtcNow : null;
    }

    private static TodoResponseDto ToDto(TodoItem t) =>
        new(t.Id, t.Title, t.Description, t.IsCompleted, t.CreatedAt, t.CompletedAt);
}
