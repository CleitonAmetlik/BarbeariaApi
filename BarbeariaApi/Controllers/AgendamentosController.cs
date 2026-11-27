using BarbeariaApi.Data;
using BarbeariaApi.Mappings;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace BarbeariaApi.Controllers;

[ApiController]
[Route("agendamentos")]
public class AgendamentosController(BarbeariaMockContext context) : ControllerBase
{
    [HttpGet]
    public IActionResult Listar(
        [FromQuery] string? status,
        [FromQuery] int? barbeiroId,
        [FromQuery] int? clienteId)
    {
        var query = context.Agendamentos.ListarTodos().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(a => string.Equals(a.Status, status.Trim(), StringComparison.OrdinalIgnoreCase));

        if (barbeiroId.HasValue)
            query = query.Where(a => a.BarbeiroId == barbeiroId.Value);

        if (clienteId.HasValue)
            query = query.Where(a => a.ClienteId == clienteId.Value);

        var resultado = query.Select(a => DtoMapper.MapearAgendamento(a, context)).ToList();
        return Ok(resultado);
    }

    [HttpGet("{id:int}")]
    public IActionResult ObterPorId(int id)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        return Ok(DtoMapper.MapearAgendamento(agendamento, context));
    }

    [HttpGet("{id:int}/servicos")]
    public IActionResult ListarServicosDoAgendamento(int id)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        return Ok(DtoMapper.MapearAgendamento(agendamento, context).Servicos);
    }

    [HttpPost]
    public IActionResult Criar([FromBody] AgendamentoRequestDto dados)
    {
        var validacao = ValidarEMontarServicos(dados, agendamentoIdAtual: null);
        if (validacao.ErroResult is not null)
            return validacao.ErroResult;

        try
        {
            var novo = new Agendamento(
                dados.ClienteId,
                dados.BarbeiroId,
                dados.DataHora,
                dados.Status ?? "Agendado",
                validacao.ServicosAgendados!);

            context.Agendamentos.Adicionar(novo);
            var resposta = DtoMapper.MapearAgendamento(novo, context);
            return CreatedAtAction(nameof(ObterPorId), new { id = novo.Id }, resposta);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] AgendamentoRequestDto dados)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        var validacao = ValidarEMontarServicos(dados, agendamentoIdAtual: id);
        if (validacao.ErroResult is not null)
            return validacao.ErroResult;

        try
        {
            agendamento.Atualizar(
                dados.ClienteId,
                dados.BarbeiroId,
                dados.DataHora,
                dados.Status ?? agendamento.Status,
                validacao.ServicosAgendados!);

            return Ok(DtoMapper.MapearAgendamento(agendamento, context));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        if (!context.Agendamentos.Remover(id))
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        return NoContent();
    }

    [HttpGet("{id:int}/avaliacao")]
    public IActionResult ObterAvaliacao(int id)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        if (agendamento.Avaliacao is null)
            return NotFound(new ApiMensagemDto("Este agendamento ainda não possui avaliação."));

        return Ok(agendamento.Avaliacao);
    }

    [HttpPost("{id:int}/avaliacao")]
    public IActionResult CriarAvaliacao(int id, [FromBody] AvaliacaoRequestDto dados)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        if (agendamento.Avaliacao is not null)
            return Conflict(new ApiMensagemDto("Este agendamento já possui uma avaliação. Use PUT para atualizar."));

        try
        {
            var avaliacao = new Avaliacao(dados.Nota, dados.Comentario ?? string.Empty);
            agendamento.DefinirAvaliacao(avaliacao);
            return CreatedAtAction(nameof(ObterAvaliacao), new { id = agendamento.Id }, avaliacao);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpPut("{id:int}/avaliacao")]
    public IActionResult AtualizarAvaliacao(int id, [FromBody] AvaliacaoRequestDto dados)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        if (agendamento.Avaliacao is null)
            return NotFound(new ApiMensagemDto("Este agendamento ainda não possui avaliação para atualizar."));

        try
        {
            agendamento.Avaliacao.Atualizar(dados.Nota, dados.Comentario ?? string.Empty);
            return Ok(agendamento.Avaliacao);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiMensagemDto(ex.Message));
        }
    }

    [HttpDelete("{id:int}/avaliacao")]
    public IActionResult RemoverAvaliacao(int id)
    {
        var agendamento = context.Agendamentos.ObterPorId(id);
        if (agendamento is null)
            return NotFound(new ApiMensagemDto("Agendamento não encontrado."));

        if (agendamento.Avaliacao is null)
            return NotFound(new ApiMensagemDto("Este agendamento não possui avaliação para remover."));

        agendamento.RemoverAvaliacao();
        return NoContent();
    }

    private (IActionResult? ErroResult, List<ServicoAgendado>? ServicosAgendados) ValidarEMontarServicos(
        AgendamentoRequestDto dados,
        int? agendamentoIdAtual)
    {
        if (context.Clientes.ObterPorId(dados.ClienteId) is null)
            return (BadRequest(new ApiMensagemDto("Cliente informado não existe.")), null);

        var barbeiro = context.Barbeiros.ObterPorId(dados.BarbeiroId);
        if (barbeiro is null)
            return (BadRequest(new ApiMensagemDto("Barbeiro informado não existe.")), null);

        if (dados.Servicos is null || dados.Servicos.Count == 0)
            return (BadRequest(new ApiMensagemDto("O agendamento deve conter pelo menos um serviço.")), null);

        var statusNormalizado = Agendamento.NormalizarStatus(dados.Status);
        if (statusNormalizado is null)
        {
            return (BadRequest(new ApiMensagemDto(
                $"Status inválido. Valores permitidos: {string.Join(", ", Agendamento.StatusPermitidos)}.")), null);
        }

        if (!string.Equals(statusNormalizado, "Cancelado", StringComparison.OrdinalIgnoreCase))
        {
            var conflitoHorario = context.Agendamentos.ListarTodos().Any(a =>
                a.Id != agendamentoIdAtual &&
                a.BarbeiroId == dados.BarbeiroId &&
                a.DataHora == dados.DataHora &&
                !string.Equals(a.Status, "Cancelado", StringComparison.OrdinalIgnoreCase));

            if (conflitoHorario)
            {
                return (Conflict(new ApiMensagemDto(
                    "O barbeiro já possui outro agendamento ativo neste mesmo horário.")), null);
            }
        }

        var servicosAgendados = new List<ServicoAgendado>();
        foreach (var item in dados.Servicos)
        {
            var servico = context.Servicos.ObterPorId(item.ServicoId);
            if (servico is null)
                return (BadRequest(new ApiMensagemDto($"Serviço {item.ServicoId} não encontrado.")), null);

            if (barbeiro.BarbeariaId.HasValue && servico.BarbeariaId != barbeiro.BarbeariaId.Value)
            {
                return (BadRequest(new ApiMensagemDto(
                    $"O serviço '{servico.Nome}' pertence a outra barbearia diferente da do barbeiro escolhido.")), null);
            }

            var precoCobrado = item.PrecoCobrado ?? servico.PrecoTabela;
            if (precoCobrado <= 0)
                return (BadRequest(new ApiMensagemDto("Preço cobrado deve ser maior que zero.")), null);

            servicosAgendados.Add(new ServicoAgendado(servico.Id, precoCobrado));
        }

        return (null, servicosAgendados);
    }
}
