namespace BarbeariaApi.Models;

/// <summary>
/// Profissional barbeiro (agregação 0..* com Barbearia; sobrevive se a barbearia for removida).
/// </summary>
public class Barbeiro : BaseEntity
{
    public int? BarbeariaId { get; private set; }
    public string Nome { get; private set; }
    public string Telefone { get; private set; }
    public string Especialidades { get; private set; }

    public Barbeiro(string nome, string telefone, string especialidades, int? barbeariaId = null)
    {
        Nome = string.Empty;
        Telefone = string.Empty;
        Especialidades = string.Empty;
        Atualizar(nome, telefone, especialidades, barbeariaId);
    }

    public void Atualizar(string nome, string telefone, string especialidades, int? barbeariaId)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do barbeiro é obrigatório.", nameof(nome));
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException("Telefone do barbeiro é obrigatório.", nameof(telefone));
        if (string.IsNullOrWhiteSpace(especialidades))
            throw new ArgumentException("Especialidades são obrigatórias.", nameof(especialidades));

        Nome = nome.Trim();
        Telefone = telefone.Trim();
        Especialidades = especialidades.Trim();
        BarbeariaId = barbeariaId;
    }

    public void DesvincularBarbearia()
    {
        BarbeariaId = null;
    }
}
