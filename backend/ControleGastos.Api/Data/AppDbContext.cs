using Microsoft.EntityFrameworkCore;
using ControleGastos.Api.Models;
using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Data
{
    /// <summary>
    /// Contexto do Entity Framework Core para o banco de dados SQLite.
    /// Configura as entidades, relacionamentos e restrições do sistema.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        /// <summary>Tabela de pessoas.</summary>
        public DbSet<Pessoa> Pessoas => Set<Pessoa>();

        /// <summary>Tabela de categorias.</summary>
        public DbSet<Categoria> Categorias => Set<Categoria>();

        /// <summary>Tabela de transações.</summary>
        public DbSet<Transacao> Transacoes => Set<Transacao>();

        /// <summary>
        /// Configura o modelo de dados usando Fluent API:
        /// - Tamanhos máximos e campos obrigatórios
        /// - Conversão de enums para string no banco
        /// - Comportamento de deleção em cascata (Pessoa→Transações)
        /// - Restrição de deleção (Categoria→Transações)
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // === PESSOA ===
            modelBuilder.Entity<Pessoa>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nome)
                    .IsRequired()
                    .HasMaxLength(200);
                entity.Property(p => p.Idade)
                    .IsRequired();

                // Ao deletar uma pessoa, todas as suas transações são removidas em cascata
                entity.HasMany(p => p.Transacoes)
                    .WithOne(t => t.Pessoa)
                    .HasForeignKey(t => t.PessoaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // === CATEGORIA ===
            modelBuilder.Entity<Categoria>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.Descricao)
                    .IsRequired()
                    .HasMaxLength(400);

                // Armazena o enum Finalidade como string no banco para legibilidade
                entity.Property(c => c.Finalidade)
                    .IsRequired()
                    .HasConversion<string>();

                // Impede a deleção de uma categoria que possua transações associadas
                entity.HasMany(c => c.Transacoes)
                    .WithOne(t => t.Categoria)
                    .HasForeignKey(t => t.CategoriaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // === TRANSAÇÃO ===
            modelBuilder.Entity<Transacao>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Descricao)
                    .IsRequired()
                    .HasMaxLength(400);
                entity.Property(t => t.Valor)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)");

                // Armazena o enum TipoTransacao como string no banco
                entity.Property(t => t.Tipo)
                    .IsRequired()
                    .HasConversion<string>();
            });
        }
    }
}
