namespace FlexTime.Api.Models;

public class Checkin
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public DateTime DataHoraInicio { get; set; } = DateTime.UtcNow;
    public DateTime? DataHoraFim { get; set; }
    public string Local { get; set; } = string.Empty;
    public int NivelFoco { get; set; }
    public int NivelBemEstar { get; set; }
    public string? Observacoes { get; set; }

    public Usuario? Usuario { get; set; }
}
