using BarbeariaApi.Data;
using BarbeariaApi.Mappings;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("barbearias")]
public class BarbeariasController(BarbeariaMockContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult Listar([FromQuery] string? nome, [FromQuery] string? cidade)
    {
        var query = context.Barbearias.ListarTodos().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(b => b.Nome.Contains(nome.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(cidade))
            query = query.Where(b => b.Endereco.Cidade.Contains(cidade.Trim(), StringComparison.OrdinalIgnoreCase));

        var resultado = query.Select(b => DtoMapper.MapearBarbearia(b, context)).ToList();
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var barbearia = context.Barbearias.ObterPorId(id);
        if (barbearia is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        return Ok(DtoMapper.MapearBarbearia(barbearia, context));
    }

    [HttpGet("{id:int}/endereco")]
    public IActionResult ObterEndereco(int id)
    {
        var barbearia = context.Barbearias.ObterPorId(id);
        if (barbearia is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        return Ok(barbearia.Endereco);
    }

    [HttpGet("{id:int}/servicos")]
    public IActionResult ListarServicos(int id)
    {
        if (context.Barbearias.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        var servicos = context.Servicos.ListarTodos().Where(s => s.BarbeariaId == id).ToList();
        return Ok(servicos);
    }

    [HttpGet("{id:int}/barbeiros")]
    public IActionResult ListarBarbeiros(int id)
    {
        if (context.Barbearias.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        var barbeiros = context.Barbeiros.ListarTodos().Where(b => b.BarbeariaId == id).ToList();
        return Ok(barbeiros);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] BarbeariaRequestDto dados)
    {
        if (dados.Endereco is null)
            return BadRequest(new ApiMensagemDto("Endereço é obrigatório (composição 1:1 no UML)."));

        try
        {
            var endereco = new Endereco(dados.Endereco.Rua, dados.Endereco.Numero, dados.Endereco.Cidade);
            var novaBarbearia = new Barbearia(dados.Nome, dados.Telefone, endereco);

            if (dados.Servicos is { Count: > 0 })
            {
                foreach (var item in dados.Servicos)
                {
                    // Valida antes de persistir a barbearia (uso temporário de barbeariaId = 1 para validar regras do serviço)
                    _ = new Servico(1, item.Nome, item.DuracaoMinutos, item.PrecoTabela);
                }
            }

            context.Barbearias.Adicionar(novaBarbearia);

            if (dados.Servicos is { Count: > 0 })
            {
                foreach (var item in dados.Servicos)
                {
                    context.Servicos.Adicionar(
                        new Servico(novaBarbearia.Id, item.Nome, item.DuracaoMinutos, item.PrecoTabela));
                }
            }

            var resposta = DtoMapper.MapearBarbearia(novaBarbearia, context);
            return CreatedAtAction(nameof(ObterPorId), new { id = novaBarbearia.Id }, resposta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] BarbeariaRequestDto dados)
    {
        var barbearia = context.Barbearias.ObterPorId(id);
        if (barbearia is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        if (dados.Endereco is null)
            return BadRequest(new ApiMensagemDto("Endereço é obrigatório."));

        try
        {
            var novoEndereco = new Endereco(dados.Endereco.Rua, dados.Endereco.Numero, dados.Endereco.Cidade);
            barbearia.Atualizar(dados.Nome, dados.Telefone, novoEndereco);
            return Ok(DtoMapper.MapearBarbearia(barbearia, context));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}/endereco")]
    public IActionResult AtualizarEndereco(int id, [FromBody] EnderecoDto dados)
    {
        var barbearia = context.Barbearias.ObterPorId(id);
        if (barbearia is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        try
        {
            barbearia.Endereco.Atualizar(dados.Rua, dados.Numero, dados.Cidade);
            return Ok(barbearia.Endereco);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        var barbearia = context.Barbearias.ObterPorId(id);
        if (barbearia is null)
            return NotFound(new ApiMensagemDto("Barbearia não encontrada."));

        var servicosDaBarbearia = context.Servicos.ListarTodos()
            .Where(s => s.BarbeariaId == id)
            .Select(s => s.Id)
            .ToHashSet();

        var possuiAgendamentoVinculado = context.Agendamentos.ListarTodos()
            .Any(a => a.Servicos.Any(sa => servicosDaBarbearia.Contains(sa.ServicoId)));

        if (possuiAgendamentoVinculado)
        {
            return Conflict(new ApiMensagemDto(
                "Não é possível remover a barbearia pois existem agendamentos vinculados aos seus serviços."));
        }

        // Composição: os serviços pertencentes à barbearia são removidos junto com ela
        foreach (var servicoId in servicosDaBarbearia)
            context.Servicos.Remover(servicoId);

        // Agregação: os barbeiros sobrevivem sem a barbearia (ficam desvinculados)
        foreach (var barbeiro in context.Barbeiros.ListarTodos().Where(b => b.BarbeariaId == id))
            barbeiro.DesvincularBarbearia();

        context.Barbearias.Remover(id);
        return NoContent();
    }
}
