/**
 * Tipos TypeScript que espelham os DTOs do backend.
 * Usados em toda a aplicação para tipagem forte das chamadas à API.
 */

/** Enumeração do tipo de transação */
export enum TipoTransacao {
  Despesa = 'Despesa',
  Receita = 'Receita',
}

/** Enumeração da finalidade de uma categoria */
export enum Finalidade {
  Despesa = 'Despesa',
  Receita = 'Receita',
  Ambas = 'Ambas',
}

/** Dados de uma pessoa */
export interface Pessoa {
  id: number;
  nome: string;
  idade: number;
}

/** Dados para criar/atualizar uma pessoa */
export interface CriarPessoaDto {
  nome: string;
  idade: number;
}

/** Dados de uma categoria */
export interface Categoria {
  id: number;
  descricao: string;
  finalidade: Finalidade;
}

/** Dados para criar uma categoria */
export interface CriarCategoriaDto {
  descricao: string;
  finalidade: Finalidade;
}

/** Dados de uma transação com informações da pessoa e categoria */
export interface Transacao {
  id: number;
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  categoriaId: number;
  categoriaDescricao: string;
  pessoaId: number;
  pessoaNome: string;
}

/** Dados para criar uma transação */
export interface CriarTransacaoDto {
  descricao: string;
  valor: number;
  tipo: TipoTransacao;
  categoriaId: number;
  pessoaId: number;
}

/** Totais financeiros por pessoa */
export interface TotaisPorPessoa {
  pessoaId: number;
  nome: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

/** Totais financeiros por categoria */
export interface TotaisPorCategoria {
  categoriaId: number;
  descricao: string;
  totalReceitas: number;
  totalDespesas: number;
  saldo: number;
}

/** Relatório genérico com itens e totais gerais */
export interface Relatorio<T> {
  itens: T[];
  totalGeralReceitas: number;
  totalGeralDespesas: number;
  saldoGeral: number;
}
