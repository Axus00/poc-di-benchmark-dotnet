# Poc

POC en .NET 9 con arquitectura por capas (Api, Application, Domain, Infrastructure) para exponer operaciones de usuarios y comparar el costo de registro/resolución de dependencias.

## Estructura del proyecto

```text
Poc.sln
src/
  Poc.Api/              # Entrada HTTP, Program, controllers, benchmark
  Poc.Application/      # Casos de uso, DTOs, validaciones, contratos
  Poc.Domain/           # Entidades y resultado de dominio
  Poc.Infrastructure/   # Repositorios y semilla de datos (Bogus)
Makefile                # Comandos utilitarios
```

## Requisitos

- .NET SDK 9 (`dotnet --version`)

## Ejecutar la API

Desde la raíz:

```bash
dotnet restore Poc.sln
dotnet run --project src/Poc.Api/Poc.Api.csproj
```

También puedes usar:

```bash
make restore
make run
```

Con la API arriba, Swagger queda disponible en `/swagger` en entorno `Development`.

## Endpoints principales

- `GET /api/v1/users`
- `GET /api/v1/users/{id}`
- `POST /api/v1/users`

## Registro de dependencias: Scrutor vs DI manual

Actualmente el proyecto está configurado con **Scrutor** (`services.Scan(...)`) en:

- `src/Poc.Application/Injection.cs`
- `src/Poc.Infrastructure/Injection.cs`

### Opción A: Scrutor (estado actual)

No requiere cambios, solo compilar/ejecutar normalmente.

### Opción B: DI manual

Para probar DI manual, reemplaza temporalmente los `Scan(...)` por registros explícitos.

#### `src/Poc.Application/Injection.cs`

```csharp
services.AddScoped<IRegexPatterns, RegexPatterns>();
services.AddScoped<IValidator<UserDto>, UserDtoValidator>();
services.AddScoped<IUserService, UserService>();
```

#### `src/Poc.Infrastructure/Injection.cs`

```csharp
services.AddSingleton<IUserSeedService, UserSeedService>();
services.AddScoped<IUserRepository, UserRepository>();
```

Sugerencia: usa dos ramas para comparar sin perder cambios:

1. `codex/di-scrutor`
2. `codex/di-manual`

## Benchmark: cómo ejecutarlo

El benchmark está en `src/Poc.Api/Benchmarks.cs` y se activa con `--benchmark` desde `Program.cs`.

Ejecuta desde la raíz:

```bash
dotnet run -c Release --project src/Poc.Api/Poc.Api.csproj -- --benchmark --filter "*Benchmarks*"
```

Resultados generados en:

- `src/Poc.Api/BenchmarkDotNet.Artifacts/results/Poc.Api.Benchmarks-report-github.md`
- `src/Poc.Api/BenchmarkDotNet.Artifacts/results/Poc.Api.Benchmarks-report.csv`

## Cómo determinar qué enfoque conviene más

Para comparar DI manual vs Scrutor:

1. Ejecuta el benchmark con Scrutor.
2. Cambia a DI manual (registros explícitos).
3. Ejecuta el mismo benchmark nuevamente.
4. Compara métricas en ambos reportes:
   - `BuildContainer`
   - `ResolveUserService`
   - `ResolveAndExecuteUserService`
   - `Allocated` (memoria)

Si la diferencia es mínima en tu escenario, prioriza mantenibilidad. Si hay diferencia relevante en `BuildContainer` o memoria para tu carga real, elige el enfoque con mejor costo/beneficio.

## Resultado de referencia (ejecución previa en este repo)

Archivo: `src/Poc.Api/BenchmarkDotNet.Artifacts/results/Poc.Api.Benchmarks-report-github.md`

- `BuildContainer`: `9,495.17 ns`, `24,505 B`
- `ResolveUserService`: `82.69 ns`, `360 B`
- `ResolveAndExecuteUserService`: `201.54 ns`, `1,128 B`

Estos números son solo una referencia local; vuelve a correrlos en tu máquina y en ambos enfoques de DI antes de decidir.
