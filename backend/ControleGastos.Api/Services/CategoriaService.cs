using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Data;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Models;

namespace ControleGastos.Api.Services
{
    /// <summary>
    /// Serviço responsável pela criação e listagem de categorias.
    /// Categorias possuem uma finalidade que restringe seu uso em transações.
    /// </summary>
    public class CategoriaService : ICategoriaService
    {
        private readonly AppDbContext _context;

        public CategoriaService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>Retorna todas as categorias cadastradas.</summary>
        public async Task<List<CategoriaDto>> GetAllAsync()
        {
            return await _context.Categorias
                .Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Descricao = c.Descricao,
                    Finalidade = c.Finalidade
                })
                .ToListAsync();
        }

        /// <summary>
        /// Cria uma nova categoria após validar:
        /// - Descrição não vazia e máximo 400 caracteres
        /// - Finalidade válida (Despesa, Receita ou Ambas)
        /// </summary>
        public async Task<CategoriaDto> CreateAsync(CriarCategoriaDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Descricao))
                throw new ArgumentException("A descrição é obrigatória.");
            if (dto.Descricao.Length > 400)
                throw new ArgumentException("A descrição deve ter no máximo 400 caracteres.");
            if (!Enum.IsDefined(dto.Finalidade))
                throw new ArgumentException("A finalidade informada é inválida.");

            var categoria = new Categoria
            {
                Descricao = dto.Descricao.Trim(),
                Finalidade = dto.Finalidade
            };

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return new CategoriaDto
            {
                Id = categoria.Id,
                Descricao = categoria.Descricao,
                Finalidade = categoria.Finalidade
            };
        }
    }
}
