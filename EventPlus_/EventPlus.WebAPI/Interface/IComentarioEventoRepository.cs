using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interface;

public interface IComentarioEventoRepository
{
    void Cadastrar(ComentarioEvento comentarioEvento);

    void Deletar(Guid id);

    List<ComentarioEvento> Listar(Guid idEvento);
    ComentarioEvento BuscarPorIdUsuario(Guid idUsuario, Guid IdEvento);
    List<ComentarioEvento> ListarSomentoExibe(Guid IdEvento);
}
