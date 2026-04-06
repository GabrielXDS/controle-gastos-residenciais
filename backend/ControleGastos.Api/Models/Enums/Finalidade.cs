namespace ControleGastos.Api.Models.Enums
{
    /// <summary>
    /// Representa a finalidade de uma categoria de transação.
    /// Despesa: categoria usada apenas para despesas.
    /// Receita: categoria usada apenas para receitas.
    /// Ambas: categoria pode ser usada para despesas e receitas.
    /// </summary>
    public enum Finalidade
    {
        Despesa = 0,
        Receita = 1,
        Ambas = 2
    }
}
