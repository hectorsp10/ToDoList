# Build stage: SDK completo
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY src/ToDoList.Domain/ToDoList.Domain.csproj src/ToDoList.Domain/
COPY src/ToDoList.Application/ToDoList.Application.csproj src/ToDoList.Application/
COPY src/ToDoList.Infrastructure/ToDoList.Infrastructure.csproj src/ToDoList.Infrastructure/
COPY src/ToDoList.API/ToDoList.API.csproj src/ToDoList.API/
RUN dotnet restore src/ToDoList.API/ToDoList.API.csproj

COPY src/ src/
RUN dotnet publish src/ToDoList.API/ToDoList.API.csproj -c Release -o /app/publish --no-restore

# Final stage: solo el runtime de ASP.NET para que la imagen final sea más ligera
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ToDoList.API.dll"]