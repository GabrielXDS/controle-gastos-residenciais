/**
 * Serviço de API centralizado usando Axios.
 * Todas as chamadas HTTP ao backend passam por aqui.
 * O proxy do Vite redireciona /api para http://localhost:5062.
 */
import axios from 'axios';
import type {
  Pessoa, CriarPessoaDto,
  Categoria, CriarCategoriaDto,
  Transacao, CriarTransacaoDto,
  TotaisPorPessoa, TotaisPorCategoria, Relatorio,
} from '../types';

const api = axios.create({
  baseURL: '/api',
});

// ===== PESSOAS =====

/** Busca todas as pessoas cadastradas. */
export const getPessoas = () => api.get<Pessoa[]>('/pessoas').then(r => r.data);

/** Busca uma pessoa pelo Id. */
export const getPessoa = (id: number) => api.get<Pessoa>(`/pessoas/${id}`).then(r => r.data);

/** Cria uma nova pessoa. */
export const criarPessoa = (dto: CriarPessoaDto) => api.post<Pessoa>('/pessoas', dto).then(r => r.data);

/** Atualiza uma pessoa existente. */
export const atualizarPessoa = (id: number, dto: CriarPessoaDto) => api.put<Pessoa>(`/pessoas/${id}`, dto).then(r => r.data);

/** Deleta uma pessoa e suas transações. */
export const deletarPessoa = (id: number) => api.delete(`/pessoas/${id}`);

// ===== CATEGORIAS =====

/** Busca todas as categorias cadastradas. */
export const getCategorias = () => api.get<Categoria[]>('/categorias').then(r => r.data);

/** Cria uma nova categoria. */
export const criarCategoria = (dto: CriarCategoriaDto) => api.post<Categoria>('/categorias', dto).then(r => r.data);

// ===== TRANSAÇÕES =====

/** Busca todas as transações cadastradas. */
export const getTransacoes = () => api.get<Transacao[]>('/transacoes').then(r => r.data);

/** Cria uma nova transação. */
export const criarTransacao = (dto: CriarTransacaoDto) => api.post<Transacao>('/transacoes', dto).then(r => r.data);

// ===== RELATÓRIOS =====

/** Busca totais financeiros agrupados por pessoa. */
export const getTotaisPorPessoa = () =>
  api.get<Relatorio<TotaisPorPessoa>>('/relatorios/por-pessoa').then(r => r.data);

/** Busca totais financeiros agrupados por categoria. */
export const getTotaisPorCategoria = () =>
  api.get<Relatorio<TotaisPorCategoria>>('/relatorios/por-categoria').then(r => r.data);
