# CalcadosStore — E-commerce para Distribuidora de Calçados

Solução em **ASP.NET Core MVC (.NET 8)** + **SQL Server** + **Entity Framework Core**,
organizada em **Clean Architecture** para ser fácil de manter e estender.

## Arquitetura

```
CalcadosStore.sln
src/
  CalcadosStore.Domain          -> Entidades e interfaces (sem dependências externas)
  CalcadosStore.Application     -> Regras de negócio, DTOs, serviços
  CalcadosStore.Infrastructure  -> EF Core, Identity, repositórios, gateways de pagamento/frete
  CalcadosStore.Web             -> ASP.NET Core MVC (site + área Admin)
database/
  schema-reference.sql          -> Referência do schema (não precisa rodar manualmente)
```

Regra de dependência: `Web -> Infrastructure -> Application -> Domain`. O `Domain` não
conhece EF Core, ASP.NET nem nenhuma biblioteca externa — isso é o que permite trocar
peças (ORM, gateway de pagamento, transportadora) sem reescrever o sistema inteiro.

## Funcionalidades implementadas

- **Catálogo**: listagem com busca por texto, filtros por categoria/marca/numeração/faixa
  de preço e ordenação; página de detalhe do produto com variações (tamanho/cor) e estoque.
- **Carrinho**: funciona para visitantes anônimos (cookie) e é mesclado ao carrinho do
  cliente automaticamente no login/cadastro.
- **Checkout**: endereço de entrega, cálculo de frete (stub) e pagamento (stub), com baixa
  de estoque e histórico de pedidos ("Meus Pedidos").
- **Conta do cliente**: cadastro/login via ASP.NET Core Identity.
- **Área administrativa** (`/Admin`, exige role "Admin"): dashboard, CRUD de produtos
  (com variações e imagens), categorias, marcas, e gestão de pedidos com atualização de status.
- **Institucional**: Quem Somos, Contato (com formulário salvo no banco), Política de
  Privacidade, Termos de Uso, e botão flutuante do WhatsApp em todas as páginas.

## Pontos de extensão (pensados para o futuro)

| Recurso | Interface (Domain) | Implementação atual (stub) | Onde trocar |
|---|---|---|---|
| Pagamento | `IPaymentGateway` | `FakePaymentGateway` (aprova tudo, para dev) | `Infrastructure/Payments/`, registrar em `DependencyInjection.cs` |
| Frete | `IShippingCalculator` | `FlatRateShippingCalculator` (taxa fixa) | `Infrastructure/Shipping/`, registrar em `DependencyInjection.cs` |

Para integrar Mercado Pago, PagSeguro, Stripe, Pix real, Correios ou Melhor Envio, basta
criar uma nova classe implementando a interface correspondente e trocar uma linha em
`CalcadosStore.Infrastructure/DependencyInjection.cs`. Nenhuma controller, view ou service
precisa mudar.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, ou instância completa)

## Como rodar localmente

1. Restaurar pacotes e compilar:
   ```bash
   dotnet restore
   dotnet build
   ```

2. Ajustar a connection string em `src/CalcadosStore.Web/appsettings.Development.json`
   (o padrão usa LocalDB, que já vem com o Visual Studio no Windows).

3. Criar a primeira migration e o banco de dados:
   ```bash
   cd src/CalcadosStore.Web
   dotnet tool install --global dotnet-ef   # se ainda não tiver
   dotnet ef migrations add InitialCreate --project ../CalcadosStore.Infrastructure --startup-project .
   dotnet ef database update --project ../CalcadosStore.Infrastructure --startup-project .
   ```
   *(O projeto ainda não contém a pasta `Migrations/` porque ela precisa ser gerada com o
   SDK instalado na sua máquina — não foi possível gerá-la neste ambiente sem acesso à
   internet/SDK completo. O comando acima resolve isso em segundos.)*

4. Rodar o site:
   ```bash
   dotnet run --project src/CalcadosStore.Web
   ```

5. Acessar `https://localhost:5001` (ou a porta exibida no terminal).

### Login administrativo padrão

Criado automaticamente na primeira execução (`Seed/DbInitializer.cs`):

- **E-mail:** `admin@calcadosstore.com.br`
- **Senha:** `Admin@123`

> ⚠️ Troque essa senha imediatamente em produção.

## Configurações da loja

Em `appsettings.json`, a seção `StoreSettings` controla o nome da loja, número de
WhatsApp e e-mail de suporte exibidos no site — não é necessário mexer no código para
alterar esses dados.

## Próximos passos sugeridos

- Trocar `FakePaymentGateway`/`FlatRateShippingCalculator` pelas integrações reais.
- Adicionar upload de imagens (hoje as imagens são cadastradas por URL) — pode usar Azure
  Blob Storage ou disco local com `IFormFile`.
- Adicionar testes automatizados (xUnit) para os services da camada Application, que já
  estão isolados de EF Core e fáceis de testar com mocks de `IUnitOfWork`.
- Configurar HTTPS/domínio e variáveis de ambiente de produção (a connection string de
  produção não deve ficar no `appsettings.json` — use variáveis de ambiente ou Azure
  Key Vault/User Secrets).
