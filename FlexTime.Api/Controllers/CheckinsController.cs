using Asp.Versioning;
using FlexTime.Api.Data;
using FlexTime.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class CheckinsController : ControllerBase
{
    private readonly AppDbContext _context;

    public CheckinsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<ActionResult<Checkin>> PostCheckin(Checkin checkin)
    {
        _context.Checkins.Add(checkin);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCheckin), new { id = checkin.Id, version = HttpContext.GetRequestedApiVersion()!.ToString() }, checkin);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Checkin>> GetCheckin(int id)
    {
        var checkin = await _context.Checkins.FindAsync(id);
        if (checkin == null)
            return NotFound();

        return Ok(checkin);
    }

    [HttpPut("{id}/finalizar")]
    public async Task<IActionResult> FinalizarCheckin(int id, [FromBody] DateTime dataHoraFim)
    {
        var checkin = await _context.Checkins.FindAsync(id);
        if (checkin == null)
            return NotFound();

        checkin.DataHoraFim = dataHoraFim;
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
