# Controle de Gastos Residenciais

Sistema web para gerenciamento de gastos residenciais, composto por uma **Web API** em C#/.NET e um **frontend** em React/TypeScript.

## Pré-requisitos

- [.NET SDK 8.0+](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/)

## Como executar

### Backend (API)

```bash
cd backend/ControleGastos.Api
dotnet restore
dotnet run
```

A API estará disponível em `http://localhost:5062`. Acesse `http://localhost:5062/swagger` para a documentação interativa.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

O frontend estará disponível em `http://localhost:5173`.

## Estrutura do Projeto

```
├── backend/ControleGastos.Api/   # Web API .NET 8
│   ├── Models/                   # Entidades (Pessoa, Categoria, Transação)
│   ├── Models/Enums/             # Enumerações (TipoTransacao, Finalidade)
│   ├── DTOs/                     # Data Transfer Objects
│   ├── Data/                     # DbContext (EF Core + SQLite)
│   ├── Services/                 # Camada de serviço com regras de negócio
│   └── Controllers/              # Endpoints da API
├── frontend/                     # Aplicação React + TypeScript
│   └── src/
│       ├── types/                # Interfaces e enums TypeScript
│       ├── services/             # Chamadas à API (Axios)
│       ├── components/           # Componentes reutilizáveis
│       ├── pages/                # Páginas da aplicação
│       └── utils/                # Funções utilitárias
└── README.md
```

## Persistência

Utiliza **SQLite** via Entity Framework Core. O arquivo `controle_gastos.db` é criado automaticamente na primeira execução e persiste os dados entre reinicializações.

## Regras de Negócio

1. **Menores de idade**: Pessoas com idade inferior a 18 anos só podem ter transações do tipo "Despesa".
2. **Compatibilidade de categoria**: O tipo da transação deve ser compatível com a finalidade da categoria:
   - Categoria "Despesa" → só pode ser usada em transações de despesa
   - Categoria "Receita" → só pode ser usada em transações de receita
   - Categoria "Ambas" → pode ser usada em qualquer tipo de transação
3. **Deleção em cascata**: Ao excluir uma pessoa, todas as suas transações são removidas automaticamente.
4. **Valor positivo**: O valor de uma transação deve ser obrigatoriamente maior que zero.

## Endpoints da API

| Método | Endpoint                       | Descrição                          |
|--------|--------------------------------|------------------------------------|
| GET    | /api/pessoas                   | Lista todas as pessoas             |
| GET    | /api/pessoas/{id}              | Busca uma pessoa por ID            |
| POST   | /api/pessoas                   | Cria uma nova pessoa               |
| PUT    | /api/pessoas/{id}              | Atualiza uma pessoa                |
| DELETE | /api/pessoas/{id}              | Exclui uma pessoa e transações     |
| GET    | /api/categorias                | Lista todas as categorias          |
| POST   | /api/categorias                | Cria uma nova categoria            |
| GET    | /api/transacoes                | Lista todas as transações          |
| POST   | /api/transacoes                | Cria uma nova transação            |
| GET    | /api/relatorios/por-pessoa     | Totais por pessoa                  |
| GET    | /api/relatorios/por-categoria  | Totais por categoria               |
