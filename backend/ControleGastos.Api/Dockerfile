# Dockerfile para a API .NET 8
# Usa multi-stage build para otimizar o tamanho da imagem final

# --- Etapa de build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ControleGastos.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app/publish

# --- Etapa de runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

# Cria diretório para o banco SQLite persistir via volume
RUN mkdir -p /app/data

ENV ASPNETCORE_URLS=http://+:5062
ENV ConnectionStrings__DefaultConnection="Data Source=/app/data/controle_gastos.db"

EXPOSE 5062
ENTRYPOINT ["dotnet", "ControleGastos.Api.dll"]
