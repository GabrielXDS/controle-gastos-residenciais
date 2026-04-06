using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de pessoas.
    /// Oferece operações de CRUD completo.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly IPessoaService _service;

        public PessoasController(IPessoaService service)
        {
            _service = service;
        }

        /// <summary>Retorna todas as pessoas cadastradas.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<PessoaDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var pessoas = await _service.GetAllAsync();
            return Ok(pessoas);
        }

        /// <summary>Retorna uma pessoa pelo seu identificador.</summary>
        /// <param name="id">Identificador da pessoa.</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PessoaDto), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> GetById(int id)
        {
            var pessoa = await _service.GetByIdAsync(id);
            if (pessoa == null) return NotFound(new { mensagem = "Pessoa não encontrada." });
            return Ok(pessoa);
        }

        /// <summary>Cria uma nova pessoa.</summary>
        /// <param name="dto">Dados da pessoa a ser criada.</param>
        [HttpPost]
        [ProducesResponseType(typeof(PessoaDto), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Create([FromBody] CriarPessoaDto dto)
        {
            try
            {
                var pessoa = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = pessoa.Id }, pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        /// <summary>Atualiza os dados de uma pessoa existente.</summary>
        /// <param name="id">Identificador da pessoa.</param>
        /// <param name="dto">Novos dados da pessoa.</param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PessoaDto), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Update(int id, [FromBody] AtualizarPessoaDto dto)
        {
            try
            {
                var pessoa = await _service.UpdateAsync(id, dto);
                if (pessoa == null) return NotFound(new { mensagem = "Pessoa não encontrada." });
                return Ok(pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        /// <summary>
        /// Deleta uma pessoa e todas as suas transações associadas.
        /// </summary>
        /// <param name="id">Identificador da pessoa.</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { mensagem = "Pessoa não encontrada." });
            return NoContent();
        }
    }
}
