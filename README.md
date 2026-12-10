# Biblioteca — Trabalho Prático de C# / .NET Core

## 1. Identificação

| | |
|---|---|
| **Integrante** | Ricardo Martins Santos |
| **Disciplina** | Desenvolvimento em C# e .NET Core — Sistemas de Informação (UNIPAM) |
| **Domínio escolhido** | **Biblioteca** — Autor (1) → Livro (N) |

### Entidades

| Autor (pai) | Livro (filha) |
|---|---|
| `Id` (int) | `Id` (int) |
| `Nome` (string) | `Titulo` (string) |
| `Nacionalidade` (string) | `AnoPublicacao` (int) |
| `DataNascimento` (date) | `QuantidadeEstoque` (int) |
| `Livros` (navegação 1:N) | `AutorId` (FK) + `Autor` (navegação) |

### Regras de negócio (camada `Biblioteca.Application`)

| Código | Regra | Onde |
|---|---|---|
| RN01 | Não é permitido excluir um autor que possua livros vinculados | `AutorService.ExcluirAsync` |
| RN02 | A data de nascimento do autor não pode estar no futuro | `AutorService` |
| RN03 | A quantidade em estoque não pode ser negativa | `LivroService` |
| RN04 | O ano de publicação deve estar entre 1450 e o ano atual | `LivroService` |
| RN05 | O livro deve estar vinculado a um autor existente | `LivroService` |

Quando violadas, as regras lançam `RegraNegocioException` (definida no Domain), que é tratada nos controllers:
no MVC vira mensagem de erro na tela; na API vira **400 Bad Request**.

## 2. Arquitetura

```
Biblioteca.sln
├── Biblioteca.Domain          → Entidades, IRepository<T>, IAutorRepository, ILivroRepository, exceções (sem dependências)
├── Biblioteca.Infrastructure  → BibliotecaDbContext, mapeamentos EF Core, Migrations (PostgreSQL), repositórios
├── Biblioteca.Application     → AutorService e LivroService (regras de negócio e validação)
└── Biblioteca.Web             → Controllers MVC + Views Razor, Controllers de API REST, DTOs
```

Dependências: `Web → Application → Domain` e `Web → Infrastructure → Domain`.

## 3. Comandos de execução

### Pré-requisitos

- [.NET SDK 8.0](https://dotnet.microsoft.com/download/dotnet/8.0) ou superior
- PostgreSQL rodando em `localhost:5432` com usuário `postgres` / senha `postgres`
  (ou ajuste a connection string em `Biblioteca.Web/appsettings.json`)
- Ferramenta do EF Core:

```bash
dotnet tool install --global dotnet-ef --version 8.0.11
```

### Passo a passo

```bash
# 1. Clonar o repositório e entrar na pasta da solução
git clone <url-do-repositorio>
cd Biblioteca

# 2. Restaurar os pacotes
dotnet restore

# 3. Aplicar as migrations (cria o banco "trabalho_dotnet" e as tabelas)
dotnet ef database update --project Biblioteca.Infrastructure --startup-project Biblioteca.Web

# 4. Iniciar a aplicação
dotnet run --project Biblioteca.Web --launch-profile http
```

A aplicação sobe em **http://localhost:5055**:

- Interface web (MVC): http://localhost:5055
- Swagger (API REST): http://localhost:5055/swagger

> Para criar uma nova migration após alterar as entidades:
> `dotnet ef migrations add NomeDaMigration --project Biblioteca.Infrastructure --startup-project Biblioteca.Web`

## 4. API REST

Rota base `api/[controller]`. Endpoints da entidade filha (**Livros**) e, opcionalmente, da pai (**Autores**):

| Método | Rota | Sucesso | Erros |
|---|---|---|---|
| GET | `/api/livros` | 200 OK | — |
| GET | `/api/livros/{id}` | 200 OK | 404 Not Found |
| POST | `/api/livros` | 201 Created | 400 Bad Request |
| PUT | `/api/livros/{id}` | 200 OK | 400 Bad Request, 404 Not Found |
| DELETE | `/api/livros/{id}` | 204 No Content | 404 Not Found |

Os mesmos endpoints existem em `/api/autores` (o DELETE retorna **400** se o autor tiver livros — RN01).

### Exemplos de requisição JSON

> **Atenção:** cadastre um autor antes de cadastrar livros, pois `autorId` precisa existir.

**POST** `/api/autores`

```json
{
  "nome": "Machado de Assis",
  "nacionalidade": "Brasileira",
  "dataNascimento": "1839-06-21"
}
```

**POST** `/api/livros` → `201 Created`

```json
{
  "titulo": "Dom Casmurro",
  "anoPublicacao": 1899,
  "quantidadeEstoque": 5,
  "autorId": 1
}
```

Resposta:

```json
{
  "id": 1,
  "titulo": "Dom Casmurro",
  "anoPublicacao": 1899,
  "quantidadeEstoque": 5,
  "autorId": 1,
  "autorNome": "Machado de Assis"
}
```

**PUT** `/api/livros/1` → `200 OK`

```json
{
  "titulo": "Dom Casmurro (Edição Revista)",
  "anoPublicacao": 1900,
  "quantidadeEstoque": 12,
  "autorId": 1
}
```

**Exemplo de regra violada** (POST com `"quantidadeEstoque": -2`) → `400 Bad Request`

```json
{ "erro": "A quantidade em estoque não pode ser negativa." }
```

Há também o arquivo [`Biblioteca.Web/Biblioteca.Web.http`](Biblioteca.Web/Biblioteca.Web.http) com todas as requisições prontas
para executar no Visual Studio, VS Code (extensão REST Client) ou Rider.
