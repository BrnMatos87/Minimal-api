# 📈 Stocks API (Minimal API)

API desenvolvida com **.NET Minimal API** para gerenciamento de operações de ativos financeiros (ações), permitindo registrar compras e vendas de forma simples e eficiente.

Este projeto foi criado com foco em estudo e aplicação de conceitos modernos de APIs leves, organização de código e boas práticas em .NET.

## 🚀 Tecnologias utilizadas

- .NET 8
- Minimal API
- Swagger / OpenAPI
- Injeção de Dependência (DI)

## 🧠 Conceitos aplicados
- Estruturação de endpoints com Minimal API
- Separação de responsabilidades (Endpoints, Service, Model)
- Injeção de dependência via interface (`IStockService`)
- Middleware customizado
  - Logging de requisições
  - Tratamento global de exceções
- Documentação automática com Swagger
- Uso de `TypedResults` para respostas HTTP mais explícitas

## 🔄 Endpoints disponíveis

| Método | Rota           | Descrição                     |
|--------|----------------|------------------------------|
| GET    | /stocks        | Lista todos os registros     |
| GET    | /stocks/{id}   | Busca por ID                 |
| POST   | /stocks        | Cria um novo registro        |
| PUT    | /stocks/{id}   | Atualiza um registro         |
| DELETE | /stocks/{id}   | Remove um registro           |

## 🧪 Exemplo de payload

```json
{
  "symbol": "PETR4",
  "action": "BUY",
  "quantity": 100
}
