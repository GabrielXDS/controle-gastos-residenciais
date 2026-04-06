import { useState, useEffect } from 'react';
import { getPessoas, criarPessoa, atualizarPessoa, deletarPessoa } from '../services/api';
import type { Pessoa, CriarPessoaDto } from '../types';

/**
 * Página de gerenciamento de pessoas.
 * Permite criar, editar, deletar e listar pessoas.
 * Ao deletar, exibe confirmação avisando que transações serão removidas.
 */
export default function PessoasPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([]);
  const [nome, setNome] = useState('');
  const [idade, setIdade] = useState('');
  const [editandoId, setEditandoId] = useState<number | null>(null);
  const [erro, setErro] = useState('');

  /** Carrega a lista de pessoas ao montar o componente. */
  useEffect(() => { carregarPessoas(); }, []);

  async function carregarPessoas() {
    try {
      const data = await getPessoas();
      setPessoas(data);
    } catch { setErro('Erro ao carregar pessoas.'); }
  }

  /** Envia o formulário para criar ou atualizar uma pessoa. */
  async function handleSubmit(e: React.FormEvent) {
    e.preventDefault();
    setErro('');

    const dto: CriarPessoaDto = { nome, idade: parseInt(idade) };

    try {
      if (editandoId) {
        await atualizarPessoa(editandoId, dto);
      } else {
        await criarPessoa(dto);
      }
      setNome('');
      setIdade('');
      setEditandoId(null);
      await carregarPessoas();
    } catch (err: any) {
      const msg = err.response?.data?.mensagem || 'Erro ao salvar pessoa.';
      setErro(msg);
    }
  }

  /** Preenche o formulário com os dados da pessoa para edição. */
  function handleEditar(pessoa: Pessoa) {
    setEditandoId(pessoa.id);
    setNome(pessoa.nome);
    setIdade(String(pessoa.idade));
    setErro('');
  }

  /** Deleta uma pessoa após confirmação do usuário. */
  async function handleDeletar(id: number) {
    if (!window.confirm('Tem certeza? Todas as transações desta pessoa serão excluídas.')) return;
    try {
      await deletarPessoa(id);
      await carregarPessoas();
    } catch { setErro('Erro ao deletar pessoa.'); }
  }

  /** Cancela a edição e limpa o formulário. */
  function handleCancelar() {
    setEditandoId(null);
    setNome('');
    setIdade('');
    setErro('');
  }

  return (
    <>
      <h1 className="page-title">Cadastro de Pessoas</h1>

      {/* Formulário de criação/edição */}
      <div className="card">
        <form onSubmit={handleSubmit}>
          {erro && <div className="erro">{erro}</div>}
          <div className="form-group">
            <label>Nome (máx. 200 caracteres)</label>
            <input
              type="text"
              value={nome}
              onChange={e => setNome(e.target.value)}
              maxLength={200}
              required
              placeholder="Digite o nome da pessoa"
            />
          </div>
          <div className="form-group">
            <label>Idade</label>
            <input
              type="number"
              value={idade}
              onChange={e => setIdade(e.target.value)}
              min={0}
              required
              placeholder="Digite a idade"
            />
          </div>
          <div className="btn-group">
            <button type="submit" className="btn btn-primary">
              {editandoId ? 'Atualizar' : 'Cadastrar'}
            </button>
            {editandoId && (
              <button type="button" className="btn btn-secondary" onClick={handleCancelar}>
                Cancelar
              </button>
            )}
          </div>
        </form>
      </div>

      {/* Tabela de pessoas */}
      {pessoas.length === 0 ? (
        <p className="vazio">Nenhuma pessoa cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>ID</th>
              <th>Nome</th>
              <th>Idade</th>
              <th>Ações</th>
            </tr>
          </thead>
          <tbody>
            {pessoas.map(p => (
              <tr key={p.id}>
                <td>{p.id}</td>
                <td>{p.nome}</td>
                <td>{p.idade}</td>
                <td>
                  <div className="btn-group">
                    <button className="btn btn-primary" onClick={() => handleEditar(p)}>Editar</button>
                    <button className="btn btn-danger" onClick={() => handleDeletar(p.id)}>Excluir</button>
                  </div>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </>
  );
}
