using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EventPlus.WebAPI.Repositories;

public class PresencaRepository : IPresencaRepository
{
    private readonly EventContext _eventContext;

    public PresencaRepository(EventContext eventContext)
    {
        _eventContext = eventContext;
    }

    public void Atualizar(Guid idPresençaEvento)
    {
        var presencaBuscada = _eventContext.Presenças.Find(idPresençaEvento);

        if (presencaBuscada != null)
        {
            presencaBuscada.Situação = !presencaBuscada.Situação;
            _eventContext.SaveChanges();
        }

       

        
    }

    /// <summary>
    /// Busca uma presença por id
    /// </summary>
    /// <param name="Id">id da presença a ser buscado</param>
    /// <returns>presença buscada</returns>
    public Presença BuscarPorId(Guid Id)
    {
        return _eventContext.Presenças.Include(p => p.IdEventoNavigation)
            .ThenInclude(e => e!.IdInstituiçãoNavigation)
            .FirstOrDefault(p => p.IdPresença == Id)!;
    }

    /// <summary>
    /// Deleta uma presença
    /// </summary>
    /// <param name="id">id da presença a ser deletada</param>
    public void Deletar(Guid id)
    {
        var presenca = _eventContext.Presenças.Find(id);

        if (presenca != null)
        {
            _eventContext.Presenças.Remove(presenca);
            _eventContext.SaveChanges();
        }
    }

    /// <summary>
    /// Inscreve uma nova presença
    /// </summary>
    /// <param name="Inscricao">dados da presença a ser cadastrada</param>
    public void Inscrever(Presença Inscricao)
    {
        Inscricao.IdPresença = Guid.NewGuid();

        _eventContext.Presenças.Add(Inscricao);
        _eventContext.SaveChanges();
    }

    /// <summary>
    /// Busca a lista de presença cadastrada
    /// </summary>
    /// <returns>uma lista de presenças</returns>
    public List<Presença> Listar()
    {
        return _eventContext.Presenças.OrderBy(presenca => presenca.Situação).ToList();
    }

    /// <summary>
    /// Lista as presenças e o usuário expecifico
    /// </summary>
    /// <param name="IdUsuario">id od usuário para filtragem</param>
    /// <returns>uma lista de presenças de um usuário especifico</returns>
    public List<Presença> ListarMinhas(Guid IdUsuario)
    {
        return _eventContext.Presenças.Include(p => p.IdEventoNavigation)
            .ThenInclude(e => e.IdInstituiçãoNavigation)
            .Where(p => p.IdUsuario == IdUsuario).ToList();
    }
}
