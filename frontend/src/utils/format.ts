/**
 * Funções utilitárias de formatação.
 */

/**
 * Formata um valor numérico como moeda brasileira (R$).
 * Exemplo: 1500.50 → "R$ 1.500,50"
 */
export function formatarMoeda(valor: number): string {
  return valor.toLocaleString('pt-BR', { style: 'currency', currency: 'BRL' });
}
