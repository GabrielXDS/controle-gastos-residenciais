using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Entidade que representa uma categoria de transação.
    /// A finalidade define se a categoria pode ser usada para despesas, receitas ou ambas.
    /// </summary>
    public class Categoria
    {
        /// <summary>Identificador único gerado automaticamente.</summary>
        public int Id { get; set; }

        /// <summary>Descrição da categoria (máximo 400 caracteres).</summary>
        public string Descricao { get; set; } = string.Empty;

        /// <summary>Define se a categoria é para despesa, receita ou ambas.</summary>
        public Finalidade Finalidade { get; set; }

        /// <summary>Coleção de transações associadas a esta categoria.</summary>
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    }
}
