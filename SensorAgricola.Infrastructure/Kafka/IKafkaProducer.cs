using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SensorAgricola.Shared.Models;

namespace SensorAgricola.Infrastructure.Kafka
{
    public interface IKafkaProducer
    {
        Task PublicarAsync(LecturaSensor lectura);

        Task PublicarLoteAsync(
            IEnumerable<LecturaSensor> lecturas);
    }
}