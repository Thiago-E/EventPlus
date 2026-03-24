using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interface;

public interface IEventoRepository
{
    void Cadastrar(Evento evento);
    List<Evento> Listar();
    void Deletar(Guid id);
    void Atualizar(Guid id, Evento evento);
    List<Evento> ListarPorId(Guid IdUsuario);
    List<Evento> ProximosEventos();
    Evento BuscarPorId(Guid id);
}
