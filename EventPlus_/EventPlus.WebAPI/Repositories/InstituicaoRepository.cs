using EventPlus.WebAPI.BdContextEvent;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Models;

namespace EventPlus.WebAPI;

public class InstituicaoRepository : IInstituiçãoRepository
{
    private readonly EventContext _context;
    public InstituicaoRepository(EventContext context)
    {
        _context = context;
    }
    public void Atualizar(Guid id, Instituição instituicao)
    {
        var InstituicaoBuscada = _context.Instituiçãos.Find(id);
        if (InstituicaoBuscada != null)
        {
            InstituicaoBuscada.NomeFatansia = String.IsNullOrWhiteSpace(instituicao.NomeFatansia) ? InstituicaoBuscada.NomeFatansia : instituicao.NomeFatansia;
            InstituicaoBuscada.Cnpj = String.IsNullOrWhiteSpace(instituicao.Cnpj) ? InstituicaoBuscada.Cnpj : instituicao.Cnpj; 
            InstituicaoBuscada.Endereco = String.IsNullOrWhiteSpace(instituicao.Endereco) ? InstituicaoBuscada.Endereco : instituicao.Endereco;
            _context.SaveChanges();
        }
    }



    public Instituição BuscarPorId(Guid id)
    {
        return _context.Instituiçãos.Find(id)!;
    }


    public void Cadastrar(Instituição instituicao)
    {
        _context.Instituiçãos.Add(instituicao);
        _context.SaveChanges();
    }

   

    public void Deletar(Guid id)
    {
        var InstituicaoBuscada = _context.Instituiçãos.Find(id);
        if (InstituicaoBuscada != null)
        {
            _context.Instituiçãos.Remove(InstituicaoBuscada);
            _context.SaveChanges();
        }
    }

    public List<Instituição> Listar()
    {
        return _context.Instituiçãos.OrderBy(Instituicao => Instituicao.NomeFatansia).ToList();
    }

}
