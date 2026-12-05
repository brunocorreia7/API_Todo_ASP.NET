using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TodoApi.DTOs;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
[Produces("application/json")]
public class TodosController(ITodoService service) : ControllerBase
{
    /// <summary>Lista todas as tarefas (filtro opcional por status).</summary>
    [HttpGet]
    [ProducesResponseType<IEnumerable<TodoResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<TodoResponseDto>>> GetAll([FromQuery] bool? isCompleted)
        => Ok(await service.GetAllAsync(isCompleted));

    /// <summary>Busca uma tarefa pelo ID.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TodoResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponseDto>> GetById(int id)
    {
        var todo = await service.GetByIdAsync(id);
        return todo is null ? NotFound() : Ok(todo);
    }

    /// <summary>Cria uma nova tarefa.</summary>
    [HttpPost]
    [ProducesResponseType<TodoResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TodoResponseDto>> Create(CreateTodoDto dto)
    {
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    /// <summary>Atualiza uma tarefa existente.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TodoResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponseDto>> Update(int id, UpdateTodoDto dto)
    {
        var updated = await service.UpdateAsync(id, dto);
        return updated is null ? NotFound() : Ok(updated);
    }

    /// <summary>Alterna o status (concluída / pendente).</summary>
    [HttpPatch("{id:int}/toggle")]
    [ProducesResponseType<TodoResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TodoResponseDto>> Toggle(int id)
    {
        var todo = await service.ToggleAsync(id);
        return todo is null ? NotFound() : Ok(todo);
    }

    /// <summary>Remove uma tarefa.</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? NoContent() : NotFound();
}
