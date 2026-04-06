using ControleGastos.Api.Models.Enums;

namespace ControleGastos.Api.Models
{
    /// <summary>
    /// Entidade que representa uma pessoa no sistema de controle de gastos.
    /// Cada pessoa pode ter múltiplas transações associadas.
    /// </summary>
    public class Pessoa
    {
        /// <summary>Identificador único gerado automaticamente.</summary>
        public int Id { get; set; }

        /// <summary>Nome da pessoa (máximo 200 caracteres).</summary>
        public string Nome { get; set; } = string.Empty;

        /// <summary>Idade da pessoa. Menores de 18 anos só podem ter despesas.</summary>
        public int Idade { get; set; }

        /// <summary>Coleção de transações associadas a esta pessoa.</summary>
        public ICollection<Transacao> Transacoes { get; set; } = new List<Transacao>();
    }
}
