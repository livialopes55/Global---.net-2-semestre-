using Asp.Versioning;
using FlexTime.Api.Data;
using FlexTime.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class TarefasController : ControllerBase
{
    private readonly AppDbContext _context;

    public TarefasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarefa>>> GetTarefas([FromQuery] int usuarioId, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (usuarioId <= 0)
            return BadRequest("usuarioId é obrigatório.");

        var query = _context.Tarefas.AsNoTracking().Where(t => t.UsuarioId == usuarioId);

        var totalItems = await query.CountAsync();
        var tarefas = await query
            .OrderByDescending(t => t.DataCriacao)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        Response.Headers.Add("X-Total-Count", totalItems.ToString());

        return Ok(tarefas);
    }

    [HttpPost]
    public async Task<ActionResult<Tarefa>> PostTarefa(Tarefa tarefa)
    {
        _context.Tarefas.Add(tarefa);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetTarefas), new { usuarioId = tarefa.UsuarioId, version = HttpContext.GetRequestedApiVersion()!.ToString() }, tarefa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTarefa(int id, Tarefa tarefa)
    {
        if (id != tarefa.Id)
            return BadRequest("Id da tarefa não confere.");

        _context.Entry(tarefa).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarefa(int id)
    {
        var tarefa = await _context.Tarefas.FindAsync(id);
        if (tarefa == null)
            return NotFound();

        _context.Tarefas.Remove(tarefa);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
