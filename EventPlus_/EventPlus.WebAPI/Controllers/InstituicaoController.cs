using EventPlus.WebAPI.DTO;
using EventPlus.WebAPI.Interface;
using EventPlus.WebAPI.Interfaces;
using EventPlus.WebAPI.Repositories;
using EventPlus.WebAPI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EventPlus.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class InstituicaoController : ControllerBase
{
    private readonly IInstituiçãoRepository _instituicaoRepository;

    public InstituicaoController(IInstituiçãoRepository instituicaoRepository)
    {
        _instituicaoRepository = instituicaoRepository;
    }

    /// <summary>
    /// Endpoint da API que faz chamada para o método de Listar os tipos de eventos 
    /// </summary>
    /// <returns>Status code 200 e a lista de tipos  de evento</returns>

    [HttpGet]
    public IActionResult Listar()
    {
        try
        {
            return Ok(_instituicaoRepository.Listar());

        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }


    /// <summary>
    /// Endpoint da API que faz a chamada para um método de busca um tipo evento especifico
    /// </summary>
    /// <param name="id">Id do Tipo de evento buscado</param>
    /// <returns>Status code 200 e tipo de evento buscado</returns>

    [HttpGet("{id}")]

    public IActionResult BuscarPorId(Guid id)
    {
        try
        {
            return Ok(_instituicaoRepository.BuscarPorId(id));
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }


    /// <summary>
    /// Endpoint da API que faz a chamada apra o método de cadastrar um tipo de evento
    /// </summary>
    /// <param name="tipoEvento">Tipo de evento a ser cadastradado</param>
    /// <returns>Status code 201 e o tipo de evento cadastrado</returns>
    [HttpPost]

    public IActionResult Cadastrar(InstituicaoDTO instituicao)
    {
        try
        {
            var novoInstituicao = new Instituição
            {
                Cnpj = instituicao.CNPJ!,
                Endereco = instituicao.Endereco!,
                NomeFatansia = instituicao.NomeFantasia!
            };
            _instituicaoRepository.Cadastrar(novoInstituicao);
            return StatusCode(201);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    /// <summary>
    /// Endpoint da API que faz a chamada para o método atualizar um tipo de evento
    /// </summary>
    /// <param name="id">Id do tipo de evento a ser atualizado</param>
    /// <param name="tipoEvento">tipo de evento com os dados atualizados</param>
    /// <returns>Status code 204 e o tipo de evento atualizado</returns>

    [HttpPut("{id}")]
    public IActionResult Atualizar(Guid id, Instituição instituição)
    {
        try
        {
            var instituicaoAtualizado = new Instituição
            {
                
                Cnpj = instituição.Cnpj!,
                Endereco = instituição.Endereco!,
                NomeFatansia = instituição.NomeFatansia!
            };

            _instituicaoRepository.Atualizar(id, instituicaoAtualizado);
            return StatusCode(204, instituição);
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

    /// <summary>
    /// Endpoint da API que faz a chamada para o método de deletar um tipo de evento
    /// </summary>
    /// <param name="id">Id do tipo do evento a ser excluido</param>
    /// <returns>Sttus code 204</returns>

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id)
    {
        try
        {
            _instituicaoRepository.Deletar(id);
            return NoContent();
        }
        catch (Exception erro)
        {
            return BadRequest(erro.Message);
        }
    }

}
