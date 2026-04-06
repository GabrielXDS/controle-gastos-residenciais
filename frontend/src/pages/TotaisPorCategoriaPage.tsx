import { useState, useEffect } from 'react';
import { getTotaisPorCategoria } from '../services/api';
import type { TotaisPorCategoria, Relatorio } from '../types';
import { formatarMoeda } from '../utils/format';

/**
 * Página de relatório de totais por categoria (opcional).
 * Exibe receitas, despesas e saldo de cada categoria cadastrada.
 * Ao final, mostra os totais gerais do sistema.
 */
export default function TotaisPorCategoriaPage() {
  const [relatorio, setRelatorio] = useState<Relatorio<TotaisPorCategoria> | null>(null);
  const [erro, setErro] = useState('');

  /** Carrega os totais por categoria ao montar o componente. */
  useEffect(() => {
    getTotaisPorCategoria()
      .then(setRelatorio)
      .catch(() => setErro('Erro ao carregar relatório.'));
  }, []);

  if (erro) return <div className="erro">{erro}</div>;
  if (!relatorio) return <p className="vazio">Carregando...</p>;

  return (
    <>
      <h1 className="page-title">Totais por Categoria</h1>

      {relatorio.itens.length === 0 ? (
        <p className="vazio">Nenhuma categoria cadastrada.</p>
      ) : (
        <table>
          <thead>
            <tr>
              <th>Categoria</th>
              <th>Total Receitas</th>
              <th>Total Despesas</th>
              <th>Saldo</th>
            </tr>
          </thead>
          <tbody>
            {relatorio.itens.map(item => (
              <tr key={item.categoriaId}>
                <td>{item.descricao}</td>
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
