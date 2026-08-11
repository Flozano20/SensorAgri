using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SensorAgricola.Shared.Models
{
    public class Parcela
    {
        public string Id { get; set; } = string.Empty;

        public string Cultivo { get; set; } = string.Empty;

        public int CantidadSensores { get; set; }

        public double TemperaturaMin { get; set; }

        public double TemperaturaMax { get; set; }

        public double HumedadMin { get; set; }

        public double HumedadMax { get; set; }

        public double ProbabilidadAnomalia { get; set; }
    }
}