namespace BarbeariaApi.Models;

/// <summary>
/// Cliente que realiza agendamentos (associação 1 para 0..* com Agendamento).
/// </summary>
public class Cliente : BaseEntity
{
    public string Nome { get; private set; }
    public string Telefone { get; private set; }

    public Cliente(string nome, string telefone)
    {
        Nome = string.Empty;
        Telefone = string.Empty;
        Atualizar(nome, telefone);
    }

    public void Atualizar(string nome, string telefone)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do cliente é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException("Telefone do cliente é obrigatório.", nameof(telefone));

        Nome = nome.Trim();
        Telefone = telefone.Trim();
    }
}
