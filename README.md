# TodoApi

API REST para gerenciamento de tarefas, construída com ASP.NET Core 10, Entity Framework Core e SQLite. Os endpoints de tarefas exigem autenticação JWT. O projeto inclui migrations do Entity Framework e testes de integração.

## Recursos

- Criar, consultar, atualizar, concluir e excluir tarefas.
- Filtrar tarefas por status de conclusão.
- Autenticação por token JWT com validade de 30 minutos.
- Swagger disponível somente no ambiente de desenvolvimento.
- Persistência com SQLite e migrations aplicadas na inicialização.

## Requisitos

- .NET SDK 10
- (Opcional) `dotnet-ef` para criar migrations

## Configuração

A aplicação lê a configuração de autenticação pelas variáveis de ambiente do ASP.NET Core. Não armazene esses valores em `appsettings.json` nem os envie ao GitHub.

PowerShell:

```powershell
$env:Auth__Username = "admin"
$env:Auth__Password = "uma-senha-forte-e-exclusiva"
$env:Jwt__Key = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(48))
$env:Jwt__Issuer = "TodoApi"
$env:Jwt__Audience = "TodoApiClient"
```

Defina essas variáveis no ambiente do processo que executa a aplicação. Gere uma chave longa, aleatória e exclusiva por ambiente. A API recusa iniciar se as credenciais ou a chave JWT estiverem ausentes; a chave precisa ter ao menos 32 bytes. Em produção, configure os valores no gerenciador de segredos da plataforma de hospedagem.

Opcionalmente, substitua a conexão local do SQLite com `ConnectionStrings__Default`. Por padrão, o banco `todo.db` é criado no diretório de execução e é ignorado pelo Git.

## Executar localmente

Depois de definir as variáveis acima:

```powershell
dotnet run
```

No ambiente `Development`, a interface Swagger fica na raiz da URL exibida pela aplicação. O Swagger e o documento OpenAPI não são habilitados em outros ambientes.

## Autenticação

Obtenha um token usando a conta configurada:

```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "uma-senha-forte-e-exclusiva"
}
```

A resposta contém `accessToken`, `tokenType` (`Bearer`) e `expiresIn` em segundos. Envie o token nas chamadas aos endpoints de tarefas:

```http
Authorization: Bearer <accessToken>
```

Credenciais inválidas retornam `401 Unauthorized`. As rotas `/api/todos` exigem token válido. O endpoint de login é público para que clientes possam obter o token.

## Endpoints

| Método | Rota | Descrição | Acesso |
| --- | --- | --- | --- |
| `POST` | `/api/auth/login` | Emite um token JWT | Público |
| `GET` | `/api/todos` | Lista tarefas; aceita `?isCompleted=true` ou `false` | JWT |
| `GET` | `/api/todos/{id}` | Busca uma tarefa | JWT |
| `POST` | `/api/todos` | Cria uma tarefa | JWT |
| `PUT` | `/api/todos/{id}` | Atualiza uma tarefa | JWT |
| `PATCH` | `/api/todos/{id}/toggle` | Alterna o status de conclusão | JWT |
| `DELETE` | `/api/todos/{id}` | Remove uma tarefa | JWT |

Exemplo de corpo para criar uma tarefa:

```json
{
  "title": "Estudar Entity Framework Core",
  "description": "Revisar migrations"
}
```

## Banco de dados e migrations

O Entity Framework Core mapeia as entidades e aplica migrations pendentes na inicialização. Para criar uma migration após alterar o modelo:

```powershell
dotnet tool install --global dotnet-ef
dotnet ef migrations add NomeDaMigration
```

Para atualizar o banco manualmente:

```powershell
dotnet ef database update
```

Se existir um banco antigo criado com `EnsureCreated()`, faça backup antes de usar migrations. `EnsureCreated()` não registra o histórico de migrations; esse banco deve ser recriado ou migrado manualmente.

## Testes

Execute os testes de integração com:

```powershell
dotnet test
```

## Publicação

Configure as variáveis `Auth__Username`, `Auth__Password`, `Jwt__Key`, `Jwt__Issuer` e `Jwt__Audience` no ambiente de produção. Use HTTPS no serviço de hospedagem e restrinja o acesso às credenciais e aos dados persistidos. O Swagger fica desativado quando `ASPNETCORE_ENVIRONMENT` não é `Development`.
