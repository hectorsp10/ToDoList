# ToDoList

API REST en .NET con arquitectura hexagonal. Proyecto dockerizado y con pipeline de CI

## Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/products/docker-desktop/)

## Puesta en marcha en local

Los secretos no están en el repositorio, así que en cada equipo hay que configurarlos una vez.

1. Crea el fichero `.env` a partir de la plantilla y pon una contraseña para el usuario `sa` de SQL Server (mínimo 8 caracteres, con mayúsculas, minúsculas, números y símbolos):

   ```powershell
   Copy-Item .env.example .env
   ```

2. Guarda la connection string en User Secrets, con la **misma contraseña** que en el `.env`:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433; Database=ToDoList; User Id=sa; Password=<tu-contraseña>; TrustServerCertificate=True" --project src/ToDoList.API
   ```

3. Restaura las herramientas locales (`dotnet-ef`):

   ```powershell
   dotnet tool restore
   ```

4. Arranca SQL Server:

   ```powershell
   docker compose up -d
   ```

5. Ejecuta la API. En entorno Development las migraciones se aplican automáticamente al arrancar:

   ```powershell
   dotnet run --project src/ToDoList.API
   ```

## Tests

```powershell
dotnet test
```
