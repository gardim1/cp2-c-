# Banco Digital — API

Projeto Banco — API construída em .NET 8 / ASP.NET Core para a disciplina Engenharia de Software (3ESR) — FIAP 2026.

---

## 1. Identificação

| Nome completo            | RM        |
| ------------------------ | --------- |
| Vinicius Gardim          | RM556013  |
| Pedro Certo              | RM556268  |
| Fabiano Zague            | RM555524  |

Equipe: **Trio**.

---

## 2. Produto bancário escolhido e justificativa

A entrega contempla **dois produtos** implementados na API (escopo trio):

1. **Empréstimo (`Emprestimo`)** — produto principal. A regra de negócio cobre análise de crédito completa: cálculo de score, validação de limite/prazo do produto, ajuste da taxa de juros mensal em função do score do cliente.
2. **Máquina de Cartão (`MaquinaDeCartao`)** — produto secundário. A regra implementa **MDR variável**: a taxa MDR (Merchant Discount Rate) de crédito é ajustada de acordo com o faturamento mensal do cliente PJ (ou renda do PF), favorecendo lojistas de maior porte.

`ReceberSalario` aparece no diagrama de classes e no domínio (especialização de `Produto`), mas não é exposto na API conforme permitido na FAQ do enunciado.

**Por que essas escolhas?** Empréstimo e máquina de cartão são produtos representativos de duas operações típicas de um banco digital (crédito ao cliente e adquirência), e cada um expõe um motor de decisão diferente — score em empréstimo, faturamento em adquirência —, o que evita "regra de negócio única replicada".

### Regras de negócio extras (escopo dupla/trio)

- **Cálculo de score** em `BancoDigital.Domain/Services/AnaliseContratacaoService.cs` — partindo de uma base de 500 pontos, ajusta por tempo de relacionamento, renda/faturamento e idade do titular PF.
- **Taxa de juros variável** no empréstimo: ajuste de `±0,50 pp` na taxa base conforme faixa de score (≥800, ≥700, ≥600, ≥500, abaixo).
- **MDR variável** na máquina de cartão: redução de até `1,00 pp` na taxa MDR de crédito conforme faturamento (≥200k, ≥50k, ≥10k).

---

## 3. Stack

| Camada      | Tecnologia                                               |
| ----------- | -------------------------------------------------------- |
| Runtime     | .NET 8.0                                                 |
| API         | ASP.NET Core Web API                                     |
| ORM         | Entity Framework Core 8 (Oracle.EntityFrameworkCore)     |
| Banco       | Oracle FIAP (`oracle.fiap.com.br:1521/ORCL`)             |
| Mensageria  | Fila em memória (`System.Threading.Channels`) + `BackgroundService` consumer |
| Testes      | xUnit + FluentAssertions + WebApplicationFactory         |

### Estrutura da solução

```
BancoDigital.sln
├── src/
│   ├── BancoDigital.Domain          # Entidades, enums, validators, serviço de análise
│   ├── BancoDigital.Infrastructure  # DbContext, fila in-memory + consumer hospedado
│   └── BancoDigital.Api             # Controllers, DTOs, Swagger
└── tests/
    └── BancoDigital.Tests           # 26 testes (xUnit + InMemory)
```

> **Observação:** A entrega usa uma fila em memória (`System.Threading.Channels`) + `BackgroundService` para o processamento assíncrono de contratações, em substituição ao RabbitMQ. O contrato `IContratacaoPublisher` permanece, então uma futura troca para RabbitMQ exige apenas substituir a implementação no `DependencyInjection`.

---

## 4. Diagrama de classes

Versão draw.io: [`docs/diagrama-classes.drawio`](docs/diagrama-classes.drawio)
Versão PlantUML (fonte): [`docs/diagrama-classes.puml`](docs/diagrama-classes.puml)

> Para gerar PNG: abra o `.drawio` em [diagrams.net](https://app.diagrams.net) → File → Export As → PNG, salvando em `docs/diagrama-classes.png`.

```
                +----------+               +-----------+
                | Agencia  | 1 ──── 0..* | Cliente*   |
                +----------+              | (abstract) |
                                          +-----------+
                                            ▲       ▲
                                            │       │
                                  +----------------+ +-----------------+
                                  | PessoaFisica   | | PessoaJuridica  |
                                  | + Cpf, Nasc... | | + Cnpj, Razão...|
                                  +----------------+ +-----------------+
                                            │ (1)
                                            │
                                       0..* │
                                       +----------------+
                                       | Contratacao    |
                                       | + Status, Score|
                                       +----------------+
                                            │ 0..*
                                            │
                                            │ 1
                                       +----------------+
                                       | Produto*       |
                                       +----------------+
                                            ▲
                          ┌─────────────────┼─────────────────┐
                          │                 │                 │
              +-----------------+ +-----------------+ +-----------------+
              | MaquinaDeCartao | | ReceberSalario  | | Emprestimo      |
              +-----------------+ +-----------------+ +-----------------+
```

---

## 5. Como executar

### 5.1. Pré-requisitos

- .NET SDK 8.x ou 9.x (o projeto compila em `net8.0` em ambos)
- Acesso ao Oracle FIAP (`oracle.fiap.com.br:1521/ORCL`) com seu RM
- `dotnet-ef` instalado globalmente: `dotnet tool install --global dotnet-ef`

### 5.2. Configuração

Edite `src/BancoDigital.Api/appsettings.json` com sua connection string Oracle:

```json
"ConnectionStrings": {
  "Oracle": "User Id=RM556013;Password=SUA_SENHA;Data Source=oracle.fiap.com.br:1521/ORCL;"
}
```

### 5.3. Migrations

Aplicar o schema no Oracle (na primeira execução):

```bash
dotnet ef migrations add InitialCreate --project src/BancoDigital.Infrastructure --startup-project src/BancoDigital.Api
dotnet ef database update --project src/BancoDigital.Infrastructure --startup-project src/BancoDigital.Api
```

> O `Program.cs` da API também aplica migrations automaticamente quando há connection string configurada e o ambiente é `Development`.

### 5.4. Subir a API

```bash
dotnet run --project src/BancoDigital.Api
# → http://localhost:5080/swagger
```

A API sobe a Web API + o `ContratacaoBackgroundConsumer` no mesmo processo. Toda solicitação `POST /api/contratacoes` é gravada como `Pendente`, enfileirada na `InMemoryContratacaoQueue` e processada pelo background service em segundo plano.

---

## 6. Endpoints disponíveis

Todos os endpoints estão documentados via Swagger em `http://localhost:5080/swagger`.

### Agências

#### `POST /api/agencias`
```json
// request
{ "numero": "0001", "nome": "Agência Centro", "endereco": "Av. Paulista, 1000" }

// 201 Created
{ "id": 1, "numero": "0001", "nome": "Agência Centro", "endereco": "Av. Paulista, 1000" }
```

#### `GET /api/agencias/{id}` → `200 OK` ou `404 Not Found`

### Clientes

#### `POST /api/clientes/pf`
```json
// request
{
  "nome": "João da Silva",
  "email": "joao@example.com",
  "telefone": "11999990000",
  "agenciaId": 1,
  "cpf": "529.982.247-25",
  "dataNascimento": "1990-01-15",
  "rendaMensal": 8000
}

// 201 Created
{
  "id": 10, "tipo": "PF", "nome": "João da Silva",
  "cpf": "52998224725", "agenciaId": 1, "rendaMensal": 8000.00, ...
}
```
- `400 Bad Request` se CPF inválido
- `404 Not Found` se agência não existir
- `409 Conflict` se CPF já cadastrado

#### `POST /api/clientes/pj`
```json
// request
{
  "nome": "Loja XPTO",
  "email": "contato@xpto.com",
  "telefone": "1130000000",
  "agenciaId": 1,
  "cnpj": "11.222.333/0001-81",
  "razaoSocial": "XPTO Comércio Ltda",
  "faturamentoMensal": 50000
}
```
Mesmas regras de erro do PF, validando CNPJ.

#### `GET /api/clientes/{id}` → retorna PF ou PJ.

### Produtos

#### `POST /api/produtos/emprestimo`
```json
{
  "nome": "Empréstimo Pessoal",
  "descricao": "Crédito pessoal",
  "taxaJurosMensal": 0.025,
  "prazoMaximoMeses": 36,
  "limiteMaximo": 50000
}
```

#### `POST /api/produtos/maquina-cartao`
```json
{
  "nome": "Maquininha Pro",
  "descricao": "Adquirência",
  "taxaMdrDebito": 0.0149,
  "taxaMdrCredito": 0.0299,
  "aluguelMensal": 0
}
```

#### `GET /api/produtos` → lista todos.

### Contratações

#### `POST /api/contratacoes`
```json
// request
{ "clienteId": 10, "produtoId": 1, "valorSolicitado": 5000, "prazoMeses": 12 }

// 202 Accepted
{
  "id": 100,
  "clienteId": 10,
  "produtoId": 1,
  "tipoProduto": "EMPRESTIMO",
  "valorSolicitado": 5000.00,
  "prazoMeses": 12,
  "status": "Pendente",
  "solicitadaEm": "2026-05-05T20:00:00Z",
  "processadaEm": null
}
```
- `404 Not Found` se cliente ou produto não existir
- `400 Bad Request` se produto inativo

A solicitação é gravada com `Status = Pendente` e publicada na fila in-memory (`InMemoryContratacaoQueue`). O `ContratacaoBackgroundConsumer` (hosted service rodando dentro da API) consome a mensagem, calcula o score e atualiza o registro para `Aprovada`/`Reprovada`/`Falhou`.

#### `GET /api/contratacoes/{id}`
```json
// 200 OK
{
  "id": 100,
  "status": "Aprovada",
  "statusDescricao": "Aprovada",
  "scoreCalculado": 720,
  "taxaAplicada": 0.022,
  "mensagem": "Empréstimo aprovado — taxa mensal 2,20%",
  "processadaEm": "2026-05-05T20:00:01Z"
}
```

---

## 7. Como executar os testes

```bash
dotnet test BancoDigital.sln
```

Saída esperada (rodando localmente):

```
Test run for BancoDigital.Tests.dll (.NETCoreApp,Version=v8.0)
A total of 1 test files matched the specified pattern.

Passed!  - Failed: 0, Passed: 26, Skipped: 0, Total: 26, Duration: ~1s
```

> Print do resultado: salve a saída de `dotnet test` em `docs/print-testes.png`.

### Cobertura dos fluxos críticos

| Fluxo crítico                                              | Arquivo                             |
| ---------------------------------------------------------- | ----------------------------------- |
| Cadastro PF/PJ + CPF/CNPJ duplicado                        | `ClientesPfTests`, `ClientesPjTests`|
| Cliente em agência inexistente                             | `ClientesPfTests`                   |
| CPF/CNPJ inválido (400)                                    | `ClientesPfTests`, `ClientesPjTests`|
| Contratação válida → publica na fila + 202                 | `ContratacoesTests`                 |
| Contratação para cliente/produto inexistente → 404         | `ContratacoesTests`                 |
| Consulta de status após processamento                      | `ContratacoesTests`                 |
| Cálculo de score, regra de empréstimo e MDR                | `AnaliseContratacaoServiceTests`    |
| Validação de CPF/CNPJ                                      | `DocumentoValidatorTests`           |

Os testes usam `Microsoft.AspNetCore.Mvc.Testing` + `EF Core InMemory` e um `FakeContratacaoPublisher` para validar a publicação na fila sem depender de RabbitMQ no CI.

---

## 8. Evidência da fila / consumer

Como a entrega usa **fila em memória + `BackgroundService`** no mesmo processo da API, a evidência do processamento assíncrono é o **log da API** mostrando `Contratação {Id} enfileirada para processamento assíncrono` seguido, segundos depois, de `Contratação {Id} processada — status Aprovada score …`. Recomenda-se também tirar print do `GET /api/contratacoes/{id}` antes (status `Pendente`/`EmAnalise`) e depois (`Aprovada`).

> Salvar screenshot em `docs/print-consumer-log.png` (terminal da API com os logs do consumer).

---

## 9. Print do Swagger com contratação aprovada

Roteiro para gerar a evidência:

1. `POST /api/agencias` → cria agência.
2. `POST /api/clientes/pf` → cria cliente com renda mensal alta (ex.: 20.000).
3. `POST /api/produtos/emprestimo` → cria produto com `limiteMaximo: 50000`, `prazoMaximoMeses: 36`.
4. `POST /api/contratacoes` com valor 5.000 e prazo 12.
5. Aguardar 1–2 segundos (worker processa).
6. `GET /api/contratacoes/{id}` → status `Aprovada`, score ≥ 700, taxa < 2,5%.

<img width="1600" height="1100" alt="01-swagger-ui" src="https://github.com/user-attachments/assets/55d1ae14-c6c8-4568-8518-b214afe01ed3" />
<img width="1200" height="950" alt="02-contratacao-aprovada" src="https://github.com/user-attachments/assets/c6637ecd-21f9-4c6a-9f65-dd88fe02359c" />


---

## Anexos

- `docs/diagrama-classes.drawio` — diagrama UML editável.
- `docs/diagrama-classes.puml` — fonte PlantUML.
- `ContratacaoBackgroundConsumer` (em `BancoDigital.Infrastructure/Messaging`) — consumer da fila rodando como `BackgroundService` dentro da API.

# draw.io:
<img width="1511" height="637" alt="drawProntoCP2" src="https://github.com/user-attachments/assets/d8e357ec-d700-4b92-9552-09ed0ae279eb" />

