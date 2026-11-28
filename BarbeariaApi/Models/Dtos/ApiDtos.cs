using BarbeariaApi.Models;

namespace BarbeariaApi.Models.Dtos;

public record EnderecoDto(string Rua, int Numero, string Cidade);

public record BarbeariaRequestDto(
    string Nome,
    string Telefone,
    EnderecoDto? Endereco,
    List<ServicoInicialDto>? Servicos = null);

public record ServicoInicialDto(string Nome, int DuracaoMinutos, double PrecoTabela);

public record BarbeariaResponseDto(
    int Id,
    string Nome,
    string Telefone,
    Endereco Endereco,
    IReadOnlyCollection<Servico> Servicos,
    IReadOnlyCollection<Barbeiro> Barbeiros);

public record BarbeiroRequestDto(
    int? BarbeariaId,
    string Nome,
    string Telefone,
    string Especialidades);

public record ServicoRequestDto(
    int BarbeariaId,
    string Nome,
    int DuracaoMinutos,
    double PrecoTabela);

public record ClienteRequestDto(string Nome, string Telefone);

public record ServicoAgendadoRequestDto(int ServicoId, double? PrecoCobrado);

public record AgendamentoRequestDto(
    int ClienteId,
    int BarbeiroId,
    DateTime DataHora,
    string? Status,
    List<ServicoAgendadoRequestDto>? Servicos);

public record ServicoAgendadoResponseDto(
    int ServicoId,
    string NomeServico,
    int DuracaoMinutos,
    double PrecoTabela,
    double PrecoCobrado);

public record AgendamentoResponseDto(
    int Id,
    int ClienteId,
    string NomeCliente,
    int BarbeiroId,
    string NomeBarbeiro,
    DateTime DataHora,
    DateTime DataHoraFim,
    int DuracaoTotalMinutos,
    string Status,
    double ValorTotal,
    IReadOnlyCollection<ServicoAgendadoResponseDto> Servicos,
    Avaliacao? Avaliacao);

public record AvaliacaoRequestDto(int Nota, string? Comentario);

public record ApiMensagemDto(string Mensagem);
