# Barbearia API (ASP.NET Core MVC)

API RESTful em C# (.NET 10) construída com arquitetura **MVC (Controllers + Models + Repositório Mock em memória)** a partir do diagrama UML de Barbearia (`UML BARBEARIA.pdf`) e seguindo as convenções HTTP/REST da disciplina.

## Arquitetura do Projeto

```text
BarbeariaApi/
├── Controllers/              # Controladores MVC REST ([ApiController], [Route])
│   ├── HomeController.cs
│   ├── BarbeariasController.cs
│   ├── BarbeirosController.cs
│   ├── ServicosController.cs
│   ├── ClientesController.cs
│   └── AgendamentosController.cs
├── Data/                     # Persistência em memória (Mock) com Generics
│   ├── IRepository.cs
│   ├── MockRepository.cs
│   └── BarbeariaMockContext.cs
├── Mappings/                 # Conversão de entidades para DTOs de resposta
│   └── DtoMapper.cs
├── Models/                   # Entidades de domínio do UML + DTOs de entrada/saída
│   ├── BaseEntity.cs
│   ├── Barbearia.cs
│   ├── Endereco.cs
│   ├── Barbeiro.cs
│   ├── Servico.cs
│   ├── Cliente.cs
│   ├── Agendamento.cs
│   ├── ServicoAgendado.cs
│   ├── Avaliacao.cs
│   └── Dtos/ApiDtos.cs
├── BarbeariaApi.http         # Coleção de requisições HTTP para testes
└── Program.cs
```

## Mapeamento UML

- **Barbearia** (`nome`, `telefone`)
  - Composição `1 -> 1` com **Endereco** (`rua`, `numero`, `cidade`)
  - Composição `1 -> 1..*` com **Servico** (`nome`, `duracaoMinutos`, `precoTabela`)
  - Agregação `1 -> 0..*` com **Barbeiro** (`nome`, `telefone`, `especialidades`) — ao remover uma barbearia, seus barbeiros permanecem cadastrados com `barbeariaId = null`.
- **Cliente** (`nome`, `telefone`) realiza `0..*` **Agendamento** (`dataHora`, `status`).
- **Barbeiro** atende `0..*` **Agendamento**.
- **Agendamento**
  - Composição `1 -> 1..*` com a classe associativa **ServicoAgendado** (`precoCobrado`, referenciando **Servico**).
  - Composição `1 -> 0..1` com **Avaliacao** (`nota`, `comentario`).

## Endpoints REST e Protocolo HTTP

| Recurso | Métodos | Sub-recursos / Filtros | Status Codes |
| :--- | :--- | :--- | :--- |
| `/barbearias` | `GET`, `POST`, `PUT`, `DELETE` | `?nome=`, `?cidade=`, `/{id}/endereco`, `/{id}/servicos`, `/{id}/barbeiros` | `200`, `201`, `204`, `400`, `404`, `409` |
| `/barbeiros` | `GET`, `POST`, `PUT`, `DELETE` | `?nome=`, `?especialidade=`, `?barbeariaId=`, `/{id}/agendamentos` | `200`, `201`, `204`, `400`, `404`, `409` |
| `/servicos` | `GET`, `POST`, `PUT`, `DELETE` | `?barbeariaId=`, `?nome=` | `200`, `201`, `204`, `400`, `404`, `409` |
| `/clientes` | `GET`, `POST`, `PUT`, `DELETE` | `?nome=`, `?telefone=`, `/{id}/agendamentos` | `200`, `201`, `204`, `400`, `404`, `409` |
| `/agendamentos` | `GET`, `POST`, `PUT`, `DELETE` | `?status=`, `?barbeiroId=`, `?clienteId=`, `/{id}/servicos`, `/{id}/avaliacao` | `200`, `201`, `204`, `400`, `404`, `409` |

### Convenções aplicadas
- Substantivos no plural e letras minúsculas nas rotas, sem verbos na URL.
- `POST` retorna `201 Created` com cabeçalho `Location` e gera o `Id` no servidor.
- `PUT` retorna `200 OK` com o recurso atualizado.
- `DELETE` retorna `204 No Content` e respeita idempotência (`404` se não existir) e integridade (`409` quando há conflito).
- Validações retornam `400 Bad Request` com `{ "mensagem": "..." }`.

## Como Clonar e Executar

```bash
git clone https://github.com/CleitonAmetlik/BarbeariaApi.git
cd BarbeariaApi/BarbeariaApi
dotnet run
```

A API iniciará em `http://localhost:5000`.

## Como Testar

1. **Arquivo `.http`** (Visual Studio ou VS Code com extensão **REST Client**): abra `BarbeariaApi/BarbeariaApi.http` e clique em **Send Request**.
2. **Terminal (`curl.exe` no Windows)**:

```bash
curl.exe -i http://localhost:5000/barbearias
curl.exe -i http://localhost:5000/agendamentos/1
```
