using EventPlus.WebAPI.DTO;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlus.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsuarioController : ControllerBase
{
    private readonly IUsuarioRepository _usuarioRepository;

    public UsuarioController(IUsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    /// <summary>
    /// Endpoint da API que faz a chamada para o metodo de buscar um usuario por id
    /// </summary>
    /// <param name="id">id do usuario a ser buscado</param>
    /// <returns>Status code 200 e o usuario buscado</returns>

    [HttpGet("{id}")]
    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_usuarioRepository.BuscarPorId(id));
        }
        catch (Exception error)
        {

            return BadRequest(error.Message);
        }
    }

    /// <summary>
    /// Endpoint da APi que faz a chamada para o metodo de cadastrar um usuario
    /// </summary>
    /// <param name="usuario">Usuario a ser cadastrado</param>
    /// <returns>Status code 201 e o usuario cadastrado</returns>

    [HttpPost]

    public IActionResult Cadastrar(UsuarioDTO usuarioDto)
    {



        try
        {
        var usuario = new Usuario
        {
            Nome = usuarioDto.Nome!,
            Email = usuarioDto.Email!,
            Senha = usuarioDto.Senha!,
            IdTipoUsuario = usuarioDto.IdTipoUsuario
        };

            _usuarioRepository.Cadastrar(usuario);

            return StatusCode(201, usuario);
        }
        catch (Exception error)
        {

            return BadRequest(error.Message);
        }
    }

}
