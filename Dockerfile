FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copia sólo el archivo .csproj primero
COPY ["Tienda.Microservicios.Autor.Api.csproj", "."]
RUN dotnet restore "./Tienda.Microservicios.Autor.Api.csproj"

# Luego copia todo el contenido restante
COPY . .

RUN dotnet build "./Tienda.Microservicios.Autor.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
RUN dotnet publish "./Tienda.Microservicios.Autor.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Tienda.Microservicios.Autor.Api.dll"]
