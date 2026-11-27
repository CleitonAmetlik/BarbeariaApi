namespace BarbeariaApi.Models;

/// <summary>
/// Classe associativa entre Agendamento e Servico, registrando o preço cobrado na ocasião.
/// </summary>
public class ServicoAgendado
{
    public int ServicoId { get; private set; }
    public double PrecoCobrado { get; private set; }

    public ServicoAgendado(int servicoId, double precoCobrado)
    {
        if (servicoId <= 0)
            throw new ArgumentException("ServicoId inválido.", nameof(servicoId));
        if (precoCobrado <= 0)
            throw new ArgumentException("Preço cobrado deve ser maior que zero.", nameof(precoCobrado));

        ServicoId = servicoId;
        PrecoCobrado = precoCobrado;
    }
}
