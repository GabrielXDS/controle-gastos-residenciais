import { useState, useEffect } from 'react';
import { getTransacoes, criarTransacao, getPessoas, getCategorias } from '../services/api';
import type { Transacao, CriarTransacaoDto, Pessoa, Categoria } from '../types';
import { TipoTransacao, Finalidade } from '../types';
import { formatarMoeda } from '../utils/format';

/**
 * Página de gerenciamento de transações financeiras.
 * Permite criar e listar transações.
 * Implementa regras de UX:
 * - Ao selecionar um menor de 18, desabilita a opção "Receita" e exibe aviso.
 * - Filtra categorias compatíveis com o tipo de transação selecionado.
 */
export default function TransacoesPage() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([]);
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [descricao, setDescricao] = useState('');
  const [valor, setValor] = useState('');
  const [tipo, setTipo] = useState<TipoTransacao>(TipoTransacao.Despesa);
  const [pessoaId, setPessoaId] = useState('');
  const [categoriaId, setCategoriaId] = useState('');
  const [erro, setErro] = useState('');

  /** Carrega transações, pessoas e categorias ao montar o componente. */
  useEffect(() => {
    carregarTransacoes();
    getPessoas().then(setPessoas).catch(() => {});
    getCategorias().then(setCategorias).catch(() => {});
  }, []);

  async function carregarTransacoes() {
    try {
      const data = await getTransacoes();
      setTransacoes(data);
    } catch { setErro('Erro ao carregar transações.'); }
  }

  // Verifica se a pessoa selecionada é menor de idade
  const pessoaSelecionada = pessoas.find(p => p.id === Number(pessoaId));
  const isMenor = pessoaSelecionada ? pessoaSelecionada.idade < 18 : false;

  // Filtra categorias compatíveis com o tipo de transação selecionado
  // Categorias com finalidade "Ambas" são sempre exibidas
  const categoriasFiltradas = categorias.filter(c => {
    if (c.finalidade === Finalidade.Ambas) return true;
    if (tipo === TipoTransacao.Despesa && c.finalidade === Finalidade.Despesa) return true;
    if (tipo === TipoTransacao.Receita && c.finalidade === Finalidade.Receita) return true;
    return false;
  });

  // Se menor de idade, força o tipo para Despesa
  useEffect(() => {
    if (isMenor && tipo === TipoTransacao.Receita) {
      setTipo(TipoTransacao.Despesa);
    }
  }, [isMenor, tipo]);

  // Se a categoria selecionada não é compatível, limpa a seleção
  useEffect(() => {
    const catValida = categoriasFiltradas.find(c => c.id === Number(categoriaId));
    if (!catValida) setCategoriaId('');
  }, [tipo, categoriasFiltradas, categoriaId]);

  /** Envia o formulário para criar uma nova transação. */
  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setErro('');

    const dto: CriarTransacaoDto = {
      descricao,
      valor: parseFloat(valor),
      tipo,
      categoriaId: parseInt(categoriaId),
      pessoaId: parseInt(pessoaId),
    };

    try {
      await criarTransacao(dto);
      setDescricao('');
      setValor('');
      setCategoriaId('');
      await carregarTransacoes();
    } catch (err: any) {
      const msg = err.response?.data?.mensagem || 'Erro ao criar transação.';
      setErro(msg);
    }
  }

  return (
    <>
      <h1 className="page-title">Cadastro de Transações</h1>

      {/* Formulário de criação */}
      <div className="card">
        <form onSubmit={handleSubmit}>
          {erro && <div className="erro">{erro}</div>}
          {isMenor && (
            <div className="aviso">
              A pessoa selecionada é menor de idade. Apenas despesas são permitidas.
            </div>
          )}
          <div className="form-group">
            <label>Pessoa</label>
            <select value={pessoaId} onChange={e => setPessoaId(e.target.value)} required>
              <option value="">Selecione uma pessoa</option>
              {pessoas.map(p => (
                <option key={p.id} value={p.id}>
                  {p.nome} (Idade: {p.idade})
                </option>
              ))}
            </select>
          </div>
          <div className="form-group">
            <label>Tipo</label>
            <select
              value={tipo}
              onChange={e => setTipo(e.target.value as TipoTransacao)}
            >
              <option value={TipoTransacao.Despesa}>Despesa</option>
              {/* Desabilita "Receita" se a pessoa é menor de idade */}
              <option value={TipoTransacao.Receita} disabled={isMenor}>
                Receita {isMenor ? '(bloqueado para menores)' : ''}
              </option>
            </select>
          </div>
          <div className="form-group">
            <label>Categoria</label>
            <select value={categoriaId} onChange={e => setCategoriaId(e.target.value)} required>
              <option value="">Selecione uma categoria</option>
              {categoriasFiltradas.map(c => (
                <option key={c.id} value={c.id}>{c.descricao} ({c.finalidade})</option>
              ))}
            </select>
          </div>
          <div className="form-group">
            <label>Descrição (máx. 400 caracteres)</label>
            <input
              type="text"
              value={descricao}
              onChange={e => setDescricao(e.target.value)}
              maxLength={400}
              required
              placeholder="Descrição da transação"
            />
          </div>
          <div className="form-group">
            <label>Valor (R$)</label>
            <input
              type="number"
              value={valor}
              onChange={e => setValor(e.target.value)}
              min={0.01}
              step={0.01}
              required
              placeholder="0,00"
            />
          </div>
          <button type="submit" className="btn btn-primary">Cadastrar</button>
        </form>
      </div>

      {/* Tabela de transações */}
      {transacoes.length === 0 ? (
        <p className="vazio">Nenhuma transação cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Descrição</th>
              <th>Valor</th>
              <th>Tipo</th>
              <th>Categoria</th>
              <th>Pessoa</th>
            </tr>
          </thead>
          <tbody>
            {transacoes.map(t => (
              <tr key={t.id}>
                <td>{t.id}</td>
                <td>{t.descricao}</td>
                <td>{formatarMoeda(t.valor)}</td>
                <td>{t.tipo}</td>
                <td>{t.categoriaDescricao}</td>
                <td>{t.pessoaNome}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
