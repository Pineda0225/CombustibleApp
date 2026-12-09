using System;
using System.Collections.Generic;
using System.Text;

namespace CombustibleApp.Models
{
    public class CombustibleModel
    {
        public double Kilometros { get; set; }
        public double Litros { get; set; }

        public double CalcularRendimiento()
        {
            return Kilometros / Litros;
        }
    }
}
