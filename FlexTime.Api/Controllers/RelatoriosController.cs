using Asp.Versioning;
using FlexTime.Api.Dtos;
using FlexTime.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace FlexTime.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class RelatoriosController : ControllerBase
{
    private readonly RelatorioProdutividadeService _service;

    public RelatoriosController(RelatorioProdutividadeService service)
    {
        _service = service;
    }

    [HttpGet("semanal")]
    public async Task<ActionResult<RelatorioProdutividadeDto>> GetRelatorioSemanal([FromQuery] int usuarioId, [FromQuery] DateTime dataReferencia)
    {
        if (usuarioId <= 0)
            return BadRequest("usuarioId é obrigatório.");

        var relatorio = await _service.GerarRelatorioSemanalAsync(usuarioId, dataReferencia);

        if (relatorio == null)
            return NotFound("Nenhum dado encontrado para o período informado.");

        return Ok(relatorio);
    }
}
