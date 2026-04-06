import { useState, useEffect } from 'react';
import { getTotaisPorPessoa } from '../services/api';
import type { TotaisPorPessoa, Relatorio } from '../types';
import { formatarMoeda } from '../utils/format';

/**
 * Página de relatório de totais por pessoa.
 * Exibe receitas, despesas e saldo de cada pessoa cadastrada.
 * Ao final, mostra os totais gerais do sistema.
 */
export default function TotaisPorPessoaPage() {
  const [relatorio, setRelatorio] = useState<Relatorio<TotaisPorPessoa> | null>(null);
  const [erro, setErro] = useState('');

  /** Carrega os totais por pessoa ao montar o componente. */
  useEffect(() => {
    getTotaisPorPessoa()
      .then(setRelatorio)
      .catch(() => setErro('Erro ao carregar relatório.'));
  }, []);

  if (erro) return <div className="erro">{erro}</div>;
  if (!relatorio) return <p className="vazio">Carregando...</p>;

  return (
    <>
      <h1 className="page-title">Totais por Pessoa</h1>

      {relatorio.itens.length === 0 ? (
        <p className="vazio">Nenhuma pessoa cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Nome</th>
              <th>Total Receitas</th>
              <th>Total Despesas</th>
              <th>Saldo</th>
            </tr>
          </thead>
          <tbody>
            {relatorio.itens.map(item => (
              <tr key={item.pessoaId}>
                <td>{item.nome}</td>
                <td>{formatarMoeda(item.totalReceitas)}</td>
                <td>{formatarMoeda(item.totalDespesas)}</td>
                <td className={item.saldo >= 0 ? 'saldo-positivo' : 'saldo-negativo'}>
                  {formatarMoeda(item.saldo)}
                </td>
              </tr>
            ))}
            {/* Linha de totais gerais em negrito */}
            <tr className="total-row">
              <td>Total Geral</td>
              <td>{formatarMoeda(relatorio.totalGeralReceitas)}</td>
              <td>{formatarMoeda(relatorio.totalGeralDespesas)}</td>
              <td className={relatorio.saldoGeral >= 0 ? 'saldo-positivo' : 'saldo-negativo'}>
                {formatarMoeda(relatorio.saldoGeral)}
              </td>
            </tr>
          </tbody>
        </table>
      )}
    </>
  );
}
