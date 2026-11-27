using BarbeariaApi.Data;
using BarbeariaApi.Mappings;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("clientes")]
public class ClientesController(BarbeariaMockContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult Listar([FromQuery] string? nome, [FromQuery] string? telefone)
    {
        var query = context.Clientes.ListarTodos().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(c => c.Nome.Contains(nome.Trim(), StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(telefone))
            query = query.Where(c => c.Telefone.Contains(telefone.Trim(), StringComparison.OrdinalIgnoreCase));

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var cliente = context.Clientes.ObterPorId(id);
        if (cliente is null)
            return NotFound(new ApiMensagemDto("Cliente não encontrado."));

        return Ok(cliente);
    }

    [HttpGet("{id:int}/agendamentos")]
    public IActionResult ListarAgendamentos(int id)
    {
        if (context.Clientes.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Cliente não encontrado."));

        var agendamentos = context.Agendamentos.ListarTodos()
            .Where(a => a.ClienteId == id)
            .Select(a => DtoMapper.MapearAgendamento(a, context))
            .ToList();

        return Ok(agendamentos);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] ClienteRequestDto dados)
    {
        try
        {
            var novo = new Cliente(dados.Nome, dados.Telefone);

            var telefoneJaExiste = context.Clientes.ListarTodos()
                .Any(c => string.Equals(c.Telefone, novo.Telefone, StringComparison.OrdinalIgnoreCase));

            if (telefoneJaExiste)
                return Conflict(new ApiMensagemDto("Já existe um cliente cadastrado com esse telefone."));

            context.Clientes.Adicionar(novo);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo.Id }, novo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] ClienteRequestDto dados)
    {
        var cliente = context.Clientes.ObterPorId(id);
        if (cliente is null)
            return NotFound(new ApiMensagemDto("Cliente não encontrado."));

        try
        {
            var telefoneLimpo = dados.Telefone?.Trim() ?? string.Empty;
            var telefoneDuplicado = context.Clientes.ListarTodos()
                .Any(c => c.Id != id && string.Equals(c.Telefone, telefoneLimpo, StringComparison.OrdinalIgnoreCase));

            if (telefoneDuplicado)
                return Conflict(new ApiMensagemDto("Já existe outro cliente cadastrado com esse telefone."));

            cliente.Atualizar(dados.Nome, telefoneLimpo);
            return Ok(cliente);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        if (context.Clientes.ObterPorId(id) is null)
            return NotFound(new ApiMensagemDto("Cliente não encontrado."));

        var possuiAgendamentos = context.Agendamentos.ListarTodos().Any(a => a.ClienteId == id);
        if (possuiAgendamentos)
            return Conflict(new ApiMensagemDto("Não é possível remover o cliente pois existem agendamentos vinculados."));

        context.Clientes.Remover(id);
        return NoContent();
    }
}
