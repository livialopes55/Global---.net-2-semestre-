using Asp.Versioning;
using FlexTime.Api.Data;
using FlexTime.Api.Infrastructure;
using FlexTime.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly ILogger<UsuariosController> _logger;

    public UsuariosController(AppDbContext context, ILogger<UsuariosController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<Usuario>>> GetUsuarios([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page <= 0 || pageSize <= 0)
            return BadRequest("Parâmetros de paginação inválidos.");

        var query = _context.Usuarios.AsNoTracking();

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var usuarios = await query
            .OrderBy(u => u.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new PagedResult<Usuario>
        {
            Items = usuarios,
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = totalPages,
            Links = BuildPaginationLinks(page, pageSize, totalPages)
        };

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Usuario>> GetUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);

        if (usuario == null)
            return NotFound();

        Response.Headers.Add("X-Resource-Links", $"self:/api/v1/usuarios/{id};tarefas:/api/v1/tarefas?usuarioId={id};relatorioSemanal:/api/v1/relatorios/semanal?usuarioId={id}");

        return Ok(usuario);
    }

    [HttpPost]
    public async Task<ActionResult<Usuario>> PostUsuario(Usuario usuario)
    {
        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usuário {UsuarioId} criado", usuario.Id);

        return CreatedAtAction(nameof(GetUsuario), new { id = usuario.Id, version = HttpContext.GetRequestedApiVersion()!.ToString() }, usuario);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutUsuario(int id, Usuario usuario)
    {
        if (id != usuario.Id)
            return BadRequest("Id do usuário não confere.");

        _context.Entry(usuario).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
            _logger.LogInformation("Usuário {UsuarioId} atualizado", usuario.Id);
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!UsuarioExists(id))
                return NotFound();
            throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteUsuario(int id)
    {
        var usuario = await _context.Usuarios.FindAsync(id);
        if (usuario == null)
            return NotFound();

        _context.Usuarios.Remove(usuario);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Usuário {UsuarioId} excluído", id);

        return NoContent();
    }

    private bool UsuarioExists(int id)
    {
        return _context.Usuarios.Any(e => e.Id == id);
    }

    private List<LinkDto> BuildPaginationLinks(int page, int pageSize, int totalPages)
    {
        var links = new List<LinkDto>
        {
            new LinkDto
            {
                Rel = "self",
                Href = Url.ActionLink(nameof(GetUsuarios), values: new { page, pageSize, version = HttpContext.GetRequestedApiVersion()!.ToString() }) ?? string.Empty,
                Method = "GET"
            }
        };

        if (page < totalPages)
        {
            links.Add(new LinkDto
            {
                Rel = "next",
                Href = Url.ActionLink(nameof(GetUsuarios), values: new { page = page + 1, pageSize, version = HttpContext.GetRequestedApiVersion()!.ToString() }) ?? string.Empty,
                Method = "GET"
            });
        }

        if (page > 1)
        {
            links.Add(new LinkDto
            {
                Rel = "prev",
                Href = Url.ActionLink(nameof(GetUsuarios), values: new { page = page - 1, pageSize, version = HttpContext.GetRequestedApiVersion()!.ToString() }) ?? string.Empty,
                Method = "GET"
            });
        }

        return links;
    }
}
