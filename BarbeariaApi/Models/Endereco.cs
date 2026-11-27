namespace BarbeariaApi.Models;

/// <summary>
/// Endereço físico da barbearia (relação de composição 1:1 no UML).
/// </summary>
public class Endereco
{
    public string Rua { get; private set; }
    public int Numero { get; private set; }
    public string Cidade { get; private set; }

    public Endereco(string rua, int numero, string cidade)
    {
        Rua = string.Empty;
        Cidade = string.Empty;
        Atualizar(rua, numero, cidade);
    }

    public void Atualizar(string rua, int numero, string cidade)
    {
        if (string.IsNullOrWhiteSpace(rua))
            throw new ArgumentException("Rua é obrigatória.", nameof(rua));
        if (numero <= 0)
            throw new ArgumentException("Número deve ser maior que zero.", nameof(numero));
        if (string.IsNullOrWhiteSpace(cidade))
            throw new ArgumentException("Cidade é obrigatória.", nameof(cidade));

        Rua = rua.Trim();
        Numero = numero;
        Cidade = cidade.Trim();
    }
}
