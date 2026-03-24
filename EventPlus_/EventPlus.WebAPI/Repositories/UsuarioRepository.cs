using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Models;
using EventPlus.WebAPI.Utils;
using Microsoft.EntityFrameworkCore;

namespace EventPlus.WebAPI.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly EventContext _context;

    public UsuarioRepository(EventContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Busaca o usuario pelo e-mail e valida o hash da senha
    /// </summary>
    /// <param name="Email">Email do usuario a ser buscado</param>
    /// <param name="Senha">Senha para validar o usuario</param>
    /// <returns>Usuario Buscado</returns>

    public Usuario BuscarPorEmailESenha(string Email, string Senha)
    {
        //Primeiro, buscamos o usuario pelo e-mail
        var usuarioBuscado = _context.Usuarios.Include(usuario => usuario.IdTipoUsuarioNavigation).FirstOrDefault(usuario => usuario.Email == Email);

        //Verificamos se o usuario foi encontrado
        if(usuarioBuscado != null)
        {
            bool confere = Criptografia.CompararHash(Senha, usuarioBuscado.Senha);

            if (confere)
            {
                return usuarioBuscado;
            }
        }
        return null!;
    }

    /// <summary>
    /// B usca um usuário pelo id, incluindo os dados do seu Tipo de Usuario
    /// </summary>
    /// <param name="id">id do usuario a ser buscado</param>
    /// <returnsUsuario Buscado e seu tipo de usuario</returns>
    public Usuario BuscarPorId(Guid id)
    {
        return _context.Usuarios.Include(usuario => usuario.IdTipoUsuarioNavigation).FirstOrDefault(usuario => usuario.IdUsuario == id)!;
    }

    public void Cadastrar(Usuario usuario)
    {
        usuario.Senha = Criptografia.GerarHash(usuario.Senha);
        _context.Usuarios.Add(usuario);

        _context.SaveChanges();
    }

    //Metodo construtor que aplica a injeção de dependencia



}
