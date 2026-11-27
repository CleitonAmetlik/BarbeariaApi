namespace BarbeariaApi.Models;

/// <summary>
/// Classe base para entidades identificáveis gerenciadas pelo repositório.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; private set; }

    internal void DefinirId(int id)
    {
        if (id <= 0)
            throw new ArgumentException("O identificador deve ser positivo.", nameof(id));

        Id = id;
    }
}
