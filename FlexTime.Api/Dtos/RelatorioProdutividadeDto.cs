namespace FlexTime.Api.Dtos;

public class RelatorioProdutividadeDto
{
    public int UsuarioId { get; set; }
    public DateTime SemanaInicio { get; set; }
    public DateTime SemanaFim { get; set; }
    public double TotalHorasTrabalhadas { get; set; }
    public double MediaNivelFoco { get; set; }
    public double MediaNivelBemEstar { get; set; }
    public int TotalTarefasConcluidas { get; set; }
    public string Recomendacoes { get; set; } = string.Empty;
}
