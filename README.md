# 🎭 TheatricalPlayers.Api

API REST para cálculo de faturas (statements) de uma companhia de teatro, com suporte a múltiplos **gêneros de peça** e múltiplos **formatos de saída** (texto e XML), projetada para crescer sem exigir alterações em código já existente.

Este projeto nasceu de um kata de refatoração clássico: partindo de uma lógica de cálculo baseada em `if/switch` por gênero, o objetivo foi reestruturar o design para acomodar um novo gênero (**Historical**) e um novo formato de saída (**XML**), mantendo o comportamento observável idêntico ao original — validado por testes de aprovação (*approval tests*).
Adicionado Banco SQLite, adicionado tambem busca por Peças que retorna todas as peças, e cadastro de novas peças.

---

## ✨ Funcionalidades

- Cálculo de valor e créditos por apresentação, considerando o gênero da peça (**Tragedy**, **Comedy**, **Historical**)
- Geração de extrato em **texto** ou **XML**
- API REST documentada via **Swagger/OpenAPI**
- Tratamento de erros centralizado (peça não encontrada, validação de payload)
- Design pronto para novos gêneros e novos formatos sem alterar classes existentes (princípio Open/Closed)

---

## 🏗️ Arquitetura

O projeto segue uma arquitetura em camadas (**Clean/Onion Architecture**), com a regra de negócio isolada de detalhes de infraestrutura e apresentação:

```
TheatricalPlayers.Api              → Controllers, Swagger, tratamento de exceções (camada de exposição)
TheatricalPlayers.Application      → Orquestração de casos de uso, DTOs, interfaces (contratos)
TheatricalPlayers.Infrastructure   → Implementações concretas (builders, repositório, injeção de dependência)
TheatricalPlayers.Domain           → Regras de negócio puras (entidades, cálculos, enums) — sem dependências externas
TheatricalPlayers.Tests            → Testes unitários e de aprovação (xUnit, Moq, FluentAssertions)
```

A direção de dependência aponta sempre para dentro: `Api → Infrastructure/Application → Domain`. O `Domain` não conhece nada das camadas externas.

### Fluxo de uma requisição

```
Controller → StatementService → PerformanceCalculatorFactory → IPerformanceCalculator (Tragedy/Comedy/Historical)
                              → StatementBuilderFactory       → IStatementBuilder (Text/Xml)
```

---

## 🎯 Decisões de design

### 1. Cálculo por gênero — Strategy + Factory (sem `switch`)

Em vez de um `switch(playType)` espalhado pela lógica de negócio, cada gênero tem sua própria implementação de `IPerformanceCalculator`:

- `PerformanceCalculator` (classe abstrata) concentra a regra comum a todos os gêneros (ex: `CalculateBaseAmount`, que limita as linhas da peça entre 1000 e 4000)
- `TragedyCalculator`, `ComedyCalculator` e `HistoricalCalculator` implementam apenas a fórmula específica de cada gênero
- `HistoricalCalculator` é a soma do valor de Tragedy + Comedy, refletindo a regra de negócio: uma peça histórica combina elementos dramáticos e cômicos
- `PerformanceCalculatorFactory` resolve a implementação correta em runtime, montando um dicionário a partir de todas as implementações de `IPerformanceCalculator` registradas via DI — **sem nenhum `if`/`switch`**

**Para adicionar um gênero novo no futuro:**
1. Criar uma classe implementando `IPerformanceCalculator`
2. Registrar uma linha em `TheatricalPlayers.Infrastructure/Extensions/DependencyInjection.cs`:
   ```csharp
   services.AddScoped<IPerformanceCalculator, NovoGeneroCalculator>();
   ```

Nenhuma classe existente precisa ser modificada.

### 2. Formato de saída — mesmo padrão, aplicado ao extrato

O mesmo raciocínio se aplica à geração do extrato:

- `IStatementBuilder` define o contrato (`Start`, `AddPerformance`, `Finish`, `Build`)
- `TextStatementBuilder` e `XmlStatementBuilder` implementam cada formato
- `StatementBuilderFactory` resolve o builder correto a partir do enum `StatementFormat`, também via dicionário construído por DI

**Para adicionar um formato novo (ex: JSON):** basta criar uma classe implementando `IStatementBuilder` e registrá-la no `DependencyInjection.cs` — mesma mecânica do item anterior.

### 3. Orquestração única

`StatementService` centraliza a lógica de geração em um único método (`GenerateAsync(request, format)`), reutilizado tanto para texto quanto para XML, evitando duplicação de lógica de orquestração.

---

## 🛠️ Tecnologias

| Tecnologia | Uso |
|---|---|
| .NET 10 / ASP.NET Core | Plataforma da API |
| Swashbuckle.AspNetCore | Geração de documentação Swagger/OpenAPI |
| xUnit | Framework de testes |
| Moq | Mocks para isolar dependências nos testes de serviço |
| FluentAssertions | Asserções mais legíveis nos testes |
| Approval Testing | Comparação da saída completa (texto/XML) contra arquivos de referência, garantindo que a refatoração não alterou o comportamento observável |

---

## 🚀 Como executar

### Pré-requisitos
- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Rodando a API

```bash
cd TheatricalPlayers.Api
dotnet run
```

A aplicação abre automaticamente no Swagger UI (`/swagger`). Por padrão:
- HTTP: `http://localhost:5069`
- HTTPS: `https://localhost:7130`

### Rodando os testes

```bash
dotnet test
```

---

## 📡 Endpoints

### `POST /api/statement/text`
Gera o extrato em texto.

### `POST /api/statement/xml`
Gera o extrato em XML.

**Exemplo de payload** (peças disponíveis no repositório em memória: `hamlet`, `as-like`, `othello`, `henry-v`, `king-john`, `richard-iii`):

```json
{
  "customer": "BigCo",
  "performances": [
    { "playId": "hamlet", "audience": 55 },
    { "playId": "as-like", "audience": 35 },
    { "playId": "othello", "audience": 40 },
    { "playId": "henry-v", "audience": 20 },
    { "playId": "king-john", "audience": 39 }
  ]
}
```

**Resposta (`/text`):**
```
Statement for BigCo
  Hamlet: $650.00 (55 seats)
  As You Like It: $547.00 (35 seats)
  Othello: $456.00 (40 seats)
  Henry V: $705.40 (20 seats)
  King John: $931.60 (39 seats)
Amount owed is $3,290.00
You earned 56 credits
```

**Códigos de resposta:** `200 OK`, `400 Bad Request` (payload inválido), `404 Not Found` (peça inexistente), `500 Internal Server Error`.

---

## 🧪 Estratégia de testes

- **Testes unitários por calculadora**, incluindo cenários de borda relevantes para a regra de negócio (plateia exatamente em 20/21/30/31, linhas abaixo de 1000 e acima de 4000)
- **Testes de factory**, garantindo que cada gênero de peça (Tragedy, Comedy, Historical) resolve para a implementação correta de IPerformanceCalculator e que cada formato de saída (Text, Xml) resolve para a implementação correta de IStatementBuilder, validando que a resolução via dicionário nas factories funciona sem depender de if/switch
- **Testes de aprovação** (`TheatricalPlayers.Tests/Approval`), comparando a saída completa do `StatementService` contra arquivos de referência (`expected.txt`, `expected.xml`, `legacy.txt`) — a forma mais confiável de garantir que uma refatoração não alterou o comportamento esperado pelo cliente

---

## 📂 Estrutura de pastas

```
TheatricalPlayers.Api/
├── Controllers/StatementController.cs
├── Middlewares/ExceptionMiddleware.cs
├── Models/ApiError.cs
└── Program.cs

TheatricalPlayers.Application/
├── DTOs/ (InvoiceRequest, PerformanceRequest, StatementResponse)
├── Enums/StatementFormat.cs
├── Interfaces/ (IStatementService, IStatementBuilder, IStatementBuilderFactory, IPlayRepository)
└── Services/StatementService.cs

TheatricalPlayers.Domain/
├── Calculators/ (PerformanceCalculator, TragedyCalculator, ComedyCalculator, HistoricalCalculator)
├── Entities/ (Play, Performance, Invoice)
├── Enums/PlayType.cs
├── Exceptions/PlayNotFoundException.cs
├── Factories/PerformanceCalculatorFactory.cs
└── Interfaces/ (IPerformanceCalculator, IPerformanceCalculatorFactory)

TheatricalPlayers.Infrastructure/
├── Builders/ (TextStatementBuilder, XmlStatementBuilder)
├── Extensions/DependencyInjection.cs
├── Factories/StatementBuilderFactory.cs
└── Repositories/InMemoryPlayRepository.cs

TheatricalPlayers.Tests/
├── Approval/ (expected.txt, expected.xml, legacy.txt)
├── Application/Services/StatementServiceTests.cs
├── Domain/Calculators/*Tests.cs
├── Domain/Factories/*Tests.cs
└── Infrastructure/Builders/XmlStatementBuilderTests.cs
```

---

## Video Explicando um pouco sobre a API
https://drive.google.com/file/d/1AykaEWhSNAtx23awKEwnWvoFLktcgWPi/view?usp=drive_link

## 🔮 Possíveis evoluções futuras

- Unificar `IStatementService` em um único método genérico exposto na interface (`GenerateAsync(request, format)`), já usado internamente
- Adicionar novos formatos de saída (JSON, PDF) reaproveitando o mesmo padrão `IStatementBuilder`
- Adicionar autenticação/autorização à API
