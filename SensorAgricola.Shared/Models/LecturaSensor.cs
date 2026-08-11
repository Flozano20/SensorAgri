using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SensorAgricola.Shared.Models
{
    public class LecturaSensor
    {
        public Guid Id { get; set; }

        public string ParcelaId { get; set; } = string.Empty;

        public string SensorId { get; set; } = string.Empty;

        public string TipoMedicion { get; set; } = string.Empty;

        public double Valor { get; set; }

        public double UmbralMin { get; set; }

        public double UmbralMax { get; set; }

        public DateTime Momento { get; set; }

        public string Cultivo { get; set; } = string.Empty;

        public bool EsAnomalia { get; set; }

        public bool EsValida { get; set; } = true;

        public bool EsDuplicada { get; set; } = false;
    }
}