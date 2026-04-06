using ControleGastos.Api.DTOs;

namespace ControleGastos.Api.Services
{
    /// <summary>Interface para o serviço de gerenciamento de categorias.</summary>
    public interface ICategoriaService
    {
        Task<List<CategoriaDto>> GetAllAsync();
        Task<CategoriaDto> CreateAsync(CriarCategoriaDto dto);
    }
}
