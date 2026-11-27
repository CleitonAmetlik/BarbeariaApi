using BarbeariaApi.Data;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("servicos")]
public class ServicosController(BarbeariaMockContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult Listar([FromQuery] int? barbeariaId, [FromQuery] string? nome)
    {
        var query = context.Servicos.ListarTodos().AsEnumerable();

        if (barbeariaId.HasValue)
            query = query.Where(s => s.BarbeariaId == barbeariaId.Value);

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(s => s.Nome.Contains(nome.Trim(), StringComparison.OrdinalIgnoreCase));

        return Ok(query.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var servico = context.Servicos.ObterPorId(id);
        if (servico is null)
            return NotFound(new ApiMensagemDto("Serviço não encontrado."));

        return Ok(servico);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] ServicoRequestDto dados)
    {
        if (context.Barbearias.ObterPorId(dados.BarbeariaId) is null)
            return BadRequest(new ApiMensagemDto("A barbearia informada não existe."));

        try
        {
            var novo = new Servico(dados.BarbeariaId, dados.Nome, dados.DuracaoMinutos, dados.PrecoTabela);
            context.Servicos.Adicionar(novo);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo.Id }, novo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] ServicoRequestDto dados)
    {
        var servico = context.Servicos.ObterPorId(id);
        if (servico is null)
            return NotFound(new ApiMensagemDto("Serviço não encontrado."));

        if (context.Barbearias.ObterPorId(dados.BarbeariaId) is null)
            return BadRequest(new ApiMensagemDto("A barbearia informada não existe."));

        try
        {
            servico.Atualizar(dados.BarbeariaId, dados.Nome, dados.DuracaoMinutos, dados.PrecoTabela);
            return Ok(servico);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        var servico = context.Servicos.ObterPorId(id);
        if (servico is null)
            return NotFound(new ApiMensagemDto("Serviço não encontrado."));

        var emUsoNoAgendamento = context.Agendamentos.ListarTodos()
            .Any(a => a.Servicos.Any(sa => sa.ServicoId == id));

        if (emUsoNoAgendamento)
            return Conflict(new ApiMensagemDto("Não é possível remover o serviço pois está vinculado a um agendamento."));

        var totalServicosDaBarbearia = context.Servicos.ListarTodos()
            .Count(s => s.BarbeariaId == servico.BarbeariaId);

        if (totalServicosDaBarbearia <= 1)
        {
            return Conflict(new ApiMensagemDto(
                "Não é possível remover o último serviço da barbearia (multiplicidade 1..* no UML)."));
        }

        context.Servicos.Remover(id);
        return NoContent();
    }
}
