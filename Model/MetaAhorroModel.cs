using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenU2.Models
{
    internal class MetaAhorroModel
    {
        public decimal MetaAhorro { get; set; }
        public decimal AhorroActual { get; set; }
        public decimal NuevaAportacion { get; set; }

        public decimal AhorroAcumulado { get; private set; }
        public decimal PorcentajeAvance { get; private set; }

        public void Calcular()
        {
            AhorroAcumulado = AhorroActual + NuevaAportacion;
            PorcentajeAvance = (AhorroAcumulado / MetaAhorro) * 100m;
        }
    }
}
