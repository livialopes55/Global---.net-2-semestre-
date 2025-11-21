using Asp.Versioning;
using FlexTime.Api.Data;
using FlexTime.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class HorariosController : ControllerBase
{
    private readonly AppDbContext _context;

    public HorariosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Horario>>> GetHorarios([FromQuery] int usuarioId)
    {
        if (usuarioId <= 0)
            return BadRequest("usuarioId é obrigatório.");

        var horarios = await _context.Horarios
            .AsNoTracking()
            .Where(h => h.UsuarioId == usuarioId)
            .OrderBy(h => h.DiaSemana)
            .ThenBy(h => h.HoraInicio)
            .ToListAsync();

        return Ok(horarios);
    }

    [HttpPost]
    public async Task<ActionResult<Horario>> PostHorario(Horario horario)
    {
        _context.Horarios.Add(horario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetHorarios), new { usuarioId = horario.UsuarioId, version = HttpContext.GetRequestedApiVersion()!.ToString() }, horario);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutHorario(int id, Horario horario)
    {
        if (id != horario.Id)
            return BadRequest("Id do horário não confere.");

        _context.Entry(horario).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHorario(int id)
    {
        var horario = await _context.Horarios.FindAsync(id);
        if (horario == null)
            return NotFound();

        _context.Horarios.Remove(horario);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
