using Microsoft.AspNetCore.Mvc;
using ControleGastos.Api.DTOs;
using ControleGastos.Api.Services;

namespace ControleGastos.Api.Controllers
{
    /// <summary>
    /// Controller responsável pelos relatórios financeiros.
    /// Fornece consultas de totais agrupados por pessoa e por categoria.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class RelatoriosController : ControllerBase
    {
        private readonly IRelatorioService _service;

        public RelatoriosController(IRelatorioService service)
        {
            _service = service;
        }

        /// <summary>
        /// Retorna os totais de receitas, despesas e saldo agrupados por pessoa,
        /// com totais gerais ao final.
        /// </summary>
        [HttpGet("por-pessoa")]
        [ProducesResponseType(typeof(RelatorioDto<TotaisPorPessoaDto>), 200)]
        public async Task<IActionResult> GetTotaisPorPessoa()
        {
            var relatorio = await _service.GetTotaisPorPessoaAsync();
            return Ok(relatorio);
        }

        /// <summary>
        /// Retorna os totais de receitas, despesas e saldo agrupados por categoria,
        /// com totais gerais ao final.
        /// </summary>
        [HttpGet("por-categoria")]
        [ProducesResponseType(typeof(RelatorioDto<TotaisPorCategoriaDto>), 200)]
        public async Task<IActionResult> GetTotaisPorCategoria()
        {
            var relatorio = await _service.GetTotaisPorCategoriaAsync();
            return Ok(relatorio);
        }
    }
}
