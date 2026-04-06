using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável por gerar relatórios de totais financeiros.
    /// Inclui totais por pessoa e por categoria, com saldo (receitas - despesas).
    /// </summary>
    public class RelatorioService : IRelatorioService
    {
        private readonly AppDbContext _context;

        public RelatorioService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retorna os totais financeiros agrupados por pessoa.
        /// Inclui pessoas sem transações (com saldo zero).
        /// Ao final, calcula os totais gerais de todas as pessoas.
        /// </summary>
        public async Task<RelatorioDto<TotaisPorPessoaDto>> GetTotaisPorPessoaAsync()
        {
            // Busca todas as pessoas com suas transações para calcular os totais
            var pessoas = await _context.Pessoas
                .Include(p => p.Transacoes)
                .ToListAsync();

            var itens = pessoas.Select(p => new TotaisPorPessoaDto
            {
                PessoaId = p.Id,
                Nome = p.Nome,
                TotalReceitas = p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor),
                TotalDespesas = p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor),
                Saldo = p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor)
                    - p.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor)
            }).ToList();

            return new RelatorioDto<TotaisPorPessoaDto>
            {
                Itens = itens,
                TotalGeralReceitas = itens.Sum(i => i.TotalReceitas),
                TotalGeralDespesas = itens.Sum(i => i.TotalDespesas),
                SaldoGeral = itens.Sum(i => i.Saldo)
            };
        }

        /// <summary>
        /// Retorna os totais financeiros agrupados por categoria.
        /// Inclui categorias sem transações (com saldo zero).
        /// Ao final, calcula os totais gerais de todas as categorias.
        /// </summary>
        public async Task<RelatorioDto<TotaisPorCategoriaDto>> GetTotaisPorCategoriaAsync()
        {
            var categorias = await _context.Categorias
                .Include(c => c.Transacoes)
                .ToListAsync();

            var itens = categorias.Select(c => new TotaisPorCategoriaDto
            {
                CategoriaId = c.Id,
                Descricao = c.Descricao,
                TotalReceitas = c.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor),
                TotalDespesas = c.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor),
                Saldo = c.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Receita)
                    .Sum(t => t.Valor)
                    - c.Transacoes
                    .Where(t => t.Tipo == TipoTransacao.Despesa)
                    .Sum(t => t.Valor)
            }).ToList();

            return new RelatorioDto<TotaisPorCategoriaDto>
            {
                Itens = itens,
                TotalGeralReceitas = itens.Sum(i => i.TotalReceitas),
                TotalGeralDespesas = itens.Sum(i => i.TotalDespesas),
                SaldoGeral = itens.Sum(i => i.Saldo)
            };
        }
    }
}
