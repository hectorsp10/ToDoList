# ToDoList

Aplicación web para gestionar tareas. Permite:

- Crear, editar y borrar tareas, con descripción, estado y fecha límite.
- Dividir una tarea en subtareas, a partir de propuestas generadas por una IA que se ejecuta en tu equipo (opcional).

El proyecto se ha desarrollado como un monolito con arquitectura hexagonal en .NET. Tiene tres partes:

| Frontend      | React, TypeScript y Vite         |
| API REST      | ASP.NET Core (.NET 10) y EF Core |
| Base de datos | SQL Server                       |

## Pasos para lanzar el proyecto en local

Requisitos: [Docker](https://www.docker.com/products/docker-desktop/) en marcha y [Node.js](https://nodejs.org/) 22.12 o superior. 
Los comandos a continuación son para PowerShell y se ejecutan desde la raíz del repositorio.

**1. Crear el fichero `.env`:**

```powershell
Copy-Item .env.example .env
```

Abrirlo y escribir una contraseña para la base de datos en `SA_PASSWORD`. Por requisitos de SQLServer, debe tener al menos 8 caracteres, con mayúsculas, minúsculas y números. Evitar los símbolos `$`, `;`, `#` y las comillas, que pueden dar problemas.

**2. Arranca la base de datos y la API:**

```powershell
docker compose up -d --build
```

La primera vez tarda unos minutos.

**3. Arranca el frontend (opcional, se puede probar la API sin él):**

```powershell
cd frontend
npm install
npm run dev
```

**4. Abre http://localhost:5173.**

La documentación interactiva de la API está en http://127.0.0.1:8080/scalar.

### Lanzar Ollama para probar las funcionalidades que implementan IA (opcional)

Usan [Ollama](https://ollama.com/), que también se ejecuta en Docker. Descarga el modelo una sola vez (ocupa unos 2,5 GB):

```powershell
docker compose --profile ai up -d
docker exec ollama ollama pull qwen3:4b-instruct
```

Sin este paso, el resto de la app funciona igual.

## Desarrollo

Para ejecutar la API fuera de Docker necesitas además el [SDK de .NET 10](https://dotnet.microsoft.com/download) y haber creado el `.env`.

**1. Guarda la conexión a la base de datos** (solo la primera vez), con la misma contraseña que en el `.env`:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost,1433;Database=ToDoList;User Id=sa;Password=<tu-contraseña>;TrustServerCertificate=True" --project src/ToDoList.API
```

**2. Arranca solo la base de datos y ejecuta la API:**

```powershell
docker compose up -d sqlserver
dotnet run --project src/ToDoList.API --launch-profile https
```

**3. Arranca el frontend** en otra terminal, igual que arriba. Al iniciarse usa la API local si está en marcha y, si no, la de Docker. Para usar otra dirección, define la variable de entorno `API_URL`.

### Tests

Docker debe estar en marcha, porque algunos tests usan un SQL Server real:

```powershell
dotnet test
```

## Estructura del código

```
frontend/                      Interfaz web
src/ToDoList.Domain/           Reglas de negocio
src/ToDoList.Application/      Casos de uso
src/ToDoList.Infrastructure/   Acceso a la base de datos y a la IA
src/ToDoList.API/              Endpoints HTTP
tests/                         Tests de cada capa
```
