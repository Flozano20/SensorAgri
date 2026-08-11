using Microsoft.AspNetCore.Mvc;
using SensorAgricola.Api.Services;
using SensorAgricola.Infrastructure.Kafka;

namespace SensorAgricola.Api.Controllers
{
    [ApiController]
    [Route("api/generador")]
    public class GeneradorController : ControllerBase
    {
        private readonly GeneradorService _generador;
        private readonly IKafkaProducer _kafka;

        public GeneradorController(
            GeneradorService generador,
            IKafkaProducer kafka)
        {
            _generador = generador;
            _kafka = kafka;
        }

        // =====================================================
        // OBTENER PARCELAS
        // =====================================================

        [HttpGet("parcelas")]
        public IActionResult ObtenerParcelas()
        {
            var parcelas =
                _generador.ObtenerParcelas();

            return Ok(parcelas);
        }


        // =====================================================
        // GENERAR UNA LECTURA
        // =====================================================

        [HttpGet("lectura")]
        public async Task<IActionResult> GenerarLectura(
            string? parcelaId = null,
            string? tipoMedicion = null,
            string escenario = "normal")
        {
            try
            {
                var lectura =
                    _generador.GenerarLectura(
                        parcelaId,
                        tipoMedicion,
                        escenario);

                // Enviar la lectura a Kafka
                await _kafka.PublicarAsync(
                    lectura);

                return Ok(lectura);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        error =
                            "Error enviando la lectura a Kafka.",
                        detalle = ex.Message
                    });
            }
        }


        // =====================================================
        // GENERAR LOTE MASIVO
        // =====================================================

        [HttpGet("lote")]
        public async Task<IActionResult> GenerarLote(
            int cantidad = 1000,
            string? parcelaId = null,
            string? tipoMedicion = null,
            string escenario = "normal")
        {
            try
            {
                // =============================================
                // INICIO DEL PROCESAMIENTO
                // =============================================

                var inicio =
                    DateTime.UtcNow;


                // =============================================
                // GENERAR LAS LECTURAS
                // =============================================

                var lecturas =
                    _generador.GenerarLote(
                        cantidad,
                        parcelaId,
                        tipoMedicion,
                        escenario);


                // =============================================
                // ENVIAR LAS LECTURAS A KAFKA
                // =============================================

                await _kafka.PublicarLoteAsync(
                    lecturas);


                // =============================================
                // CALCULAR TIEMPO
                // =============================================

                var fin =
                    DateTime.UtcNow;

                double segundos =
                    (fin - inicio).TotalSeconds;


                // =============================================
                // CALCULAR THROUGHPUT
                // =============================================

                double throughput =
                    segundos > 0
                        ? cantidad / segundos
                        : cantidad;


                // =============================================
                // CONTAR ANOMALÍAS
                // =============================================

                int anomalias =
                    lecturas.Count(
                        x => x.EsAnomalia);


                int lecturasNormales =
                    cantidad - anomalias;


                // =============================================
                // RESPUESTA
                // =============================================

                return Ok(new
                {
                    cantidadGenerada =
                        cantidad,

                    anomalias =
                        anomalias,

                    lecturasNormales =
                        lecturasNormales,

                    tiempoSegundos =
                        Math.Round(
                            segundos,
                            4),

                    lecturasPorSegundo =
                        Math.Round(
                            throughput,
                            2),

                    escenario =
                        escenario,

                    mensaje =
                        "Lecturas generadas y enviadas a Kafka correctamente."
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    error = ex.Message
                });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        error =
                            "Error procesando el lote.",
                        detalle =
                            ex.Message
                    });
            }
        }
    }
}