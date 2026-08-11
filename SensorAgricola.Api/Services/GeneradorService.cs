using SensorAgricola.Shared.Models;

namespace SensorAgricola.Api.Services
{
    public class GeneradorService
    {
        private readonly Random _random = new();

        private readonly List<Parcela> _parcelas =
        [
            new Parcela
            {
                Id = "P001",
                Cultivo = "Tomate",
                CantidadSensores = 10,
                TemperaturaMin = 15,
                TemperaturaMax = 30,
                HumedadMin = 50,
                HumedadMax = 80,
                ProbabilidadAnomalia = 0.08
            },

            new Parcela
            {
                Id = "P002",
                Cultivo = "Maiz",
                CantidadSensores = 6,
                TemperaturaMin = 18,
                TemperaturaMax = 32,
                HumedadMin = 40,
                HumedadMax = 75,
                ProbabilidadAnomalia = 0.05
            },

            new Parcela
            {
                Id = "P003",
                Cultivo = "Cafe",
                CantidadSensores = 12,
                TemperaturaMin = 18,
                TemperaturaMax = 28,
                HumedadMin = 60,
                HumedadMax = 85,
                ProbabilidadAnomalia = 0.12
            },

            new Parcela
            {
                Id = "P004",
                Cultivo = "Sorgo",
                CantidadSensores = 5,
                TemperaturaMin = 20,
                TemperaturaMax = 35,
                HumedadMin = 35,
                HumedadMax = 70,
                ProbabilidadAnomalia = 0.04
            }
        ];

        public List<Parcela> ObtenerParcelas()
        {
            return _parcelas;
        }

        public LecturaSensor GenerarLectura(
            string? parcelaId = null,
            string? tipoMedicion = null,
            string escenario = "normal")
        {
            Parcela parcela;

            if (string.IsNullOrWhiteSpace(parcelaId))
            {
                parcela = _parcelas[
                    _random.Next(_parcelas.Count)];
            }
            else
            {
                parcela = _parcelas.FirstOrDefault(
                    p => p.Id.Equals(
                        parcelaId,
                        StringComparison.OrdinalIgnoreCase))
                    ?? throw new ArgumentException(
                        "La parcela no existe.");
            }

            string tipo =
                string.IsNullOrWhiteSpace(tipoMedicion)
                    ? (_random.Next(2) == 0
                        ? "temperatura"
                        : "humedad")
                    : tipoMedicion.ToLower();

            double umbralMin;
            double umbralMax;

            if (tipo == "temperatura")
            {
                umbralMin = parcela.TemperaturaMin;
                umbralMax = parcela.TemperaturaMax;
            }
            else if (tipo == "humedad")
            {
                umbralMin = parcela.HumedadMin;
                umbralMax = parcela.HumedadMax;
            }
            else
            {
                throw new ArgumentException(
                    "El tipo de medición debe ser temperatura o humedad.");
            }

            int numeroSensor =
                _random.Next(
                    1,
                    parcela.CantidadSensores + 1);

            double valor = GenerarValor(
                umbralMin,
                umbralMax,
                parcela.ProbabilidadAnomalia,
                tipo,
                escenario);

            bool esAnomalia =
                valor < umbralMin ||
                valor > umbralMax;

            return new LecturaSensor
            {
                Id = Guid.NewGuid(),

                ParcelaId = parcela.Id,

                SensorId =
                    $"S{numeroSensor:D3}",

                TipoMedicion = tipo,

                Valor = Math.Round(valor, 2),

                UmbralMin = umbralMin,

                UmbralMax = umbralMax,

                Momento = DateTime.UtcNow,

                Cultivo = parcela.Cultivo,

                EsAnomalia = esAnomalia,

                EsValida = true,

                EsDuplicada = false
            };
        }

        private double GenerarValor(
            double minimo,
            double maximo,
            double probabilidadAnomalia,
            string tipo,
            string escenario)
        {
            bool olaCalor =
                escenario.Equals(
                    "ola_calor",
                    StringComparison.OrdinalIgnoreCase);

            bool sequia =
                escenario.Equals(
                    "sequia",
                    StringComparison.OrdinalIgnoreCase);

            double probabilidad =
                probabilidadAnomalia;

            if (olaCalor && tipo == "temperatura")
            {
                probabilidad = 0.65;
            }

            if (sequia && tipo == "humedad")
            {
                probabilidad = 0.60;
            }

            bool anomalia =
                _random.NextDouble() < probabilidad;

            if (!anomalia)
            {
                return minimo +
                    _random.NextDouble() *
                    (maximo - minimo);
            }

            if (olaCalor && tipo == "temperatura")
            {
                return maximo +
                    _random.NextDouble() * 12;
            }

            if (sequia && tipo == "humedad")
            {
                return minimo -
                    _random.NextDouble() * 15;
            }

            if (_random.Next(2) == 0)
            {
                return maximo +
                    _random.NextDouble() * 10;
            }

            return minimo -
                _random.NextDouble() * 10;
        }

        public List<LecturaSensor> GenerarLote(
            int cantidad,
            string? parcelaId = null,
            string? tipoMedicion = null,
            string escenario = "normal")
        {
            if (cantidad <= 0)
            {
                throw new ArgumentException(
                    "La cantidad debe ser mayor que cero.");
            }

            if (cantidad > 100000)
            {
                throw new ArgumentException(
                    "El máximo permitido es 100000 lecturas.");
            }

            var lecturas =
                new List<LecturaSensor>(cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                lecturas.Add(
                    GenerarLectura(
                        parcelaId,
                        tipoMedicion,
                        escenario));
            }

            return lecturas;
        }
    }
}