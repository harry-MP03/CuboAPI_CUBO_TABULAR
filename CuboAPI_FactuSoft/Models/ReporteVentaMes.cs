using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace CuboAPI_FactuSoft.Models
{
    public class ReporteVentaMes
    {
        public int Anio { get; set; }
        public string NombreMes { get; set; }
        public decimal VentasMensuales { get; set; }
    }
}