namespace BarbeariaApi.Models;

/// <summary>
/// Avaliação opcional do atendimento (composição 0..1 com Agendamento).
/// </summary>
public class Avaliacao
{
    public int Nota { get; private set; }
    public string Comentario { get; private set; }

    public Avaliacao(int nota, string comentario)
    {
        Comentario = string.Empty;
        Atualizar(nota, comentario);
    }

    public void Atualizar(int nota, string comentario)
    {
        if (nota < 1 || nota > 5)
            throw new ArgumentException("A nota deve estar entre 1 e 5.", nameof(nota));

        Nota = nota;
        Comentario = string.IsNullOrWhiteSpace(comentario) ? string.Empty : comentario.Trim();
    }
}
