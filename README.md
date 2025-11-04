# MyLeasing

Sistema de gestão de propriedades desenvolvido em ASP.NET MVC Core com Entity Framework Core e SQLite.

## 📋 Descrição

O **MyLeasing** é uma aplicação web para gestão de propriedades e proprietários (owners), fornecendo funcionalidades CRUD completas para administração de dados de proprietários. O projeto utiliza o padrão Repository para garantir uma arquitetura limpa e manutenível.

## 🛠️ Tecnologias

- **.NET 9.0** - Framework principal
- **ASP.NET MVC Core** - Framework web
- **Entity Framework Core 9.0.10** - ORM para acesso a dados
- **SQLite** - Base de dados
- **Bootstrap** - Framework CSS para interface
- **jQuery** - Biblioteca JavaScript
- **jQuery Validation** - Validação de formulários

## 📁 Estrutura do Projeto

```
MyLeasing/
├── MyLeasing.sln              # Solution file
├── MyLeasing.Common/          # Class Library (biblioteca compartilhada)
│   └── MyLeasing.Common.csproj
└── MyLeasing.Web/             # Projeto principal ASP.NET MVC
    ├── Controllers/           # Controladores MVC
    │   ├── HomeController.cs
    │   └── OwnersController.cs
    ├── Data/                  # Camada de dados
    │   ├── ApplicationDbContext.cs
    │   ├── Entities/
    │   │   └── Owner.cs       # Entidade Owner
    │   └── SeedDb.cs          # Seed automático de dados
    ├── Migrations/             # Migrations do Entity Framework
    ├── Models/                 # Modelos de visualização
    ├── Repositories/           # Repositórios (Repository Pattern)
    │   ├── IOwnerRepository.cs
    │   ├── OwnerRepository.cs
    │   ├── IGenericRepository.cs
    │   └── GenericRepository.cs
    ├── Views/                  # Views Razor
    │   ├── Home/
    │   │   ├── Index.cshtml
    │   │   ├── About.cshtml
    │   │   └── Contact.cshtml
    │   ├── Owners/             # Views CRUD de Owners
    │   │   ├── Index.cshtml
    │   │   ├── Create.cshtml
    │   │   ├── Edit.cshtml
    │   │   ├── Details.cshtml
    │   │   └── Delete.cshtml
    │   └── Shared/
    │       └── _Layout.cshtml
    ├── wwwroot/                # Ficheiros estáticos (CSS, JS, imagens)
    ├── Program.cs              # Ponto de entrada da aplicação
    └── appsettings.json        # Configurações da aplicação
```

## ⚙️ Pré-requisitos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) ou superior
- Visual Studio 2022, VS Code, ou Rider (opcional)

## 🚀 Como Executar

### 1. Clonar o Repositório

```bash
git clone <url-do-repositorio>
cd MyLeasing
```

### 2. Restaurar Dependências

```bash
dotnet restore
```

### 3. Executar Migrations (Opcional)

As migrations são executadas automaticamente na primeira execução através do `SeedDb`. Se necessário, pode executar manualmente:

```bash
cd MyLeasing.Web
dotnet ef database update
```

### 4. Executar a Aplicação

```bash
cd MyLeasing.Web
dotnet run
```

A aplicação estará disponível em:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`

### 5. Acessar a Aplicação

Abra o navegador e acesse uma das URLs acima. A base de dados será criada automaticamente na primeira execução e será populada com 10 proprietários de exemplo.

## 📊 Funcionalidades

### CRUD de Proprietários (Owners)

- **Listar** - Visualizar todos os proprietários cadastrados
- **Criar** - Adicionar novos proprietários
- **Editar** - Atualizar informações de proprietários existentes
- **Visualizar** - Ver detalhes completos de um proprietário
- **Excluir** - Remover proprietários do sistema

### Navegação

- **Home** - Página inicial
- **About** - Sobre o projeto
- **Contact** - Informações de contacto
- **Owners** - Gestão de proprietários

## 🗄️ Modelo de Dados

### Owner (Proprietário)

| Campo | Tipo | Obrigatório | Descrição |
|-------|------|-------------|-----------|
| Id | int | Sim | Identificador único (chave primária) |
| Document | string | Sim | Documento de identificação (máx. 20 caracteres) |
| FirstName | string | Sim | Primeiro nome (máx. 50 caracteres) |
| LastName | string | Sim | Último nome (máx. 50 caracteres) |
| Address | string? | Não | Endereço (máx. 100 caracteres) |
| PhoneNumber | string? | Não | Número de telefone |
| Email | string? | Não | Endereço de email |
| FullName | string | - | Propriedade calculada: FirstName + LastName |

## 🏗️ Arquitetura

### Repository Pattern

O projeto implementa o padrão Repository para abstrair o acesso a dados:

#### Repositório Específico
- **IOwnerRepository** - Interface para operações específicas de Owner
- **OwnerRepository** - Implementação do repositório de Owner

#### Repositório Genérico
- **IGenericRepository<T>** - Interface genérica para entidades
- **GenericRepository<T>** - Implementação genérica reutilizável

### Seed Automático

O `SeedDb` é executado automaticamente na inicialização da aplicação e cria 10 proprietários de exemplo caso a base de dados esteja vazia.

### Dependency Injection

O projeto utiliza injeção de dependência nativa do ASP.NET Core:
- `ApplicationDbContext` registrado como Scoped
- `SeedDb` registrado como Transient

## 📝 Configuração

### Connection String

A connection string está configurada no `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=MyLeasing.db"
  }
}
```

A base de dados SQLite será criada no diretório `MyLeasing.Web/` com o nome `MyLeasing.db`.

## 🧪 Testes

Para executar testes (quando implementados):

```bash
dotnet test
```

## 📦 Build

Para criar uma build de produção:

```bash
dotnet build --configuration Release
```

## 🔧 Migrations

### Criar uma Nova Migration

```bash
cd MyLeasing.Web
dotnet ef migrations add NomeDaMigration
```

### Aplicar Migrations

```bash
dotnet ef database update
```

### Reverter Migration

```bash
dotnet ef database update NomeDaMigrationAnterior
```

## 📄 Licença

Este projeto é um exercício educacional.

## 👤 Autor

- **Email**: reboucasericka@gmail.com
- **Phone**: +351 966713498
- **Location**: Coimbra, Portugal

## 🎯 Próximos Passos

Melhorias sugeridas para futuras versões:

- [ ] Implementar paginação na listagem de Owners
- [ ] Adicionar funcionalidade de busca e filtros
- [ ] Implementar DTOs/ViewModels para separação de responsabilidades
- [ ] Adicionar logging estruturado
- [ ] Implementar testes unitários e de integração
- [ ] Adicionar tratamento de erros centralizado
- [ ] Implementar autenticação e autorização
- [ ] Adicionar novas entidades (Properties, Contracts, etc.)

## 📚 Recursos

- [Documentação ASP.NET Core](https://learn.microsoft.com/aspnet/core)
- [Documentação Entity Framework Core](https://learn.microsoft.com/ef/core)
- [Documentação .NET](https://learn.microsoft.com/dotnet)

---

**Desenvolvido com ❤️ usando ASP.NET MVC Core**

