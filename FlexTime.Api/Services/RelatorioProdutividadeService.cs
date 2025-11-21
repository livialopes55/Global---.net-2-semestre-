using FlexTime.Api.Data;
using FlexTime.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace FlexTime.Api.Services;

public class RelatorioProdutividadeService
{
    private readonly AppDbContext _context;

    public RelatorioProdutividadeService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RelatorioProdutividadeDto?> GerarRelatorioSemanalAsync(int usuarioId, DateTime dataReferencia)
    {
        var inicioSemana = dataReferencia.Date.AddDays(-(int)dataReferencia.DayOfWeek + (int)DayOfWeek.Monday);
        var fimSemana = inicioSemana.AddDays(7).AddTicks(-1);

        var checkins = await _context.Checkins
            .Where(c => c.UsuarioId == usuarioId && c.DataHoraInicio >= inicioSemana && c.DataHoraInicio <= fimSemana)
            .ToListAsync();

        if (!checkins.Any())
            return null;

        var tarefasConcluidas = await _context.Tarefas
            .Where(t => t.UsuarioId == usuarioId && t.DataConclusao != null && t.DataConclusao >= inicioSemana && t.DataConclusao <= fimSemana)
            .CountAsync();

        double totalHoras = checkins
            .Where(c => c.DataHoraFim != null)
            .Sum(c => (c.DataHoraFim.Value - c.DataHoraInicio).TotalHours);

        double mediaFoco = checkins.Average(c => c.NivelFoco);
        double mediaBemEstar = checkins.Average(c => c.NivelBemEstar);

        var recomendacoes = "Mantenha uma rotina equilibrada entre foco e descanso.";
        if (mediaBemEstar < 3)
        {
            recomendacoes = "Avalie pausas mais frequentes e ajuste sua carga de trabalho para melhorar o bem-estar.";
        }

        return new RelatorioProdutividadeDto
        {
            UsuarioId = usuarioId,
            SemanaInicio = inicioSemana,
            SemanaFim = fimSemana,
            TotalHorasTrabalhadas = Math.Round(totalHoras, 2),
            MediaNivelFoco = Math.Round(mediaFoco, 2),
            MediaNivelBemEstar = Math.Round(mediaBemEstar, 2),
            TotalTarefasConcluidas = tarefasConcluidas,
            Recomendacoes = recomendacoes
        };
    }
}
