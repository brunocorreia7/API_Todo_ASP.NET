# TodoApi

API REST para cadastro e gerenciamento de tarefas, desenvolvida com ASP.NET Core 10, Entity Framework Core e SQLite.

## Requisitos

- .NET SDK 10
- Ferramenta `dotnet-ef` para criar e gerenciar migrations

Instale a ferramenta do EF Core globalmente, se ainda não estiver instalada:

```bash
dotnet tool install --global dotnet-ef
```

## Executar

Na pasta do projeto:

```bash
dotnet run
```

O SQLite cria o arquivo `todo.db` na pasta de execução. Ao iniciar, a aplicação aplica automaticamente as migrations pendentes. A documentação Swagger fica disponível na raiz da URL informada pelo `dotnet run`.

## Banco de dados e migrations

O Entity Framework Core é o ORM usado pelo projeto: `AppDbContext` mapeia as entidades para o SQLite, e `TodoService` consulta e persiste os dados usando LINQ e `SaveChangesAsync`.

Para criar uma migration depois de alterar o modelo:

```bash
dotnet ef migrations add NomeDaMigration
```

Para aplicar as migrations manualmente:

```bash
dotnet ef database update
```

As migrations ficam no diretório `Migrations`. A migration inicial deste projeto cria a tabela de tarefas.

> Se você tiver um `todo.db` antigo criado com `EnsureCreated()`, faça backup antes de executar a versão com migrations. `EnsureCreated()` não registra o histórico de migrations; o banco legado precisa ser recriado ou ter seu estado migrado/registrado manualmente antes de aplicar a migration inicial.

A connection string padrão está em `appsettings.json`:

```json
"Default": "Data Source=todo.db"
```

## Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/api/todos` | Lista tarefas; aceita `?isCompleted=true` ou `?isCompleted=false` |
| `GET` | `/api/todos/{id}` | Busca uma tarefa |
| `POST` | `/api/todos` | Cria uma tarefa |
| `PUT` | `/api/todos/{id}` | Atualiza título, descrição e status |
| `PATCH` | `/api/todos/{id}/toggle` | Alterna o status de conclusão |
| `DELETE` | `/api/todos/{id}` | Remove uma tarefa |

Exemplo de criação:

```json
{
  "title": "Estudar Entity Framework Core",
  "description": "Revisar migrations"
}
```
