# 🚀 ApiUsuarios - ASP.NET Core Web API .NET 8

Projeto desenvolvido para estudo e prática de desenvolvimento Backend utilizando ASP.NET Core Web API, Entity Framework Core e SQL Server.

O objetivo do projeto foi implementar um sistema completo de cadastro e autenticação de usuários seguindo boas práticas de desenvolvimento, segurança e arquitetura utilizadas no mercado.

---

# 📚 Conceitos Aplicados

Durante o desenvolvimento deste projeto foram aplicados conceitos importantes de Backend com .NET:

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Migrations
* DTO (Data Transfer Object)
* Dependency Injection (DI)
* JWT (JSON Web Token)
* Claims
* Authentication
* Authorization
* Password Hashing
* Password Salt
* Swagger/OpenAPI
* Async/Await
* Response Pattern

---

# 🛠 Tecnologias Utilizadas

* .NET 8
* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* Swagger
* JWT Bearer Authentication

---

# 📂 Estrutura do Projeto

```text
ApiUsuarios
│
├── Controllers
│   ├── LoginController
│   └── UsuarioController
│
├── Data
│   └── AppDbContext
│
├── Dto
│   ├── Login
│   └── Usuario
│
├── Interfaces
│
├── Migrations
│
├── Models
│   ├── UsuarioModel
│   └── ResponseModel
│
├── Services
│   ├── UsuarioService
│   └── SenhaService
│
├── appsettings.json
└── Program.cs
```

---

# 🔐 Funcionalidades

## Cadastro de Usuário

Permite registrar novos usuários no sistema.

Durante o cadastro:

* Verifica se usuário já existe.
* Verifica se email já existe.
* Gera Hash da senha.
* Gera Salt da senha.
* Armazena os dados no banco de dados.

---

## Login

Permite autenticar usuários cadastrados.

Durante o login:

* Valida usuário.
* Valida senha.
* Compara Hash e Salt.
* Gera Token JWT.
* Retorna Token para consumo da API.

---

## JWT Authentication

O projeto utiliza JWT para autenticação.

Após realizar login, a API gera um Token contendo informações do usuário através de Claims.

Exemplo:

```text
Usuario
Email
Role
```

---

## Authorization

Endpoints podem ser protegidos utilizando:

```csharp
[Authorize]
```

ou

```csharp
[Authorize(Roles = "Admin")]
```

Permitindo controle de acesso baseado em permissões.

---

# 🗄 Banco de Dados

Banco utilizado:

```text
SQL Server
```

Connection String:

```json
"ConnectionStrings": {
  "defaultConnection": "server=localhost\\SQ;database=ApiUsuariosCurso;trusted_connection=true;trustservercertificate=true"
}
```

---

# 🚀 Como Executar o Projeto

## Restaurar Dependências

```bash
dotnet restore
```

---

## Executar Migration

```powershell
update-database
```

---

## Executar Projeto

```bash
dotnet run
```

ou através do Visual Studio:

```text
F5
```

---

# 📖 Endpoints Principais

## Login

```http
POST /api/Login/login
```

---

## Registrar Usuário

```http
POST /api/Login/register
```

---

## Buscar Usuários

```http
GET /api/Usuario
```

---

## Buscar Usuário por Id

```http
GET /api/Usuario/{id}
```

---

## Editar Usuário

```http
PUT /api/Usuario
```

---

# 🧠 Aprendizados Obtidos

Durante o desenvolvimento deste projeto foram consolidados conhecimentos sobre:

* Construção de APIs REST.
* Integração com SQL Server.
* Entity Framework Core.
* Versionamento de Banco de Dados com Migrations.
* Segurança com Hash e Salt.
* Autenticação utilizando JWT.
* Claims e Autorização.
* Injeção de Dependência.
* DTOs para transferência de dados.
* Boas práticas de organização de código.

---

# 👨‍💻 Autor

**Felipe Dev**

Bombeiro Militar do Estado de São Paulo e Desenvolvedor Full Stack.

Atualmente estudando e evoluindo em:

* ASP.NET Core
* C#
* Angular
* SQL Server
* Clean Architecture
* Design Patterns
* APIs REST
* Cloud Computing

---

# 📌 Próximos Passos

* Refatoração para Clean Architecture.
* Implementação de Repository Pattern.
* Testes Unitários.
* Testes de Integração.
* Refresh Token.
* Controle de Perfis e Permissões.
* Deploy em Cloud.
* CI/CD com GitHub Actions.
* Documentação avançada da API.

```
```
