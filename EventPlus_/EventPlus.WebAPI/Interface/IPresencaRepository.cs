using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interface;

public interface IPresencaRepository
{
    void Inscrever(Presença presença);

    void Deletar(Guid id);

    List<Presença> Listar();

    Presença BuscarPorId(Guid id);

    void Atualizar(Guid id);

    List<Presença> ListarMinhas(Guid IdUsuario);
}
