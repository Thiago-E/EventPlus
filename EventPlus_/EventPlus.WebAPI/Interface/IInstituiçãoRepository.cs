using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI.Interface;

public interface IInstituiçãoRepository
{
    List<Instituição> Listar();

    void Cadastrar(Instituição instituição);

    void Atualizar(Guid id, Instituição instituição);

    void Deletar (Guid id); 

    Instituição BuscarPorId(Guid id);
}
