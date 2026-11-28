using BarbeariaApi.Data;
using BarbeariaApi.Models;
using BarbeariaApi.Models.Dtos;

namespace BarbeariaApi.Mappings;

/// <summary>
/// Helpers centralizados para mapear entidades UML em DTOs de resposta sem ciclos de referência.
/// </summary>
public static class DtoMapper
{
    public static BarbeariaResponseDto MapearBarbearia(Barbearia barbearia, BarbeariaMockContext context)
    {
        var servicos = context.Servicos.ListarTodos()
            .Where(s => s.BarbeariaId == barbearia.Id)
            .ToList();

        var barbeiros = context.Barbeiros.ListarTodos()
            .Where(b => b.BarbeariaId == barbearia.Id)
            .ToList();

        return new BarbeariaResponseDto(
            barbearia.Id,
            barbearia.Nome,
            barbearia.Telefone,
            barbearia.Endereco,
            servicos,
            barbeiros);
    }

    public static int CalcularDuracaoTotalMinutos(
        Agendamento agendamento,
        IReadOnlyDictionary<int, Servico> servicosPorId)
    {
        return agendamento.Servicos.Sum(sa =>
            servicosPorId.TryGetValue(sa.ServicoId, out var servico) ? servico.DuracaoMinutos : 0);
    }

    public static AgendamentoResponseDto MapearAgendamento(Agendamento agendamento, BarbeariaMockContext context)
    {
        var cliente = context.Clientes.ObterPorId(agendamento.ClienteId);
        var barbeiro = context.Barbeiros.ObterPorId(agendamento.BarbeiroId);
        var todosServicos = context.Servicos.ListarTodos().ToDictionary(s => s.Id);
        var duracaoTotalMinutos = CalcularDuracaoTotalMinutos(agendamento, todosServicos);

        var servicosDto = agendamento.Servicos.Select(sa =>
        {
            todosServicos.TryGetValue(sa.ServicoId, out var servico);
            return new ServicoAgendadoResponseDto(
                sa.ServicoId,
                servico?.Nome ?? $"Serviço #{sa.ServicoId}",
                servico?.DuracaoMinutos ?? 0,
                servico?.PrecoTabela ?? sa.PrecoCobrado,
                sa.PrecoCobrado);
        }).ToList();

        return new AgendamentoResponseDto(
            agendamento.Id,
            agendamento.ClienteId,
            cliente?.Nome ?? $"Cliente #{agendamento.ClienteId}",
            agendamento.BarbeiroId,
            barbeiro?.Nome ?? $"Barbeiro #{agendamento.BarbeiroId}",
            agendamento.DataHora,
            agendamento.DataHora.AddMinutes(duracaoTotalMinutos),
            duracaoTotalMinutos,
            agendamento.Status,
            agendamento.CalcularValorTotal(),
            servicosDto,
            agendamento.Avaliacao);
    }
}
