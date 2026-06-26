# TravelSecure - Documentación de Arquitectura

## 📋 Tabla de Contenidos
1. [Introducción a Arquitectura Limpia](#introducción-a-arquitectura-limpia)
2. [Capas del Proyecto](#capas-del-proyecto)
3. [Relaciones entre Capas](#relaciones-entre-capas)
4. [Estructura Detallada por Capa](#estructura-detallada-por-capa)
5. [Dependencias de Capas](#dependencias-de-capas)
6. [NuGets por Capa](#nugets-por-capa)

---

## Introducción a Arquitectura Limpia

La **Arquitectura Limpia** (Clean Architecture) es un patrón arquitectónico propuesto por Robert C. Martin ("Uncle Bob") que busca crear sistemas de software robustos, mantenibles y escalables. 

### ¿Por qué usamos Arquitectura Limpia?

- **Independencia de Frameworks**: El código de negocio no depende de librerías externas
- **Testabilidad**: Cada capa puede ser probada independientemente sin dependencias externas
- **Mantenibilidad**: Cambios en una capa no afectan directamente las otras capas
- **Escalabilidad**: Es fácil agregar nuevas funcionalidades sin afectar código existente
- **Flexibilidad**: Permite cambiar detalles de implementación (BD, frameworks) sin tocar la lógica de negocio
- **Separación de Responsabilidades**: Cada capa tiene una responsabilidad clara y definida

### Principio Fundamental

Las dependencias siempre fluyen **hacia adentro**. Las capas externas dependen de las capas internas, pero las capas internas NUNCA deben conocer sobre las capas externas.

```
┌─────────────────────────────────┐
│  API Layer (Controllers, Routes) │
├─────────────────────────────────┤
│  Application Layer (Use Cases)   │
├─────────────────────────────────┤
│  Core Layer (Entidades, Lógica)  │
├─────────────────────────────────┤
│  Infrastructure (BD, Servicios)  │
└─────────────────────────────────┘
```

---

## Capas del Proyecto

### 🎯 Core (Núcleo - Capa Interior)
**Ubicación**: `TravelSecure.Core/`

Es el corazón de la aplicación. Contiene la lógica de negocio pura e independiente de cualquier framework.

**Responsabilidades**:
- Definir entidades de dominio
- Definir interfaces de repositorios (contratos)
- Definir servicios de dominio
- Reglas de negocio del sistema

**Características**:
- NO depende de ninguna otra capa del proyecto
- NO utiliza frameworks web o de datos
- Altamente reutilizable y testeable

---

### 📱 Application (Aplicación - Capa de Casos de Uso)
**Ubicación**: `TravelSecure.Aplication/`

Implementa los casos de uso de la aplicación. Coordina la lógica de negocio y la infraestructura.

**Responsabilidades**:
- Orquestar operaciones usando entidades del Core
- Implementar comandos y consultas (CQRS - opcional)
- Validar datos de entrada
- Manejar transacciones de negocio
- Aplicar reglas de negocio

**Características**:
- Depende SOLO de la capa Core
- Contiene validadores, handlers de comandos/consultas
- Independiente de frameworks web y bases de datos

---

### 🔧 Infrastructure (Infraestructura - Capa de Detalles Técnicos)
**Ubicación**: `TravelSecure.Infrastructure/`

Implementa los detalles técnicos: acceso a datos, servicios externos, etc.

**Responsabilidades**:
- Implementar repositorios que accedan a la base de datos
- Configurar Entity Framework y DbContext
- Implementar servicios de infraestructura
- Gestionar migrations de base de datos
- Implementar interfaces definidas en Core

**Características**:
- Depende de Core y Application
- Contiene Entity Framework DbContext, Repositories
- Es el único lugar donde se conecta a la base de datos

---

### 🌐 API (Presentación - Capa Exterior)
**Ubicación**: `TravelSecure.Api/`

Punto de entrada de la aplicación. Expone los endpoints HTTP y maneja las solicitudes HTTP.

**Responsabilidades**:
- Definir controladores y endpoints
- Mapear DTOs (Data Transfer Objects)
- Manejar autenticación y autorización
- Retornar respuestas HTTP
- Documentar API (Swagger)

**Características**:
- Depende de Application e Infrastructure
- Contiene Controllers, Configuration
- Es el único lugar expuesto al cliente
- Maneja la comunicación HTTP

---

## Relaciones entre Capas

### Flujo de Dependencias (⬇️ Las flechas indican "depende de")

```
API
 ├─→ Application
 └─→ Infrastructure
	  ├─→ Application
	  └─→ Core

Application
 └─→ Core

Core
 ├─→ (Sin dependencias de proyecto)
```

### Flujo de Datos (Típico en una solicitud)

```
Cliente HTTP
	↓
[API Controller] (recibe request)
	↓
[Application Service/Handler] (orquesta lógica)
	↓
[Core Entity] (contiene lógica de negocio)
	↓
[Infrastructure Repository] (accede a BD)
	↓
[Base de Datos SQL Server]
```

### ¿Por qué esta estructura?

1. **Core** es independiente porque contiene la lógica de negocio pura
2. **Application** depende de Core para usar esa lógica
3. **Infrastructure** depende de Core y Application para implementar contratos
4. **API** depende de todos porque es el punto de entrada

**Regla de Oro**: Nunca una capa interior debe conocer una exterior.

---

## Estructura Detallada por Capa

### 📦 TravelSecure.Core

**Propósito**: Lógica de negocio pura y entidades de dominio

**Tipos de Contenido**:
- `Entities/` - Clases que representan conceptos del negocio
- `Interfaces/` - Contratos de repositorios
- `ValueObjects/` - Objetos de valor (inmutables, sin ID)
- `Exceptions/` - Excepciones de negocio
- `Services/` - Lógica de dominio reutilizable

**Ejemplo**:
```csharp
namespace TravelSecure.Core.Entities
{
	public class User
	{
		public int Id { get; set; }
		public string Email { get; set; }
		public string Password { get; set; }
	}
}

namespace TravelSecure.Core.Interfaces
{
	public interface IUserRepository
	{
		Task<User> GetByIdAsync(int id);
		Task<User> GetByEmailAsync(string email);
		Task AddAsync(User user);
	}
}
```

---

### 📱 TravelSecure.Aplication

**Propósito**: Casos de uso y orquestación de la lógica de negocio

**Tipos de Contenido**:
- `DTOs/` - Data Transfer Objects (modelos de entrada/salida)
- `Services/` - Servicios de aplicación que orquestan lógica
- `Validators/` - Validadores usando FluentValidation
- `MappingProfiles/` - Mapeos entre DTOs y entidades (si usa AutoMapper)
- `Handlers/` - Handlers de comandos/consultas si usa MediatR

**Ejemplo**:
```csharp
namespace TravelSecure.Aplication.DTOs
{
	public class CreateUserDto
	{
		public string Email { get; set; }
		public string Password { get; set; }
	}
}

namespace TravelSecure.Aplication.Services
{
	public class UserService
	{
		private readonly IUserRepository _repository;

		public UserService(IUserRepository repository)
		{
			_repository = repository;
		}

		public async Task CreateUserAsync(CreateUserDto dto)
		{
			var user = new User { Email = dto.Email, Password = dto.Password };
			await _repository.AddAsync(user);
		}
	}
}
```

---

### 🔧 TravelSecure.Infrastructure

**Propósito**: Implementar detalles técnicos de persistencia y servicios

**Tipos de Contenido**:
- `Data/` - DbContext y configuraciones de EF Core
- `Repositories/` - Implementaciones de IRepository del Core
- `Migrations/` - Migraciones de base de datos EF Core
- `Services/` - Implementaciones de servicios técnicos
- `Configuration/` - Registros de DI (Dependency Injection)

**Ejemplo**:
```csharp
namespace TravelSecure.Infrastructure.Data
{
	public class AppDbContext : DbContext
	{
		public DbSet<User> Users { get; set; }

		public AppDbContext(DbContextOptions<AppDbContext> options)
			: base(options) { }
	}
}

namespace TravelSecure.Infrastructure.Repositories
{
	public class UserRepository : IUserRepository
	{
		private readonly AppDbContext _context;

		public UserRepository(AppDbContext context)
		{
			_context = context;
		}

		public async Task<User> GetByIdAsync(int id)
		{
			return await _context.Users.FindAsync(id);
		}

		public async Task AddAsync(User user)
		{
			_context.Users.Add(user);
			await _context.SaveChangesAsync();
		}
	}
}
```

---

### 🌐 TravelSecure.Api

**Propósito**: Exponer la aplicación a través de endpoints HTTP

**Tipos de Contenido**:
- `Controllers/` - Controladores que manejan peticiones HTTP
- `Configurations/` - Registros de servicios y middleware
- `Program.cs` - Punto de entrada y configuración
- `appsettings.json` - Configuraciones de la aplicación

**Ejemplo**:
```csharp
namespace TravelSecure.Api.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class UsersController : ControllerBase
	{
		private readonly IUserService _userService;

		public UsersController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpPost]
		public async Task<ActionResult> Create(CreateUserDto dto)
		{
			await _userService.CreateUserAsync(dto);
			return Ok();
		}
	}
}
```

---

## Dependencias de Capas

### 📊 Matriz de Dependencias

```
┌──────────────────┬────────┬────────┬────────┬──────┐
│ Capa             │ Core   │ App    │ Infra  │ API  │
├──────────────────┼────────┼────────┼────────┼──────┤
│ Core             │   ✓    │   ✗    │   ✗    │  ✗   │
│ Application      │   ✓    │   ✓    │   ✗    │  ✗   │
│ Infrastructure   │   ✓    │   ✓    │   ✓    │  ✗   │
│ API              │   ✗    │   ✓    │   ✓    │  ✓   │
└──────────────────┴────────┴────────┴────────┴──────┘

✓ = Puede depender
✗ = NO debe depender
```

### Detalle de Dependencias

#### 🎯 Core
- **Depende de**: NADA
- **Otros dependen de**: Application, Infrastructure, API

#### 📱 Application
- **Depende de**: 
  - ✓ `TravelSecure.Core` (para usar entidades e interfaces)
- **Otros dependen de**: Infrastructure, API

#### 🔧 Infrastructure
- **Depende de**:
  - ✓ `TravelSecure.Core` (para implementar interfaces)
  - ✓ `TravelSecure.Aplication` (para acceder a contratos)
- **Otros dependen de**: API

#### 🌐 API
- **Depende de**:
  - ✓ `TravelSecure.Aplication` (para usar servicios)
  - ✓ `TravelSecure.Infrastructure` (para DI)

---

## NuGets por Capa

### 🎯 TravelSecure.Core
```xml
<PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" Version="8.0.2" />
```

**Justificación**:
- Solo incluye abstracciones (interfaces) de DI
- Permite definir interfaces sin depender de implementaciones concretas
- Mantiene la capa limpia e independiente

---

### 📱 TravelSecure.Aplication
```xml
<PackageReference Include="FluentValidation" Version="12.1.1" />
<PackageReference Include="MediatR" Version="12.3.0" />
<PackageReference Include="Microsoft.Extensions.Http" Version="8.0.1" />
<FrameworkReference Include="Microsoft.AspNetCore.App" />
```

**Justificación**:
- **FluentValidation**: Validar DTOs de entrada de forma elegante
- **MediatR**: Implementar patrón CQRS para separar Comandos y Consultas
- **Microsoft.Extensions.Http**: Para inyección de dependencias de HttpClient
- **Microsoft.AspNetCore.App**: Framework de ASP.NET Core (necesario para algunas abstracciones)

---

### 🔧 TravelSecure.Infrastructure
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.7" />
<PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="8.0.7" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.7">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
<PackageReference Include="Microsoft.Extensions.DependencyInjection.Abstractions" Version="8.0.2" />
<ProjectReference Include="..\TravelSecure.Aplication\TravelSecure.Aplication.csproj" />
<ProjectReference Include="..\TravelSecure.Core\TravelSecure.Core.csproj" />
```

**Justificación**:
- **Microsoft.EntityFrameworkCore**: ORM para acceder a datos
- **Microsoft.EntityFrameworkCore.SqlServer**: Driver específico para SQL Server
- **Microsoft.EntityFrameworkCore.Tools**: Herramientas de línea de comandos para migrations
- **Microsoft.Extensions.DependencyInjection.Abstractions**: Para implementar patrones de DI
- Depende de **Application** y **Core** para implementar las interfaces

---

### 🌐 TravelSecure.Api
```xml
<PackageReference Include="Microsoft.AspNetCore.Authentication.JwtBearer" Version="8.0.7" />
<PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="8.0.27" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="8.0.7">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
<PackageReference Include="Swashbuckle.AspNetCore" Version="10.1.7" />
<ProjectReference Include="..\TravelSecure.Aplication\TravelSecure.Aplication.csproj" />
<ProjectReference Include="..\TravelSecure.Infrastructure\TravelSecure.Infrastructure.csproj" />
```

**Justificación**:
- **Microsoft.AspNetCore.Authentication.JwtBearer**: Autenticación con JWT tokens
- **Microsoft.AspNetCore.OpenApi**: Soporte para OpenAPI en ASP.NET Core 8
- **Microsoft.EntityFrameworkCore.Design**: Herramientas de diseño para EF (necesario en API para migrations)
- **Swashbuckle.AspNetCore**: Swagger/OpenAPI para documentar la API
- Depende de **Application** (para usar servicios) e **Infrastructure** (para configurar DI)

---

## 📝 Resumen Visual

### Flujo de Compilación (Dependencias de Proyecto)

```
Core ← Application ← Infrastructure ← API
		 ↑_______________↑
```

### Regla de Oro ✨

> **Las dependencias siempre apuntan hacia adentro. Core nunca conoce las capas externas.**

### Beneficios de Esta Estructura

| Aspecto | Beneficio |
|---------|-----------|
| **Testing** | Cada capa puede ser testeada independientemente |
| **Mantenibilidad** | Cambios en BD no afectan lógica de negocio |
| **Flexibilidad** | Cambiar de SQL Server a PostgreSQL es solo cambiar Infrastructure |
| **Reutilización** | Core y Application pueden usarse en Web, Desktop, CLI |
| **Claridad** | Cada capas tiene responsabilidades bien definidas |

---

## 🔄 Próximas Documentaciones Planeadas

- **Documentación de Core**: Entidades, Value Objects, Excepciones
- **Documentación de Application**: DTOs, Services, Validators
- **Documentación de Infrastructure**: DbContext, Repositories, Migrations
- **Documentación de API**: Controllers, Middleware, Configuración
- **Guía de Patrones**: CQRS, Repository, Dependency Injection
- **Guía de Desarrollo**: Cómo agregar nuevas funcionalidades

---

**Versión**: 1.0  
**Última actualización**: 2025  
**Autor**: Equipo de Desarrollo - TravelSecure
