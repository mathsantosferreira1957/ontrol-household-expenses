# 📊 Control Household Expenses API

API REST desenvolvida para gerenciamento de **gastos domésticos**, permitindo o controle de **usuários, pessoas, categorias e transações financeiras**.

O sistema possibilita registrar **receitas e despesas**, aplicar **regras de negócio financeiras** e proteger os recursos através de **autenticação JWT**.

O projeto foi desenvolvido com foco em:

- Boas práticas de arquitetura
- Separação de responsabilidades
- Organização em camadas
- Aplicação de conceitos de **DDD e Clean Architecture**
- Uso de **testes unitários**

---

# 🎯 Objetivo do Projeto

Fornecer uma API estruturada para controle financeiro doméstico que permita:

- Cadastro de usuários
- Autenticação segura
- Cadastro de pessoas
- Cadastro de categorias
- Registro de transações financeiras
- Aplicação de regras de negócio
- Consulta de dados com **paginação**
- Testes automatizados das regras principais

---

# 🏗 Arquitetura

O projeto segue uma arquitetura baseada em **DDD (Domain Driven Design)** combinada com princípios de **Clean Architecture**.

```
┌────────────────────────────────────────────────┐
│ Presentation     │ API Controllers             │
├────────────────────────────────────────────────┤
│ Application      │ UseCases, DTOs              │
├────────────────────────────────────────────────┤
│ Domain           │ Entities, Enums, Interfaces │
├────────────────────────────────────────────────┤
│ Infrastructure   │ Database, Repositories      │
└────────────────────────────────────────────────┘
```

## Camadas da aplicação

### Presentation (API)

Responsável por expor os **endpoints HTTP** da aplicação.

Contém:

- Controllers
- Validators
- Configurações da aplicação
- Swagger
- Autenticação JWT

---

### Application

Responsável por executar os **casos de uso da aplicação**.

Contém:

- DTOs
- UseCases
- Orquestração da lógica de negócio

Essa camada recebe requisições da API e coordena a execução das operações.

---

### Domain

Camada central da aplicação que representa o **domínio do sistema**.

Contém:

- Entities
- Enums
- Interfaces de repositório
- Value Objects
- Exceptions
- Models
- Common

Essa camada **não depende de infraestrutura**.

---

### Infrastructure

Camada responsável pela implementação técnica.

Contém:

- Contexto do banco de dados
- Implementação dos repositórios
- Serviços auxiliares
- Migrations

---

# 🚀 Tecnologias Utilizadas

| Tecnologia | Finalidade |
|---|---|
| .NET 8 | Plataforma de desenvolvimento |
| ASP.NET Core Web API | Criação da API REST |
| Entity Framework Core | ORM para acesso ao banco |
| SQLite | Banco de dados |
| FluentValidation | Validação de dados |
| JWT Bearer | Autenticação |
| BCrypt.Net | Hash seguro de senha |
| Swagger / OpenAPI | Documentação da API |
| xUnit | Testes unitários |
| Moq | Mock de dependências |

---

# 📂 Estrutura do Projeto

```
ControlHouseholdExpenses
│
├── ControlHouseholdExpenses.Application
│   ├── DTOs
│   └── UseCases
│
├── ControlHouseholdExpenses.Domain
│   ├── Common
│   ├── Entities
│   ├── Enum
│   ├── Exceptions
│   ├── Interfaces
│   ├── Models
│   └── ValueObjects
│
├── ControlHouseholdExpenses.Infrastructure
│   ├── Context
│   ├── Data
│   ├── Migrations
│   ├── Repositories
│   └── Services
│
├── ControlHouseholdExpenses.Tests
│   ├── Domain
│   │   └── Entities
│   │       └── TransactionTests.cs
│   │
│   └── UseCase
│       ├── Auth
│       │   ├── LoginUseCaseTests.cs
│       │   ├── RegisterUserUseCaseTests.cs
│       │   └── UpdateProfileUseCaseTests.cs
│       │
│       └── Transaction
│           └── CreateTransactionUseCaseTests.cs
│
└── ControlHouseholdExpensesAPI
    ├── Controllers
    └── Validators
```

---

# 🗄 Banco de Dados

O projeto utiliza **SQLite**.

### Motivos da escolha

- Fácil configuração
- Não exige instalação de servidor
- Ideal para desenvolvimento local
- Integração simples com EF Core

A persistência é feita através de:

- DbContext
- DbSet
- Migrations
- Repositories

---

# 🔐 Autenticação

A API utiliza **JWT (JSON Web Token)**.

Fluxo de autenticação:

```
Login
↓
Validação das credenciais
↓
Geração do Token JWT
↓
Envio do token ao cliente
↓
Uso do token nas requisições
```

Header utilizado:

```
Authorization: Bearer {token}
```

---

# 🔒 Segurança

Para armazenamento seguro de senha é utilizado **BCrypt.Net**.

Benefícios:

- Senhas não são armazenadas em texto
- Uso de hash seguro
- Salt automático
- Proteção contra ataques de força bruta

---

# 📑 Paginação

Para melhorar a performance da API, os endpoints de listagem utilizam **paginação**.

Foi implementada a classe genérica:

```
PagedResult<T>
```

Essa estrutura contém:

- Items
- PageNumber
- PageSize
- TotalRecords
- TotalPages

## Funcionamento

Nos repositórios são utilizados:

- `CountAsync()` para total de registros
- `Skip()` para pular registros
- `Take()` para limitar resultados

## Exemplo de requisição

```
GET /api/category?pageNumber=1&pageSize=10
```

## Exemplo de resposta

```json
{
  "items": [
    {
      "id": 1,
      "description": "Alimentação",
      "purpose": 0,
      "purposeDescription": "Despesa"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalRecords": 20,
  "totalPages": 2
}
```

---

# 🧾 Descrição de Enums

Algumas respostas da API retornam também a **descrição textual do enum**.

Exemplo:

```json
{
  "purpose": 0,
  "purposeDescription": "Despesa"
}
```

Isso é feito através de:

- DescriptionAttribute nos enums
- Método de extensão `GetDescription()`

---

# 💼 Regras de Negócio

## Transações

- Valor deve ser positivo
- Descrição possui limite máximo
- Categoria deve existir
- Pessoa deve existir
- Categoria deve ser compatível com o tipo da transação
- Pessoas menores de idade só podem registrar **despesas**

## Categorias

- Nome obrigatório
- Limite de tamanho da descrição
- Categoria possui finalidade

## Usuários

- Senhas armazenadas com hash
- Login exige validação de credenciais

---

# 🧪 Testes Unitários

O projeto possui uma camada dedicada para **testes unitários**.

Estrutura:

```
ControlHouseholdExpenses.Tests
```

Testes existentes:

- TransactionTests
- LoginUseCaseTests
- RegisterUserUseCaseTests
- UpdateProfileUseCaseTests
- CreateTransactionUseCaseTests

Ferramentas utilizadas:

| Tecnologia | Finalidade |
|---|---|
| xUnit | Framework de testes |
| Moq | Mock de dependências |

Para executar os testes:

```
dotnet test
```

---

# 📚 Documentação da API

A API possui documentação automática utilizando **Swagger**.

Com ele é possível:

- visualizar endpoints
- testar requisições
- informar token JWT
- validar contratos de entrada e saída

---

# ▶️ Como Executar o Projeto

## 1 - Clonar o repositório

```
git clone <url-do-repositorio>
```

## 2 - Restaurar dependências

```
dotnet restore
```

## 3 - Aplicar migrations

```
dotnet ef database update
```

## 4 - Executar API

```
dotnet run --project ControlHouseholdExpensesAPI
```

---

# 📌 Exemplos de Endpoints

## Auth

```
POST /api/auth/register
POST /api/auth/login
```

## Category

```
GET /api/category?pageNumber=1&pageSize=10
GET /api/category/{id}
POST /api/category
PUT /api/category/{id}
```

## Transaction

```
GET /api/transaction?pageNumber=1&pageSize=10
GET /api/transaction/{id}
POST /api/transaction
PUT /api/transaction/{id}
DELETE /api/transaction/{id}
```

## People

```
GET /api/people
GET /api/people/{id}
POST /api/people
PUT /api/people/{id}
DELETE /api/people/{id}
```

---

# 🔮 Melhorias Futuras

- Refresh Token
- Logs estruturados
- Cache de consultas
- Dockerização
- Rate limiting
- Monitoramento
- Banco PostgreSQL ou SQL Server
- Testes de integração
- Versionamento da API

---

# ✅ Conclusão

Este projeto foi desenvolvido com foco em:

- boas práticas de arquitetura
- organização de código
- separação de responsabilidades
- regras de negócio claras
- autenticação segura
- testes automatizados
- escalabilidade da API