namespace BarbeariaApi.Models;

/// <summary>
/// Agendamento de atendimento ligando Cliente, Barbeiro, ServicoAgendado (1..*) e Avaliacao (0..1).
/// </summary>
public class Agendamento : BaseEntity
{
    public static readonly IReadOnlyList<string> StatusPermitidos =
        ["Agendado", "Confirmado", "Concluido", "Cancelado"];

    private readonly List<ServicoAgendado> _servicos = [];

    public int ClienteId { get; private set; }
    public int BarbeiroId { get; private set; }
    public DateTime DataHora { get; private set; }
    public string Status { get; private set; } = "Agendado";
    public IReadOnlyCollection<ServicoAgendado> Servicos => _servicos.AsReadOnly();
    public Avaliacao? Avaliacao { get; private set; }

    public Agendamento(
        int clienteId,
        int barbeiroId,
        DateTime dataHora,
        string status,
        IEnumerable<ServicoAgendado> servicos)
    {
        Atualizar(clienteId, barbeiroId, dataHora, status, servicos);
    }

    public void Atualizar(
        int clienteId,
        int barbeiroId,
        DateTime dataHora,
        string status,
        IEnumerable<ServicoAgendado> servicos)
    {
        if (clienteId <= 0)
            throw new ArgumentException("ClienteId inválido.", nameof(clienteId));
        if (barbeiroId <= 0)
            throw new ArgumentException("BarbeiroId inválido.", nameof(barbeiroId));
        if (dataHora == default)
            throw new ArgumentException("DataHora é obrigatória.", nameof(dataHora));

        var statusNormalizado = NormalizarStatus(status);
        if (statusNormalizado is null)
            throw new ArgumentException(
                $"Status inválido. Valores permitidos: {string.Join(", ", StatusPermitidos)}.",
                nameof(status));

        var listaServicos = servicos?.ToList()
            ?? throw new ArgumentException("Pelo menos um serviço deve ser informado.", nameof(servicos));

        if (listaServicos.Count == 0)
            throw new ArgumentException("O agendamento deve conter ao menos um serviço.", nameof(servicos));

        ClienteId = clienteId;
        BarbeiroId = barbeiroId;
        DataHora = dataHora;
        Status = statusNormalizado;

        _servicos.Clear();
        _servicos.AddRange(listaServicos);
    }

    public void DefinirAvaliacao(Avaliacao avaliacao)
    {
        Avaliacao = avaliacao ?? throw new ArgumentNullException(nameof(avaliacao));
    }

    public void RemoverAvaliacao()
    {
        Avaliacao = null;
    }

    public double CalcularValorTotal() => _servicos.Sum(s => s.PrecoCobrado);

    public static string? NormalizarStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status))
            return "Agendado";

        return StatusPermitidos.FirstOrDefault(
            s => string.Equals(s, status.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
