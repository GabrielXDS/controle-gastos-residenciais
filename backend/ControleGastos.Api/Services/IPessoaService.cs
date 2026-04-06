using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>Interface para o serviço de gerenciamento de pessoas.</summary>
    public interface IPessoaService
    {
        Task<List<PessoaDto>> GetAllAsync();
        Task<PessoaDto?> GetByIdAsync(int id);
        Task<PessoaDto> CreateAsync(CriarPessoaDto dto);
        Task<PessoaDto?> UpdateAsync(int id, AtualizarPessoaDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
