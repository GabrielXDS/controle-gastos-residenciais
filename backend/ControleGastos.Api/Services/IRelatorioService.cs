using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>Interface para o serviço de relatórios financeiros.</summary>
    public interface IRelatorioService
    {
        Task<RelatorioDto<TotaisPorPessoaDto>> GetTotaisPorPessoaAsync();
        Task<RelatorioDto<TotaisPorCategoriaDto>> GetTotaisPorCategoriaAsync();
    }
}
