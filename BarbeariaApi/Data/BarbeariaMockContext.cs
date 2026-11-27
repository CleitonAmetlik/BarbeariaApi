using BarbeariaApi.Models;

namespace BarbeariaApi.Data;

/// <summary>
/// Contexto central em memória (Mock) populado com dados iniciais alinhados ao UML da Barbearia.
/// </summary>
public class BarbeariaMockContext
{
    public IRepository<Barbearia> Barbearias { get; } = new MockRepository<Barbearia>();
    public IRepository<Barbeiro> Barbeiros { get; } = new MockRepository<Barbeiro>();
    public IRepository<Servico> Servicos { get; } = new MockRepository<Servico>();
    public IRepository<Cliente> Clientes { get; } = new MockRepository<Cliente>();
    public IRepository<Agendamento> Agendamentos { get; } = new MockRepository<Agendamento>();

    public BarbeariaMockContext()
    {
        PopularDadosIniciais();
    }

    private void PopularDadosIniciais()
    {
        var barbearia1 = Barbearias.Adicionar(new Barbearia(
            "Barbearia Navalha Clássica",
            "(49) 3366-1000",
            new Endereco("Av. Brasil", 450, "Pinhalzinho")));

        var barbearia2 = Barbearias.Adicionar(new Barbearia(
            "Barbearia Dom Bigode",
            "(49) 3366-2000",
            new Endereco("Rua Florianópolis", 120, "Chapecó")));

        var barbeiro1 = Barbeiros.Adicionar(new Barbeiro(
            "Lucas Almeida",
            "(49) 99911-1111",
            "Corte Degradê, Barba Terapia",
            barbearia1.Id));

        // Barbeiro 2 e Cliente 3 ficam sem agendamentos iniciais para facilitar testes de DELETE
        Barbeiros.Adicionar(new Barbeiro(
            "Marcos Silva",
            "(49) 99922-2222",
            "Corte Clássico, Navalhado",
            barbearia1.Id));

        var barbeiro3 = Barbeiros.Adicionar(new Barbeiro(
            "Rafael Costa",
            "(49) 99933-3333",
            "Platinado, Sobrancelha",
            barbearia2.Id));

        var servico1 = Servicos.Adicionar(new Servico(barbearia1.Id, "Corte Masculino", 40, 45.00));
        var servico2 = Servicos.Adicionar(new Servico(barbearia1.Id, "Barba Completa", 30, 35.00));
        Servicos.Adicionar(new Servico(barbearia1.Id, "Sobrancelha na Navalha", 15, 20.00));
        var servico4 = Servicos.Adicionar(new Servico(barbearia2.Id, "Combo Corte + Barba", 60, 75.00));
        Servicos.Adicionar(new Servico(barbearia2.Id, "Hidratação Capilar", 25, 40.00));

        var cliente1 = Clientes.Adicionar(new Cliente("João Pedro", "(49) 98801-0101"));
        var cliente2 = Clientes.Adicionar(new Cliente("Gabriel Souza", "(49) 98802-0202"));
        Clientes.Adicionar(new Cliente("Mateus Ferreira", "(49) 98803-0303"));

        var agendamento1 = new Agendamento(
            cliente1.Id,
            barbeiro1.Id,
            new DateTime(2026, 11, 26, 14, 0, 0),
            "Concluido",
            [
                new ServicoAgendado(servico1.Id, servico1.PrecoTabela),
                new ServicoAgendado(servico2.Id, 30.00) // Preço promocional diferente da tabela
            ]);
        agendamento1.DefinirAvaliacao(new Avaliacao(5, "Atendimento excelente e corte impecável!"));
        Agendamentos.Adicionar(agendamento1);

        var agendamento2 = new Agendamento(
            cliente2.Id,
            barbeiro3.Id,
            new DateTime(2026, 11, 27, 16, 30, 0),
            "Agendado",
            [
                new ServicoAgendado(servico4.Id, servico4.PrecoTabela)
            ]);
        Agendamentos.Adicionar(agendamento2);
    }
}
