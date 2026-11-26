# ToDoList API

API REST para gerenciamento de tarefas, desenvolvida com .NET 10 seguindo os princípios de Clean Architecture e padrão CQRS.

## Tecnologias

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core 10
- PostgreSQL
- MediatR (CQRS)
- Scalar (documentação OpenAPI)

## Arquitetura

O projeto segue Clean Architecture, dividido em 4 camadas:

```
ToDoList/
├── Dominio/          # Entidades, enums e interfaces de repositório
├── Application/      # Casos de uso (Commands e Queries via MediatR)
├── Infrastructure/   # Persistência (EF Core + PostgreSQL)
└── TodoListAPI/      # API (Controllers, configuração)
```

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL rodando localmente

## Configuração

Ajuste a string de conexão em `TodoListAPI/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=todolist;Username=postgres;Password=postgres"
}
```

## Executando

```bash
cd TodoListAPI
dotnet run
```

As migrations são aplicadas automaticamente na inicialização.

A documentação interativa estará disponível em `/scalar/v1` (ambiente de desenvolvimento).

## Endpoints

| Metodo | Rota | Descricao |
|--------|------|-----------|
| `POST` | `/api/Tarefa` | Criar tarefa |
| `GET` | `/api/Tarefa` | Listar todas as tarefas |
| `GET` | `/api/Tarefa/{id}` | Buscar tarefa por ID |
| `GET` | `/api/Tarefa?status={status}&dtVencimento={data}` | Filtrar por status e vencimento |
| `PUT` | `/api/Tarefa/{id}` | Atualizar tarefa |
| `DELETE` | `/api/Tarefa/{id}` | Excluir tarefa |

## Modelo de Tarefa

| Campo | Tipo | Descricao |
|-------|------|-----------|
| `id` | `Guid` | Identificador unico |
| `titulo` | `string` | Titulo da tarefa |
| `descricao` | `string` | Descricao detalhada |
| `status` | `int` | 1 = Pendente, 2 = EmAndamento, 3 = Concluido |
| `dataVencimento` | `DateTime` | Data limite da tarefa |