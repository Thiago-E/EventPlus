using System.ComponentModel.DataAnnotations;

namespace EventPlus.WebAPI.DTO;

public class LoginDTO
{
    [Required(ErrorMessage = "O Email do tipo de evento é obrigatorio!")]
    public string Email { get; set; } = null!;

    [Required(ErrorMessage = "A senha do tipo de evento é obrigatorio!")]
    public string Senha { get; set; } = null!;
}
