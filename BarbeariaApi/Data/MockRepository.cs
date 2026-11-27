using BarbeariaApi.Models;

namespace BarbeariaApi.Data;

/// <summary>
/// Implementação genérica em memória (Mock) com geração automática de IDs e cópia defensiva.
/// </summary>
public class MockRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly List<T> _itens = [];
    private readonly object _sync = new();

    public IReadOnlyList<T> ListarTodos()
    {
        lock (_sync)
        {
            return new List<T>(_itens);
        }
    }

    public T? ObterPorId(int id)
    {
        lock (_sync)
        {
            return _itens.FirstOrDefault(item => item.Id == id);
        }
    }

    public T Adicionar(T entidade)
    {
        ArgumentNullException.ThrowIfNull(entidade);

        lock (_sync)
        {
            var proximoId = _itens.Count > 0 ? _itens.Max(item => item.Id) + 1 : 1;
            entidade.DefinirId(proximoId);
            _itens.Add(entidade);
            return entidade;
        }
    }

    public bool Remover(int id)
    {
        lock (_sync)
        {
            var entidade = _itens.FirstOrDefault(item => item.Id == id);
            if (entidade is null)
                return false;

            _itens.Remove(entidade);
            return true;
        }
    }
}
