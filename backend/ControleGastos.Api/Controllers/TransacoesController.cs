using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Controller responsável pelo gerenciamento de transações financeiras.
    /// Oferece operações de criação e listagem.
    /// As regras de negócio são validadas no serviço antes da persistência.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _service;

        public TransacoesController(ITransacaoService service)
        {
            _service = service;
        }

        /// <summary>Retorna todas as transações cadastradas com dados da pessoa e categoria.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(List<TransacaoDto>), 200)]
        public async Task<IActionResult> GetAll()
        {
            var transacoes = await _service.GetAllAsync();
            return Ok(transacoes);
        }

        /// <summary>
        /// Cria uma nova transação após validar regras de negócio:
        /// - Menores de 18 anos só podem registrar despesas
        /// - A categoria deve ser compatível com o tipo da transação
        /// - Valor deve ser positivo
        /// </summary>
        /// <param name="dto">Dados da transação a ser criada.</param>
        [HttpPost]
        [ProducesResponseType(typeof(TransacaoDto), 201)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Create([FromBody] CriarTransacaoDto dto)
        {
            try
            {
                var transacao = await _service.CreateAsync(dto);
                return Created($"/api/transacoes/{transacao.Id}", transacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                // Regras de negócio violadas (menor de idade ou categoria incompatível)
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
