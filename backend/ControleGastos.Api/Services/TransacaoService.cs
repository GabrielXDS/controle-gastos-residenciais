using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models;
using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável pela criação e listagem de transações.
    /// Implementa as regras de negócio:
    /// 1. Menores de 18 anos só podem ter despesas.
    /// 2. A categoria deve ser compatível com o tipo da transação.
    /// 3. O valor deve ser positivo.
    /// </summary>
    public class TransacaoService : ITransacaoService
    {
        private readonly AppDbContext _context;

        public TransacaoService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Retorna todas as transações com dados da pessoa e categoria.</summary>
        public async Task<List<TransacaoDto>> GetAllAsync()
        {
            return await _context.Transacoes
                .Include(t => t.Pessoa)
                .Include(t => t.Categoria)
                .Select(t => new TransacaoDto
                {
                    Id = t.Id,
                    Descricao = t.Descricao,
                    Valor = t.Valor,
                    Tipo = t.Tipo,
                    CategoriaId = t.CategoriaId,
                    CategoriaDescricao = t.Categoria.Descricao,
                    PessoaId = t.PessoaId,
                    PessoaNome = t.Pessoa.Nome
                })
                .ToListAsync();
        }

        /// <summary>
        /// Cria uma nova transação após validar todas as regras de negócio:
        /// 1. Pessoa e Categoria devem existir
        /// 2. Valor deve ser positivo
        /// 3. Descrição obrigatória (máx 400 chars)
        /// 4. Menor de 18 → apenas despesas
        /// 5. Categoria deve ser compatível com o tipo da transação
        /// </summary>
        public async Task<TransacaoDto> CreateAsync(CriarTransacaoDto dto)
        {
            // Validações básicas
            if (string.IsNullOrWhiteSpace(dto.Descricao))
                throw new ArgumentException("A descrição é obrigatória.");
            if (dto.Descricao.Length > 400)
                throw new ArgumentException("A descrição deve ter no máximo 400 caracteres.");
            if (dto.Valor <= 0)
                throw new ArgumentException("O valor deve ser um número positivo.");
            if (!Enum.IsDefined(dto.Tipo))
                throw new ArgumentException("O tipo de transação informado é inválido.");

            // Busca a pessoa — retorna erro se não encontrada
            var pessoa = await _context.Pessoas.FindAsync(dto.PessoaId);
            if (pessoa == null)
                throw new KeyNotFoundException("Pessoa não encontrada.");

            // Busca a categoria — retorna erro se não encontrada
            var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);
            if (categoria == null)
                throw new KeyNotFoundException("Categoria não encontrada.");

            // REGRA: Menores de 18 anos só podem registrar despesas
            if (pessoa.Idade < 18 && dto.Tipo == TipoTransacao.Receita)
                throw new InvalidOperationException("Menores de idade (abaixo de 18 anos) só podem registrar despesas.");

            // REGRA: A finalidade da categoria deve ser compatível com o tipo da transação
            // - Categoria "Despesa" só pode ser usada em transações de despesa
            // - Categoria "Receita" só pode ser usada em transações de receita
            // - Categoria "Ambas" pode ser usada em qualquer tipo
            if (dto.Tipo == TipoTransacao.Despesa && categoria.Finalidade == Finalidade.Receita)
                throw new InvalidOperationException("Não é possível usar uma categoria de receita em uma transação de despesa.");
            if (dto.Tipo == TipoTransacao.Receita && categoria.Finalidade == Finalidade.Despesa)
                throw new InvalidOperationException("Não é possível usar uma categoria de despesa em uma transação de receita.");

            var transacao = new Transacao
            {
                Descricao = dto.Descricao.Trim(),
                Valor = dto.Valor,
                Tipo = dto.Tipo,
                CategoriaId = dto.CategoriaId,
                PessoaId = dto.PessoaId
            };

            _context.Transacoes.Add(transacao);
            await _context.SaveChangesAsync();

            return new TransacaoDto
            {
                Id = transacao.Id,
                Descricao = transacao.Descricao,
                Valor = transacao.Valor,
                Tipo = transacao.Tipo,
                CategoriaId = transacao.CategoriaId,
                CategoriaDescricao = categoria.Descricao,
                PessoaId = transacao.PessoaId,
                PessoaNome = pessoa.Nome
            };
        }
    }
}
