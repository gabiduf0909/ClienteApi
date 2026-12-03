# ClientesApi — CRUD de clientes con .NET 9 y PostgreSQL

## Requisitos
- .NET SDK 9
- PostgreSQL
- dotnet-ef 9: `dotnet tool install --global dotnet-ef --version 9.*`

## Pasos
1. Edita `appsettings.json` y pon tu usuario y contraseña de PostgreSQL.
2. Desde la carpeta del proyecto:

```bash
dotnet restore
dotnet ef migrations add Inicial
dotnet ef database update
dotnet run
```

3. La API queda en http://localhost:5050. Prueba los endpoints con `ClientesApi.http`
   (extensión REST Client en VS Code) o con Postman.

## Endpoints
| Método | Ruta | Acción |
|---|---|---|
| GET | /api/clientes | Listar |
| GET | /api/clientes/{id} | Obtener uno |
| POST | /api/clientes | Crear |
| PUT | /api/clientes/{id} | Actualizar |
| DELETE | /api/clientes/{id} | Eliminar |


## Carpetas
- **Models**: la tabla `clientes`
- **DTOs**: lo que entra y sale de la API
- **Data**: conexión a PostgreSQL (AppDbContext)
- **Repositories**: consultas a la base de datos
- **Services**: lógica de negocio y conversión Model ↔ DTO
- **Controllers**: endpoints HTTP
