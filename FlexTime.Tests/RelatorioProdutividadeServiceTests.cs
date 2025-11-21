using System;
using System.Threading.Tasks;
using FlexTime.Api.Data;
using FlexTime.Api.Models;
using FlexTime.Api.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace FlexTime.Tests;

public class RelatorioProdutividadeServiceTests
{
    private AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    [Fact]
    public async Task GerarRelatorioSemanalAsync_DeveRetornarRelatorio_QuandoExistiremDados()
    {
        using var context = CreateContext();
        var service = new RelatorioProdutividadeService(context);

        var usuario = new Usuario
        {
            Nome = "Teste",
            Email = "teste@teste.com"
        };

        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();

        var checkin = new Checkin
        {
            UsuarioId = usuario.Id,
            DataHoraInicio = DateTime.UtcNow.AddHours(-2),
            DataHoraFim = DateTime.UtcNow,
            NivelFoco = 4,
            NivelBemEstar = 3
        };

        context.Checkins.Add(checkin);

        var tarefa = new Tarefa
        {
            UsuarioId = usuario.Id,
            Titulo = "Tarefa 1",
            Status = "Concluida",
            DataConclusao = DateTime.UtcNow
        };

        context.Tarefas.Add(tarefa);
        await context.SaveChangesAsync();

        var relatorio = await service.GerarRelatorioSemanalAsync(usuario.Id, DateTime.UtcNow);

        Assert.NotNull(relatorio);
        Assert.Equal(usuario.Id, relatorio!.UsuarioId);
        Assert.True(relatorio.TotalHorasTrabalhadas > 0);
        Assert.True(relatorio.TotalTarefasConcluidas >= 1);
    }
}
