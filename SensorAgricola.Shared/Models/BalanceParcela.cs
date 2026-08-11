using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SensorAgricola.Shared.Models
{
    public class BalanceParcela
    {
        public string ParcelaId { get; set; } = "";

        public string Cultivo { get; set; } = "";

        public int TotalLecturas { get; set; }

        public int LecturasTemperatura { get; set; }

        public int LecturasHumedad { get; set; }

        public int Anomalias { get; set; }

        public int LecturasNormales { get; set; }

        public double PorcentajeAnomalias { get; set; }
    }
}
