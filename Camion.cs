using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamenEntornos
{
    public class Camion : Vehiculo
    {
        public override double CalcularPago()
        {
            double tarifa = 50;
            return CalcularHoras() * tarifa;
        }
    }
}
