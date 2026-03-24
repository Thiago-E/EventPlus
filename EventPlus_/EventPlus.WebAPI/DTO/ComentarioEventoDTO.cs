using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.DTO;

public class ComentarioEventoDTO
{
    public string? Descrição { get; set; } =  null!;
    public  Guid? IdEvento { get; set; } = null!;
    public  Guid? IdUsuario { get; set; } = null!;

}
