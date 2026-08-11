using Microsoft.AspNetCore.Mvc;
using SensorAgricola.Infrastructure.MongoDB;

namespace SensorAgricola.Api.Controllers
{
    [ApiController]
    [Route("api/dashboard")]
    public class DashboardController : ControllerBase
    {
        private readonly BalanceRepository _repository;

        public DashboardController(
            BalanceRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var balances =
                await _repository.ObtenerTodosAsync();

            return Ok(balances);
        }

        [HttpGet("{parcelaId}")]
        public async Task<IActionResult> ObtenerPorParcela(
            string parcelaId)
        {
            var balance =
                await _repository.ObtenerAsync(
                    parcelaId);

            if (balance == null)
            {
                return NotFound(new
                {
                    mensaje =
                        $"No existe información para la parcela {parcelaId}"
                });
            }

            return Ok(balance);
        }
    }
}