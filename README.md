<div align="center">

# TodoApi

### API REST para gerenciamento de tarefas

Autenticação JWT · ASP.NET Core 10 · Entity Framework Core · SQLite

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Web_API-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/)
[![SQLite](https://img.shields.io/badge/Database-SQLite-003B57?logo=sqlite&logoColor=white)](https://www.sqlite.org/)
[![License](https://img.shields.io/badge/License-Not%20specified-lightgrey)](#licença)

</div>

Uma API leve para criar e organizar tarefas. As rotas de tarefas são protegidas por tokens JWT; a documentação Swagger fica disponível apenas durante o desenvolvimento.

## ✨ Funcionalidades

- Operações para criar, consultar, atualizar e remover tarefas.
- Filtro por tarefas concluídas ou pendentes.
- Autenticação JWT com tokens de acesso de 30 minutos.
- Persistência SQLite com migrations do Entity Framework Core.
- Swagger habilitado somente no ambiente `Development`.

## 🧰 Tecnologias

| Tecnologia | Uso |
| --- | --- |
| ASP.NET Core 10 | Framework da API |
| Entity Framework Core | Acesso a dados e migrations |
| SQLite | Banco de dados local |
| JWT Bearer | Autenticação das rotas privadas |
| xUnit | Testes de integração |

## 🚀 Começando

### Requisitos

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- PowerShell (os exemplos de configuração abaixo usam PowerShell)

### Configurar autenticação

Defina credenciais locais e gere uma chave de assinatura aleatória. Esses valores ficam no ambiente do processo e não devem ser adicionados ao repositório:

```powershell
$env:Auth__Username = "admin"
$env:Auth__Password = Read-Host "Digite uma senha forte"
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:Jwt__Issuer = "TodoApi"
$env:Jwt__Audience = "TodoApiClient"
$env:ASPNETCORE_ENVIRONMENT = "Development"
```

A chave JWT deve ter pelo menos 32 bytes. Gere uma chave diferente para cada ambiente. A aplicação não inicia se as credenciais ou as configurações JWT estiverem ausentes.

### Executar

Na pasta do projeto:

```powershell
dotnet run
```

O SQLite cria `todo.db` no diretório de execução e aplica migrations pendentes ao iniciar. Com `ASPNETCORE_ENVIRONMENT=Development`, o Swagger fica disponível na raiz da URL local exibida pelo `dotnet run`.

## 🐳 Executar com Docker

Requer [Docker Desktop](https://www.docker.com/products/docker-desktop/) ou Docker Engine com Compose. Copie o modelo de variáveis para um arquivo local, que é ignorado pelo Git:

```powershell
Copy-Item .env.example .env
```

Edite `.env` e substitua `AUTH_PASSWORD` por uma senha forte e exclusiva. Gere uma chave JWT aleatória no PowerShell com:

```powershell
[Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
```

Use o resultado como `JWT_KEY` no `.env`. Depois, crie e inicie o contêiner:

```powershell
docker compose up --build -d
```

A API fica disponível em `http://localhost:8080`. O SQLite é armazenado no volume Docker `todo-data`, então os dados permanecem após recriar o contêiner. O Swagger permanece desabilitado porque o Compose inicia a aplicação no ambiente `Production`.

Para acompanhar os logs e parar o serviço:

```powershell
docker compose logs -f todoapi
docker compose down
```

O comando `docker compose down -v` também remove o volume e apaga o banco persistido.

## 🔐 Autenticação

Obtenha um token com as credenciais configuradas:

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "sua-senha"
}
```

A resposta inclui `accessToken`, `tokenType` (`Bearer`) e `expiresIn` em segundos. Envie o token no cabeçalho `Authorization` para acessar as rotas de tarefas:

```http
Authorization: Bearer <accessToken>
```

| Rota | Acesso |
| --- | --- |
| `POST /api/auth/login` | Público; emite um token |
| `/api/todos` e rotas relacionadas | Requer token JWT válido |

## 📚 Endpoints

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/api/auth/login` | Autentica e emite token JWT |
| `GET` | `/api/todos` | Lista tarefas com paginação e filtro opcional por status |
| `GET` | `/api/todos/{id}` | Busca uma tarefa pelo ID |
| `POST` | `/api/todos` | Cria uma tarefa |
| `PUT` | `/api/todos/{id}` | Atualiza uma tarefa |
| `PATCH` | `/api/todos/{id}/toggle` | Alterna o status de conclusão |
| `DELETE` | `/api/todos/{id}` | Remove uma tarefa |

### Paginação

`GET /api/todos` aceita os parâmetros `page` e `pageSize`. Ambos são opcionais: a página padrão é `1` e o tamanho padrão é `10`. O tamanho máximo é `100` itens por página. O filtro `isCompleted` pode ser combinado com a paginação.

```http
GET /api/todos?page=2&pageSize=10&isCompleted=false
```

A resposta inclui os itens da página e os metadados de paginação:

```json
{
  "items": [],
  "page": 2,
  "pageSize": 10,
  "totalCount": 24,
  "totalPages": 3
}
```

Exemplo de corpo para criar uma tarefa:

```json
{
  "title": "Estudar Entity Framework Core",
  "description": "Revisar migrations"
}
```

## 🗃️ Banco de dados e migrations

O banco padrão é `todo.db`, ignorado pelo Git. Para usar outra conexão, defina `ConnectionStrings__Default` no ambiente.

Para criar uma migration após alterar o modelo:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add NomeDaMigration
```

Para aplicar migrations manualmente:

```powershell
dotnet ef database update
```

> **Atenção:** bancos antigos criados com `EnsureCreated()` não registram o histórico de migrations. Faça backup e recrie ou migre manualmente esse banco antes de usar a migration inicial.

## 🧪 Testes

Execute os testes de integração com:

```powershell
dotnet test
```

## 🔒 Configuração de produção

Configure `Auth__Username`, `Auth__Password`, `Jwt__Key`, `Jwt__Issuer` e `Jwt__Audience` como variáveis seguras no ambiente de hospedagem. Use HTTPS e mantenha o Swagger desabilitado fora de `Development`.

## 📄 Licença

Este projeto ainda não declara uma licença. Adicione um arquivo `LICENSE` antes de indicar os termos de reutilização do código.
