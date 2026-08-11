using SensorAgricola.Infrastructure.MongoDB;
using SensorAgricola.Shared.Models;

namespace SensorAgricola.Worker.Processing
{
    public class SensorProcessor
    {
        private readonly Dictionary<string, BalanceParcela> _balances = new();

        private readonly BalanceRepository _repository;

        public SensorProcessor(BalanceRepository repository)
        {
            _repository = repository;
        }

        public async Task ProcesarAsync(
            LecturaSensor lectura)
        {
            if (!_balances.ContainsKey(lectura.ParcelaId))
            {
                _balances[lectura.ParcelaId] =
                    new BalanceParcela
                    {
                        ParcelaId = lectura.ParcelaId,
                        Cultivo = lectura.Cultivo
                    };
            }

            var balance =
                _balances[lectura.ParcelaId];

            balance.TotalLecturas++;

            if (lectura.TipoMedicion.ToLower() == "temperatura")
            {
                balance.LecturasTemperatura++;
            }
            else if (lectura.TipoMedicion.ToLower() == "humedad")
            {
                balance.LecturasHumedad++;
            }

            if (lectura.EsAnomalia)
            {
                balance.Anomalias++;
            }
            else
            {
                balance.LecturasNormales++;
            }

            balance.PorcentajeAnomalias =
                balance.TotalLecturas > 0
                    ? (double)balance.Anomalias
                      / balance.TotalLecturas * 100
                    : 0;

            Console.WriteLine(
                $"Parcela {balance.ParcelaId} | " +
                $"Total: {balance.TotalLecturas} | " +
                $"Anomalías: {balance.Anomalias} | " +
                $"Alertas: {balance.PorcentajeAnomalias:F2}%");

            await _repository.GuardarAsync(balance);
        }

        public IEnumerable<BalanceParcela> ObtenerBalances()
        {
            return _balances.Values;
        }
    }
}