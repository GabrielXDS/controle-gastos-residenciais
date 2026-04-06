using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável pelo CRUD de pessoas.
    /// Ao deletar uma pessoa, remove explicitamente suas transações (dupla garantia com cascade do EF).
    /// </summary>
    public class PessoaService : IPessoaService
    {
        private readonly AppDbContext _context;

        public PessoaService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Retorna todas as pessoas cadastradas.</summary>
        public async Task<List<PessoaDto>> GetAllAsync()
        {
            return await _context.Pessoas
                .Select(p => new PessoaDto { Id = p.Id, Nome = p.Nome, Idade = p.Idade })
                .ToListAsync();
        }

        /// <summary>Retorna uma pessoa pelo Id, ou null se não encontrada.</summary>
        public async Task<PessoaDto?> GetByIdAsync(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa == null) return null;
            return new PessoaDto { Id = pessoa.Id, Nome = pessoa.Nome, Idade = pessoa.Idade };
        }

        /// <summary>
        /// Cria uma nova pessoa após validar:
        /// - Nome não vazio e máximo 200 caracteres
        /// - Idade maior ou igual a zero
        /// </summary>
        public async Task<PessoaDto> CreateAsync(CriarPessoaDto dto)
        {
            // Validações de negócio
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome é obrigatório.");
            if (dto.Nome.Length > 200)
                throw new ArgumentException("O nome deve ter no máximo 200 caracteres.");
            if (dto.Idade < 0)
                throw new ArgumentException("A idade deve ser maior ou igual a zero.");

            var pessoa = new Pessoa { Nome = dto.Nome.Trim(), Idade = dto.Idade };
            _context.Pessoas.Add(pessoa);
            await _context.SaveChangesAsync();

            return new PessoaDto { Id = pessoa.Id, Nome = pessoa.Nome, Idade = pessoa.Idade };
        }

        /// <summary>
        /// Atualiza os dados de uma pessoa existente.
        /// Retorna null se a pessoa não for encontrada.
        /// </summary>
        public async Task<PessoaDto?> UpdateAsync(int id, AtualizarPessoaDto dto)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa == null) return null;

            // Mesmas validações da criação
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome é obrigatório.");
            if (dto.Nome.Length > 200)
                throw new ArgumentException("O nome deve ter no máximo 200 caracteres.");
            if (dto.Idade < 0)
                throw new ArgumentException("A idade deve ser maior ou igual a zero.");

            pessoa.Nome = dto.Nome.Trim();
            pessoa.Idade = dto.Idade;
            await _context.SaveChangesAsync();

            return new PessoaDto { Id = pessoa.Id, Nome = pessoa.Nome, Idade = pessoa.Idade };
        }

        /// <summary>
        /// Deleta uma pessoa e todas as suas transações.
        /// Usa RemoveRange explícito como dupla garantia além do cascade do EF Core.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            var pessoa = await _context.Pessoas
                .Include(p => p.Transacoes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pessoa == null) return false;

            // Dupla garantia: remove transações explicitamente antes de remover a pessoa
            _context.Transacoes.RemoveRange(pessoa.Transacoes);
            _context.Pessoas.Remove(pessoa);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
