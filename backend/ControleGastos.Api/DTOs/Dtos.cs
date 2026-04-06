using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.DTOs
{
    // ===== PESSOA DTOs =====

    /// <summary>DTO para criação de uma nova pessoa.</summary>
    public class CriarPessoaDto
    {
        /// <summary>Nome da pessoa (obrigatório, máximo 200 caracteres).</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Idade da pessoa (deve ser >= 0).</summary>
        public int Idade { get; set; }
    }

    /// <summary>DTO para atualização de uma pessoa existente.</summary>
    public class AtualizarPessoaDto
    {
        /// <summary>Nome da pessoa (obrigatório, máximo 200 caracteres).</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Idade da pessoa (deve ser >= 0).</summary>
        public int Idade { get; set; }
    }

    /// <summary>DTO de resposta com dados de uma pessoa.</summary>
    public class PessoaDto
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Idade { get; set; }
    }

    // ===== CATEGORIA DTOs =====

    /// <summary>DTO para criação de uma nova categoria.</summary>
    public class CriarCategoriaDto
    {
        /// <summary>Descrição da categoria (obrigatório, máximo 400 caracteres).</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Finalidade: Despesa, Receita ou Ambas.</summary>
        public Finalidade Finalidade { get; set; }
    }

    /// <summary>DTO de resposta com dados de uma categoria.</summary>
    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public Finalidade Finalidade { get; set; }
    }

    // ===== TRANSAÇÃO DTOs =====

    /// <summary>DTO para criação de uma nova transação.</summary>
    public class CriarTransacaoDto
    {
        /// <summary>Descrição da transação (obrigatório, máximo 400 caracteres).</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Valor da transação (deve ser > 0).</summary>
        public decimal Valor { get; set; }

        /// <summary>Tipo: Despesa ou Receita.</summary>
        public TipoTransacao Tipo { get; set; }

        /// <summary>Id da categoria associada.</summary>
        public int CategoriaId { get; set; }

        /// <summary>Id da pessoa associada.</summary>
        public int PessoaId { get; set; }
    }

    /// <summary>DTO de resposta com dados completos de uma transação.</summary>
    public class TransacaoDto
    {
        public int Id { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public TipoTransacao Tipo { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaDescricao { get; set; } = string.Empty;
        public int PessoaId { get; set; }
        public string PessoaNome { get; set; } = string.Empty;
    }

    // ===== RELATÓRIO DTOs =====

    /// <summary>DTO genérico para relatórios com totais gerais.</summary>
    public class RelatorioDto<T>
    {
        /// <summary>Lista de itens do relatório.</summary>
        public List<T> Itens { get; set; } = new();

        /// <summary>Total geral de receitas.</summary>
        public decimal TotalGeralReceitas { get; set; }

        /// <summary>Total geral de despesas.</summary>
        public decimal TotalGeralDespesas { get; set; }

        /// <summary>Saldo geral (receitas - despesas).</summary>
        public decimal SaldoGeral { get; set; }
    }

    /// <summary>Totais financeiros de uma pessoa específica.</summary>
    public class TotaisPorPessoaDto
    {
        public int PessoaId { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal Saldo { get; set; }
    }

    /// <summary>Totais financeiros de uma categoria específica.</summary>
    public class TotaisPorCategoriaDto
    {
        public int CategoriaId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal Saldo { get; set; }
    }
}
