using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de categorias.
    /// Oferece operações de criação e listagem.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _service;

        public CategoriasController(ICategoriaService service)
        {
            _service = service;
        }

        /// <summary>Retorna todas as categorias cadastradas.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<CategoriaDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var categorias = await _service.GetAllAsync();
            return Ok(categorias);
        }

        /// <summary>Cria uma nova categoria.</summary>
        /// <param name="dto">Dados da categoria a ser criada.</param>
        [HttpPost]
        [ProducesResponseType(typeof(CategoriaDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarCategoriaDto dto)
        {
            try
            {
                var categoria = await _service.CreateAsync(dto);
                return Created($"/api/categorias/{categoria.Id}", categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
