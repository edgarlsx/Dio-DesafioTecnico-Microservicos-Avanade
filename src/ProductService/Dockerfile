FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copiar arquivos de projeto
COPY ["src/ProductService/ProductService.csproj", "ProductService/"]
COPY ["src/Shared/", "Shared/"]

# Restaurar dependências
RUN dotnet restore "ProductService/ProductService.csproj"

# Copiar código fonte
COPY src/ProductService/ ProductService/

# Build da aplicação
WORKDIR "/src/ProductService"
RUN dotnet build "ProductService.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "ProductService.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductService.dll"]