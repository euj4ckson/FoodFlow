# FoodFlow Manager

FoodFlow Manager e uma base SaaS web para lanchonetes, hamburguerias, padarias, cafeterias e pequenos restaurantes. O sistema e multiempresa: toda operacao relevante usa `CompanyId` para isolar dados de empresas diferentes.

## Objetivo

Fornecer uma base profissional para gestao de pedidos, cozinha, cardapio, estoque, pagamentos, dashboard e integracoes de marketplace. O projeto foi pensado para portfolio e evolucao incremental, mantendo backend em camadas e frontend React responsivo.

## Tecnologias

- Backend: .NET 8 Web API, Entity Framework Core, SQL Server, JWT Bearer, Swagger/OpenAPI, FluentValidation, SignalR, BackgroundService, HttpClientFactory e Serilog.
- Frontend: React, TypeScript, Vite, React Router, Axios e SignalR client.
- Banco: SQL Server com EF Core Migrations e seed inicial.
- Testes: xUnit com SQLite em memoria.

## Arquitetura

- `FoodFlow.Api`: controllers, middlewares, Swagger, autenticacao/autorizacao JWT, SignalR hubs e pipeline HTTP.
- `FoodFlow.Application`: DTOs, validators, services/use cases, regras de aplicacao e contratos.
- `FoodFlow.Domain`: entidades, enums, interfaces e regras centrais de dominio, como transicao de status.
- `FoodFlow.Infrastructure`: `DbContext`, configuracoes EF Core, migrations, repositorios e seed.
- `FoodFlow.Integrations`: integracao fake de marketplace/iFood e worker de sincronizacao.
- `FoodFlow.Tests`: testes unitarios dos fluxos principais.
- `FoodFlow.Web`: SPA React responsiva para operacao do sistema.

## Modulos

- Autenticacao e empresa: cadastro de empresa, login, usuario atual e edicao da empresa corrente.
- Usuarios: cadastro e manutencao de usuarios por perfil.
- Catalogo: categorias, produtos e adicionais.
- Clientes: cadastro basico e enderecos.
- Pedidos: criacao, status, cancelamento e pagamentos.
- Cozinha: fila em tempo real por SignalR.
- Estoque: itens, movimentacoes e alerta de estoque baixo.
- Dashboard: resumo, vendas por periodo, status de pedidos, top produtos e formas de pagamento.
- Integracoes: geracao e sincronizacao de pedidos fake de marketplace.

## Autenticacao e autorizacao

A API usa JWT Bearer com issuer, audience, chave simetrica e expiracao configurados em `FoodFlow.Api/appsettings.json`.

O token inclui:

- `NameIdentifier`: id do usuario.
- `Role`: perfil do usuario.
- `company_id`: empresa ativa do usuario.

As rotas protegidas exigem usuario autenticado e `company_id`. Policies por perfil controlam acoes sensiveis:

- `Admin`: acesso administrativo completo.
- `Manager`: gestao operacional, catalogo, estoque e integracoes.
- `Cashier`: pedidos, clientes e dashboard.
- `Kitchen`: fila da cozinha e leitura operacional de catalogo/estoque.
- `Delivery`: leitura de pedidos para fluxo de entrega.

Erros de autenticacao, autorizacao, validacao e regras de negocio retornam `application/problem+json` com `traceId` e `errorCode`.

## Como rodar o backend

```bash
dotnet restore
dotnet run --project FoodFlow.Api
```

Swagger:

```text
http://localhost:5086/swagger
```

No Swagger, use o botao `Authorize` e informe:

```text
Bearer <token>
```

## Como rodar o frontend

```bash
cd FoodFlow.Web
npm install
npm run dev
```

Frontend:

```text
http://localhost:5173
```

Para apontar para outra API:

```bash
VITE_API_URL=http://localhost:5086 npm run dev
```

## Banco e migrations

Connection string padrao:

```json
"DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=FoodFlowManager;Trusted_Connection=True;TrustServerCertificate=True"
```

Aplicar migrations:

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update --project FoodFlow.Infrastructure/FoodFlow.Infrastructure.csproj --startup-project FoodFlow.Api/FoodFlow.Api.csproj
```

Em desenvolvimento, a API tenta aplicar migrations e executar o seed no startup. Se o SQL Server nao estiver disponivel, a falha e registrada em log e a API ainda pode subir para uso do Swagger.

## Usuario demo

```text
E-mail: admin@foodflow.local
Senha: Admin@123
```

Seed inicial:

- Empresa demo.
- Usuario admin demo.
- Categorias, produtos, adicionais e itens de estoque demo.

## Fluxo de pedidos

1. Criacao valida empresa ativa, cliente opcional, produtos da empresa e disponibilidade.
2. O subtotal considera produtos e adicionais.
3. Desconto e taxa de entrega compoem o total final.
4. O pedido recebe numero amigavel e historico inicial `Received`.
5. Ao aceitar (`Received -> Accepted`), o sistema baixa ingredientes do estoque e cria `StockMovement` do tipo `Out`.
6. Se o estoque for insuficiente, a transicao para `Accepted` e bloqueada.
7. Transicoes invalidas de status sao bloqueadas.
8. Pagamentos parciais sao aceitos; quando o valor pago cobre o total, `PaymentStatus` vira `Paid`.
9. Pedidos cancelados nao aceitam novos pagamentos.

Transicoes permitidas:

```text
Received -> Accepted
Accepted -> InPreparation
InPreparation -> Ready
Ready -> OutForDelivery
OutForDelivery -> Delivered
Received -> Cancelled
Accepted -> Cancelled
```

## Cozinha em tempo real

A cozinha usa o hub SignalR `OrderHub` em:

```text
/hubs/orders
```

O hub exige JWT e adiciona cada conexao ao grupo da empresa (`company:{companyId}`), mantendo isolamento multiempresa tambem nos eventos em tempo real.

Eventos emitidos:

- `OrderCreated`
- `OrderStatusChanged`
- `PaymentUpdated`
- `KitchenOrderUpdated`

## Integracao fake marketplace/iFood

O projeto nao implementa uma integracao real com iFood nesta etapa. A arquitetura esta preparada para isso por meio de `IMarketplaceIntegrationService`.

Fluxo fake:

1. Gerar pedido fake pela tela de integracoes ou endpoint.
2. Buscar eventos fake pendentes.
3. Buscar detalhes do pedido externo.
4. Converter para pedido interno.
5. Registrar `MarketplaceOrder`.
6. Registrar `IntegrationEvent`.
7. Registrar `IntegrationLog`.
8. Confirmar evento fake.
9. Notificar telas via SignalR.

O `MarketplaceOrderSyncWorker` executa sincronizacao periodica em background.

## Testes

Executar:

```bash
dotnet test FoodFlow.sln
```

Cobertura atual dos fluxos principais:

- Calculo total do pedido.
- Transicao de status valida/invalida.
- Baixa automatica de estoque ao aceitar pedido.
- Pagamento parcial e total.
- Isolamento por `CompanyId` em leitura, criacao e alteracao de pedido.

## Proximos passos

- Criar testes de integracao HTTP com `WebApplicationFactory`.
- Adicionar refresh token e expiracao curta de access token.
- Implementar paginacao e filtros nas listas principais.
- Adicionar auditoria detalhada por usuario.
- Criar integracao real com marketplace/iFood em adapter separado.
- Adicionar health checks para SQL Server e worker de integracao.
- Preparar deploy containerizado com variaveis de ambiente e secret store.
