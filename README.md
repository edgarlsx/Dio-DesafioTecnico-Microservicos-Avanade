# Microserviços E-commerce - Desafio Técnico Avanade

Este projeto implementa uma arquitetura de microserviços para um sistema de e-commerce usando .NET 8, Entity Framework Core, SQL Server e Docker.

## Arquitetura

O sistema é composto por:

- **API Gateway**: Ponto de entrada único que roteia requisições para os microserviços
- **Product Service**: Microserviço responsável pelo gerenciamento de produtos
- **Sales Service**: Microserviço responsável pelo gerenciamento de vendas
- **SQL Server**: Banco de dados compartilhado

## Tecnologias Utilizadas

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Docker & Docker Compose
- Ocelot (API Gateway)
- Swagger/OpenAPI

## Estrutura do Projeto

```
src/
├── ApiGateway/           # API Gateway com Ocelot
├── ProductService/       # Microserviço de Produtos
├── SalesService/         # Microserviço de Vendas
└── Shared/              # Modelos compartilhados
```

## Funcionalidades

### Product Service
- CRUD completo de produtos
- Busca por nome
- Filtro por categoria
- Gerenciamento de estoque
- Verificação de disponibilidade

### Sales Service
- CRUD de vendas
- Gerenciamento de itens de venda
- Atualização de status de vendas
- Cancelamento de vendas (com reversão de estoque)
- Consulta por cliente e período
- Cálculo de totais de vendas

### API Gateway
- Roteamento para microserviços
- Configuração CORS
- Agregação de documentação Swagger

## Como Executar

### Pré-requisitos
- Docker Desktop
- .NET 8 SDK (para desenvolvimento local)

### Usando Docker Compose

1. Clone o repositório
2. Navegue até a raiz do projeto
3. Execute o comando:

```bash
docker-compose up --build
```

### Acessos

- **API Gateway**: http://localhost:8080
- **Product Service**: http://localhost:8081
- **Sales Service**: http://localhost:8082
- **SQL Server**: localhost:1433 (sa/YourStrong@Passw0rd)

### Documentação da API

- **Swagger Products**: http://localhost:8080/swagger/products/index.html
- **Swagger Sales**: http://localhost:8080/swagger/sales/index.html

## Endpoints Principais

### Produtos (via API Gateway)
- `GET /api/products` - Listar todos os produtos
- `GET /api/products/{id}` - Obter produto por ID
- `POST /api/products` - Criar novo produto
- `PUT /api/products/{id}` - Atualizar produto
- `DELETE /api/products/{id}` - Excluir produto
- `GET /api/products/search?name={name}` - Buscar por nome
- `GET /api/products/category/{category}` - Filtrar por categoria
- `PUT /api/products/{id}/stock` - Atualizar estoque

### Vendas (via API Gateway)
- `GET /api/sales` - Listar todas as vendas
- `GET /api/sales/{id}` - Obter venda por ID
- `POST /api/sales` - Criar nova venda
- `PUT /api/sales/{id}/status` - Atualizar status da venda
- `DELETE /api/sales/{id}` - Cancelar venda
- `GET /api/sales/customer/{email}` - Vendas por cliente
- `GET /api/sales/total` - Total de vendas

## Desenvolvimento Local

### Executar individualmente

1. **SQL Server** (via Docker):
```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Passw0rd" -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
```

2. **Product Service**:
```bash
cd src/ProductService
dotnet run
```

3. **Sales Service**:
```bash
cd src/SalesService/SalesService
dotnet run
```

4. **API Gateway**:
```bash
cd src/ApiGateway
dotnet run
```

## Configuração de Banco de Dados

O Entity Framework Core está configurado para criar automaticamente as bases de dados e aplicar as migrações na inicialização dos serviços.

### Bases de Dados:
- `ProductServiceDB` - Produtos
- `SalesServiceDB` - Vendas

## Comunicação entre Microserviços

O Sales Service comunica-se com o Product Service via HTTP para:
- Verificar informações de produtos
- Validar disponibilidade de estoque
- Atualizar quantidades em estoque

## Monitoramento e Logs

Os serviços incluem logging estruturado e health checks configurados no Docker Compose.
