namespace BarbeariaApi.Models;

/// <summary>
/// Serviço oferecido por uma barbearia (composição 1..* com Barbearia).
/// </summary>
public class Servico : BaseEntity
{
    public int BarbeariaId { get; private set; }
    public string Nome { get; private set; }
    public int DuracaoMinutos { get; private set; }
    public double PrecoTabela { get; private set; }

    public Servico(int barbeariaId, string nome, int duracaoMinutos, double precoTabela)
    {
        Nome = string.Empty;
        Atualizar(barbeariaId, nome, duracaoMinutos, precoTabela);
    }

    public void Atualizar(int barbeariaId, string nome, int duracaoMinutos, double precoTabela)
    {
        if (barbeariaId <= 0)
            throw new ArgumentException("BarbeariaId inválido.", nameof(barbeariaId));
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do serviço é obrigatório.", nameof(nome));
        if (duracaoMinutos <= 0)
            throw new ArgumentException("Duração em minutos deve ser maior que zero.", nameof(duracaoMinutos));
        if (precoTabela <= 0)
            throw new ArgumentException("Preço de tabela deve ser maior que zero.", nameof(precoTabela));

        BarbeariaId = barbeariaId;
        Nome = nome.Trim();
        DuracaoMinutos = duracaoMinutos;
        PrecoTabela = precoTabela;
    }
}
