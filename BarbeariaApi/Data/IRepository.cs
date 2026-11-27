using BarbeariaApi.Models;

namespace BarbeariaApi.Data;

/// <summary>
/// Contrato genérico de repositório para operações CRUD em memória.
/// </summary>
public interface IRepository<T> where T : BaseEntity
{
    IReadOnlyList<T> ListarTodos();
    T? ObterPorId(int id);
    T Adicionar(T entidade);
    bool Remover(int id);
}
