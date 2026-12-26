# Store Services App

Aplicación de microservicios para la gestión de una tienda de libros, desarrollada con .NET 10 y desplegable con Docker Compose.

## Arquitectura

Cada servicio tiene su propia base de datos y separa lecturas y escrituras (CQRS) con MediatR:

| Servicio | Descripción | Base de datos | Puerto |
|---|---|---|---|
| **Author API** | Gestión de autores | PostgreSQL 17.5 | 6104 |
| **Book API** | Catálogo de libros | SQL Server 2022 | 6105 |
| **ShoppingCart API** | Carrito de compras | MariaDB 11 | 6106 |
| **Gateway** | API Gateway con Ocelot | - | 6107 |

ShoppingCart API consulta a Book API los datos de los libros del carrito.

## Tecnologías

- .NET 10 (ASP.NET Core con controladores)
- Entity Framework Core 10
- MediatR 15
- FluentValidation
- Ocelot (API Gateway)
- xUnit v3 + Moq
- Docker / Docker Compose

ShoppingCart usa `Microting.EntityFrameworkCore.MySql`, continuación de Pomelo para EF Core 10, porque el proveedor de Oracle (`MySql.EntityFrameworkCore`) no puede aplicar migraciones en MariaDB.

MediatR funciona sin clave en desarrollo y pruebas, pero necesita una licencia para usarse en producción.

## Estructura del proyecto

```
store-services-app/
├── src/
│   ├── StoreServices.Api.Author/          # Microservicio de autores
│   ├── StoreServices.Api.Book/            # Microservicio de libros
│   ├── StoreServices.Api.ShoppingCart/    # Microservicio de carrito
│   ├── StoreServices.Api.Gateway/         # API Gateway (rutas en ocelot.json)
│   └── StoreServices.Shared/              # Validación, errores y migraciones, comunes a las tres APIs
├── test/                                  # Un proyecto de tests por servicio
└── .deploy/                               # Docker Compose y configuración
```

Las tres APIs siguen la misma organización:

```
StoreServices.Api.ShoppingCart/
├── Application/Features/ShoppingCarts/
│   ├── Commands/CreateCart/               # Petición, validador y handler
│   ├── Queries/GetCart/                   # Consulta y handler
│   ├── Dtos/
│   └── Interfaces/                        # Contratos de servicios externos
├── Controllers/                           # Endpoints HTTP
├── Models/                                # Entidades
├── Persistence/                           # DbContext y migraciones
└── RemoteServices/                        # Cliente HTTP de Book API
```

## Requisitos

- [SDK de .NET 10](https://dotnet.microsoft.com/download)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)

## Inicio rápido

### Con Docker Compose

Crea el fichero de configuración y escribe en él la contraseña de las bases de datos:

```bash
cp .deploy/.env.example .deploy/.env
```

Levanta los cuatro servicios y las tres bases de datos:

```bash
docker compose -f .deploy/docker-compose.yml -f .deploy/docker-compose.override.yml up -d --build
```

Los volúmenes conservan la contraseña con la que se crearon. Para cambiarla hay que eliminarlos con `down -v`, que **borra los datos**.

### Desarrollo local

Levanta solo las bases de datos:

```bash
docker compose -f .deploy/docker-compose.yml -f .deploy/docker-compose.override.yml up -d postgres-store-services-app sqlserver-store-services-app mariadb-store-services-app
```

Guarda las cadenas de conexión fuera del repositorio, con la contraseña de `.deploy/.env`:

```bash
dotnet user-secrets set "ConnectionStrings:DatabaseConnection" "Host=localhost;Port=5433;Database=storeauthorbooks;Username=postgres;Password=TU_PASSWORD" --project src/StoreServices.Api.Author
dotnet user-secrets set "ConnectionStrings:DatabaseConnection" "Server=localhost,1433;Initial Catalog=storebooks;User Id=sa;Password=TU_PASSWORD;TrustServerCertificate=true" --project src/StoreServices.Api.Book
dotnet user-secrets set "ConnectionStrings:DatabaseConnection" "Server=localhost;Port=3307;Database=shoppingcart;User=root;Password=TU_PASSWORD" --project src/StoreServices.Api.ShoppingCart
```

Después arranca cada servicio con `dotnet run --project src/<servicio>`.

## Base de datos

En desarrollo, cada API aplica sus migraciones al arrancar. Si la base no responde tras varios intentos, la API no se inicia.

Para crear una migración después de cambiar un modelo:

```bash
dotnet ef migrations add NombreDelCambio --project src/StoreServices.Api.Author -o Persistence/Migrations
```

Las bases creadas con versiones anteriores, sin migraciones, hay que borrarlas y volver a crearlas.

## Endpoints

Crear un elemento devuelve `201` con su `id`. Los datos no válidos devuelven `400` con el detalle por campo y los elementos que no existen, `404`.

### Author API (puerto 6104)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/Author` | Listar autores |
| GET | `/api/Author/{id}` | Obtener un autor por GUID |
| POST | `/api/Author` | Crear un autor |

### Book API (puerto 6105)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/BookMaterial` | Listar libros |
| GET | `/api/BookMaterial/{id}` | Obtener un libro por ID |
| POST | `/api/BookMaterial` | Crear un libro |

### ShoppingCart API (puerto 6106)

| Método | Ruta | Descripción |
|---|---|---|
| GET | `/api/ShoppingCart/{id}` | Obtener un carrito por ID |
| POST | `/api/ShoppingCart` | Crear un carrito |

Si un libro del carrito ya no existe o Book API no responde, aparece con `isAvailable: false` y solo con su id.

### Gateway (puerto 6107)

| Ruta | Redirige a | Métodos |
|---|---|---|
| `/Author` | Author API | `GET`, `POST` |
| `/Author/{id}` | Author API | `GET` |
| `/Book` | Book API | `GET`, `POST` |
| `/Book/{id}` | Book API | `GET` |
| `/ShoppingCart` | ShoppingCart API | `POST` |
| `/ShoppingCart/{id}` | ShoppingCart API | `GET` |

Las direcciones de cada servicio se configuran en `Services` (`appsettings.json` o variables de entorno `Services__Authors`, `Services__Books` y `Services__ShoppingCarts`).

Ningún servicio tiene autenticación: el proyecto está pensado para desarrollo y aprendizaje.

## Tests

Los tests arrancan cada API completa y la llaman por HTTP; solo sustituyen la base de datos por una en memoria y las llamadas a otros servicios. No necesitan Docker.

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar los tests de un proyecto concreto
dotnet test test/StoreServices.Api.Book.Tests
```

## Docker

```bash
# Ver los registros
docker compose -f .deploy/docker-compose.yml -f .deploy/docker-compose.override.yml logs -f

# Parar los servicios
docker compose -f .deploy/docker-compose.yml -f .deploy/docker-compose.override.yml down
```

SQL Server solo se publica para amd64. En un Mac con Apple Silicon, Docker Desktop lo ejecuta emulado y tarda más en arrancar.
