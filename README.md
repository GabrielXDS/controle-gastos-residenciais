# Controle de Gastos Residenciais

Aplicação full stack para gerenciamento de despesas residenciais, com **API REST em .NET 8/C#** e **frontend em React + TypeScript**.

O projeto separa interface, regras de negócio e persistência. A API utiliza serviços dedicados, Entity Framework Core com SQLite e documentação interativa via Swagger.

## Funcionalidades

- Cadastro e consulta de pessoas
- Cadastro e consulta de categorias
- Registro e listagem de transações
- Relatórios de totais por pessoa e por categoria
- Validação de regras de negócio no backend
- Interface web separada consumindo a API REST

## Regras de negócio implementadas

Entre as validações do domínio:

- valores de transação devem ser positivos;
- menores de 18 anos só podem registrar despesas;
- a categoria utilizada precisa ser compatível com o tipo da transação;
- referências inexistentes são tratadas pela API com respostas HTTP adequadas.

## Arquitetura

```text
React + TypeScript
       |
      HTTP
       |
ASP.NET Core Web API
       |
    Services
       |
Entity Framework Core
       |
     SQLite
```
## Stack

### Backend
- .NET 8 / C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI
- Injeção de dependência

### Frontend
- React 18
- TypeScript
- React Router
- Axios
- Vite

## Estrutura do projeto

```text
backend/ControleGastos.Api/
  Controllers/   endpoints HTTP
  Services/      regras de negócio
  Models/        entidades e enums
  DTOs/          contratos da API
  Data/          DbContext / persistência

frontend/src/
  pages/          telas da aplicação
  components/     componentes reutilizáveis
  services/       integração com a API
  types/          tipos TypeScript
  utils/          utilitários de formatação
```
## Como executar

### Backend

Requisitos: .NET SDK 8 ou superior.

```bash
cd backend/ControleGastos.Api
dotnet restore
dotnet run
```

Por padrão, a API utiliza SQLite e disponibiliza a documentação Swagger no endereço informado pelo ASP.NET durante a execução.

### Frontend

Requisitos: Node.js 18 ou superior.

```bash
cd frontend
npm install
npm run dev
```

O Vite inicia a interface local e o frontend consome a API configurada em `src/services/api.ts`.

## Objetivo do projeto

Este repositório faz parte do meu portfólio e foi desenvolvido para praticar uma aplicação full stack com separação clara entre frontend e backend, regras de negócio no domínio, persistência relacional e consumo de API REST.

## Autor

[Gabriel Ximenes](https://github.com/GabrielXDS)
