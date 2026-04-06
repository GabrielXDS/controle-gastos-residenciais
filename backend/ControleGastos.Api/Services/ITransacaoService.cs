using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>Interface para o serviço de gerenciamento de transações.</summary>
    public interface ITransacaoService
    {
        Task<List<TransacaoDto>> GetAllAsync();
        Task<TransacaoDto> CreateAsync(CriarTransacaoDto dto);
    }
}
