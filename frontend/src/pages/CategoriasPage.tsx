import { useState, useEffect } from 'react';
import { getCategorias, criarCategoria } from '../services/api';
import type { Categoria, CriarCategoriaDto } from '../types';
import { Finalidade } from '../types';

/**
 * Página de gerenciamento de categorias.
 * Permite criar e listar categorias.
 * A finalidade define se a categoria pode ser usada para despesas, receitas ou ambas.
 */
export default function CategoriasPage() {
  const [categorias, setCategorias] = useState<Categoria[]>([]);
  const [descricao, setDescricao] = useState('');
  const [finalidade, setFinalidade] = useState<Finalidade>(Finalidade.Ambas);
  const [erro, setErro] = useState('');

  /** Carrega a lista de categorias ao montar o componente. */
  useEffect(() => { carregarCategorias(); }, []);

  async function carregarCategorias() {
    try {
      const data = await getCategorias();
      setCategorias(data);
    } catch { setErro('Erro ao carregar categorias.'); }
  }

  /** Envia o formulário para criar uma nova categoria. */
  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setErro('');

    const dto: CriarCategoriaDto = { descricao, finalidade };

    try {
      await criarCategoria(dto);
      setDescricao('');
      setFinalidade(Finalidade.Ambas);
      await carregarCategorias();
    } catch (err: any) {
      const msg = err.response?.data?.mensagem || 'Erro ao criar categoria.';
      setErro(msg);
    }
  }

  return (
    <>
      <h1 className="page-title">Cadastro de Categorias</h1>

      {/* Formulário de criação */}
      <div className="card">
        <form onSubmit={handleSubmit}>
          {erro && <div className="erro">{erro}</div>}
          <div className="form-group">
            <label>Descrição (máx. 400 caracteres)</label>
            <input
              type="text"
              value={descricao}
              onChange={e => setDescricao(e.target.value)}
              maxLength={400}
              required
              placeholder="Digite a descrição da categoria"
            />
          </div>
          <div className="form-group">
            <label>Finalidade</label>
            <select value={finalidade} onChange={e => setFinalidade(e.target.value as Finalidade)}>
              <option value={Finalidade.Despesa}>Despesa</option>
              <option value={Finalidade.Receita}>Receita</option>
              <option value={Finalidade.Ambas}>Ambas</option>
            </select>
          </div>
          <button type="submit" className="btn btn-primary">Cadastrar</button>
        </form>
      </div>

      {/* Tabela de categorias */}
      {categorias.length === 0 ? (
        <p className="vazio">Nenhuma categoria cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Descrição</th>
              <th>Finalidade</th>
            </tr>
          </thead>
          <tbody>
            {categorias.map(c => (
              <tr key={c.id}>
                <td>{c.id}</td>
                <td>{c.descricao}</td>
                <td>{c.finalidade}</td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
