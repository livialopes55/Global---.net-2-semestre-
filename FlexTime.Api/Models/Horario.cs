namespace FlexTime.Api.Models;

public class Horario
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public int DiaSemana { get; set; }
    public TimeSpan HoraInicio { get; set; }
    public TimeSpan HoraFim { get; set; }
    public string Tipo { get; set; } = string.Empty;

    public Usuario? Usuario { get; set; }
}
