using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Entidade que representa uma transação financeira (despesa ou receita).
    /// Vinculada a uma pessoa e a uma categoria, com regras de validação:
    /// - Menores de 18 anos só podem ter despesas.
    /// - A categoria deve ser compatível com o tipo da transação.
    /// </summary>
    public class Transacao
    {
        /// <summary>Identificador único gerado automaticamente.</summary>
        public int Id { get; set; }

        /// <summary>Descrição da transação (máximo 400 caracteres).</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Valor da transação (deve ser positivo).</summary>
        public decimal Valor { get; set; }

        /// <summary>Tipo da transação: Despesa ou Receita.</summary>
        public TipoTransacao Tipo { get; set; }

        /// <summary>Chave estrangeira para a categoria.</summary>
        public int CategoriaId { get; set; }

        /// <summary>Categoria associada à transação.</summary>
        public Categoria Categoria { get; set; } = null!;

        /// <summary>Chave estrangeira para a pessoa.</summary>
        public int PessoaId { get; set; }

        /// <summary>Pessoa associada à transação.</summary>
        public Pessoa Pessoa { get; set; } = null!;
    }
}
