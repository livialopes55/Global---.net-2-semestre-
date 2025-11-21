namespace FlexTime.Api.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Cargo { get; set; } = string.Empty;
    public string Area { get; set; } = string.Empty;
    public string ModoTrabalhoPreferido { get; set; } = string.Empty;
    public DateTime DataCadastro { get; set; } = DateTime.UtcNow;

    public ICollection<Tarefa> Tarefas { get; set; } = new List<Tarefa>();
    public ICollection<Checkin> Checkins { get; set; } = new List<Checkin>();
    public ICollection<Horario> Horarios { get; set; } = new List<Horario>();
}
