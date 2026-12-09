# Build da API ASP.NET Core com .NET 9
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copia o projeto primeiro para aproveitar o cache do restore
COPY ["AssistenciaTecnica.Api/AssistenciaApi.csproj", "AssistenciaTecnica.Api/"]
RUN dotnet restore "AssistenciaTecnica.Api/AssistenciaApi.csproj"

# Copia o restante do código e publica a aplicação
COPY . .
WORKDIR /src/AssistenciaTecnica.Api
RUN dotnet publish "AssistenciaApi.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Imagem final mais leve, somente com o runtime do ASP.NET Core
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# O Render define PORT (normalmente 10000); usa 10000 como fallback local
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "dotnet AssistenciaApi.dll --urls http://0.0.0.0:${PORT:-10000}"]
