namespace BarbeariaApi.Models;

/// <summary>
/// Entidade principal Barbearia. Possui composição 1:1 com Endereco.
/// </summary>
public class Barbearia : BaseEntity
{
    public string Nome { get; private set; }
    public string Telefone { get; private set; }
    public Endereco Endereco { get; private set; }

    public Barbearia(string nome, string telefone, Endereco endereco)
    {
        Nome = string.Empty;
        Telefone = string.Empty;
        Endereco = endereco ?? throw new ArgumentNullException(nameof(endereco));
        Atualizar(nome, telefone, endereco);
    }

    public void Atualizar(string nome, string telefone, Endereco endereco)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome da barbearia é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException("Telefone da barbearia é obrigatório.", nameof(telefone));

        Nome = nome.Trim();
        Telefone = telefone.Trim();
        Endereco = endereco ?? throw new ArgumentNullException(nameof(endereco));
    }
}
