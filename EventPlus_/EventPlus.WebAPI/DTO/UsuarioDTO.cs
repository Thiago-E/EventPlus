using System.ComponentModel.DataAnnotations;

namespace EventPlus.WebAPI.DTO;

public class UsuarioDTO
{
    [Required(ErrorMessage = "O Nome,Senha, Email e tipo de Usuario é obrigatorio!")]
    public string? Email { get; set; }
    public string? Senha { get; set; }
    public string? Nome { get; set; }
    public Guid ? IdTipoUsuario { get; set; }

}
