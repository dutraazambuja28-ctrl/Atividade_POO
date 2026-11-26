# Atividade Prática: Sistema de Locadora de Veículos

## Web API com Herança, Polimorfismo e Interface

**Aluno:** ____________________________________________  **Data:** ____/____/________

**Curso:** Engenharia de Software · **Disciplina:** Programação Orientada a Objetos
**Tecnologias:** C#, ASP.NET Core Web API (.NET 10) e Swagger
**Valor:** 1,0 ponto · **Formato:** individual · **Testes:** executados pelo Swagger

> **Atenção:** nesta atividade **nenhuma parte do projeto vem pronta**. Você vai **criar o projeto do zero** e entregar tudo: as **classes do domínio**, o **Repository** (interface e classe), o **Program.cs** e a **Controller** com os três endpoints. Os **nomes indicados neste enunciado são obrigatórios**.

---

## 1. Contexto do problema

Uma **locadora de veículos** precisa de um sistema simples para **cadastrar e consultar** os veículos da sua frota. A locadora trabalha com **dois tipos de veículo**, e cada um possui dados e regras próprios:

| Tipo | Dado específico | Valor da diária | Rastreador |
| --- | --- | --- | --- |
| **Carro** | Número de portas | R$ 150,00 | Possui (implementa `IRastreavel`) |
| **Moto** | Cilindradas | R$ 80,00 | Não possui |

Todo veículo, independentemente do tipo, possui **Id, Placa, Modelo e Ano de fabricação**.

**Situação do dia:** o carro **Gol** foi alugado por um cliente em **16/11/2026**, o **prazo de locação é de 3 dias** e o cliente **ainda está com o veículo**. O sistema precisa **calcular e mostrar o valor total** da locação até hoje.

As diferenças entre Carro e Moto devem ser resolvidas com **herança e polimorfismo**, e a capacidade de ser rastreado deve ser representada por uma **interface**.

---

## 2. Criando o projeto

Abra o terminal em uma pasta de sua escolha e execute:

```bash
dotnet new webapi --use-controllers --no-openapi -n LocadoraApi
cd LocadoraApi
dotnet add package Swashbuckle.AspNetCore
```

O comando cria uma Web API com Controllers. O segundo pacote instala o **Swagger**, que usaremos para testar. Se o modelo trouxer arquivos de exemplo (como `WeatherForecast`), pode apagá-los. Depois, crie as pastas `Models` e `Repositories`.

**Arquivos que você vai criar ou editar:**

| Arquivo | O que fazer |
| --- | --- |
| `Models/IRastreavel.cs` | Criar (Parte 1) |
| `Models/Veiculo.cs` | Criar (Parte 1) |
| `Models/Carro.cs` | Criar (Parte 1) |
| `Models/Moto.cs` | Criar (Parte 1) |
| `Repositories/IVeiculoRepository.cs` | Criar (Parte 2) |
| `Repositories/VeiculoRepository.cs` | Criar (Parte 2) |
| `Program.cs` | Editar (Parte 3) |
| `Controllers/VeiculosController.cs` | Criar (Parte 4) |

Ordem sugerida: `Models` → `Repositories` → `Program.cs` → `Controllers`.

---

## 3. Parte 1: criar as classes (pasta `Models`)

Crie os quatro arquivos abaixo, no namespace `LocadoraApi.Models`.

### 3.1. `IRastreavel` (interface)

| Membro | Tipo |
| --- | --- |
| `Rastrear()` | método que retorna `string` |

### 3.2. `Veiculo` (classe abstrata)

| Membro | Tipo | Observação |
| --- | --- | --- |
| `Id` | `int` | com `get` e `set` públicos (o Repository atribui o ID) |
| `Placa` | `string` | inicializar com `string.Empty` |
| `Modelo` | `string` | inicializar com `string.Empty` |
| `AnoFabricacao` | `int` |  |
| `CalcularDiaria()` | `decimal` | método **`abstract`** |
| `Descricao()` | `string` | método **`virtual`** com implementação padrão |
| `DataLocacao` | `DateTime?` | data em que o veículo foi alugado (`null` = veículo não alugado) |
| `PrazoLocacaoDias` | `int` | constante pública (`public const int`) com valor **3** |

### 3.3. `Carro`

- herda de `Veiculo` **e** implementa `IRastreavel`;
- possui a propriedade `NumeroPortas` (`int`);
- `CalcularDiaria()` retorna **150,00**;
- `Descricao()` é sobrescrito e deve começar com `Carro:`;
- `Rastrear()` retorna uma mensagem informando que o carro (com a placa) foi localizado.

### 3.4. `Moto`

- herda de `Veiculo`;
- possui a propriedade `Cilindradas` (`int`);
- `CalcularDiaria()` retorna **80,00**;
- `Descricao()` é sobrescrito e deve começar com `Moto:`;
- **não** implementa `IRastreavel`.

---

## 4. Parte 2: criar o Repository

Crie os dois arquivos abaixo, no namespace `LocadoraApi.Repositories`.

### 4.1. `IVeiculoRepository` (interface)

Contrato com três métodos:

| Método | Retorno | O que faz |
| --- | --- | --- |
| `ObterTodos()` | `IEnumerable<Veiculo>` | devolve todos os veículos |
| `ObterPorId(int id)` | `Veiculo?` | devolve o veículo com o Id informado, ou `null` se não existir |
| `Adicionar(Veiculo veiculo)` | `void` | atribui o Id ao veículo e o guarda |

### 4.2. `VeiculoRepository` (classe)

Implemente `IVeiculoRepository` seguindo estas regras:

- armazene os registros em um `Dictionary<int, Veiculo>`;
- **inicialize o dicionário já com dois registros** (sem usar construtor):

| Id | Tipo | Dados |
| --- | --- | --- |
| 1 | Carro | Placa "ABC1D23", modelo "Gol", ano 2020, 4 portas, **alugado em 16/11/2026** (`DataLocacao`) |
| 2 | Moto | Placa "XYZ9K88", modelo "CG 160", ano 2022, 160 cilindradas, sem locação (`DataLocacao` nula) |

- gere o `Id` dos novos registros com um **contador privado** que só aumenta, começando no próximo Id livre (3);
- `Adicionar` atribui o Id ao objeto recebido e o guarda no dicionário;
- `ObterTodos` retorna todos os registros;
- `ObterPorId` retorna `null` quando o Id não existe.

---

## 5. Parte 3: configurar o `Program.cs`

Edite o `Program.cs` (top-level statements, sem `class Program`) para que ele:

1. registre os **Controllers**;
2. registre o **Swagger** (`AddEndpointsApiExplorer` e `AddSwaggerGen`) e o ative **somente em ambiente de desenvolvimento**;
3. registre o repositório como **Singleton**, ligando `IVeiculoRepository` a `VeiculoRepository`;
4. configure uma política de **CORS** que permita qualquer origem, método e cabeçalho, e a ative com `UseCors`;
5. mapeie as rotas das Controllers (`MapControllers`).

Atenção à **ordem**: `UseCors` deve vir **antes** de `MapControllers`.

---

## 6. Parte 4: criar a Controller

Crie o arquivo `Controllers/VeiculosController.cs`, no namespace `LocadoraApi.Controllers`, com a classe `VeiculosController`:

- use os atributos `[ApiController]` e `[Route("api/[controller]")]`;
- herde de `ControllerBase`;
- receba `IVeiculoRepository` **pelo construtor** (injeção de dependência) e guarde em um campo `_repository`.

Não use `new VeiculoRepository()` e não acesse o `Dictionary` na Controller.

### 6.1. GET que lista tudo

```csharp
[HttpGet]
public IActionResult Listar()
```

Deve retornar `200 OK` com, para cada veículo: `id`, `tipo` (nome real da classe), `placa`, `modelo`, `anofabricacao`, `descricao` e `diaria`.

O campo `descricao` vem do método `virtual` e `diaria` vem do método `abstract`. **Não use `if` por tipo de veículo**: é o polimorfismo que faz cada objeto responder do seu jeito.

### 6.2. POST que cadastra um carro

```csharp
[HttpPost("carro")]
public IActionResult CadastrarCarro([FromBody] Carro carro)
```

O método deve:

1. validar os dados (seção 8) e retornar **`400 Bad Request`** com uma mensagem adequada quando algo for inválido;
2. cadastrar usando o repositório (`_repository`);
3. retornar **`201 Created`** usando `CreatedAtAction(nameof(Listar), carro)`.

### 6.3. GET do valor da locação

```csharp
[HttpGet("{id}/valor")]
public IActionResult ObterValor(int id)
```

O método deve:

1. buscar o veículo pelo `id` usando o repositório e retornar `404 Not Found` se ele não existir;
2. guardar a data de hoje em uma variável `hoje` (`DateTime.Today`);
3. calcular os dois valores abaixo;
4. retornar `200 OK` com os campos `id`, `placa`, `dataLocacao`, `dataDevolucaoPrevista`, `diaria`, `diasLocados` e `valorTotal` (com **esses nomes**).

| Valor | Regra |
| --- | --- |
| `diaria` | Valor da diária daquele veículo, obtido por `CalcularDiaria()`. |
| `dataDevolucaoPrevista` | Data da locação mais o prazo de locação (`PrazoLocacaoDias`). Veículo sem locação não tem data prevista (`null`). |
| `diasLocados` (`int`) | Quantos dias o veículo já está locado, contando desde a data da locação até `hoje`. Veículo sem locação não tem dias locados. O valor nunca pode ser negativo. |
| `valorTotal` (`decimal`) | Quanto o cliente deve pagar pelos dias locados, de acordo com a diária daquele veículo. |

Não use `if` por tipo de veículo: o valor da diária vem do polimorfismo (`CalcularDiaria()`).

**Dicas:** `(data1 - data2).Days` devolve a diferença em dias entre duas datas (`int`). Como `DataLocacao` é `DateTime?`, use `.Value` depois de verificar que não é `null`, ou use `?.` (por exemplo, `DataLocacao?.AddDays(...)`). Para garantir que um número não fique negativo, use `Math.Max`.

**Exemplo de conferência** (consulta feita em 20/11/2026, `GET /api/Veiculos/1/valor`): locado em 16/11/2026, **4 dias locados**, diária R$ 150,00, **valor total R$ 600,00**. Em outra data o resultado muda, pois o cálculo usa o dia atual. Para o veículo 2 (CG 160, sem locação) o resultado é `diasLocados = 0` e `valorTotal = 0`.

---

## 7. Endpoints da API

| Método | URL | Resposta |
| --- | --- | --- |
| GET | `/api/Veiculos` | `200 OK` |
| POST | `/api/Veiculos/carro` | `201 Created` ou `400` |
| GET | `/api/Veiculos/{id}/valor` | `200 OK` ou `404` |

### Exemplo de corpo do POST (Carro)

```json
{
  "placa": "QWE4R56",
  "modelo": "Argo",
  "anoFabricacao": 2024,
  "numeroPortas": 4
}
```

O `Id` **não** deve ser informado: ele é gerado pelo Repository.

---

## 8. Regras de validação (no POST)

| Código | Regra |
| --- | --- |
| RV01 | A placa é obrigatória (não pode ser vazia nem conter somente espaços). |
| RV02 | O modelo é obrigatório (não pode ser vazio nem conter somente espaços). |
| RV03 | O ano de fabricação deve estar entre 1900 e o ano atual + 1. |
| RV04 | O número de portas deve estar entre 2 e 5. |

Para cada regra violada, retorne `400 Bad Request` com uma mensagem clara. Não é necessário criar DTOs, serviços ou classes de validação.

---

## 9. Como executar e testar

```bash
dotnet run
```

Acesse `/swagger` na porta indicada no terminal (por exemplo, `http://localhost:PORTA/swagger`) e execute os **7 testes** abaixo:

| Nº | Método | URL | O que enviar | Resultado esperado |
| --- | --- | --- | --- | --- |
| 1 | GET | `/api/Veiculos` | Nada | `200 OK` com 2 registros (Gol e CG 160), cada um com `descricao` e `diaria` |
| 2 | POST | `/api/Veiculos/carro` | Corpo de exemplo da seção 7 | `201 Created` |
| 3 | GET | `/api/Veiculos` | Nada | `200 OK` com 3 registros; o novo carro tem `id` 3 |
| 4 | POST | `/api/Veiculos/carro` | Dado inválido (por exemplo, placa vazia ou 7 portas) | `400 Bad Request` com mensagem clara |
| 5 | GET | `/api/Veiculos/1/valor` | Nada | `200 OK` com `diasLocados` e `valorTotal` calculados |
| 6 | GET | `/api/Veiculos/2/valor` | Nada | `200 OK` com `diasLocados = 0` e `valorTotal = 0` |
| 7 | GET | `/api/Veiculos/99/valor` | Nada | `404 Not Found` |

Estrutura final:

```text
LocadoraApi/
├── Controllers/
│   └── VeiculosController.cs
├── Models/
│   ├── Veiculo.cs
│   ├── Carro.cs
│   ├── Moto.cs
│   └── IRastreavel.cs
├── Repositories/
│   ├── IVeiculoRepository.cs
│   └── VeiculoRepository.cs
├── LocadoraApi.csproj
└── Program.cs
```

---

## 10. Entrega

Envie o **link do repositório do GitHub** com o **projeto completo** (todos os arquivos, inclusive `Program.cs` e `LocadoraApi.csproj`). Não envie as pastas `bin` e `obj`.

---

## 11. Checklist antes de entregar

- [ ] O projeto foi criado com `dotnet new webapi --use-controllers --no-openapi -n LocadoraApi` e o Swagger foi instalado.
- [ ] `Veiculo` é abstrata e possui um método `abstract` e um `virtual`.
- [ ] `Carro` e `Moto` herdam de `Veiculo` e usam `override`.
- [ ] `Carro` implementa `IRastreavel`; `Moto` **não**.
- [ ] `IVeiculoRepository` tem `ObterTodos`, `ObterPorId` e `Adicionar`.
- [ ] `VeiculoRepository` implementa `IVeiculoRepository` e usa `Dictionary`.
- [ ] O dicionário nasce com os dois registros, e os novos Ids vêm de um contador privado.
- [ ] O `Program.cs` registra Controllers, Swagger, CORS e o repositório como **Singleton**, com `UseCors` antes de `MapControllers`.
- [ ] A Controller recebe o repositório pelo construtor.
- [ ] O GET lista os veículos usando `Descricao()` e `CalcularDiaria()`, sem `if` por tipo.
- [ ] O POST valida os dados e retorna `400` quando necessário.
- [ ] O POST retorna `201 Created` com `CreatedAtAction`.
- [ ] O carro "Gol" nasce alugado em 16/11/2026 (`DataLocacao`) e `Veiculo` tem `public const int PrazoLocacaoDias = 3`.
- [ ] O GET de valor devolve `diasLocados` e `valorTotal` calculados.
- [ ] O cálculo usa `CalcularDiaria()` (sem `if` por tipo) e `diasLocados` nunca fica negativo.
- [ ] Não existe `new VeiculoRepository()` na Controller.
- [ ] Os 7 testes foram executados no Swagger.