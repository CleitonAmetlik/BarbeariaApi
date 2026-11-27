using BarbeariaApi.Data;
using BarbeariaApi.Mappings;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("barbeiros")]
public class BarbeirosController(BarbeariaMockContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult Listar(
        [FromQuery] string? nome,
        [FromQuery] string? especialidade,
        [FromQuery] int? barbeariaId)
    {
        var query = context.Barbeiros.ListarTodos().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(b => b.Nome.Contains(nome.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(especialidade))
            query = query.Where(b => b.Especialidades.Contains(especialidade.Trim(), StringComparison.OrdinalIgnoreCase));

        if (barbeariaId.HasValue)
            query = query.Where(b => b.BarbeariaId == barbeariaId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var barbeiro = context.Barbeiros.ObterPorId(id);
        if (barbeiro is null)
            return NotFound(new ApiMensagemDto("Barbeiro não encontrado."));

        return Ok(barbeiro);
    }

    [HttpGet("{id:int}/agendamentos")]
    public IActionResult ListarAgendamentos(int id)
    {
        if (context.Barbeiros.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Barbeiro não encontrado."));

        var agendamentos = context.Agendamentos.ListarTodos()
            .Where(a => a.BarbeiroId == id)
            .Select(a => DtoMapper.MapearAgendamento(a, context))
            .ToList();

        return Ok(agendamentos);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] BarbeiroRequestDto dados)
    {
        if (dados.BarbeariaId.HasValue && context.Barbearias.ObterPorId(dados.BarbeariaId.Value) is null)
            return BadRequest(new ApiMensagemDto("A barbearia informada não existe."));

        try
        {
            var novo = new Barbeiro(dados.Nome, dados.Telefone, dados.Especialidades, dados.BarbeariaId);
            context.Barbeiros.Adicionar(novo);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo.Id }, novo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] BarbeiroRequestDto dados)
    {
        var barbeiro = context.Barbeiros.ObterPorId(id);
        if (barbeiro is null)
            return NotFound(new ApiMensagemDto("Barbeiro não encontrado."));

        if (dados.BarbeariaId.HasValue && context.Barbearias.ObterPorId(dados.BarbeariaId.Value) is null)
            return BadRequest(new ApiMensagemDto("A barbearia informada não existe."));

        try
        {
            barbeiro.Atualizar(dados.Nome, dados.Telefone, dados.Especialidades, dados.BarbeariaId);
            return Ok(barbeiro);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        if (context.Barbeiros.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Barbeiro não encontrado."));

        var possuiAgendamentos = context.Agendamentos.ListarTodos().Any(a => a.BarbeiroId == id);
        if (possuiAgendamentos)
            return Conflict(new ApiMensagemDto("Não é possível remover o barbeiro pois existem agendamentos vinculados."));

        context.Barbeiros.Remover(id);
        return NoContent();
    }
}
