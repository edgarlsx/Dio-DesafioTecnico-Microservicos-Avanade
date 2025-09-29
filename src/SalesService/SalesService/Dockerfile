FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos de projeto
COPY ["src/SalesService/SalesService/SalesService.csproj", "SalesService/"]
COPY ["src/Shared/", "Shared/"]

# Restaurar dependências
RUN dotnet restore "SalesService/SalesService.csproj"

# Copiar código fonte
COPY src/SalesService/SalesService/ SalesService/

# Build da aplicação
WORKDIR "/src/SalesService"
RUN dotnet build "SalesService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "SalesService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "SalesService.dll"]